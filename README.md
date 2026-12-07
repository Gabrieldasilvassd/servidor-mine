# Slimefun para Folia

[![Folia](https://img.shields.io/badge/Folia-26.3%20%7C%201.21.11-1D76DB)](https://papermc.io/software/folia)
[![Minecraft](https://img.shields.io/badge/Minecraft-1.21%20%7C%2026.x-5319E7)](#)
[![Java](https://img.shields.io/badge/Java-21%20(compilar)%20%7C%2025%20(26.x)-orange)](https://adoptium.net)
[![Progresso](https://img.shields.io/badge/progresso-83%25-yellowgreen)](#-progresso-do-port)
[![Addons](https://img.shields.io/badge/addons-27%20de%2028-brightgreen)](ADDONS.md)
[![Licença](https://img.shields.io/badge/licen%C3%A7a-GPL--3.0-blue)](LICENSE)

Port do [Slimefun 4](https://github.com/Slimefun/Slimefun4) para servidores **Folia**
(o fork multithread do Paper), feito em dupla: Brasil + Espanha.
O Slimefun oficial não roda no Folia nem no Minecraft 1.21/26.x; este port roda nos dois.

**Sumário:** [Progresso](#-progresso-do-port) · [Addons](#-addons) · [Plugins](PLUGINS.md) · [Evolução](CHANGELOG.md) · [Baixar](#-baixar) · [Compilar](#-compilar) ·
[Testes](#-testes) · [Hospedar](#-hospedar) · [Contribuir](#-contribuir) · [Estrutura](#-estrutura)

## 📊 Progresso do port

**`█████████████████░░░` 83%** · 5 de 6 etapas · atualizado em 05/12/2026

| # | Etapa | Status |
|---|---|---|
| 1 | Schedulers do Folia (região, entidade, global) | ✅ Feita e testada |
| 2 | Rodar em Minecraft 1.21 e 26.x | ✅ Feita e testada |
| 3 | Máquinas ticando na região certa | ✅ Feita e testada |
| 4 | Redes de energia e cargo entre regiões | ✅ Feita e testada |
| 5 | Dados compartilhados seguros entre threads | ✅ Feita e testada |
| 6 | Teste jogando (menus, guia, mochila, gancho) | 🔄 Máquinas e cargo testados sem jogador; falta alguém jogar ([#2](../../issues/2)) |

**✅ Funciona** (testado em servidor Folia de verdade)
- Liga sem erros no **Folia 26.3** (Java 25) e no **Folia 1.21.11** (Java 21); 555 itens e 258 pesquisas carregam
- Máquinas trabalhando: minério → Fornalha Elétrica → cargo → Pulverizadora, 16 de 16 itens (26.3 e 1.21.11)
- Gerador a carvão abastecido por cargo alimentando a fornalha
- Estresse: 12 máquinas em 3 regiões em paralelo, sem perder item
- Chunk descarregado e recarregado: as máquinas param e voltam sozinhas
- Reinício do servidor no meio do trabalho, auto-save a cada minuto com tudo rodando
- Comandos `/sf` pelo console (help, versions, timings, debug, give, stats...)
- Sem teleporte síncrono, jogadores e entidades sempre na thread certa
- Menu de idiomas do guia corrigido (primeiro bug achado jogando)
- Addons compilados contra o Slimefun oficial não quebram mais ao chamar `runSync`
- 1786 testes automáticos passando

**⚠️ Ainda não funciona / não testado** ([todas as issues](../../issues))
- Ninguém entrou para jogar ainda: menus na mão, guia, mochila, gancho, armaduras ([#2](../../issues/2))
- Item que está sendo processado some se o servidor reinicia; o Slimefun original faz igual ([#3](../../issues/3))
- Addons do Slimefun: não testados ([#4](../../issues/4))
- Aviso `[dough: items] Failed to detect items nbt methods` uma vez ao ligar na 26.x, sem efeito ([#6](../../issues/6))
- Build automático (aba Actions) parado por trava de cobrança da conta ([#7](../../issues/7))

**Código em andamento:** [PR #1](../../pull/1) · detalhes técnicos em
[PORT-FOLIA.md](https://github.com/Gabrieldasilvassd/servidor-mine/blob/port/folia-scheduler/PORT-FOLIA.md) (versão do PR)

## 🧩 Addons

**`███████████████████░` 27 de 28 addons portados** (5823 itens com o Slimefun) · só o DracFun não tem código público · painel completo em [ADDONS.md](ADDONS.md)

| Addon | Status |
|---|---|
| SlimyTreeTaps, SoulJars, ElectricSpawners, SFCalc, HotbarPets, ExtraTools, Liquid, FlowerPower, SlimeHUD, TranscEndence, LiteXpansion, SimpleUtils | ✅ portados e testados juntos no Folia 26.3 |
| MobCapturer, FoxyMachines | 🔄 em andamento (MobCapturer: GuizhanLib; FoxyMachines: falta portar) |
| InfinityLib | ✅ biblioteca portada; destrava FoxyMachines e InfinityExpansion |
| ... mais 13 | ⬜ ver [ADDONS.md](ADDONS.md) |
| DracFun | ⚠️ sem código-fonte público |

Cada addon fica em `addons/<Nome>/` com a licença original e um `ORIGEM.md` (de onde veio, o que mudou, como foi testado).

## 📦 Baixar
O `.jar` pronto fica em [Releases](../../releases) (versões de teste marcadas como *pre-release*).
Coloque em `plugins/` de um servidor **Folia 26.3** (Java 25) ou **Folia 1.21.11** (Java 21).

> Ainda em teste: faça backup do mundo e da pasta `data-storage/` antes de usar.

## 🔨 Compilar
Precisa de **JDK 21** e **Maven** (passo a passo em [CONTRIBUTING.md](CONTRIBUTING.md)).

```powershell
git clone https://github.com/Gabrieldasilvassd/servidor-mine.git
cd servidor-mine
git switch port/folia-scheduler   # o port está aqui até o PR #1 entrar na main
mvn package
```
O plugin sai em `target/Slimefun v4.9-UNOFFICIAL.jar`.

## 🎮 Launcher (Windows)
`tools/launcher/ServidorMine.exe` (v2.0): um programa só, com cara de Minecraft (fundo de terra, botões de pedra,
título com frase amarela), para quem hospeda o servidor no PC. Dois cliques e pronto, não precisa instalar nada.

| Parte | O que faz |
|---|---|
| **Ações** | Ligar, Desligar e Reiniciar (sempre salvando com `stop`), Jogar (abre o Minecraft, inclusive o do CurseForge), Abrir pasta |
| **Status** | Online/Ligando/Desligado com sinal de conexão, RAM e CPU do servidor, tempo ligado e jogadores |
| **Console** | Mensagens do servidor com as cores do chat do jogo; caixa de comandos com histórico (setas ↑/↓) |
| **Jogadores** | Quem está online, com Mensagem, Dar/Tirar OP, Expulsar e Mensagem a todos |
| **Backups** | Fazer backup (mundo, dados do Slimefun, plugins), Restaurar (antes salva o estado atual em `antes-de-restaurar`), Apagar (vai para a Lixeira) |
| **Ajustes** | Pasta do servidor, Java 25, memória, Minecraft Launcher, quantos backups guardar, religar sozinho se cair (até 3 vezes em 10 min), backup ao desligar, bandeja, avisos, atalho na área de trabalho |

Proteções: confere o Java 25, a EULA e se a porta já está em uso antes de ligar; fechar com o servidor ligado
desliga salvando (ou manda para a bandeja); só abre uma janela; erros vão para `launcher-erros.log`.
A configuração fica em `launcher.ini`, ao lado do `.exe` (fora do git).

Recompilar depois de mudar o código (usa o compilador C# que já vem no Windows):
```powershell
.\tools\launcher\compilar.ps1
```
## 🧪 Testes
- **Unitários:** `mvn package` roda os 1786 testes (use o JDK 21).
- **Num Folia de verdade, sem jogador:** `tools/testar-no-folia.ps1` baixa o Folia oficial,
  monta uma cadeia de máquinas com energia e cargo, roda o servidor e diz **PASSOU/FALHOU**.
  ```powershell
  ./tools/testar-no-folia.ps1 -Versao 26.3 -Java "C:\Program Files\Eclipse Adoptium\jdk-25...\bin\java.exe"
  ./tools/testar-no-folia.ps1 -Versao 1.21.11 -Java java -Regioes 3   # estresse em 3 regiões
  ```
  Rodar o servidor implica aceitar a [EULA do Minecraft](https://aka.ms/MinecraftEULA).

## 🌐 Hospedar
- **Para testar entre vocês:** um roda o servidor no PC e libera com o [playit.gg](https://playit.gg) (grátis, sem abrir porta).
- **Servidor aberto:** um VPS com **vários núcleos** (o Folia só compensa com muitos núcleos e jogadores espalhados).
- **Hospedagem pronta:** precisa deixar enviar o `.jar` do Folia e o plugin; muitas só oferecem Paper/Spigot.

## 🤝 Contribuir
Fluxo de trabalho, regras do Folia e preparação do PC: [CONTRIBUTING.md](CONTRIBUTING.md).
Achou um bug? Abra uma [issue](../../issues/new/choose) (tem formulário).

## 📁 Estrutura
| Caminho | O que é |
|---|---|
| `src/` | Código do Slimefun (Java), onde fica o port |
| `tools/launcher/` | Launcher do servidor (`ServidorMine.exe`; código C# em `Programa`, `Config`, `Servidor`, `Visual` e `Launcher.cs`) |
| `tools/testar-no-folia.ps1` | Teste automático num Folia de verdade (no branch do PR) |
| `PORT-FOLIA.md` | O que quebra no Folia, o que foi feito, resultados dos testes |
| `ADDONS.md` | Painel dos 28 addons: fonte original, base do port, status |
| `PLUGINS.md` | Plugins comuns (permissões, economia, proteção...) que rodam no Folia 26.3 |
| `CHANGELOG.md` | Evolução do projeto, versão a versão |
| `addons/` | Código dos addons portados (branch `port/addons`) |
| `CONTRIBUTING.md` | Como trabalhamos e as regras do Folia |
| `README-SLIMEFUN.md`, `CHANGELOG-SLIMEFUN.md` | README e histórico originais do Slimefun |
| `run/` | Servidores de teste locais (ignorado pelo git) |
| `.github/` | Build, templates de issue e de PR |

## Puxar atualizações do Slimefun original
```powershell
git remote add upstream https://github.com/Slimefun/Slimefun4.git   # só na 1ª vez
git fetch upstream
git merge upstream/master
```

## Licença
GPL-3.0, a mesma do Slimefun ([LICENSE](LICENSE)). Quem distribuir o `.jar` precisa
oferecer o código-fonte junto (este repositório). Slimefun © The Slimefun 4 Community.
