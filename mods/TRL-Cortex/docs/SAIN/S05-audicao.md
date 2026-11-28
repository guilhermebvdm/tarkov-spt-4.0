---
title: SAIN — S05 — Audição e som
mod: SAIN 4.4.3 (original)
date: 2026-11-01
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-01)
executor: Claude
---

# SAIN — S05 — Audição e som

> Fonte: `mods/SAIN/original` (caminhos relativos a essa pasta). Lista: [`S05-lista-arquivos.txt`](S05-lista-arquivos.txt). Inventário: [`S05-inventario-membros.md`](S05-inventario-membros.md) (19 arquivos, 2400 linhas, 36 tipos, 19 patches).
> Contexto vanilla: EFT núcleo [N04a](../EFT-NUCLEO/N04a-visao-e-sentidos.md) (sensor de audição) e o achado D-08: a audição vanilla entrega todo som a todo bot.

## 1. Resumo em linguagem simples

- **O SAIN tem um sistema de som próprio, por cima do vanilla.**
  1. Cada ação de um jogador (passo, corrida, tiro, porta, mato, saque, recarga, granada, cura, lanterna, fala) vira um "som SAIN" guardado no jogador (até 4 por vez, S02 §4.2).
  2. A 30 Hz o mundo distribui esses sons aos bots dentro do raio (S02 §3).
  3. A 15 Hz cada bot processa a fila: ordena por distância, aplica o ensurdecimento, espera o tempo do som viajar mais 0,2 s de reação, e decide se ouviu.
  4. Se ouviu, calcula uma posição estimada (com erro) e manda o grupo procurar.
  
  Cada som SAIN **também é reenviado ao sistema vanilla** 0,1 s depois, por uma corrotina por som.
- **Achados graves:**
  1. **A audição vanilla fica ligada justamente nos bots que usam SAIN, e desligada nos que não usam.** `HearingSensorPatch` pula a assinatura de som vanilla quando o SAIN está **desligado** para o bot, o contrário do que o comentário do próprio arquivo diz.
     - Os bots vanilla (Zryachiy, BTR, Marksman, infectados e qualquer tipo posto em "usar vanilla") ficam **surdos** aos sons do jogo.
     - Os bots do SAIN continuam pagando a audição vanilla inteira (D-08) além da do SAIN.
  2. **A lista de conversas nunca é processada nem esvaziada.** O código processa a lista genérica no lugar da de conversas. Com isso, **o bot não reage a falas pelo SAIN**, e a lista **cresce a raid inteira** em cada bot. O fork corrige.
  3. **O ensurdecimento por tiro não funciona.** A lógica do tempo está invertida: o primeiro teste depois de um tiro forte já desliga o efeito.
  4. **Bots longe dos humanos não ouvem outros bots.** Os alcances do limite IA × IA (100/60/25 m) nunca são carregados, porque a função que os lê não está ligada a nada. Ficam em 0, e com o preset padrão (limite ligado) **um bot a mais de 150 m de qualquer humano não ouve nenhum outro bot**, salvo o alvo atual.
  5. **Qualquer som de animação da arma vira "recarga".** No original, todo evento de som do item em mãos que não é granada nem remédio é classificado como recarga. O bot marca o inimigo como "recarregando" e avisa o grupo. Isso pode disparar decisões de avanço (S09). O fork limita a nomes com "Reload" ou "Mag".
- **Patches que mudam o jogo para todos:**
  - o som de tiro vanilla (`TryPlayShootSound`) é **cortado para todos os jogadores**: o tiro só chega à IA pelo caminho do SAIN;
  - o som de colisão de granada fica 1,5× mais longe;
  - o pino da granada ganha alcance de 60 m.
- **Passos de bots não entram no som SAIN.** Só os humanos geram passo, corrida e salto no sistema próprio; os bots só são ouvidos pelo vanilla.
- **Custo:** distribuição jogador × jogador × som a 30 Hz (S02 §3), uma corrotina por som reenviado, até 20 `SamplePosition` + `CalculatePath` **síncronos** por som ouvido para achar a posição estimada, e ordenação das filas.
- **Fork:**
  - 🔧 corrige as conversas e limpa as listas no fim;
  - 🔧 corrige a classificação de "recarga". ⚠️ Isso também tira os falsos "recarregando" que podiam empurrar o bot para frente;
  - ❌ faz **qualquer impacto de bala em qualquer lugar do mapa acordar todos os bots**, com 15 s de atualização completa e propagação ao esquadrão. Durante qualquer tiroteio, isso anula o LOD que o próprio fork criou.

