# TRL Dynamic Spawn — Propriedades (F12 / BepInEx ConfigurationManager)

> **Plugin:** `TRLDynamicSpawn.settings` — TRLDynamicSpawn v3.2.9 (versão corrente; o `/compile-mod` do item 009 aplica bump minor)<br>
> **Fonte:** [Client/Helpers/Settings.cs](Client/Helpers/Settings.cs)<br>

## Host Performance Caps

| Propriedade | Tradução (pt-BR) | Tipo | Padrão | Faixa | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| Factory Max Bots | Máximo de Bots em Factory | `int` | `15` | `5`–`50` | Número máximo de bots ativos permitidos em Factory. |
| Customs Max Bots | Máximo de Bots em Customs | `int` | `25` | `5`–`50` | Número máximo de bots ativos permitidos em Customs. |
| Woods Max Bots | Máximo de Bots em Woods | `int` | `25` | `5`–`50` | Número máximo de bots ativos permitidos em Woods. |
| Shoreline Max Bots | Máximo de Bots em Shoreline | `int` | `25` | `5`–`50` | Número máximo de bots ativos permitidos em Shoreline. |
| Interchange Max Bots | Máximo de Bots em Interchange | `int` | `25` | `5`–`50` | Número máximo de bots ativos permitidos em Interchange. |
| Reserve Max Bots | Máximo de Bots em Reserve | `int` | `25` | `5`–`50` | Número máximo de bots ativos permitidos em Reserve. |
| Lighthouse Max Bots | Máximo de Bots em Lighthouse | `int` | `25` | `5`–`50` | Número máximo de bots ativos permitidos em Lighthouse. |
| Streets Max Bots | Máximo de Bots em Streets | `int` | `30` | `5`–`60` | Número máximo de bots ativos permitidos em Streets. |
| Ground Zero Max Bots | Máximo de Bots em Ground Zero | `int` | `20` | `5`–`50` | Número máximo de bots ativos permitidos em Ground Zero. |
| Laboratory Max Bots | Máximo de Bots em Laboratory | `int` | `20` | `5`–`50` | Número máximo de bots ativos permitidos em Laboratory. |

## Spawn Culling (Line of Sight)

| Propriedade | Tradução (pt-BR) | Tipo | Padrão | Faixa | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| Enable LoS Culling | Ativar Culling LoS | `bool` | `true` | — | Impede o spawn de bots no campo de visão direto dos jogadores. |
| LoS Culling Max Distance | Distância Máxima LoS (m) | `float` | `150.0` | `10.0`–`500.0` | Distância máxima para checar linha de visão do jogador antes do spawn. |

## Smooth Spawning

| Propriedade | Tradução (pt-BR) | Tipo | Padrão | Faixa | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| Enable Smooth Spawning | Ativar Spawn Suave | `bool` | `true` | — | Escalona os spawns de bots para evitar stutters/travamentos durante ondas. |
| Smooth Spawning Delay | Atraso no Spawn Suave (s) | `float` | `1.5` | `0.0`–`10.0` | Atraso em segundos entre grupos de bots gerados. |

## Despawn Settings

| Propriedade | Tradução (pt-BR) | Tipo | Padrão | Tooltip (pt-BR) |
|---|---|---|---|---|
| Enable Despawn System | Ativar Sistema de Despawn | `bool` | `true` | Chave mestre para ativar ou desativar o despespawn de bots distantes. |
| Replace Despawned Bots | Substituir Bots Despawnados | `bool` | `true` | Quando um bot faz despawn, gera um novo bot equivalente próximo ao raio ativo. |

## Spawn Bubble Settings

| Propriedade | Tradução (pt-BR) | Tipo | Padrão | Tooltip (pt-BR) |
|---|---|---|---|---|
| Enable Spawn Bubble | Ativar Bolha de Spawn | `bool` | `true` | Força Scavs e PMCs a spawnarem apenas dentro do raio ativo do jogador. |

