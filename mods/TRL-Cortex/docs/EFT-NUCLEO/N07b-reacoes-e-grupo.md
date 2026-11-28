---
title: EFT núcleo — N07b — Camadas de reação e de grupo
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: 2026-10-28
authors: [Saraiva, Claude]
status: aprovado
executor: Claude
---

# EFT núcleo — N07b — Camadas de reação e de grupo

> Caminhos relativos a `references/eft-decompiled/Assembly-CSharp/`. Chamadas e campos confirmados com `scripts/il-index`. Valores de `references/spt-source/.../database/bots/types/*.json` (PMC `usec`, Scav `assault`, `cursedassault`, `exusec`, dificuldade normal), `bots/core.json` e padrões das classes `BotGlobals*Settings`. Inventário: [`N07b-inventario-membros.md`](N07b-inventario-membros.md) (8 arquivos, lista em [`N07b-lista-arquivos.txt`](N07b-lista-arquivos.txt)).
> Segunda parte do N07 (a primeira é o [N07a](N07a-camadas-de-combate.md)). Lembrete do N01: no `End*`, `AICoreActionEndStruct` (valor verdadeiro) **termina** a decisão e ela é reescolhida no próximo frame; `AICoreActionEndStruct_1` (valor falso) **continua**.

## Resumo em linguagem simples

São as camadas que **interrompem** o combate normal, por estarem acima dele na prioridade:

| Camada | Prioridade (PMC / Scav) | Quando entra |
|---|---|---|
| `AvoidDanger` (evitar perigo) | 80 (100 no Rogue) | cego por flash, desviando de luz, artilharia, granada, BTR, **fumaça em paz**, mina para desarmar |
| `Malfunction` (arma travada) | 78 | arma com pane |
| `Help` (ajuda) | 70 Scav, 75 `assaultGroup`, 65 CursAssault (`GClass355.cs:74`, `GClass311.cs:56`, `GClass322.cs:55`) | o bot foi **chamado para ajudar** (um boss chamou os Scavs, zona do Rogue) |
| `FightRequest` (pedido de luta) | 65–70 | um colega fez um pedido de combate (suprimir, segurar, granada, cobrir, segue-me) |
| `GroupForce` (ataque em grupo) | 50 (CursAssault), 95 (Rogue, ligada por zona) | tem inimigo ou foi chamado |
| `StationaryWS` (arma fixa) | 75 (Rogue com metralhadora fixa) | metralhadora/lança-granadas fixos livres e com munição |
| `Pursuit` (perseguição) | 25–45 | inimigo "perseguível" (machado) por perto |
| `MarksmanEnemy` (atirador de elite) | 30 | Scav atirador com inimigo |

**Achados principais:**
- **A ajuda do Scav usa o "modo Killa".** Quando um Scav é chamado para ajudar (por exemplo, pelo Reshala), a camada `Help` usa as regras de assalto do Killa: perto (8 m) atira ou avança; médio (22 m) segura 5 s na cobertura, avança em zigue-zague, recua para recarregar; longe busca cobertura de tiro e corre. As distâncias vêm da seção `Boss` da configuração de cada bot (as mesmas para PMC e Scav).
- **Separação de colegas existe aqui:** se um colega de `Id` maior está a menos de 1 m, o bot dá 2 m de passo para o lado (perpendicular ao inimigo) antes de atirar. É a única regra de "não ficar colado" que achamos até agora.
- **Fumaça em paz:** sem inimigo e dentro de fumaça, o bot vai para cobertura.
- **Arma travada:** primeiro **segura 0,25 s**, depois, fora da cobertura, 75% de chance de **correr para cobertura** antes de consertar.
- **Pedidos de grupo** (`FightRequest`) cobrem supressão, segue-me, ataque perto, segurar, granada, esconder, cobrir e esperar, mas (N05b) só granada e "ir até ponto" têm quem peça. O nome da camada é calculado **concatenando texto a cada chamada** (alocação).
- **Defeitos:** `EndSuppressStationary` termina quando a arma está **livre para o próprio bot** (provável inversão; a versão de tiro usa `!IsFree`); a `AvoidDanger` mede "perto demais" da cobertura em relação ao **bot**, não à granada; a `Help` monta uma lista de inimigos próximos a cada decisão e **nunca usa**; um `Debug.DrawRay` esquecido; uma chamada cujo resultado é descartado.

