---
title: SAIN — S13 — Patches gerais, utilitários e modelos
mod: SAIN 4.4.3 (original)
date: 2026-11-01
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-01)
executor: Claude
---

# SAIN — S13 — Patches gerais, utilitários e modelos

> Fonte: `mods/SAIN/original` (caminhos relativos a essa pasta). Lista: [`S13-lista-arquivos.txt`](S13-lista-arquivos.txt). Inventário: [`S13-inventario-membros.md`](S13-inventario-membros.md) (59 arquivos, 4155 linhas, 126 tipos, 38 patches).
> Liga com: S01 §2 (todos os patches ligados sempre), S04 a S12 (quem usa cada utilitário), EFT núcleo N04b e N06a (tiro e conhecimento do inimigo vanilla).

## 1. Resumo em linguagem simples

- **Os patches deste bloco mudam regras do jogo para todos os bots**, não só para os do SAIN. Os que mais pesam:
  1. **Fim dos "erros de propósito" do jogo** (`RemoveSkillIssueController`). O jogo base tem um controle que, quando um bot acerta um **jogador humano**, às vezes anula o dano:
     - os primeiros tiros erram de propósito;
     - não há tiro na cabeça além de certa distância;
     - não há dano enquanto o bot deita, levanta ou anda com caminho longo.
     
     O SAIN troca esse método por "sempre aplica o dano", para **todo bot**. Junto com `CAN_SHOOT_TO_HEAD` = verdadeiro nas configurações globais (§5), o jogo fica bem mais letal para o jogador.
  2. **Escalada liberada para todo bot**: o componente de escalada é criado como o do jogador. É o que deixa o `TryVault` do S08 funcionar.
  3. **Corpo a corpo vanilla quebrado** (⚠️): o patch da corrida até o inimigo com faca termina com "pula o original" **também para bots que não são do SAIN**. Bots sem SAIN (tipos desligados, outra camada) não correm para golpear.
  4. **Chefes perdem a regeneração e o analgésico** que o jogo dá a alguns deles, quando o SAIN cuida do bot.
  5. **Pedidos entre bots desligados em combate**: com a camada do SAIN ativa, o bot ignora pedidos de outros bots (seguir, lançar granada, voz e gestos de IA) e os "pontos para procurar" do grupo. Os do jogador humano continuam.
  6. **Conhecimento do inimigo**: "já viu" e "deve conhecer" do jogo passam a seguir o SAIN (S06).
  7. **Granadas**: o perigo e o estouro vanilla são trocados pelos do SAIN (S10), com efeito equivalente para os outros bots.
  8. **Mão do jogador**: todo item na mão é registrado, e sacar granada, comer e se curar fazem **som** para os bots (S05).
- **Dados do jogador** (§4):
  - cada jogador guarda dados de **todos os outros**. Isso inclui dois vetores nativos de raios por par que **nunca são usados**: memória e tempo de nascimento desperdiçados, crescendo com o quadrado do número de jogadores;
  - ⚠️ **"na malha" mal calculado:** a posição "na malha" usa o x e o z do próprio jogador com a altura do ponto achado. A distância horizontal fica sempre zero, então qualquer malha a até 1 m conta como "estou na malha", e o ponto guardado **não fica sobre a malha**. Como o movimento do S08 começa o caminho desse ponto, um bot até ~1 m fora da malha (numa moita, colado numa parede) pode não conseguir calcular caminho. **Hipótese forte para o "não sabe sair da moita"** (perguntas §4), a testar em jogo;
  - essa verificação roda **a cada frame por bot** (`SamplePosition` a 60 Hz).
- **Personalidade** (§5): a escolha passa por personalidade forçada, apelido, chefe, sorteio e requisitos de poder. **A personalidade por apelido nunca funciona**: compara com um apelido que nunca é preenchido (S09 §8.5). E a ordem do dicionário pesa (a primeira que passa no sorteio ganha).
- **Configurações globais do jogo** (§6): o SAIN reescreve, na entrada da raid, valores do núcleo de IA que valem para **todos os bots**: tiro na cabeça, Scavs não se agrupam, som de porta, dispersão e outros (arquivo `CoreOverrides`).
- **Utilitários e modelos** (§7, §8): direção e distância em cache, eventos liga e desliga, registro, JSON dos presets, depuração. ⚠️ O cálculo do ponto de perigo da granada tem o segundo raio **ao contrário**.
- **Fork:** só um log de erro no carregamento de JSON e um valor novo no enum de fogo amigo (`ObstructedBlock`, S04).

## 2. Patches gerais — `Helpers`, `SetInHands_Empty`, `Proceed_Weapon_Patch`, `SetInHands_Weapon_Stationary_Patch`, `SetInHands_Knife_Patch`, `SetInHands_Grenade_Patch`, `SetInHands_Food_Patch`, `SetInHands_Meds_Patch1`, `SetInHands_Meds_Patch2`, `SetInHands_QuickUse_Patch1`, `SetInHands_QuickUse_Patch2`, `BotOwnerActivatePatch`, `StopRequestExecutePatch`, `SetEnvironmentPatch`, `AddPointToSearchPatch`, `SetPanicPointPatch`, `HaveSeenEnemyPatch`, `TurnDamnLightOffPatch`, `ShallKnowEnemyPatch`, `ShallKnowEnemyLatePatch`, `GrenadeThrownActionPatch`, `GrenadeExplosionActionPatch`, `BlockVoiceRequestsPatch`, `BlockGrenadeThrowRequestsPatch` e `BlockRequestPatch`

