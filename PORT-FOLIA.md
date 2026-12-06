# Port do Slimefun para o Folia

Base: Slimefun4 oficial (`upstream/master`, GPL-3.0). Este projeto continua GPL-3.0:
se distribuirem o .jar, o código-fonte tem que ir junto.

## Por que quebra no Folia
O Folia não tem "thread principal". Cada região do mundo roda numa thread própria e
o `BukkitScheduler` (`Bukkit.getScheduler()`, `runTask*`, `BukkitRunnable`) lança
`UnsupportedOperationException`. Mexer num bloco/entidade fora da thread da região dele quebra.

Troca correspondente:
| Bukkit | Folia |
|---|---|
| tarefa global (save, timers) | `Bukkit.getGlobalRegionScheduler()` |
| tarefa num bloco/chunk | `Bukkit.getRegionScheduler().run(plugin, location, ...)` |
| tarefa num jogador/entidade | `entity.getScheduler().run(plugin, ...)` |
| async | `Bukkit.getAsyncScheduler()` |

## Mapa do trabalho (contado no código)
1. **Scheduler direto** (22 usos em 12 arquivos): `Slimefun.java`, `TickerTask`,
   `AutoSavingService`, `AbstractPlayerTask`, `AbstractArmorTask`, `HologramsService`,
   `ElytraImpactListener`, `IntegrationsManager`, `ThreadService`, `GitHubService/Task`,
   `AsyncRecipeChoiceTask`.
2. **`Slimefun.runSync(...)`** (64 usos em 44 arquivos): trocar por um helper que
   recebe a `Location`/entidade e agenda na região certa.
3. **`TickerTask`** (o coração: máquinas, geradores, energia): hoje tica todos os
   blocos numa thread só. No Folia cada bloco tem que ticar na região dele.
4. **Redes de energia e cargo**: atravessam regiões. É a parte mais difícil.
5. **`BlockStorage`** (73 arquivos usam): mapas compartilhados, precisam ser thread-safe.
6. **Biblioteca `dough`**: também usa o scheduler do Bukkit por dentro, conferir.
7. `plugin.yml`: adicionar `folia-supported: true` no fim.

Ordem sugerida: 7 → 1 → 2 (servidor liga) → 3 → 5 → 4.

## Andamento

**Etapa 1 — feita (branch `port/folia-scheduler`), compila e passa os 1782 testes.
Testada no Folia 26.3 e 1.21.11 (ver tabela abaixo).**
- `pom.xml`: compila contra `paper-api` (no lugar do `spigot-api`) e Java 21.
- `plugin.yml`: `folia-supported: true`.
- `Slimefun.runSync` ganhou versões por região e por entidade:
  - `runSync(location, tarefa[, atraso])` → roda na região dona do bloco.
  - `runSync(entidade, tarefa[, atraso])` → roda na thread da entidade (segue o jogador).
  - `runSync(tarefa[, atraso])` → thread global: **não pode mexer em bloco nem entidade**.
- Os 22 usos diretos do `BukkitScheduler` foram trocados por Async/Global/Region/Entity scheduler.
- As 62 chamadas de `runSync` ganharam a âncora certa. Ficaram no global só as que
  mexem apenas em dados: `ErrorReport`, `MetricsService`, `SlimefunStartupTask`,
  `ClimbingPick`, `AncientAltarListener:158`, `GrapplingHookListener:190`.
- Como o jar continua usando só a API do Paper, ele roda **no Paper e no Folia**.

**Etapa 2 — suporte a Minecraft 1.21 e 26.x — feita.**
O Slimefun oficial não roda na 1.21 nem na 26.x. O que mudou:
- Cabeças personalizadas: novo `utils/HeadUtils` usa a API de perfil do Bukkit no lugar do
  `PlayerSkin`/`PlayerHead` da `dough` (o `GameProfile` virou `final` na 26.x). Os perfis saem
  iguais aos da `dough` (nome `CS-CoreLib`, mesmo UUID, mesma URL): cabeças antigas e novas empilham.
- Versão: `MinecraftVersion` ganhou `MINECRAFT_1_21` e `MINECRAFT_26`, e a detecção lê
  `Bukkit.getMinecraftVersion()` (entende "1.21.11" e "26.3"). Testes de bioma para as duas.
- Biomas: `BiomeMap`/`BiomeMapParser` sem `EnumMap`/`EnumSet` e com `Registry.BIOME`
  (o `Biome` deixou de ser enum na 1.21.3).
- `SlimefunItemStack.clone()` usa `super.clone()`: na 26.x o construtor de cópia do
  `ItemStack` chama `clone()`, o que dava `StackOverflowError`.
- `EnchantmentRune` pula materiais que não são item (a 26.x não deixa criar `ItemStack` deles).

