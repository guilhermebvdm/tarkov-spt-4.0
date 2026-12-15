# Spec Técnica — Item 041: Migração da Base da Bolsa de Sangue para AI-2

- **Mod:** `TRL-ImmersiveCombatMedicine`
- **Arquivos impactados:**
  1. Servidor: `server/TRLImmersiveCombatMedicine.Server/MedicalContainersAndBloodBagMod.cs`
  2. Cliente: `modded-V6/Patches/Medical/BloodBagVisualPatches.cs`
  3. Versão: `TRLImmersiveCombatMedicinePlugin.cs`, `ModMetadata.cs`, `TRLImmersiveCombatMedicine.Server.csproj` (`1.30.40`)

---

## 1. Alterações no Servidor (`MedicalContainersAndBloodBagMod.cs`)

Em `RegisterBloodBag(...)`:
1. Trocar a fonte do clone de `VanillaSalewaTpl` (`544fb45d4bdc2dee738b4568`) para `VanillaAi2Tpl` (`5755356824597772cb798962`).
2. Como o AI-2 vanilla possui dimensões `1x1`, peso `0.12f` e `medUseTime = 2f`, sobrescrever explicitamente em `OverrideProperties` (e no bloco pós-clone + bloco idempotente `if (items.ContainsKey(BloodBagTpl))`):
   - `Width = 1`
   - `Height = 2`
   - `Weight = 0.8f`
   - `MedUseTime = 3f`
   - `MaxHpResource = cfg.BloodBagMaxHp` (`400`)
   - `HpResourceRate = cfg.BloodBagHealRate` (`85`)
   - `BackgroundColor = "red"`
   - `EffectsDamage = new Dictionary<DamageEffectType, EffectsDamageProperties>()`
   - `Prefab = new Prefab { Path = BloodBagBundlePath, Rcid = "" }`
3. `UsePrefab` **não** é sobrescrito — herda diretamente o `UsePrefab` nativo do AI-2 (`assets/content/weapons/usable_items/item_meds_medkit_ai2/item_meds_medkit_ai2_container.bundle`).
4. `HandbookParentId`: manter o mesmo parent do AI-2/Salewa (`5b47574386f77428ca22b335`, Medkits).

---

## 2. Alterações no Cliente (`BloodBagVisualPatches.cs`)

### 2.1. Remoção de código legado da Salewa (simplificação!)
Como o AI-2 não possui variante de bandagem nem o estado `USE TO OUT S` problemático, **remover**:
- `BloodBagForceSyringeVariantPatch` (`Player.SetInHands` / `Player.Proceed` forçando `animationVariant = 1`)
- `BloodBagContinuousMethod6LockPatch` (`ObservedMedsControllerClass.method_6`)
- `BloodBagContinuousSmethod10LockPatch` (`Player.MedsController.smethod_10`)
- `BloodBagVisualCore.OnSpawnPrefix` (não precisa mais travar `_animationVariant = 1`)
- Lógica de `CrossFadeInFixedTime("OUT TO USE S")` e `BOOL_NEXT_LIMB` dentro de `BloodBagLiveAnchorUpdater.LateUpdate()`

### 2.2. Detecção e ocultação segura do estojo do AI-2 (preservando a seringa!)
Em `BloodBagVisualCore.OnSpawnPostfix(Player.MedsController meds, bool isObservedThirdPerson)`:
1. Manter o guard de FIKA Headless na linha 1:
   `if (Application.isBatchMode || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;`
2. Identificar os renderers do `rootGo` (`GetComponentsInChildren<Renderer>(true)`), **excluindo** qualquer renderer pertencente ao próprio objeto `TRL_ICM_BloodBag_Visual`:
   - **É seringa (MANTER visível):** nome do GameObject ou material contém qualquer substring (case-insensitive): `"syringe"`, `"shpric"`, `"shpriz"`, `"needle"`, `"plunger"`, `"ampul"`, `"injector"`, `"syr"`.
   - **É estojo/tampa do AI-2 (OCULTAR):** todos os demais renderers do prefab do AI-2 (ex.: `ai2`, `medkit`, `case`, `cap`, `cover`, `box`, `lid`, etc.) vão para `List<Renderer> hiddenCaseRenderers`.
   - Log diagnóstico **1 única vez por sessão** (`_loggedAi2Renderers`) listando todos os renderers encontrados e quais foram ocultados vs. mantidos visíveis — para diagnóstico imediato caso algum sub-objeto do AI-2 tenha nome inesperado.
3. **Pooling seguro para AI-2 vanilla:**
   - Quando `!isBloodBag` (o jogador está usando um **AI-2 vanilla** reutilizando o mesmo prefab do pool):
     - Se `existingSwap != null`: desativa `existingSwap.gameObject.SetActive(false)` e reabilita todos os renderers salvos em `existingSwap.HiddenCaseRenderers` (fallback: reabilita todos os renderers do `rootGo`).
4. **Ancoragem 1ª Pessoa e 3ª Pessoa:**
   - Seleciona o primeiro renderer de `hiddenCaseRenderers` como `primaryCaseRenderer` (calculando `caseLocalCenter`, `caseLocalSize`, `caseRootBone` via `SkinnedMeshRenderer.rootBone` ou `transform`).
   - **1ª Pessoa:** ancora em `FindLeftPalmBone(...)` (palma esquerda `HumanLPalm`) com `CalibratedPosOffset` / `CalibratedRotOffset` + sliders F12 (`ConfigBloodBagPosX/Y/Z`, `RotX/Y/Z`, `Scale`).
   - **3ª Pessoa (FIKA `CoopObservedMedsController.Spawn`):** ancora diretamente em `caseRootBone` (osso do estojo do AI-2) sem offsets de 1ª pessoa, mantendo cravado na mão do personagem observado!
5. **`BloodBagLiveAnchorUpdater.LateUpdate()` simplificado:**
   - Apenas monitora `OwnerRootGo.activeInHierarchy`, mantém `HiddenCaseRenderers` desabilitados enquanto ativo e aplica `BaseLocalPos`/`BaseLocalEuler`/`BaseScale` (+ offsets F12 em 1ª pessoa).

### 2.3. Física de Drop
- `BloodBagLootPhysicsPatch` (`GameWorld.CreateLootWithRigidbody`) permanece **100% intacto**.
