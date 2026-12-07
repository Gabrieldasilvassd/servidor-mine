# Networks (port para Folia)

| | |
|---|---|
| Autor original | Sefiraat — https://github.com/Sefiraat/Networks |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/NetworksV6-drake, branch `port-26x`, commit `e47aca5` |
| Licença | GPL-3.0 ([LICENSE](LICENSE)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun**; `plugin.yml` com `folia-supported: true`. No Slimefun entrou
  `BlockStorage.getLocations(Chunk)` (API do Slimefun 6 que o Networks usa).
- **SefiLib** (`libs/SefiLib`) e **XSeries 13.7.1** embutidas e renomeadas (a base usava 13.8.0, que não está no Maven
  Central). Integrações compiladas contra os nossos ports (InfinityExpansion, SlimeHUD); WildChests opcional.
  A integração com o Netheopoiesis foi tirada do build, como na base (não há port 26.x dele).
- Reindexação de chunks (ao ligar e no comando de reparo): cada chunk é reindexado **na região dele**, em vez de varrer
  todos os mundos de uma thread. Carregamento de chunk: na região do chunk.
- HUD da barra de ação: por jogador. Anti-dupe dos controladores e registro de plugins: região global. Espelho SQL: async.
- Hologramas: removidos pela thread dona da entidade (ou agendados nela). Quantum Workbench: checa a região do bloco
  (o `isPrimaryThread` nunca é verdade no Folia).

## Limite conhecido
Uma rede é montada pelo controlador na região dele. Redes contínuas em área carregada ficam numa região só (o Folia
junta regiões vizinhas), mas uma rede espalhada por áreas muito distantes pode não ser vista inteira. Testar jogando.
## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/Networks
mvn package
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com os outros 25 addons portados: 5801 itens e 351 pesquisas no total, sem erros. Ainda não testado jogando.