**Testes reais (05/12/2026), iniciar + 60 s rodando + desligar:**
| Servidor | Java | Resultado |
|---|---|---|
| Folia 26.3 (build 30) | 25 | ✅ liga sem erros, todos os itens carregados |
| Folia 1.21.11 (build 14) | 21 | ✅ liga sem erros |

**Etapa 3 — `TickerTask` por região — feita.**
- O laço continua numa thread async, mas só decide **o que** tica (lê os dados, chama
  `update()`/`uniqueTick()` uma vez por ciclo, como antes).
- O `tick()` de cada bloco roda **na região dona do chunk**, uma tarefa por chunk, inclusive
  o dos tickers "assíncronos", que antes mexiam no mundo fora de qualquer região.
- Efeito colateral: no **Paper** comum (sem Folia), a "região" é a thread principal, então os
  tickers assíncronos passam a rodar nela. Se um dia o jar for usado no Paper, rever.
- Teste real (Folia 26.3): rede de energia (regulador, conector, gerador solar, capacitor) e
  cargo (gerenciador e nó) colocados num chunk; `/sf timings` mostrou o regulador e o
  gerenciador ticando na região (0,38 ms), 45 s sem erros. Os blocos foram plantados direto em
  `data-storage/Slimefun/stored-blocks/world/*.sfb` + `setblock`, sem jogador.

**Etapa 4 — redes de energia e cargo entre regiões — feita.**
- Uma rede tica na região do regulador/gerenciador. Nós em **outra região** (carregada, mas
  ainda não fundida com a do regulador) ficam de fora daquele ciclo:
  - Energia: geradores de outra região não geram (leem luz, hora, inventários do mundo).
    Carga de capacitores e consumidores é só dado (`BlockStorage`), continua valendo.
  - Cargo: entrada e saída só movem itens se o nó **e** o bloco preso a ele estão na região.
  - Visualizador: só desenha partículas na região.
- Helper novo: `Slimefun.isOwnedByCurrentRegion(location)` (sempre `true` nos testes).
- Chunks **descarregados** o Slimefun já pulava (`isChunkLoaded` no solar e no cargo).
- Na prática, uma rede contínua com todos os chunks carregados fica **numa região só**
  (o Folia funde regiões vizinhas). O caso coberto aqui é o de transição.
- Teste real (Folia 26.3): redes de energia (81 conectores) e cargo (98 nós) indo do chunk 0
  ao chunk 30, os dois forçados a carregar (duas regiões). Sem erros, com o jar novo e com o
  antigo: o Folia **não derruba** leituras de bloco de outra região, ele só não garante que
  o dado esteja certo. A proteção evita esse dado errado (corrida), não um crash visível.

**Etapa 5 — dados compartilhados seguros entre threads — feita.**
No Folia, eventos e tarefas de regiões diferentes rodam ao mesmo tempo. Viraram concorrentes
(`ConcurrentHashMap`, `ConcurrentHashMap.newKeySet()`, `CopyOnWriteArrayList`) as coleções que
**mudam durante o jogo**:
- `BlockInfoConfig` (dados de cada bloco: escritos pelo tick, pela rede de energia e lidos pelo
  auto-save async) e `SlimefunRegistry.chunks` (dados por chunk).
- Jogadores/entidades em uso: `GPSNetwork`, `TeleportationManager`, `ElevatorPlate`,
  `ClimbingPick`, `BackpackListener`, `SoulboundListener`, `GrapplingHookListener`,
  `SlimefunBowListener`, `RadiationTask`, `SlimefunCommand` (uso de comandos).
- Máquinas: `Reactor` (fila de explosões), `IndustrialMiner` (mineradoras ativas),
  `AncientAltarListener` (altares em uso, itens removidos).
- **Não** mexi nas coleções preenchidas só na inicialização e depois só lidas (registro de
  itens, receitas, combustíveis, configurações): são seguras como estão.
- Os contadores de alterações do `BlockStorage` (`changes`, `chunkChanges`) seguem `int`:
  no pior caso uma alteração é contada no ciclo seguinte, sem perder dados.
- O `BlockStorage` em si já usava `ConcurrentHashMap` (o Slimefun já tinha threads async).
- Teste real (Folia 26.3): mesmo mundo da etapa 4 (185 blocos, duas regiões), sem erros,
  e o desligamento salvou os dados dos blocos normalmente.

**Bateria de testes sem jogador (05/12/2026)**
Blocos plantados em `data-storage/Slimefun/stored-blocks` + menus em `stored-inventories`
(`.sfi` com só `preset: <ID>`), blocos do mundo por `setblock` no console. Resultado lido no
`.sfi` salvo ao desligar (o Folia desativa `/data` e o console não pode ler blocos).

