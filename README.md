# Slimefun para Folia

Port do [Slimefun 4](https://github.com/Slimefun/Slimefun4) para servidores **Folia**
(o fork multithread do Paper), feito em dupla: Brasil + Espanha.

## 📊 Progresso do port

**`█████████████████░░░` 83%** · 5 de 6 etapas · atualizado em 05/12/2026

| # | Etapa | Status |
|---|---|---|
| 1 | Schedulers do Folia (região, entidade, global) | ✅ Feita e testada |
| 2 | Rodar em Minecraft 1.21 e 26.x | ✅ Feita e testada |
| 3 | Máquinas ticando na região certa | ✅ Feita e testada |
| 4 | Redes de energia e cargo entre regiões | ✅ Feita e testada |
| 5 | Dados compartilhados seguros entre threads | ✅ Feita e testada |
| 6 | Teste jogando (menus, guia, mochila, gancho) | 🔄 Máquinas e cargo testados sem jogador; falta alguém jogar |

**✅ Funciona** (testado em servidor Folia de verdade)
- Liga sem erros no **Folia 26.3** (Java 25) e no **Folia 1.21.11** (Java 21)
- Todos os 555 itens e 258 pesquisas carregam
- Redes de energia e cargo ticando, inclusive esticadas entre duas regiões
- Dados dos blocos, jogadores e máquinas seguros com várias regiões ao mesmo tempo
- Máquinas trabalhando de verdade: minério → Fornalha Elétrica → cargo → Pulverizadora, 16 de 16 itens, no 26.3 e no 1.21.11
- Estresse: 12 máquinas em 3 regiões em paralelo, sem perder item
- Auto-save a cada minuto com tudo rodando
- Comandos `/sf` pelo console (help, versions, timings, debug, give, stats...)
- 1786 testes automáticos passando

**⚠️ Ainda não funciona / não testado**
- Ninguém entrou para jogar ainda: menus abertos na mão, guia, mochila, gancho, armaduras
- Aviso `[dough: items] Failed to detect items nbt methods` uma vez ao ligar na 26.x (não quebra nada)
- Addons do Slimefun: não testados, a maioria deve quebrar na 26.x
- Build automático no GitHub (aba Actions) parado: conta com pendência de cobrança

**Código em andamento:** [PR #1](https://github.com/Gabrieldasilvassd/servidor-mine/pull/1) · detalhes técnicos em [PORT-FOLIA.md](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/folia-scheduler/PORT-FOLIA.md) (versão do PR)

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
