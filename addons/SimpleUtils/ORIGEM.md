# SimpleUtils (port para Folia)

| | |
|---|---|
| Autor original | Mooy1 — https://github.com/Mooy1/SimpleUtils |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/SimpleUtils-drake, branch `port-26x`, commit `d63590a` |
| Licença | GPL-3.0 ([LICENSE](LICENSE)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- Sem auto-updater e sem bStats; removido `src/test`.
- **InfinityLib** embutida e renomeada (`...simpleutils.infinitylib`), a partir de `libs/InfinityLib` (portada para Folia).
- Sieve: o item sai depois de 2 s pelo scheduler da região do bloco.
- Workbench: atualização do menu na região do bloco.
- Elevator: `teleportAsync`.
- Compila com Lombok.

## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/SimpleUtils
mvn package
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com os outros 11 addons portados (402 itens no total): ✅. Ainda não testado jogando.
