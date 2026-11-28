---
title: EFT núcleo — N05b — Memória, tática e demais subsistemas
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: 2026-10-28
authors: [Saraiva, Claude]
status: aprovado
executor: Claude
---

# EFT núcleo — N05b — Memória, tática e demais subsistemas

> Caminhos relativos a `references/eft-decompiled/Assembly-CSharp/`. Chamadas, campos, eventos e patches confirmados com `scripts/il-index`. Valores lidos de `references/spt-source/.../database/bots/types/*.json` (Scav `assault`, dificuldade normal, salvo indicação). Inventário: [`N05b-inventario-membros.md`](N05b-inventario-membros.md) (11 arquivos, lista em [`N05b-lista-arquivos.txt`](N05b-lista-arquivos.txt)).
> Segunda metade do N05 (a primeira é o [N05a](N05a-movimento-giro-portas.md)). As subtáticas (`BotSubTactic`, `GClass520`, `GClass521`, `GClass522`, `GClass524`), os pedidos de grupo (`BotGroupRequestController`, `BotRequest` e filhos), a lógica de cada boss (`ABossLogic` e filhos) e os kits médicos (`BotFirstAidClass`, `GClass487`–`GClass491`) são citados aqui pelo papel e ficam para os blocos de catálogo (N11–N16).

## Resumo em linguagem simples

**A memória do bot** (`BotMemoryClass`) guarda: o inimigo-alvo (`GoalEnemy`), o último inimigo, se está em cobertura, se está "em paz", se está sob fogo, se levou dano, o alvo de lugar (`GoalTarget`) e os perigos. Ela também reage a tiros recebidos:
- Ao levar tiro, o bot: entra em "sob fogo" (fala, pode trocar para **emboscada**), marca um **ponto de perigo** na origem, manda o **grupo procurar** um ponto entre ele e o atirador (com erro proporcional à distância: a 40 m, até ±10 m), e se vingar de todo o grupo do atirador (quando configurado).
- Quando ganha um inimigo-alvo visto há menos de 5 s, **avisa todos os bots num raio de 100 m, de qualquer grupo** (`ReportAboutEnemy` nos grupos deles).
- "Em paz" é recalculado a cada 2 s: sem granada, sem perigo, sem artilharia, sem inimigo, sem alvo, sem corpo para checar e sem pedido. Em paz, a distância de visão muda (`VISION_DIST_COEF_PEACE`) e o bot diz "limpo".
- "Atacar já" (`AttackImmediately`) ao perder o inimigo: 40% de chance direta; senão compara o "poder de equipamento" dele × agressividade com o do último inimigo.

**Tática** (`BotTacticData`): cada bot nasce com uma **agressividade** sorteada (Scav: 1 a 3). A tática (ataque/emboscada…) vive numa "subtática" por papel (Reshala, Killa, Glukhar têm a própria). Emboscada por estar sob fogo volta sozinha para ataque depois do período.

**Sono** (`BotStandBy`): a cada 10 s, se o inimigo ou neutro mais próximo está além da distância de sono da zona do mapa, o bot **vai até a cobertura mais próxima e dorme** (`Player.Sleep`). Se não acha caminho, **é teletransportado** para lá. Acorda quando alguém chega perto ou quando leva tiro.

**Outros:** fala com fila e prioridade (`BotTalk`), pedidos entre membros do grupo (`BotRequestController`), **granada para dentro do cômodo do inimigo** (`BotGrenadeToPortal`), aviso a jogador (`BotWarnData`), fuga de artilharia (`ArtilleryDangerPlace`), checagem de medicina (a cada 20 s) e o papel de chefe (`BotBoss`).

**Achados principais:**
- ⚠️ **Vazamento ao morrer:** o bot assina dois eventos **do inimigo** e não cancela ao morrer. (1) `BeingHitAction` do `Player` do inimigo-alvo; (2) `DiedEvent` da saúde de **cada inimigo adicionado** (uma closure por inimigo). Resultado: cada bot morto continua preso na memória até o inimigo morrer ou a raid acabar. Se o inimigo é o jogador, todo bot que já o teve como inimigo fica pendurado nele, e cada tiro que o jogador leva chama o método de cada bot morto que o tinha como alvo.
- **O vanilla já tem "granada no cômodo":** a cada 3 s, se o inimigo está num cômodo com abertura (porta, janela) a menos de 10 m dele e a menos de 50 m do bot, o bot pede ao grupo para jogar granada pela abertura.
- **O sistema de pedidos existe, mas quase não é usado:** pedir supressão e pedir para abrir porta **não têm chamador** no vanilla. Só granada e "ir até ponto" (Reshala) são pedidos de fato. É uma infraestrutura de coordenação pronta e subutilizada.
- O "silêncio" da fala (`SetSilence`) é escrito e **nunca lido**.

---

## 1. `BotMemoryClass` — a memória

Rótulo: "EFT.BotMemory". Criada em `BotOwner.PreActivate`; ativada em `method_10`; `ManualUpdate` todo frame; `Dispose` no `BotOwner.Dispose` (N03).

