---
title: EFT núcleo — N06d — Perigo, procura, corrida e deitar
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: 2026-10-28
authors: [Saraiva, Claude]
status: aprovado
executor: Claude
---

# EFT núcleo — N06d — Perigo, procura, corrida e deitar

> Caminhos relativos a `references/eft-decompiled/Assembly-CSharp/`. Chamadas e campos confirmados com `scripts/il-index`. Valores de `references/spt-source/.../database/bots/types/*.json` (PMC `usec` e Scav `assault`, dificuldade normal) e `bots/core.json`; padrões das classes `BotGlobals*Settings` quando o JSON não traz a chave. Inventário: [`N06d-inventario-membros.md`](N06d-inventario-membros.md) (8 arquivos, lista em [`N06d-lista-arquivos.txt`](N06d-lista-arquivos.txt)).
> Última parte do N06. As variantes por boss de `BotSearchData` (`GClass469`, `GClass470`, `GClass471`), o ponto de busca (`BotSearchPoint`, `GClass539`), o perigo de granada (`GClass581`), o zigue-zague (`GClass635`), o sorteio ponderado (`GClass1881`), as áreas de perigo da zona (`AIDangerArea`) e o "virar o rosto do flash" (`BotTurnAwayLight`) ficam para o catálogo.

## Resumo em linguagem simples

**Procurar o inimigo** (`BotSearchData`): quando o alvo sumiu há algum tempo (entre 18 s e 60 s para PMC; 22 s e 52 s para Scav), o bot vai até a **última posição conhecida** dele. Sem alvo, vai até o lugar marcado para checar (o "ponto de busca" do grupo, N06a). Revê o destino a cada 10 s, anda **sem correr**, e se um colega colado nele (menos de ~1,5 m) está mais perto do mesmo ponto, **para e deixa o colega ir**. Ao chegar, agacha um pouco e marca o ponto como visto.

**Ir até o inimigo** (`BotMoveToEnemyData`): uma escada de tentativas: manter o caminho atual se dali já dá para atirar; ir direto; ir ao ponto de NavMesh mais perto (2,6 m); ir a uma cobertura sorteada a até 25 m do alvo; ir à cobertura livre mais perto do alvo.

**Pânico** (`BotDangerPointsData`): **só se o bot estava em paz**. Um perigo real sorteia entre deitar, correr ou agachar (pesos padrão: deitar 20, correr 1, agachar 80); um perigo "falso" sorteia agachar (60) ou nada (40). O pânico dura de 0,4 s a 1,2 s.

**Granada** (`BotBewareGrenade`): granada caindo a até 65 m → marca ponto de busca para o grupo, queima coberturas a até 16 m da granada por 7 s, grita "granada!" e, se precisar fugir, procura cobertura de esconder (ou um ponto 12 m para longe) e **corre**.

**Áreas de perigo e armadilhas:** áreas de perigo da zona **bloqueiam** as coberturas dentro delas; perto de armadilhas no caminho, o bot tenta o desvio do N06c.

**Correr** (`BotRun`): corre até a cobertura escolhida, **em zigue-zague** (desvios de 2,2 m a cada 6 m), em pé, sprintando. O Scav também corre 5 s quando está atirando muito e se afastando do alvo.

**Deitar** (`BotLay`): deita no pânico, sob artilharia ou em algumas camadas; levanta se o inimigo chega a 10 m, aparece atrás dele, está alto ou baixo demais para o ângulo deitado, depois de 3 tiros levados ou depois de 35 s.

**Achados principais:**
- **Procura = ir até a última posição conhecida**, sem fatiar canto, sem cobrir colega, sem dividir o grupo. A única coordenação é "o mais perto vai, o outro para". Espaço grande para o Cortex.
- **O pânico só acontece em paz:** um bot que já está em combate ignora perigo novo por esse caminho.
- **Unidade misturada na granada:** a distância (metros) é comparada com `RUN_AWAY_SQR` (484, que é 22²): todo aviso dentro de 65 m é tratado **na hora**; o caminho com temporizador e o `Debug.LogError` de "longe demais" quase nunca rodam.
- **Bloqueio de cobertura compartilhado e frágil:** é um liga/desliga no ponto do mapa. Se a área de perigo some quando não há bot vivo na zona, as coberturas ficam **bloqueadas para sempre**.
- **Possíveis `NullReferenceException`:** fugir de granada sem achar cobertura passa nulo para `SetCover`/`GoToPoint`.
- Nenhum patch de mod nessas classes; o SAIN chama `TryMoveToEnemy` e `AddGrenadeDanger`.

