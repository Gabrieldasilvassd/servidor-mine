# SlimyTreeTaps (port para Folia)

| | |
|---|---|
| Autor original | TheBusyBiscuit — https://github.com/TheBusyBiscuit/SlimyTreeTaps |
| Base deste port | DrakesCraft Labs (Minecraft 26.x) — https://github.com/SlimefunNewHorizons/SlimyTreeTaps-drake, branch `port-26x`, commit `0d4e465` |
| Licença | GPL-3.0 ([LICENSE](LICENSE)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`) em vez do `slimefun-core` da DrakesCraft.
- `plugin.yml`: `folia-supported: true`.
- **Magical Mirror**: `p.teleportAsync(...)` nativo do Paper (o `PaperLib` não existe sem relocação no nosso Slimefun) e o resultado do teleporte (inventário, título) roda na thread do jogador.
- Removidos os **auto-updaters** (DrakesCraft e `GitHubBuildsUpdater`): baixariam outra build por cima desta.
- Removido o import do **bStats** (não usado; a versão 3.0.2 não roda no Folia).

## Compilar
```powershell
# na raiz do repositório, uma vez (instala o nosso Slimefun no Maven local)
mvn install -DskipTests
cd addons/SlimyTreeTaps
mvn package   # -> target/SlimyTreeTaps-1.0.0-folia.jar
```

## Testado
Folia 26.3 (Java 25), 06/12/2026: carrega, registra **14 itens**, aparece em `/sf versions`, sem erros.
Ainda não testado jogando (Tree Tap nas árvores, Rubber Factory, Magical Mirror).
