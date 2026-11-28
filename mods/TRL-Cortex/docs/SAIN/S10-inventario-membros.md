# Inventário — SAIN 4.4.3 — S10

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SAIN/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **22** · Linhas: **3976**
- Tipos: **35**
- Ocorrências de patch (atributos + alvos): **30**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs` | 200 | BotBusyHandsDetecto| S10 | S10 §doc |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs` | 137 | GrenadeTrackerClas| S10 | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimClass.cs` | 159 | AimClas| S10 | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs` | 210 | AimDownSightsController, EAimDownSightsStatu| S10 | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs` | 153 | BotLightControlle| S10 | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotMagazineWeapon.cs` | 101 | BotMagazineWeapo| S10 | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Firemode.cs` | 137 | Firemod| S10 | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Firerate.cs` | 75 | Firerat| S10 | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/BotGrenadeManager.cs` | 45 | BotGrenadeManage| S10 | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs` | 168 | GrenadeVelocityTracker, GrenadeReactionClas| S10 | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs` | 441 | GrenadeThrowDecide| S10 | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs` | 144 | ManualShootClas| S10 | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs` | 195 | Recoi| S10 | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs` | 532 | SAINBotSuppressClas| S10 | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs` | 358 | SAINShootDat| S10 | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SuppressionConfig.cs` | 23 | SuppressionConfi| S10 | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SuppressionHelpers.cs` | 39 | SuppressionHelper| S10 | S10 §doc |
| `SAIN/Components/GrenadeController.cs` | 214 | GrenadeControlle| S10 | S10 §doc |
| `SAIN/Helpers/ShootHelpers.cs` | 47 | Shoo| S10 | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs` | 439 | BotAimSteerPatch, HardAimDisablePatch1, HardAimDisablePatch2, PlayerHitReactionDisablePatch, HitAffectApplyPatch, DoHitAffectPatch, AimOffsetPatch, AimTimePatch, SmoothTurnPatch, BotSteeringPitchLimitPatc| S10 | S10 §doc |
| `SAIN/Patches/Shoot/GrenadePatches.cs` | 93 | SetGrenadePatch, ResetGrenadePatch, DisableGrenadesPatc| S10 | S10 §doc |
| `SAIN/Patches/Shoot/RateofFirePatch.cs` | 66 | BotShootPatc| S10 | S10 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:11` | class | `BotBusyHandsDetector` | public | BotComponentClassBase | S10 §doc |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:7` | class | `GrenadeTrackerClass` | public |  | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimClass.cs:10` | class | `AimClass` | public | BotComponentClassBase, IBotClass | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:9` | class | `AimDownSightsController` | public | BotComponentClassBase | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:196` | enum | `EAimDownSightsStatus` | public |  | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:8` | class | `BotLightController` | public | BotComponentClassBase | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotMagazineWeapon.cs:6` | class | `BotMagazineWeapon` | public |  | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Firemode.cs:13` | class | `Firemode` | public |  | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Firerate.cs:11` | class | `Firerate` | public |  | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/BotGrenadeManager.cs:6` | class | `BotGrenadeManager` | public | BotComponentClassBase | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:12` | class | `GrenadeVelocityTracker` | public | MonoBehaviour | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:68` | class | `GrenadeReactionClass` | public | BotSubClass<BotGrenadeManager>, IBotClass | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:9` | class | `GrenadeThrowDecider` | public | BotSubClass<BotGrenadeManager>, IBotDecisionClass | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:9` | class | `ManualShootClass` | public | BotComponentClassBase | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:11` | class | `Recoil` | public | BotBase(sain) | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:14` | class | `SAINBotSuppressClass` | public | BotComponentClassBase | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:10` | class | `SAINShootData` | public | BotComponentClassBase | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SuppressionConfig.cs:3` | class | `SuppressionConfig` | public |  | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SuppressionHelpers.cs:7` | class | `SuppressionHelpers` | public static |  | S10 §doc |
| `SAIN/Components/GrenadeController.cs:16` | class | `GrenadeController` | public | BotManagerBase(controller) | S10 §doc |
| `SAIN/Helpers/ShootHelpers.cs:6` | class | `Shoot` | public |  | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:22` | class | `BotAimSteerPatch` | internal | ModulePatch | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:45` | class | `HardAimDisablePatch1` | internal | ModulePatch | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:68` | class | `HardAimDisablePatch2` | internal | ModulePatch | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:99` | class | `PlayerHitReactionDisablePatch` | internal | ModulePatch | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:117` | class | `HitAffectApplyPatch` | internal | ModulePatch | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:140` | class | `DoHitAffectPatch` | internal | ModulePatch | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:162` | class | `AimOffsetPatch` | internal | ModulePatch | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:200` | class | `AimTimePatch` | public | ModulePatch | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:389` | class | `SmoothTurnPatch` | public | ModulePatch | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:427` | class | `BotSteeringPitchLimitPatch` | public | ModulePatch | S10 §doc |
| `SAIN/Patches/Shoot/GrenadePatches.cs:9` | class | `SetGrenadePatch` | public | ModulePatch | S10 §doc |
| `SAIN/Patches/Shoot/GrenadePatches.cs:32` | class | `ResetGrenadePatch` | public | ModulePatch | S10 §doc |
| `SAIN/Patches/Shoot/GrenadePatches.cs:50` | class | `DisableGrenadesPatch` | public | ModulePatch | S10 §doc |
| `SAIN/Patches/Shoot/RateofFirePatch.cs:12` | class | `BotShootPatch` | public | ModulePatch | S10 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:52` | `GrenadeVelocityTracker` | alvo | `AccessTools.Field(typeof(Throwable), "Rigidbody")` | S10 §doc |
| `SAIN/Components/GrenadeController.cs:210` | `GrenadeController` | alvo | `AccessTools.Field(typeof(Throwable), "Rigidbody")` | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:26` | `BotAimSteerPatch` | alvo | `AccessTools.Method(typeof(BotAimingClass), nameof(BotAimingClass.method_11))` | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:29` | `BotAimSteerPatch` | atributo | `[PatchPrefix]` | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:49` | `HardAimDisablePatch1` | alvo | `AccessTools.Method(typeof(BotAimingClass), nameof(BotAimingClass.LoseTarget))` | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:52` | `HardAimDisablePatch1` | atributo | `[PatchPrefix]` | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:72` | `HardAimDisablePatch2` | alvo | `AccessTools.PropertySetter(typeof(BotAimingClass), nameof(BotAimingClass.Status))` | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:75` | `HardAimDisablePatch2` | atributo | `[PatchPrefix]` | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:103` | `PlayerHitReactionDisablePatch` | alvo | `AccessTools.Method(typeof(HitReaction), nameof(HitReaction.Hit))` | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:106` | `PlayerHitReactionDisablePatch` | atributo | `[PatchPrefix]` | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:121` | `HitAffectApplyPatch` | alvo | `AccessTools.Method(typeof(BotHitAffectClass), nameof(BotHitAffectClass.Affect))` | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:124` | `HitAffectApplyPatch` | atributo | `[PatchPrefix]` | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:144` | `DoHitAffectPatch` | alvo | `AccessTools.Method(typeof(BotHitAffectClass), nameof(BotHitAffectClass.DoAffection))` | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:147` | `DoHitAffectPatch` | atributo | `[PatchPrefix]` | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:166` | `AimOffsetPatch` | alvo | `AccessTools.Method(typeof(BotAimingClass), nameof(BotAimingClass.method_13))` | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:169` | `AimOffsetPatch` | atributo | `[PatchPrefix]` | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:204` | `AimTimePatch` | alvo | `AccessTools.Method(typeof(BotAimingClass), nameof(BotAimingClass.method_7))` | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:207` | `AimTimePatch` | atributo | `[PatchPrefix]` | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:393` | `SmoothTurnPatch` | alvo | `AccessTools.Method(typeof(BotSteering), nameof(BotSteering.Steering))` | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:396` | `SmoothTurnPatch` | atributo | `[PatchPrefix]` | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:431` | `BotSteeringPitchLimitPatch` | alvo | `AccessTools.Method(typeof(BotSteering), nameof(BotSteering.SetYAngle))` | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:434` | `BotSteeringPitchLimitPatch` | atributo | `[PatchPrefix]` | S10 §doc |
| `SAIN/Patches/Shoot/GrenadePatches.cs:13` | `SetGrenadePatch` | alvo | `AccessTools.Method(typeof(BotGrenadeController), nameof(BotGrenadeController.method_3))` | S10 §doc |
| `SAIN/Patches/Shoot/GrenadePatches.cs:16` | `SetGrenadePatch` | atributo | `[PatchPostfix]` | S10 §doc |
| `SAIN/Patches/Shoot/GrenadePatches.cs:36` | `ResetGrenadePatch` | alvo | `AccessTools.Method(typeof(BotGrenadeController), nameof(BotGrenadeController.method_2))` | S10 §doc |
| `SAIN/Patches/Shoot/GrenadePatches.cs:39` | `ResetGrenadePatch` | atributo | `[PatchPostfix]` | S10 §doc |
| `SAIN/Patches/Shoot/GrenadePatches.cs:54` | `DisableGrenadesPatch` | alvo | `AccessTools.PropertyGetter(typeof(BotGrenadeController), nameof(BotGrenadeController.HaveGrenade))` | S10 §doc |
| `SAIN/Patches/Shoot/GrenadePatches.cs:57` | `DisableGrenadesPatch` | atributo | `[PatchPostfix]` | S10 §doc |
| `SAIN/Patches/Shoot/RateofFirePatch.cs:16` | `BotShootPatch` | alvo | `AccessTools.Method(typeof(ShootData), nameof(ShootData.Shoot))` | S10 §doc |
| `SAIN/Patches/Shoot/RateofFirePatch.cs:19` | `BotShootPatch` | atributo | `[PatchPrefix]` | S10 §doc |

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
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:13` | `BotBusyHandsDetector` | campo | `CHECK_FREQ` | private const | S10 §doc |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:14` | `BotBusyHandsDetector` | campo | `TIME_TO_RESET_GENERIC` | private const | S10 §doc |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:15` | `BotBusyHandsDetector` | campo | `TIME_TO_RESET_HEAL_FIRSTAID` | private const | S10 §doc |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:16` | `BotBusyHandsDetector` | campo | `TIME_TO_RESET_HEAL_STIMS` | private const | S10 §doc |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:17` | `BotBusyHandsDetector` | campo | `TIME_TO_RESET_HEAL_SURGERY` | private const | S10 §doc |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:18` | `BotBusyHandsDetector` | campo | `TIME_TO_RESET_WEAPONS_RELOAD` | private const | S10 §doc |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:19` | `BotBusyHandsDetector` | campo | `TIME_TO_RESET_WEAPONS_SWAP` | private const | S10 §doc |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:20` | `BotBusyHandsDetector` | campo | `TIME_TO_RESET_WEAPONS_GRENADE` | private const | S10 §doc |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:22` | `BotBusyHandsDetector` | construtor | `BotBusyHandsDetector` |  | S10 §doc |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:28` | `BotBusyHandsDetector` | método | `ManualUpdate` | public override | S10 §doc |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:34` | `BotBusyHandsDetector` | método | `CheckShallFix` | private | S10 §doc |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:44` | `BotBusyHandsDetector` | método | `CheckBusyHands` | private | S10 §doc |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:72` | `BotBusyHandsDetector` | método | `CheckBusyTooLong` | private | S10 §doc |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:85` | `BotBusyHandsDetector` | método | `BotHasBusyHands` | private | S10 §doc |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:111` | `BotBusyHandsDetector` | método | `ResetHands` | private | S10 §doc |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:119` | `BotBusyHandsDetector` | campo | `_ongoingEvents` | private readonly | S10 §doc |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:120` | `BotBusyHandsDetector` | campo | `_eventsToRemove` | private readonly | S10 §doc |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:121` | `BotBusyHandsDetector` | campo | `_events` | private readonly | S10 §doc |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:124` | `BotBusyHandsDetector` | método | `ResetHandsController` | private static | S10 §doc |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:196` | `BotBusyHandsDetector` | campo | `_timeStartInteraction` | private | S10 §doc |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:197` | `BotBusyHandsDetector` | campo | `_isInInteraction` | private | S10 §doc |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:198` | `BotBusyHandsDetector` | campo | `_isInInteractionStrictCheck` | private | S10 §doc |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:199` | `BotBusyHandsDetector` | campo | `_nextCheckTime` | private | S10 §doc |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:9` | `GrenadeTrackerClass` | construtor | `GrenadeTrackerClass` |  | S10 §doc |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:21` | `GrenadeTrackerClass` | método | `CheckHeardGrenadeCollision` | public | S10 §doc |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:34` | `GrenadeTrackerClass` | campo | `_bot` | private readonly | S10 §doc |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:40` | `GrenadeTrackerClass` | propriedade | `GrenadeDistance` | public | S10 §doc |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:42` | `GrenadeTrackerClass` | método | `Update` | public | S10 §doc |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:84` | `GrenadeTrackerClass` | campo | `_sentToBot` | private | S10 §doc |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:86` | `GrenadeTrackerClass` | método | `SetSpotted` | private | S10 §doc |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:95` | `GrenadeTrackerClass` | método | `CheckVisibility` | private | S10 §doc |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:109` | `GrenadeTrackerClass` | método | `UpdateGrenadeDanger` | public | S10 §doc |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:119` | `GrenadeTrackerClass` | campo | `_updated` | private | S10 §doc |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:121` | `GrenadeTrackerClass` | propriedade | `TimeSpotted` | private | S10 §doc |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:127` | `GrenadeTrackerClass` | propriedade | `Grenade` | public | S10 §doc |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:128` | `GrenadeTrackerClass` | propriedade | `DangerPoint` | public | S10 §doc |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:129` | `GrenadeTrackerClass` | propriedade | `Spotted` | private | S10 §doc |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:135` | `GrenadeTrackerClass` | campo | `_reactionTime` | private readonly | S10 §doc |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:136` | `GrenadeTrackerClass` | campo | `_nextCheckRaycastTime` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimClass.cs:12` | `AimClass` | construtor | `AimClass` |  | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimClass.cs:18` | `AimClass` | campo | `OnAimAllowedOrBlocked` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimClass.cs:20` | `AimClass` | propriedade | `CanAim` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimClass.cs:22` | `AimClass` | propriedade | `LastAimTime` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimClass.cs:48` | `AimClass` | método | `ManualUpdate` | public override | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimClass.cs:55` | `AimClass` | método | `AimAtTarget` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimClass.cs:113` | `AimClass` | campo | `_lastAimEnemy` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimClass.cs:115` | `AimClass` | método | `checkCanAim` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimClass.cs:125` | `AimClass` | método | `canAim` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimClass.cs:142` | `AimClass` | método | `LoseAimTarget` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimClass.cs:150` | `AimClass` | método | `CheckLoseTarget` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:11` | `AimDownSightsController` | campo | `ADS_UPDATE_COOLDOWN` | private const | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:13` | `AimDownSightsController` | construtor | `AimDownSightsController` |  | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:19` | `AimDownSightsController` | método | `ManualUpdate` | public override | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:29` | `AimDownSightsController` | método | `UpdateADSstatus` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:55` | `AimDownSightsController` | campo | `_timeLastCheckedStatus` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:57` | `AimDownSightsController` | propriedade | `AimingDownSights` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:59` | `AimDownSightsController` | método | `ShallAimDownSights` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:120` | `AimDownSightsController` | método | `SetADS` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:139` | `AimDownSightsController` | campo | `_timeLastADSUpdate` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:141` | `AimDownSightsController` | propriedade | `CurrentADSstatus` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:142` | `AimDownSightsController` | propriedade | `LastADSstatus` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:144` | `AimDownSightsController` | método | `GetADSStatus` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:10` | `BotLightController` | construtor | `BotLightController` |  | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:16` | `BotLightController` | método | `ManualUpdate` | public override | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:26` | `BotLightController` | método | `updateLightToggle` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:40` | `BotLightController` | campo | `_nextLightChangeTime` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:41` | `BotLightController` | campo | `_changelightFreq` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:43` | `BotLightController` | método | `setLight` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:61` | `BotLightController` | método | `ToggleLight` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:66` | `BotLightController` | campo | `wantLightOn` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:68` | `BotLightController` | método | `ToggleLaser` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:70` | `BotLightController` | método | `HandleLightForSearch` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:72` | `BotLightController` | campo | `DISTANCE_TO_CORNER_TURN_LIGHT_ON` | const | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:73` | `BotLightController` | campo | `TURN_LIGHT_OFF_AFTER` | const | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:85` | `BotLightController` | campo | `_timeWithinDistanceSearch` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:87` | `BotLightController` | método | `HandleLightForEnemy` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:148` | `BotLightController` | campo | `_nextRandomTime` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:149` | `BotLightController` | campo | `_randomFreq` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:150` | `BotLightController` | campo | `_randomTime` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:151` | `BotLightController` | campo | `_minRandom` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:152` | `BotLightController` | campo | `_maxRandom` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotMagazineWeapon.cs:8` | `BotMagazineWeapon` | campo | `_preAllocMagList` | private static readonly | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotMagazineWeapon.cs:10` | `BotMagazineWeapon` | método | `RefillMags` | public static | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotMagazineWeapon.cs:76` | `BotMagazineWeapon` | método | `CheckMag` | private static | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/BotMagazineWeapon.cs:92` | `BotMagazineWeapon` | método | `GetAmmoRatio` | public static | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Firemode.cs:15` | `Firemode` | método | `CheckSwapFireMode` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Firemode.cs:47` | `Firemode` | método | `GetModeToSwap` | private static | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Firemode.cs:98` | `Firemode` | método | `SetFireMode` | private static | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Firemode.cs:108` | `Firemode` | método | `CanSetMode` | public static | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Firemode.cs:113` | `Firemode` | método | `TryCheckWeapon` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Firemode.cs:132` | `Firemode` | campo | `CheckMagTimer` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Firemode.cs:133` | `Firemode` | campo | `CheckChamberTimer` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Firemode.cs:134` | `Firemode` | campo | `NextCheckTimer` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Firemode.cs:135` | `Firemode` | campo | `_nextSwapTime` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Firemode.cs:136` | `Firemode` | campo | `_swapFreq` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Firerate.cs:13` | `Firerate` | campo | `WeaponInfo` | private readonly | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Firerate.cs:15` | `Firerate` | método | `CalcFirerateInterval` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Firerate.cs:25` | `Firerate` | construtor | `Firerate` |  | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Firerate.cs:31` | `Firerate` | método | `UpdateSettings` | private static | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Firerate.cs:41` | `Firerate` | campo | `MIN_FIRE_RATE_INTERVAL` | private static | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Firerate.cs:42` | `Firerate` | campo | `MAX_FIRE_RATE_INTERVAL` | private static | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Firerate.cs:43` | `Firerate` | campo | `MAX_FIRE_RATE_COEF_FULLAUTO` | private static | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Firerate.cs:44` | `Firerate` | campo | `FIRERATE_RANDOMIZATION_COEF` | private static | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Firerate.cs:45` | `Firerate` | campo | `PERMETER_SETTINGS` | private static | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Firerate.cs:47` | `Firerate` | método | `SemiAutoROF` | public static | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Firerate.cs:63` | `Firerate` | método | `GetPerMeter` | public static | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/BotGrenadeManager.cs:8` | `BotGrenadeManager` | propriedade | `MyGrenade` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/BotGrenadeManager.cs:14` | `BotGrenadeManager` | propriedade | `GrenadeThrowDecider` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/BotGrenadeManager.cs:15` | `BotGrenadeManager` | propriedade | `GrenadeReactionClass` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/BotGrenadeManager.cs:17` | `BotGrenadeManager` | construtor | `BotGrenadeManager` |  | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/BotGrenadeManager.cs:25` | `BotGrenadeManager` | método | `Init` | public override | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/BotGrenadeManager.cs:32` | `BotGrenadeManager` | método | `ManualUpdate` | public override | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/BotGrenadeManager.cs:39` | `BotGrenadeManager` | método | `Dispose` | public override | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:14` | `GrenadeVelocityTracker` | propriedade | `Velocity` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:15` | `GrenadeVelocityTracker` | propriedade | `VelocityMagnitude` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:17` | `GrenadeVelocityTracker` | campo | `GRENADE_UPDATE_FREQUENCY` | private const | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:19` | `GrenadeVelocityTracker` | método | `Awake` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:26` | `GrenadeVelocityTracker` | método | `Update` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:47` | `GrenadeVelocityTracker` | campo | `_rigidBody` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:48` | `GrenadeVelocityTracker` | campo | `_grenade` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:50` | `GrenadeVelocityTracker` | construtor | `GrenadeVelocityTracker` |  | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:55` | `GrenadeVelocityTracker` | método | `GrenadeDestroyed` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:64` | `GrenadeVelocityTracker` | campo | `_rigidBodyField` | private static | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:65` | `GrenadeVelocityTracker` | campo | `_nextUpdateTime` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:70` | `GrenadeReactionClass` | propriedade | `DangerGrenade` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:76` | `GrenadeReactionClass` | propriedade | `EnemyGrenadesList` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:78` | `GrenadeReactionClass` | construtor | `GrenadeReactionClass` |  | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:81` | `GrenadeReactionClass` | método | `Init` | public override | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:90` | `GrenadeReactionClass` | método | `ManualUpdate` | public override | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:99` | `GrenadeReactionClass` | método | `Dispose` | public override | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:118` | `GrenadeReactionClass` | método | `EnemyGrenadeThrown` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:134` | `GrenadeReactionClass` | campo | `MAX_ENEMY_GRENADE_DIST_TOCARE` | private const | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:136` | `GrenadeReactionClass` | método | `GrenadeCollision` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:144` | `GrenadeReactionClass` | método | `GrenadeDangerUpdated` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:152` | `GrenadeReactionClass` | método | `RemoveGrenade` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:161` | `GrenadeReactionClass` | método | `GetReactionTime` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:11` | `GrenadeThrowDecider` | campo | `MIN_THROW_DISPERSION` | private const | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:12` | `GrenadeThrowDecider` | campo | `MAX_THROW_DISPERSION` | private const | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:13` | `GrenadeThrowDecider` | campo | `MIN_THROW_DISTANCE_DISPERSION` | private const | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:14` | `GrenadeThrowDecider` | campo | `MAX_THROW_DISTANCE_DISPERSION` | private const | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:16` | `GrenadeThrowDecider` | campo | `_nextSayNeedGrenadeTime` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:17` | `GrenadeThrowDecider` | campo | `_minThrowDistPercent` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:23` | `GrenadeThrowDecider` | campo | `_nextPossibleAttempt` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:25` | `GrenadeThrowDecider` | campo | `_indoorAngles` | private static readonly | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:33` | `GrenadeThrowDecider` | campo | `_outdoorAngles` | private static readonly | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:43` | `GrenadeThrowDecider` | campo | `_validThrowsBuffer` | private readonly | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:45` | `GrenadeThrowDecider` | construtor | `GrenadeThrowDecider` |  | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:51` | `GrenadeThrowDecider` | método | `UpdatePresetSettings` | protected override | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:71` | `GrenadeThrowDecider` | campo | `_grenadesEnabled` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:72` | `GrenadeThrowDecider` | campo | `_canThrowGrenades` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:73` | `GrenadeThrowDecider` | campo | `_canThrowAtVisEnemies` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:74` | `GrenadeThrowDecider` | campo | `_canThrowWhileSprint` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:75` | `GrenadeThrowDecider` | campo | `_timeSinceSeenBeforeThrow` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:76` | `GrenadeThrowDecider` | campo | `_maxTimeSinceUpdatedCanThrow` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:77` | `GrenadeThrowDecider` | campo | `_minEnemyDistToThrow` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:78` | `GrenadeThrowDecider` | campo | `_throwGrenadeFreq` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:79` | `GrenadeThrowDecider` | campo | `_throwGrenadeFreqMax` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:80` | `GrenadeThrowDecider` | campo | `_minFriendlyDistToThrow` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:81` | `GrenadeThrowDecider` | campo | `_minFriendlyDistToThrow_SQR` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:82` | `GrenadeThrowDecider` | campo | `_blindCornerDistToThrow` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:83` | `GrenadeThrowDecider` | campo | `_blindCornerDistToLastKnown_Max_SQR` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:84` | `GrenadeThrowDecider` | campo | `_checkThrowPos_HeightOffset` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:85` | `GrenadeThrowDecider` | campo | `_maxEnemyDistToCheckThrow` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:86` | `GrenadeThrowDecider` | campo | `_friendlyCloseRecheckTime` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:87` | `GrenadeThrowDecider` | campo | `_sayNeedGrenadeFreq` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:88` | `GrenadeThrowDecider` | campo | `_sayNeedGrenadeChance` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:90` | `GrenadeThrowDecider` | método | `GetDecision` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:140` | `GrenadeThrowDecider` | método | `CheckCanThrow` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:176` | `GrenadeThrowDecider` | método | `CanThrowAtEnemy` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:216` | `GrenadeThrowDecider` | método | `FindThrowTarget` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:239` | `GrenadeThrowDecider` | método | `CheckCanThrowBlindCorner` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:263` | `GrenadeThrowDecider` | método | `TryThrowToPos` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:275` | `GrenadeThrowDecider` | método | `GetThrowDispersion` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:295` | `GrenadeThrowDecider` | método | `Randomize` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:304` | `GrenadeThrowDecider` | método | `GetHeightJitter` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:321` | `GrenadeThrowDecider` | método | `TryThrowGrenade` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:342` | `GrenadeThrowDecider` | método | `CanThrowAGrenade` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:418` | `GrenadeThrowDecider` | método | `CheckFriendlyDistances` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:437` | `GrenadeThrowDecider` | método | `GetThrowBestRange` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:11` | `ManualShootClass` | construtor | `ManualShootClass` |  | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:17` | `ManualShootClass` | método | `Init` | public override | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:23` | `ManualShootClass` | método | `ManualUpdate` | public override | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:29` | `ManualShootClass` | método | `Dispose` | public override | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:35` | `ManualShootClass` | campo | `ManualShootEnemy` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:37` | `ManualShootClass` | método | `CheckClearEnemy` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:45` | `ManualShootClass` | método | `Reset` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:53` | `ManualShootClass` | método | `CheckReset` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:68` | `ManualShootClass` | método | `TryShoot` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:108` | `ManualShootClass` | método | `CanShoot` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:139` | `ManualShootClass` | campo | `_timeStartManualShoot` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:141` | `ManualShootClass` | propriedade | `ShootPosition` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:143` | `ManualShootClass` | propriedade | `Reason` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:28` | `Recoil` | campo | `_recoilFinished` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:39` | `Recoil` | método | `Init` | public override | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:45` | `Recoil` | método | `Dispose` | public override | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:51` | `Recoil` | método | `CalcRecoilDecay` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:67` | `Recoil` | método | `WeaponShot` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:77` | `Recoil` | campo | `_currentRecoilHorizAngle` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:78` | `Recoil` | campo | `_currentRecoilVertAngle` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:80` | `Recoil` | método | `ApplyRecoil` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:85` | `Recoil` | método | `calculateRecoil` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:117` | `Recoil` | método | `randomSign` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:122` | `Recoil` | método | `calcModFromInjury` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:140` | `Recoil` | método | `calcRecoilMod` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:169` | `Recoil` | método | `calcRecoilNum` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:181` | `Recoil` | método | `shootModClamped` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:16` | `SAINBotSuppressClass` | campo | `OnSuppressionStateChanged` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:18` | `SAINBotSuppressClass` | propriedade | `LastSuppressByEnemy` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:20` | `SAINBotSuppressClass` | propriedade | `CurrentState` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:21` | `SAINBotSuppressClass` | propriedade | `LastState` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:22` | `SAINBotSuppressClass` | propriedade | `SuppressionNumber` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:33` | `SAINBotSuppressClass` | construtor | `SAINBotSuppressClass` |  | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:39` | `SAINBotSuppressClass` | método | `Init` | public override | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:45` | `SAINBotSuppressClass` | método | `ManualUpdate` | public override | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:53` | `SAINBotSuppressClass` | método | `CheckEndSuppression` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:76` | `SAINBotSuppressClass` | método | `UpdateSuppressionVector` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:93` | `SAINBotSuppressClass` | método | `Dispose` | public override | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:99` | `SAINBotSuppressClass` | campo | `EnemyBeingSuppressed` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:101` | `SAINBotSuppressClass` | método | `TrySuppressAnyEnemy` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:211` | `SAINBotSuppressClass` | campo | `CHANGE_SUPP_TARGET_FREQ` | private const | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:212` | `SAINBotSuppressClass` | campo | `_nextChangeSuppTargetTime` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:214` | `SAINBotSuppressClass` | método | `CalcAmmoRatio` | public static | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:248` | `SAINBotSuppressClass` | método | `TrySuppressEnemy` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:265` | `SAINBotSuppressClass` | método | `CanSuppressEnemy` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:283` | `SAINBotSuppressClass` | método | `SuppressPosition` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:304` | `SAINBotSuppressClass` | método | `ResetSuppressing` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:320` | `SAINBotSuppressClass` | campo | `LastSuppressedEnemy` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:322` | `SAINBotSuppressClass` | campo | `SuppressingTarget` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:323` | `SAINBotSuppressClass` | campo | `_suppressTime` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:325` | `SAINBotSuppressClass` | método | `CheckAddSuppression` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:353` | `SAINBotSuppressClass` | método | `scaleSuppDist` | private static | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:366` | `SAINBotSuppressClass` | método | `getResistance` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:385` | `SAINBotSuppressClass` | método | `getSuppNum` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:387` | `SAINBotSuppressClass` | campo | `defaultNum` | const | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:425` | `SAINBotSuppressClass` | método | `checkState` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:449` | `SAINBotSuppressClass` | método | `decaySuppression` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:458` | `SAINBotSuppressClass` | método | `clampAndUpdateSuppression` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:463` | `SAINBotSuppressClass` | método | `applyNewState` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:479` | `SAINBotSuppressClass` | método | `clearModifiers` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:491` | `SAINBotSuppressClass` | método | `createMods` | private static | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:505` | `SAINBotSuppressClass` | método | `calcResistance` | private static | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:515` | `SAINBotSuppressClass` | método | `EnemyRemoved` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:529` | `SAINBotSuppressClass` | campo | `_decayTime` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:530` | `SAINBotSuppressClass` | campo | `_tickTime` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:531` | `SAINBotSuppressClass` | campo | `_temporaryStatModifiers` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:12` | `SAINShootData` | propriedade | `LastShotEnemy` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:14` | `SAINShootData` | construtor | `SAINShootData` |  | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:20` | `SAINShootData` | método | `Init` | public override | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:26` | `SAINShootData` | método | `ManualUpdate` | public override | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:32` | `SAINShootData` | método | `Dispose` | public override | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:38` | `SAINShootData` | método | `CheckEndShoot` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:63` | `SAINShootData` | método | `CheckClearEnemy` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:75` | `SAINShootData` | método | `EndShoot` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:81` | `SAINShootData` | método | `GetEnemyToShoot` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:99` | `SAINShootData` | método | `ShootAnyVisibleEnemies` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:118` | `SAINShootData` | método | `UpdateADS` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:123` | `SAINShootData` | método | `CheckEnemiesForShootableTargets` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:136` | `SAINShootData` | método | `AimAndShootAtEnemy` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:184` | `SAINShootData` | método | `ShootWhenAimComplete` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:199` | `SAINShootData` | método | `SelectWeapon` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:213` | `SAINShootData` | método | `TryChangeWeapon` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:242` | `SAINShootData` | método | `FindOptimalWeaponForDistance` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:293` | `SAINShootData` | método | `IsWeaponDurableEnough` | private static | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:298` | `SAINShootData` | método | `GetAimTarget` | private static | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:317` | `SAINShootData` | método | `CheckYValue` | private static | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:328` | `SAINShootData` | método | `FindCenterMassPoint` | private static | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:338` | `SAINShootData` | método | `GetEnemyPartToShoot` | private static | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:354` | `SAINShootData` | campo | `_shooting` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:355` | `SAINShootData` | campo | `optimalSlot` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:356` | `SAINShootData` | campo | `_nextCheckOptimalTime` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:357` | `SAINShootData` | campo | `_nextChangeWeaponTime` | private | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SuppressionConfig.cs:5` | `SuppressionConfig` | método | `IsActive` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SuppressionConfig.cs:10` | `SuppressionConfig` | campo | `Threshold` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SuppressionConfig.cs:12` | `SuppressionConfig` | campo | `PrecisionSpeedCoef` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SuppressionConfig.cs:14` | `SuppressionConfig` | campo | `AccuracySpeedCoef` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SuppressionConfig.cs:16` | `SuppressionConfig` | campo | `VisibleDistCoef` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SuppressionConfig.cs:18` | `SuppressionConfig` | campo | `GainSightCoef` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SuppressionConfig.cs:20` | `SuppressionConfig` | campo | `ScatteringCoef` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SuppressionConfig.cs:22` | `SuppressionConfig` | campo | `HearingDistCoef` | public | S10 §doc |
| `SAIN/Classes/Bot/WeaponFunction/SuppressionHelpers.cs:9` | `SuppressionHelpers` | método | `FindActiveState` | public static | S10 §doc |
| `SAIN/Components/GrenadeController.cs:18` | `GrenadeController` | campo | `OnGrenadeCollision` | public | S10 §doc |
| `SAIN/Components/GrenadeController.cs:20` | `GrenadeController` | campo | `OnGrenadeThrown` | public | S10 §doc |
| `SAIN/Components/GrenadeController.cs:22` | `GrenadeController` | campo | `OnGrenadeDangerUpdated` | public | S10 §doc |
| `SAIN/Components/GrenadeController.cs:24` | `GrenadeController` | método | `Init` | public | S10 §doc |
| `SAIN/Components/GrenadeController.cs:26` | `GrenadeController` | método | `Update` | public | S10 §doc |
| `SAIN/Components/GrenadeController.cs:28` | `GrenadeController` | método | `Dispose` | public | S10 §doc |
| `SAIN/Components/GrenadeController.cs:30` | `GrenadeController` | método | `Subscribe` | public | S10 §doc |
| `SAIN/Components/GrenadeController.cs:36` | `GrenadeController` | método | `UnSubscribe` | public | S10 §doc |
| `SAIN/Components/GrenadeController.cs:42` | `GrenadeController` | método | `GrenadeCollided` | public | S10 §doc |
| `SAIN/Components/GrenadeController.cs:47` | `GrenadeController` | método | `GrenadeExplosion` | private | S10 §doc |
| `SAIN/Components/GrenadeController.cs:89` | `GrenadeController` | método | `RegisterGrenadeExplosionForSAINBots` | private | S10 §doc |
| `SAIN/Components/GrenadeController.cs:125` | `GrenadeController` | método | `GrenadeThrown` | private | S10 §doc |
| `SAIN/Components/GrenadeController.cs:162` | `GrenadeController` | campo | `ActiveGrenades` | public readonly | S10 §doc |
| `SAIN/Components/GrenadeController.cs:164` | `GrenadeController` | método | `grenadeDestroyed` | private | S10 §doc |
| `SAIN/Components/GrenadeController.cs:169` | `GrenadeController` | método | `GrenadeTracker` | private | S10 §doc |
| `SAIN/Components/GrenadeController.cs:208` | `GrenadeController` | construtor | `GrenadeController` |  | S10 §doc |
| `SAIN/Components/GrenadeController.cs:213` | `GrenadeController` | campo | `_rigidBodyField` | private static | S10 §doc |
| `SAIN/Helpers/ShootHelpers.cs:8` | `Shoot` | método | `FullAutoBurstLength` | public static | S10 §doc |
| `SAIN/Helpers/ShootHelpers.cs:42` | `Shoot` | método | `InverseScaleWithLogisticFunction` | public static | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:24` | `BotAimSteerPatch` | método | `GetTargetMethod` | protected override | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:30` | `BotAimSteerPatch` | método | `Patch` | public static | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:47` | `HardAimDisablePatch1` | método | `GetTargetMethod` | protected override | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:53` | `HardAimDisablePatch1` | método | `Patch` | public static | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:70` | `HardAimDisablePatch2` | método | `GetTargetMethod` | protected override | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:76` | `HardAimDisablePatch2` | método | `Patch` | public static | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:101` | `PlayerHitReactionDisablePatch` | método | `GetTargetMethod` | protected override | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:107` | `PlayerHitReactionDisablePatch` | método | `Patch` | public static | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:119` | `HitAffectApplyPatch` | método | `GetTargetMethod` | protected override | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:125` | `HitAffectApplyPatch` | método | `Patch` | public static | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:142` | `DoHitAffectPatch` | método | `GetTargetMethod` | protected override | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:148` | `DoHitAffectPatch` | método | `Patch` | public static | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:164` | `AimOffsetPatch` | método | `GetTargetMethod` | protected override | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:170` | `AimOffsetPatch` | método | `PatchPrefix` | public static | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:202` | `AimTimePatch` | método | `GetTargetMethod` | protected override | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:208` | `AimTimePatch` | método | `PatchPrefix` | public static | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:221` | `AimTimePatch` | método | `CalculateAim` | private static | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:265` | `AimTimePatch` | método | `CalcAimTime` | private static | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:275` | `AimTimePatch` | método | `CalcCoverMod` | private static | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:293` | `AimTimePatch` | método | `CalcCurveOutput` | private static | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:307` | `AimTimePatch` | método | `CalcMoveModifier` | private static | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:322` | `AimTimePatch` | método | `CalcADSModifier` | private static | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:333` | `AimTimePatch` | método | `ClampAimTime` | private static | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:345` | `AimTimePatch` | método | `CalcPanic` | private static | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:355` | `AimTimePatch` | método | `CalcFasterCQB` | private static | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:374` | `AimTimePatch` | método | `CalcAttachmentMod` | private static | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:391` | `SmoothTurnPatch` | método | `GetTargetMethod` | protected override | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:397` | `SmoothTurnPatch` | método | `Patch` | public static | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:429` | `BotSteeringPitchLimitPatch` | método | `GetTargetMethod` | protected override | S10 §doc |
| `SAIN/Patches/Shoot/AimDataPatches.cs:435` | `BotSteeringPitchLimitPatch` | método | `Patch` | public static | S10 §doc |
| `SAIN/Patches/Shoot/GrenadePatches.cs:11` | `SetGrenadePatch` | método | `GetTargetMethod` | protected override | S10 §doc |
| `SAIN/Patches/Shoot/GrenadePatches.cs:17` | `SetGrenadePatch` | método | `Patch` | public static | S10 §doc |
| `SAIN/Patches/Shoot/GrenadePatches.cs:34` | `ResetGrenadePatch` | método | `GetTargetMethod` | protected override | S10 §doc |
| `SAIN/Patches/Shoot/GrenadePatches.cs:40` | `ResetGrenadePatch` | método | `Patch` | public static | S10 §doc |
| `SAIN/Patches/Shoot/GrenadePatches.cs:52` | `DisableGrenadesPatch` | método | `GetTargetMethod` | protected override | S10 §doc |
| `SAIN/Patches/Shoot/GrenadePatches.cs:58` | `DisableGrenadesPatch` | método | `Patch` | public static | S10 §doc |
| `SAIN/Patches/Shoot/RateofFirePatch.cs:14` | `BotShootPatch` | método | `GetTargetMethod` | protected override | S10 §doc |
| `SAIN/Patches/Shoot/RateofFirePatch.cs:20` | `BotShootPatch` | método | `PatchPrefix` | public static | S10 §doc |
