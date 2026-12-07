# SoulJars (port para Folia)

| | |
|---|---|
| Autor original | TheBusyBiscuit — https://github.com/TheBusyBiscuit/SoulJars |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/SoulJars-drake, branch `main`, commit `fbee000` |
| Licença | GPL-3.0 ([LICENSE](LICENSE)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- Sem auto-updater e sem bStats.
- Nada mais precisou mudar: não usa scheduler nem teleporte.

## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/SoulJars
mvn package   # -> target/SoulJars-1.0.0-folia.jar
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com SlimyTreeTaps, SoulJars, ElectricSpawners, SFCalc e HotbarPets (202 itens dos 5): ✅ carrega junto com os outros addons, sem erros. Ainda não testado jogando (matar mob com a jarra).
