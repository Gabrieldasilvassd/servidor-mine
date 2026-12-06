# 🔌 Plugins do servidor (fora do Slimefun)

Quais plugins comuns usar no nosso servidor **Folia 26.3**. No Folia só funcionam plugins que declaram
`folia-supported: true`; os outros nem carregam. Esta lista foi conferida em **06/12/2026** na API do
[Modrinth](https://modrinth.com) (versões com o loader `folia` e o jogo `26.3`) e, quando o Modrinth não dizia, no
`plugin.yml` do código-fonte do plugin.

> **Nada aqui está instalado ainda.** É a lista para a gente escolher. Os addons do Slimefun ficam em [ADDONS.md](ADDONS.md).

Legenda: ✅ Folia + 26.3 confirmados · 🟡 Folia sim, mas ainda sem versão marcada para 26.3 · ❌ não roda no Folia

## Recomendados por categoria

| Categoria | Plugin | Folia / 26.3 | Observação |
|---|---|---|---|
| **Permissões** | [LuckPerms](https://modrinth.com/plugin/luckperms) | ✅ 5.5.71 | Padrão de mercado; editor web. Instalar primeiro. |
| **Economia (API)** | [VaultUnlocked](https://modrinth.com/plugin/vaultunlocked) | ✅ 2.20.3 | Substitui o Vault (o Vault original não roda no Folia). Ver aviso do Slimefun abaixo. |
| **Economia (moedas)** | [TheGoldEconomy](https://modrinth.com/plugin/thegoldeconomy) | ✅ 2.1.3 | Dá a moeda que o VaultUnlocked expõe. Alternativa: [VaultEconomy](https://modrinth.com/plugin/vaulteconomy) (✅, ainda RC). Testar qual se dá melhor. |
| **Lojas** | [QuickShop-Hikari](https://modrinth.com/plugin/quickshop-hikari) | ✅ | Lojas em baú. Alternativa com menu: [EconomyShopGUI](https://modrinth.com/plugin/economyshopgui) (✅). |
| **Proteção de regiões (admin)** | [WorldGuard](https://modrinth.com/plugin/worldguard) + [WorldEdit](https://modrinth.com/plugin/worldedit) | ✅ 7.0.21 / 7.4.6 | Spawn, áreas protegidas. O Slimefun já respeita o WorldGuard. |
| **Proteção de terreno (jogadores)** | [LandClaimPlugin](https://modrinth.com/plugin/landclaimplugin) | ✅ 4.0.0 | Claims por chunk, ~22 mil downloads. Alternativa: [NClaim](https://modrinth.com/plugin/nclaim) (✅). Ver nota sobre GriefPrevention. |
| **Proteção de baús** | [Bolt](https://modrinth.com/plugin/bolt) | ✅ 1.2.37 | Trancar baús/portas. |
| **Comandos básicos** | [EssentialsC](https://modrinth.com/plugin/essentialsc) | ✅ 4.3.7 | Substitui o EssentialsX (que não roda no Folia): /spawn, /msg, /home, kits etc. Alternativa: [zEssentials](https://modrinth.com/plugin/zessentials) (✅). |
| **Teleporte e homes** | [HuskHomes](https://modrinth.com/plugin/huskhomes) | ✅ 4.11.1 | /home, /tpa, warps, com menu. Pode ficar no lugar dos comandos do EssentialsC. |
| **Tab e placeholders** | [TAB](https://modrinth.com/plugin/tab-was-taken) + [PlaceholderAPI](https://modrinth.com/plugin/placeholderapi) | ✅ 6.2.1 / 2.12.3 | Lista de jogadores, prefixos. O SlimeHUD também usa PlaceholderAPI. |
| **Logs (quem quebrou o quê)** | [CoreProtect](https://modrinth.com/plugin/coreprotect) | 🟡 24.1 (até 26.2) | Tem Folia; esperar a versão 26.3 ou testar a atual. |
| **Mapa web** | [BlueMap](https://modrinth.com/plugin/bluemap) | ✅ 5.30 | Mapa 3D no navegador. Mais leve: [squaremap](https://modrinth.com/plugin/squaremap) (✅). |
| **Pré-gerar o mundo** | [Chunky](https://modrinth.com/plugin/chunky) | ✅ 1.5.66 | Gera o mapa antes de abrir: menos travadas. |
| **Anti-cheat** | [Grim Anticheat](https://modrinth.com/plugin/grimac) | ✅ 2.3.75 | |
| **Backup** | [Backuper](https://modrinth.com/plugin/backuper) | ✅ 4.1.3 | Backups automáticos do mundo. Para inventários: [AxInventoryRestore](https://modrinth.com/plugin/axinventoryrestore) (✅). |
| **Jogadores do Bedrock** | [Geyser](https://geysermc.org/download) + [Floodgate](https://geysermc.org/download) | ✅ (pelo código) | O Modrinth não marca Folia, mas o `plugin.yml` dos dois tem `folia-supported: true`. Baixar no site do GeyserMC. |
| **Versões antigas do cliente** | [ViaVersion](https://modrinth.com/plugin/viaversion) | ✅ 5.12.4 (snapshot) | Deixa entrar com versão do jogo diferente. |
| **Discord** | [DiscordSRV](https://modrinth.com/plugin/discordsrv) | ✅ 1.30.5 | Chat do jogo ↔ canal do Discord. |
| **Chat de voz** | [Simple Voice Chat](https://modrinth.com/plugin/simple-voice-chat) | ✅ 2.6.27 | Cada jogador precisa do mod no cliente. |
| **Skins (servidor offline)** | [SkinsRestorer](https://modrinth.com/plugin/skinsrestorer) | ✅ 15.12.6 | Só se o servidor for `online-mode=false`. |
| **Estatísticas** | [Plan](https://modrinth.com/plugin/plan) | ✅ 5.9 | Painel web de jogadores e desempenho. |

O **spark** (medir lag) já vem embutido no Folia: `/spark profiler`.

## Não funcionam no Folia (e o que usar no lugar)

| Plugin | Alternativa |
|---|---|
| EssentialsX | EssentialsC ou zEssentials (+ HuskHomes para teleporte) |
| Vault | VaultUnlocked |
| GriefPrevention | LandClaimPlugin ou NClaim (claims dos jogadores) + WorldGuard (áreas do admin) |
| HuskClaims | idem (o `plugin.yml` não declara Folia) |
| FastAsyncWorldEdit | WorldEdit (tem Folia) |
| Dynmap | BlueMap ou squaremap |

## ⚠️ Avisos para o nosso servidor

- **Economia e Slimefun:** alguns addons procuram a API do **Vault**. O FNAmplifications, por exemplo, avisa
  `Vault API not detected! Loot Gem will not be registered.`. Com **VaultUnlocked + um plugin de economia** isso deve
  ser resolvido; testar se a Loot Gem aparece depois de instalar.
- **Proteção:** o Slimefun verifica permissão de construir pelos plugins de proteção que ele conhece (WorldGuard entre
  eles). Plugins de claim mais novos podem não ser reconhecidos pelas máquinas do Slimefun: testar se uma máquina de
  outro jogador consegue mexer num terreno protegido.
- **Ordem de instalação sugerida:** LuckPerms → VaultUnlocked + economia → WorldGuard/WorldEdit → claims → comandos
  básicos → o resto. Instalar poucos de cada vez e olhar o log do servidor.
- Versões "26.3" no Modrinth são o que o autor declarou; um plugin pode carregar e ainda ter bugs no Folia. Testar no
  servidor de teste (`run/teste-26.3`) antes de usar de verdade.