### 1.1 Estado
- **Constantes:** `SDIST_TO_AFFECT_CLOSE_ENEMY` (625 = 25 m, usado como literal no `AddEnemy`), `SDIST_CLOSE_COVER` (1,6, literal no `CheckIsInCover2`).
- **Inimigos:** `GoalEnemy`/`EnemyInfo_0` (inimigo-alvo, §1.3), `LastEnemy`/`EnemyInfo_1`, `HaveEnemy`, `EnemySetTime`/`Float_8` (lido pela granada, `GClass274`), `LastEnemyTimeSeen`/`Float_9` (escrito pela visão via `SetLastTimeSeeEnemy`, `:814-817`; lido por 18 lugares), `Float_0` (hora em que perdeu a visão do alvo; `LoseVisionCurrentEnemy`, `:704-707`; lido por `LastEnemyVisionOld`, `:685-688`).
- **Cobertura:** `IsInCover`/`Bool_0` (§1.4), `CurCustomCoverPoint` (ponto atual, de `BotCurrentCoverInfo`), `BotCurrentCoverInfo` (`BotCurrentCoverInfoClass`, N06), `ComeToCoverTime`/`Float_6`, `LeaveCoverTime`, `ShallChangeCoverToFindEnemy` (sem chamador).
- **Dano e fogo:** `LastTimeHit`/`Float_7`, `LastHitPos`/`Vector3_0` (escrito, nunca lido fora), `IsDamaged` (`Float_1` = fim do pânico de dano, `DAMAGE_PANIC_TIME`), `IsUnderFire` (`Float_4`), `UnderFireTime`/`Float_10` (lido também pelo SAIN), `Float_5` (resistência a nova emboscada), `LastDamageData`/`Gclass579_0` e `LastDamageDataActive` (origem do último dano de inimigo).
- **Estado mental:** `IsPeace`/`Bool_3`, `AttackImmediately`/`Bool_4`, `ShallRunIfNoAmmo`/`Bool_2` (sorteio `CHANCE_TO_RUN_IF_NO_AMMO_0_100`), `HaveGoal` (o `GoalTarget` tem alvo principal; lido por 12 camadas), `Bool_1` (trava de troca de paz; **nunca escrito**, sempre falso).
- **Partes:** `GoalTarget` (`GoalTargetClass`, alvo de lugar), `DangerData` (`DangerDataClass`, perigo próximo), `botObserveData` (`BotObserveDataClass`, direção observada), `BotLastBlindEffectModifierClass` (modificador de visão em paz, N04b §8), `BotsGroup_0`, `BotOwner_0`.
- **Lugares a checar:** `CurrentPlaceForCheck` (só lido e limpo por `RemovePlaceForCheck`, `:819-825`); `PlaceForCheck_0` (sem uso).
- **Sem leitura:** `ActivatedPos` (escrito em `Activate`); `nextTryMoveToEnemyLogTime` (usado só pela camada base para espaçar um log).
- **Fala:** `Float_2` (próximo cálculo de paz), `Float_3` (próxima fala "entrando em cobertura").
- **Eventos** (fundos `action_0` a `action_5`): `OnAddEnemy` (`action_0`; assinado por `BotPlayerFollowData` e pelo SAIN), `OnGoalEnemyChanged` (`action_1`; 20 assinantes vanilla), `OnInCoverChange` (`action_2`), `OnPeaceChange` (`action_3`; 6 assinantes: inclinar amigável, mira de brincadeira…), `OnSpottedByHit` (`action_4`), `OnBulletNear` (`action_5`; 10 assinantes, incluindo o `BotWeaponManager`).

### 1.2 Construção, ativação e por frame
- Construtor (`BotMemoryClass.cs:629-638`): cria `GoalTarget`, o modificador neutro, `botObserveData`, `DangerData` e `BotCurrentCoverInfo`.
- `Activate` (`:827-834`): guarda a posição, calcula a paz, sorteia `ShallRunIfNoAmmo`, **entra no grupo** (`BotsGroup.AddMember`, que adiciona os inimigos do grupo via `AddEnemy`) e assina `EffectStartedEvent` da própria saúde → `method_1` (`:640-656`: fala "perna quebrada" ou "braço quebrado").
- `ManualUpdate` (`:722-726`), todo frame: `method_7` (`:1007-1020`: sai da cobertura se o ponto sumiu ou ficou longe, `MAX_DIST_OF_COVER_SQR`) e `method_2` (`:728-735`: a cada 2 s, `CheckIsPeace`).

### 1.3 Inimigos — `GoalEnemy`, `AddEnemy`, `DeleteInfoAboutEnemy`, `method_0`, `method_6`
- Setter de `GoalEnemy` (`:321-370`):
  - troca de alvo → a mira perde o alvo (`LoseTarget`);
  - **cancela** `BeingHitAction` do `Player` do alvo antigo (busca em `GetEverExistedPlayerByID`) e guarda como `LastEnemy`;
  - **assina** `BeingHitAction` do `Player` do alvo novo (`GetAlivePlayerByProfileID`) → `method_4` (`:966-972`: se foi o próprio bot que acertou com faca, avisa o corpo a corpo);
  - chama `method_0`, dispara `OnGoalEnemyChanged`, marca `EnemySetTime`;
  - sem alvo novo → `method_6` decide `AttackImmediately`.
