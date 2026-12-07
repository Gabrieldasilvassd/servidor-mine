# FluffyMachines (port para Folia)

| | |
|---|---|
| Autor original | NCBPFluffyBear — https://github.com/NCBPFluffyBear/FluffyMachines |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/FluffyMachines-drake, branch `port-26x`, commit `10cb5cd` |
| Licença | GPL-3.0 ([LICENSE.txt](LICENSE.txt)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- Sem auto-updater e sem bStats. mcMMO continua opcional (só compilação); `commons-lang` 2.6 vem do próprio servidor.
- **ExtraUtils** (`LoreBuilderDynamic`, `Utils`, `Constants`) embutida como código, igual ao LiteXpansion.
- `Utils.runSync` agora recebe a entidade, o bloco ou o local e roda na thread dona (Dolly, Fireproof Rune, Alternate Elevator Plate).
- Paxel: a varredura continua global, mas o item de cada jogador é ajustado na thread dele; mapa de combate concorrente.
- Portable Charger: tarefa de carga no scheduler do jogador.
- Warp Pad: `teleportAsync`; Ender Chest nodes e elevador sem PaperLib (API do Paper direto).
## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/FluffyMachines
mvn package
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com os outros 19 addons portados: sem erros. Ainda não testado jogando.
