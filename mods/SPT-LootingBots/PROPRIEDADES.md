# Propriedades de Configuração — SPT-LootingBots

* **Plugin:** `me.skwizzy.lootingbots`
* **Versão:** `1.7.0`
* **Código de Origem:** [`original/LootingBots/LootingBots.cs`](original/LootingBots/LootingBots.cs)

> [!NOTE]
> As opções marcadas como **(Avançado)** só aparecem no menu de configurações F12 (BepInEx ConfigurationManager) com a opção "Advanced Settings" ativada.

---

## 1. Loot Finder

| Propriedade (Inglês) | Tradução pt-BR | Tipo | Padrão | Ordem | Avançado | Tooltip (pt-BR) |
|---|---|---|---|:---:|:---:|---|
| `Enable corpse looting` | Ativar Saque de Corpos | `BotType` | Scavs/PMCs | 10 | Não | Ativa o saque de cadáveres para os tipos de bot selecionados. Efeito na próxima raid. |
| `Enable corpse line of sight check` | Checagem de Linha de Visão para Corpos | `BotType` | `None` | 9 | Não | Ao buscar loot, corpos serão ignorados se não estiverem visíveis para os bots selecionados. |
| `Detect corpse distance` | Distância de Detecção de Corpos | `float` | `80` | 8 | Não | Distância (em metros) na qual o bot é capaz de detectar um cadáver. |
| `Enable container looting` | Ativar Saque de Contêineres | `BotType` | Scavs/PMCs | 7 | Não | Ativa o saque de caixas/contêineres para os tipos de bot selecionados. |
| `Enable container line of sight check` | Checagem de Linha de Visão para Contêineres | `BotType` | `None` | 6 | Não | Contêineres serão ignorados se não estiverem visíveis para os bots selecionados. |
| `Detect container distance` | Distância de Detecção de Contêineres | `float` | `80` | 5 | Não | Distância (em metros) na qual o bot é capaz de detectar um contêiner. |
| `Enable loose item looting` | Ativar Saque de Itens Soltos | `BotType` | Scavs/PMCs | 4 | Não | Ativa o saque de itens soltos no chão para os tipos de bot selecionados. |
| `Enable item line of sight check` | Checagem de Linha de Visão para Itens | `BotType` | `None` | 3 | Não | Itens soltos serão ignorados se não estiverem visíveis para os bots selecionados. |
| `Detect item distance` | Distância de Detecção de Itens | `float` | `80` | 2 | Não | Distância (em metros) na qual o bot é capaz de detectar um item solto. |
| `Debug: Log Levels` | Debug: Níveis de Log | `LogLevel` | `Error` | 0 | **Sim** | Habilita diferentes níveis de mensagens de log. |
| `Debug: Interop Log Levels` | Debug: Níveis de Log de Interop | `LogLevel` | `Error` | -1 | **Sim** | Habilita logs específicos para métodos de interoperabilidade com outros mods. |
| `Debug: Filter logs on bot` | Debug: Filtrar Logs por Bot | `int` | `0` | -2 | **Sim** | Filtra logs exibindo apenas para o número do bot especificado (0 = sem filtro). |
| `Debug: Show navigation points` | Debug: Exibir Pontos de Navegação | `bool` | `false` | -3 | **Sim** | Renderiza esferas coloridas de navegação para caixas (Vermelho: posição da caixa, Preto: otimizada, Verde: destino calculado, Azul: NavMesh corrigida). |

---

## 2. Loot Finder (Timing)

| Propriedade (Inglês) | Tradução pt-BR | Tipo | Padrão | Ordem | Avançado | Tooltip (pt-BR) |
|---|---|---|---|:---:|:---:|---|
| `Delay after spawn` | Atraso Após Spawn | `float` | `6` | 3 | Não | Quantidade de segundos que o bot aguarda para fazer sua primeira varredura de loot após spawnar. |
| `Loot scan interval` | Intervalo de Varredura de Loot | `float` | `15` | 2 | Não | Intervalo em segundos que o bot aguarda antes de disparar uma nova varredura de loot. |
| `Delay after taking item (ms)` | Atraso Após Pegar Item (ms) | `double` | `3000` | 1 | Não | Milissegundos de espera após colocar um item na mochila antes de pegar outro. Simula o tempo humano de decidir pegar algo. |
| `Enable examine time` | Ativar Tempo de Exame | `bool` | `true` | 0 | Não | Simula o tempo de examinar itens desconhecidos ao revistar corpos e contêineres. |

