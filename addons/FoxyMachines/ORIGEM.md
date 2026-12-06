# FoxyMachines (port para Folia)

| | |
|---|---|
| Autor original | GallowsDove — https://github.com/GallowsDove/FoxyMachines |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/FoxyMachines-drake, branch `port-26x`, commit `32e9bb1` |
| Licença | GPL-3.0 ([LICENSE](LICENSE)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- Sem auto-updater e sem bStats.
- **InfinityLib** embutida e renomeada (`me.gallowsdove.foxymachines.infinitylib`), a partir de `libs/InfinityLib` (portada para Folia). Compila com Lombok e AuraSkills API 2.3.12 (opcional no servidor).
- **Removido `cl/drakescraft/addon/bridge/RustNativeBridge.java`**: código morto da base DrakesCraft (carregava uma biblioteca nativa qualquer, sem binário e sem ninguém chamando).
- Encantamentos que o nosso `VersionedEnchantment` não tem (LOOTING, RESPIRATION, FEATHER_FALLING, POWER, INFINITY) usam `Enchantment` direto.
- Tarefas periódicas: `GhostBlockTask`, `MobTicker` e `QuestTicker` continuam no scheduler global, mas cada bloco fantasma, mob e jogador é processado no scheduler da própria entidade.
- Forcefield Dome: cada domo é montado na região dele; caches de blocos/mobs são concorrentes.
- Varinhas, Chunk Loader, Unbreakable Rune, Headless Horseman e espadas: tarefas na região do bloco ou no scheduler da entidade; blocos fantasmas usam `teleportAsync`.
- Não alterado: `ForcefieldDome.domeLocations` continua `ArrayList` (só é mexido no carregamento e ao colocar/quebrar domos).

## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/FoxyMachines
mvn package
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com os outros 12 addons portados: liga e desliga sem erros. Ainda não testado jogando (domos, mobs customizados e missões).