---

## 1. `BotSearchData` — procurar o inimigo
- **Estado:** `SearchPoint` (o destino atual: `BotSearchPoint`), `LastSearchPoint`, `Going` (escrito, nunca lido), `IsReachableLast` (o último caminho foi completo), `ClosePoint` (cobertura a menos de 2 m, `CLOSE_DIST_POINT_SQRT` = 4, usada para orientar o olhar), `NextPosibleCheckTime` (10 s entre revisões), `NextPosibleGoRefresh` (4 s entre pedidos de caminho), `UpdatePointTimer` (`UPDATE_TIME_RECAL_WAY` = 7 s), `LastCheckEnemyPos` (50 s entre checagens do último inimigo).
- `Create` (`:36-52`): variantes para seguidores do Glukhar, Killa e Scav amaldiçoado, Tagilla agressivo; senão o padrão. Construtor `BotSearchData`. `Activate` vazio. `Dispose` zera os pontos.
- `UpdateByNode` (`:74-122`, chamado pelos nós de procura `GClass213` e `GClass235`): `RefreshSearchPoint`, olha para o último som (`SetLookPointByHearing`); sem ponto, para; a menos de 1 m, chega (`method_4`); se o colega mais próximo está colado no bot (a distância **ao quadrado** é comparada com `MIN_DIST_CLOSE_DEF` = 2,2, ou seja, menos de ~1,5 m), compara quem está mais perto do ponto: se o colega está, **para**; senão, a cada 4 s, `GoStraightCoverPoint`; a menos de 2 m, chega.
- `RefreshSearchPoint` (`:63-72`, no máximo a cada 10 s): para de correr e escolhe o ponto (`method_1` → `method_3` ou `method_2`) com `method_0` (não repete o mesmo ponto do mesmo tipo a menos de 1 m).
- `method_3` (`:195-215`): com alvo, se ele está na janela "procurar" (`ShallKnowEnemyLate`, N06a §1.7), a **última posição** dele; sem alvo, a do último inimigo, no máximo a cada 50 s. `method_2`: o lugar a checar do `GoalTarget` (N05b), se ainda não chegou; `method_5` marca a hora de recalcular.
- `GoStraightCoverPoint` (`:124-144`): **anda** (sem correr, velocidade cheia) até o ponto, com "precisa chegar" desligado; caminho incompleto → para. Procura a cobertura mais perto **do bot** para guiar o olhar.
- `method_4` (`:217-225`): marca o ponto como visto (`Come`), **agacha quase todo** (`SetPose(0.01)`), para e espera 1 s.

## 2. `BotMoveToEnemyData` — ir até o inimigo
- Constantes `SDIST_TOO_CLOSE` (4), `SMAPLE_DIST` (2,6; usado como literal), `TOOFAR_BASE_PATH_DIST` (2); `Path` (um `NavMeshPath` reaproveitado). Construtor primário.
- `TryMoveToEnemy` (`:21-63`; chamado pelo dogfight, por 4 nós e pelo **SAIN** `MoveToEngageAction`): (1) se já tem caminho e do destino atual dá para atirar (`method_0`), mantém; (2) se não precisa recalcular (`ShallRecalWay`) e o caminho tem menos de 10 s, mantém; (3) vai direto ao alvo; (4) ao NavMesh a até 2,6 m; (5) cobertura **sorteada** a até 25 m do alvo, na mesma altura e depois qualquer uma (`GetClosePoints`, que tem o defeito de procurar em volta do bot, N06b §3); (6) cobertura livre mais perto do alvo. Cada tentativa é um pedido de caminho completo (N06c): **até 6 pedidos** num só chamado.
- `ShallRecalWay` (`:65-91`): recalcula se não tem caminho, se não tem inimigo, ou se o destino está a mais de 2 m do alvo.
- `method_0` (`:93-111`): do destino atual dá para atirar no alvo (raio).
- `CanMoveTo` (aceita caminho parcial que termina a menos de 2 m): **sem chamador**.

