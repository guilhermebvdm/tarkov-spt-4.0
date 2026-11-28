---
title: EFT núcleo — N06a — Percepção do inimigo
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: 2026-10-28
authors: [Saraiva, Claude]
status: aprovado
executor: Claude
---

# EFT núcleo — N06a — Percepção do inimigo

> Caminhos relativos a `references/eft-decompiled/Assembly-CSharp/`. Chamadas, campos e patches confirmados com `scripts/il-index`. Valores lidos de `references/spt-source/.../database/bots/types/*.json` (PMC `usec` e Scav `assault`, dificuldade normal) e de `bots/core.json`; padrões das classes `BotGlobal*Settings` quando o JSON não traz a chave. Inventário: [`N06a-inventario-membros.md`](N06a-inventario-membros.md) (11 arquivos, lista em [`N06a-lista-arquivos.txt`](N06a-lista-arquivos.txt)).
> O N06 foi dividido em três: **N06a** (este: o que o bot sabe de cada inimigo, visão por parte do corpo, escolha do alvo, audição), **N06b** (cobertura e caminhos) e **N06c** (perigo, procura, corrida e deitar). Entraram vizinhos que não estavam no escopo original de 406 arquivos: `GClass542`, `LookAllDataClass`, `BotCurrentEnemiesClass`, `LastSoundsController`, `PlaceForCheck` e `GClass474`. As variantes por boss (`GClass472`, `GClass473` do controlador; `GClass475` a `GClass482` do escolhedor) ficam para o catálogo.

## Resumo em linguagem simples

**Cada bot tem uma ficha por inimigo** (`EnemyInfo`). Ela guarda distância, se o inimigo está visível, se dá para atirar, quando foi visto pela última vez e em que parte do corpo mirar. A ficha é atualizada pela checagem de visão do N04a, que roda em rodízio (a cada 0,1 s com até 10 bots; no máximo 0,6 s).

**Como o bot "vê" alguém:**
1. Os inimigos ficam numa lista ordenada por distância. Os **6 mais próximos** recebem checagem fina (braços, pernas e cabeça: 5 partes); o 7º e o 8º, média (2 braços); os demais, só o tronco. Além de 90 m, cai para média; além de 160 m, só o tronco.
2. Para cada parte: está no setor de visão? está dentro da distância de visão? Se sim, um **raio** dos olhos até a parte (`Physics.Linecast`) e uma checagem de **fumaça**. Se a parte está visível, um **segundo raio** da arma até ela, para saber se dá para atirar.
3. Mato, árvore e fumaça não bloqueiam: **atrasam**. Quanto mais metros de folhagem no caminho, mais devagar o inimigo "aparece".
4. A visibilidade é um medidor de 0 a 1 que **enche com o tempo**. A velocidade depende de distância, ângulo em relação ao olhar, pose do inimigo (deitado demora mais), sinalizador, chuva, neblina, mato e se viu o mesmo inimigo há pouco. Só quando chega a 1 o inimigo vira "visível".
5. No primeiro contato: chance de atrasar a mira (80%) e, se o inimigo está de costas, chance de errar o próximo tiro (PMC 85%, Scav 100%).

**Escolha do alvo** (`BotEnemyChooser`): entre os inimigos vivos, já vistos e ainda "lembrados" (60 s PMC, 52 s Scav), ganha o de menor peso. Peso = distância + 100 000 se não está visível nem pressentido, + 1 000 se só pressentido, + 20 000 se não dá para atirar, e um extra que cresce com o tempo desde o último tiro levado dele. Ou seja: **o mais perto que dá para acertar**, com preferência para quem acabou de atirar no bot.

**Audição** (`BotHearingSensor`): **todo som** do jogo (passo, tiro, porta) é entregue a **todos os bots**. Cada um decide se ouviu só pela distância (sensibilidade × força do som), **sem paredes**. Passos têm chance de não serem ouvidos entre a distância "perto" e "longe". Ouviu → o grupo ganha um ponto de busca com erro (a 40 m, até ±15 m para Scav); tiro passando perto → "sob fogo".

**Achados principais:**
- ⚠️ **O jogo base cancela o dano de alguns tiros dos bots em jogador humano** (`GClass474.ShouldApplyDamage`, chamado de `Player.ApplyShot`). O tiro acerta, mas o dano é descartado se: o bot acerta a **cabeça a mais de 3 m**; o bot (Scav) está **andando** e o alvo a mais de 5 m; o bot está **trocando de pose** perto do chão; acabou de **correr**; ou são os **2 primeiros tiros a mais de 95 m**. **O SAIN já desliga isso** (`RemoveSkillIssueController`, transpiler que faz devolver sempre "aplica"). O Cortex precisa decidir o que fazer quando o SAIN sair.
- ⚠️ **Estado de "dá para atirar" compartilhado entre bots.** As partes do corpo (`EnemyPart`) são do **jogador alvo**, uma só para todos os bots que olham para ele. Cada bot grava nelas o resultado do seu raio (`CanShoot`, ponto de mira). Quando a camada de mira escolhe onde atirar, lê o valor do **último bot que checou**, não necessariamente o dele. Perto, o tronco nem é checado (não está na lista de 5 partes), então o "dá para atirar no tronco" fica com um valor velho.
- **Audição sem paredes e cara:** um som chega a todos os bots; o Scav sem alvo **aloca uma tarefa atrasada com closure por som, antes de testar a distância** (até sons a 500 m).
- **Custo da visão por inimigo:** até 5 partes × (1 raio de visão + 1 teste de fumaça + 1 raio de tiro) por checagem. Com 6 inimigos perto, até 30 raios por bot a cada 0,1 a 0,6 s.
- **O SAIN usa esta visão:** chama `EnemyInfo.CheckLookEnemy` e `SetVisible` do próprio laço (`SAINBotLookClass.UpdateLookForEnemies`). Trocar a visão no Cortex mexe no que o SAIN consome.
- ⚠️ **Suspeita no SAIN:** o patch dele em `BotHearingSensor.Init` **pula** a audição vanilla quando o SAIN está **desligado** para o bot e a mantém quando está ligado. Parece invertido; conferir no bloco do SAIN.