- `method_0` (`:614-627`): se o alvo foi visto há menos de 5 s, percorre **todos os bots do `BotsController`** e, para cada um a menos de `SDIST_TO_DELIVER_INFO_WHEN_ENEMY` (10 000 = 100 m), chama `ReportAboutEnemy` **no grupo dele**. Se o grupo aceita o aviso (inimigo dele também) é decidido no `BotsGroup` (N03/N06).
- `method_6` (`:982-1005`): sem último inimigo → atacar já; senão 40% (`ATTACK_IMMEDIATLY_CHANCE_0_100`) atacar já; senão compara `PowerOfEquipment × AggressionCoef` com o poder do último inimigo.
- `AddEnemy` (`:768-798`), chamado pelo grupo:
  - ignora a si mesmo, membros do grupo, inimigo já conhecido, morto ou sem `Transform`;
  - cria o `EnemyInfo` (`EnemiesController.AddNew`), cancela pedidos feitos por esse jogador;
  - **assina `DiedEvent` da saúde do inimigo** com uma closure (`Class1095`) que chama `DeleteInfoAboutEnemy`;
  - se não é a ativação, está a menos de 25 m, o bot está sem alvo e pode atirar (`GClass369.CanShoot`): marca visível e **vira o alvo na hora**;
  - dispara `OnAddEnemy`.
- **`Class1095`** (closure): `BotMemoryClass` (a memória), `enemy` (o inimigo) e `method_0` (o corpo do `DiedEvent`).
- `DeleteInfoAboutEnemy` (`:737-766`): remove o `EnemyInfo`, limpa alvo e último inimigo se for ele, avisa o chefe (`Boss.DeletePlayer`), o pedido atual e as ações pacíficas. No fim **calcula `Nickname` e `Id.ToString()` e descarta** (o `ToString` aloca uma string por chamada). Chamado pela closure, pelo grupo (`RemoveAlly`, `RemoveEnemy`) e pelo ICM.
- ⚠️ **Vazamento confirmado no código** (`Dispose`, `:1149-1154`, só zera `action_5`, `action_2` e a cobertura):
  1. o `BeingHitAction` do alvo **não é cancelado** quando o bot morre (o `GoalEnemy` não é zerado no `Dispose`, e nenhum caminho de morte chama o setter);
  2. as closures no `DiedEvent` de **todos os inimigos adicionados** nunca são canceladas.
  - Efeito: o bot morto (e o grafo do `BotOwner`) fica referenciado pelo `Player`/saúde de cada inimigo vivo até ele morrer ou a raid acabar. No jogador, isso acumula com cada bot que o teve como inimigo. Quando o inimigo morre, cada closure roda `DeleteInfoAboutEnemy` num bot já descartado (o `EnemiesController` não é zerado no `Dispose`, então provavelmente não lança exceção). Relevante para o headless do Fika (OOM em raids longas). **Medir** com contagem de assinantes no `Player` ao fim de uma raid.
  - **Restrição para a correção (levantada pelo usuário em 2026-10-28):** placar de abates, dogtags "???" e quests de abate **não dependem** dessas assinaturas, mas a correção não pode encostar nos dados que eles usam. O caminho verificado:
    1. `Player.OnDead` (`Player.cs:30539`) chama `OnBeenKilledByAggressor` (`:30518-30537`) com o `LastAggressor` da vítima. Isso acontece na hora da morte, de forma síncrona.
    2. Ali, `aggressor.AIData?.KillEnemy` avisa o bot matador (quando é bot) e `StatisticsManager.OnEnemyKill` do matador grava a vítima.
    3. `LocationStatisticsCollectorAbstractClass.OnEnemyKill` (`:424`) adiciona o `GClass2201` em `Profile.EftStats.Victims` (`:435`): nome, `ProfileId`, facção, nível, parte do corpo, arma, distância e papel. Na mesma rotina, `CheckKillConditionCounter` (`:571` → `GClass3999-1.cs:515-521`) testa as condições `ConditionKills` das quests.
    4. No fim da raid, `PostRaidHealthScreenClass` (`:212`, `:395`) monta o placar com `EftStats.Victims` e com as dogtags (`DogtagComponent`) que estão no equipamento do jogador. `SessionResultKillList.Show` (`:98-109`) mostra o nome só se o `ProfileId` da vítima bate com alguma dogtag carregada; senão mostra "???".
  - Consequência: a correção só pode **cancelar as assinaturas** (o `BeingHitAction` e as closures do `DiedEvent`), e só **depois** que `OnDead` terminou (no `Dispose` do bot ou mais tarde). Não pode zerar `LastAggressor`, `Profile`, `EftStats` ou `SessionCounters`, nem mexer no inventário do corpo (a dogtag), nem destruir o `Player` morto antes do fim da raid. Com o bot vivo, as closures do `DiedEvent` são o que avisa a memória de que o inimigo morreu, então não podem ser cortadas antes.