---

## 3. Loot Settings

| Propriedade (Inglês) | Tradução pt-BR | Tipo | Padrão | Ordem | Avançado | Tooltip (pt-BR) |
|---|---|---|---|:---:|:---:|---|
| `Bots always close containers` | Bots Sempre Fecham Contêineres | `bool` | `true` | 13 | Não | Quando ativado, os bots sempre tentam fechar o contêiner após terminar de saquear (se não forem interrompidos). |
| `Use flea market prices` | Usar Preços do Flea Market | `bool` | `false` | 12 | Não | Consulta preços mais precisos do mercado para avaliar o valor de itens. Consulta na inicialização do cliente. |
| `Calculate weapon value from attachments` | Calcular Valor de Arma por Acessórios | `bool` | `true` | 11 | Não | Calcula o valor da arma somando cada acessório acoplado (mais preciso, checagem ligeiramente mais cara). |
| `Allow weapon attachment stripping` | Permitir Desmontar Acessórios | `bool` | `true` | 10 | Não | Permite aos bots retirarem miras, supressores e lanternas de armas que não cabem na mochila. |
| `Loot Timeout` | Tempo Limite de Saque (s) | `int` | `180` | 9 | Não | Tempo em segundos antes de um bot cancelar o saque e voltar à rotina normal. |
| `PMC: Min loot value threshold` | PMC: Valor Mínimo para Saque | `float` | `12000` | 8 | Não | PMCs só pegam itens que superem esse valor em rublos (0 = ignora). |
| `PMC: Max loot value threshold` | PMC: Valor Máximo para Saque | `float` | `0` | 7 | Não | PMCs NÃO pegam itens que superem esse valor (0 = sem teto máximo). |
| `PMC: Allowed gear to equip` | PMC: Equipamentos Permitidos para Equipar | `CanEquipEquipmentType` | `All` | 6 | Não | Tipos de equipamentos que PMCs podem vestir durante a raid (armaduras, capacetes, armas). |
| `PMC: Allowed gear in bags` | PMC: Equipamentos Permitidos na Mochila | `EquipmentType` | Padrão | 5 | Não | Tipos de equipamentos que PMCs podem guardar na mochila/colete. |
| `Scav: Min loot value threshold` | Scav: Valor Mínimo para Saque | `float` | `5000` | 4 | Não | Scavs só pegam itens que superem esse valor em rublos (0 = ignora). |
| `Scav: Max loot value threshold` | Scav: Valor Máximo para Saque | `float` | `0` | 3 | Não | Scavs NÃO pegam itens que superem esse valor (0 = sem teto máximo). |
| `Scav: Allowed gear to equip` | Scav: Equipamentos Permitidos para Equipar | `CanEquipEquipmentType` | `All` | 2 | Não | Tipos de equipamentos que Scavs podem vestir durante a raid. |
| `Scav: Allowed gear in bags` | Scav: Equipamentos Permitidos na Mochila | `EquipmentType` | Padrão | 1 | Não | Tipos de equipamentos que Scavs podem guardar na mochila/colete. |
| `Debug: Item Appraiser Log Levels` | Debug: Logs do Avaliador de Itens | `LogLevel` | `Error` | 0 | **Sim** | Habilita logs para o calculador de valores de armas e acessórios. |

---

## 4. Performance

| Propriedade (Inglês) | Tradução pt-BR | Tipo | Padrão | Faixa | Ordem | Tooltip (pt-BR) |
|---|---|---|---|---|:---:|---|
| `Maximum looting bots` | Máximo de Bots Saqueando Simultaneamente | `int` | `20` | — | 11 | Limita quantos bots podem executar a lógica de saque simultaneamente (0 = sem limite). |
| `Limit looting by distance to player` | Limitar Saque por Distância do Jogador | `int` | `0` | — | 10 | Bots mais distantes que essa distância (em metros) não executarão rotinas de looting (0 = sem limite). |
| `Maximum concurrent scans` | Máximo de Varreduras Simultâneas | `int` | `3` | 0 a 35 | 9 | Número máximo de bots que podem escanear loot no mesmo instante. Efeito na próxima raid. |