## 2. Patches de som (`SAIN/Patches/BotHearing/` e `SAIN/Patches/HearingPatches.cs`)

Todos ligados sempre. "Toca som SAIN" = `BotHearingClass.PlayAISound` (§4.1).

### 2.1 Audição vanilla — `HearingSensorPatch` e `TryPlayShootSoundPatch`

- `HearingSensorPatch` (`SAIN/Patches/BotHearing/HearingSensorPatch.cs:10-26`): `GetTargetMethod` → `AccessTools.Method(typeof(BotHearingSensor), nameof(BotHearingSensor.Init))`.
  - O `Init` vanilla só assina o som global: `Singleton<BotEventHandler>.Instance.OnSoundPlayed += method_0;` (`BotHearingSensor.cs:47`).
  - `PatchPrefix` devolve `false` (pula) **quando `IsSAINDisabledForBot` é verdadeiro**, ou seja, para os bots **sem** SAIN.
  - ⚠️ **Defeito: condição invertida.** O comentário do arquivo diz "desligar a audição da BSG para um bot que usa SAIN" (`:7-9`). Na prática:
    - bots vanilla nunca ouvem o som do jogo;
    - bots do SAIN recebem todo som vanilla em `method_0`, a cada som, e ainda o sistema do SAIN.
  - O fork não mexe.
- `TryPlayShootSoundPatch` (`SAIN/Patches/HearingPatches.cs:49-62`): `GetTargetMethod` → `AccessTools.Method(typeof(PlayerAIDataClass), nameof(PlayerAIDataClass.TryPlayShootSound))`.
  - `PatchPrefix` marca `Boolean_0` e **pula o original para todo jogador**.
  - O original mandava o tiro ao som vanilla, no máximo 1 por segundo (`PlayerAIDataClass.cs:829-847`). Agora o tiro só chega à IA pelo SAIN (§2.2), que o reenvia ao vanilla com 0,1 s de atraso (§4.1).
  - Também reduz as chamadas que o gancho `hearing` do BotMeter mede.

### 2.2 Tiro e bala — `OnMakingShotPatch`, `RegisterShotPatch`, `BulletImpactPatch` e `DryShotPatch`

- `OnMakingShotPatch` (`SAIN/Patches/BotHearing/OnMakingShotPatch.cs:14-29`): `GetTargetMethod` → `AccessTools.Method(typeof(Player), nameof(Player.OnMakingShot))`. `PatchPrefix` chama `PlayerComponent.OnMakingShot`, que toca o som do tiro com o alcance calculado da arma (S04 §5.3).
- `RegisterShotPatch` (`SAIN/Patches/BotHearing/RegisterShotPatch.cs:13-25`): `GetTargetMethod` → `AccessTools.Method(typeof(Player.FirearmController), nameof(Player.FirearmController.RegisterShot))`. `PatchPrefix` → `GameWorldComponent.RegisterShot`: **uma corrotina por bala**, para detectar quando ela passa a menos de 10 m de um bot (S02 §3).
- `BulletImpactPatch` (`SAIN/Patches/BotHearing/BulletImpactPatch.cs:12-27`): `GetTargetMethod` → `AccessTools.Method(typeof(EffectsCommutator), nameof(EffectsCommutator.PlayHitEffect))`. `PatchPostfix` → `BotHearing.BulletImpacted`, um evento global que **todos os bots** assinam (§3.2).
- `DryShotPatch` (`SAIN/Patches/BotHearing/BotHearingPatches.cs:84-103`): `GetTargetMethod` → `AccessTools.Method(typeof(Player.FirearmController), nameof(Player.FirearmController.DryShot))`. `PatchPrefix` toca o som de "clique sem munição".

### 2.3 Ambiente e ações — `TreeSoundPatch`, `DoorSoundPatch`, `DoorBreachSoundPatch`, `LootingSoundPatch`, `AimSoundPatch`, `PlaySwitchHeadlightSoundPatch` e `TogglableSetPatch`

Cada um toca um som SAIN quando o jogador faz a ação. Em todos, `GetTargetMethod` devolve o alvo da tabela, e o método do patch (`Patch`, `PatchPrefix` ou `PatchPostfix`) toca o som:

| Patch | Alvo | Som | Linhas |
|---|---|---|---|
| `TreeSoundPatch` | `AccessTools.Method(typeof(TreeInteractive), nameof(TreeInteractive.method_0))` | mato, alcance do banco de som × raio do jogador × 0,8 | `BotHearingPatches.cs:15-41` |
| `DoorSoundPatch` | `AccessTools.Method(typeof(Door), nameof(Door.Interact), [typeof(InteractionResult)])` | porta aberta (`DOOR_OPEN_SOUND_RANGE`) | `:43-67` |
| `DoorBreachSoundPatch` | `AccessTools.Method(typeof(MovementContext), nameof(MovementContext.PlayBreachSound))` | porta arrombada (`DOOR_KICK_SOUND_RANGE`) | `:69-82` |
| `LootingSoundPatch` | `AccessTools.Method(typeof(LootableContainer), nameof(LootableContainer.Interact), [typeof(InteractionResult)])` | saque | `:131-155` |
| `AimSoundPatch` | `AccessTools.Method(typeof(Player.FirearmController), nameof(Player.FirearmController.method_60))` | mirar (chacoalhar de equipamento), com o volume do jogo | `:157-176` |
| `PlaySwitchHeadlightSoundPatch` | `AccessTools.Method(typeof(Player.FirearmController), nameof(Player.FirearmController.SetLightsState))` | luz da arma, 10 m (`_speechLocalPosition`) | `:105-129` |
| `TogglableSetPatch` | `AccessTools.Method(typeof(TogglableComponent), nameof(TogglableComponent.Set))` | ligar ou desligar item (NVG, capacete), 10 m (`baseRange`, `_speechLocalPosition`) | `HearingPatches.cs:110-143` |

O `SetLightsState` tem dois posfixos do SAIN: este e o do S04 §2.4, que toca outro som de 35 m. **Ligar a lanterna gera dois sons para a IA.**

### 2.4 Sons de animação e granada — `SoundClipNameCheckerPatch`, `SoundClipNameCheckerPatch2`, `GrenadeCollisionPatch` e `GrenadeCollisionPatch2`

- `SoundClipNameCheckerPatch` (`SAIN/Patches/BotHearing/SoundClipNameCheckerPatch.cs:13-29`): `GetTargetMethod` → `AccessTools.Method(typeof(BaseSoundPlayer), nameof(BaseSoundPlayer.SoundEventHandler))`. É o evento de som de cada animação de mão. `PatchPrefix` → `SAINSoundTypeHandler.AISoundFileChecker` (§4.4).
- `SoundClipNameCheckerPatch2` (`SAIN/Patches/HearingPatches.cs:81-105`): `GetTargetMethod` → `AccessTools.Method(typeof(BaseSoundPlayer), nameof(BaseSoundPlayer.SoundAtPointEventHandler))`. `PatchPrefix`: no pino da granada (`FUSE`), procura o som com `List.Find` e um lambda, e põe alcance 60 e volume 1. **Muda o som que o jogador ouve.**
- `GrenadeCollisionPatch` (`:16-33`): `GetTargetMethod` → `AccessTools.Method(typeof(Grenade), nameof(Grenade.OnCollisionHandler))`. `Patch` põe o alcance do som da granada em `_defaultRolloff` × `ROLLOFF_MULTI` (40 × 1,5 = 60) e avisa o controle de granadas do SAIN (S10). **Muda o som para o jogador também.**
- `GrenadeCollisionPatch2` (`:35-47`): `GetTargetMethod` → `AccessTools.Method(typeof(Throwable), nameof(Throwable.OnCollisionHandler))`. `Patch` adia o rastreio de colisão de **todo** objeto arremessável em 0,35 s.

### 2.5 Outros — `OnWeaponModifiedPatch` e `SpawnInHandsSoundPatch`

- `OnWeaponModifiedPatch` (`SAIN/Patches/HearingPatches.cs:64-79`): `GetTargetMethod` → `AccessTools.Method(typeof(Player.FirearmController), nameof(Player.FirearmController.WeaponModified))`. `PatchPrefix` refaz a informação da arma (S04 §5.3).
- `SpawnInHandsSoundPatch` (`:145-160`): `GetTargetMethod` → `AccessTools.Method(typeof(Player), nameof(Player.SpawnInHands))`. O `PatchPostfix` está **vazio** (corpo comentado), mas continua aplicado. É custo de patch sem efeito.

## 3. Audição do bot (`SAIN/Classes/Bot/Sense/Hearing/`)

### 3.1 `SAINHearingSensorClass`

`SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:10-120`. Tick "fora de espera". Tem `SoundInput` (§3.2), `Analysis` (§3.3) e `Dispersion` (§3.4), mais `Init`, `ManualUpdate` e `Dispose`.
- `ReactToHeardSound` (`:64-78`): se a análise diz que ouviu, chama `ShallChaseGunshot` (`:80-92`): tiro longe só é perseguido se a personalidade quiser. Então estima a posição, **manda o esquadrão procurar ali** (`AddPointToSearch`, S11), chama `CheckCalcGoal` e dispara `OnEnemySoundHeard`.
- `ReactToBulletFlyBy` (duas sobrecargas, `:51-62`, `:94-107`): bala que passa perto.
  - Dentro de `MaxUnderFireDistance`: avisa o sensor vanilla (`OnEnemySounHearded`), marca "sob fogo" com o atirador, e marca o atirador como **atirador de elite** se estiver além da distância da personalidade.
  - Sempre: soma supressão (S10), registra a passagem, manda o grupo procurar.

### 3.2 Entrada e fila — `HearingInputClass`

`SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:13-411`.
- Assinaturas: `Init` (`:48-54`) assina a bala que passa perto (`OnBulletFlyBy`, `:56-68`) e o impacto global (`bulletImpacted`). `Dispose` (`:293-299`) cancela.
- Filas:
  - `CheckAddSoundToCache` (`:101-134`), chamado pelo mundo a 30 Hz, cria o inimigo se ainda não existe (`CheckAddEnemy`) e põe o som numa das filas: `AISoundCachedEvents_Gunshots`, `AISoundCachedEvents_Gunshots_Suppressed`, `AISoundCachedEvents_Conversations` ou `AISoundCachedEvents`. Uma fala de quem não é inimigo também entra;
  - `ProcessAISoundCache` (`:136-194`), a 15 Hz:
    1. tiros (`ProcessGunshots`, `:236-266`), depois tiros com supressor;
    2. falas e o resto (`ProcessSounds`, `:210-234`): ordenam por distância, descartam o que está fora do alcance e, se o bot está ensurdecido, o que está além de uma fração do alcance (`DeafenCoef_Gunfire`, `DeafenCoef_Suppressed`, `DeafenCoef_Convo`, `DeafenCoef_Generic`);
    3. o que sobra vai para `SoundDataToReactTo`. Quando passou o tempo do som viajar mais 0,2 s (`AISoundData.CanReport`), `TryReactToSound` (`:196-206`) reage: inimigo → §3.1; amigo → `OnFriendlySoundHeard`.
- ⚠️ **Defeito, conversas (`:163-166`):** se há falas na fila, o código chama `ProcessSounds(AISoundCachedEvents, …)`, a lista **genérica**. A lista de conversas nunca é lida nem esvaziada. O bot não reage a falas inimigas pelo SAIN, e `AISoundCachedEvents_Conversations` **cresce a raid inteira**, cada item guardando referências ao jogador, ao bot e ao inimigo. O fork corrige (`AUD-02-01`).
- ⚠️ **Defeito, ensurdecimento (`IsBotDeafened`, `:29-43`):** com `_BotDeafedTime` no futuro, o teste o zera e devolve `false`; só devolve `true` **depois** que o tempo passou. O efeito de 0,75 s (`BOT_DEAF_TIME_INTERVAL`) nunca vale. O caso raro é um bot que fica mais de 0,75 s sem processar som depois de um tiro forte: esse passa a ser "ensurdecido" sem prazo, até o próximo tiro forte. O fork não corrige.
- Impacto de bala (`bulletImpacted`, `:301-357`): bot **sem** inimigo e não surdo, com o atirador como inimigo conhecido.
  - A até 50 m (`IMPACT_MAX_HEAR_DISTANCE`), no máximo a cada 0,5 s (`IMPACT_HEAR_FREQUENCY`; longe, `IMPACT_HEAR_FREQUENCY_FAR`; `_nextHearImpactTime`), registra o atirador como "ouvido" perto da posição real, com erro proporcional à distância (`IMPACT_DISPERSION`).
  - É um "perigo" a menos de 25 m. `soundListenerStarted` (`:359-374`, `_hearingStarted`) espera o atirador IA começar a fazer sons.
- Ignorar audição (pedido externo do QuestingBots, S01 §7):
  - `SetIgnoreHearingExternal` (`:378-407`) liga `IgnoreHearing`/`IgnoreUnderFire` por um tempo (`_ignoreUntilTime`);
  - `IsIgnoringSounds` (`:84-99`) aplica;
  - `checkResetHearing` (`:268-291`) desliga ao ver um inimigo ou ao vencer o prazo.
- `ManualUpdate` (`:70-74`). O construtor `HearingInputClass` recebe o sensor.

### 3.3 Decidir se ouviu — `HearingAnalysisClass`

`SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:10-301`.
- `CheckIfSoundHeard` (`:12-46`):
  1. limite IA × IA (`ShallLimitAI`, §abaixo);
  2. passos têm chance (`DoIDetectFootsteps`, `:75-135`);
  3. o som tem que estar a menos de 5 m de onde o jogador está agora;
  4. alcance final = alcance × volume × ambiente × condição × oclusão × dificuldade, preso entre o mínimo e o máximo do preset.
- `DoIDetectFootsteps`: 100% perto (mais longe com fone); 0% além do máximo; entre os dois, cai linear, com piso de chance por fone, por o bot estar parado e por o som ser do alvo atual.
- `CalcOcclusionMod` (`:137-164`): sem linha de visão, reduz por tipo de som (tiro, supressor, corrida, passo, outros).
- `CalcEnvironmentMod` (`:166-177`) e `CalcBunkerVolumeReduction` (`:53-73`): dentro × fora e profundidade de bunker reduzem.
- `CalcConditionMod` (`:247-281`): audição atual do vanilla, dificuldade e, fora tiro, sem fone, capacete pesado, morrendo sem analgésico, correndo, respiração pesada.
- ⚠️ **Defeito, limite IA × IA (`ShallLimitAI`, `GetMaxRange`, `:179-245`):** os alcances `_farDistance`, `_veryFarDistance` e `_narniaDistance` (estáticos) só são preenchidos em `updateSettings` (`:283-295`, com `_lastCalcFrame`). **Nada chama nem assina essa função** (uma `grep` no mod só acha a declaração). Os alcances ficam 0.
  - Com o preset padrão (`LimitAIvsAIGlobal` e `LimitAIvsAIHearing` ligados, `AILimitSettings.cs:12`, `:45`), qualquer som de IA cuja faixa de limite seja "longe" ou mais (a fonte, ou o ouvinte quando a fonte é vanilla) é **descartado**, salvo entre alvos atuais um do outro.
  - Os valores pretendidos eram 100/60/25 m (`AILimitSettings.cs:48-53`).
  - Efeito: **bots a mais de 150 m de qualquer humano não ouvem outros bots**: nem tiroteio de bot contra bot, nem passos.

### 3.4 Onde o som veio — `HearingDispersionClass`

`SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:12-223`.
- `CalcRandomizedPosition` (`:18-74`):
  - a até 3 m da última posição conhecida, usa ela (`MIN_DISTANCE_LAST_KNOWN_NO_RANDOMIZATION`);
  - senão, erro = distância ÷ valor do tipo de som (`getBaseDispersion`, `:189-198`) × ângulo (mais erro pelas costas, `getDispersionModifier`, `:200-214`), limitado pelo preset;
  - procura um ponto **alcançável** no raio com `GetRandomReachablePointAroundPlayer` (`:126-172`): **até 20 tentativas de `NavMesh.SamplePosition` + `NavMesh.CalculatePath` síncronos** num `NavMeshPath` estático (`_randomPath`);
  - se falhar, usa a última posição conhecida ou **a posição real** do inimigo.
- ⚠️ **Defeito de precedência (`:30-34`):** `distância − 3 / 50 − 3` deveria ser `(distância − 3) / (50 − 3)` (`MAX_DISTANCE_LASTKNOWN_REDUCE_RANDOM`, `MIN_COEF_LASTKNOWN_REDUCE_RANDOM`). A redução de erro perto da última posição só acontece entre 3 e ~4 m, não até 50 m.
- Sem uso:
  - `GetRandomReachablePointInBoxAroundPlayer` (`:76-124`, aloca um `NavMeshPath` por tentativa) e `RandomPointInBox` (`:176-185`);
  - `getRandomizedDirection` (`:216-222`) e `_preAlocPathList` (`:187`).

### 3.5 Dados de som sem uso — `BotSound`, `SoundInfoData`, `SoundDispersionData`, `SoundRangeData`, `SoundRangeModifiers`, `SoundResultsData` e `BulletData`

`SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:8-142`. É um modelo de dados de um som ouvido:
- `BotSound`: `Enemy`, `Distance`, `Info`, `Results`, `Range`, `Dispersion`, `BulletData`;
- `SoundInfoData`: `SourcePlayer`, `IsAI`, `Position`, `SoundType`, `IsGunShot`, `Power`, `Volume`;
- `SoundDispersionData`: `Dispersion`, `EstimatedPosition` e os campos marcados "Unused" (`DistanceDispersion`, `AngleDispersionX`, `AngleDispersionY`, `DispersionModifier`, `DispersionType`);
- `SoundRangeData`: `FinalRange`, `BaseRange`, `Modifiers`;
- `SoundRangeModifiers`: `CalcFinalModifier`, `FinalModifier`, `EnvironmentModifier`, `ConditionModifier`, `OcclusionModifier`;
- `SoundResultsData`: `Heard`, `VisibleSource`, `LimitedByAI`, `SoundFarFromPlayer`, `ChanceToHear`, `EstimatedPosition`;
- `BulletData`: `BulletFelt`, `BulletFiredAtMe`, `ProjectionPoint`, `ProjectionPointDistance`, `Suppressed`.

