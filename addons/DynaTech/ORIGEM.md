# DynaTech (port para Folia)

| | |
|---|---|
| Autor original | ProfElements — https://github.com/ProfElements/DynaTech |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/DynaTech-drake, branch `port-26x`, commit `f36298e` |
| Licença | MIT ([LICENSE](LICENSE)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- Sem auto-updater e sem bStats. **Compilar com JDK 25** (o código continua `release 21`): os jars do ExoticGarden e do
  Gastronomicon da DrakesCraft, usados só para compilar as integrações opcionais, são Java 25.
- Integração com o InfinityExpansion compilada contra o **nosso** port (`mvn install` em `addons/InfinityExpansion`).
- **ExtraUtils** (`LoreBuilderDynamic`, `Utils`, `Constants`) embutida como código. Cabeças pelo `HeadUtils`.
- `DynaTech.runSync`: versões por bloco/local/entidade; sem âncora = região global (só o Weather Controller, porque o clima
  do mundo é da região global no Folia).
- Item Bands e Angel Gem: o timer é global, mas cada jogador é lido/alterado na thread dele.
- **Dimensional Home desativado**: o Folia não deixa plugins criarem mundos. O DynaTech só avisa no log e o item avisa o jogador.
## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/DynaTech
mvn package
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com os outros 19 addons portados: sem erros. Ainda não testado jogando.
