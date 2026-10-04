---
title: "Anexo profiling 2026-10-03 — tabelas de apoio"
date: 2026-10-03
status: 🟢 Vivo
authors: Claude (investigação de performance 2026-10-03; achados de três agentes independentes, reescritos)
---

# Tabelas de apoio

Detalhe das seções 3 a 8 do [relatório](../relatorio-quedas-fps-perto-de-ai-2026-10-03.md). Os achados vieram de três agentes independentes, cada um com uma premissa, e foram conferidos por mim nos pontos marcados "conferido".

| Agente | Premissa recebida | Resultado |
|---|---|---|
| 1 | Nenhuma hipótese. "Liste toda causa possível de um custo de 0,2 s e o teste que separa cada uma." | Apontou `SleepCorpseWhenAtRest` do VisceralCombat 3.13.1 e descobriu que a DLL instalada difere do fonte do repositório |
| 2 | "O custo é trabalho nativo de física (PhysX)." | Refutou a própria premissa por medida e chegou à mesma rotina |
| 3 | "O FPS cai porque o custo por bot cresce." | Refutou a premissa para as quedas a 30–40 FPS; considerou-a plausível, sem prova, para o custo fixo |

## A. Candidatas ao ritmo de 0,2 s

| ID | Candidata | O que faz | Condição em que roda | `UpdateOnly` enxerga? | Explica cadeias de 38 e cadeias simultâneas? | Situação |
|---|---|---|---|---|---|---|
| C1 | VisceralCombat 3.13.1, `RagdollHelperClass.SleepCorpseWhenAtRest` → `IsPelvisCloseToGround` | Depois de ligar a física de um alvo, aguarda 2,5 s e confere a cada 0,2 s se ele parou, até 10 s | Bala que termina em colisor que não é de jogador vivo nem de item; granada. Exige `Visceral Combat Enabled = true` | Não (corrotina) | Sim | **Principal.** Código conferido por mim na decompilação |
| C2 | VisceralCombat, `PlayerContactPushPatch.PeriodicCheckLoop` | A cada 0,2 s procura corpo ou item a 0,6 m do jogador em movimento | Raid inteira; retorna cedo abaixo de 0,3 m/s | Não (corrotina) | Não: é uma corrotina só | Rebaixada. Com `Player Body Collision = false` e `Item Physics = false` não grava nada |
| C3 | VisceralCombat, `LivingDismembermentController` | Bot vivo com perna desmembrada solta marca de sangue a cada 0,2 s | Só com bot nesse estado | Sim; não aparece nas capturas | Não | Descartada pelos dados |
| C4 | EFT, `SmallPhysicsSystem` | A cada 0,2 s percorre objetos físicos pequenos perto de jogadores | Sob demanda | Sim; não aparece nas capturas | Não | Descartada pelos dados |
| C5 | SAIN 4.8.0, decisões por bot com temporizador de 0,2 s | Reavalia ações de cada bot | Por bot vivo, cada um com a própria fase | Não verificado | Não: ~20 fases independentes não formam uma cadeia | Descartada |
| C6 | SAIN, corrotinas de raios em lote | Monta e conclui lotes de raios de visão | Raid inteira; períodos de 0,033, 0,05 e 0,1 s | Não | Não: período diferente, sem pausas | Descartada |
| C7 | TRL-SpeakFromTarkov, `RemoteSpeaker` | Recalcula oclusão de voz a cada 0,2 s | Com outro jogador falando | Sim; máximo de 0,16 ms | Não | Descartada pelos dados |
| C8 | EFT, serviço de atrasos de spawn (`GClass1885`) | Repete a cada 3 s as tentativas de spawn adiadas | Raid inteira | Não | Não | Descartada |
| C10 | Fika 2.3.21 | Sem temporizador de 0,2 s; envio a 20 por segundo | — | Sim | Não | Descartada |
| C11 | TRL-DynamicSpawn 3.7.25 | Esperas de 0,1, 0,5, 1 e 5 s. A espera de 0,2 s do fonte `original/` do repositório não existe na DLL instalada | Raid inteira | Não | Não | Descartada |
| C12 | ORBIT 1.2.1, HollywoodFX, TRL-StancesAndMobility | Sem ciclo de 0,2 s | — | Sim | Não | Descartadas |

**Cobertura da busca (agente 1):** todos os `.cs` de `mods/`, do EFT decompilado (8.683 arquivos) e do Fika; 121 das 124 DLLs de `D:\SPT\BepInEx\plugins` decompiladas; 100 arquivos de `D:\SPT\BepInEx\config`. Formas procuradas: `WaitForSeconds` e `WaitForSecondsRealtime` com 0,2; `InvokeRepeating`; `Time.time + 0.2f`; comparações com 0,2; `Task.Delay(200)`; temporizadores de 200 ms; taxas de 5 por segundo; valores de configuração. **Fora da busca:** `BepInEx\patchers` (7 DLLs), mods do servidor, assemblies do jogo fora de `Assembly-CSharp`, valores gravados em prefabs.

## B. Como o EFT roda a física (lido em `EFTPhysicsClass.cs`)

