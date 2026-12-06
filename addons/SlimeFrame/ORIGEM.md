# SlimeFrame (port para Folia)

| | |
|---|---|
| Autor original | VoperAD — https://github.com/VoperAD/SlimeFrame |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/SlimeFrame-drake, branch `port-26x`, commit `6737151` |
| Licença | GPL-3.0 ([LICENSE](LICENSE)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- Sem auto-updater e sem bStats. ACF, CustomBlockData (que já sabe rodar no Folia), MorePersistentDataTypes,
  commons-math3 e maven-artifact embutidas e renomeadas. commons-lang 2 e 3 vêm do servidor; Geyser é opcional.
- Item Projector: giro na região do bloco; altura com `teleportAsync`.
- Monitor de armadura: o timer é assíncrono, mas o inventário e o congelamento de cada jogador são tratados na thread dele.
- Coolant Raknoids: partículas no scheduler de cada aranha; lista concorrente.
- Cabeças pelo `HeadUtils`.
## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/SlimeFrame
mvn package
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com os outros 23 addons portados: 4362 itens e 351 pesquisas no total, sem erros. Ainda não testado jogando.
