# Port do Slimefun para o Folia

Base: Slimefun4 oficial (`upstream/master`, GPL-3.0). Este projeto continua GPL-3.0:
se distribuirem o .jar, o código-fonte tem que ir junto.

## Por que quebra no Folia
O Folia não tem "thread principal". Cada região do mundo roda numa thread própria e
o `BukkitScheduler` (`Bukkit.getScheduler()`, `runTask*`, `BukkitRunnable`) lança
`UnsupportedOperationException`. Mexer num bloco/entidade fora da thread da região dele quebra.

Troca correspondente:
| Bukkit | Folia |
|---|---|
| tarefa global (save, timers) | `Bukkit.getGlobalRegionScheduler()` |
| tarefa num bloco/chunk | `Bukkit.getRegionScheduler().run(plugin, location, ...)` |
| tarefa num jogador/entidade | `entity.getScheduler().run(plugin, ...)` |
| async | `Bukkit.getAsyncScheduler()` |

## Mapa do trabalho (contado no código)
1. **Scheduler direto** (22 usos em 12 arquivos): `Slimefun.java`, `TickerTask`,
   `AutoSavingService`, `AbstractPlayerTask`, `AbstractArmorTask`, `HologramsService`,
   `ElytraImpactListener`, `IntegrationsManager`, `ThreadService`, `GitHubService/Task`,
   `AsyncRecipeChoiceTask`.
2. **`Slimefun.runSync(...)`** (64 usos em 44 arquivos): trocar por um helper que
   recebe a `Location`/entidade e agenda na região certa.
3. **`TickerTask`** (o coração: máquinas, geradores, energia): hoje tica todos os
   blocos numa thread só. No Folia cada bloco tem que ticar na região dele.
4. **Redes de energia e cargo**: atravessam regiões. É a parte mais difícil.
5. **`BlockStorage`** (73 arquivos usam): mapas compartilhados, precisam ser thread-safe.
6. **Biblioteca `dough`**: também usa o scheduler do Bukkit por dentro, conferir.
7. `plugin.yml`: adicionar `folia-supported: true` no fim.

Ordem sugerida: 7 → 1 → 2 (servidor liga) → 3 → 5 → 4.

## Dividir entre os dois
Cada um pega um número do mapa, cria uma branch (`port/ticker-task`, `port/run-sync`...)
e abre um Pull Request para a `main`. Não mexam no mesmo arquivo ao mesmo tempo.

## Compilar e testar
- JDK 21 (https://adoptium.net) e Maven.
- `mvn package` → o jar sai em `target/`.
- Servidor de teste na pasta `run/` (ignorada pelo git): `folia.jar` de
  https://papermc.io/downloads/folia, plugin em `run/plugins/`.
- `java -Xmx4G -jar folia.jar --nogui`

## Puxar atualizações do Slimefun original
```
git fetch upstream
git merge upstream/master
```
