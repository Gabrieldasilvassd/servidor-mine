# ElectricSpawners (port para Folia)

| | |
|---|---|
| Autor original | TheBusyBiscuit — https://github.com/TheBusyBiscuit/ElectricSpawners |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/ElectricSpawners-drake, branch `port-26x`, commit `dfcf992` |
| Licença | GPL-3.0 ([LICENSE](LICENSE)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- Sem auto-updater e sem bStats.
- Cabeça da categoria: `HeadUtils` (do nosso Slimefun) no lugar do `PlayerSkin` da dough, que quebra na 26.x.

## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/ElectricSpawners
mvn package   # -> target/ElectricSpawners-1.0.0-folia.jar
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com SlimyTreeTaps, SoulJars, ElectricSpawners, SFCalc e HotbarPets (202 itens dos 5): ✅ carrega, sem erros. Ainda não testado jogando (spawner elétrico com energia).