`SAIN/Patches/GenericPatches.cs`. Todos ligados sempre (S01 §2). "Em combate" = bot do SAIN com camada SAIN ativa (`IsBotInCombat`, S01).

### 2.1 O que está na mão — os patches `SetInHands_*` e `Helpers`

`Helpers.SetItemEquiped` (`:20-29`) avisa o componente do jogador (S02) do item na mão. Cada patch de `GetTargetMethod` pega uma versão de `Player.SetInHands`, `Player.Proceed`, `Player.SetEmptyHands`, `Player.SetStationaryWeapon` ou `Player.SetInHandsForQuickUse`:

| Patch | Momento | Além de registrar o item |
|---|---|---|
| `SetInHands_Empty` (`:31-43`) | `Patch` posfixo | — |
| `Proceed_Weapon_Patch` (`:48-61`) | `Patch` posfixo (troca de arma) | — |
| `SetInHands_Weapon_Stationary_Patch` (`:63-75`) | `Patch` posfixo (arma fixa) | — |
| `SetInHands_Knife_Patch` (`:77-90`) | `Patch` posfixo | — |
| `SetInHands_Grenade_Patch` (`:92-113`) | `PatchPrefix` | **som de "puxar o pino"** para os bots |
| `SetInHands_Food_Patch` (`:115-142`) | `PatchPrefix` | som de comer ou beber |
| `SetInHands_Meds_Patch1` (`:144-176`) e `SetInHands_Meds_Patch2` (`:178-210`) | `PatchPrefix` | som de cura, ou de cirurgia se o item conserta parte destruída |
| `SetInHands_QuickUse_Patch1` (`:212-225`) e `SetInHands_QuickUse_Patch2` (`:227-240`) | `PatchPrefix` (uso rápido) | — |

Vale para **todos os jogadores**, humanos inclusive: o jogador que se cura ou saca uma granada faz som para os bots (S05). O alcance vem do preset de audição (S14).

### 2.2 Regras de bot — `BotOwnerActivatePatch`, `SetPanicPointPatch`, `TurnDamnLightOffPatch` e `SetEnvironmentPatch`

- `BotOwnerActivatePatch` (`:246-277`, `BotOwner.method_11`, `PatchPrefix`): na ativação de um bot do SAIN, **pula** o original, que dá analgésico, desliga o metabolismo e dá regeneração aos chefes que o preset do jogo pede. O SAIN só desliga o metabolismo. **Chefes com regeneração ou analgésico perdem isso.**
- `SetPanicPointPatch` (`:342-354`, `BotMemoryClass.SetPanicPoint`): o "ponto de pânico" vanilla não existe para bot do SAIN.
- `TurnDamnLightOffPatch` (`:381-394`, `BotWeaponSelector.TryChangeToSlot`, todos os bots): apaga a lanterna antes de trocar de arma.
- `SetEnvironmentPatch` (`:309-321`, `SetEnvironment` dos dados de IA do jogador, `GClass591` = StubAIData): avisa o gerente quando o jogador entra ou sai de ambiente interno (bunker, S08 §10).

### 2.3 Conhecimento do inimigo — `HaveSeenEnemyPatch`, `ShallKnowEnemyPatch` e `ShallKnowEnemyLatePatch`

- `HaveSeenEnemyPatch` (`:356-379`, getter `EnemyInfo.HaveSeen`, `PatchPostfix`): se o jogo diz "não viu" e o SAIN conhece o inimigo, vira "viu".
- `ShallKnowEnemyPatch` (`:396-413`) e `ShallKnowEnemyLatePatch` (`:415-432`), `EnemyInfo.ShallKnowEnemy` e `ShallKnowEnemyLate`: o resultado vanilla é **trocado** pelo "conhecido" do SAIN (S06).
- ⚠️ Os três chamam `CheckAddEnemy`, que **cria** o inimigo do SAIN se ainda não existe, dentro de uma consulta (como no S04 §2.2).

### 2.4 Pedidos e grupo — `StopRequestExecutePatch`, `AddPointToSearchPatch`, `BlockVoiceRequestsPatch`, `BlockGrenadeThrowRequestsPatch` e `BlockRequestPatch`

Em combate, o bot do SAIN ignora o que vem de outras IAs:
- `StopRequestExecutePatch` (`:279-307`, `method_13` da camada de pedido de luta, `GClass84` = FightRequestLayer): pedido de uma IA não roda;
- `BlockRequestPatch` (`:518-540`, `AIDataRequestController.TryAdd`): pedido de IA é recusado;
- `BlockVoiceRequestsPatch` (`:474-496`, `BotReceiver.method_5`): voz e gesto de IA não viram ação;
- `BlockGrenadeThrowRequestsPatch` (`:498-516`, `BotRequestController.TryActivateThrowGrenadeRequestToPlace`): nenhum pedido de "joga granada ali";
- `AddPointToSearchPatch` (`:323-340`, `BotsGroup.AddPointToSearch`): o grupo vanilla não recebe "ponto para procurar".

