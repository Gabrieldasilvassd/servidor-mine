# MobCapturer (port para Folia)

| | |
|---|---|
| Autor original | TheBusyBiscuit — https://github.com/Slimefun-Addon-Community/MobCapturer |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/MobCapturer-drake, branch `port-26x`, commit `01a0410` |
| Licença | MIT ([LICENSE](LICENSE)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- Sem auto-updaters e sem bStats.
- Removido `src/runtime-test` (probe de teste da DrakesCraft que desliga o servidor).
- **Ainda não compila**: precisa de Lombok, da GuizhanLib (versão modificada pela DrakesCraft, `2.6.1-DRAKE-PATCHED`, que tem de ir dentro do jar) e da API do Paper 26.x (`AbstractCubeMob`).

## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/MobCapturer
mvn package   # -> target/MobCapturer-1.0.0-folia.jar
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com SlimyTreeTaps, SoulJars, ElectricSpawners, SFCalc e HotbarPets (202 itens dos 5): 🔄 em andamento: falta resolver as dependências acima.
