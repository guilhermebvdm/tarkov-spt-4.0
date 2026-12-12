# 001 — Port do BodyCamera 1.1.0 do SPT 4.1.6 para o SPT 4.0.13 · As-build

**Mod:** BodyCamera (autor: RedSparrow1337, MIT) · upstream `246ba4e` (branch `main`)

> **Rebase em 2026-12-11.** O primeiro port partiu da tag `v1.1.0`, mas no GitHub essa tag aponta para `9bfcf99`, o commit "BodyCamera 1.0.0" (`BepInPlugin` 1.0.0). O 1.1.0 publicado só existe no `main` (`246ba4e`). `original/` foi trocado pelo `246ba4e` e as mesmas 43 linhas de troca foram reaplicadas sobre ele com `git apply`, sem conflito. Os acréscimos do 1.1.0 (`BodyCamVibration.cs`, `MovementContext.IsGrounded`, `SprintState.IsSprinting`, novas `ConfigEntry`) não usam nenhum nome do 4.1 que precise de troca; compila contra o 4.0.13 com 0 erros e 0 avisos (DLL de 4.536.832 bytes).
**Escopo:** só conversão. Comportamento, GUID (`BodyCamera`), nome do plugin e versão (`1.1.0`) ficam os do original.
**Status:** 🟡 compilado (0 erros, 0 avisos); **não testado em jogo**.

## Trocas feitas (todas em `modded/`; `original/` intocado)

Cada troca foi conferida contra o `Assembly-CSharp.dll` do 4.0.13 (por reflexão) e contra o corpo do método/tipo nos decompiles 4.0 e 4.1.

| 4.1 (legível) | 4.0.13 (ofuscado) | Onde |
|---|---|---|
| `BaseSpeaker` | `PhraseSpeakerClass` | `BodyCamBreath.cs` |
| `Player.FirearmController.UtilityOperation` | `Player.FirearmController.GClass2038` | `BodyCamHandling.cs`, `BodyCamMagCheck.cs` |
| campo `_utilityOperationType` | `EutilityType_0` | idem |
| `DamageInfo` / `EFT.Ballistics.DamageInfo` | `DamageInfoStruct` | `BodyCamHit.cs`, `BodyCamRecoil.cs` |
| `NightVision.Switch(bool)`, `ThermalVision.Switch(bool)` | `method_1(bool)` | `BodyCamBodyView.cs` (chamada e alvo do patch) |
| `PlayerBody.SlotView` | `PlayerBody.EquipmentSlotClass` | `BodyCamBodyView.cs` |
| `Stamina` | `GClass774` | `BodyCamBreath.cs` |
| `Magazine` | `MagazineItemClass` | `BodyCamHandling.cs`, `BodyCamMagCheck.cs` |
| `ExplosionSharedMethods` | `GClass2085` | `BodyCamHit.cs` |
| campo `TextureMask._textureMaskHolders` | `hashSet_0` | `BodyCamBodyView.cs` |
| `FlyingBulletSoundPlayer.PlaySound` | `method_1` | `BodyCamBreath.cs` |
| `Player.OnGrounded` | `method_5` | `BodyCamHit.cs` |
| tipo `LayersMaskController` | `LayerMaskClass` | `BodyCamRecoil.cs`, `BodyCamAimDot.cs`, `Plugin.cs` |

Build: `BodyCamera.csproj` passou a usar `References\` (convenção do repo, preenchida por `/compile-mod`) no lugar de `$(SptRoot)`; `.agents/scripts/compile-mod.sh` ganhou `UnityEngine.ScreenCaptureModule.dll` na lista de referências (o mod chama `ScreenCapture`).

## Conferido

- Compila contra o 4.0.13: 0 erros, 0 avisos.
- Alvos de patch e buscas por nome em texto: existem no 4.0.13 (verificado carregando o `Assembly-CSharp.dll`): `GameWorld.OnGameStarted`, `PlayerCameraController.LateUpdate`, `FirearmController.InitiateShot` / `CheckAmmo` / `WeaponOverlapping`, `Player.PlayStepSound` / `ApplyShot` / `ApplyDamageInfo`, `PhraseSpeakerClass.Play`, `AmmoCountPanel.Show(string,string)`, `ProceduralWeaponAnimation.ApplyComplexRotation` e `_currentRecoilCameraRotate`, `InputManager.Update` / `FixedUpdate`, `LayerMaskClass.HighPolyWithTerrainMask` / `HitColliderMask`, `GameWorld.GameDateTime`, `Player.PlayerBones`, `PlayerBones.RightPalm`, `Player.Fireport`, `MovementContext.PoseLevel`, `FirearmController.WeaponDirection` / `CurrentFireport` / `CurrentOperation`.
- Nomes de parâmetro que o Harmony usa (`trigger`, `damageInfo`, `fallHeight`, `__0`, `__result`) batem com os do 4.0.

## Não conferido

- Rodar no jogo: nenhum patch foi visto funcionando. Critério: `LogOutput.log` sem erro de patch e F8 abrindo em raid.
- Equivalência de comportamento de membros que existem nos dois lados com o mesmo nome (o compilador só garante tipo, não semântica).
- Se `GClass2038`, `GClass774`, `GClass2085` mudam de nome em outra build do 4.0 (valem para 4.0.13).
