# SMG — Simple Material Generators (port para Folia)

| | |
|---|---|
| Autor original | waleks — https://github.com/waleks647/SMG |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/SMG-drake, branch `port-26x`, commit `469357e` |
| Licença | GPL-3.0 ([LICENSE](LICENSE)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- Sem auto-updater e sem bStats. Os geradores rodam no ticker do Slimefun (já por região); não precisou de mais nada.
## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/SMG
mvn package
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com os outros 19 addons portados: sem erros. Ainda não testado jogando.
