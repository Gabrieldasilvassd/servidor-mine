# Evolução do projeto

Tudo o que mudou, do mais novo para o mais antigo. Detalhes técnicos de cada etapa em
[PORT-FOLIA.md](PORT-FOLIA.md); addons em [ADDONS.md](ADDONS.md).

## [Em andamento] — 06/12/2026

### Launcher
- **Launcher v2.0**: abas Console, Jogadores (mensagem, OP, expulsar), Backups (fazer, restaurar com backup de
  segurança, apagar para a Lixeira) e Ajustes; RAM, CPU, tempo ligado e jogadores no topo; religa sozinho se o servidor
  cair; backup ao desligar; bandeja com avisos; histórico de comandos; confere Java 25, EULA e porta antes de ligar; uma
  janela só; flags de memória recomendadas (Aikar). Corrigido: o primeiro comando digitado chegava com um BOM e o servidor
  recusava. Testado com um programa que liga, comanda, desliga, faz backup e restaura o servidor de testes (17/17).
- **`tools/launcher/ServidorMine.exe`**: launcher do servidor para Windows no estilo Minecraft. Liga, desliga e reinicia o
  servidor (salvando), mostra o console com cores e recebe comandos, lista os jogadores online, faz backup em zip e abre
  o Minecraft para jogar. Feito em C# com o compilador que já vem no Windows (`compilar.ps1`).

### Servidor
- `PLUGINS.md`: lista de plugins comuns que rodam no Folia 26.3 (LuckPerms, VaultUnlocked, WorldGuard, EssentialsC,
  HuskHomes, Geyser...), o que não roda (EssentialsX, Vault, GriefPrevention, Dynmap) e o que usar no lugar.

### Addons
- **FastMachines** portado (**27 de 28**, 5823 itens com o Slimefun, testados juntos no Folia 26.3): o único em Kotlin +
  Gradle; GuizhanLib 2.5.0 com o `Scheduler` trocado pela versão Folia; menu de cada máquina atualizado na região dela.
  Só falta o DracFun, que não tem código-fonte público.
- **SlimeTinker e Networks** portados (**26 de 28**, 5801 itens com o Slimefun, testados juntos no Folia 26.3).
  SlimeTinker passou a usar a nossa InfinityLib e ganhou um `FoliaRunnable`; corrigido um bug da base (traits do Supreme
  sem textura derrubavam o addon). Networks reindexa os chunks na região de cada um e remove hologramas pela thread dona.
- **Slimefun:** `BlockStorage.getLocations(Chunk)` (API do Slimefun 6 usada pelo Networks).
- **SefiLib** portada (`libs/SefiLib`); **Cultivation e SlimeFrame** portados (**24 de 28**, 4362 itens com o Slimefun,
  testados juntos no Folia 26.3). Cultivation limpa displays órfãos na região do chunk que carrega (sem varredura global
  ao ligar) e o `removeEntities` exige raio; SlimeFrame embute ACF e CustomBlockData (que já sabe rodar no Folia).
- **Supreme e FNAmplifications** portados (**22 de 28**, 2783 itens com o Slimefun, testados juntos no Folia 26.3).
  Supreme embute InfinityLib e GuizhanLib 0.9.0. FNAmplifications ganhou um `FoliaRunnable` (timer no scheduler de uma
  entidade âncora) no lugar do `BukkitRunnable` das armas arremessadas, tocha, guardião e Air Strider; gemas e cajados
  no scheduler do jogador; altares na região; todo `teleport` virou `teleportAsync`.
- **SMG, ElementManipulation, FluffyMachines e DynaTech** portados (**20 de 28**, 2080 itens com o Slimefun, testados juntos
  no Folia 26.3). Tarefas por jogador/bloco; ExtraUtils embutida (FluffyMachines, DynaTech); **Dimensional Home do DynaTech
  desativado** (o Folia não deixa plugins criarem mundos). SMG e ElementManipulation tinham port da DrakesCraft afinal.
- **Slimefun:** SlimefunItemStack.item() para compatibilidade com a API do Slimefun 6 usada pelos ports da DrakesCraft.
- **MobCapturer e GeneticChickengineering** portados (**16 de 28**, 1761 itens e 351 pesquisas com o Slimefun, testados
  juntos no Folia 26.3). MobCapturer ficou sem GuizhanLib (só usava duas classes) e trata Slime/Magma Cube pelo tipo
  concreto (no 26.x MagmaCube não herda mais de Slime). GeneticChickengineering embute a GuizhanLib 1.8.1 com o
  Scheduler dela trocado por uma versão Folia; sons das máquinas na região delas.
- **FoxyMachines e InfinityExpansion** portados (**14 de 28**, 1579 itens e 348 pesquisas com o Slimefun, testados juntos
  no Folia 26.3): blocos fantasmas, mobs e missões processados no scheduler de cada entidade/jogador; domos montados na
  região de cada um; RustNativeBridge removido (FoxyMachines). Reator, mesa infinita, storage e escavadeira nos
  schedulers certos; reator e painel infinito fora do FlexItemGroup (InfinityExpansion).
- **Slimefun:** getRecipeOutput() volta a devolver SlimefunItemStack no 26.x (receitas de addons faziam cast e quebravam).
- preparar-addon.ps1 -Repos para repositórios Maven extras.
- **InfinityLib** portada para Folia (`libs/InfinityLib`): `Scheduler` com versões global, por região, por entidade
  e assíncrona; cada addon embute e renomeia a biblioteca (`preparar-addon.ps1 -InfinityLib`).