---

## 1. `GClass48` — AvoidDanger
- **Estado:** `Float_3`/`LastUseAvoidLayer` (última vez que quis agir; lido pela camada `GClass122`). Construtor `GClass48`. `Name`: `"AvoidDanger"`.
- `ShallUseNow` (`:88-111`): não age **lançando granada**; age se: artilharia pede fuga, granada pede fuga (N06d), BTR pede fuga, desviando de luz, cego por flash, fumaça em paz (`method_15`) ou há mina para desarmar. Marca `Float_3`.
- `GetDecision` (`:19-66`), em ordem: cego → `flashed`; desviando de luz → `turnAwayLight`; artilharia → `SHALL_LAY_PROBABILTY_WHEN_ARTILLERY` (Scav 10%) de deitar, em cobertura segura e podendo atirar (`method_13`) atira parado, senão foge (`runAwayArtillery`); cobertura boa contra granada (`method_16`) → segurar ou ir à cobertura; granada → `runAwayGrenade`; BTR → atira da cobertura se pode, senão segura ou corre; fumaça em paz → ir à cobertura; mina → `deactivateMine`; senão segurar ou ir à cobertura.
- `FindPoint` (`:68-81`): **ignora o pedido recebido** e busca cobertura de esconder a até 50 m (2 500 = 50²) sem passar pela camada ativa. ⚠️ Se a cobertura achada está a menos de `DELTA_GRENADE_BEWARE_DIST_SQRT` (11 m², derivado de `DELTA_GRENADE_RUN_DIST` = 11) **do bot** (não da granada), testa se serve contra a granada; senão `method_14`: cobertura livre, não queimada e a mais de 11 m **da granada**. Provável intenção: medir da granada nos dois lugares.
- `method_13`: em cobertura segura contra artilharia (`BewareArtillery.IsCoverSafe`) e podendo atirar. `method_15`: sem inimigo e dentro de fumaça. `method_16`: em cobertura **em pé** boa contra granada (com granada nula, `IsGoodForGrenade` devolve verdadeiro, N06b) e sem BTR. `method_17`: cobertura segura contra artilharia e sem BTR. `method_18`: em cobertura e BTR pede fuga. `method_19`: a lambda de `method_14`.
- **Fins com regra própria:** `EndRunAwayArtillery` (termina se já pode atirar da cobertura segura; continua enquanto a artilharia pede fuga), `EndGoToCoverPoint` (sempre termina; se em cobertura dentro de fumaça, queima a cobertura por 10 s), `EndTurnAway` (continua enquanto desvia da luz), `EndRunAwayGrenade` (termina em boa cobertura; continua com granada ou artilharia), `EndLayNode` (continua sob artilharia), `EndShootFromCover` (continua em boa cobertura contra granada), `EndHeal` (continua se granada + BTR + inimigo atirável, ou em boa cobertura), `EndShootFromPlace` (continua em boa cobertura contra granada ou artilharia), `EndRunToCover` (continua até entrar), `EndStimulators` (continua em boa cobertura), `EndHoldPosition` (`:446-462`; com artilharia ativa chama `method_13` e **descarta o resultado**), `EndFlashed` (continua enquanto cego).
- **Fins que terminam sempre** (a decisão é reescolhida a cada frame): `EndGoToPoint`, `EndStandBy`, `EndKhorovodChristmasEvent`, `EndDoGiftChristmasEvent`, `EndDogFight`, `EndRunToStationary`, `EndPanicSitting`, `EndRunToEnemyZigZag`, `EndRunToEnemy`, `EndSuppressFire`, `EndRepairMalfunction`, `EndSearch`, `EndSimplePatrol`, `EndAttackMoving`, `EndSuppressGrenade`, `EndRunAndThrowGrenadeFromPlace`, `EndOneMeleeAttack`, `EndHealAnotherTarget`, `EndAxeTarget`, `EndShootFromStationary`, `EndSuppressStationary`, `EndGrenadeSuicide`, `EndLeaveMap`, `EndDeadBody`, `EndFriendlyTilt`, `EndEatDrink`, `EndWatchSecondWeapon`, `EndRunToCoverZigZag`, `EndFollowerPatrolItem`, `EndAlternativePatrol`, `EndTakeItem`, `EndDropItem`, `EndGestus`, `EndPeaceful`, `EndPeaceHardAim`, `EndPeaceLook`, `EndGoToEnemy`, `EndShootToSmoke`, `EndDoorOpenRequest`, `EndWarnPlayer`, `EndFollowMeRequest` e os de depuração `EndDebugMove`, `EndDebugRun`, `EndDebugDrop`, `EndDebugTake`, `EndDebugGestus`, `EndDebugLay`, `EndDebugGrenade`, `EndDebugMelee`, `EndDebugMeleeChange`, `EndDebugRotateHead`, `EndDebugRotate`, `EndDebugRunToPoint`, `EndDebugRunToCloseCover`, `EndDebugShoot`, `EndDebugStationary`, `EndDebugWeaponChange`.