## 3. `BotDangerArea` — coberturas dentro de áreas de perigo
- `HORIZONTAL_POSIBLE_OFFSET` (3 m; usado como literal), `BlockedCovers` (por área: as coberturas que **este bot** bloqueou), `NextCheckAssaultPosibility` (sem uso). Construtor primário.
- `Activate` (com `USE_DANGER_AREAS`, padrão sim): assina os eventos da zona `OnDangerAreaCreated` (`method_4` → `method_1`) e `OnDangerAreaRemoved` (`method_2` → `method_3`) e bloqueia as áreas já ativas (`method_0`). `Dispose` cancela as assinaturas, mas **não desbloqueia** o que bloqueou.
- `method_1` (`:35-54`): coberturas a até o raio da área e até 3 m de altura → `Block` (no `GClass393`, deixa o ponto como "queimado" para **todos** os bots).
- `method_3` (`:61-68`): `Unblock` de cada uma.
- ⚠️ O bloqueio é um **liga/desliga compartilhado** (`GClass393.Bool_1`), mas a lista do que foi bloqueado é **por bot**. Se a área some quando não há bot vivo daquela zona assinado, ninguém desbloqueia e as coberturas ficam queimadas até o fim da raid. A busca usa `GetClosePoints`, que procura em volta do bot (N06b §3): bot longe da área bloqueia só parte dela.

## 4. `BotDangerPointsData` — pânico
- **Estado:** `place` (o lugar do perigo), `realDanger` (escrito, **nunca lido**), `ExpireTime`, `PanicType` (nenhum, correr, deitar, agachar), `PanicPower` (sorteado de 0 a 1; lido pelo nó `GClass260`), `HaveDangePoints` (há pânico), `IsPanic` (há pânico e não expirou; em tática "proteger" só se `CAN_PANIC_IS_PROTECT`, falso para PMC e Scav). Construtor `BotDangerPointsData`.
- `AddPointOfDanger` (`:51-110`; chamado por `SetPanicPoint`, `Spotted` e ao levar dano, N05b): **sai se o bot não está em paz**. No primeiro perigo: chance de deitar (`PANIC_LAY_WEIGHT` = 20 × coeficiente; metade se há cobertura a menos de 15 m e o perigo está entre 11 m e 200 m), validade de 0,4 s a 1,2 s; perigo real → sorteio deitar/correr (1)/agachar (80) (não para boss e seguidores) e, se deitar, `TryLay`; perigo falso → agachar (60) ou nada (40). Correr e fora de cobertura → fala "indo para cobertura". O sorteio aloca um `GClass1881` por perigo.
- `CheckDangerPoints` (nó `GClass198`): expira pela idade do lugar. `SetAllDangerNull` / `method_0`: limpa.

## 5. `BotAvoidDangerPlaces` — armadilhas no caminho
- `NextCheck`; construtor `BotAvoidDangerPlaces`.
- `Update` (`:11-70`; chamado por `GClass200.method_1`, a cada passo de movimento desse nó): sem `IGNORE_TRAP`; pega os lugares a evitar do voxel atual; sem caminho, revê em 0,5 s; com caminho, junta os que estão **à frente** e na mesma altura (lista nova), calcula o centro entre o mais perto e o mais longe e pede o desvio (`TryRelacePathAround`, N06c §2: quebrado quando só um lado tem caminho). Revê em 4 s (desviou) ou 2 s (não). Chama desenho de depuração (`DebugDrawArc`).

