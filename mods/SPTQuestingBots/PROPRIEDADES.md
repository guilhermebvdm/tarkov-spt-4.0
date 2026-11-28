# Propriedades de Configuração — SPTQuestingBots

* **Plugin:** `com.DanW.QuestingBots`
* **Versão:** `0.11.0`
* **Código de Origem:** [`original/Client/QuestingBotsPluginConfig.cs`](original/Client/QuestingBotsPluginConfig.cs)

> [!NOTE]
> As opções marcadas como **(Avançado)** só aparecem no menu de configurações F12 (BepInEx ConfigurationManager) com a opção "Advanced Settings" ativada.

---

## 1. Main

| Propriedade (Inglês) | Tradução pt-BR | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|:---:|---|
| `Enable Questing` | Ativar Quests | `bool` | `true` | — | Não | Permitir que os bots façam quests. |
| `Allow Bots to Sprint while Questing` | Permitir Sprint ao Fazer Quest | `bool` | `true` | — | Não | Permite que os bots corram enquanto fazem quest. Não afeta a corrida fora de missões. |
| `Sprinting Distance Limit from Objectives (m)` | Distância Limite de Sprint do Objetivo (m) | `int` | `3` | 0 a 75 | Não | Bots não poderão correr se estiverem dentro desta distância do objetivo. |
| `Show Debug Messages for Spawning` | Mensagens de Debug para Spawning | `bool` | `false` | — | **Sim** | Mostra mensagens adicionais de depuração para investigar problemas de spawn. |
| `Show Debug Messages for Bot Hostilities` | Mensagens de Debug para Hostilidades | `bool` | `false` | — | **Sim** | Mostra mensagens adicionais de depuração para investigar problemas de hostilidade entre bots. |

---

## 2. Scav Spawn Restrictions

| Propriedade (Inglês) | Tradução pt-BR | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|:---:|---|
| `Enable Scav Spawn Restrictions` | Ativar Restrições de Spawn de Scav | `bool` | `true` | — | Não | Restringe onde e com que frequência os Scavs podem spawnar. |
| `Map Fraction for Scav Spawning Exclusion Radius` | Fração do Mapa para Raio de Exclusão de Scav | `float` | `0.1` | 0.01 a 0.15 | Não | Ajusta a distância (relativa ao tamanho do mapa) em que Scavs podem spawnar perto de jogadores humanos, PMCs e player Scavs. |
| `Permitted Scav Spawn Rate` | Taxa Permitida de Spawn de Scav | `float` | `2.5` | 0.5 a 6.0 | Não | Após o limite de spawn ser excedido, apenas essa quantidade de Scavs poderá spawnar por minuto (em média). |
| `Threshold for Scav Spawn Rate Limit` | Limiar para Limite de Taxa de Spawn de Scav | `int` | `10` | 1 a 50 | Não | O limite de taxa de spawn só ficará ativo após essa quantidade de Scavs spawnar na raid. |
| `Max Alive Scavs` | Máximo de Scavs Vivos | `int` | `15` | 5 a 25 | Não | Número máximo de Scavs vivos simultaneamente (incluindo Sniper Scavs). |

---

## 3. AI Limiter

