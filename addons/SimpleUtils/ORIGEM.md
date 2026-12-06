# SimpleUtils (port para Folia)

| | |
|---|---|
| Autor original | Mooy1 — https://github.com/Mooy1/SimpleUtils |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/SimpleUtils-drake, branch `port-26x`, commit `d63590a` |
| Licença | GPL-3.0 ([LICENSE](LICENSE)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- Sem auto-updater e sem bStats; removido `src/test`.
- **Ainda não compila**: depende da **InfinityLib** (`dev.drake.infinitylib`), a mesma biblioteca do InfinityExpansion. Ela será portada para o Folia uma vez e usada nos dois.
- Elevator: o teleporte ainda é síncrono, falta trocar por `teleportAsync`.

## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/SimpleUtils
mvn package
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com os outros 8 addons portados (300 itens no total): 🔄 em andamento: aguardando a InfinityLib. Ainda não testado jogando.