## 6. `BotBewareGrenade` — granada
- **Estado:** `GrenadeDangerPoint` (`GClass581`: ponto, granada, validade), `OnBewareGrenade` (assinado pelo nó `GClass191`), `EndPeriodOfIgnore` (com `IgnoreGrenadesForSec`, usado pelo bot suicida de granada), `NextPosibleRunTime`, `DELTA_CALC_TIME` (2 s), `DeltaGoCheck`, `DoExtraSearch`. Construtor primário.
- `AddGrenadeDanger` (`:96-146`; do `BotsController.method_5` e do **SAIN**, 4 lugares): ignora com `GRENADE_DAMAGE_IGNORE`; granada do próprio bot: PMC ignora (`NO_RUN_FROM_AI_GRENADES`), e se é flash dele vira o rosto (`TurnAwayFlash`, closure `Class161`: `grenade`, `method_0`); fora de 65 m (`ADD_GRENADE_AS_DANGER`) ignora; ponto de busca para o grupo (força 140; não conta como perigo se é fumaça). ⚠️ Compara a **distância** com `RUN_AWAY_SQR` (484, um valor ao quadrado): como já passou do corte de 65 m, é sempre verdadeiro e chama `method_1` na hora. O ramo com temporizador de 1 s (closure `Class162`: `grenade`, `distToGrenade`, `botBewareGrenade_0`, `danger`, `isMyFlash`, `method_0`) e os dois `Debug.LogError` interpolados só rodam quando o ponto de impacto está além de 65 m mas a granada em voo está dentro.
- `method_1` (`:203-239`): chance de reagir (`CHANCE_TO_NOTIFY_ENEMY_GR_100`: PMC 100, Scav 99); dispara `OnBewareGrenade`; granada comum: queima coberturas perto do impacto (`method_3`: `SPOTTED_GRENADE_RADIUS` = 16 m por `SPOTTED_GRENADE_TIME` = 7 s) e cria **dois temporizadores** (1,4 s e 3 s, closure `Class160`: `botBewareGrenade_0`, `grenade`, `danger`, `method_0`) que repetem a queima na posição atual da granada e renovam o perigo; não sendo flash dele, fala "granada!" e registra o perigo (`method_2`) com atraso `DELTA_GRENADE_START_TIME` (PMC 0,01 s, Scav 0,7 s).
- `ShallRunAway` (`:148-172`; 11 chamadores: paz, pedidos de grupo, camadas de perigo `GClass48`…): não ignorando, perigo vivo, a granada pede fuga (`GClass581`), não é fumaça ignorada (`method_0`) e está ativo. `method_4`: dentro do período de ignorar.
- `UpdateByNode` (nó `GClass232`): `method_5` + `BotRun.RunAwayGrenade`.
- `method_5` (`:259-289`): se a cobertura atual é livre e segura contra a granada, vai até ela (a cada 0,5 s); senão, a cada 2 s (0,5 s se a atual ficou ocupada), busca cobertura de esconder a até 10 m (`GetCoverPointMain`, N06b), e se não serve, `method_7` (ponto de esconder perto de **12 m na direção oposta** à granada). ⚠️ Os dois podem dar nulo, e o código chama `SetCover(null)` e **`GoToPoint(null)`** sem checar.
- `SawGrenadeSoFar`: a granada sumiu há menos de `period` (usado por uma camada para continuar correndo). `DrawGizmosSelected`: desenho. `method_6` (direção média dos inimigos próximos, com desenhos): **sem chamador**.