---

## 1. `EnemyInfo` — a ficha de um inimigo

### 1.1 Estado
- **Identidade e donos:** `Person` (o `IPlayer` inimigo), `ProfileId`, `EnemyPlayerId` (o `Id` do jogador, via `AllParts[body]`), `Nickname` (lê o perfil a cada chamada), `Owner` (o bot), `GroupOwner` (o `BotsGroup`), `GroupInfo` (`BotSettingsClass`, a ficha **do grupo** sobre esse inimigo: última posição, último avistamento, supressão).
- **Visão (estado próprio):** `EnemyVision` (`GClass543`: tipo, "dá para atirar" e nível somados das partes), `VisibleType`/`VisibleType_1`, `PreviousVisibleType` (só para log), `CanShoot`/`CanShoot_1` (escrito por `SetCanShoot`), `IsVisible`, `VisibilityLevel` (lê `EnemyVision.VisibilityLevel`), `VisibilityLevel_1` (**sem uso**; só declarado), `VisibilityChangeSpeedK` (velocidade do medidor, §1.4), `LastCheckVision`, `LastChangeVisionTime`, `LastChangeVisionTypeTime`.
- **Partes do corpo:** `AllParts` (as `EnemyPart` **do jogador alvo**, compartilhadas, §1.6), `AllPartsVision` (um `GClass542` por parte, **deste bot**), `ActiveParts`, `AllActiveParts` (as ativas ou, se vazias, `FarParts`), `Maxparts`, `MiddleParts`, `FarParts`, `ForceHeadCheck` (`CHECK_HEAD_ANY_DIST`; falso para PMC e Scav), `CheckPartCanShootOnlyIfVisible` (virtual, verdadeiro), `LastPartToShoot`, `NextPartRndTime`.
- **Prioridade:** `Priority` (Alta/Média/Baixa), `PriorityIndex`/`PriorityIndex_1` (posição na lista ordenada do controlador; o setter troca o conjunto de partes, §1.2), `Distance`/`Distance_1` (o setter chama `EnemiesController.UpdateFor`, §4), `Direction`, `CurrPosition` (posição do transform).
- **Tempos pessoais:** `HaveSeenPersonal`, `FirstTimeSeen`, `PersonalSeenTime`, `PersonalLastSeenTime`, `PersonalLastPos`, `PersonalLastShootTime` (lido por duas camadas e pelo `GClass475`), `PersonalShoot` (tiros do bot nesse inimigo; lido pelo `GClass474`), `AddTime`, `FirstTimeShoot` (escrito em `BotEnemiesController.ShootDone`), `LastDoHitTime` (escrito em `HitTarget`; **nenhum leitor**), `LastGetHitTime` (lido por `AdditionalWeightCauseHit`).
- **Do grupo (atalhos):** `TimeLastSeen` (`EnemyLastSeenTimeSense`), `TimeLastSeenReal` (`EnemyLastSeenTimeReal`), `HaveSeen` (visto alguma vez), `EnemyLastPosition`, `EnemyLastPositionReal`, `EnemyLastPositionCheck` e `EnemyWeaponRootLastPos` (os dois últimos fazem busca no dicionário `GroupOwner.Enemies` e **não têm chamador**).
- **Outros:** `IgnoreUntilAggression` (eventos de Natal e Khorovod), `CanISearch` e `SearchIndex` (escritos pelo `BotsGroup.method_10`, quem do grupo vai procurar; `SearchIndex` **nunca é lido**), `MissRemain` (erros de propósito restantes, inicia em `MISS_ON_START` = 2; §5).
- **Logs (estáticos):** `EnemyBuilder`, `PartBuilder`, `VisibilityKBuilder` (`StringBuilder` compartilhados por todos os bots).

### 1.2 Construção e conjuntos de partes — construtor `EnemyInfo` (`:227-259`), `method_0`, `method_1`, `method_2`, `method_5`, `smethod_0`
- O construtor `EnemyInfo` lê `MISS_ON_START`, guarda o grupo, a ficha do grupo e o perfil, aponta `AllParts` para `enemy.MainParts`, cria um `GClass542` por parte e monta os conjuntos com `smethod_0` (adiciona só se a parte existe): `MiddleParts` = braços (+ cabeça se `MIDDLE_DIST_CAN_SHOOT_HEAD`, falso por padrão); `FarParts` = tronco; `Maxparts` = braços, pernas e cabeça (a cabeça entra porque `ForceHeadCheck` é falso). **O tronco só está no conjunto de longe.** Termina com `method_0`.
- `method_0` ativa `FarParts`; `method_1`, `MiddleParts`; `method_2`, `Maxparts`. O setter de `PriorityIndex` (`:168-193`) escolhe: índice < 6 (`CLOSE`) → Alta; < 8 (`MID`) → Média; senão Baixa.
- `method_5` (`:590-621`, a cada checagem) aplica a distância por cima da prioridade: além de `FAR_DISTANCE` (160 m) → longe; além de `MIDDLE_DIST` (90 m) → média (baixa continua longe); perto → pela prioridade.

