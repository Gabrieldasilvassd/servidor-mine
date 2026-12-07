# Liquid (port para Folia)

| | |
|---|---|
| Autor original | Seggan — https://github.com/Seggan/Liquid |
| Base deste port | DrakesCraft Labs — https://github.com/SlimefunNewHorizons/Liquid-drake, branch `main`, commit `68a7860` |
| Licença | LGPL-3.0 ([LICENSE.txt](LICENSE.txt)), mantida; as mudanças daqui seguem a mesma licença |

## O que mudou aqui
- Compila contra o **nosso Slimefun** (`com.github.slimefun:Slimefun:4.9-UNOFFICIAL`); `plugin.yml` com `folia-supported: true`.
- Sem auto-updater e sem bStats.
- Nomes dos metais derretidos: `SlimefunUtils.getItemName` no lugar do `ItemUtils.getItemName` da dough. Na 26.x a dough devolvia `unknown` para todo item vanilla e dois metais ficavam com o mesmo ID (`MOLTEN_UNKNOWN`), derrubando o addon ao ligar.
- Compila com Lombok.

## Compilar
```powershell
# na raiz do repositório, uma vez: mvn install -DskipTests
cd addons/Liquid
mvn package
```

## Testado
Folia 26.3 (Java 25), 06/12/2026, junto com os outros 8 addons portados (300 itens no total): ✅ (depois da correção dos nomes). Ainda não testado jogando.
