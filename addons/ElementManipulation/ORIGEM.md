# ElementManipulation (port para Folia)

| | |
|---|---|
| Autor original | lucasGithuber — https://github.com/lucasGithuber/Element-Manipulation |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/Element-Manipulation-drake, branch `port-26x`, commit `2f59a84` |
| Licença | GPL-3.0 ([LICENSE](LICENSE)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- Sem auto-updater e sem bStats.
- **InfinityLib** embutida e renomeada (`me.lucasgithuber.elementmanipulation.infinitylib`), a partir de `libs/InfinityLib`. Compila com Lombok.
- Portal Table: a animação de fabricação (4 etapas) roda no scheduler da região do bloco.
- `Heads.getAsSkin()/fromHashCode()` (dough) ficaram como estão: ninguém chama.
## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/ElementManipulation
mvn package
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com os outros 19 addons portados: sem erros. Ainda não testado jogando.
