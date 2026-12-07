# HotbarPets (port para Folia)

| | |
|---|---|
| Autor original | TheBusyBiscuit — https://github.com/TheBusyBiscuit/HotbarPets |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/HotbarPets-drake, branch `port-26x`, commit `12ac652` |
| Licença | GPL-3.0 ([LICENSE](LICENSE)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- Sem auto-updater e sem bStats.
- Tarefa dos pets (a cada 100 s): timer global, e cada jogador processado na thread dele.
- Pet porco e zumbi (`FoodListener`): efeitos no scheduler do jogador.
- TNT do pet creeper (`TNTListener`): marcador removido no scheduler da própria TNT.
- Texturas: `HeadUtils` no lugar do `PlayerSkin` da dough.

## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/HotbarPets
mvn package   # -> target/HotbarPets-1.0.0-folia.jar
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com SlimyTreeTaps, SoulJars, ElectricSpawners, SFCalc e HotbarPets (202 itens dos 5): ✅ carrega, sem erros. Ainda não testado jogando (pets na hotbar).