## 2. `GClass118` — Malfunction
- Constantes `Float_3` (25 s, janela do "segurar primeiro") e `Float_4` (0,25 s, duração); `Float_5` (hora do último "segurar"). Construtor `GClass118`. `Name`: `"Malfunction"`. `GetCustomData`: texto de depuração da pane.
- `ShallUseNow`: a arma tem pane.
- `GetDecision` (`:22-39`): se está recarregando, manda recarregar de novo; se o último "segurar" foi há mais de 25 s → **segura 0,25 s**; senão, fora de cobertura e sem a chance `REPAIR_MALFUNCTION_IMMEDIATE_CHANCE` (25%) → **corre para cobertura**; senão conserta (`repairMalfunction`) e zera `Float_5`.
- `EndHoldPosition` (0,25 s); `EndDogFight`, `EndAttackMoving`, `EndShootFromCover`, `EndShootFromPlace`, `EndShootToSmoke`, `EndSuppressFire`, `EndGoToEnemy`: terminam se há pane (para esta camada assumir); `EndRepairMalfunction`: termina quando a pane acabou; `EndRunToCover`: termina ao entrar, sem poder correr ou cobertura queimada.

## 3. `GClass87` — Help (ajuda, regras do Killa)
- **Estado:** `Float_3` (20 m: distância para começar a luta; ajustável no construtor), `Float_4` (50%: chance de correr em vez de andar até o inimigo), `Int_1` (ataques de perto seguidos), `CustomNavigationPoint_0` (cobertura escolhida), `List_0` (inimigos próximos: **montada e nunca usada**), `Bool_4` (forçar nova busca de cobertura), `Gclass528_0` (detector de valor ruim do zigue-zague), `Gclass412_0` (conector de distâncias entre bots do `BotsController`), `Vector3_0` (posição anterior no zigue-zague), `Vector3_1` (deslocamento aleatório de 5 a 8 m, sorteado uma vez), `Bool_5` (segurando dentro de cobertura), `Float_5` (próxima busca de cobertura, 5 s), `Float_6` (15 m do chamador). Construtor `GClass87`. `Name`: `"Help"`.
- `ShallUseNow`: `CalledData.MayUse` (foi chamado: `BotCallForHelp.CallForSavages` pelas camadas dos bosses `GClass158`, `GClass159`, `GClass161`, `GClass162`; zona do Rogue `ExUsecBrainClass.method_15`; e `GClass430`, `GClass441`).
- `OnActivate` assina `OnGrenadeThrowStart` (`method_13`: ao lançar granada com o alvo sem tiro, **segura `KILLA_AFTER_GRENADE_SUPPRESS_DELAY` = 2 s**); `Dispose` cancela. `HoldFor` marca `Bool_5` se em cobertura.
- `FindPoint`: recarregando → busca de cobertura perto do alvo do chamado (`method_15`, 75 m); senão devolve a cobertura guardada.
- `GetDecision` (`:107-184`): **sem inimigo**: vai até o alvo do chamado (`method_17`: caminho até o ponto, ou ao ponto de NavMesh a 8 m; um `NavMeshPath` novo e um `Debug.DrawRay` esquecido), ou até a posição do inimigo prioritário do grupo chamador; a menos de 2 m, segura 4 s; senão segura na cobertura ou corre para uma. **Com inimigo**: monta `List_0` (inimigos a menos de 45 m e 5 m de altura) e não usa; alvo invisível → atira na fumaça, fica na cobertura dentro da fumaça, ou avança (`method_16`: 50% correr, 50% andar); alvo além de 20 m → atira parado (visível) ou avança; perto → `method_19`.
- `method_19` (`:404-433`): busca cobertura de tiro entre o bot e o alvo (25 m, defesa mínima `MIN_DEFENCE_LEVEL`: PMC 5, Scav 22); alvo sumido há mais de `KILLA_START_SEARCH_SEC` (40 s) → **procurar**; briga de perto → dogfight; até `KILLA_CLOSE_ATTACK_DIST` (8 m) → `method_20` (atira se pode, contando ataques, senão avança); até `KILLA_MIDDLE_ATTACK_DIST` (22 m) → `method_21` (atira se pode; em cobertura segura até `KILLA_HOLD_DELAY` = 5 s; depois de `KILLA_CLOSEATTACK_TIMES` (3) ataques sem ver, segura `KILLA_CLOSEATTACK_DELAY` = 10 s; sem tiro e pente abaixo de 60% → recarrega e corre para cobertura; senão `method_22`: avança em **zigue-zague**); mais longe → `method_23` (atira se pode; sem cobertura avança ou segura; na cobertura avança; senão corre para ela).
- `method_18` (`:381-402`): **separação**: se o bot mais próximo (pelo conector) está a menos de 1 m e é bot de `Id` maior, vai a um ponto 2 m à esquerda (perpendicular ao inimigo); senão atira parado.
- `method_14` (a cada 5 s, longe mais de 15 m do chamador) e `method_15`: busca de cobertura perto do alvo do chamado. `CanSearchEnemy`: falso (a procura só entra pelo `method_19`).
- **Fins:** `EndGoToEnemy` (termina ao poder atirar), `EndGoToPoint` (termina ao ver/poder atirar ou ao chegar), `EndRunToCover` (termina ao entrar ou em briga de perto), `EndRunToEnemy` (no zigue-zague, termina se o deslocamento ficou inválido; termina ao poder atirar ou chegar a `REACH_DIST` = 0,5 m), `EndDogFight` (padrão), `EndAttackMoving` (termina sem alvo, em briga de perto, em cobertura ou com o alvo sumido há 4 s), `EndHoldPosition` (termina ao ter inimigo; sem alvo do chamado, troca para a cobertura melhor e busca outra se está a mais de 15 m do chamador; termina ao acabar o tempo ou ao sair da cobertura).

