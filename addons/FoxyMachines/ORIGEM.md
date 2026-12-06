# FoxyMachines (port para Folia)

| | |
|---|---|
| Autor original | GallowsDove — https://github.com/GallowsDove/FoxyMachines |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/FoxyMachines-drake, branch `port-26x`, commit `32e9bb1` |
| Licença | GPL-3.0 ([LICENSE](LICENSE)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- Preparado pelo `tools/preparar-addon.ps1` (sem updaters/bStats, `folia-supported`).
- **Ainda não compila**: depende da **InfinityLib** (`dev.drake.infinitylib`), a mesma do SimpleUtils e do InfinityExpansion.
- Falta portar: `AbstractWand`, `ForcefieldDome` e `GhostBlockListener` (scheduler do Bukkit), `GhostBlockTask` (`BukkitRunnable`), teleporte do `GhostBlockListener`, `QuestTicker` (jogadores).

## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/FoxyMachines
mvn package
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com os outros addons portados (11 addons, 398 itens): 🔄 em andamento: aguardando a InfinityLib. Ainda não testado jogando.
