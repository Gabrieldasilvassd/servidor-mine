# GeneticChickengineering Reborn (port para Folia)

| | |
|---|---|
| Autor original | kii-chan-reloaded (GeneticChickengineering) e ybw0014 (Reborn) — https://github.com/ybw0014/GeneticChickengineering-Reborn |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/GeneticChickengineering-Reborn-drake, branch `port-26x`, commit `75d1f5b` |
| Licença | GPL-3.0 ([LICENSE](LICENSE)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- Sem auto-updater e sem bStats; removido `src/test`.
- **GuizhanLib 1.8.1** (oficial, Maven Central) embutida e renomeada (`...gcereborn.libs.guizhanlib`), como na base.
  A classe `Scheduler` dela usa o BukkitScheduler e derrubava o addon no Folia: o arquivo
  `src/main/java/net/guizhanss/guizhanlib/slimefun/addon/Scheduler.java` é uma versão Folia (global/async) com a
  mesma API, e o maven-shade usa ela no lugar da original.
- Sons das máquinas (Bio Cloning Vat, Excitation Chamber, Genetic Sequencer, Mutagenic Splicer, Private Coop) na
  região da máquina.
- Relatório do profiler interno no `AsyncScheduler` (era `BukkitRunnable`).
- Removido o teste `PaperLib.isPaper()` (Folia é sempre Paper).
- StackMob e WildStacker continuam opcionais (só compilação).

## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/GeneticChickengineering
mvn package
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com os outros 15 addons portados: 64 galinhas registradas, 1761 itens e 351 pesquisas no total, sem erros. Ainda não testado jogando.