**Nada cria um `BotSound`** (nenhum `new BotSound` no mod): `EnemyHearing.LastSoundHeard` (§3.6) fica sempre nulo. É código morto.

### 3.6 Audição por inimigo — `EnemyHearing`

`SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:10-150`, um por inimigo por bot.
- Estado: `Heard`, `TimeSinceHeard`, `LastHeardPosition`, `LastSoundHeard` (sempre nulo, §3.5) e `EnemyHeardFromPeace` (ouvido quando o bot estava em paz, o que faz a busca ir furtiva, S03 §3.5). `Init`/`Dispose` assinam o primeiro contato visual, que zera essa flag (`resetHeardFromPeace`), e `TickEnemy` também a zera ao ver.
- `SetHeard` (`:61-96`): marca ouvido e atualiza a posição (`UpdateHeardPosition`, `:137-146`). Avisa o grupo no máximo 1 vez por segundo (`REPORT_HEARD_FREQUENCY`, `_nextReportHeardTime`) e dispara o evento de som. `_timeLastHeard` guarda a hora.
- `updateEnemyAction` (`:98-135`): pelo tipo do som, marca o inimigo como **recarregando**, **com granada**, **saqueando**, **se curando** ou **em cirurgia**, e avisa o grupo (`UpdateSharedEnemyStatus`, S11). Essa "ação vulnerável" é o que a decisão usa para avançar (S09).
- `OnEnemyKnownChanged` (`:49-59`): inimigo esquecido zera tudo.

## 4. O lado do som (`SAIN/Classes/BotManager/BotHearingClass.cs`, `SAIN/Classes/Player/*`, `SAIN/Helpers/SAINSoundTypeHandler.cs`)

### 4.1 Distribuidor — `BotHearingClass`

`SAIN/Classes/BotManager/BotHearingClass.cs:9-145`, no gerente de bots. O construtor `BotHearingClass` recebe o gerente.
- `PlayAISound` (três sobrecargas, `:52-102`): som de um jogador ativo, depois de 1 s de raid (`ShallPlayAISound`, §4.3).
  - Guarda no jogador (S02 §4.2) e dispara `AISoundPlayed`.
  - **Inicia uma corrotina por som** (`WaitDelayThenPlayDefaultBotEvent`, `:104-118`, com um `new WaitForSeconds` por chamada), que 0,1 s depois reenvia ao vanilla (`playBotEvent`, `:120-124`, com o tipo convertido em `getBaseSoundType`, `:126-144`: tiro, tiro com supressor, e todo o resto como "passo").
  - É o caminho pelo qual os bots do SAIN, pelo sensor vanilla que continua assinado (§2.1), e os vanilla que ainda ouvem recebem os sons.
- `PlayerTalked` (`:27-50`): fala de jogador vivo: respiração 35 m, dor 70 m, outras 40 ou 70 m conforme a marcação. Dispara `PlayerTalk` (chamado do patch de fala, S11).
- `BulletImpacted` (`:20-25`): repassa o impacto a todos os bots pelo evento `BulletImpact`.

### 4.2 Passos e movimento — `PlayerSoundController`

`SAIN/Classes/Player/PlayerSoundController.cs:12-253`, por jogador.
- `HandleMovementState` (`:24-164`), assinado na troca de estado de movimento:
  - **sai logo se o jogador é IA** (`:26-29`): passos, corrida, salto e deitar **de bots** não entram no som SAIN;
  - para humanos: corrotina de corrida (`StartRunCoroutine`, `:179-207`) e de sprint (`StartSprintCoroutine`, `:209-237`), que tocam um passo a cada mudança do sinal do animador (no mínimo 0,2 s) se a superfície faz barulho a 40 ou 60 m (`RunSurfaceRange`, `SprintSurfaceRange`);
  - som ao parar a corrida, ao levantar do chão, ao saltar e ao deitar (mais alto vindo da corrida).
- `CalculateStepVolume` (`:166-177`): volume do passo do jogo (postura, velocidade, furtividade).
- Estado: `_runCoroutine`, `_sprintCoroutine`, `_lastStepTime`, `_playedAtLeastOneStep` e `_lastAnimatorSign`. `Dispose` para as corrotinas.

