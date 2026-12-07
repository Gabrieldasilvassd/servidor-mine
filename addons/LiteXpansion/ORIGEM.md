# LiteXpansion (port para Folia)

| | |
|---|---|
| Autor original | J3fftw1, Walshy — https://github.com/Slimefun-Addon-Community/LiteXpansion |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/LiteXpansion-drake, branch `port-26x`, commit `6b16916` |
| Licença | GPL-3.0 ([LICENSE](LICENSE)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- Sem bStats: removidos `MetricsService` e o envio forçado por reflexão.
- "Nerf" de itens de outros addons no scheduler global (só mexe no registro do Slimefun).
- Remoção passiva de energia: cada jogador processado na thread dele.
- Cabeças pelo `HeadUtils`.
- **ExtraUtils** (biblioteca do mesmo autor, GPL-3.0, base `SlimefunNewHorizons/ExtraUtils-drake` `port-26x` `37df754`) vem junto em `dev/j3fftw/extrautils` (o original a embutia no jar); licença em `LICENSE-ExtraUtils`.

## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/LiteXpansion
mvn package
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com os outros addons portados (11 addons, 398 itens): ✅. Ainda não testado jogando.