### 1.3 A checagem — `CheckLookEnemy` (`:491-578`), `method_3`, `method_4`, `method_6`, `smethod_1`, `IsFullDisappear`, `IsFullDissapearGreen`
Chamado pelo `LookSensor.CheckAllEnemies` (N04a) e pelo **SAIN** (`SAINBotLookClass.UpdateLookForEnemies`). Passos:
1. Sai se o transform do inimigo sumiu. Recalcula `Direction` e `Distance` (o setter reordena a lista, §4) e a velocidade do medidor (`method_9`, §1.4). Atualiza `MinDistance` do `LookAllDataClass`.
2. `method_5` escolhe o conjunto de partes. `method_4` dá a distância extra de visão: com lanterna do inimigo ligada e visão do bot curta (`ENEMY_LIGHT_START_DIST`: PMC 90 m, Scav 40 m), soma `ENEMY_LIGHT_ADD` (PMC 48, Scav 45); senão 1.
3. "Ainda pressente": `IsFullDisappear` (`:374-377`, perdeu a visão há mais de `GOAL_TO_FULL_DISSAPEAR`: PMC 0,2 s, Scav 0,25 s) e `IsFullDissapearGreen` (`:379-382`, `GOAL_TO_FULL_DISSAPEAR_GREEN` = 0). Cego por flash: sem pressentir e sem extra.
4. Máscara: sem `LOOK_THROUGH_GRASS`, a menos de 5 m (`NO_GREEN_DIST`) usa a máscara com terreno e folhagem; a menos de 5 m (`NO_GRASS_DIST`), sem grama. Acima disso, a máscara do `LookSensor`.
5. Cabeça forçada (só se `ForceHeadCheck`) e cada parte ativa: `GClass542.CalculatePartVisibility` (§2) + `EnemyPart.CheckCanShoot` (segundo raio, da arma; `EnemyPart.cs:138-186`) + `smethod_1` (soma: "dá para atirar" se alguma parte dá; tipo = o maior entre as partes). Nível = o maior das partes.
6. `method_17` (log), `SetCanShoot`, `SetVisible` (§1.5), `method_6` (troca o tipo e marca `LastChangeVisionTypeTime`).
7. Visível: `method_3(true)` só se o tipo é "visível" (marca `PersonalLastSeenTime` e `PersonalLastPos`), senão `method_3(false)`; adiciona um `BotReportsDataClass` em `ReportsData` (**uma alocação por inimigo visível por checagem**); se acabou de aparecer, `ShallRecalcGoal`. Não visível: `method_3(false)`.
- `method_3` (`:462-470`) marca a hora da troca de visão e repassa ao grupo (`SetLastVisionChange`).

### 1.4 Velocidade do medidor — `method_9`, `method_10`, `method_11`, `method_12`, `method_13`, `method_14`, `method_15`, `smethod_2`
`method_9` (`:747-813`) multiplica os fatores:
- `method_13` distância: interpola de `MIN_DISTANCE_VISIBILITY_CHANGE_SPEED_K` (1,2) a `MAX_DISTANCE_VISIBILITY_CHANGE_SPEED_K` (PMC 0,5; Scav 0,3) pelo quadrado da distância normalizada até `MAX_DIST_CLAMP_TO_SEEN_SPEED` (100 m). Perto, enche 1,2×; a 100 m ou mais, 0,3× a 0,5×.
- `FlarePower` e `PoseVisibilityCoef` do inimigo (pose: deitado demora mais).
- `method_15` repetição: viu o mesmo inimigo há menos de `SEC_REPEATED_SEEN` (10 s) perto do mesmo lugar → `COEF_REPEATED_SEEN` (1 por padrão; sem efeito).
- `method_14` ângulo: curva `VisionAngCoef` pelo ângulo entre o olhar e o inimigo, pesada pela distância (`ANGLE_VISION_COEF_FILTER` = 20; quase só pesa longe). Com setor de visão cheio, ângulo fixo 0,1.
- `method_12` zumbi: coeficiente do evento de Halloween para infectados.
- `method_10` mato: **o próprio bot** dentro de arbusto com mais de 70% de folhagem → `INSIDE_BUSH_COEF` (0,2): enxerga 5× mais devagar.
- `method_11` clima: os dois dentro de prédio → 1; senão chuva e neblina do `LookSensor` (N04a).
- `RuntimeVisionEffectsK` (efeitos de visão do bot, como flash).
- Com log de visão ligado, monta o texto em `VisibilityKBuilder` com `smethod_2` (formata e alinha número). **Custo zero com log desligado.**

### 1.5 Visível e primeiro contato — `SetVisible` (`:279-372`), `method_18`, `method_19`
- **Perdeu a visão:** 35% de chance de falar "perdi"; se era o alvo, `Memory.LoseVisionCurrentEnemy`; avisa o grupo (`GroupOwner.LoseVision` → `BotCurrentEnemiesClass`, §9).
- **Ganhou a visão:** marca `HaveSeenPersonal`/`FirstTimeSeen`/`PersonalSeenTime`; sem alvo, pede ao grupo para recalcular (`CalcGoalForBot`); a menos de 25 m, chance de gesto ofensivo (PMC 0,01%, Scav 10%). **Percorre todos os inimigos para contar os visíveis**; mais de 3 → fala `HurtHeavy` (frase de "ferido grave", usada aqui como "estou cercado").
- **Já visto pelo grupo antes** (`HaveSeen`): `method_19` e, se ele não tratou, fala "contato repetido".
- **Primeiro contato do grupo:** 80% de chance de atrasar a mira (`FIRST_CONTACT_ADD_SEC`: PMC 0,1 s, Scav 0,05 s); `method_19` ou fala "primeiro contato" (se o grupo deixa); se não houve erros forçados, `method_18`.
- `method_18` (`:972-978`): se o inimigo olha **para o mesmo lado** que o bot (de costas para ele), chance `NEXT_SHOT_MISS_CHANCE_100` (PMC 85%, Scav 100%) de **errar o próximo tiro**.
- `method_19` (`:981-1006`): só para **humano** visto pela primeira vez e "difícil de ver" (`LookSensor.HardToSeeFor`): fala na hora; a mais de `FIRST_CONTACT_HARD_TO_SEE_MISS_SHOOTS_DISTANCE` (60 m) força **2 erros** (`FIRST_CONTACT_HARD_TO_SEE_MISS_SHOOTS_COUNT`).
- Fim: estatística pessoal (`AddGetVision`) e `GroupOwner.GetVision`.