### 4.3 Dados do som — `SoundEvent`, `AISoundData` e `PlayerAISoundPlayer`

- `SoundEvent` (`SAIN/Classes/Player/SoundEvent.cs:7-42`): `readonly struct` (sem alocação). Campos: `SoundType`, `Phrase`, `TagStatus`, `Position`, `SoundSpeed`, `Range`, `Volume`, `BaseRangeWithVolume`, `PlayerComponent`, `TimeCreated`, `IsGunShot`, `ProfileId`, `IsAI` e `EnvironmentId`. Métodos `IsValid` e `GetPlayer`.
- `AISoundData` (`SAIN/Classes/Player/AISoundData.cs:7-59`): o som visto por um bot. Campos `Sound`, `Bot`, `Enemy`, `PlayerDistance`, `SoundTravelTime` (distância ÷ velocidade do som, ou da bala no tiro) e `Reported`. `CanReport` espera o som chegar mais a reação.
- `PlayerAISoundPlayer` (`SAIN/Classes/Player/PlayerAISoundPlayer.cs:5-30`): `ShallPlayAISound` só deixa o jogador fazer som 1 s depois de criado (`SoundMakerStarted`, `_startPlaySoundsTime`). O construtor `PlayerAISoundPlayer` marca a hora.

### 4.4 Som de animação — `SAINSoundTypeHandler`

`SAIN/Helpers/SAINSoundTypeHandler.cs:6-52`. `AISoundFileChecker`, chamado a **cada evento de som de animação** de qualquer jogador vivo (§2.4):
- granada em mãos: pino ou saque da granada;
- remédio: cura (metade do alcance para tirar a tampa ou injetar);
- **qualquer outro item: "recarga"** (`:43-47`), seja qual for o som. Mirar, checar munição e trocar de modo de disparo viram "recarga".
- ⚠️ Lê `player.HandsController.Item` sem testar nulo (`:16`).

Cada evento vira um som SAIN, uma corrotina de reenvio e, se ouvido, um "inimigo recarregando" no grupo (§3.6). O fork classifica como recarga só nomes com "Reload" ou "Mag", cria som de comer e beber e manda o resto para "barulho de equipamento" (`AUD-02-02`, `AUD-02-05`, S01 §10).

## 5. Diferenças do fork multithread

| Arquivo | Original | Fork | Origem | Veredito |
|---|---|---|---|---|
| `HearingInputClass.cs` (conversas) | Processa a lista genérica no lugar da de conversas; a lista de conversas cresce sem limite | Processa a lista certa; limpa todas as listas e o evento no `Dispose`; comparador estático na ordenação | `AUD-02-01`, `AUD-02-02`, `AUD-02-04`, `AUD-08-02` | 🔧 Correção (vazamento e comportamento: o bot passa a reagir a falas) + ✅ |
| `HearingInputClass.cs` (acordar) | — | `ForceInstantWakeup()` no início de `OnBulletFlyBy` e de `bulletImpacted` | LOD do fork | ❌ Descartar: `bulletImpacted` é chamado em **todo bot** a **cada impacto de bala do mapa**, antes de qualquer filtro. Cada impacto acorda todos os bots e seus esquadrões por 15 s. Com tiros frequentes, o LOD (S02 §12) fica desligado. Acordar só pela bala que passa perto (`OnBulletFlyBy`) é ✅ |
| `SAINSoundTypeHandler.cs` | Todo som de animação vira "recarga"; sem teste de nulo | Classificação por nome; comer e beber; barulho de equipamento | `AUD-02-02`, `AUD-02-05` | 🔧 Correção. ⚠️ **Efeito colateral:** acaba com os falsos "recarregando" que o bot usava para avançar (S09). Pode ser parte da diferença de agressividade entre original e fork; a conferir no S09 |
| `SAINHearingSensorClass.cs` | — | Tiro audível de inimigo nunca visto, perto o bastante, marca "ameaça pessoal" (`RegisterPersonalThreat`), igual à bala que passa perto | Item de comportamento do fork ("01-spec §10"), `CR-01-02`, `PA-02-02` | ⚠️ Arriscado: alimenta o "parar de atirar em cobertura" do S03 §9 |
| `EnemyHearing.cs:143` | `ReportEnemyPosition(Enemy, …)` | `ReportEnemyPosition(Bot, Enemy, …)` | — | ➖ (assinatura mudada no S11) |

O fork **não** corrige:
- a condição invertida do `HearingSensorPatch`;
- o corte global do som de tiro vanilla;
- o ensurdecimento invertido;
- os alcances IA × IA nunca carregados;
- a precedência da dispersão;
- a corrotina por som.