### 1.4 Cobertura — `IsInCover`, `SetCoverPoints`, `CheckIsInCover2`, `ComeToPoint`, `Spotted`
- Setter de `IsInCover` (`:281-319`): ao entrar (só com ponto), marca a hora, zera os pontos de perigo, **para de correr** e avisa a cobertura; ao sair, registra nas estatísticas. Dispara `OnInCoverChange` só ao entrar.
- `SetCoverPoints` (`:690-702`): troca o ponto de cobertura, toma posse dele e marca "em cobertura" se está a menos de 1 m. Chamado por 17 lugares (camadas e UNTAR).
- `CheckIsInCover2` (`:709-720`): em cobertura se a menos de √1,6 m do ponto. `ComeToPoint` (`:836-840`): força "em cobertura" (21 nós de movimento).
- `Spotted` (`:658-683`), chamado por 64 lugares (visão, cobertura, camadas): em cobertura (exceto marksman em ponto "sempre bom"), **marca como vista toda cobertura num raio** (`SPOTTED_COVERS_RADIUS`, por `MAX_SPOTTED_TIME_SEC`), sai da cobertura; se foi por tiro de longe, cria ponto de perigo e dispara `OnSpottedByHit`. Avisa a arma fixa.
- `UseDogFightOut` (`:946-949`): saída por dogfight (N04b).

### 1.5 Levar tiro — `GetHit`, `Class1096`, `method_8`, `SetUnderFire`, `SetPanicPoint`
- `GetHit` (`:842-864`), chamado pelo `BotOwner.method_9`: com alvo, processa na hora; sem alvo, espera `HIT_DELAY_WHEN_PEACE` ou `HIT_DELAY_WHEN_HAVE_SMT` (−1 no Scav = na hora) via `TimerManager`. **`Class1096`** é a closure desse atraso: `BotMemoryClass`, `damageInfo` e `method_0` (processa se o bot não morreu).
- `method_8` (`:1022-1147`), o processamento:
  - `SetUnderFire`; avisa a cobertura (atingido por inimigo conhecido ou desconhecido);
  - com `IGNORE_ANOTHER_BOTS_BEING_HIT` e atirador IA → para aqui;
  - dano acima de `MIN_DAMAGE_TO_GET_HIT_AFFETS`: marca hora e lugar, medicina, **susto da mira** (N04b §4), deitado → reage, fala "nas minhas costas" se veio de trás, "quase morto" abaixo de 20% de vida, e "ferido";
  - primeiro dano sem alvo: pânico de dano por `DAMAGE_PANIC_TIME`; acima de `MIN_DAMAGE_SCARE` (20): ponto de perigo na origem e **ponto de busca para o grupo** no meio do caminho;
  - **vingança:** com `REVENGE_TO_GROUP`, torna inimigos todos os neutros e aliados do mesmo grupo do atirador (`Neutrals.Keys.ToList()` aloca uma lista; laço com teto de 1000); senão só o atirador;
  - boss/seguidor que exige vingança, ou bot não-IA (jogador "bot"), contra atirador humano não marcado como "livre para matar" → **inimigo de todos os grupos da zona** (`AddEnemyToAllGroupsInBotZone`);
  - guarda `LastDamageData` se o atirador é inimigo e não usou granada; alvo visível e próximo → avisa o grupo;
  - por fim: ponto de busca na origem **com erro aleatório de ±(distância / `HIT_POINT_DETECTION`)** (Scav: /4), ponto de pânico e recálculo de objetivo (`CalcGoal`).
- `SetUnderFire` (`:932-944`): fala "sob fogo", dispara `OnBulletNear`, marca o período; com `AMBUSH_WHEN_UNDER_FIRE` e fora do tempo de resistência (60 s no Scav), **troca a tática para emboscada** com volta automática para ataque. Chamado também pela audição (balas passando) e pelo SAIN.
- `SetPanicPoint` (`:866-886`): sem alvo e sem ser chefe: perto (`BOT_CLOSE_PANIC_DIST`) e com linha livre → perigo próximo (`DangerData`); longe e sem ver inimigo há `TIME_TO_RUN_TO_COVER_CAUSE_SHOOT_SEC` (15 s) → ponto de perigo.

### 1.6 Paz e falas
- `CheckIsPeace` (`:913-930`): calcula a paz (§resumo); ao entrar em paz troca o modificador de visão, ao sair o retira; `method_3` (`:951-964`) aplica, dispara `OnPeaceChange` e, em paz, atualiza a patrulha, fala "limpo" e liga a lanterna.
- `TryGetInCoverSay` (`:888-895`): "entrando em cobertura" no máximo a cada 20 s.
- `BodyFound` (`:897-911`): fala ao achar corpo e marca corpo inimigo para checar; **sem chamador**.
- `method_5` (`:974-980`): marca lugar checado; **sem chamador**.
- `MessageInfo` (`:800-812`): texto de depuração do grupo.

---

## 2. `BotTacticData` — tática e agressividade

