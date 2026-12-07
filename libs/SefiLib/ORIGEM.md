# SefiLib (port para Folia)

| | |
|---|---|
| Autor original | Sefiraat — https://github.com/Sefiraat/SefiLib |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/SefiLib, branch `port-26x`, commit `fd1ea3b` |
| Licença | GPL-3.0 ([LICENSE](LICENSE)), mantida |

Biblioteca, não plugin: cada addon que usa (Cultivation; depois Networks) a embute com maven-shade e relocação.

## O que mudou aqui
- `pom.xml` próprio: `servidor-mine.libs:sefilib:0.3.2-folia`, compila contra paper-api 1.21.11 e o nosso Slimefun.
- `DisplayGroup`: mover o grupo de displays usa `teleportAsync` (o Folia recusa `teleport`).
- O resto da biblioteca não agenda tarefas.

## Instalar no Maven local
```powershell
cd libs/SefiLib
mvn install
```