- **SimpleUtils** portado com ela (**12 de 28**, 402 itens, testados juntos no Folia 26.3).
- **TranscEndence e LiteXpansion** portados (**11 de 28**, 398 itens, testados juntos no Folia 26.3): tarefas por
  jogador, efeitos e animações nos schedulers certos, registro concorrente (TranscEndence); métricas removidas, nerf
  no scheduler global, ExtraUtils embutida (LiteXpansion).
- **FoxyMachines** preparado, aguarda a InfinityLib. **FastMachines** é Kotlin + GuizhanLib, fica para depois.
- `preparar-addon.ps1` também troca as cabeças da dough pelo `HeadUtils` automaticamente.
- **ExtraTools, Liquid, FlowerPower e SlimeHUD** portados (**9 de 28**, 300 itens, testados juntos no Folia 26.3):
  HUD de cada jogador no scheduler dele (SlimeHUD); Recall Charm com `teleportAsync` e Experience Cauldron
  na região certa (FlowerPower); **Liquid** não ligava na 26.x (dois metais com o mesmo ID `MOLTEN_UNKNOWN`,
  por causa do nome `unknown` da dough), corrigido com `SlimefunUtils.getItemName` (SFCalc também).
- **SimpleUtils** trazido, aguarda a InfinityLib (a mesma do InfinityExpansion).
- `preparar-addon.ps1` troca `ItemUtils.getItemName` pelo helper corrigido automaticamente.
- **SoulJars, ElectricSpawners, SFCalc e HotbarPets** portados (**5 de 28**, 202 itens, testados juntos no Folia 26.3):
  cabeças pelo `HeadUtils` (ElectricSpawners, HotbarPets); tarefa dos pets por jogador e efeitos nos schedulers
  da entidade (HotbarPets); cálculo no scheduler assíncrono e sem relatório de erro externo (SFCalc).
- **MobCapturer** trazido, ainda não compila (Lombok, GuizhanLib modificada pela DrakesCraft, API 26.x).
- `tools/preparar-addon.ps1`: faz a parte mecânica do port e lista o que falta portar à mão.
- **SlimyTreeTaps** portado para Folia + 26.3 (1 de 28): carrega, 14 itens, sem erros.
  Base DrakesCraft; Magical Mirror com `teleportAsync` e resultado na thread do jogador; sem auto-updaters.
- `ADDONS.md`: painel dos 28 addons com autor original, fonte, base do port, status e receita do port.
- Levantamento: 26 dos 28 já têm port para Minecraft 26.x (DrakesCraft, Paper); 5 têm referência de Folia
  (Allync); ElementManipulation só tem o original; DracFun não tem código-fonte público.

### Corrigido (achado jogando)
- **Menu de idiomas do guia** dava `ClassCastException` (`SlimefunItemStack` → `CraftItemStack`) na 26.x:
  o `clone()` do `SlimefunItemStack` agora devolve uma cópia comum. Primeiro bug achado com jogador no servidor.

### Compatibilidade
- `Slimefun.runSync(Runnable)` voltou a devolver `BukkitTask` (sempre `null` no Folia): addons já compilados
  contra o Slimefun oficial não quebram mais com `NoSuchMethodError`.

### Folia (auditoria)
- Sem teleporte síncrono: holograma, Infused Hopper, Teleposition Scroll, Pickaxe of the Seeker,
  Infused Magnet usam `teleportAsync`.
- **Grappling Hook**: o puxão roda na thread do jogador (a flecha pode estar em outra região);
  flecha e morcego removidos cada um no scheduler da própria entidade.
- **Armaduras** (radiação, capacete solar, arco-íris...): cada jogador processado na thread dele.
- `onDisable` só fecha inventários que a thread atual pode tocar.

### Testes
- `tools/testar-no-folia.ps1`: baixa o Folia, monta máquinas com energia e cargo e diz PASSOU/FALHOU;
  porta própria (25570) para não brigar com o servidor de jogo.
- Cenários reais: gerador a carvão por cargo, reinício no meio do trabalho, chunk descarregado e recarregado,
  12 máquinas em 3 regiões em paralelo.

### GitHub
- README com selos, sumário e painel; `CONTRIBUTING.md`; templates de issue; labels; milestone
  "Servidor jogável"; issues #2–#7.

## [0.6.0-alpha] — 05/12/2026 · [release](https://github.com/Gabrieldasilvassd/servidor-mine/releases/tag/v0.6.0-alpha)

Primeira versão de teste. Roda no **Folia 26.3** (Java 25) e no **Folia 1.21.11** (Java 21).

- **Etapa 5 — dados compartilhados seguros:** dados de cada bloco, chunks, jogadores, reatores, mineradoras
  e altar em coleções concorrentes.
- **Etapa 4 — redes entre regiões:** energia e cargo só mexem nos nós da própria região
  (`Slimefun.isOwnedByCurrentRegion`).
- **Etapa 3 — máquinas por região:** o `tick()` de cada bloco roda na região dona do chunk.
- **Etapa 2 — Minecraft 1.21 e 26.x:** cabeças pela API do Bukkit (`HeadUtils`), versão "26.3" reconhecida,
  biomas por `Registry`, `clone()` sem `StackOverflowError`, Runa de Encantamento, nomes de itens.
- **Etapa 1 — schedulers do Folia:** `Slimefun.runSync` por local e por entidade; 22 usos diretos do
  scheduler e 62 `runSync` ancorados na região certa; `folia-supported: true`.
- Testado: minério → Fornalha Elétrica → cargo → Pulverizadora, 16/16 itens no 26.3 e no 1.21.11; 1786 testes.

## Início — 05/12/2026
- Repositório criado; Slimefun4 oficial (branch `master`) importado como base; `PORT-FOLIA.md` com o mapa do port.
