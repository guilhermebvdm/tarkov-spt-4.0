# Inventário — SAIN 4.4.3 — S05

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SAIN/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **19** · Linhas: **2400**
- Tipos: **36**
- Ocorrências de patch (atributos + alvos): **38**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs` | 150 | EnemyHearin| S05 | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs` | 142 | BotSound, SoundInfoData, SoundDispersionData, SoundRangeData, SoundRangeModifiers, SoundResultsData, BulletDat| S05 | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs` | 301 | HearingAnalysisClas| S05 | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs` | 223 | HearingDispersionClas| S05 | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs` | 411 | HearingInputClas| S05 | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs` | 120 | SAINHearingSensorClas| S05 | S05 §doc |
| `SAIN/Classes/BotManager/BotHearingClass.cs` | 145 | BotHearingClas| S05 | S05 §doc |
| `SAIN/Classes/Player/AISoundData.cs` | 59 | AISoundDat| S05 | S05 §doc |
| `SAIN/Classes/Player/PlayerAISoundPlayer.cs` | 30 | PlayerAISoundPlaye| S05 | S05 §doc |
| `SAIN/Classes/Player/PlayerSoundController.cs` | 253 | PlayerSoundControlle| S05 | S05 §doc |
| `SAIN/Classes/Player/SoundEvent.cs` | 42 | | S05 | S05 §doc |
| `SAIN/Helpers/SAINSoundTypeHandler.cs` | 52 | SAINSoundTypeHandle| S05 | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs` | 176 | TreeSoundPatch, DoorSoundPatch, DoorBreachSoundPatch, DryShotPatch, PlaySwitchHeadlightSoundPatch, LootingSoundPatch, AimSoundPatc| S05 | S05 §doc |
| `SAIN/Patches/BotHearing/BulletImpactPatch.cs` | 27 | BulletImpactPatc| S05 | S05 §doc |
| `SAIN/Patches/BotHearing/HearingSensorPatch.cs` | 26 | HearingSensorPatc| S05 | S05 §doc |
| `SAIN/Patches/BotHearing/OnMakingShotPatch.cs` | 29 | OnMakingShotPatc| S05 | S05 §doc |
| `SAIN/Patches/BotHearing/RegisterShotPatch.cs` | 25 | RegisterShotPatc| S05 | S05 §doc |
| `SAIN/Patches/BotHearing/SoundClipNameCheckerPatch.cs` | 29 | SoundClipNameCheckerPatc| S05 | S05 §doc |
| `SAIN/Patches/HearingPatches.cs` | 160 | GrenadeCollisionPatch, GrenadeCollisionPatch2, TryPlayShootSoundPatch, OnWeaponModifiedPatch, SoundClipNameCheckerPatch2, TogglableSetPatch, SpawnInHandsSoundPatc| S05 | S05 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:10` | class | `EnemyHearing` | public | EnemyBase(enemyData, enemyData.Enemy.Bot) | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:8` | class | `BotSound` | public |  | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:31` | struct | `SoundInfoData` | public |  | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:42` | class | `SoundDispersionData` | public |  | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:66` | class | `SoundRangeData` | public |  | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:80` | class | `SoundRangeModifiers` | public |  | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:106` | class | `SoundResultsData` | public |  | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:126` | class | `BulletData` | public |  | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:10` | class | `HearingAnalysisClass` | public | BotSubClass<SAINHearingSensorClass>(hearing), IBotClass | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:12` | class | `HearingDispersionClass` | public | BotSubClass<SAINHearingSensorClass>(hearing), IBotClass | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:13` | class | `HearingInputClass` | public | BotSubClass<SAINHearingSensorClass>, IBotClass | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:10` | class | `SAINHearingSensorClass` | public | BotComponentClassBase | S05 §doc |
| `SAIN/Classes/BotManager/BotHearingClass.cs:9` | class | `BotHearingClass` | public | BotManagerBase | S05 §doc |
| `SAIN/Classes/Player/AISoundData.cs:7` | struct | `AISoundData` | public |  | S05 §doc |
| `SAIN/Classes/Player/PlayerAISoundPlayer.cs:5` | class | `PlayerAISoundPlayer` | public | AIDataBase | S05 §doc |
| `SAIN/Classes/Player/PlayerSoundController.cs:12` | class | `PlayerSoundController` | public sealed | PlayerComponentBase(player) | S05 §doc |
| `SAIN/Helpers/SAINSoundTypeHandler.cs:6` | class | `SAINSoundTypeHandler` | public |  | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:15` | class | `TreeSoundPatch` | public | ModulePatch | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:43` | class | `DoorSoundPatch` | public | ModulePatch | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:69` | class | `DoorBreachSoundPatch` | public | ModulePatch | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:84` | class | `DryShotPatch` | public | ModulePatch | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:105` | class | `PlaySwitchHeadlightSoundPatch` | public | ModulePatch | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:131` | class | `LootingSoundPatch` | public | ModulePatch | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:157` | class | `AimSoundPatch` | public | ModulePatch | S05 §doc |
| `SAIN/Patches/BotHearing/BulletImpactPatch.cs:12` | class | `BulletImpactPatch` | public | ModulePatch | S05 §doc |
| `SAIN/Patches/BotHearing/HearingSensorPatch.cs:10` | class | `HearingSensorPatch` | public | ModulePatch | S05 §doc |
| `SAIN/Patches/BotHearing/OnMakingShotPatch.cs:14` | class | `OnMakingShotPatch` | public | ModulePatch | S05 §doc |
| `SAIN/Patches/BotHearing/RegisterShotPatch.cs:13` | class | `RegisterShotPatch` | public | ModulePatch | S05 §doc |
| `SAIN/Patches/BotHearing/SoundClipNameCheckerPatch.cs:13` | class | `SoundClipNameCheckerPatch` | public | ModulePatch | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:16` | class | `GrenadeCollisionPatch` | public | ModulePatch | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:35` | class | `GrenadeCollisionPatch2` | public | ModulePatch | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:49` | class | `TryPlayShootSoundPatch` | public | ModulePatch | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:64` | class | `OnWeaponModifiedPatch` | public | ModulePatch | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:81` | class | `SoundClipNameCheckerPatch2` | public | ModulePatch | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:110` | class | `TogglableSetPatch` | public | ModulePatch | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:145` | class | `SpawnInHandsSoundPatch` | public | ModulePatch | S05 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:19` | `TreeSoundPatch` | alvo | `AccessTools.Method(typeof(TreeInteractive), nameof(TreeInteractive.method_0))` | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:22` | `TreeSoundPatch` | atributo | `[PatchPostfix]` | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:47` | `DoorSoundPatch` | alvo | `AccessTools.Method(typeof(Door), nameof(Door.Interact), [typeof(InteractionResult)])` | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:50` | `DoorSoundPatch` | atributo | `[PatchPrefix]` | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:73` | `DoorBreachSoundPatch` | alvo | `AccessTools.Method(typeof(MovementContext), nameof(MovementContext.PlayBreachSound))` | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:76` | `DoorBreachSoundPatch` | atributo | `[PatchPrefix]` | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:88` | `DryShotPatch` | alvo | `AccessTools.Method(typeof(Player.FirearmController), nameof(Player.FirearmController.DryShot))` | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:91` | `DryShotPatch` | atributo | `[PatchPrefix]` | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:112` | `PlaySwitchHeadlightSoundPatch` | alvo | `AccessTools.Method(typeof(Player.FirearmController), nameof(Player.FirearmController.SetLightsState))` | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:115` | `PlaySwitchHeadlightSoundPatch` | atributo | `[PatchPostfix]` | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:135` | `LootingSoundPatch` | alvo | `AccessTools.Method(typeof(LootableContainer), nameof(LootableContainer.Interact), [typeof(InteractionResult)])` | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:138` | `LootingSoundPatch` | atributo | `[PatchPostfix]` | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:161` | `AimSoundPatch` | alvo | `AccessTools.Method(typeof(Player.FirearmController), nameof(Player.FirearmController.method_60))` | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:164` | `AimSoundPatch` | atributo | `[PatchPrefix]` | S05 §doc |
| `SAIN/Patches/BotHearing/BulletImpactPatch.cs:16` | `BulletImpactPatch` | alvo | `AccessTools.Method(typeof(EffectsCommutator), nameof(EffectsCommutator.PlayHitEffect))` | S05 §doc |
| `SAIN/Patches/BotHearing/BulletImpactPatch.cs:19` | `BulletImpactPatch` | atributo | `[PatchPostfix]` | S05 §doc |
| `SAIN/Patches/BotHearing/HearingSensorPatch.cs:14` | `HearingSensorPatch` | alvo | `AccessTools.Method(typeof(BotHearingSensor), nameof(BotHearingSensor.Init))` | S05 §doc |
| `SAIN/Patches/BotHearing/HearingSensorPatch.cs:17` | `HearingSensorPatch` | atributo | `[PatchPrefix]` | S05 §doc |
| `SAIN/Patches/BotHearing/OnMakingShotPatch.cs:18` | `OnMakingShotPatch` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.OnMakingShot))` | S05 §doc |
| `SAIN/Patches/BotHearing/OnMakingShotPatch.cs:21` | `OnMakingShotPatch` | atributo | `[PatchPrefix]` | S05 §doc |
| `SAIN/Patches/BotHearing/RegisterShotPatch.cs:17` | `RegisterShotPatch` | alvo | `AccessTools.Method(typeof(Player.FirearmController), nameof(Player.FirearmController.RegisterShot))` | S05 §doc |
| `SAIN/Patches/BotHearing/RegisterShotPatch.cs:20` | `RegisterShotPatch` | atributo | `[PatchPrefix]` | S05 §doc |
| `SAIN/Patches/BotHearing/SoundClipNameCheckerPatch.cs:17` | `SoundClipNameCheckerPatch` | alvo | `AccessTools.Method(typeof(BaseSoundPlayer), nameof(BaseSoundPlayer.SoundEventHandler))` | S05 §doc |
| `SAIN/Patches/BotHearing/SoundClipNameCheckerPatch.cs:20` | `SoundClipNameCheckerPatch` | atributo | `[PatchPrefix]` | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:20` | `GrenadeCollisionPatch` | alvo | `AccessTools.Method(typeof(Grenade), nameof(Grenade.OnCollisionHandler))` | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:23` | `GrenadeCollisionPatch` | atributo | `[PatchPostfix]` | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:39` | `GrenadeCollisionPatch2` | alvo | `AccessTools.Method(typeof(Throwable), nameof(Throwable.OnCollisionHandler))` | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:42` | `GrenadeCollisionPatch2` | atributo | `[PatchPostfix]` | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:53` | `TryPlayShootSoundPatch` | alvo | `AccessTools.Method(typeof(PlayerAIDataClass), nameof(PlayerAIDataClass.TryPlayShootSound))` | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:56` | `TryPlayShootSoundPatch` | atributo | `[PatchPrefix]` | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:68` | `OnWeaponModifiedPatch` | alvo | `AccessTools.Method(typeof(Player.FirearmController), nameof(Player.FirearmController.WeaponModified))` | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:71` | `OnWeaponModifiedPatch` | atributo | `[PatchPrefix]` | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:85` | `SoundClipNameCheckerPatch2` | alvo | `AccessTools.Method(typeof(BaseSoundPlayer), nameof(BaseSoundPlayer.SoundAtPointEventHandler))` | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:88` | `SoundClipNameCheckerPatch2` | atributo | `[PatchPrefix]` | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:118` | `TogglableSetPatch` | alvo | `AccessTools.Method(typeof(TogglableComponent), nameof(TogglableComponent.Set))` | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:121` | `TogglableSetPatch` | atributo | `[PatchPrefix]` | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:149` | `SpawnInHandsSoundPatch` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.SpawnInHands))` | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:152` | `SpawnInHandsSoundPatch` | atributo | `[PatchPostfix]` | S05 §doc |

## 4. Chamadas BigBrain

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|

## 5. Configuração (`.Bind`)

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|

## 6. Atributos BepInEx

| Arquivo:linha | Atributo | Coberto em |
|---|---|---|

## 7. Membros

| Arquivo:linha | Tipo | Espécie | Nome | Modificadores | Coberto em |
|---|---|---|---|---|---|
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:12` | `EnemyHearing` | propriedade | `Heard` | public | S05 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:13` | `EnemyHearing` | propriedade | `EnemyHeardFromPeace` | public | S05 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:19` | `EnemyHearing` | propriedade | `LastSoundHeard` | public | S05 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:20` | `EnemyHearing` | propriedade | `LastHeardPosition` | public | S05 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:22` | `EnemyHearing` | campo | `REPORT_HEARD_FREQUENCY` | private const | S05 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:24` | `EnemyHearing` | método | `Init` | public override | S05 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:30` | `EnemyHearing` | método | `TickEnemy` | public | S05 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:38` | `EnemyHearing` | método | `resetHeardFromPeace` | private | S05 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:43` | `EnemyHearing` | método | `Dispose` | public override | S05 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:49` | `EnemyHearing` | método | `OnEnemyKnownChanged` | protected override | S05 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:61` | `EnemyHearing` | método | `SetHeard` | public | S05 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:98` | `EnemyHearing` | método | `updateEnemyAction` | private | S05 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:137` | `EnemyHearing` | método | `UpdateHeardPosition` | public | S05 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:148` | `EnemyHearing` | campo | `_nextReportHeardTime` | private | S05 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:149` | `EnemyHearing` | campo | `_timeLastHeard` | private | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:10` | `BotSound` | construtor | `BotSound` |  | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:21` | `BotSound` | propriedade | `Enemy` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:22` | `BotSound` | propriedade | `Distance` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:24` | `BotSound` | campo | `Info` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:25` | `BotSound` | campo | `Results` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:26` | `BotSound` | campo | `Range` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:27` | `BotSound` | campo | `Dispersion` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:28` | `BotSound` | campo | `BulletData` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:33` | `SoundInfoData` | campo | `SourcePlayer` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:34` | `SoundInfoData` | campo | `IsAI` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:35` | `SoundInfoData` | campo | `Position` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:36` | `SoundInfoData` | campo | `SoundType` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:37` | `SoundInfoData` | campo | `IsGunShot` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:38` | `SoundInfoData` | campo | `Power` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:39` | `SoundInfoData` | campo | `Volume` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:44` | `SoundDispersionData` | construtor | `SoundDispersionData` |  | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:55` | `SoundDispersionData` | campo | `Dispersion` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:56` | `SoundDispersionData` | campo | `EstimatedPosition` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:59` | `SoundDispersionData` | campo | `DistanceDispersion` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:60` | `SoundDispersionData` | campo | `AngleDispersionX` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:61` | `SoundDispersionData` | campo | `AngleDispersionY` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:62` | `SoundDispersionData` | campo | `DispersionModifier` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:63` | `SoundDispersionData` | campo | `DispersionType` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:68` | `SoundRangeData` | construtor | `SoundRangeData` |  | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:75` | `SoundRangeData` | campo | `FinalRange` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:76` | `SoundRangeData` | campo | `BaseRange` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:77` | `SoundRangeData` | campo | `Modifiers` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:87` | `SoundRangeModifiers` | construtor | `SoundRangeModifiers` |  | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:95` | `SoundRangeModifiers` | método | `CalcFinalModifier` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:100` | `SoundRangeModifiers` | campo | `FinalModifier` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:101` | `SoundRangeModifiers` | campo | `EnvironmentModifier` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:102` | `SoundRangeModifiers` | campo | `ConditionModifier` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:103` | `SoundRangeModifiers` | campo | `OcclusionModifier` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:108` | `SoundResultsData` | construtor | `SoundResultsData` |  | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:118` | `SoundResultsData` | campo | `Heard` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:119` | `SoundResultsData` | campo | `VisibleSource` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:120` | `SoundResultsData` | campo | `LimitedByAI` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:121` | `SoundResultsData` | campo | `SoundFarFromPlayer` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:122` | `SoundResultsData` | campo | `ChanceToHear` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:123` | `SoundResultsData` | campo | `EstimatedPosition` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:128` | `BulletData` | construtor | `BulletData` |  | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:137` | `BulletData` | campo | `BulletFelt` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:138` | `BulletData` | campo | `BulletFiredAtMe` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:139` | `BulletData` | campo | `ProjectionPoint` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:140` | `BulletData` | campo | `ProjectionPointDistance` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:141` | `BulletData` | campo | `Suppressed` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:12` | `HearingAnalysisClass` | método | `CheckIfSoundHeard` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:53` | `HearingAnalysisClass` | método | `CalcBunkerVolumeReduction` | private | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:75` | `HearingAnalysisClass` | método | `DoIDetectFootsteps` | private | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:137` | `HearingAnalysisClass` | método | `CalcOcclusionMod` | private static | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:166` | `HearingAnalysisClass` | método | `CalcEnvironmentMod` | private | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:179` | `HearingAnalysisClass` | método | `ShallLimitAI` | private | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:229` | `HearingAnalysisClass` | método | `GetMaxRange` | private static | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:247` | `HearingAnalysisClass` | método | `CalcConditionMod` | private | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:283` | `HearingAnalysisClass` | método | `updateSettings` | private | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:297` | `HearingAnalysisClass` | campo | `_lastCalcFrame` | private static | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:298` | `HearingAnalysisClass` | campo | `_farDistance` | private static | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:299` | `HearingAnalysisClass` | campo | `_veryFarDistance` | private static | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:300` | `HearingAnalysisClass` | campo | `_narniaDistance` | private static | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:14` | `HearingDispersionClass` | campo | `MIN_DISTANCE_LAST_KNOWN_NO_RANDOMIZATION` | private const | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:15` | `HearingDispersionClass` | campo | `MAX_DISTANCE_LASTKNOWN_REDUCE_RANDOM` | private const | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:16` | `HearingDispersionClass` | campo | `MIN_COEF_LASTKNOWN_REDUCE_RANDOM` | private const | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:18` | `HearingDispersionClass` | método | `CalcRandomizedPosition` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:76` | `HearingDispersionClass` | método | `GetRandomReachablePointInBoxAroundPlayer` | public static | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:126` | `HearingDispersionClass` | método | `GetRandomReachablePointAroundPlayer` | public static | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:174` | `HearingDispersionClass` | campo | `_randomPath` | private static | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:176` | `HearingDispersionClass` | método | `RandomPointInBox` | public static | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:187` | `HearingDispersionClass` | campo | `_preAlocPathList` | private static readonly | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:189` | `HearingDispersionClass` | método | `getBaseDispersion` | private | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:200` | `HearingDispersionClass` | método | `getDispersionModifier` | private | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:216` | `HearingDispersionClass` | método | `getRandomizedDirection` | private static | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:15` | `HearingInputClass` | campo | `BOT_DEAF_TIME_INTERVAL` | private const | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:16` | `HearingInputClass` | campo | `DeafenCoef_Gunfire` | private const | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:17` | `HearingInputClass` | campo | `DeafenCoef_Suppressed` | private const | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:18` | `HearingInputClass` | campo | `DeafenCoef_Convo` | private const | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:19` | `HearingInputClass` | campo | `DeafenCoef_Generic` | private const | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:21` | `HearingInputClass` | campo | `IMPACT_HEAR_FREQUENCY` | private const | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:22` | `HearingInputClass` | campo | `IMPACT_HEAR_FREQUENCY_FAR` | private const | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:23` | `HearingInputClass` | campo | `IMPACT_MAX_HEAR_DISTANCE` | private const | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:24` | `HearingInputClass` | campo | `IMPACT_DISPERSION` | private const | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:26` | `HearingInputClass` | campo | `IgnoreUnderFire` | private | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:27` | `HearingInputClass` | campo | `IgnoreHearing` | private | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:45` | `HearingInputClass` | construtor | `HearingInputClass` |  | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:48` | `HearingInputClass` | método | `Init` | public override | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:56` | `HearingInputClass` | método | `OnBulletFlyBy` | protected | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:70` | `HearingInputClass` | método | `ManualUpdate` | public override | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:76` | `HearingInputClass` | campo | `OnFriendlySoundHeard` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:78` | `HearingInputClass` | campo | `SoundDataToReactTo` | public readonly | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:79` | `HearingInputClass` | campo | `AISoundCachedEvents` | public readonly | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:80` | `HearingInputClass` | campo | `AISoundCachedEvents_Conversations` | public readonly | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:81` | `HearingInputClass` | campo | `AISoundCachedEvents_Gunshots` | public readonly | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:82` | `HearingInputClass` | campo | `AISoundCachedEvents_Gunshots_Suppressed` | public readonly | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:84` | `HearingInputClass` | método | `IsIgnoringSounds` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:101` | `HearingInputClass` | método | `CheckAddSoundToCache` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:136` | `HearingInputClass` | método | `ProcessAISoundCache` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:196` | `HearingInputClass` | método | `TryReactToSound` | private | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:208` | `HearingInputClass` | campo | `_BotDeafedTime` | private | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:210` | `HearingInputClass` | método | `ProcessSounds` | private static | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:236` | `HearingInputClass` | método | `ProcessGunshots` | private static | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:268` | `HearingInputClass` | método | `checkResetHearing` | private | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:293` | `HearingInputClass` | método | `Dispose` | public override | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:301` | `HearingInputClass` | método | `bulletImpacted` | private | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:359` | `HearingInputClass` | método | `soundListenerStarted` | private | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:376` | `HearingInputClass` | campo | `_hearingStarted` | private | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:378` | `HearingInputClass` | método | `SetIgnoreHearingExternal` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:409` | `HearingInputClass` | campo | `_nextHearImpactTime` | private | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:410` | `HearingInputClass` | campo | `_ignoreUntilTime` | private | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:12` | `SAINHearingSensorClass` | campo | `OnEnemySoundHeard` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:14` | `SAINHearingSensorClass` | propriedade | `SoundInput` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:15` | `SAINHearingSensorClass` | propriedade | `Analysis` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:16` | `SAINHearingSensorClass` | propriedade | `Dispersion` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:18` | `SAINHearingSensorClass` | construtor | `SAINHearingSensorClass` |  | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:27` | `SAINHearingSensorClass` | método | `Init` | public override | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:35` | `SAINHearingSensorClass` | método | `ManualUpdate` | public override | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:43` | `SAINHearingSensorClass` | método | `Dispose` | public override | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:51` | `SAINHearingSensorClass` | método | `ReactToBulletFlyBy` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:64` | `SAINHearingSensorClass` | método | `ReactToHeardSound` | public | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:80` | `SAINHearingSensorClass` | método | `ShallChaseGunshot` | private | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:94` | `SAINHearingSensorClass` | método | `ReactToBulletFlyBy` | private | S05 §doc |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:109` | `SAINHearingSensorClass` | método | `CheckCalcGoal` | private | S05 §doc |
| `SAIN/Classes/BotManager/BotHearingClass.cs:11` | `BotHearingClass` | campo | `PlayerTalk` | public | S05 §doc |
| `SAIN/Classes/BotManager/BotHearingClass.cs:13` | `BotHearingClass` | campo | `AISoundPlayed` | public | S05 §doc |
| `SAIN/Classes/BotManager/BotHearingClass.cs:15` | `BotHearingClass` | campo | `BulletImpact` | public | S05 §doc |
| `SAIN/Classes/BotManager/BotHearingClass.cs:17` | `BotHearingClass` | construtor | `BotHearingClass` |  | S05 §doc |
| `SAIN/Classes/BotManager/BotHearingClass.cs:20` | `BotHearingClass` | método | `BulletImpacted` | public | S05 §doc |
| `SAIN/Classes/BotManager/BotHearingClass.cs:27` | `BotHearingClass` | método | `PlayerTalked` | public | S05 §doc |
| `SAIN/Classes/BotManager/BotHearingClass.cs:52` | `BotHearingClass` | método | `PlayAISound` | public | S05 §doc |
| `SAIN/Classes/BotManager/BotHearingClass.cs:58` | `BotHearingClass` | método | `PlayAISound` | public | S05 §doc |
| `SAIN/Classes/BotManager/BotHearingClass.cs:64` | `BotHearingClass` | método | `PlayAISound` | public | S05 §doc |
| `SAIN/Classes/BotManager/BotHearingClass.cs:104` | `BotHearingClass` | método | `WaitDelayThenPlayDefaultBotEvent` | private | S05 §doc |
| `SAIN/Classes/BotManager/BotHearingClass.cs:120` | `BotHearingClass` | método | `playBotEvent` | private | S05 §doc |
| `SAIN/Classes/BotManager/BotHearingClass.cs:126` | `BotHearingClass` | método | `getBaseSoundType` | private | S05 §doc |
| `SAIN/Classes/Player/AISoundData.cs:9` | `AISoundData` | campo | `Reported` | public | S05 §doc |
| `SAIN/Classes/Player/AISoundData.cs:10` | `AISoundData` | campo | `Sound` | public readonly | S05 §doc |
| `SAIN/Classes/Player/AISoundData.cs:11` | `AISoundData` | campo | `Bot` | public readonly | S05 §doc |
| `SAIN/Classes/Player/AISoundData.cs:12` | `AISoundData` | campo | `Enemy` | public readonly | S05 §doc |
| `SAIN/Classes/Player/AISoundData.cs:13` | `AISoundData` | campo | `PlayerDistance` | public readonly | S05 §doc |
| `SAIN/Classes/Player/AISoundData.cs:14` | `AISoundData` | campo | `SoundTravelTime` | public readonly | S05 §doc |
| `SAIN/Classes/Player/AISoundData.cs:55` | `AISoundData` | método | `CanReport` | public readonly | S05 §doc |
| `SAIN/Classes/Player/PlayerAISoundPlayer.cs:7` | `PlayerAISoundPlayer` | propriedade | `SoundMakerStarted` | public | S05 §doc |
| `SAIN/Classes/Player/PlayerAISoundPlayer.cs:9` | `PlayerAISoundPlayer` | construtor | `PlayerAISoundPlayer` |  | S05 §doc |
| `SAIN/Classes/Player/PlayerAISoundPlayer.cs:16` | `PlayerAISoundPlayer` | campo | `_startPlaySoundsTime` | private | S05 §doc |
| `SAIN/Classes/Player/PlayerAISoundPlayer.cs:18` | `PlayerAISoundPlayer` | método | `ShallPlayAISound` | public | S05 §doc |
| `SAIN/Classes/Player/PlayerSoundController.cs:14` | `PlayerSoundController` | campo | `RunSurfaceRange` | private const | S05 §doc |
| `SAIN/Classes/Player/PlayerSoundController.cs:15` | `PlayerSoundController` | campo | `SprintSurfaceRange` | private const | S05 §doc |
| `SAIN/Classes/Player/PlayerSoundController.cs:17` | `PlayerSoundController` | campo | `_runCoroutine` | private | S05 §doc |
| `SAIN/Classes/Player/PlayerSoundController.cs:18` | `PlayerSoundController` | campo | `_sprintCoroutine` | private | S05 §doc |
| `SAIN/Classes/Player/PlayerSoundController.cs:20` | `PlayerSoundController` | campo | `_lastStepTime` | private | S05 §doc |
| `SAIN/Classes/Player/PlayerSoundController.cs:21` | `PlayerSoundController` | campo | `_playedAtLeastOneStep` | private | S05 §doc |
| `SAIN/Classes/Player/PlayerSoundController.cs:22` | `PlayerSoundController` | campo | `_lastAnimatorSign` | private | S05 §doc |
| `SAIN/Classes/Player/PlayerSoundController.cs:24` | `PlayerSoundController` | método | `HandleMovementState` | public | S05 §doc |
| `SAIN/Classes/Player/PlayerSoundController.cs:166` | `PlayerSoundController` | método | `CalculateStepVolume` | private | S05 §doc |
| `SAIN/Classes/Player/PlayerSoundController.cs:179` | `PlayerSoundController` | método | `StartRunCoroutine` | private | S05 §doc |
| `SAIN/Classes/Player/PlayerSoundController.cs:209` | `PlayerSoundController` | método | `StartSprintCoroutine` | private | S05 §doc |
| `SAIN/Classes/Player/PlayerSoundController.cs:239` | `PlayerSoundController` | método | `Dispose` | public override | S05 §doc |
| `SAIN/Classes/Player/SoundEvent.cs:7` | `None` | método | `SoundEvent` | public readonly | S05 §doc |
| `SAIN/Classes/Player/SoundEvent.cs:18` | `None` | campo | `SoundType` | public readonly | S05 §doc |
| `SAIN/Classes/Player/SoundEvent.cs:19` | `None` | campo | `Phrase` | public readonly | S05 §doc |
| `SAIN/Classes/Player/SoundEvent.cs:20` | `None` | campo | `TagStatus` | public readonly | S05 §doc |
| `SAIN/Classes/Player/SoundEvent.cs:21` | `None` | campo | `Position` | public readonly | S05 §doc |
| `SAIN/Classes/Player/SoundEvent.cs:22` | `None` | campo | `SoundSpeed` | public readonly | S05 §doc |
| `SAIN/Classes/Player/SoundEvent.cs:23` | `None` | campo | `Range` | public readonly | S05 §doc |
| `SAIN/Classes/Player/SoundEvent.cs:24` | `None` | campo | `Volume` | public readonly | S05 §doc |
| `SAIN/Classes/Player/SoundEvent.cs:25` | `None` | campo | `BaseRangeWithVolume` | public readonly | S05 §doc |
| `SAIN/Classes/Player/SoundEvent.cs:26` | `None` | campo | `PlayerComponent` | public readonly | S05 §doc |
| `SAIN/Classes/Player/SoundEvent.cs:27` | `None` | campo | `TimeCreated` | public readonly | S05 §doc |
| `SAIN/Classes/Player/SoundEvent.cs:28` | `None` | campo | `IsGunShot` | public readonly | S05 §doc |
| `SAIN/Classes/Player/SoundEvent.cs:29` | `None` | campo | `ProfileId` | public readonly | S05 §doc |
| `SAIN/Classes/Player/SoundEvent.cs:30` | `None` | campo | `IsAI` | public readonly | S05 §doc |
| `SAIN/Classes/Player/SoundEvent.cs:31` | `None` | campo | `EnvironmentId` | public readonly | S05 §doc |
| `SAIN/Classes/Player/SoundEvent.cs:33` | `None` | método | `IsValid` | public readonly | S05 §doc |
| `SAIN/Classes/Player/SoundEvent.cs:38` | `None` | método | `GetPlayer` | public readonly | S05 §doc |
| `SAIN/Helpers/SAINSoundTypeHandler.cs:8` | `SAINSoundTypeHandler` | método | `AISoundFileChecker` | public static | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:17` | `TreeSoundPatch` | método | `GetTargetMethod` | protected override | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:23` | `TreeSoundPatch` | método | `Patch` | public static | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:45` | `DoorSoundPatch` | método | `GetTargetMethod` | protected override | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:51` | `DoorSoundPatch` | método | `PatchPrefix` | public static | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:71` | `DoorBreachSoundPatch` | método | `GetTargetMethod` | protected override | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:77` | `DoorBreachSoundPatch` | método | `PatchPrefix` | public static | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:86` | `DryShotPatch` | método | `GetTargetMethod` | protected override | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:92` | `DryShotPatch` | método | `PatchPrefix` | public static | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:108` | `PlaySwitchHeadlightSoundPatch` | campo | `_speechLocalPosition` | private static | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:110` | `PlaySwitchHeadlightSoundPatch` | método | `GetTargetMethod` | protected override | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:116` | `PlaySwitchHeadlightSoundPatch` | método | `PatchPostfix` | public static | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:133` | `LootingSoundPatch` | método | `GetTargetMethod` | protected override | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:139` | `LootingSoundPatch` | método | `PatchPostfix` | public static | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:159` | `AimSoundPatch` | método | `GetTargetMethod` | protected override | S05 §doc |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:165` | `AimSoundPatch` | método | `PatchPrefix` | public static | S05 §doc |
| `SAIN/Patches/BotHearing/BulletImpactPatch.cs:14` | `BulletImpactPatch` | método | `GetTargetMethod` | protected override | S05 §doc |
| `SAIN/Patches/BotHearing/BulletImpactPatch.cs:20` | `BulletImpactPatch` | método | `PatchPostfix` | public static | S05 §doc |
| `SAIN/Patches/BotHearing/HearingSensorPatch.cs:12` | `HearingSensorPatch` | método | `GetTargetMethod` | protected override | S05 §doc |
| `SAIN/Patches/BotHearing/HearingSensorPatch.cs:18` | `HearingSensorPatch` | método | `PatchPrefix` | public static | S05 §doc |
| `SAIN/Patches/BotHearing/OnMakingShotPatch.cs:16` | `OnMakingShotPatch` | método | `GetTargetMethod` | protected override | S05 §doc |
| `SAIN/Patches/BotHearing/OnMakingShotPatch.cs:22` | `OnMakingShotPatch` | método | `PatchPrefix` | public static | S05 §doc |
| `SAIN/Patches/BotHearing/RegisterShotPatch.cs:15` | `RegisterShotPatch` | método | `GetTargetMethod` | protected override | S05 §doc |
| `SAIN/Patches/BotHearing/RegisterShotPatch.cs:21` | `RegisterShotPatch` | método | `PatchPrefix` | public static | S05 §doc |
| `SAIN/Patches/BotHearing/SoundClipNameCheckerPatch.cs:15` | `SoundClipNameCheckerPatch` | método | `GetTargetMethod` | protected override | S05 §doc |
| `SAIN/Patches/BotHearing/SoundClipNameCheckerPatch.cs:21` | `SoundClipNameCheckerPatch` | método | `PatchPrefix` | public static | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:18` | `GrenadeCollisionPatch` | método | `GetTargetMethod` | protected override | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:24` | `GrenadeCollisionPatch` | método | `Patch` | public static | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:31` | `GrenadeCollisionPatch` | campo | `_defaultRolloff` | private static | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:32` | `GrenadeCollisionPatch` | campo | `ROLLOFF_MULTI` | private const | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:37` | `GrenadeCollisionPatch2` | método | `GetTargetMethod` | protected override | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:43` | `GrenadeCollisionPatch2` | método | `Patch` | public static | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:51` | `TryPlayShootSoundPatch` | método | `GetTargetMethod` | protected override | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:57` | `TryPlayShootSoundPatch` | método | `PatchPrefix` | public static | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:66` | `OnWeaponModifiedPatch` | método | `GetTargetMethod` | protected override | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:72` | `OnWeaponModifiedPatch` | método | `PatchPrefix` | public static | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:83` | `SoundClipNameCheckerPatch2` | método | `GetTargetMethod` | protected override | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:89` | `SoundClipNameCheckerPatch2` | método | `PatchPrefix` | public static | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:104` | `SoundClipNameCheckerPatch2` | campo | `FUSE` | private const | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:112` | `TogglableSetPatch` | campo | `_speechLocalPosition` | private static readonly | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:116` | `TogglableSetPatch` | método | `GetTargetMethod` | protected override | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:122` | `TogglableSetPatch` | método | `PatchPrefix` | public static | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:133` | `TogglableSetPatch` | campo | `baseRange` | const | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:147` | `SpawnInHandsSoundPatch` | método | `GetTargetMethod` | protected override | S05 §doc |
| `SAIN/Patches/HearingPatches.cs:153` | `SpawnInHandsSoundPatch` | método | `PatchPostfix` | public static | S05 §doc |