| Propriedade (Inglês) | Tradução pt-BR | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|:---:|---|
| `Enable AI Limiting` | Ativar Limitador de IA | `bool` | `false` | — | Não | Melhora o FPS minimizando a carga de CPU para IAs fora de determinados alcances. |
| `Enable AI Limiting for Bots That Are Questing` | Ativar Limitador de IA para Bots em Quest | `bool` | `true` | — | Não | Permite que a IA seja desativada para bots que estão em missão. |
| `Maps to Allow AI Limiting for Bots That Are Questing` | Mapas Permitidos para Limitar IA em Quest | `TarkovMaps` | `Streets` | Flags | Não | Apenas permite desativar IA para bots em missão nos mapas selecionados. |
| `Bot Types that Cannot be Disabled` | Tipos de Bot que Não Podem ser Desativados | `BotTypeException` | `SniperScavs, Rogues` | Flags | Não | Esses tipos de bot nunca serão desativados pelo limitador de IA. |
| `Min Bots to Enable AI Limiting` | Mínimo de Bots para Ativar Limite de IA | `int` | `15` | 1 a 30 | Não | A IA só será desativada se houver pelo menos este número de bots no mapa. |
| `Distance from Bots That Are Questing (m)` | Distância de Bots em Quest (m) | `int` | `75` | 25 a 1000 | Não | A IA só será desativada se estiver além desta distância de outros bots em missão (tipicamente PMCs e player Scavs). |
| `Distance from Human Players (m)` | Distância de Jogadores Humanos (m) | `int` | `200` | 50 a 1000 | Não | A IA só será desativada se estiver além desta distância de um jogador humano (prioritário sobre configurações por mapa). |
| `Distance from Human Players on Customs (m)` | Distância de Humanos em Customs (m) | `int` | `1000` | 50 a 1000 | **Sim** | Distância mínima em Customs para desativar a IA. |
| `Distance from Human Players on Factory (m)` | Distância de Humanos em Factory (m) | `int` | `1000` | 50 a 1000 | **Sim** | Distância mínima em Factory para desativar a IA. |
| `Distance from Human Players on Interchange (m)` | Distância de Humanos em Interchange (m) | `int` | `1000` | 50 a 1000 | **Sim** | Distância mínima em Interchange para desativar a IA. |
| `Distance from Human Players on Labs (m)` | Distância de Humanos em Labs (m) | `int` | `1000` | 50 a 1000 | **Sim** | Distância mínima em Labs para desativar a IA. |
| `Distance from Human Players on Lighthouse (m)` | Distância de Humanos em Lighthouse (m) | `int` | `1000` | 50 a 1000 | **Sim** | Distância mínima em Lighthouse para desativar a IA. |
| `Distance from Human Players on Reserve (m)` | Distância de Humanos em Reserve (m) | `int` | `1000` | 50 a 1000 | **Sim** | Distância mínima em Reserve para desativar a IA. |
| `Distance from Human Players on Shoreline (m)` | Distância de Humanos em Shoreline (m) | `int` | `1000` | 50 a 1000 | **Sim** | Distância mínima em Shoreline para desativar a IA. |
| `Distance from Human Players on Streets (m)` | Distância de Humanos em Streets (m) | `int` | `1000` | 50 a 1000 | **Sim** | Distância mínima em Streets para desativar a IA. |
| `Distance from Human Players on Woods (m)` | Distância de Humanos em Woods (m) | `int` | `1000` | 50 a 1000 | **Sim** | Distância mínima em Woods para desativar a IA. |
| `Distance from Human Players on GroundZero (m)` | Distância de Humanos em GroundZero (m) | `int` | `1000` | 50 a 1000 | **Sim** | Distância mínima em GroundZero para desativar a IA. |
| `Distance from Human Players on Labyrinth (m)` | Distância de Humanos em Labyrinth (m) | `int` | `1000` | 50 a 1000 | **Sim** | Distância mínima em Labyrinth para desativar a IA. |

---

## 4. Debug

| Propriedade (Inglês) | Tradução pt-BR | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|:---:|---|
| `Show Bot Info Overlays` | Exibir Overlays de Informação do Bot | `QuestingBotType` | `0` | Flags | Não | Mostra informações sobre o que cada bot está fazendo. |
| `Show Bot Path Overlays` | Exibir Overlays de Rota do Bot | `QuestingBotType` | `0` | Flags | **Sim** | Cria marcadores para os tipos de rota selecionados que os bots estão seguindo. |
| `Show Bot Path Visualizations` | Exibir Visualizações de Rota do Bot | `QuestingBotType` | `0` | Flags | **Sim** | Desenha no mundo a rota que os bots selecionados estão seguindo. |
| `Bot Path Overlay Types` | Tipos de Overlay de Rota do Bot | `BotPathOverlayType` | `QuestTarget` | Flags | **Sim** | Tipos de posições que serão exibidas para bots com overlay ativo. |
| `Show Quest Info Overlays` | Exibir Overlays de Info de Quests | `bool` | `false` | — | Não | Mostra informações sobre locais de objetivos de missões próximas. |
| `Show Quest Info for Spawn-Search Quests` | Info para Quests de Busca de Spawn | `bool` | `false` | — | **Sim** | Inclui marcadores para quests como 'Spawn Point Wander' e 'Boss Hunter'. |
| `Max Distance (m) to Show Quest Info` | Distância Máxima (m) para Info de Quest | `int` | `100` | 10 a 300 | Não | Marcadores só aparecem se o objetivo estiver dentro desta distância de você. |
| `Font Size for Quest Info` | Tamanho da Fonte para Info de Quest | `int` | `16` | 12 a 36 | Não | Tamanho do texto para os overlays de quest. |
| `Bot Filter` | Filtro de Bots | `string` | `""` | — | **Sim** | Exibe info de depuração apenas para IDs de bots listados (ex: 2,4). |

---

## 5. Custom Quest Locations

| Propriedade (Inglês) | Tradução pt-BR | Tipo | Padrão | Ordem | Avançado | Tooltip (pt-BR) |
|---|---|---|---|:---:|:---:|---|
| `Enable Quest Location Saving` | Ativar Gravação de Locais de Quest | `bool` | `false` | 4 | **Sim** | Permite salvar locais customizados de quests. |
| `Display Current Location` | Exibir Coordenadas Atuais | `bool` | `false` | 3 | **Sim** | Exibe suas coordenadas (x,y,z) atuais na tela. |
| `Quest Location Name` | Nome do Local de Quest | `string` | `"Custom Quest Location"` | 2 | **Sim** | Nome do próximo local de quest que será armazenado. |
| `Store New Quest Location` | Gravar Novo Local de Quest | `KeyboardShortcut` | `KeypadEnter` | 1 | **Sim** | Tecla de atalho para armazenar sua localização atual como local de missão. |