## 7. `BotRun` — correr
- **Estado:** `CachePath` (**estático**, um `NavMeshPath` para todos os bots), `GoodCoverRechceckTime`, `NextPosibleRunTime`, `NextRecalcMove` (4 s), `Going`, `TryRunUntil`/`TryRunUntilVal` ("correr de qualquer jeito" até tal hora), `NextTimeHeckRun`, `CanRunByManyShoots` (só Scav). Construtor `BotRun`.
- `Run(CoverShootType, …)` (`:92-96`; nós `GClass228` e `GClass233`): escolhe ou mantém a cobertura (`method_0`) e corre (`method_3`). `Run(Vector3, …)`: **sem chamador**; levanta se deitado e vai (`method_2`).
- `method_0` (`:196-243`): mantém a cobertura atual se livre e não queimada; senão, a cada `deltaCalcTime`, pede cobertura ao `BotAttackManager.TryPointGetting` (centro: o bot, ou o meio do caminho até o inimigo se em cobertura e sem distância para atirar; raio `START_DIST_TO_COV` = 12 100 = 110 m), com a closure `Class189` (`botRun_0`, `zigZag`, `method_0`) que reserva a cobertura e vai. `IsCoverGoodForRun`: livre e não queimada.
- `method_1` → `CalcPathToMoveZigZagAndGo` (`:51-65`, também usado por patrulha e dois nós): `CalculatePath` (ou ponto de NavMesh a 2,6 m) e `smethod_0`: zigue-zague (`GClass635`: desvio de 2,2 m a cada 6 m, ou em porcentagem) e `GoToByWay`; com `NO_ZIG_ZAG` (falso), reto. O caminho em zigue-zague **não é revalidado no NavMesh** aqui (a validação fica com o mover, N05a).
- `method_3` (`:262-298`): em pé, velocidade cheia, sprint (para a menos de `RUN_TO_COVER_MIN` = 2 m do destino); se abrindo porta, perde a mira e só sprinta se `notOpeningDoor` for falso; olha para onde corre; chegou (`REACH_DIST_RUN` = 0,8 m) → para e marca "em cobertura" (`ComeToPoint`). `RunAwayGrenade` (granada, artilharia, BTR) usa o mesmo. `method_2`: vai a um ponto se a espera venceu.
- `CheckRunByShoots` (`:122-152`; só Scav, camada `GClass39`): atirando muito e alvo além de 7,5 m, sem outro inimigo perto (12 m), e **andando para longe** do alvo → corre 5 s (`RunFor`) e só revê em 15 s. `ShallRunAnyway` (`NO_RUN_AWAY_FOR_SAFE`: PMC sim → nunca; Scav: corre se o alvo está além de 23,5 m). `StopRunAnyway` (ao entrar em cobertura e ao deitar). `EndMove` (fim de "correr para cobertura" em 9 camadas).

## 8. `BotLay` — deitar
- **Estado:** `IsLay` (lê `MovementContext.IsInPronePose`; o setter deita/levanta), `CanProne`, `LayTime`, `DamageTimes`, `NextPosibleCheckCanLay`, `NextPosibleGetUp`, `Tan` (limite de ângulo vertical deitado), `MovementContext`, `LAY_SHOOT_HEIGHT` (0,14 m), sem uso: `NextAttackCheckCanLay` e `EndPeriodNoCheck`. Evento `OnLay` (assinado só pelo `GClass530`, a mira antiga sem uso, N04b). Construtor `BotLay` (primeira checagem em 10 s); `Activate` (8 s).
- Setter de `IsLay` (`:34-72`): deitar → pose 0, `DoProne`, assina `OnCantRotate` (`method_0`: com `SHALL_GETUP_ON_ROTATE`, levanta se o chão não permite girar), zera tiros, para de correr e espera `DELTA_GETUP` (PMC 2,7 s, Scav 5 s) para poder levantar; levantar → cancela a assinatura, espera `DELTA_AFTER_GETUP` (10 s) para deitar de novo, pose 0,4.
- `TryLay` (`:111-139`; 9 chamadores, inclusive o **ORBIT**): sob artilharia, deita sempre (e o grupo deita junto, `GroupLaying`); sem inimigo só com `IF_NO_ENEMY` (sim); inimigo a menos de `DIST_LAY_CHECK` (1 m) não; a cada `DELTA_LAY_CHECK` (2 s), se pode deitar (`CanProne`, ou sem checar com `SHALL_LAY_WITHOUT_CHECK`) e o inimigo está além de 10 m (`CheckDistGood`).
- `CanShootPos` (duas sobrecargas; `:141-180`): deitado, dá para atirar no alvo se o ângulo vertical não passa de `LAY_DOWN_ANG_SHOOT` (40°), um raio confirma e não há colega na linha (`CheckFriendlyFire`).
- `CheckGetUp` → `method_1` (`:234-274`): levanta se o inimigo visível está alto/baixo demais para o ângulo deitado, **atrás** do bot, ou a menos de 10 m; limpa o pânico com inimigo a menos de 15 m ou depois de 20 s; levanta depois de 35 s (`MAX_LAY_TIME`). `Damaged`: levanta depois de mais de 3 danos. `GetUp` respeita a espera mínima. `DelayPosibleLayFor`, `CanLayByPeriod`, `CanLayWithoutCheck`. `Dispose` cancela a assinatura.

