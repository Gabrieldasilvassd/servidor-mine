# FlowerPower (port para Folia)

| | |
|---|---|
| Autor original | NCBPFluffyBear — https://github.com/NCBPFluffyBear/FlowerPower |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/FlowerPower-drake, branch `port-26x`, commit `07c7f42` |
| Licença | GPL-3.0 ([LICENSE.txt](LICENSE.txt)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- Sem auto-updater e sem bStats.
- Recall Charm: `teleportAsync`; som e mensagem depois, na thread do jogador.
- Experience Cauldron: o item pronto cai depois de 1 s pelo scheduler da região do caldeirão (`Utils.runSync` agora recebe o local).

## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/FlowerPower
mvn package
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com os outros 8 addons portados (300 itens no total): ✅. Ainda não testado jogando.
