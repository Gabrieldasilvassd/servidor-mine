# ExtraTools (port para Folia)

| | |
|---|---|
| Autor original | Sfiguz7 — https://github.com/Sfiguz7/ExtraTools |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/ExtraTools-drake, branch `port-26x`, commit `7bab962` |
| Licença | MIT ([LICENSE](LICENSE)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- Sem auto-updater e sem bStats.
- Nada mais precisou mudar.

## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/ExtraTools
mvn package
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com os outros 8 addons portados (300 itens no total): ✅. Ainda não testado jogando.