---

## 9. Patches de mods nesta área

Nenhum patch nos ~120 plugins. Por **chamada**: o SAIN usa `TryMoveToEnemy` e `AddGrenadeDanger` (4 lugares); o ORBIT chama `TryLay`; o MoreBots chama `GetUp`.

---

## 10. Conclusões do bloco para o Cortex

| # | Conclusão | Uso |
|---|---|---|
| C1 | Procura = **andar até a última posição conhecida**, sem fatiar canto nem cobrir; "quem está mais perto vai, o outro para". | Principal lacuna tática do vanilla. O Cortex substitui por procura coordenada: dividir setores, cobrir o colega, checar cômodos pelo grafo de cobertura (N06b). |
| C2 | Ir até o inimigo: escada de 6 tentativas, até 6 pedidos de caminho num chamado; inclui cobertura **sorteada**. | Trocar o sorteio por escolha tática (flanco, aproximação coberta); respeitar o orçamento de caminho por frame (N06c C1). |
| C3 | Pânico só **em paz**; sorteio com pesos (agachar domina). | O Cortex pode reagir a perigo também em combate (supressão real) e pesar por personalidade. |
| C4 | Granada: reação rápida, queima coberturas perto, foge para cobertura de esconder; PMC ignora granada de aliado. Unidade misturada (`RUN_AWAY_SQR` contra metros). | Comportamento base aceitável; corrigir a unidade e o nulo; o Cortex pode coordenar a fuga do esquadrão (não todos para a mesma cobertura). |
| C5 | Bloqueio de cobertura por área de perigo é liga/desliga compartilhado, com lista por bot; pode ficar preso. | Se reaproveitado, contar referências por área no lugar do liga/desliga. |
| C6 | Corrida em zigue-zague para a cobertura; Scav corre ao se afastar atirando. | Zigue-zague é bom em campo aberto e ruim em corredor; o Cortex escolhe pelo ambiente (`EnvironmentType` do ponto, N06b). |
| C7 | Deitar: regras simples e boas (ângulo, inimigo perto, atrás, tempo máximo). | Reaproveitar como está. |
| C8 | Defeitos e código sem efeito: `GoToPoint(null)` possível na fuga de granada; `realDanger`, `Going` (procura), `NextCheckAssaultPosibility`, `NextAttackCheckCanLay`, `EndPeriodNoCheck` sem leitura; `CanMoveTo`, `Run(Vector3, …)`, `method_6` da granada sem chamador; `BotDangerArea.Dispose` não desbloqueia. | Inventário de correção e corte. |

## 11. Pendências para os próximos blocos
1. **N07/N08:** as camadas que usam estes subsistemas (`GClass48` perigo, `GClass39`, `GClass58`, `GClass103`, `GClass120` pânico, nós `GClass213`/`GClass235` procura, `GClass228`/`GClass233` corrida, `GClass232` granada).
2. **Catálogo:** `GClass469`, `GClass470`, `GClass471`, `BotSearchPoint`, `GClass539`, `GClass581` (o raio real de fuga da granada), `GClass635` (zigue-zague), `GClass1881`, `AIDangerArea`/zona de perigo, `BotTurnAwayLight`, `BotAttackManager.TryPointGetting`.
3. **SAIN:** como `MoveToEngageAction` e o rastreador de granadas usam estas funções.
4. **Em jogo:** coberturas presas em "queimado" depois de áreas de perigo; exceção na fuga de granada sem cobertura.

## Checklist de cobertura (N06d)
Conferida com `checar_cobertura.py` contra [`N06d-inventario-membros.md`](N06d-inventario-membros.md), por seção de tipo, com a checagem de frases-padrão.