Pedidos do jogador humano (por exemplo, a um Scav amigo) continuam valendo. Junto com o S11 §4.2, a coordenação vanilla do grupo fica desligada para bot do SAIN em combate.

### 2.5 Granadas — `GrenadeThrownActionPatch` e `GrenadeExplosionActionPatch`

- `GrenadeThrownActionPatch` (`:434-454`, `BotsController.method_5`): o jogo dava o perigo da granada a **todos** os bots (`EFT/BotsController.cs:389-396`). O SAIN dá só aos que **não** são dele; os seus recebem pelo rastreador com tempo de reação (S10 §5.2).
- `GrenadeExplosionActionPatch` (`:456-468`, `BotsController.method_3`): o estouro vanilla (som de 190 m e fumaça para os grupos, `EFT/BotsController.cs:346-388`) é desligado. O controlador do SAIN faz o mesmo (200 m, S10 §5.3). Equivalente.

## 3. Patches de correção — `RemoveSkillIssueController`, `RunToEnemyUpdatePatch`, `EnableVaultPatch`, `FightShallReloadFixPatch`, `FixItemTakerPatch`, `FixItemTakerPatch2`, `RotateClampPatch`, `BotGroupAddEnemyPatch`, `BotMemoryAddEnemyPatch`, `StopSetToNavMeshPatch`, `StopSetToNavMeshPatch2`, `EnableUsecPmcKhorovodPatch`, `EnableBearPmcKhorovodPatch` e `VersionLabelPatch`

| Patch | Alvo (`GetTargetMethod`) | Método | O que faz | Para quem |
|---|---|---|---|---|
| `RemoveSkillIssueController` (`SAIN/Patches/Fixes/RemoveSkillIssueController.cs:14-26`) | `BotOwner.ShouldApplyDamage` | `Transpile` (`[PatchTranspiler]`) | Corpo trocado por "devolve verdadeiro" | **todos os bots** |
| `RunToEnemyUpdatePatch` (`SAIN/Patches/FixPatches.cs:16-127`) | `BotMeleeWeaponData.RunToEnemyUpdate` | `Patch` (prefixo) | Corrida com faca pelo motor do SAIN (S08) | bot do SAIN em combate; ⚠️ abaixo |
| `EnableVaultPatch` (`:129-146`) | `Player.InitVaultingComponent` | `Patch` (prefixo) | `aiControlled = false`: a escalada do bot é a do jogador | todo jogador com esqueleto completo |
| `FightShallReloadFixPatch` (`:148-165`) | `BotReload.FightShallReload` | `Patch` | Em combate, "deve recarregar" é sempre sim (a decisão real é a do S09) | em combate |
| `FixItemTakerPatch` (`:168-180`) e `FixItemTakerPatch2` (`:183-195`) | `BotItemTaker.method_12` e `RefreshClosestItems` | `PatchPrefix` | Não roda com o bot morto ou nulo (o próprio código pergunta se ainda é preciso) | todos os bots |
| `RotateClampPatch` (`:197-212`) | `Player.Rotate` | `PatchPrefix` | Correndo em combate, gira sem o limite de giro | em combate |
| `BotGroupAddEnemyPatch` (`:214-231`) e `BotMemoryAddEnemyPatch` (`:233-250`) | `BotsGroup.AddEnemy` e `BotMemoryClass.AddEnemy` | `PatchPrefix` | Recusa inimigo nulo ou IA sem jogador (bot já descartado) | todos os bots |
| `StopSetToNavMeshPatch` (`:252-270`) e `StopSetToNavMeshPatch2` (`:272-288`) | `BotMover.method_9` e `method_21` do motor substituto (`GClass494` = BotMoverImpostor) | `PatchPrefix` | Em combate, o motor vanilla não "puxa" o bot de volta à malha | em combate |
| `EnableUsecPmcKhorovodPatch` e `EnableBearPmcKhorovodPatch` (`SAIN/Patches/Event/EnablePMCKhorovodPatches.cs:10-53`) | `EventsPriority` das estratégias de PMC (`GClass350`, `GClass348`) | `Patch` | Com a "piada" ligada, PMCs vão à árvore de Natal (prioridades de evento, `GClass671` = BotEventsPriority) | PMC |
| `VersionLabelPatch` (`SAIN/Patches/UI/VersionLabelPatch.cs:8-27`) | `PreloaderUI.method_6` | `Prefix` | Põe "SAIN versão" no rótulo da tela (`ModName`) | interface |

### 3.1 Os "erros de propósito" do jogo — `RemoveSkillIssueController`

- `ShouldApplyDamage` do bot chama o controle de erros (`BotEnemiesMissController`, `GClass474.cs:67-128`), consultado em todo acerto de bot (a chamada `ShouldApplyDamage` em `EFT/Player.cs:30414`). Contra **alvo humano** e bala, ele devolve "não aplica" quando:
  - é o mesmo disparo que já errou de propósito;
  - o bot está deitando ou levantando, longe;
  - restam "erros de partida" (`MissRemain`, N06a);
  - é tiro na cabeça além da distância;
  - o bot anda com caminho, longe;
  - o sorteio de erro manda.