### 1.6 Onde atirar — `GetPartToShoot` (`:439-455`), `method_7`, `method_8`, `method_16`, `GetBodyPartPosition`, `GetBodyPartVision`
Chamado pelos nós de mira (`GClass178`, `GClass179`, `GClass180`, `GClass181`, `GClass186`, `GClass187`), pelo `BotLay.CanShootPos`, pelo flash e pelo **SAIN** (`SAINShootData.GetEnemyPartToShoot`).
- Não visível: o tronco (`GetBodyPartPosition`) ou o pé (lança-granadas). Pressentido: `method_7`, a **última posição real + 0,8 m**.
- Visível: `method_8` (`:661-734`). Se o **tronco** dá para atirar, mira nele. Senão, pelo `AIMING_TYPE` (PMC 2, Scav 5; depois de `ANY_PART_SHOOT_TIME` = 900 s vira 1): 1 = qualquer parte; 2 = sem pernas; 3 = primeira ativa que dá; 4 = sem cabeça; 5 = sem pernas e sem cabeça; 6 = cabeça se visível, senão sem pernas e sem cabeça; outro = cabeça.
- `method_16` (`:869-894`): sorteia entre as partes ativas que dão para atirar (ou o tronco), **alocando uma lista a cada chamada**; troca de parte a cada `SHOOT_TO_CHANGE_RND_PART_DELTA` (9 s) ou se a atual deixou de dar.
- ⚠️ **Compartilhamento:** `AllParts` é `enemy.MainParts` (`Player.cs:28607`, criado uma vez por jogador). `EnemyPart.CanShoot`, `CanShootLastValue`, `LastShootCastOffsetLocal` e `LastVisibilityCastOffsetLocal` são escritos por **cada bot** que checa esse jogador. A leitura em `method_8`/`method_16` acontece depois, no nó de mira, e pega o valor do último bot. Além disso o tronco não está em `Maxparts`, então perto o `CanShoot` do tronco não é refeito por este bot. Impacto provável: escolha de parte com base na linha de tiro de outro bot (inclusive mirar no tronco escondido). **Medir em jogo.**
- `GetBodyPartVision` devolve o `GClass542` do tronco (lido pelo `ActorDataStruct`).

### 1.7 Consultas, supressão e diversos — `ShallKnowEnemy`, `ShallKnowEnemyLate`, `AdditionalWeightCauseHit`, `SetIgnoreState`, `SetSuppressEndTime`, `IsSuppressed`, `ShallISuppress`, `SetLastShootTime`, `GetLastBodyHitDistance`, `HaveNightVision`, `SetCanShoot`, `GetDebugInfo`, `ToString`, `method_17`, `method_20`, `method_21`, `Dispose`
- `ShallKnowEnemy` (`:384-387`): visto pelo grupo há menos de `TIME_TO_FORGOR_ABOUT_ENEMY_SEC` (PMC 60 s, Scav 52 s). `ShallKnowEnemyLate` (`:389-397`): entre `TIME_TO_FIND_ENEMY` (PMC 18 s, Scav 22 s) e o esquecimento; usado pela procura (`BotSearchData`, N06c).
- `AdditionalWeightCauseHit` (`:266-277`): se não visível ou sem tiro, soma `1200 × segundos desde o último tiro levado` (até 10 000) ao peso da escolha. Quem acabou de atirar no bot pesa menos (é preferido).
- `SetIgnoreState`: liga `IgnoreUntilAggression`.
- `SetSuppressEndTime`, `IsSuppressed` e `ShallISuppress` repassam à ficha do grupo (supressão é **por grupo**; lida por 7 camadas de combate).
- `SetLastShootTime` (`:628-633`): chamado pelo `FirearmController` a cada tiro; conta `PersonalShoot` e repassa ao grupo.
- `GetLastBodyHitDistance`: distância do último raio do tronco (lança-granadas).
- `HaveNightVision` (`:472-479`): procura componente de NVG no capacete do inimigo com LINQ (aloca); só um chamador (seguidor sob ataque, `GClass448`).
- `GetDebugInfo` e `ToString`: texto de depuração (interpolação; só com log).
- `method_17` (`:896-959`): com log de visão ligado, monta texto por parte (via `method_20`/`method_21`, as lambdas geradas) e **limpa sem gravar** (o texto nunca sai); com log desligado só limpa `VisibilityKBuilder`.
- `Dispose` (virtual, vazio): sobrescrito em `GClass540` e `GClass541`.

---

## 2. `GClass542` — visibilidade de uma parte do corpo
Um por parte, por inimigo, **por bot**. Alias comunitário: `EnemyPartVision`.

