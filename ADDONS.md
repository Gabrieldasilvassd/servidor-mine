# Addons do Slimefun no Folia

Port dos addons que vamos usar no servidor, um por vez, para **Folia 26.3** e o **nosso Slimefun**.
Cada addon fica em `addons/<Nome>/` (branch [`port/addons`](https://github.com/Gabrieldasilvassd/servidor-mine/tree/port/addons/addons)) com a licença original e um `ORIGEM.md` dizendo de onde veio
e o que mudou. Fontes originais: [wiki oficial de addons](https://github.com/Slimefun/Slimefun4/wiki/Addons).

## 📊 Progresso

**`███████████████████░` 27 de 28 (96%)** · o que falta (DracFun) não tem código-fonte público

**Bibliotecas portadas:** [InfinityLib](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/libs/InfinityLib/ORIGEM.md) (usada por SimpleUtils, FoxyMachines, InfinityExpansion, ElementManipulation e Supreme), [SefiLib](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/libs/SefiLib/ORIGEM.md) (usada por Cultivation e Networks). · atualizado em 06/12/2026

| Status | Significado |
|---|---|
| ✅ | Portado e testado num Folia 26.3 de verdade (carrega, registra itens, sem erros) |
| 🎮 | Também testado jogando |
| 🔄 | Em andamento |
| ⬜ | A fazer |
| ⚠️ | Bloqueado (ver nota) |

| # | Addon | Autor original | Código original | Base do port | Status | Itens | Notas |
|---|---|---|---|---|---|---|---|
| 1 | SlimyTreeTaps | TheBusyBiscuit | [GitHub](https://github.com/TheBusyBiscuit/SlimyTreeTaps) | [Drake](https://github.com/SlimefunNewHorizons/SlimyTreeTaps-drake) `port-26x` | ✅ | 14 | [ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/SlimyTreeTaps/ORIGEM.md) |
| 2 | SoulJars | TheBusyBiscuit | [GitHub](https://github.com/TheBusyBiscuit/SoulJars) | [Drake](https://github.com/SlimefunNewHorizons/SoulJars-drake) | ✅ | | [ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/SoulJars/ORIGEM.md) |
| 3 | HotbarPets | TheBusyBiscuit | [GitHub](https://github.com/TheBusyBiscuit/HotbarPets) | [Drake](https://github.com/SlimefunNewHorizons/HotbarPets-drake) | ✅ | | [ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/HotbarPets/ORIGEM.md) |
| 4 | ElectricSpawners | TheBusyBiscuit | [GitHub](https://github.com/TheBusyBiscuit/ElectricSpawners) | [Drake](https://github.com/SlimefunNewHorizons/ElectricSpawners-drake) | ✅ | | [ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/ElectricSpawners/ORIGEM.md) |
| 5 | MobCapturer | TheBusyBiscuit | [GitHub](https://github.com/Slimefun-Addon-Community/MobCapturer) | [Drake](https://github.com/SlimefunNewHorizons/MobCapturer-drake) | ✅ | | sem GuizhanLib; Slime/Magma Cube compatíveis com o 26.x ([ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/MobCapturer/ORIGEM.md)) |
| 6 | SFCalc | Seggan | [GitHub](https://github.com/Seggan/SFCalc) | [Drake](https://github.com/SlimefunNewHorizons/SFCalc-drake) | ✅ | | sem relatório de erro externo ([ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/SFCalc/ORIGEM.md)) |
| 7 | SlimeHUD | SchnTgaiSpock | [GitHub](https://github.com/SchnTgaiSpock/SlimeHUD) | [Drake](https://github.com/SlimefunNewHorizons/SlimeHUD-drake) | ✅ | | HUD no scheduler do jogador ([ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/SlimeHUD/ORIGEM.md)) |
| 8 | ExtraTools | Sfiguz | [GitHub](https://github.com/Sfiguz7/ExtraTools) | [Drake](https://github.com/SlimefunNewHorizons/ExtraTools-drake) | ✅ | | [ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/ExtraTools/ORIGEM.md) |
| 9 | Liquid | Seggan | [GitHub](https://github.com/Seggan/Liquid) | [Drake](https://github.com/SlimefunNewHorizons/Liquid-drake) | ✅ | | LGPL-3.0; corrigido `MOLTEN_UNKNOWN` ([ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/Liquid/ORIGEM.md)) |
| 10 | SimpleUtils | Mooy1 | [GitHub](https://github.com/Mooy1/SimpleUtils) | [Drake](https://github.com/SlimefunNewHorizons/SimpleUtils-drake) | ✅ | | InfinityLib embutida ([ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/SimpleUtils/ORIGEM.md)) |
| 11 | FlowerPower | NCBPFluffyBear | [GitHub](https://github.com/NCBPFluffyBear/FlowerPower) | [Drake](https://github.com/SlimefunNewHorizons/FlowerPower-drake) | ✅ | | [ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/FlowerPower/ORIGEM.md) |
| 12 | FastMachines | ybw0014 | [GitHub](https://github.com/ybw0014/FastMachines) | [Drake](https://github.com/SlimefunNewHorizons/FastMachines-drake) | ✅ | | Kotlin + Gradle; GuizhanLib 2.5.0 com `Scheduler` Folia; tick na região ([ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/FastMachines/ORIGEM.md)) |
| 13 | TranscEndence | Sfiguz | [GitHub](https://github.com/Sfiguz7/TranscEndence) | [Drake](https://github.com/SlimefunNewHorizons/TranscEndence-drake) | ✅ | | 12 pontos de scheduler portados ([ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/TranscEndence/ORIGEM.md)) |
| 14 | LiteXpansion | J3fftw1, Walshy | [GitHub](https://github.com/Slimefun-Addon-Community/LiteXpansion) | [Drake](https://github.com/SlimefunNewHorizons/LiteXpansion-drake) | ✅ | | ExtraUtils embutida ([ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/LiteXpansion/ORIGEM.md)) |
| 15 | FoxyMachines | GallowsDove | [GitHub](https://github.com/GallowsDove/FoxyMachines) | [Drake](https://github.com/SlimefunNewHorizons/FoxyMachines-drake) | ✅ | | InfinityLib embutida; tarefas por entidade/jogador; `RustNativeBridge` removido (código morto) ([ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/FoxyMachines/ORIGEM.md)) |
| 16 | FluffyMachines | NCBPFluffyBear | [GitHub](https://github.com/NCBPFluffyBear/FluffyMachines) | [Drake](https://github.com/SlimefunNewHorizons/FluffyMachines-drake) + referência Folia: [Allync](https://github.com/AllyncID/FluffyMachines-Folia) | ✅ | | tarefas por jogador/bloco; ExtraUtils embutida ([ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/FluffyMachines/ORIGEM.md)) |
| 17 | GeneticChickengineering-Reborn | kii-chan-reloaded, ybw0014 | [GitHub](https://github.com/ybw0014/GeneticChickengineering-Reborn) | [Drake](https://github.com/SlimefunNewHorizons/GeneticChickengineering-Reborn-drake) + referência Folia: [Allync](https://github.com/AllyncID/GeneticChickenEngineering-Folia) | ✅ | | GuizhanLib 1.8.1 embutida com `Scheduler` Folia; sons na região da máquina ([ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/GeneticChickengineering/ORIGEM.md)) |
| 18 | FNAmplifications | FN_FAL113 | [GitHub](https://github.com/FN-FAL113/FN-FAL-s-Amplifications) | [Drake](https://github.com/SlimefunNewHorizons/FN-FAL-s-Amplifications-drake) | ✅ | | `FoliaRunnable` nas tarefas; gemas/cajados por jogador; altares na região ([ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/FNAmplifications/ORIGEM.md)) |
| 19 | SMG | waleks | [GitHub](https://github.com/waleks647/SMG) | [Drake](https://github.com/SlimefunNewHorizons/SMG-drake) | ✅ | | GPL-3.0; só limpeza ([ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/SMG/ORIGEM.md)) |
| 20 | Cultivation | Sefiraat / J3fftw | [GitHub](https://github.com/Sefiraat/Cultivation) | [Drake](https://github.com/SlimefunNewHorizons/Cultivation) | ✅ | | SefiLib + ACF embutidas; plantas na região ([ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/Cultivation/ORIGEM.md)) |
| 21 | SlimeFrame | VoperAD | [GitHub](https://github.com/VoperAD/SlimeFrame) | [Drake](https://github.com/SlimefunNewHorizons/SlimeFrame-drake) | ✅ | | ACF + CustomBlockData embutidas ([ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/SlimeFrame/ORIGEM.md)) |
| 22 | DynaTech | ProfElements | [GitHub](https://github.com/ProfElements/DynaTech) | [Drake](https://github.com/SlimefunNewHorizons/DynaTech-drake) + referência Folia: [Allync](https://github.com/AllyncID/DynaTech-Folia) | ✅ | | MIT; tarefas por jogador/bloco; **Dimensional Home desativado** (Folia não cria mundos) ([ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/DynaTech/ORIGEM.md)) |
| 23 | Supreme | RelativoBR | [GitHub](https://github.com/RelativoBR/Supreme) | [Drake](https://github.com/SlimefunNewHorizons/Supreme-Drake) + referência Folia: [Allync](https://github.com/AllyncID/Supreme-Folia) | ✅ | | InfinityLib + GuizhanLib 0.9.0 embutidas ([ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/Supreme/ORIGEM.md)) |
| 24 | ElementManipulation | lucasGithuber | [GitHub](https://github.com/lucasGithuber/Element-Manipulation) | [Drake](https://github.com/SlimefunNewHorizons/Element-Manipulation-drake) | ✅ | | InfinityLib embutida ([ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/ElementManipulation/ORIGEM.md)) |
| 25 | InfinityExpansion 2.0 | Mooy1 | [GitHub](https://github.com/Mooy1/InfinityExpansion) | [Drake](https://github.com/SlimefunNewHorizons/InfinityExpansion-drake) | ✅ | | InfinityLib embutida; reator e mesa infinita nos schedulers certos ([ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/InfinityExpansion/ORIGEM.md)) |
| 26 | SlimeTinker | Sefiraat | [GitHub](https://github.com/Sefiraat/SlimeTinker) | [Drake](https://github.com/SlimefunNewHorizons/SlimeTinker-drake) | ✅ | | nossa InfinityLib + ACF; tarefas por entidade/região ([ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/SlimeTinker/ORIGEM.md)) |
| 27 | Networks | Sefiraat | [GitHub](https://github.com/Sefiraat/Networks) | [Drake](https://github.com/SlimefunNewHorizons/NetworksV6-drake) + referência Folia: [Allync](https://github.com/AllyncID/Networks-Folia) | ✅ | | SefiLib + XSeries; reindexação por região; ver limite conhecido ([ORIGEM](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/addons/addons/Networks/ORIGEM.md)) |
| 28 | DracFun | Phoenix | só [Modrinth](https://modrinth.com/plugin/dracfun) | — | ⚠️ | | sem código-fonte público encontrado |

**Bases:** *Drake* = [SlimefunNewHorizons](https://github.com/SlimefunNewHorizons) (DrakesCraft Labs), já atualizado
para Minecraft 26.x no Paper (sem Folia). *Allync* = [AllyncID](https://github.com/AllyncID), adaptações para Folia
1.21.11, usadas só como referência (licença não declarada nos addons).

## Receita do port (o que se faz em cada addon)
1. Copiar o código da base para `addons/<Nome>/` (com `LICENSE`) e escrever o `ORIGEM.md`.
2. `pom.xml` próprio: `paper-api` + o nosso Slimefun (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`), ambos `provided`.
3. Trocar o que o Folia proíbe (ver [CONTRIBUTING.md](CONTRIBUTING.md#regras-do-folia-o-que-quebra-e-o-que-usar)):
   `BukkitScheduler`/`BukkitRunnable` → schedulers de região/entidade/global; `teleport` → `teleportAsync`;
   acesso a bloco/entidade de outra região → agendar na região dele.
4. Remover auto-updaters (baixariam outra build) e bStats antigo (não roda no Folia).
5. `plugin.yml`: `folia-supported: true`.
6. Compilar, ligar num Folia 26.3 com o Slimefun e conferir: carrega, registra os itens, sem erros.
7. Atualizar esta tabela e o [CHANGELOG.md](CHANGELOG.md).

**Atalho:** os passos 2, 4 e 5 o script `tools/preparar-addon.ps1 -Nome <Nome>` faz sozinho, e no fim lista as linhas do passo 3. Ele também troca `ItemUtils.getItemName` (dough, devolve "unknown" na 26.x) por `SlimefunUtils.getItemName` e as cabeças `PlayerHead`/`PlayerSkin` da dough pelo `HeadUtils`.

**Teste dos 27 juntos (06/12/2026):** Folia 26.3 com SlimyTreeTaps, SoulJars, ElectricSpawners, SFCalc, HotbarPets, ExtraTools, Liquid, FlowerPower, SlimeHUD, TranscEndence, LiteXpansion, SimpleUtils, FoxyMachines, InfinityExpansion, MobCapturer, GeneticChickengineering, SMG, ElementManipulation, FluffyMachines, DynaTech, Supreme, FNAmplifications, Cultivation, SlimeFrame, SlimeTinker, Networks e FastMachines: **5823 itens e 353 pesquisas** carregados (Slimefun + addons), sem erros.
