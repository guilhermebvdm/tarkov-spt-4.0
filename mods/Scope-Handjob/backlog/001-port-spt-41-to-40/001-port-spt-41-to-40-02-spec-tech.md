# 001 — Port do Scope Handjob do SPT 4.1.6 para o SPT 4.0.13 · Spec Técnica

**Mod:** Scope-Handjob
**Spec funcional:** [001-port-spt-41-to-40-01-spec.md](001-port-spt-41-to-40-01-spec.md)
**Criado:** 2026-12-05

> Fonte primária: `A40` = `references/eft-decompiled/Assembly-CSharp/` (SPT 4.0.13 / EFT 0.16.9) e `A41` = `../RedLine-SPT-4.1/references/eft-decompiled/Assembly-CSharp/` (SPT 4.1). Cada troca foi conferida **pelo corpo ou pela assinatura** nos dois lados, não só pelo nome.

## 1. Estratégia

Trocar nome por nome, sem mudar lógica. A regra que decide cada troca: o membro 4.0 tem que ter a **mesma definição** do membro 4.1 (mesma expressão, mesmo tipo, mesma posição na hierarquia). Nomes passados como texto (`AccessTools.Field/Method("…")`, `method.Name == "…"`) não são conferidos pelo compilador e foram conferidos um a um.

## 2. Pontos de patch e mapeamento

### 2.1 Tipos

| 4.1 | 4.0 | Prova A41 | Prova A40 |
|---|---|---|---|
| `EFT.ScopeState` | `FirearmScopeStateStruct` | `EFT/ScopeState.cs:3` | `FirearmScopeStateStruct.cs:2` |
| `EFT.Firearms` | `WeaponManagerClass` | `EFT/Firearms.cs:18` | `WeaponManagerClass.cs:15` |
| `IWeaponGripPose` | `GInterface26` | `_global/IWeaponGripPose.cs:3` | `GInterface26.cs:4` |
| `ISightComponentTemplate` | `GInterface404` | `EFT/InventoryLogic/ISightComponentTemplate.cs:3` | `GInterface404.cs:4` |
| `AnimationControllerParametersTable` | `WeaponAnimationSpeedControllerClass` | `_global/AnimationControllerParametersTable.cs:3` | `WeaponAnimationSpeedControllerClass.cs:4` |
| `CameraManager` | `CameraClass` | `EFT/CameraControl/CameraManager.cs:25` | `CameraClass.cs:24` |
| `OpticCameraManager` | `GClass3687` | `EFT/CameraControl/OpticCameraManager.cs:15` | `GClass3687.cs:14` |
| `FirearmController.FirearmOperation` | `GClass2013` | `EFT/Player.cs:3592` | `EFT/Player.cs:3596` |
| `FirearmController.FireOperationBase` | **`GClass2028`** | `EFT/Player.cs:4622` | `EFT/Player.cs:4612` |
| `FirearmController.FireOperation` (filha de `FireOperationBase`) | `GenericFireOperationClass` | `EFT/Player.cs:4373` | `EFT/Player.cs:4368` |
| `FirearmController.AutomaticFireOperation` (filha de `FireOperationBase`) | `GClass2029` | `EFT/Player.cs:2645` | `EFT/Player.cs:2639` |
| `FirearmController.Idling` | `GClass2037` | `EFT/Player.cs:5194` | `EFT/Player.cs:5197` (FIKA confirma: `ObservedFirearmController.cs:83`) |
| `FirearmController.UtilityOperation` | `GClass2038` | `EFT/Player.cs:11388` | `EFT/Player.cs:11399` |
| `FirearmController.LauncherIdling` | `GClass2040` | `EFT/Player.cs:6534` | `EFT/Player.cs:6534` |
| `FirearmController.LauncherUtilityOperation` | `GClass2041` | `EFT/Player.cs:7060` | `EFT/Player.cs:7060` |

### 2.2 Membros lidos por reflexão (texto)

| 4.1 | 4.0 | Prova A41 | Prova A40 |
|---|---|---|---|
| `FirearmController.Firearms` | `weaponManagerClass` | `EFT/Player.cs:11947` | `EFT/Player.cs:11949` |
| `HandPoser._ikPalm` | `ginterface26_0` | `_global/HandPoser.cs:35` | `HandPoser.cs:35` |
| `Firearms._sightModVisualControllers` | `SightModVisualControllers_0` | `EFT/Firearms.cs:85` | `WeaponManagerClass.cs:82` |
| `SightModVisualControllers._scopePrefabCache` / `._scopeZoomHandler` | `scopePrefabCache_0` / `scopeZoomHandler_0` | `_global/SightModVisualControllers.cs:6` | `SightModVisualControllers.cs:6`, `:8` |
| `SightComponent._template` | `Template` (campo público) | `EFT/InventoryLogic/SightComponent.cs:12` | `EFT.InventoryLogic/SightComponent.cs:12` |
| `ScopeZoomHandler._filedOfView` | `float_1` | `_global/ScopeZoomHandler.cs:45` | `ScopeZoomHandler.cs:49` (`FiledOfView => float_1`, `:111`) |
| `ScopeZoomHandler._sightComponent` / `._adjustableOpticData` | `sightComponent_0` / `iadjustableOpticData_0` | `_global/ScopeZoomHandler.cs:71`, `:67` | `ScopeZoomHandler.cs:75`, `:71` |
| `ScopeZoomHandler.float_2` / `float_4` (já ofuscados no 4.1) | iguais | `_global/ScopeZoomHandler.cs:47`, `:51` | `ScopeZoomHandler.cs:51`, `:55` (mesmo uso: `:309-313` × 4.1 `:281-285`) |
| `ScopeZoomHandler.GetZoomInput()` | `method_3()` | `_global/ScopeZoomHandler.cs:258` | `ScopeZoomHandler.cs:286` (lê `Input.mouseScrollDelta`) |
| `ScopeZoomHandler.method_4()` / `method_11()` (já ofuscados) | iguais | `_global/ScopeZoomHandler.cs:275`, `:396` | `ScopeZoomHandler.cs:303`, `:424` |
| `ScopeZoomHandler.Slerp(Quaternion,Quaternion,float,bool)` | `method_14` | `_global/ScopeZoomHandler.cs:413` | `ScopeZoomHandler.cs:441` |
| `Player.IkProcess(float)` | `method_20(float)` | `EFT/Player.cs:26658` | `EFT/Player.cs:27020` |
| `Player.AdjustElbows(float)` | `method_24(float)` | `EFT/Player.cs:26754` | `EFT/Player.cs:27116` |
| `Player.StartInteraction(WorldInteractiveObject, InteractionResult, Action)` | `vmethod_0` | `EFT/ClientPlayer.cs:3183` (override) | `EFT/Player.cs:26074`; FIKA sobrescreve em `FikaPlayer.cs:1350`, `ObservedPlayer.cs:1751` |
| `Player.ExecuteInteraction(WorldInteractiveObject, InteractionResult)` | `vmethod_1` | `EFT/ClientPlayer.cs:3194` (override) | `EFT/Player.cs:26082`; FIKA `FikaPlayer.cs:1361`, `ObservedPlayer.cs:1757` |
| `ProceduralWeaponAnimation.method_1()` / `_optics` | iguais | corpo idêntico | `EFT.Animations/ProceduralWeaponAnimation.cs:880`, `:312` |