- **Estado:** `Visible`/`Bool_0`, `VisibleType`/`EenemyPartVisibleType_0`, `HasLineOfSight`/`Bool_1`, `BotToTargetObstacleType`/`ElookObstacleType_0` (nada, grama, árvore, fumaça), `VisibilityDuration`/`Float_0`, `ObstaclePenetrationDepth`/`Float_1` (metros de obstáculo atravessados), `ObstacleType`/`Byte_0`, `VisibilityLevel`/`Float_2` (o medidor de 0 a 1), `BotToTargetHit` (último `RaycastHit`), `Float_3` (última hora visível), `Bool_2` (obstáculo é vegetal ou fumaça), `Float_4` (último incremento, log), `Int_0` (granadas de fumaça no raio), `Bool_3` (**sem uso**), `Float_5` (fator de obstáculo), `Bool_4` ("verde transparente": o inimigo está dentro da própria moita), `SphereCollider_0` (fumaça atingida), `Float_6` (velocidade final, log).
- `CalculatePartVisibility` (`:186-192`): `method_4` (raios) → guarda a velocidade → `method_0` (medidor). Considera "pressente verde" também quando o obstáculo é vegetal e o inimigo está dentro dele.
- `method_4` (`:274-296`): **fora do setor de visão ou além da distância** (+ extra de lanterna) → sem linha de visão, **sem raio**. Senão, ponto-alvo na parte (`GetPartRaycastTarget`: repete o ponto anterior se havia visão, senão sorteia outro no colisor), `method_5` e `method_6`.
- `method_5` (`:298-336`): **`Physics.Linecast`** dos olhos até a parte; se bateu em algo da camada de IA, ou se cruza **fumaça** (`BotSmokesVisionSystem.IsRayIntersectAnySmoke`, percorre as fumaças ativas), classifica o obstáculo por `smethod_0`. Com visão livre, árvore se o próprio bot está ≥ 95% dentro de folhagem.
- `smethod_0` (`:338-352`): tag `SmokeGrenade` → fumaça; senão busca no **cache global** `BotsController.AILayerLookObstaclesCache` (por `GameObject`); se não tem, classifica pela camada e **adiciona**. O cache só cresce durante a raid (a conferir quem o limpa; catálogo do `BotsController`).
- `method_6` (`:354-427`): mede quanto do raio atravessa o obstáculo: árvore com colisor esférico e fumaça pela interseção raio×esfera (`smethod_1`, `:429-485`); grama fixa 0,6 m. `method_7` transforma a profundidade em fator: `(1 − d / MAX_VISION_GRASS_METERS) / (1 + 1,5 d)` (PMC 0,8 m, Scav 0,4 m; com sinalizador do inimigo, 0,001 m: o sinalizador anula a folhagem); mínimo 0,001. Esse fator **multiplica a velocidade do medidor**, não bloqueia. Fumaça: "verde transparente" só se o alvo está dentro da nuvem; árvore: só se o inimigo está dentro da mesma árvore.
- `method_0` (`:199-216`) e `method_1` (`:218-222`): duração (`method_2`) e nível: sobe `Δt × velocidade × VISIBILITY_CHANGE_SPEED` (PMC 1,2, Scav 1) enquanto há linha de visão ou pressentir, desce `Δt × VISIBILITY_CHANGE_DECREASE_SPEED` (1) sem. Vira visível em 1, deixa de ser em 0. **Com velocidade 1 e fator 1, um inimigo leva ~1 s para "aparecer" perto e 2 s a 3 s a 100 m.**
- `method_2` (`:224-239`): a duração continua contando por `POSIBLE_VISION_SPACE` (1,2 s) depois de perder a linha de visão.
- `method_3` (`:241-272`): tipo da parte: com linha de visão e visível → "visível"; pressentindo → "pressentido" ou "pressentido verde"; perdido → "não visível".
- `IsFullDisappearForShoot` (`:194-197`): sem ver há mais de `GOAL_TO_FULL_DISSAPEAR_SHOOT` (PMC 0,03 s, Scav 0,0001 s): o "pressentido" deixa de valer para atirar.
- `AppendLogInfo` (`:509-580`): texto por nível de log.

---

## 3. `LookAllDataClass` — o acumulador de uma checagem
Reaproveitado pelo `LookSensor` (e pelo SAIN). `ShallRecalcGoal` (alguém apareceu → recalcular alvo), `MinDistance` (inimigo mais próximo), `ReportsData` (lista de `BotReportsDataClass`, avisos ao grupo). `Reset` zera os três. A lista é reaproveitada, mas cada aviso é um objeto novo (§1.3).

---

## 4. `BotEnemiesController` — a lista de inimigos do bot
- **Estado:** `EnemyInfos` (dicionário `IPlayer` → ficha), `SortedInfos` (**vetor fixo de 100**), `CountEnemies`, `CLOSE` (6) e `MID` (8) (os limites de prioridade), `BestObservedEnemy` (escrito pela visão, lido pela cabeça; N04a), `MissController` (`GClass474`, §5), `HavePersuitableEnemy`/`HavePursuitableEnemy` (tem inimigo que "persegue": machado, por exemplo), `CanPersueAxeman`/`CanPursueAxeman` (`WILL_PERSUE_AXEMAN`: Scav sim).
- `Create` (`:79-91`): `GClass472` para o Javali, `GClass473` para Zryachiy e seguidores, senão o padrão. Construtor `BotEnemiesController` cria o dicionário e o `GClass474`.
- `AddNew` (virtual): cria a ficha (`EnemyInfo`); `SetInfo` (`:139-149`) registra, marca perseguição e põe no fim da lista ordenada. Ambos chamados por `BotMemoryClass.AddEnemy` (N05b); `AddNew` também pelo SAIN.
- `UpdateFor(EnemyInfo)` (`:151-162`, a cada mudança de distância): **um passo de ordenação por inserção**: troca com o vizinho de cima se ele está mais longe (`method_0`, a troca). Barato; a lista converge em algumas checagens. `UpdateFor(EnemyInfo, bool)` vazio, sem chamador.
- `Remove` (`:100-126`): `Dispose` da ficha, tira do dicionário, desloca o vetor e reindexa; recalcula perseguição com LINQ `Any` (lambda estática em `Class238`: `class238_0`, `func_0`, `method_0`). Chamado por `DeleteInfoAboutEnemy`, pelo SAIN e pelo **ICM** (`AggroHelper.NeutralizeAggro`).
- ⚠️ `SortedInfos` tem 100 posições e `SetInfo` não checa limite: o 101º inimigo **simultâneo** de um bot lança `IndexOutOfRangeException`. O inimigo entra na lista **no spawn**, não ao ser visto: `GClass575.AddBot` (`:197-227`) e `AddPlayer` (`:157-190`) registram todo bot de outro lado (ou todos, em "todos contra todos") e todo jogador hostil em cada grupo. Sai ao morrer ou desaparecer (`OnIPlayerDeadOrUnspawn` → `BotsGroup.method_18`, `:1291-1296`; `BotSpawner.DeletePlayer` → `DeletePlayerCauseDead`). Então o limite é de **hostis vivos ao mesmo tempo** visíveis para aquele grupo. `Remove` também lê `SortedInfos[i + 1]` e estoura com a lista cheia (100). A exceção nasce dentro do registro de spawn; o efeito no resto do spawn fica a conferir. Improvável com população normal; possível com cotas altas de bots (spawn dinâmico) mais muitos jogadores no Fika.
- `Activate` (no `BotOwner.method_10`): perseguição global e `MissController.Activate`.
- `CheckEnemyPursuit` (spawner): marca perseguição se o jogador está na lista. `IsEnemy`: `ContainsKey` (7 chamadores, bosses). `SetSameEnemy`: procura pelo `Id` e põe como alvo (só a camada `GClass160`). `HitTarget`: marca `LastDoHitTime` (sem leitor). `ShootDone` (do `ShootData`): primeira hora de tiro no alvo. `DrawGizmos`: depuração. `Dispose`: só o `MissController`.

