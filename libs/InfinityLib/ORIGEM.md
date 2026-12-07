# InfinityLib (port para Folia)

Biblioteca (não é plugin) usada por **SimpleUtils**, **FoxyMachines** e **InfinityExpansion**.

| | |
|---|---|
| Autor original | Mooy1 — https://github.com/Mooy1/InfinityLib |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/DrakeInfinityLib, branch `port-26x`, commit `dee00a2` (pacote `dev.drake.infinitylib`) |
| Licença | GPL-3.0 ([LICENSE](LICENSE)) |

## O que mudou aqui
- **`Scheduler`** reescrito para o Folia:
  - `run`/`repeat` sem local → scheduler **global** (para log, registro, config; **não** mexe em bloco/entidade).
  - Novos `run(location|block, ...)` → região dona do bloco; `run(entity, ...)`/`repeat(intervalo, entity, ...)` → thread da entidade.
  - `runAsync`/`repeatAsync` → scheduler assíncrono do Paper. Atrasos mínimos de 1 tick.
- `ItemUtils.getItemName` da dough → `SlimefunUtils.getItemName` (`MultiGroup`, `CraftingBlock`).
- A classe `InfinityLib` era gerada por template no build original; aqui é fixa (versão `1.3.11-folia`).
- Compila contra o nosso Slimefun; sem testes da DrakesCraft (`src/test`).

## Como os addons usam
Cada addon **embute e renomeia** a biblioteca (ela se recusa a ser compartilhada):
```powershell
cd libs/InfinityLib; mvn install          # instala servidor-mine.libs:infinitylib:1.3.11-folia
cd ../..; ./tools/preparar-addon.ps1 -Nome <Addon> -InfinityLib   # pom com maven-shade + relocação
```
Ao portar um addon que usa a InfinityLib, troque cada `Scheduler.run(...)` que mexe no mundo pela versão com local ou entidade.