- O comentário do autor diz que o patch tira o "headshot cancelado de certos bots". Na prática, ele tira **todo** o controle de erros, para **todo bot**.
- **Efeito:** os bots erram menos de propósito, contra o jogador. É uma decisão de dificuldade, não um defeito, mas é global e não tem opção. Para o Cortex: decisão explícita e configurável (S8-C5).

### 3.2 A corrida com faca — `RunToEnemyUpdatePatch`

- Para bot do SAIN em combate, refaz a corrida até o inimigo pelo motor do SAIN: levanta, troca para a faca, olha, corre (urgência alta), golpeia, para perto e recalcula.
- ⚠️ **Defeito:** o `return false` final (`:125`) está **fora** do teste. Para bot que **não** é do SAIN, ou do SAIN fora da camada, o original **também é pulado**. Esses bots param de correr para o golpe. Afeta tipos com o SAIN desligado e camadas vanilla de corpo a corpo.

## 4. Dados do jogador — `OtherPlayersData`, `OtherPlayerData`, `OtherPlayerLoSData`, `BodyColliderLoSData`, `PersonActiveClass`, `PlayerComponentBase`, `SAINAIData`, `AIDataBase` e `PlayerDataExtensions`

### 4.1 Os outros jogadores — `OtherPlayersData`, `OtherPlayerData`, `OtherPlayerLoSData` e `BodyColliderLoSData`

- `OtherPlayersData` (`SAIN/Classes/Player/OtherPlayersData.cs:6-97`), por jogador (S02). O construtor `OtherPlayersData` assina a entrada e a saída de jogadores e adiciona os vivos (`PlayerAdded`, `PlayerRemoved`). Guarda em `DataDictionary`, `DataHashSet` e `DataList`. `Dispose` solta tudo.
  - ⚠️ Em `PlayerAdded` (`:51-85`), se o jogador já existia, o dado antigo sai do dicionário e do conjunto (`:74-79`), mas **não sai da lista** e **não é descartado**. Os vetores nativos dele ficam presos até o fim da raid. Raro (precisa da entrada dupla).
- `OtherPlayerData` (`SAIN/Classes/Player/PlayerData.cs:10-31`): `ProfileId`, `OtherPlayerComponent`, distância (`DistanceData`, §8), `LoSData` e raios de audição (`IsInHearingRadius_Footsteps` 100 m, `IsInHearingRadius_GunFire` 500 m, usados no tick do mundo, S02). `Dispose`.
- `OtherPlayerLoSData` (`:33-154`):
  - o construtor `OtherPlayerLoSData` cria **dois `NativeArray` persistentes** (`RaycastCommands`, `RaycastHits`) e `RaycastArray` do tamanho das partes do corpo (`BodyPartColliders`, listas estáticas `_bodyPartColliders` e `_bodyPartColliderTypes` usadas só na montagem);
  - `ScheduleRaycasts`, `ReadLoSRaycastResults`, `ReadVisionRaycastResults` e `ReadShootRaycastResults` **não são chamados por ninguém**. A visão usa o próprio lote do S02/S04;
  - **custo morto:** um par de vetores nativos para **cada par** de jogadores (N² ao todo), criados no nascimento de cada um. `Dispose` libera.
- `BodyColliderLoSData` (`:156-164`): `BodyPartColliderType`, `PartType`, `TimeLastLineofSightSuccess`, `TimeLastVisibleSuccess`, `TimeLastCanShootSuccess`, `LastSuccessCastPoint`.

### 4.2 Base e estado — `PersonActiveClass`, `PlayerComponentBase`, `SAINAIData` e `AIDataBase`

- `PersonActiveClass` (`SAIN/Classes/Player/PersonClasses/PersonActiveClass.cs:6-64`): `CheckActive` (vivo, com transformação e, se IA, com o `BotOwner` vivo; `CheckAlive`) → `PlayerActive` e `IsAlive`, com `OnPlayerActiveChanged`. `Disable` força inativo.
- `PlayerComponentBase` (`SAIN/Classes/Player/PlayerComponentBase.cs:9-34`): base das peças do jogador (`PlayerComponent`, `Position`, `LookDirection`, `Transform`, `Player`, `Dispose` vazio).
- `SAINAIData` (`SAIN/Classes/Player/SAINAIData.cs:7-27`): `IsAI`, `AIGearModifier` (S04), `PlayerLocation` (S08 §10) e `AISoundPlayer` (S05). O construtor `SAINAIData` monta as três.
- `AIDataBase` (`SAIN/Classes/Player/AIDataBase.cs:5-22`): base com `AIData`. O construtor `AIDataBase` guarda a referência.

### 4.3 Atualizar os dados — `PlayerDataExtensions`

