# Status de Versão e Conversão — Scope Handjob

- **Repositório original:** https://github.com/runrunromeo/Scope-Handjob
- **Commit base:** `cb6a513` (`Update README.md`)
- **Versão do mod:** `1.3.0` (`source/ScopeHandjob.csproj`)
- **Versão alvo original:** **SPT 4.1.6** (conforme `source/README.md`)
- **Status atual:** **Convertido e compilado para SPT 4.0** (`SPT 4.0.13` / `E:\Tarkov Red Line`)
- **Artefato gerado:** `source/bin/Release/ScopeHandjob.dll` (**0 erros, 0 avisos**)

## Alterações realizadas na conversão (SPT 4.1.6 → SPT 4.0)

### 1. Tipos e Namespaces
- `ScopeState` → `FirearmScopeStateStruct` (`Patches.cs`, `ScopeTargets.cs`, `Canted.cs`, `HandDriver.cs`, `HandTurns.cs`, `KnobStrokes.cs`, `PressQueue.cs`)
- `EFT.Firearms` → `WeaponManagerClass` (`HandDriver.cs`, `ScopeTargets.cs`, `Canted.cs`, `HandTurns.cs`, `KnobStrokes.cs`, `PressQueue.cs`)
- `IWeaponGripPose` → `GInterface26` (`HandRig.cs`)
- `ISightComponentTemplate` → `GInterface404` (`ScopeTargets.cs`)
- `AnimationControllerParametersTable` → `WeaponAnimationSpeedControllerClass` (`HandTurns.cs`)
- `fc.WeaponSoundPlayer is IEventsConsumer` → `fc.WeaponSoundPlayer != null` chamando `OnSound(...)` diretamente (`HandTurns.cs`)
- `CameraManager` / `OpticCameraManager` → `CameraClass.Instance` / `GClass3687` (`HandDriver.cs`, `LensDarken.cs`, `ScopeScreens.cs`)
- `Player.FirearmController` operações (`HandTurns.cs`):
  - `FirearmOperation` → `GClass2013`
  - `FireOperationBase` → `GenericFireOperationClass`
  - `Idling` → `GClass2037`
  - `UtilityOperation` → `GClass2038`
  - `LauncherIdling` → `GClass2040`
  - `LauncherUtilityOperation` → `GClass2041`

### 2. Propriedades, Campos e Patches Harmony
- `HandPoser`: `_ikPalm` → `ginterface26_0`; `Children` → `Transform_0` (`HandRig.cs`)
- `Player.FirearmController.Firearms` → `weaponManagerClass` (`HandDriver.cs`)
- `WeaponManagerClass._sightModVisualControllers` → `SightModVisualControllers_0` (`ScopeTargets.cs`)
- `SightModVisualControllers`: `_scopeZoomHandler` → `scopeZoomHandler_0`; `_scopePrefabCache` → `scopePrefabCache_0` (`ScopeTargets.cs`)
- `SightComponent._template` → `Template` (`ScopeTargets.cs`)
- `ScopeZoomHandler`: `GetZoomInput` → `method_3`; `Slerp` → `method_14`; `MinFov`/`MaxFov` → `Single_1`/`Single_0`; `_filedOfView` → `float_1`; `_sightComponent` → `sightComponent_0`; `_adjustableOpticData` → `iadjustableOpticData_0` (`Patches.cs`, `KnobStrokes.cs`, `HandDriver.cs`, `HandDriver.Grip.cs`)
- `Player`: `AdjustElbows(float)` → `method_24(float)`; `IkProcess(float)` → `method_20(float)`; `StartInteraction` → `vmethod_0`; `ExecuteInteraction` → `vmethod_1` (`Patches.cs`)

## Próximo passo
- Copiar `source/bin/Release/ScopeHandjob.dll` para `BepInEx\plugins\ScopeHandjob\` e validar in-game (e nos logs `LogOutput.log`).