---

## 5. `GClass474` — o controlador de "erros de propósito" (cancela dano)
Alias comunitário: `BotEnemiesMissController`.
- **Estado:** `BotEnemiesController_0`, `Float_0` (hora do último "correu"), `Float_1` (2 s de janela), `Int_0` (erros pendentes por corrida, máximo 2), `Int_1` (último `FireIndex`), `Bool_0` (o último foi cancelado), `Float_2` (5 m). Atalhos de configuração: `Boolean_0` (`MISS_AFTER_SPRINT`), `Boolean_1` (`MISS_TO_HEAD`), `Boolean_2` (`MISS_ON_MOVE`), `Boolean_3` (`MISS_ON_TRANSITION`), `Single_0` (`MISS_ON_CRITICAL_DIST`, 3 m). Construtor `GClass474` guarda o controlador.
- `Activate` assina `Mover.OnWayChanged` com `method_0`: ao trocar de caminho logo depois de correr, arma 2 erros.
- ⚠️ `Dispose` (`:59-65`) faz **`+=` em vez de `-=`**: assina de novo em vez de cancelar. O `Mover` é do próprio bot, então não prende objeto de outro (sem vazamento cruzado), mas é um defeito real (já apontado no N05a).
- `ShouldApplyDamage` (`:67-131`), chamado por `BotOwner.ShouldApplyDamage` dentro de **`Player.ApplyShot`** (`Player.cs:30411-30417`; devolve `null` = sem dano). Só vale para **alvo humano** e bala. Cancela o dano quando:
  1. o `FireIndex` é o mesmo do tiro anterior e o anterior foi aplicado (uma bala acerta uma vez; a conferir com chumbo de escopeta);
  2. transição de pose deitado/levantando, alvo a mais de 3 m (`MISS_ON_TRANSITION`: PMC e Scav sim);
  3. erros pendentes da corrida (2 s, alvo a mais de 3 m; `MISS_AFTER_SPRINT`: PMC e Scav sim);
  4. **cabeça a mais de 3 m** (`MISS_TO_HEAD`: PMC e Scav sim): **no vanilla, bot não mata humano com tiro na cabeça além de 3 m**;
  5. bot andando com caminho e alvo a mais de 5 m (`MISS_ON_MOVE`: Scav sim, PMC não);
  6. `method_1`: ainda há `MissRemain`, alvo além de `MISS_DIST` (95 m) e o bot deu até `MISS_FIRST_SOOTS` (2) tiros nele: consome um erro.
- **O SAIN desliga tudo isso** (`SAIN/Patches/Fixes/RemoveSkillIssueController.cs`: transpiler `ldc.i4.1; ret` em `BotOwner.ShouldApplyDamage`).

---

## 6. `BotEnemyChooser` — quem é o alvo
- `Create` (`:18-49`): variantes para teste, BigPipe, Glukhar e seguidores, arena, Zryachiy, Killa, Tagilla e o evento de vingança do Zryachiy; senão o padrão. Construtor `BotEnemyChooser`. `Activate` e `Dispose` vazios (virtuais).
- `FindDangerEnemy` (`:57-109`): **aloca uma lista** e junta os vivos, já vistos e lembrados (`ShallKnowEnemy`); chama `BetterEnemy`. Chamado pelo `BotCalcGoal.CalcGoalForBot` (ao ganhar visão sem alvo, ao ouvir algo, pelo grupo) e pela camada `GClass160`.
- `BetterEnemy` (`:115-175`): ignora `IgnoreUntilAggression` e quem está visível além de `MAX_AGGRO_BOT_DIST_UPPER_LIMIT` (400 m; a condição também exige estar além de `MAX_AGGRO_BOT_DIST`, 100 m; o texto do log diz "too close", mas o corte é de longe). Menor `CalcWeight` vence.
- `CalcWeight` (`:177-200`, virtual): o peso do resumo.
- **Log:** com trace ligado, `LoggerBuilder` novo por chamada, `OldHashPrepareLog`/`OldHashBetterLog` guardam o hash do texto (evitar repetir log). Sem trace, sem custo.

---

## 7. `BotEnemyLookData` — "o inimigo está me olhando?"
- `CHECK_PERIOD_SAFE` (0,5; literal no código), `DIST_TO_CHECK` (20; literal), `PrevCheckTime`, `NextCheckPeriod`, `PrevResult` (segundos acumulados sendo olhado), `CheckPeriod` (1 s), `OnlyIfVisible`. Construtor `BotEnemyLookData`.
- `DoCheck` (`:34-64`, no máximo a cada 0,5 s): alvo a menos de 20 m (e visível, se exigido) → `BotOwner.IsEnemyLookingAtMe`; acumula enquanto continua sendo olhado.
- `IsEnemyLookAtMeForPeriod`: olhado há mais de `period` segundos. Usado só por "parar de se curar" (`CheckMedsToStop`) e "encerrar segurar posição" (`GClass153`). **Chamado sob demanda pelas camadas**, não por frame.

---

