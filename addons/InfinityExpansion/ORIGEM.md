# InfinityExpansion (port para Folia)

| | |
|---|---|
| Autor original | Mooy1 — https://github.com/Mooy1/InfinityExpansion |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/InfinityExpansion-drake, branch `port-26x`, commit `16605c9` |
| Licença | GPL-3.0 ([LICENSE](LICENSE)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- Sem auto-updater e sem bStats; removido `src/test`.
- **InfinityLib** embutida e renomeada (`com.github.drakescraft_labs.infinityexpansion.infinitylib`), a partir de `libs/InfinityLib` (portada para Folia). Compila com Lombok.
- Guia da Mesa Infinita: menu aberto no scheduler do jogador.
- Infinity Reactor: pulso de radiação na região do reator, só para jogadores a até 8 blocos (antes varria o mundo todo); efeitos aplicados no scheduler de cada jogador.
- Star Generator (wither), Storage Unit (restaurar conteúdo) e Laser Excavator (partículas): na região do bloco.
- Vein Miner Rune: espera no scheduler do item jogado, efeito na região.
- Infinity Reactor e Infinite Panel estavam na categoria `INFINITY` (FlexItemGroup, onde o Slimefun não aceita itens); foram para `INFINITY_CHEAT`, como os outros itens da mesa.
- No nosso Slimefun: `SlimefunItem.getRecipeOutput()` voltou a devolver `SlimefunItemStack` no 26.x (as receitas da mesa e do Singularity Constructor faziam cast).

## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/InfinityExpansion
mvn package
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com os outros 13 addons portados: 1579 itens e 348 pesquisas carregados, sem erros. Ainda não testado jogando.