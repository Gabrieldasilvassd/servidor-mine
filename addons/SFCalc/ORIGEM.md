# SFCalc (port para Folia)

| | |
|---|---|
| Autor original | Seggan — https://github.com/Seggan/SFCalc |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/SFCalc-drake, branch `main`, commit `dc4b988` |
| Licença | GPL-3.0 ([LICENSE.txt](LICENSE.txt)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- Sem auto-updater e sem bStats (`SFCalcMetrics` removido).
- Cálculo em `Bukkit.getAsyncScheduler()` no lugar do `runTaskAsynchronously`.
- `ErrorReporter` externo trocado por uma classe local que só escreve no log (o original enviava relatórios para um servidor de fora).
- Compila com Lombok e commons-lang3 (fornecido pelo Paper).
- Nomes nos resultados: `SlimefunUtils.getItemName` (a dough mostraria `unknown` na 26.x).

## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/SFCalc
mvn package   # -> target/SFCalc-1.0.0-folia.jar
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com SlimyTreeTaps, SoulJars, ElectricSpawners, SFCalc e HotbarPets (202 itens dos 5): ✅ carrega, sem erros. Ainda não testado jogando (``/sfcalc``).