### 2.3 Membros acessados direto (o compilador confere existência, não significado)

| 4.1 | 4.0 | Prova |
|---|---|---|
| `ScopeZoomHandler.MinFov => MinMaxFov.x` | **`Single_0`** | A41 `_global/ScopeZoomHandler.cs:87` × A40 `ScopeZoomHandler.cs:115` |
| `ScopeZoomHandler.MaxFov => MinMaxFov.y` | **`Single_1`** | A41 `:89` × A40 `:117`; o jogo usa `Clamp(v, MaxFov, MinFov)` (A41 `:281`) = `Clamp(v, Single_1, Single_0)` (A40 `:309`) |
| `HandPoser.Children` | `Transform_0` | A41 `_global/HandPoser.cs:47` × A40 `HandPoser.cs:47` |
| `IEventsConsumer.OnSound(string)` (implementação explícita) | `BaseSoundPlayer.OnSound(string)` (público) | A41 `BaseSoundPlayer` implementa `IEventsConsumer` × A40 `BaseSoundPlayer.cs:765` |

## 3. Novas propriedades F12 (BepInEx)

Nenhuma.

## 4. Arquivos do mod

Os 11 do diff do Antigravity (`Canted`, `HandDriver`, `HandDriver.Grip`, `HandRig`, `HandTurns`, `KnobStrokes`, `LensDarken`, `Patches`, `PressQueue`, `ScopeScreens`, `ScopeTargets`) + as correções de [04-code-review-01](001-port-spt-41-to-40-04-code-review-01.md).

## 5. Stubs de código

N/A — o código já existia (conversão do Antigravity); este documento é a tabela de verdade para revisá-lo.

## 6. Fluxo de dados

Sem mudança em relação ao 4.1.

## 7. Riscos e dependências

- Integrações por reflexão com outros mods (Stance Overhaul `StanceOverhaul.*`, PiP Disabler `com.fiodor.pipdisabler`) foram escritas para as versões 4.1 desses mods. Se os nomes não baterem, o mod registra aviso e desliga só a integração (`StanceSupport.cs:64-74`, `Settings.cs:103-118`). Não conferido com as versões 4.0 desses mods.
- A GUID continua `scopehandjob.spt416`; trocar renomearia o arquivo de config do BepInEx.

## 8. Checklist de implementação

- [x] Aplicar o diff do Antigravity em `modded/`
- [x] Corrigir CR-01-01, CR-01-02, CR-01-03
- [x] Compilar contra o SPT 4.0.13
- [ ] Validar em jogo (critérios 2–8 da spec)

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid — AP-01 | N/A | Port não muda lifecycle; estado do mod é o do 4.1 |
| 2 | Filtro MainPlayer/Fika — AP-02 | ✅ | `HoldInteraction` só segura quando `MustWait(p)` (`p == player` principal), `HandDriver.Grip.cs:234-235` |
| 3 | Alvos ofuscados/virtuais por assinatura; overrides auditados — AP-03 | ✅ | §2.2; `InstallInteractionHolds`/`InstallOverrides` percorrem subclasses (FIKA `FikaPlayer`, `ObservedPlayer`, `FikaClientFirearmController`) |
| 4 | API canônica — AP-04 | N/A | Sem mudança vs 4.1 |
| 5 | Estado entre raids | N/A | Sem mudança vs 4.1; coberto pelo critério 8 da spec |
| 6 | ConfigEntry — AP-05 | N/A | Nenhuma nova |
| 7 | Reentry-guard — AP-07 | N/A | Sem mudança vs 4.1 (`replayingHeld`, `HandDriver.Grip.cs:235`) |
| 8 | Caches de intercept — AP-08 | N/A | Sem mudança vs 4.1 |
| 9 | Patch-points reconfirmados no dump — AP-09 | ✅ | §2.1–2.3, todos com linha nos dois Assemblies |
| 10 | Skill EFT como lever — AP-10 | N/A | Não usa skill |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Não declara pacote |

## Histórico

| Data | Evento |
|---|---|
| 2026-12-05 | Spec técnica criada a partir da conferência nome a nome nos dois Assemblies |