`SAIN/Extensions/PlayerDataExtensions.cs:10-169`, chamado pela transformação do jogador (S02, `PlayerTransformClass.cs:59`):
- `Update` da cabeça, da arma (cano, direção, raiz, `TRANSFORM_MIN_VELOCITY`, `TRANSFORM_MAX_VELOCITY`), da velocidade e da navegação; `GetUpdatedDirectionData`.
- Navegação (`Update` de `PlayerNavData`, `:99-129`):
  - a cada `NAVMESH_CHECK_FREQUENCY_AI` (1/60 s, **todo frame**) para IA, ou `NAVMESH_CHECK_FREQUENCY` (0,5 s) para humano;
  - `NavMesh.SamplePosition` a até `NAV_SAMPLE_RANGE` (1 m);
  - status pela distância horizontal (`CalcStatus`, `NAVMESH_DISTANCE_ON` 0,35 m, `NAVMESH_DISTANCE_CLOSE` 0,6 m, `NAVMESH_DISTANCE_FAR` 1 m);
  - `IsOnNavMesh` com folga de `ON_NAVMESH_BUFFER_INTERVAL` (0,15 s);
  - `DrawDebugGizmos` (só cria objetos com a depuração ligada).
- ⚠️ **Defeito:** a posição guardada é `new Vector3(playerPosition.x, hit.position.y, playerPosition.z)`, ou seja, o **x e z do jogador** com a altura do ponto achado:
  - a distância horizontal medida em seguida é sempre zero, então qualquer malha a até 1 m dá "na malha";
  - `NavData.Position` não fica sobre a malha quando o jogador está fora dela;
  - o S08 usa esse ponto como **início** do caminho (`CanGoToPoint`) e como posição do bot no seguidor de caminho.
- **Efeito provável:** o bot até ~1 m fora da malha (moita, quina, colado em objeto) não acha caminho e fica parado, sem que o destravamento do S08 o ajude (ele só age andando). **A testar em jogo** (perguntas §4).

## 5. Personalidade — `PersonalityDictionary`, `NicknamesModel` e `EPersonality`

`SAIN/Models/Preset/Personalities/PersonalityDictionary.cs:14-176` (dicionário de personalidade → configurações, carregado do preset, S14). O construtor estático `PersonalityDictionary` pede ao servidor a lista de apelidos (`/sain/namepersonalities`, `_nicknames`, `NicknamesModel` em `SAIN/Models/Preset/Personalities/NicknamesModel.cs:5-20`, `NicknamePersonalities`).
- `GetPersonality` (`:27-69`), a ordem:
  1. personalidade forçada pelo preset global (`checkForcePersonality`);
  2. **apelido** (`setNicknamePersonality`, `:94-109`);
  3. chefe pela tabela global (`setBossPersonality`);
  4. a **primeira** do dicionário que passa (`canBotBePersonality`): sorteio puro (`checkRandomAssignment`) ou requisitos de tipo, poder e nível (`meetsRequirements`) com chance pelo poder (`getChance`, com escala inversa opcional);
  5. senão, PMC: 33% Chad; o resto, Normal.
- ⚠️ O passo 2 usa `Profile.NickName`, que **nunca é preenchido** (S09 §8.5): **a personalidade por apelido nunca acontece**.
- ⚠️ No passo 4, a ordem do dicionário decide. As primeiras personalidades têm mais chance que o valor configurado sugere.
- `GetSettings`. `EPersonality` (`SAIN/Models/Preset/Personalities/EPersonality.cs:3-19`) é o enum das personalidades. O ORBIT lê `Info.Personality` por reflexão (S01).

## 6. Configurações globais do jogo — `HelpersGClass`, `TemporaryStatModifiers`, `CoreOverrides`, `EFTCoreSettings` e `EFTBotSettings`

`SAIN/Helpers/HelpersGClass.cs`.
- `HelpersGClass` (`:10-26`): leitura do núcleo de IA do jogo (`LAY_DOWN_ANG_SHOOT`, `Gravity`, `SMOKE_GRENADE_RADIUS_COEF`).
- `TemporaryStatModifiers` (`:28-53`): modificadores temporários do jogo (`Modifiers`: precisão, velocidade de mira, ganho de visão, dispersão, alcance de visão e de audição), usados pela dificuldade (S09 §8.3) e pela supressão (S10 §4.2). O construtor `TemporaryStatModifiers` preenche.
- `CoreOverrides` (`:55-74`): o arquivo de sobrescrita do núcleo (`README`, `SCAV_GROUPS_TOGETHER` falso, `DIST_NOT_TO_GROUP` 50, **`CAN_SHOOT_TO_HEAD` verdadeiro**, `SOUND_DOOR_OPEN_METERS` 40, `SOUND_DOOR_BREACH_METERS` 70, `JUMP_SPREAD_DIST`, `BASE_WALK_SPEREAD2`, `GRENADE_PRECISION`, `PRONE_POSE`, `MOVE_COEF`, `LOWER_POSE`, `MAX_POSE`, `FLARE_POWER`, `FLARE_TIME`, `SHOOT_TO_CHANGE_RND_PART_DELTA`).
- `EFTCoreSettings` (`:76-130`): o construtor estático `EFTCoreSettings` carrega ou cria o arquivo (`_overrides`). `UpdateCoreSettings` (`:89-122`), chamado no início do mundo (`SAIN/Components/GameWorldComponent.cs:293`), **escreve esses valores no núcleo de IA do jogo**, que vale para **todos os bots**. `UpdateArmorClassCoef` (pelo Realism, `ModDetection`). `Core`.
- `EFTBotSettings` (`:132-155`, dois construtores `EFTBotSettings`, `Name`, `WildSpawnType`, `Settings`): exporta as configurações do jogo por tipo e dificuldade (editor e presets, S14 e S15).

