# Supreme (port para Folia)

| | |
|---|---|
| Autor original | RelativoBR, Especttra, WilianSantosBR e Mynothauro — https://github.com/RelativoBR/Supreme |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/Supreme-Drake, branch `port-26x`, commit `a83c8ff` |
| Licença | GPL-3.0 ([LICENSE](LICENSE)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- Sem auto-updater e sem bStats.
- **InfinityLib** embutida e renomeada (`...supreme.infinitylib`); **GuizhanLib 0.9.0** (JitPack) embutida e renomeada
  (`...supreme.libs.guizhanlib`): só tradução e utilitários de texto, o `Scheduler` dela não é usado.
- Removida a anotação `@Async` do Spring (não fazia nada fora de uma aplicação Spring).
- Devolução de itens das máquinas, sons dos fabricadores multibloco e busca de animais do gerador de mobs: na região do bloco.
- `commons-lang` 2.6 vem do servidor; PaperLib trocada pela API do Paper.
- O jar a usar é `target/Supreme-1.0.0-folia-shaded.jar`.
## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/Supreme
mvn package
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com os outros 21 addons portados: 2783 itens e 351 pesquisas no total, sem erros. Ainda não testado jogando.