## 4. `GClass84` — FightRequest (pedido de luta)
- Construtor `GClass84`. `Name` (`:47-54`): `"FiReq:" + tipo do pedido` ou `"FightReqNull"`: **concatena a cada chamada** (aloca; o BigBrain remove camadas por nome, 00b).
- `ShallUseNow` → `method_13` (`:246-265`): há pedido, não é de modo paz, e pode prosseguir; se não pode e o pedido manda encerrar, descarta o pedido.
- `GetDecision` (`:12-45`): supressão → `suppressFire`; segue-me → `followMeRequest`; ataque perto → ir ao inimigo; segurar, esconder, esperar → segurar; granada → lançar parado; granada de um ponto → correr e lançar; ir à cobertura → segurar (já está), andar ou correr; outro → segurar ou cobertura ("Error").
- `FindPoint`: o pedido pode dar o ponto (`BotRequest.FindPoint`); senão o padrão.
- **Fins:** `EndSuppressFire`, `EndSuppressGrenade`, `EndFollowMeRequest`, `EndDoorOpenRequest`: continuam enquanto o pedido é desse tipo; `EndRunAndThrowGrenadeFromPlace` e `EndThrowGrenadeFromPlace`: continuam com pedido de granada (`GClass599`) ativo; `EndWarnPlayer`: continua enquanto há aviso ao jogador; `EndGoToCoverPoint`, `EndRunToStationary`, `EndRunToEnemy`, `EndGoToPoint`, `EndRunToCover`, `EndGoToEnemy`: terminam com pedido "esperar" (e alguns com "segue-me"); `EndGoToEnemy` continua com "ataque perto"; `EndHoldPosition`: termina sem pedido ou com "segue-me", senão pergunta ao pedido; `EndDogFight`, `EndSimplePatrol`, `EndAlternativePatrol`, `EndAttackMoving`: terminam sempre.