## 7. Utilitários — `Vector`, `Extensions`, `EnumValues`, `WildSpawn`, `ListHelpers`, `MathHelpers`, `Reflection`, `ComponentHelpers`, `BotExtensions`, `ToggleEventBase`, `ToggleEventTimeTrackBase`, `ToggleEventForObjectTimeTracked`, `ToggleEventForObject`, `ToggleEvent`, `ToggleEventTimeTracked`, `Logger`, `JsonEnum`, `JsonUtility`, `Load`, `DebugLabel`, `DebugGizmo` e `DebugGizmos`

### 7.1 Geometria e listas — `Vector`, `Extensions`, `EnumValues`, `WildSpawn`, `ListHelpers`, `MathHelpers`, `Reflection`, `ComponentHelpers` e `BotExtensions`

- `Vector` (`SAIN/Helpers/Vector.cs:8-140`): `FindFlatSignedAngle`, `Raycast`, `Rotate`, `RandomRange`, `IsAngLessNormalized`, `NormalizeFastSelf`, `RotateOnAngUp`, `CanShootToTarget` (raio de ida e, opcional, de volta).
  - Ponto de perigo da granada (`DangerPoint`, `:24-35`): alcance balístico (`CalculateForce`) e dois raios (`CheckThreePoints`, `:37-62`).
  - ⚠️ O segundo raio sai do meio do arco na direção `midPoint − target` (`:53-54`), isto é, **para trás**, e não em direção ao ponto de queda. Um obstáculo na segunda metade do arco não é visto, e o perigo fica no ponto de queda livre. Afeta S10 e o vanilla dos outros bots (§2.5).
- `Extensions` (`SAIN/Helpers/Extensions.cs:15-140`): `CalcPathLength`, `IsLegs`, `IsPMC`, `Convert` (dois sentidos, som do jogo ↔ som do SAIN), `IsGunShot`, `Sqr`, `Scale0to1`, `Scale`, `Randomize`, `Random`, `Round`, `Round10`, `Round100` e `Round1000`.
- `EnumValues` (`SAIN/Helpers/EnumValues.cs:9-115`):
  - listas prontas (`Difficulties`, `WildSpawnTypes`, `AmmoCalibers`, `WeaponClasses`, `Personalities`, `SoloDecisions`, `SquadDecisions`, `SelfDecisions`);
  - `Parse`, `TryParse`, `ParseCaliber`, `ParseWeaponClass` e `GetEnum`;
  - `WildSpawn` (`:11-55`, construtor `WildSpawn`, `CheckAdd`): `IsScav`, `IsGoons`, `Scavs`, `Goons`, e `Bosses` e `Followers` achados pelo nome.
- `ListHelpers` (`SAIN/Helpers/ListHelpers.cs:6-46`: `FilterByPredicateNonAlloc`, `PopulateKeys`, `CloneEntries`), `MathHelpers` (`SAIN/Helpers/MathHelpers.cs:6-32`: `ClampObject`), `Reflection` (`SAIN/Helpers/Reflection.cs:6-31`: `GetFieldsInType`, `GetStaticValue`).
- `ComponentHelpers` (`SAIN/Helpers/ComponentHelpers.cs:8-83`): `DestroyComponent` chama o `Dispose` do componente por reflexão (`.GetMethod("Dispose")` em `TryGetDisposeMethod`, guardado em `DisposeMethods` e `NoDisposeMethods`), com `LogError` e `LogDebug`.
- `BotExtensions` (`SAIN/Extensions/BotExtensions.cs:8-35`): `IsBotActive`, `IsBotNotNullOrDead`.

### 7.2 Eventos liga e desliga — `ToggleEventBase`, `ToggleEventTimeTrackBase`, `ToggleEventForObjectTimeTracked`, `ToggleEventForObject`, `ToggleEvent` e `ToggleEventTimeTracked`

`SAIN/Helpers/Events/ToggleEvent.cs:6-185`. Um valor booleano que avisa quando muda:
- `ToggleEventBase` (`Value`, `SetValue`, construtor `ToggleEventBase`);
- `ToggleEventTimeTrackBase` (guarda `TimeLastTrue` e `TimeLastFalse`, com "tempo desde", construtor `ToggleEventTimeTrackBase`);
- as variantes com `OnToggle` e `CheckToggle`: `ToggleEvent`, `ToggleEventTimeTracked`, `ToggleEventForObject` e `ToggleEventForObjectTimeTracked` (com `Object`), e `ToggleEvent` genérico de 1 a 3 parâmetros (`TypeValue`).

Usado na ativação do bot, na decisão e no "buscando" (S02, S09, S11).

### 7.3 Registro e arquivos — `Logger`, `JsonEnum`, `JsonUtility` e `Load`

- `Logger` (`SAIN/Logger.cs:11-191`, `SAINLogger`):
  - `LogInfo`, `LogDebug`, `LogWarning`, `LogError`;
  - avisos na tela (`NotifyInfo`, `NotifyDebug`, `NotifyWarning`, `NotifyError`, `NotifyMessage`, `_nextNotification`);
  - os dois juntos (`LogAndNotifyInfo`, `LogAndNotifyDebug`, `LogAndNotifyWarning`, `LogAndNotifyError`);
  - `Log` monta o texto com a pilha de chamadas (`CreateErrorMessage`, `GetMaxFrames`, por `StackTrace` e `.GetMethod()` do quadro, custo só quando registra).
