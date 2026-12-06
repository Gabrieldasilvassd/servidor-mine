# SlimeTinker (port para Folia)

| | |
|---|---|
| Autor original | Sefiraat — https://github.com/Sefiraat/SlimeTinker |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/SlimeTinker-drake, branch `port-26x`, commit `6bd8635` |
| Licença | GPL-3.0 ([LICENSE](LICENSE)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- Usava a InfinityLib original do Mooy1 (`io.github.mooy1.infinitylib`): agora a nossa (`libs/InfinityLib`, mesma API),
  embutida e renomeada. ACF embutida e renomeada. A dough "crua" virou a dough do Slimefun.
- `utils/FoliaRunnable` no lugar do `BukkitRunnable`: tarefas dos eventos rodam na entidade (Kingsman no jogador,
  lobo invocado no lobo) ou na região do bloco (redstone falso, magma).
- Efeitos, rastro e armadura quebrada: o timer é global, mas cada jogador é tratado na thread dele.
- Todo `teleport` virou `teleportAsync`.
- **Bug da base corrigido**: com o Supreme instalado, os traits dele não tinham textura (`"error"`) e derrubavam o
  SlimeTinker ao ligar; agora usam a textura padrão.
## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/SlimeTinker
mvn package
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com os outros 25 addons portados: 5801 itens e 351 pesquisas no total, sem erros. Ainda não testado jogando.