## 5. `Class105` — Pursuit (perseguição do "machado")
- Construtor `Class105`. `Name`: `"Pursuit"`. Condicional no cérebro (`withPursuit`).
- `ShallUseNow` (`:61-69`): **procura o alvo prioritário a cada avaliação** (`PriorityAxeTarget.FindTarget`) e age se há inimigo perseguível dentro do raio.
- `GetDecision`: precisa de primeiros socorros → cura (na cobertura; se levou tiro em 20 s, corre para cobertura antes); há alvo e ponto → `axeTarget`; fora de cobertura → correr para cobertura; senão segura 3 s.
- `EndHoldPosition` (termina ao ver o alvo, ao fim do tempo, fora da cobertura ou depois de 10 s na cobertura), `EndAxeTarget` (continua enquanto há perseguível e não precisa curar), `EndRunToCover` (padrão).

## 6. `GClass88` — GroupForce (ataque em grupo)
Herda **toda** a `GClass87` (ajuda com regras do Killa). Construtor `GClass88`. `Name`: `"GroupForce"`. `ShallUseNow`: tem inimigo, ou foi chamado com alvo. Usada pelo CursAssault (50) e pelo Rogue (95, ligada pela zona, N09).

## 7. `GClass81` — StationaryWithSuppress (arma fixa)
- `String_0` (`"StationaryWS"`, devolvido por `Name`), `Float_3` (3 s, constante), `Float_4` (bloqueio de 120 s), `AbstractSuppressStationary_0` (lógica de supressão atual). Construtor `GClass81`.
- `ShallUseNow` → `method_14` (há arma fixa livre para o bot e com munição) e `method_13` (não bloqueado; sem tiro levado em 5 s → sim; levou tiro e sem alvo → não; levou tiro e não atira há 6 s → **bloqueia 120 s**).
- `GetDecision`: longe da arma → correr até ela; supressão pronta → `suppressStationary`; já pegou → atirar da arma; senão pega e atira.
- `EndSuppressStationary` (`:100-130`): ⚠️ termina com "not free" quando `curLink.IsFree(Id)` é **verdadeiro**; o `EndShootFromStationary` usa `!IsFree` para o mesmo caso. Provável inversão: a supressão termina no primeiro frame em que a arma está livre para o próprio bot. Também termina sem acertar há 3 s, ao ver o alvo ou ao parar a supressão. `EndShootFromStationary`: termina para iniciar supressão; `EndHoldPosition`: termina sem alvo, para pegar a arma ou ao ver; `EndRunToStationary`: padrão.

