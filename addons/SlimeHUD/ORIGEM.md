# SlimeHUD (port para Folia)

| | |
|---|---|
| Autor original | SchnTgaiSpock — https://github.com/SchnTgaiSpock/SlimeHUD |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/SlimeHUD-drake, branch `port-26x`, commit `2361dba` |
| Licença | GPL-3.0 ([LICENSE](LICENSE)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- HUD de cada jogador (`PlayerWAILA`): era `BukkitRunnable`, agora roda no scheduler do próprio jogador (acompanha ele entre regiões).
- Mapa de HUDs (`WAILAManager`) em `ConcurrentHashMap`: entradas e saídas acontecem em regiões diferentes.
- Removido `src/test` (testes da DrakesCraft com outras dependências).
- Compila com Lombok e PlaceholderAPI (opcional no servidor).

## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/SlimeHUD
mvn package
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com os outros 8 addons portados (300 itens no total): ✅. Ainda não testado jogando.
