# FastMachines (port para Folia)

| | |
|---|---|
| Autor original | ybw0014 — https://github.com/ybw0014/FastMachines |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/FastMachines-drake, branch `main`, commit `afe2b67` |
| Licença | GPL-3.0 ([LICENSE](LICENSE)), mantida; as mudanças daqui seguem a mesma licença |

Único addon em **Kotlin + Gradle** (os outros são Java + Maven).

## O que mudou aqui
- `build.gradle.kts` reescrito: compila contra o **nosso Slimefun** e os nossos ports (SlimeHUD, InfinityExpansion,
  SlimeFrame) pelo `mavenLocal`; Java/Kotlin para 21; `folia-supported: true` no `plugin.yml` gerado; sem a tarefa de
  servidor de teste. Kotlin limitado à API 2.1 (a `kotlin-stdlib` baixada em runtime é a 2.1.10).
- Sem auto-updater e sem bStats (`MetricsBootstrap` removido).
- **GuizhanLib 2.5.0** embutida e renomeada; o `Scheduler` dela usa o BukkitScheduler, então
  `src/main/java/net/guizhanss/guizhanlib/slimefun/addon/Scheduler.java` é uma versão Folia com a mesma API
  (a mesma do GeneticChickengineering), e o shadow usa ela no lugar da original.
- Tick das máquinas: o timer continua assíncrono, mas o menu de cada máquina é lido/atualizado na região do bloco;
  mapa de máquinas concorrente.
- Leitor de receitas do InfinityExpansion aponta para a InfinityLib renomeada dentro do nosso InfinityExpansion.

## Compilar
```powershell
# uma vez: mvn install -DskipTests na raiz, e mvn install em addons/SlimeHUD, addons/InfinityExpansion, addons/SlimeFrame
cd addons/FastMachines
.\gradlew.bat shadowJar   # precisa de JDK 25 no JAVA_HOME -> build/libs/FastMachines-1.0.0-folia.jar
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com os outros 26 addons portados: 5823 itens e 353 pesquisas no total, sem erros.
Na primeira vez ele baixa a kotlin-stdlib do Maven Central (precisa de internet). Ainda não testado jogando.