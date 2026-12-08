# 006 — walkie-talkie-radio-hideout — Review Técnica 01

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Spec revisada:** [006-walkie-talkie-radio-hideout-02-spec-tech.md](./006-walkie-talkie-radio-hideout-02-spec-tech.md)
- **Data:** 2026-12-07
- **Resultado:** 1 🔴 bloqueador · 2 🟡 melhorias · 1 🟢 observação → **Requer ajuste na spec antes de codar**

---

## Achados

### PA-01-01 🔴 — Prop 3D pode ficar visível colado no guarda-mão da arma quando `SetCompassState(true)` não ativa ou é cancelado pelo EFT

- **Categoria:** B (Comportamento / State Machine do EFT)
- **Evidência:**
  - `Player.cs:3740-3743`: na operação base de `FirearmController`, `SetFirearmCompassState(bool)` é no-op (`method_0()`). Apenas a operação Idle (`GClass2037`, `Player.cs:5582-5596`) realmente atribui `FirearmController_0.CompassState.Value = active`.
  - `Player.cs:17875-17881`: durante sprint, recarga, cura ou abertura de inventário, o EFT dispara `OnCanUsePropChanged(false)` → `SetCompassState(false)`, baixando a mão esquerda automaticamente mesmo que o jogador continue segurando o PTT.
- **Problema na spec:** A seção 2.4 verifica `CanChangeCompassState(true)` e chama `SetCompassState(true)`, mas não checa se `handsController.CurrentCompassState` **efetivamente** virou `true` antes de chamar `_radioPropInstance.SetActive(true)`, nem monitora no `Update()` se `CurrentCompassState` caiu para `false` durante o hold.
- **Correção exigida:**
  1. Só ativar `_radioPropInstance.SetActive(true)` e `_isRaised = true` quando `handsController.CurrentCompassState == true` após `handsController.SetCompassState(true)`.
  2. No `Update()`, se `_isRaised` e `handsController == null || !handsController.CurrentCompassState`, ocultar imediatamente `_radioPropInstance.SetActive(false)` e resetar `_isRaised = false` (mantendo o áudio do PTT ativo; assim que a mão puder subir novamente, o próximo tick de `SetRadioRaised(true)` reergue).

---

### PA-01-02 🟡 — `PreviewPivot.pivotPosition = Vector3.zero` pode descentrar o modelo no Inspecionar

- **Categoria:** B (Visual / UI)
- **Evidência:** `WeaponPreview.cs:284-293`. Sem `PreviewPivot`, o EFT centraliza o objeto por `GetBounds(itemGameObject).center`. Com `PreviewPivot`, o EFT usa `itemGameObject.transform.localPosition = -component.pivotPosition`.
- **Problema na spec:** Fixar `pivotPosition = Vector3.zero` pode deslocar verticalmente o R-12 no Inspecionar caso o pivô do FBX esteja na base e não no centro geométrico.
- **Correção sugerida:** Chamar `pivot.AutoAdjustPivot()` (`PreviewPivot.cs:48-51`, que executa `pivotPosition = WeaponPreview.GetBounds(base.gameObject).center`) no momento da criação do `PreviewPivot` (ou garantir que o objeto esteja ativo/com renderers mensuráveis ao calcular o bounds).

---

### PA-01-03 🟡 — `WalkieTalkiePreviewPivotPatch` em `method_2` roda também quando o item volta do pool

- **Categoria:** C (Performance / Hot path)
- **Evidência:** `PoolManagerClass.cs:866-875`. `method_2` é chamado em todo `PopOrCreate` do pool (armas, munição, loot, granadas).
- **Análise:** O filtro `string.Equals(resourceKey.path, WalkieTalkieBundlePath, StringComparison.OrdinalIgnoreCase)` é O(1) e zero-alloc, e falha no primeiro caractere na quase totalidade dos bundles do jogo (`"assets/..."` vs `"item_r12_..."`). Ainda assim, adicionar guarda `if (__result == null || resourceKey == null || string.IsNullOrEmpty(resourceKey.path)) return;` e checar `if (__result.TryGetComponent<PreviewPivot>(out _)) return;` garante custo mínimo absoluto quando o próprio R-12 é reutilizado do pool.

---

### PA-01-04 🟢 — Interação com `RadioCalibrateRaised` no F12

- **Categoria:** A (UX / Consistência)
- **Nota:** Com a regra do `PA-01-01`, o modo `Keep Radio Raised (Calibrate)` no F12 também respeitará `CanChangeCompassState(true)` e só exibirá o prop quando o jogador estiver com a mão livre/idle (ex.: parado com a arma na mão), evitando o rádio flutuando durante sprint/recarga.

---

## Veredito

Resolver **PA-01-01 🔴**, **PA-01-02 🟡** e **PA-01-03 🟡** na `02-spec-tech.md` antes de iniciar `/code-mod`.