| ID | Item | O que o código faz | Linha |
|---|---|---|---|
| E1 | Simulação | O jogo chama a simulação por conta própria (`Physics.simulationMode = Script`), uma vez por frame, em `SyncTransformsClass.Update` | `:342`, `:256-270` |
| E2 | Sincronização | `Physics.autoSyncTransforms = false`: uma consulta à física não força sincronização | `:345` |
| E3 | Quando a simulação é pulada | Quando não há nenhum `Rigidbody` registrado, ativo e visível | `:214-224`, `:386-417` |
| E4 | `FixedUpdate` | Não simula nesse modo | `:248-254` |

Medido: `SyncTransformsClass.Update` fica em ~0,001 ms com a simulação desligada e em ~2 ms com ela ligada. Na captura `215021` ela ficou desligada o tempo todo e ainda assim há 76 frames lentos.

## C. Configurações que controlam custo por bot

"Medido" = há número nas capturas. "Estimado" = raciocínio sobre o código ou sobre dois pontos.

| ID | Onde | Chave | Valor hoje | Sugestão | Efeito esperado | Risco |
|---|---|---|---|---|---|---|
| K1 | TRL-DynamicSpawn, `TRLDynamicSpawn.settings.cfg` | `Customs Max Bots` | 15 (padrão 25) | Testar 12 | Estimado: ~0,5 ms por bot ativo no host | Mapa mais vazio. Havia 17 ativos com teto 15: não explicado |
| K2 | TRL-DynamicSpawn | `Enable Spawn Bubble` (cliente) + `enableDespawn` por mapa (servidor) | `false` no cliente; servidor não verificado | Ligar depois de validar | Estimado: menos bots ativos longe | Bots somem; coop precisa considerar todos os humanos |
| K3 | TRL-DynamicSpawn | `Enable Corpse Cleanup` / `Cleanup Mode` / `Corpse Lifetime (Minutes)` | `true` / Backpack Convert / 5 | Manter; testar 3 | Medido: corpo custa 0,001 ms em `Update`; renderização não medida | Loot vira mochila mais cedo |
| K4 | SAIN, preset `TARKOV RED LINE` | `PerformanceMode` | `true` | Manter | Limita busca de cobertura e de caminho; não medido | — |
| K5 | SAIN, preset | `AILimitRanges` | 120 / 200 / 350 m (padrão 150 / 250 / 400) | Manter | Já mais restritivo que o padrão | — |
| K7 | SAIN, código | `LODMidIntervalSeconds` / `LODFarIntervalSeconds` | Ausentes do preset: padrão do código 0,04 / 0,12 s | Testar 0,08 / 0,25 s | Estimado: reduz a parte do SAIN para bots a mais de 50 m | Bot distante reage mais devagar. Não verificado que a 4.8.0 tem os campos |
| K8 | SAIN, código | Frequência dos raios de visão | Fixa no código: 30 lotes por segundo | Sem chave | Medido: 18.300 e 9.700 raios por segundo | — |
| K9 | ORBIT | `Degraded tickrate for off-screen squads` | `true` | Manter | Só adia as decisões do próprio ORBIT. Medido: ORBIT inteiro = 0,07 ms por frame | — |
| K10 | Fika | `Send Rate` | Medium (20 por segundo) | Manter | Ganho pequeno, não separável | Movimento menos suave nos clientes |
| K11 | Fika | `Enable AoI Culling`, `Enable Network Threading` | `true` no arquivo | — | **Sem efeito**: a 2.3.21 instalada não tem esse código | — |
| K12 | Fika | `Auto Use Headless` | `false` | Hospedar no headless | Tira cérebro, SAIN e envio do processo do jogador | Depende do headless |
| K14 | Jogo, `Graphics.ini` | Resolução, `DLSSMode`, `ShadowsQuality`, `SSR` | 3440×1440, Off, 3, Ultra | Teste único: DLSS Quality, sombras 2, SSR Medium | Diz se o frame é limitado por GPU | Só visual |

## D. Scripts deste anexo

| Script | O que calcula |
|---|---|
| `rhythm_calc.py` | Distribuição de frames, parte medida, intervalos entre frames lentos, rajadas, teste do modelo "espera de 0,2 s rearmada no frame lento", capturas distintas de agosto por MD5 |
| `chains_calc.py` | Separação dos frames lentos em cadeias e o custo de cada uma |
| `impacts_calc.py` | Janelas com impacto de bala ao lado do início de cada cadeia |
| `whatif_calc.py` | Estatísticas sem as cadeias e decomposição do frame por faixa |
| `verify_calc.py` | Bots ativos, pares do SAIN, custo de `StanceManager.Update` em agosto e hoje, frame com física ligada × desligada |
| `rhythm-series.json` | Série de frames das duas capturas, usada nos gráficos da página |

Todos aceitam a pasta de capturas como argumento; o padrão é `D:/SPT/BepInEx/profiling`.

## Histórico

| Data | Autor | Descrição |
|---|---|---|
| 2026-10-03 | Guilherme | docs(harness): document --tag, --force and release URLs of add-mod.sh in the command |
