# Cultivation (port para Folia)

| | |
|---|---|
| Autor original | Sefiraat e J3fftw — https://github.com/Sefiraat/Cultivation |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/Cultivation, branch `port-26x`, commit `2409c04` |
| Licença | GPL-3.0 ([LICENSE](LICENSE)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- **SefiLib** (`libs/SefiLib`, `mvn install` antes) e **ACF** embutidas e renomeadas. A dough "crua"
  (`io.github.bakedlibs.dough`) virou a dough embutida no Slimefun, como a base fazia por relocação.
- Plantas e arbustos sem suporte, quebra do suporte: limpeza na região do bloco. Receitas dos aldeões: no scheduler do aldeão.
- Displays órfãos: limpos na região do chunk que carrega (`EntitiesLoadEvent`). **Sem varredura de todos os mundos ao
  ligar** (o Folia não deixa; não há chunks de spawn carregados antes dos plugins).
- Comando `/cultivation removeEntities` agora exige raio no Folia (não dá para ler as entidades de todos os mundos).
- Salvamento: na região global; escrita no `AsyncScheduler`.
- O jar a usar é `target/Cultivation-1.0.0-folia-shaded.jar`.
## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/Cultivation
mvn package
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com os outros 23 addons portados: 4362 itens e 351 pesquisas no total, sem erros. Ainda não testado jogando.