## 8. `GClass40` — MarksmanEnemy (Scav atirador)
Herda `GClass38` ("longe e calmo", N07a §3).
- `Float_4` (próximo teste de deitar, 3 s), `Boolean_0` (alvo visível e atirável). Construtor `GClass40`. `ShallUseNow`: tem inimigo. `Name`: `"MarksmanEnemy"`.
- `GetDecision`: longe e calmo → segurar/correr; briga de perto → dogfight; vendo → **deita** se dá para atirar deitado (`BotLay.CanShootPos`, N06d), senão atira parado; em cobertura → deita; senão corre para cobertura.
- `EndHoldPosition` (continua enquanto longe e calmo), `EndShootFromPlace` (termina para dogfight, sem visão, se levou tiro em 5 s, ou a cada 3 s se dá para deitar), `EndLayNode` (termina com alvo a menos de 5 m, dogfight, ou tiro levado sem poder atirar), `EndDogFight` e `EndRunToCover` (padrão).

---

## 9. Patches de mods nesta área

Nenhum patch nestas camadas. O BigBrain e o SAIN atuam por cima (inserindo/removendo camadas por nome); a `FightRequest` tem nome variável, o que dificulta removê-la por nome (00b).

---

## 10. Conclusões do bloco para o Cortex

| # | Conclusão | Uso |
|---|---|---|
| C1 | `AvoidDanger` (80) fica acima de todo o combate: flash, luz, artilharia, granada, BTR, fumaça, mina. | A hospedeira do Cortex deve ficar **abaixo** dela (ou reimplementar essas reações), senão o bot ignora granada e artilharia. |
| C2 | A ajuda (`Help`) e o ataque em grupo (`GroupForce`) usam regras de assalto do Killa (8 m / 22 m / 40 s), com zigue-zague e a regra de **separação** (2 m de lado se um colega está colado). | Base útil para "reforço chegando"; a separação vira regra geral do esquadrão no Cortex. |
| C3 | Pedidos de grupo cobrem muita coisa (supressão, segue-me, cobrir), mas quase ninguém pede (N05b). | O coordenador do Cortex pode emitir esses pedidos e reaproveitar os nós existentes. |
| C4 | Arma travada: segurar 0,25 s, depois 75% correr para cobertura antes de consertar. | Comportamento razoável; manter. |
| C5 | Atirador de elite: deita sempre que pode atirar deitado. | Manter; o Cortex pode escolher posição elevada antes. |
| C6 | Defeitos: provável inversão em `EndSuppressStationary`; distância à granada medida do bot em `AvoidDanger.FindPoint`; `List_0` da ajuda montada e não usada (laço por inimigos a cada decisão); `Debug.DrawRay` esquecido; resultado de `method_13` descartado; `Name` da `FightRequest` aloca a cada chamada. | Lista de correção e de custo. |

## 11. Pendências para os próximos blocos
1. **N08:** as 13 camadas de paz, patrulha, loot e extração (`Class99`, `GClass46`, `GClass166`, `GClass139`, `GClass83`, `Class103`, `GClass174`, `GClass132`, `GClass117`, `GClass133`, `GClass86`, `GClass75`, `GClass119`).
2. **Catálogo:** `BotCallForHelp`, `BotCalledData`, `BotRequest` e filhos (`GClass599`), `PriorityAxeTarget`, `AbstractSuppressStationary`/`SuppressStationary`, `BewareArtillery`, `BotBewareBTR`, `BotBewarePlantedMine`, `BotTurnAwayLight`, `GClass528`, `GClass412`/`GClass413` (conector de distâncias), `GClass122` (lê `LastUseAvoidLayer`), as camadas de boss que chamam os Scavs (`GClass158`, `GClass159`, `GClass161`, `GClass162`).
3. **Em jogo:** a supressão com arma fixa (Rogue) para confirmar a inversão do `EndSuppressStationary`.

## Checklist de cobertura (N07b)
Conferida com `checar_cobertura.py` contra [`N07b-inventario-membros.md`](N07b-inventario-membros.md), por seção de tipo, com a checagem de frases-padrão.
