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
Ainda NÃO testada num servidor Folia de verdade.**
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

**Teste real — Folia 26.3 (build 30, Java 25), 05/12/2026**
- ✅ O Folia aceitou o plugin (`folia-supported` funciona).
- ❌ O Slimefun desliga ao iniciar, por causa da **versão 26.x do Minecraft**, não do Folia
  (o Slimefun oficial também não roda na 26.x):
  - `IncompatibleClassChangeError: CustomGameProfile cannot inherit from final class GameProfile`.
    O `GameProfile` virou `final` na 26.x, e a biblioteca `dough` (pacote `skins`) herda dele
    para montar as cabeças personalizadas. Acontece em `SlimefunUtils.getCustomHead`.
  - `MinecraftVersion` não reconhece "26.3" e cai em "Unknown".
- Próximo teste útil: Folia **1.20.6** ou **1.21.x**, para validar o port sem os problemas da 26.x.

**Pendências conhecidas (próximas etapas)**
- **Suporte à 26.x**: trocar o `PlayerSkin`/`CustomGameProfile` da `dough` pela API de perfil
  do Paper (`Bukkit.createProfile` + `PlayerProfile.setProperty("textures", ...)`) e ensinar o
  `MinecraftVersion` a reconhecer a numeração 26.x.
- `TickerTask`: o laço continua numa thread async. Tickers síncronos já rodam na
  região certa; os **assíncronos** ainda mexem em blocos fora da região (etapa 3).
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
- Servidor de teste na pasta `run/` (ignorada pelo git): `folia.jar` de
  https://papermc.io/downloads/folia, plugin em `run/plugins/`.
- `java -Xmx4G -jar folia.jar --nogui`

## Puxar atualizações do Slimefun original
```
git fetch upstream
git merge upstream/master
```
