# FN-FAL's Amplifications (port para Folia)

| | |
|---|---|
| Autor original | FN_FAL113 — https://github.com/FN-FAL113/FN-FAL-s-Amplifications |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/FN-FAL-s-Amplifications-drake, branch `main`, commit `427fb5a` |
| Licença | GPL-3.0 ([LICENSE](LICENSE)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- Sem auto-updater e sem bStats. Vault continua opcional (só compilação).
- `utils/FoliaRunnable`: substitui o `BukkitRunnable` das tarefas (arma arremessada e retorno, tocha arremessável, guardião,
  Air Strider). O timer roda no scheduler de uma entidade âncora: o armor stand da arma/tocha, o zumbi guardião, o jogador.
- Gemas (Awaken, Lifesteal, Smoke Criminal, Damnation), cajados (Air Strider, Invisibility) e o comando de teste: no
  scheduler do jogador/vítima/armor stand. Invisibilidade: esconder/mostrar roda na thread de cada jogador que vê.
- Altares e fabricadores multibloco, tocha, enxada e escada automática: na região do bloco. Orient Pearl: na montaria.
- Todo `teleport` virou `teleportAsync`; PaperLib trocada pela API do Paper; mapas por jogador concorrentes.
- Tarefa de armadura: o timer é assíncrono, mas o inventário de cada jogador é lido na thread dele.
- `VersionedMaterial`: o parse da versão quebrava com `26.3.build.30`; usa `Material.SHORT_GRASS` direto (API 1.21+).
## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/FNAmplifications
mvn package
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com os outros 21 addons portados: 2783 itens e 351 pesquisas no total, sem erros. Ainda não testado jogando.