## 8. `BotHearingSensor` — a audição
- **Estado:** `BotOwner`, `BotSettings`, `OnEnemySounHearded` (delegate; assinado pelo `ExUsecBrainClass` e lido pelo SAIN). Construtor `BotHearingSensor`.
- `Init` (`BotOwner.method_10`) assina **`BotEventHandler.OnSoundPlayed`**, um evento global; `Dispose` (no `BotOwner.Dispose`) cancela. Quem dispara: passos, interação e arrombamento (`MovementContext`), tiros (`PlayerAIDataClass.TryPlayShootSound`), sons do `BotsController` e o SAIN.
- `method_0` (`:50-76`, **para cada bot a cada som**): ignora mudo; com alvo, processa na hora; sem alvo, espera `HEAR_DELAY_WHEN_PEACE`/`HEAR_DELAY_WHEN_HAVE_SMT` (PMC 0 e 0; Scav 0,75 s e 0,5 s) com `AITaskManager.RegisterDelayedTask` e a closure `Class286` (`botHearingSensor_0`, `player`, `position`, `power`, `type`; `method_0` confere se o bot morreu). ⚠️ **A espera é criada antes de testar a distância**: cada passo de qualquer jogador gera uma closure e uma tarefa em **cada Scav sem alvo do mapa**.
- `method_1` (`:78-124`): ignora o próprio som (busca o jogador por `ProfileId` no `GameWorld` a cada som); ignora quem não é inimigo, exceto **tiro de neutro**, que vai para o `LastSoundsController` (§10); `method_6` testa a distância; passo → `method_7`; tiro a menos de `SOUND_TO_GET_SPOTTED` (2 m) → "fui descoberto"; segue para `method_2`.
- `method_6` (`:232-242`): ouvido se distância < `HearingSense × power` (PMC 2,9; Scav 1,85; × coeficiente de audição do bot). **Só distância: paredes e andares não contam.**
- `method_7` (`:244-258`): passo ouvido com certeza até `CLOSE_DIST` (PMC 26 m, Scav 10 m), nunca além de `FAR_DIST` (PMC 56 m, Scav 30 m), chance linear no meio.
- `method_2` (`:126-200`): ignora membro do próprio grupo. **Ouviu:** ponto de busca no grupo com erro uniforme de ±(distância / `DISPERSION_COEF`) em X e Z (passos: PMC 10, Scav 2,6; tiro: `DISPERSION_COEF_GUN` 40,6); a menos de `RESET_TIMER_DIST` (17 m), adianta a próxima olhada; dispara `OnEnemySounHearded`; tiro a menos de `BULLET_FEEL_DIST` (360 m): se não está muito perto (`BOT_CLOSE_PANIC_DIST`: PMC 1 m, Scav 2 m) e o atirador não aponta para ele (`method_5`), ponto de pânico "falso"; senão, `method_3` decide se a bala passou perto (projeção da linha de tiro a menos de √`BULLET_FEEL_CLOSE_SDIST` = 1 m): sim → pânico real, tiro na cobertura, **sob fogo** e, além de 100 m (`ENEMY_SNIPER_SHOOT_DIST`), fala "sniper". Sem alvo nenhum, recalcula o alvo do grupo. **Não ouviu, mas tiro passou perto:** "descoberto" se em cobertura e ponto de pânico falso.
- `method_5` (`:218-230`): o atirador aponta para o bot se o ângulo é menor que `SOUND_DIR_DEEFREE` (30°) e o desvio lateral na distância do bot é menor que 23 m.
- `method_3`: distância do bot à linha de tiro. `method_4` (raio do atirador até o bot): **sem chamador**.

---

## 9. `BotCurrentEnemiesClass` — inimigos "atuais" do grupo
Um por grupo. Alias comunitário: `BotGroupCurrentEnemies`.
- `ActiveEnemies` (inimigos vistos nos últimos `ENEMY_TO_BE_CURRENT` = 10 s; lido por "inimigos demais" do `GClass446`), `IBotTimer`, `BotsGroup_0`, `Float_0` (os 10 s), `action_0` (fundo do `OnCurrentCheck`, assinado pelo `GClass435`). Construtor `BotCurrentEnemiesClass`.
- `GetVision` (de `BotsGroup.SetEnemyPos`, a cada aviso de inimigo visto) → `method_1`: percorre os inimigos do grupo e conta; muda → dispara o evento.
- `LoseVision` (de `BotsGroup.LoseVision`): `method_2` para o temporizador anterior e **cria um temporizador novo** (11 s) com `method_0` → `method_1`. Um objeto por perda de visão por grupo.
- `Dispose`: para o temporizador (no `BotsGroup.Dispose`).

---

## 10. `LastSoundsController` — tiros de neutros
Um por grupo.
- `NeutralSounds` (vetor circular de 100 `GClass582`: jogador, posição e hora), `LastNeutralSoundIndex`, `IsCycle` (já passou de 50), `Group`, `ZeroGoalTarget` (lido pelo `BotCalcGoal`). Constantes `DIST_IS_KILLER_SQR` (25 = 5 m), `NeutralSoundsCount` (100), `NeutralSoundsCountHalf` (50), `OlD_TIME` (5 s). Construtor `LastSoundsController`.
- `AddNeutralSound` (`:38-52`, a cada tiro de neutro ouvido): **um `GClass582` e um `ZeroGoalTarget` novos por tiro**.
- `GetLastSound` e `PossibleKiller` (descobrir quem matou pelo tiro mais próximo nos últimos 5 s): **sem chamador**. `PossibleKiller` ainda tem um defeito de índice (pode ler a posição −1 antes de dar a volta), mas como ninguém chama, não afeta.

---

## 11. `PlaceForCheck` — lugar a verificar
- **Estado:** `BasePoint`, `Point` (`CustomNavigationPoint` opcional), `Position` (o ponto ou a base), `Type` (`PlaceForCheckType`), `IsDanger`, `CreatedTime`, `DieTime`, `CheckingPlayer` (quem do grupo vai verificar; escrito pelo `GoalTargetClass`), `Reacheble`, `IsCome`/`IsCome_1`, `Points2look` (até 5 pontos para olhar), `IsPointChecked`, `EnvironmentId`/`_environmentId`.
- Construtores `PlaceForCheck` (com e sem ponto de navegação): `method_1` (tipo e validade: perigo `DANGER_POINT_LIFE_TIME_SEC` = 60 s no SPT, simples `SIMPLE_POINT_LIFE_TIME_SEC` = 30 s) e `method_0` (ambiente interno/externo pela posição).
- Setter de `IsCome`: ao chegar num ponto de perigo, `method_2` gera `COUNT_TURNS` (5) direções ao redor e mantém as sem parede (`GClass369.HaveWall`, 5 raios).
- `IsThisPointClose` (a menos de `CLOSE_POINTS` = 3 m; usado para juntar pontos repetidos no grupo), `PointLookComplete`, `GetPointToLook` (próximo ponto não olhado; `List.Contains`), `IsOld`, `ToString` (texto de depuração).

---

## 12. Patches de mods nesta área

