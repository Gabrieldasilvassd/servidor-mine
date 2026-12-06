# Como trabalhamos

Guia rápido para quem mexe no port (Brasil + Espanha).

## Preparar o PC (uma vez)
| O quê | Para quê | Como |
|---|---|---|
| Git | baixar e enviar código | https://git-scm.com |
| JDK 21 | **compilar** e rodar os testes | `winget install --id EclipseAdoptium.Temurin.21.JDK -e` |
| JDK 25 | **rodar** o servidor Folia 26.x | `winget install --id EclipseAdoptium.Temurin.25.JDK -e` |
| Maven | compilar | https://maven.apache.org/download.cgi (pasta `bin` no PATH) |
| GitHub CLI (opcional) | PRs pelo terminal | `winget install --id GitHub.cli -e` |

> O Maven precisa rodar com o **JDK 21**: os testes (MockBukkit) quebram no Java 25.
> No PowerShell: `$env:JAVA_HOME = "C:\Program Files\Eclipse Adoptium\jdk-21..."` antes do `mvn`.

```powershell
git clone https://github.com/Gabrieldasilvassd/servidor-mine.git
cd servidor-mine
mvn package
```

## O dia a dia
1. **Pegue uma issue** (aba *Issues*) e se atribua, para o outro saber que você está nela.
2. **Crie um branch** a partir da `main` atualizada:
   ```powershell
   git switch main; git pull; git switch -c port/<assunto>
   ```
3. **Mude o código** e rode os testes:
   ```powershell
   mvn package
   ./tools/testar-no-folia.ps1 -Versao 26.3 -Java "<caminho do java 25>"
   ```
4. **Commit e push**, depois abra um **Pull Request** para a `main` (o template já pede o que testar).
5. **O outro revisa e aprova.** Ninguém faz push direto na `main`.
6. Atualize o **painel de progresso** do `README.md` e o `PORT-FOLIA.md` quando fechar uma etapa.

## Regras do Folia (o que quebra e o que usar)
| Não pode | Use |
|---|---|
| `Bukkit.getScheduler()` / `BukkitRunnable` | `Slimefun.runSync(location, ...)`, `Slimefun.runSync(entidade, ...)`, ou os schedulers Global/Async do Paper |
| `entity.teleport(...)` | `entity.teleportAsync(...)` |
| mexer num bloco ou entidade de outra região | `Slimefun.isOwnedByCurrentRegion(location)` antes, ou agendar na região dele |
| `HashMap`/`HashSet` alterado durante o jogo | `ConcurrentHashMap` / `ConcurrentHashMap.newKeySet()` |
| `EnumMap`/`EnumSet`/`valueOf` de `Biome` (e outros registros) | `HashMap` + `Registry.BIOME.get(...)` |
| `/data` e ler blocos pelo console | o Folia desativa; nos testes, leia os `.sfi` salvos |

Detalhes e o porquê de cada regra: [PORT-FOLIA.md](PORT-FOLIA.md).

## Commits
- Mensagem em português, dizendo **o que** mudou e **por quê**.
- Um assunto por commit. Diga como testou no corpo da mensagem.