- `AggressionCoef`: sorteado em `Activate` entre `MIN_START_AGGRESION_COEF` e `MAX_START_AGGRESION_COEF` (Scav 1–3); `AggressionChange` (`BotTacticData.cs:63-66`) soma e limita (`MIN_ARG_COEF`/`MAX_ARG_COEF` do `Core`); chamado quando um aliado morre (`BotsGroup.RemoveAlly`) e pelo `BotsController.method_11`.
- `SubTactic` (`BotSubTactic` ou filho por papel, criado em `Activate`, `:30-61`): Reshala → `GClass520`; Killa, `bossTest` e `cursedAssault` → `GClass522`; Glukhar → `GClass521`; seguidores de Glukhar → `GClass524`. `Tactic` e `IsCurTactic` (`:25-28`) leem a tática atual.
- `SetTactic` (`:68-82`): ignorada enquanto há uma volta automática pendente; emboscada com volta → guarda `ShallReturnToAttack` e `ReturnToAttackTime`. Chamada por 11 lugares (sob fogo, fumaça, seguir o chefe, grupo, visão N04a).
- `UpdateChangeTactics` (`:84-91`), todo frame: vencido o prazo → `method_0` (`:93-96`, volta à tática anterior).
- Construtor `:20-23`; `Dispose` (`:98-101`).

---

## 3. `BotStandBy` — o sono

- Estado: `StandByType`/`StandByType_1` (`active`, `goToSave`, `paused`; o setter registra nas estatísticas), `CanDoStandBy`, `DIST_TO_SLEEP` (130 padrão) e `DIST_TO_ACTIVATE` (110), definidos por `InitPoints` (`BotStandBy.cs:51-75`) a partir do **modificador da zona do mapa** (`BotZone.Modifier`) em `BotOwner.method_10`; `MIN_TIME_AFTER_HIT` (30 s), `NextCheckTime`, `NextTimePosibleGoTo`, `CurPoint`.
- `InitPoints`: desliga o sono com depuração `NoSleepMode`, com distâncias menores que 5 m ou com `CAN_STAND_BY` falso.
- `Update` (`:77-124`), todo frame (antes de tudo no `UpdateManual`), efetivo **a cada 10 s**: menor distância a um inimigo ou neutro (neutro com `Transform` quebrado é removido do grupo dentro de `try/catch`); acordado e além do sono → `method_0` (`:180-187`: vai para `goToSave`, se não está se tratando); dormindo e alguém dentro da distância de ativação → `Activate`.
- `UpdateNode` (`:136-163`), chamado pelo nó `GClass282`: em `goToSave`, escolhe a cobertura mais próxima; chegou → `method_1` (`:189-198`: postura agachada e `Player.Sleep(true)`); senão, a cada 15 s levanta e anda até lá; **sem caminho completo → teletransporte**.
- `Activate` (`:126-134`): acorda (`Player.Sleep(false)`). Chamado por `GetHit` (`:165-169`, que também segura nova checagem por 30 s), pela saída do mapa, por evento de patrulha, pela camada `GClass136` e pelo ORBIT.
- `DebugActivate` (`:171-173`): vazio (chamado pela depuração). `DistancesInfo` (`:175-178`): texto, sem chamador. Construtor `:46-49`.
- **Para o Cortex:** este é o único "LOD" vanilla. É binário (dormindo ou acordado), medido só a cada 10 s e por distância a inimigos/neutros. Dormindo (`paused`), o `UpdateManual` pula quase tudo, mas a visão (`LookSensor.ManualUpdate`) e o `StandBy.Update` continuam, e o agendador de tarefas (N04a) continua rodando a visão do bot.

---

## 4. `BotMedecine` — medicina

- Partes por papel (construtor, `BotMedecine.cs:42-63`): `FirstAid` (`BotFirstAidClass`; Zryachiy → `GClass488`; Sanitar e seguidores → `GClass487`), `SurgicalKit` (`GClass489`; Sanitar → `GClass490`), `Stimulators` (`GClass491`). Todos recebem `method_0` (`:97-100`) para marcar `Using`.
- `ManualUpdate` (`:72-82`), todo frame, efetivo **a cada 20 s** (`RecheckPeriod`): atualiza kits e procura partes feridas.
- `GetDamaged` (`:91-95`): avisa kits (vem da memória). `RefreshCurMeds` (`:84-89`): ao pegar/largar item. `Activate` (`:65-70`), `Dispose` (`:102-107`).
- `Using`: lido por 9 lugares vanilla (recarga, granada, camadas) e por ORBIT e SAIN.
- Listas estáticas de slots: `secureSlots`, `anySlots`, `pockets`, `allVisible`.

---

## 5. `BotBoss` — o papel de chefe