| Alvo | Mod | Patch |
|---|---|---|
| `BotHearingSensor.Init` | SAIN | `HearingSensorPatch` (prefix, pula a audição vanilla **quando o SAIN está desligado** para o bot) |
| `BotOwner.ShouldApplyDamage` (→ `GClass474`) | SAIN | `RemoveSkillIssueController` (transpiler: sempre aplica o dano) |
| `BotEventHandler.PlaySound` (origem dos sons) | CustomClasses-Client | `AiSoundPatch` (prefix) |
| `BotGlobalLookData.Update` (configuração da visão) | SAIN | `GlobalLookSettingsPatch` (postfix) |

Por **chamada**: o SAIN chama `CheckLookEnemy`, `SetVisible`, `GetPartToShoot`, `SetLastShootTime`, `AddNew`, `Remove` e `LookAllDataClass.Reset`, e dispara sons pelo `BotEventHandler.PlaySound`; o ICM chama `Remove`.

---

## 13. Conclusões do bloco para o Cortex

| # | Conclusão | Uso |
|---|---|---|
| C1 | O vanilla **cancela dano** de bot em humano (cabeça além de 3 m, andando, transição, pós-corrida, 2 primeiros tiros além de 95 m). O SAIN desliga. | Decisão de design quando o SAIN sair: desligar como o SAIN, ou trocar o "cancelar dano" por **errar de verdade** (dispersão), que é mais honesto e visível para o jogador. |
| C2 | `EnemyPart` é **por jogador alvo, compartilhada** entre bots; `CanShoot` e o ponto de mira são sobrescritos por cada bot. | O Cortex guarda "dá para atirar" e o ponto **por bot** (na ficha dele), sem depender do estado compartilhado. Medir o efeito atual em jogo (bot atirando em parte que ele não vê). |
| C3 | Visão por parte: até 5 partes × 3 testes (raio de visão, fumaça, raio de tiro) para os 6 inimigos mais próximos. | Alvo direto de otimização: menos partes para quem já está visível, raios em lote (`RaycastCommand`, PoC Jobs), cache curto do resultado de tiro. |
| C4 | O medidor de visibilidade (enche com o tempo, folhagem atrasa em vez de bloquear, pose e distância pesam) é um bom modelo de percepção. | Manter o modelo; ajustar fatores. É o que dá o "tempo de reação" honesto. |
| C5 | Escolha do alvo = o mais perto que dá para acertar, com preferência para quem atirou nele. Sem noção de ameaça (arma, cobertura, quem está mirando nele). | O coordenador do Cortex pode dividir alvos no esquadrão e pesar ameaça. |
| C6 | **Audição: todo som vai para todo bot**, só distância, sem paredes; Scav sem alvo aloca closure por som antes do teste de distância. | Filtrar por distância **antes** de entregar (grade espacial) e acrescentar oclusão barata (andar/parede). Ganho de desempenho e de realismo ao mesmo tempo. |
| C7 | Som vira ponto de busca com erro proporcional à distância; tiro que passa perto vira "sob fogo". | Base boa para "ouvi, vou checar" e para supressão real. |
| C8 | Primeiro contato: atraso de mira, erro forçado se o alvo está de costas ou difícil de ver. | Mecânicas de reação já prontas; o Cortex pode manter. |
| C9 | Supressão é por **grupo** (`GroupInfo`). | Combina com o coordenador de esquadrão. |
| C10 | Defeitos e código sem efeito: `GClass474.Dispose` com `+=`; `SortedInfos` sem limite (100); `method_17` monta log e descarta; `PossibleKiller`, `GetLastSound`, `method_4` da audição, `EnemyLastPositionCheck`, `EnemyWeaponRootLastPos`, `UpdateFor(…, bool)` sem chamador; `VisibilityLevel_1`, `Bool_3`, `SearchIndex` e `LastDoHitTime` sem leitura. | Inventário de corte e correções simples. |
| C11 | Alocações recorrentes: `BotReportsDataClass` por inimigo visível por checagem, lista em `method_16` e em `FindDangerEnemy`, `GClass582` + `ZeroGoalTarget` por tiro de neutro, temporizador por perda de visão do grupo. | Candidatos a pool ou reaproveitamento. |
| C12 | O SAIN depende desta visão (chama `CheckLookEnemy`). | Na troca gradual, a visão do Cortex precisa alimentar as mesmas fichas ou substituir junto o consumo do SAIN. |

## 14. Pendências para os próximos blocos
1. **N06b:** `BotCoversData`, `CoverPointMaster`, `BotCoverSearchInfo`, `BotCurrentCoverInfoClass`, `BotPathFinderClass`, `PathControllerClass`; quem chama `BaseBrain.FindPoint` (N01 C6).
2. **N06c:** `BotSearchData` (usa `ShallKnowEnemyLate`, `CanISearch`), `BotMoveToEnemyData`, `BotDangerArea`, `BotDangerPointsData`, `BotAvoidDangerPlaces`, `BotBewareGrenade`, `BotRun`, `BotLay` (usa `GetPartToShoot`).
3. **Catálogo:** `GClass472`, `GClass473`, `GClass475` a `GClass482` (cada uma nomeada no catálogo), `GClass540`/`GClass541` (fichas especiais), `BotsController.AILayerLookObstaclesCache` (quem limpa), `BotSmokesVisionSystem`, `BotCalcGoal`, `GClass160` (laço por todos os bots copiando alvo de quem está **a mais de 100 m**: conferir se é intencional).
4. **SAIN:** confirmar o `HearingSensorPatch` (parece invertido) e como o SAIN usa `OnEnemySounHearded`.
5. **Em jogo:** medir o efeito do C2 (estado compartilhado de `EnemyPart`) e o custo da audição com muitos bots (alocações por som).
6. **A conferir:** `FireIndex` em tiro de escopeta (se só o primeiro chumbo de bot causa dano em humano quando o `GClass474` está ativo).

## Checklist de cobertura (N06a)
Conferida com `checar_cobertura.py` contra [`N06a-inventario-membros.md`](N06a-inventario-membros.md), por seção de tipo, com a checagem de frases-padrão.