## 6. Respostas às perguntas do S05

1. **Como o SAIN muda a audição vanilla e quanto custa.**
   - O SAIN corta o tiro vanilla para todos e passa o tiro e os outros sons pelo próprio sistema (§2, §4), que os reenvia ao vanilla 0,1 s depois.
   - Por defeito, a audição vanilla continua inteira nos bots do SAIN e some nos vanilla (§2.1). D-08 do EFT núcleo **piora**: os bots do SAIN pagam as duas.
   - Custo:
     - distribuição a 30 Hz (jogadores² × sons);
     - processamento a 15 Hz por bot, com ordenação;
     - uma corrotina por som;
     - até 20 buscas de caminho síncronas por som ouvido (§3.4);
     - uma corrotina por bala.
   - Nada disso é medido pelo BotMeter (S02 §10).
2. **Fatores que mudam a chance de ouvir.**
   - Distância e tipo de som, fone de ouvido, capacete pesado, estar correndo ou ofegante, estar morrendo.
   - Linha de visão (oclusão), dentro × fora e bunker, dificuldade e audição atual do vanilla.
   - Chance de passo com piso por fone, por estar parado e por ser o alvo atual.
   - Para IA × IA longe de humanos, o defeito do §3.3.

## 7. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| S5-C1 | Som próprio com fila, tempo de viagem do som, ensurdecimento e posição estimada com erro: boas ideias. | **Copiar a ideia**, sem os defeitos: ensurdecimento que funcione, conversas processadas, erro que diminui perto da última posição (fórmula certa). |
| S5-C2 | Duas audições ao mesmo tempo nos bots do SAIN e nenhuma nos vanilla. | **Uma audição só**: o Cortex desliga a vanilla nos bots dele (a intenção do `HearingSensorPatch`), deixa a vanilla intacta nos outros, e entrega o som com custo limitado (grade espacial, não jogador²). |
| S5-C3 | Posição estimada por até 20 buscas de caminho síncronas por som. | Usar a malha amostrada uma vez e o serviço de caminho com orçamento (S2-C5). |
| S5-C4 | Todo som de animação vira "recarga" no original e alimenta avanço. | Classificar o som pelo evento real (recarga, checar câmara, mirar). O "inimigo recarregando" é um gatilho tático **real** e deve ser confiável. |
| S5-C5 | Bots longe de humanos não se ouvem (alcances 0). | **Decidir de propósito** quanto bot × bot longe do jogador o Cortex simula. É uma alavanca de desempenho, mas que mude o comportamento por escolha, não por defeito. |
| S5-C6 | Fork: impacto global acorda todos. | **Não copiar**; acordar por evento local (bala perto, som ouvido, colega atingido). |
| S5-C7 | Passos de bots fora do som próprio. | No Cortex, bots também geram passo, corrida e salto no mesmo sistema (furtividade bot × bot e jogador × bot iguais). |

## Checklist de cobertura (S05)

| Arquivo | Tipos | Seção |
|---|---|---|
| `SAIN/Patches/BotHearing/*` (6), `SAIN/Patches/HearingPatches.cs` | `HearingSensorPatch`, `TryPlayShootSoundPatch`, `OnMakingShotPatch`, `RegisterShotPatch`, `BulletImpactPatch`, `DryShotPatch`, `TreeSoundPatch`, `DoorSoundPatch`, `DoorBreachSoundPatch`, `LootingSoundPatch`, `AimSoundPatch`, `PlaySwitchHeadlightSoundPatch`, `TogglableSetPatch`, `SoundClipNameCheckerPatch`, `SoundClipNameCheckerPatch2`, `GrenadeCollisionPatch`, `GrenadeCollisionPatch2`, `OnWeaponModifiedPatch`, `SpawnInHandsSoundPatch` | §2 |
| `SAIN/Classes/Bot/Sense/Hearing/*` (5) | `SAINHearingSensorClass`, `HearingInputClass`, `HearingAnalysisClass`, `HearingDispersionClass`, `BotSound`, `SoundInfoData`, `SoundDispersionData`, `SoundRangeData`, `SoundRangeModifiers`, `SoundResultsData`, `BulletData` | §3 |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs` | `EnemyHearing` | §3.6 |
| `SAIN/Classes/BotManager/BotHearingClass.cs`, `SAIN/Classes/Player/*` (4), `SAIN/Helpers/SAINSoundTypeHandler.cs` | `BotHearingClass`, `PlayerSoundController`, `SoundEvent`, `AISoundData`, `PlayerAISoundPlayer`, `SAINSoundTypeHandler` | §4 |