Implementa `IBossToFollow` (o contrato que os seguidores usam).
- Construtor (`BotBoss.cs:83-95`): `Followers_1` = `GClass456` (ou `GClass457` para Glukhar e `bossTest`).
- `SetBoss` (`:151-159`), chamado pelo spawn de boss e grupos: cria a lógica do chefe (`method_0`, `:204-310`: uma classe `ABossLogic` por papel; `NeedProtection` falso para Kojaniy, Knight, Zryachiy, Boar, Kolontay, Partisan e outros), define o número de seguidores, `IamBoss`, junta seguidores, entra em patrulha (`method_1`, `:312-315`) e dispara `OnBecomeBoss`. `BossLogic` guarda a lógica; `method_0` também avisa o grupo (`BossAppear`).
- `ManualUpdate` (`:111-118`), todo frame, só chefe: confere seguidores e roda a lógica.
- `OfferSelf` (`:185-202`) e `IsFollowerSuitableForBoss` (`:78-81`): um bot se oferece como seguidor se há vaga e o papel combina.
- Contrato `IBossToFollow` (chamado pelos seguidores via interface): `Player` (`:120-123`), `CurEnemy` (`:125-128`), `GetPatrolPosByIndex` (`:97-104`), `GetBossLogic` (`:106-109`), `GetFirstFollower` (`:130-149`, com ou sem granada), `HaveFollowers` (`:161-164`, LINQ `Any`), `RemoveFollower` (`:166-170`), `IsMe` (`:172-175`, sempre falso), `PositionOrTargetCover`, `PositionIfInCover`, `Position`, `MoveSpeed` (velocidade desejada do mover), `PatrollingData`, `IsAI`, `Owner`, `IsAlive`, `Id`, `Followers`, `FollowersTargetCount`, `TargetFollowersCount`, `DebugInfoFollower`, `NeedProtection`, `AllowRequestSelf` (`ALLOW_REQUEST_SELF`).
- `DeletePlayer` (`:177-183`): chefe avisa o grupo da morte de um jogador.
- Eventos: `OnBossDead` (seguidores recebem a lista), `OnBecomeBoss`, `OnFollowerStatusChange` (15 assinantes).
- `Dispose` (`:317-335`): chefe → descarta a lógica e os seguidores (`ToList` + `ToArray`), dispara `OnBossDead`.
- `PatrolMove`: sem uso.

---

## 6. `BotTalk` — a fala

- `CanSay` (`CAN_TALK`, em `Activate`, `BotTalk.cs:107-110`), `NextCanSayTime` (intervalo aleatório `TALK_DELAY` do `Core`), `Priority` (prioridade de cada frase, montada por `method_0`, `:112-147`: morte 199, agonia 198, "pare" 197… "inimigo atingido" 38).
- **Fila** (`TALK_WITH_QUERY`, verdadeiro em 52 papéis): `method_2` (`:179-188`) cria um `GClass535` por tentativa e mantém só a de maior prioridade (`method_3`, `:190-207`) em `TryToTalk`, por `QUERY_WAIT_TIME` (0,15 s, `EndWaitQueryTime`, `HaveSomeThingToSay`). `method_4` (`:209-226`, via `ManualUpdate`, `:76-79`, todo frame) fala se o grupo deixa (`GroupTalk.CanSay`) e registra no grupo.
- `Say` (`:54-69`): com fila, entra na fila (exceto `sayImmediately`); sem fila, fala se passou o intervalo. `TrySay` (três sobrecargas, `:81-105`): respeita o atraso de grupo. `method_1` (`:149-177`): máscara da frase (solo/coop, desatento/atento/combate, lado do inimigo).
- ⚠️ `method_5` (`:228-232`), usado pelo `TrySay` **sem fila**: marca o próximo intervalo **antes** de chamar `Say`, que então vê o intervalo no futuro e **não fala**. Só afeta o atirador do BTR (único papel com `TALK_WITH_QUERY` falso).
- `SetSilence` (`:234-238`) liga `IsSilence`/`SilenceEnds`, mas `IsSilenced` (`:35-45`) **não tem chamador**: o silêncio não tem efeito.
- `DropNextSayPeriod` (`:71-74`): libera a próxima fala. Construtor `:47-52`. O SAIN faz prefix no `ManualUpdate` (`BotTalkManualUpdatePatch`).

---

## 7. `BotRequestController` — pedidos entre bots do grupo

