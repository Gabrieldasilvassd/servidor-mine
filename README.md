# Slimefun para Folia

Port do [Slimefun 4](https://github.com/Slimefun/Slimefun4) para servidores **Folia**
(o fork multithread do Paper), feito em dupla: Brasil + Espanha.

> Situação: em andamento. Veja o mapa e o andamento em [PORT-FOLIA.md](PORT-FOLIA.md).

## Estrutura
| Caminho | O que é |
|---|---|
| `src/` | Código do Slimefun (Java), onde fica o port |
| `PORT-FOLIA.md` | O que quebra no Folia, o que já foi feito e o que falta |
| `README-SLIMEFUN.md` | README original do Slimefun |
| `run/` | Servidor de teste local (ignorado pelo git) |
| `.github/workflows/build.yml` | Compila e testa a cada push |

## Começar (cada um, uma vez)
1. Instale o **JDK 21** e o **Maven**:
   - `winget install --id EclipseAdoptium.Temurin.21.JDK -e`
   - Maven: https://maven.apache.org/download.cgi (descompacte e ponha a pasta `bin` no PATH)
2. Clone: `git clone https://github.com/Gabrieldasilvassd/servidor-mine.git`
3. Compile: `mvn package` → o plugin sai em `target/Slimefun v4.9-UNOFFICIAL.jar`

Não quer compilar? Abra a aba **Actions** no GitHub, clique na última execução verde
e baixe o `.jar` em **Artifacts**.

## Testar num servidor Folia
1. Baixe o Folia em https://papermc.io/downloads/folia (o 26.x pede **Java 25**).
2. Crie `run/<versão>/`, coloque `folia.jar` lá e o plugin em `run/<versão>/plugins/`.
3. Dentro da pasta: `java -Xmx4G -jar folia.jar --nogui` (na 1ª vez, aceite o `eula.txt`).
4. Para o colega entrar no seu servidor: use [playit.gg](https://playit.gg).

## Como trabalhamos
- **`main`** sempre compila. Ninguém faz push direto nela.
- Cada tarefa do `PORT-FOLIA.md` vira um branch: `port/<assunto>` (ex.: `port/ticker-task`).
- Terminou? Abra um **Pull Request** para a `main`, o outro revisa e aprova.
- Antes de começar o dia: `git switch main` e `git pull`.
- Um arquivo, uma pessoa por vez: combinem quem mexe em quê.

## Puxar atualizações do Slimefun original
```
git remote add upstream https://github.com/Slimefun/Slimefun4.git   # só na 1ª vez
git fetch upstream
git merge upstream/master
```

## Licença
GPL-3.0, a mesma do Slimefun ([LICENSE](LICENSE)). Se distribuírem o `.jar`, o código-fonte vai junto.