| Cenário | Folia 26.3 | Folia 1.21.11 |
|---|---|---|
| Baú (16 minério cru) → cargo → Fornalha Elétrica → cargo → Pulverizadora, com energia de 7 solares | ✅ 16/16 Iron Dust | ✅ 16/16 Iron Dust |
| Auto-save a cada 1 min com as máquinas rodando | ✅ | ✅ |
| Estresse: a mesma cadeia em 3 regiões (x=0, 1024, -1024) em paralelo, 12 máquinas | ✅ 3× 16/16 | — |
| Comandos no console: `sf`, `help`, `versions`, `timings --verbose`, `debug`, `stats/give/research` (jogador offline), `guide` | ✅ | — |

Correção que saiu desses testes:
- **Nomes de itens**: na 26.x a `dough` não entende "26.3.build.30-stable" e o
  `ItemUtils.getItemName` dela devolvia "unknown" para itens vanilla sem nome (etiqueta do
  pedestal do altar, itens bloqueados no guia). Novo `SlimefunUtils.getItemName` usa o nome do
  material por extenso nesse caso. Teste: `TestItemNames`.

Avisos conhecidos (não quebram nada):
- Na 26.x aparece **uma vez** `[dough: items] Failed to detect items nbt methods` (mesma causa
  acima). Só some mudando a `dough` (biblioteca externa).
- `No key layers in MapLike[{}]`: vem do gerador de mundo **plano** do Minecraft, não do Slimefun.

**Auditoria de APIs proibidas no Folia**
- `entity.teleport()` síncrono: o Folia proíbe. Viraram `teleportAsync`: holograma, Infused
  Hopper, Teleposition Scroll, Pickaxe of the Seeker, Infused Magnet.
- **Grappling Hook**: o puxão rodava na região da **flecha**, mas mexia no **jogador** (que pode
  estar em outra região num gancho longo). Agora roda na thread do jogador, levanta com
  `teleportAsync` e só depois aplica o impulso; flecha e morcego são removidos cada um no
  scheduler da própria entidade.
- **Armaduras** (`AbstractArmorTask`: armaduras, radiação, arco-íris, capacete solar): o timer
  async lia o inventário de todos os jogadores; agora cada jogador é processado na thread dele.
- `onDisable` só fecha o inventário de quem a thread atual é dona (o Folia fecha os demais).
- Buscas de entidades no próprio chunk (`HologramProjector`, `SeismicAxe`) já rodam na região
  certa. O `ArmorTask` antigo não é usado.

**Mais cenários reais (Folia 26.3)**
| Cenário | Resultado |
|---|---|
| Gerador a carvão (única energia), carvão e minério chegando por cargo | ✅ gerou energia, fornalha cozinhou |
| Reinício no meio do trabalho | ✅ continuou de onde parou, mas o item **em processamento** sumiu (issue #3, igual ao Slimefun original) |
| `forceload remove` / `add` do chunk com as máquinas | ✅ pararam com o chunk fora e voltaram sozinhas |

**Teste automático:** `tools/testar-no-folia.ps1` refaz a cadeia de máquinas num Folia baixado
na hora e diz PASSOU/FALHOU (ver README). Rodado: PASSOU no 26.3 com 3 regiões.

Ainda **não** testado com jogador: menus abertos na mão, guia, mochila, gancho, armaduras (issue #2).

**Pendências conhecidas (próximas etapas)**
- Testar jogando: entrar, abrir o guia, montar máquinas, energia e cargo.
- `CargoNet` e `Network.display` rodam na região do regulador, mas a rede pode ter
  nós em outras regiões (etapa 4).
- Coleções compartilhadas que agora são acessadas de várias threads e ainda não são
  thread-safe, por exemplo `users` (ClimbingPick), `activeHooks`/`invulnerability`
  (GrapplingHook), `removedItems` (AncientAltar), `projectiles` (SlimefunBow) (etapa 5).
- `Bukkit.isPrimaryThread()` em 4 lugares: conferir no Folia real.
- `SlimefunStartupTask` roda no global e carrega os dados dos mundos: conferir no Folia real.

## Dividir entre os dois
Cada um pega um número do mapa, cria uma branch (`port/ticker-task`, `port/run-sync`...)
e abre um Pull Request para a `main`. Não mexam no mesmo arquivo ao mesmo tempo.

## Compilar e testar
- JDK 21 (https://adoptium.net) e Maven.
- `mvn package` → o jar sai em `target/`.
- **Rode o Maven com o JDK 21**, mesmo tendo o 25 instalado: os testes (MockBukkit) quebram
  no Java 25. No PowerShell: `$env:JAVA_HOME = "C:\Program Files\Eclipse Adoptium\jdk-21..."`.
- O servidor Folia 26.x precisa do **Java 25**; o 1.21.x roda no 21.
- Servidor de teste na pasta `run/` (ignorada pelo git): `folia.jar` de
  https://papermc.io/downloads/folia, plugin em `run/plugins/`.
- `java -Xmx4G -jar folia.jar --nogui`

## Puxar atualizações do Slimefun original
```
git fetch upstream
git merge upstream/master
```