- `GroupRequestController`/`GroupRequestController_1`: o controlador do grupo, ligado na primeira leitura (assina `OnAddRequest` → `method_0`, `BotRequestController.cs:69-74`: espalha a próxima busca pelo `Id` do bot, até 1 s, para não buscarem todos no mesmo frame).
- `CurRequest` (pedido em execução), `SetCurrentRequest` (`:185-189`) e `LastSetRequestTime`/`LastSetRequestTime_1`, `CompleteRequest` (`:191-199`), `HaveActivatedRequests` (`:214-217`), `TryStopCurrent` (`:219-242`: recusa com "negativo" e gesto, ou para com "entendido"), `RemoveAllRequestByRequester` (`:206-212`), `TrySayNegative` (`:161-168`).
- `BlockUntil` (por tipo de pedido; montado no construtor `:76-83` com `Enum.GetValues`), `DoNotAcceptRequests` (`:244-247`: bloqueia o tipo por 30 s após falhar), `IsAvailableByTime` (`:249-252`).
- `Update` (`:170-174`) e `TryToFind` (`:176-183`), **todo frame**: confere o fim do pedido atual e os pedidos que o bot fez; a cada 10 s (`NextFindTime`) procura um pedido para si (`CAN_EXECUTE_REQUESTS`). `ResetTimer` (`:201-204`) força a busca.
- `method_1` (`:254-261`): pode pedir (`CAN_THROW_REQUESTS`) e não está executando nada. `method_2` (`:263-266`).
- Pedir: `TryActivateThrowGrenadeRequest` (duas sobrecargas, `:108-116` e `:137-159`), `TryActivateThrowGrenadeRequestToPlace` (`:127-135`, usado por três camadas de combate), `TryActivateGoToPointRequest` (`:99-106`, só a lógica do Reshala), `GetRequestsCount` (`:60-67`). **Sem chamador:** `TryThrowSuppressionRequest` (`:85-97`) e `TryActivateOpenDoorRequest` (`:118-125`).
- Tempos: `NextRequestTime`, `NextThrowGrenadeRequestTime`; `NextGoToPointRequestTime` sem uso. Constantes `PHRASE_DIST_SQRT` (25), `DELTA_TIME_ACTIVATE_REQUEST_SEC` (10), `DELTA_TIME_SEARCH_REQUEST_FO_SELF` (10). `Owner`. `Dispose` (`:268-275`).
- **Para o Cortex:** a infraestrutura de "um bot pede, outro do grupo executa" (supressão, porta, granada, ir até ponto, entrar em cobertura) já existe e quase não é usada. O coordenador de esquadrão do Cortex pode usá-la (ou tomá-la como modelo).

---

## 8. `BotGrenadeToPortal` — granada para dentro do cômodo

- `ManualUpdate` (`BotGrenadeToPortal.cs:52-59`), todo frame, efetivo a cada 3 s (`NextCheck`) → `method_0` (`:61-99`):
  - usa o alvo, ou o último inimigo se foi sentido há menos de 120 s;
  - exige que **o inimigo esteja num cômodo** (`roomLogicLogic.HaveRoom`), que o bot tenha granada e não esteja correndo;
  - pega a **abertura aberta** do cômodo (`ISpatialPortal`) mais próxima do bot, a até 50 m do bot (`MaxThrowSDist`, 2500) e até 10 m do inimigo (`MaxEnemyToPortalSDist`, 100);
  - calcula a trajetória (`method_1`) e **pede ao grupo** para jogar (`TryActivateThrowGrenadeRequest`); deu certo → próxima checagem em 25 s (`PERIOD_GRENADE_TO_PORTALS`).
- `method_1` (`:101-126`): alterna pares de ângulos de arremesso (`ListOfPossibleAng`, índice `IndexAng`: 5°/25°, 15°/35°, 45°/55°) e calcula a trajetória (`GClass601.GetThrowTraectory`).
- `method_2` (`:128-134`) + `smethod_0` (`:137-140`) + `Struct10` (campo `d`, closure local): erro aleatório de ±`GRENADE_PRECISION_PORTALS` em cada eixo.
- Construtor primário (`:8`).

---

## 9. `BotWarnData`, `ArtilleryDangerPlace`, `BotUnityEditorRunChecker`

**`BotWarnData`** (aviso a jogador neutro, ex.: Scav avisando PMC Scav):
- `ThrowWarnPlayerRequest` (`BotWarnData.cs:17-25`), chamado pelo aviso do grupo: cria `WarnPlayerRequest_1` (`WarnPlayerRequest`) se o jogador ainda não é inimigo.
- `ManualUpdate` (`:27-34`), todo frame: encerra ao vencer ou se o jogador virou inimigo. `StopWarn` (`:36-40`), `Dispose` (`:42-45`). Construtor `:12-15`.

**`ArtilleryDangerPlace`** (artilharia de Lighthouse/Shoreline):
- `ManualUpdate` (`ArtilleryDangerPlace.cs:54-63`), todo frame, efetivo a cada 1–2 s **só se há zona ativa no mapa** (`LastCheckTime`): `method_0` (`:107-116`, entrou numa zona → `method_1`), `method_2` (`:131-140`, mantém as coberturas externas da zona como "vistas" por 2 s) e `method_3` (`:142-153`, remove zonas encerradas por `OnArtilleryEnd`, `:71-75`, via `ZonesToRemove`).
- `method_1` (`:118-129`): fala "entrando em cobertura", lista as coberturas **externas** da zona (LINQ; `Class277` é o cache do filtro do compilador: `class277_0`, `func_0`, `method_0` = "é externa") e as marca vistas.
- `method_4` (`:155-166`): maior raio ativo (`MaxActiveZoneRadius`/`MaxDangerRadius`). `GetClosestZone` (`:77-105`) e `GetAveragePositionOfAllZonesCenters` (`:168-185`): usados pela fuga de artilharia (`BewareArtillery`).
- `IsActive`, `ShallEnd` (entra no cálculo de paz), `ShallRunAway` (camada `GClass48`). `ActiveZonesSpottedCovers`. Construtor `:39-42`; `Dispose` (`:65-69`).

**`BotUnityEditorRunChecker`** (depuração do editor): `Activate` (`BotUnityEditorRunChecker.cs:12-14`) e `ManualLateUpdate` (`:16-18`) **vazios, chamados por frame**; `method_0` (`:20-32`, guardaria uma `StackTrace` em `List`) e `Dispose` (`:34-36`). `method_0` sem chamador.

