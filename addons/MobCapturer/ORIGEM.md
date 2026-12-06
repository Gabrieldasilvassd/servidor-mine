# MobCapturer (port para Folia)

| | |
|---|---|
| Autor original | TheBusyBiscuit — https://github.com/Slimefun-Addon-Community/MobCapturer |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/MobCapturer-drake, branch `port-26x`, commit `01a0410` |
| Licença | MIT ([LICENSE](LICENSE)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- Sem auto-updaters e sem bStats; removido `src/runtime-test` (probe de teste da DrakesCraft que desliga o servidor).
- **Sem GuizhanLib**: só usava duas coisas dela. `EntityTypeX` virou `EntityType` (API 1.21+) e `MinecraftVersionUtil`
  virou uma classe local (`utils/MinecraftVersionUtil`), que lê `1.21.x` ou `26.x` do servidor.
- Slime/Magma Cube: no 26.x `MagmaCube` não herda mais de `Slime` (os dois são `AbstractCubeMob`, que não existe na
  API 1.21). O tamanho é lido/gravado pelo tipo concreto, o que funciona no 1.21 e no 26.x.
- Compila com Lombok. Captura e soltura rodam nos eventos (já na região certa); não usa scheduler.

## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/MobCapturer
mvn package
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com os outros 15 addons portados: 1761 itens e 351 pesquisas, sem erros. Ainda não testado jogando.