- `JsonUtility` (`SAIN/Helpers/JsonUtility.cs:18-210`, `JsonEnum` em `:12`): presets na pasta do plugin (`FileAndFolderNames`, `JsonSerializerSettings`, `PresetsFolder`, `JsonExtension`, `Info`, `GetSAINPluginPath`, `GetPath`, `GetFoldersPath`, `CheckCreateFolder`, `CreateFolder`, `DoesFolderExist`, `DoesFileExist`), `SaveObjectToJson` e `DeletePreset`.
  - `Load` (`:72-156`): `LoadCustomPresetOptions`, `LoadStealthValues` (S04), `DeserializeObject`, `LoadTextFile`, `LoadJsonFile` e `LoadObject` (erro de JSON é engolido no original; o fork registra).

### 7.4 Depuração — `DebugLabel`, `DebugGizmo` e `DebugGizmos`

`SAIN/Helpers/DebugGizmos.cs:13-393`.
- `DebugLabel` (`WorldPos`, `Text`, `Style`, `Scale`, `StringBuilder`, `Enabled`) e `DebugGizmo` (`GameObject`, `Label`, `ExpireTime`).
- `DebugGizmos`:
  - o construtor estático `DebugGizmos` assina a troca de preset (`PresetUpdated`);
  - `ManualUpdate` expira os objetos (`_gizmos`, `AddGizmo`, `AddGUIObject`, `ClearGizmos`);
  - `OnGUI` e `OnGUIDrawLabel` desenham rótulos (`CreateLabel`, `DestroyLabel`, `GetScreenScale`, `_screenScale`, `_nextCheckScreenTime`, `_default`, `_defaultStyle`);
  - formas: `DrawSphere`, `UpdateSphere`, `DrawBox` (duas), `Ray`, `DrawLine`, `SetLinePositions`, `UpdateLinePosition`, `SetGizmoColor`, `SetLineWidth` (`MIN_LINE_WIDTH`, `MAX_LINE_WIDTH`, `LINE_TAPER_START_COEF`, `LINE_TAPER_END_COEF`).
- Tudo só age com a depuração ligada (`DrawGizmos`). **Cuidado ao testar com ela ligada:** a navegação (§4.3) cria duas esferas e uma linha **por bot por frame**.

## 8. Modelos e enums — `DirectionCache`, `DirectionData`, `PlayerDirectionData`, `PlayerDistanceData`, `PlayerHeadData`, `PlayerNavData`, `PlayerVelocityData`, `PlayerWeaponData`, `DispersionValues`, `SAINBodyPart`, `SAINBodyPartRaycast`, `SAINHardCoverData` e `SAINHearingReport`

- Direção e distância:
  - `DirectionCache` (`SAIN/Models/Direction/DirectionCache.cs:8-33`): `Direction`, `DirectionNormalized`, `Magnitude`, `SqrMagnitude`, com dois construtores `DirectionCache` (classe, S08 §3.5);
  - `DirectionData` (`SAIN/Models/Direction/DirectionData.cs:9-44`): `Position`, `Direction`, `DirectionNormalized`, `Distance`, `Dot`, `HorizontalAngle`, `VerticalAngle`, `YDifference`, `Update`, `UpdateDotProductAndCalcNormal` e `UpdateDotProduct` (duas).
- Jogador:
  - `PlayerDirectionData` (`SAIN/Models/PlayerData/PlayerDirectionData.cs:7-14`: `OwnerViewPosition`, `OwnerPosition`, `OwnerLookDirection`, `MainDirectionData`);
  - `PlayerDistanceData` (`SAIN/Models/PlayerData/PlayerDistanceData.cs:8-53`: construtor `PlayerDistanceData`, `SetPlayerDirectionData`, `Data`);
  - `PlayerHeadData` (`HeadLookDirection`, `HeadPosition`);
  - `PlayerNavData` (`SAIN/Models/PlayerData/PlayerNavData.cs:6-23`: `Status`, `Position`, `LastValidHit`, `TimeLastOnNavMesh`, `IsOnNavMesh`, `NextCheckTime`; o defeito do §4.3);
  - `PlayerVelocityData` (`VelocityMagnitudeNormal`, `VelocityMagnitude`, `Velocity`);
  - `PlayerWeaponData` (`SAIN/Models/PlayerData/PlayerWeaponData.cs:5-31`: `FirePort`, `PointDirection`, `WeaponRoot`, `WeaponRootOffset`, `WeaponRootHeightOffset`).
- Estruturas:
  - `DispersionValues` (`MinAngle`, `MaxAngle`, `DistanceModifier`, `VerticalModifier`, S05);
  - `SAINBodyPart` (`SAIN/Models/Structs/SAINBodyPart.cs:7-20`: `Type`, `Transform`, `Colliders`, construtor `SAINBodyPart`) e `SAINBodyPartRaycast` (`:21-26`: `PartType`, `ColliderType`, `CastPoint`);
  - `SAINHardCoverData` (`Id`, `Height`, `Value`, S07);
  - `SAINHearingReport` (`SAIN/Models/Structs/SAINHearingReport.cs:6-13`: `position`, `soundType`, `placeType`, `isDanger`, `shallReportToSquad`, S05, S11).