## Map Overlay (SPT-DynamicMaps)

| Propriedade | Tradução (pt-BR) | Tipo | Padrão | Tooltip (pt-BR) |
|---|---|---|---|---|
| Enable Map Overlay | Ativar Overlay no Mapa | `bool` | `true` | Exibe os círculos visuais e cone de visão no mapa do SPT-DynamicMaps. |
| Show Safe Zone Circle | Exibir Círculo de Zona Segura | `bool` | `true` | Exibe o círculo vermelho de Zona Segura ao redor do jogador. |
| Show Spawn Bubble Circle | Exibir Círculo da Bolha | `bool` | `true` | Exibe o círculo ciano da Bolha de Spawn no mapa. |
| Show LoS / FOV Cone | Exibir Cone de Visão (FOV) | `bool` | `true` | Exibe o cone amarelo do campo de visão no mapa. |

## Server Config

| Propriedade | Tradução (pt-BR) | Tipo | Padrão | Tooltip (pt-BR) |
|---|---|---|---|---|
| Reload Server Config | Recarregar Configuração do Servidor | `bool` | `false` | Marque para recarregar agora a configuração do painel web (aplica as edições feitas durante a raid). Desmarca sozinho após recarregar. |

> Funciona como um **botão**: a configuração do painel web é buscada **uma vez por raid** (item 009 / AUD-01-01). Edições feitas no painel **durante** a raid só entram na próxima raid — ou imediatamente, marcando esta opção.

## Profile Pool (Advanced)

| Propriedade | Tradução (pt-BR) | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|---|---|
| Initial Profile Preload | Nível de Cache de Perfis PMC | `int` | `15` | `5`–`30` | sim | Nível permanente de perfis de bot PMC (USEC e BEAR, dificuldade normal) que o jogo mantém reposto durante toda a raid. Valores altos deixam a primeira onda pronta mais cedo, ao custo de memória. Perfis de Scav são geridos pelo jogo (8 por dificuldade). |

> **Como funciona de verdade (CR-01-01):** o SPT mantém um "estoque-alvo" de perfis por (papel, dificuldade) e o repõe a cada ~30 s quando cai abaixo do nível. Este valor é o nível para USEC/BEAR `normal`; antes do item 010 era fixo em 30/30 (e a chamada para Scav, 20, nunca teve efeito — o jogo já registra 8 por dificuldade). As ondas registram níveis adicionais apenas para dificuldades sorteadas ainda não registradas (no máximo 2 facções × 4 dificuldades) — sem SAIN; com SAIN a dificuldade é sempre `normal`.

## Debug Logs & Developer HUD

| Propriedade | Tradução (pt-BR) | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|---|---|
| Enable Perf Instrumentation | Ativar Instrumentação de Performance | `bool` | `false` | — | sim | Liga cronômetros temporários de diagnóstico de stuttering no spawn de bots (fases de geração/pré-carregamento/montagem/revelação + detecção de quadros travados). Gera log extra — deixe desligado em uso normal. **Recurso temporário** (item 018), será removido depois da investigação de stuttering. |
| Hitch Threshold (ms) | Limite de Engasgo (ms) | `float` | `50.0` | `16.0`–`500.0` | sim | Duração de quadro (em milissegundos) a partir da qual é registrado como engasgo. Só tem efeito com "Enable Perf Instrumentation" ligado. |

> **PERF-INSTR AUD-018 — temporário.** As duas propriedades acima, o `Update()` de monitoramento em `DynamicSpawnManager`, os marcadores de tempo dentro de `SpawnGroupBotsCoroutine` e os dois patches em `PerfInstrumentationPatches.cs` existem só para medir o custo real de cada fase do spawn de bot antes de decidir se vale investir numa mudança estrutural (pré-montar bots e revelar depois). Remover tudo isso (ou pelo menos esta seção + os `ConfigEntry`) depois que a investigação do item 018 terminar.
