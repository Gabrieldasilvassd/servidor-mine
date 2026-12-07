# TranscEndence (port para Folia)

| | |
|---|---|
| Autor original | Sfiguz7 — https://github.com/Sfiguz7/TranscEndence |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/TranscEndence-drake, branch `port-26x`, commit `698034f` |
| Licença | GPL-3.0 ([LICENSE](LICENSE)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- Sem bStats.
- Tarefas periódicas (instabilidade e refresh dos efeitos Daxi): timer global; cada jogador é processado na thread dele.
- Reaplicar efeitos (comando, listeners, troca de mundo): no scheduler do jogador.
- Animação dos Daxi (armor stands): scheduler da região em volta do jogador.
- Nanobot Crafter: animação no scheduler da região do bloco.
- `onDisable`: cancela as tarefas dos schedulers global e assíncrono.
- Registro (`TERegistry`): conjuntos alterados durante o jogo em versões concorrentes.

## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/TranscEndence
mvn package
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com os outros addons portados (11 addons, 398 itens): ✅. Ainda não testado jogando.