- Enums sem lógica:
  - em `SAIN/Models/Enums/` e `SAIN/Models/PlayerData/`: `EBackpackStatus`, `ECoverFinderStatus`, `EEnemyAction`, `EEnemySteerDir`, `EHitReaction`, `EPeacefulAction`, `ERaycastCheck`, `ERaycastPart`, `ESAINLayer`, `ESearchMove`, `EShootReason`, `ESoundDispersionType`, `ESquadPersonality`, `ESquadRole` (sem uso, perguntas §5), `ESteerPriority`, `ESuppressionState`, `ETimeOfDay` e `EPlayerNavMeshDistance`;
  - em `SAIN/SAINEnum.cs:3-211`: `ECombatDecision` e `ESquadDecision` (o que nunca é produzido está no S09), `ESelfActionType`, `FriendlyFireStatus` (o fork acrescenta `ObstructedBlock`), `EHeardFromPeaceBehavior`, `EWeaponClass`, `ECaliber`, `CoverStatus`, `LeanSetting`, `SAINSoundType`, `ELocation`, `EPathDistance`, `StyleState` e `AILimitSetting`.

## 9. Diferenças do fork multithread

| Arquivo | Mudança no fork | Origem | Veredito |
|---|---|---|---|
| `JsonUtility.cs` | Registra o erro de JSON em vez de engolir; checa nulo | `AUD-06-03`, `AUD-24-02` | ✅ ajuda a achar preset corrompido |
| `SAINEnum.cs` | `FriendlyFireStatus.ObstructedBlock` | parte do bloqueio por obstáculo (S04, S10 §4.1) | ➖ |

Os outros 57 arquivos são iguais. O fork **não** mexe em:
- o fim dos erros de propósito;
- o corpo a corpo vanilla quebrado;
- os chefes sem regeneração;
- o "na malha" mal calculado;
- os vetores nativos sem uso;
- a personalidade por apelido.

## 10. Respostas às perguntas do S13

1. **Que patches gerais mudam o jogo, e para quem.**
   - Para **todos os bots**: o fim dos erros de propósito, a escalada de jogador, a lanterna antes da troca, o perigo e o estouro de granada, as configurações globais do núcleo e, por defeito, o corpo a corpo vanilla.
   - Para **bot do SAIN**: conhecimento do inimigo, pânico, chefes sem regeneração, pedidos e grupo vanilla em combate.
   - Para **todos os jogadores**: o som de puxar pino, comer e se curar.
2. **Custos e vazamentos.**
   - Vetores nativos por par de jogadores sem uso (N²).
   - `SamplePosition` por bot por frame.
   - Dado de jogador duplicado sem descarte (raro).

## 11. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| S13-C1 | Dificuldade mexida no jogo inteiro (erros de propósito, tiro na cabeça, núcleo) sem opção. | Cada mudança global vira **opção** com padrão documentado, e só nos bots do Cortex quando possível. |
| S13-C2 | Patch que pula o original para todos por um `return` fora do lugar. | Revisão: todo prefixo com "pula" precisa testar "é meu bot?" no mesmo ramo (AP do repositório). |
| S13-C3 | Posição na malha mal calculada. | Usar o ponto **achado** (`hit.position`) como posição na malha e medir a distância real; tratar "fora da malha" com destravamento (S8-C2). |
| S13-C4 | Dados por par de jogadores alocados e sem uso. | Dados por par só sob demanda e por proximidade (raio de interesse). |
| S13-C5 | Bloqueio dos pedidos entre bots. | O Cortex tem a coordenação própria (S9-C2, S11-C3); manter o bloqueio, mas expor um caminho de pedido para outros mods. |

## Checklist de cobertura (S13)

| Arquivo | Tipos | Seção |
|---|---|---|
| `SAIN/Patches/GenericPatches.cs` | 24 patches e `Helpers` | §2 |
| `SAIN/Patches/FixPatches.cs`, `Patches/Fixes/*`, `Patches/Event/*`, `Patches/UI/*` | 14 patches | §3 |
| `SAIN/Classes/Player/*`, `SAIN/Extensions/PlayerDataExtensions.cs` | `OtherPlayersData`, `OtherPlayerData`, `OtherPlayerLoSData`, `BodyColliderLoSData`, `PersonActiveClass`, `PlayerComponentBase`, `SAINAIData`, `AIDataBase`, `PlayerDataExtensions` | §4 |
| `SAIN/Models/Preset/Personalities/*` | `PersonalityDictionary`, `NicknamesModel`, `EPersonality` | §5 |
| `SAIN/Helpers/HelpersGClass.cs` | `HelpersGClass`, `TemporaryStatModifiers`, `CoreOverrides`, `EFTCoreSettings`, `EFTBotSettings` | §6 |
| `SAIN/Helpers/*` (resto), `SAIN/Extensions/BotExtensions.cs`, `SAIN/Logger.cs` | utilitários, eventos, registro, JSON, depuração | §7 |
| `SAIN/Models/*` (resto), `SAIN/SAINEnum.cs` | modelos, estruturas e enums | §8 |