---

## 10. Patches de mods nesta área

| Alvo | Mod | Patch |
|---|---|---|
| `BotTalk.ManualUpdate` | SAIN | `BotTalkManualUpdatePatch` (prefix, pode pular) |

Os demais pontos são usados por **chamada** (não patch): o SAIN chama `SetUnderFire`, `SetLastTimeSeeEnemy`, lê `UnderFireTime` e `Medecine.Using`, e assina `OnAddEnemy`; o ORBIT lê `IsUnderFire` e `Medecine.Using` e acorda bots (`StandBy.Activate`); o ICM chama `DeleteInfoAboutEnemy` e mexe no `GoalEnemy`; o UNTAR chama `SetCoverPoints`.

---

## 11. Conclusões do bloco para o Cortex

| # | Conclusão | Uso |
|---|---|---|
| C1 | **Vazamento ao morrer**: `BeingHitAction` do alvo e `DiedEvent` de cada inimigo ficam assinados. | Corrigir no Cortex (cancelar no fim do bot); medir antes e depois. Relevante para o headless. Só cancelar as assinaturas, depois de `OnDead`; placar, dogtags e quests dependem de `LastAggressor`/`EftStats`, que não podem ser tocados (§1.3). Validar em jogo: placar com distância e facção, "???" sem dogtag, contador de quest de abate. |
| C2 | Ao ganhar alvo, o bot avisa **todos os bots a 100 m, de qualquer grupo**. | Comunicação "telepática" entre facções: o Cortex pode restringir a canais reais (rádio do esquadrão, voz a curta distância). |
| C3 | Levar tiro gera ponto de busca **com erro proporcional à distância** e ponto de perigo. | Boa base para "não sei de onde veio": o Cortex aproveita e acrescenta direção pelo som. |
| C4 | Sob fogo → emboscada com volta automática; tática por papel; agressividade sorteada. | A autoridade de tática do coordenador do Cortex precisa conviver com essas trocas locais (ver N04a C3). |
| C5 | **Granada no cômodo** do inimigo já existe (portais abertos, 10 m do inimigo, 50 m do bot). | Peça pronta para invasão. |
| C6 | **Pedidos de grupo** existem e estão subutilizados (supressão e porta sem chamador). | Infraestrutura de coordenação reaproveitável. |
| C7 | O sono é o único LOD vanilla: binário, a cada 10 s, por distância; teletransporta para a cobertura se não há caminho; a visão continua rodando dormindo. | O LOD do Cortex substitui/complementa: graus intermediários e corte da visão de quem dorme. |
| C8 | Medicina a cada 20 s, paz a cada 2 s, pedidos a cada 10 s (espalhados por `Id`). | Exemplos de espalhamento de carga já usados pelo vanilla. |
| C9 | Código morto/sem efeito: `SetSilence`, `BodyFound`, `method_5`, `ShallChangeCoverToFindEnemy`, `Bool_1`, `PatrolMove`, `NextGoToPointRequestTime`, `BotUnityEditorRunChecker` (dois vazios por frame), `ToString` descartado em `DeleteInfoAboutEnemy`. | Inventário de corte. |
| C10 | `TrySay` sem fila não fala (só BTR). | Bug sem impacto prático. |

## 12. Pendências para os próximos blocos
1. **N06:** `EnemyInfo`, `BotEnemiesController` (`AddNew`, `SetInfo`, `Remove`), `BotCurrentCoverInfoClass` (`HitInCoverByEnemy`, `Spotted`, `ComeToCover`), `CoverPointMaster.GetClosePoints`, `BotDangerPointsData`, `BotHearingSensor.method_2` (sob fogo pela audição), `BotsGroup.ReportAboutEnemy`/`AddPointToSearch` (se não ficou completo no N03).
2. **N07/N08:** camadas que leem `HaveGoal`, `IsUnderFire`, `AttackImmediately`, `LastEnemyTimeSeen`.
3. **Catálogo:** `BotSubTactic` e filhos, `BotGroupRequestController` e os `BotRequest`, `ABossLogic` e filhos, kits médicos, `GClass456`/`GClass457` (seguidores), `WarnPlayerRequest`, `BewareArtillery`, `GClass601` (trajetória de granada).
4. **Em jogo:** medir o vazamento C1 (assinantes no `Player` do jogador ao fim de uma raid com muitas mortes).
5. **Fika:** o vazamento C1 no headless. Verificar também como o Fika sincroniza o abate (quem chama `OnBeenKilledByAggressor` e `OnEnemyKill` quando o matador é um cliente e a vítima é um bot do headless), para que a correção não quebre o placar nem as quests dos clientes.
6. **SPT server:** confirmar que o pós-raid só lê `EftStats.Victims`/`SessionCounters` do perfil enviado, e nada da memória dos bots.

## Checklist de cobertura (N05b)
Conferida com `checar_cobertura.py` contra [`N05b-inventario-membros.md`](N05b-inventario-membros.md), por seção de tipo, com a checagem de frases-padrão.
