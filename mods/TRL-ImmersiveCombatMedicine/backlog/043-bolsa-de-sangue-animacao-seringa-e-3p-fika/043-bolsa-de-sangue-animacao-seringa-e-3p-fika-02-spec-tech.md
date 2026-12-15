# Spec Técnica — Item 043: Trava Definitiva de Animação de Seringa + Correção 3ª Pessoa FIKA

- **Mod:** `TRL-ImmersiveCombatMedicine`
- **Arquivos impactados:**
  1. `modded-V6/Patches/Medical/BloodBagVisualPatches.cs`
  2. *(Opcional, conforme decisão do usuário entre base Salewa vs base AI-2)* `server/TRLImmersiveCombatMedicine.Server/MedicalContainersAndBloodBagMod.cs`

---

## 1. Trava Completa do Sorteio de Animação (Os 5 Pontos Exatos)

Todos os patches abaixo verificam `BloodBagVisualCore.IsBloodBag(item)` antes de agir (True Bypass para qualquer outro item):

1. **`BloodBagRandomVariantPatch` — `Item.GetRandomAnimationVariant()` (`HarmonyPrefix`):**
   - Intercepta `EFT.InventoryLogic.Item.GetRandomAnimationVariant()` na raiz (`Player.cs:7248`).
   - Se `BloodBagVisualCore.IsBloodBag(__instance)` e o item tiver `AnimationVariantsComponent` com `VariantsNumber > 1`: retorna `__result = 1; return false;`.
   - *(Se a base for AI-2 com `VariantsNumber <= 1`, retorna `0` naturalmente sem conflito!)*

2. **`BloodBagSmethod10VariantPatch` — `Player.MedsController.smethod_10` (`HarmonyPostfix`):**
   - Força `controller._animationVariant = 1` e `firearmsAnimator.SetAnimationVariant(1)` quando `VariantsNumber > 1`.

3. **`BloodBagMethod6VariantPatch` — `Player.MedsController.Class1172.method_6` (`HarmonyPostfix`):**
   - Resolvido via `[HarmonyTargetMethod]` procurando na classe interna de `Player.MedsController` o método que incrementa `int_0` / chama `SetAnimationVariant` (sem depender do nome ofuscado `Class1172` se mudar).
   - Trava `int_0 = 1`, `medsController._animationVariant = 1` e `firearmsAnimator.SetAnimationVariant(1)`.

4. **`BloodBagFikaObservedStartVariantPatch` — `CoopObservedMedsController.ObservedMedsOperation.ObservedStart` (`HarmonyPostfix`):**
   - Resolvido dinamicamente em `Fika.Core.Coop.ObservedClasses.CoopObservedMedsController+ObservedMedsOperation`.
   - Corrige o bug do FIKA na linha `133` (`UnityEngine.Random.Range(0, component.VariantsNumber)`): fixa o campo privado `animation = 1`, `observedMedsController._animationVariant = 1` e `FirearmsAnimator.SetAnimationVariant(1)`.

5. **`BloodBagFikaObservedEffectRemovedVariantPatch` — `CoopObservedMedsController.ObservedMedsOperation.HealthController_EffectRemovedEvent` (`HarmonyPostfix`):**
   - Corrige o incremento `++this.animation` na linha `158` do FIKA: força `animation = 1` e `FirearmsAnimator.SetAnimationVariant(1)`.

---

## 2. Correção Definitiva do 3D em 3ª Pessoa no FIKA (`CoopObservedMedsController`)

### 2.1. Ocultação de TODOS os LODs e `LODGroup`s do Estojo/Bandagem
Em `BloodBagVisualCore.OnSpawnPostfix(Player.MedsController meds, bool isObservedThirdPerson)`:
1. Coleta **todos** os `Renderer` em `rootGo.GetComponentsInChildren<Renderer>(true)` (excluindo os filhos de `TRL_ICM_BloodBag_Visual`):
   - Mantém visíveis apenas os renderers da seringa (`syringe`, `shpric`, `shpriz`, `needle`, `plunger`, `ampul`, `injector`, `syr`).
   - Desabilita **TODOS** os demais (`salewa_mesh`, `salewa_LOD0`, `salewa_LOD1`, `salewa_LOD2`, `bint`, `bandage`, `ai2`, etc.) e armazena a lista completa em `List<Renderer> hiddenCaseRenderers`.
2. Desabilita **todos** os `LODGroup` existentes no `rootGo` (`lod.enabled = false`) e guarda em `List<LODGroup> disabledLodGroups`, impedindo a Unity de reabilitar qualquer LOD da Salewa em 3ª pessoa por distância da câmera!
3. Em `BloodBagLiveAnchorUpdater.LateUpdate()`:
   - A cada frame, garante `r.enabled = false` para **todos** os itens em `HiddenCaseRenderers` e `lod.enabled = false` para **todos** os itens em `DisabledLodGroups`.
   - Assim, mesmo que `PlayerBody.UpdatePlayerRenders(EPointOfView.ThirdPerson)` rode depois do `Spawn`, nenhum LOD da Salewa reaparece na mão do Jogador A!
4. **Pooling limpo (`!isBloodBag`):**
   - Reabilita todos os `HiddenCaseRenderers` e todos os `DisabledLodGroups` quando o prefab do pool for reutilizado por uma Salewa/AI-2 vanilla.

### 2.2. Verificação de Hook em 3ª Pessoa + Diagnóstico
- Patchar **tanto** `CoopObservedMedsController.Spawn` **quanto** `CoopObservedMedsController.Create` (ou manter em `Spawn` com log de inicialização `[Item043] FIKA 3P hook instalado em CoopObservedMedsController.Spawn`).
- Logar **1 vez** quando um `ObservedCoopPlayer` usar Bolsa de Sangue (`[Item043] 3P Swap aplicado em {player}: hiddenRenderers={N}, disabledLODs={M}, anchor={anchorName}`) para confirmação imediata no `LogOutput.log` do Jogador B!
