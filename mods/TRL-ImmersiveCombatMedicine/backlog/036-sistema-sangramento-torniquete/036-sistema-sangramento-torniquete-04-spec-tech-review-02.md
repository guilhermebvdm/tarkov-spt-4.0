# 036 — Spec Técnica Review 02 (Auditoria da Fase D: Medkits como Hemostático + UX de Inventário do Torniquete)

> **Alvo:** [036-sistema-sangramento-torniquete-02-spec-tech.md](./036-sistema-sangramento-torniquete-02-spec-tech.md) (Seção 5 — Fase D)
> **Codebase auditado:** `mods/TRL-ImmersiveCombatMedicine/modded-V6` (v1.29.1) + `references/eft-decompiled/Assembly-CSharp`
> **Objetivo da review:** Validar todos os ganchos de UI (`ItemView`, `GridItemView`, `ContextInteractionsAbstractClass`, `InteractionButtonsContainer`, `GClass3009-1`) e o comportamento de Medkits + Hemostático antes de codar a `v1.30.0`, evitando armadilhas de UI e regressões no True Bypass / coop.

---

## 1. Achados da Review Técnica (Fase D)

### 🔴 REV-02-01 — Duplo clique e botão direito bloqueados por `HasPartsToApply` quando `IsItemInUse == true`
- **Causa raiz validada no `Assembly-CSharp`:**
  - `ItemView.OnClick` (`ItemView.cs:1086`) executa `newContextInteractions.ExecuteInteraction(EItemInfoButton.Use)`.
  - `ItemInfoInteractionsAbstractClass<T>.ExecuteInteraction` (`ItemInfoInteractionsAbstractClass-1.cs:202`) e `InteractionButtonsContainer.method_2` (`InteractionButtonsContainer.cs:490`) validam `IsInteractive(EItemInfoButton.Use)`.
  - `ContextInteractionSwitcherClass.IsInteractive(EItemInfoButton.Use)` (`ContextInteractionSwitcherClass.cs:604`) chama `IHealthController.HasPartsToApply(Item_0_1)`.
  - `GClass3009<GClass3008>.HasPartsToApply(Item)` (`GClass3009-1.cs:1208`) chama `method_8(...)` / `method_7`, onde `CanApplyItemBleedingPatch` retorna `false` para qualquer torniquete com `TourniquetManager.IsItemInUse(item) == true`.
  - **Consequência se não patchear:** o botão no menu direito ficaria cinza/desabilitado e o duplo clique falharia silenciosamente em vez de remover o torniquete!
- **Resolução aprovada na spec:** Adicionar `[HarmonyPostfix]` em `GClass3009<GClass3008>.HasPartsToApply(Item item)` retornando `SuccessfulResult.New` quando `IsRealisticBleedingActive && IsTourniquetItem(item) && IsItemInUse(item)` para o `MainPlayer` em raid, **mantendo** `CanApplyItemBleedingPatch` retornando `false` (para impedir re-aplicação ou uso como torniquete reserva pelo menu/atalho).

### 🔴 REV-02-02 — `RemoveError != null` derrubava a opacidade para `0.6f` e `GridItemView.UpdateInfo` resetava a cor
- **Causa raiz validada no `Assembly-CSharp`:**
  - `TourniquetInventoryLockPatch` faz `TraderControllerClass.CheckItemAction` retornar `GClass1561`, populando `ItemView.RemoveError` (`ItemView.cs:722`).
  - Por padrão, `ItemView.Transparency` (`ItemView.cs:500-512`) combina `IsDisabledDrag` e `RemoveError` reduzindo `CanvasGroup.alpha` para `minAlpha = 0.6f` — o que deixaria o item **semitransparente**, violando a decisão do usuário (*"sem piscar, sem opacidade, apenas um background vermelho"*).
  - Além disso, `GridItemView.UpdateInfo()` (`GridItemView.cs:1147,1162`) redefine `BackgroundColor = OriginalBackgroundColor` e chama `UpdateColor()`.
- **Resolução aprovada na spec:**
  1. `[HarmonyPostfix]` no getter `ItemView.Transparency` (`ItemView.cs:500`): quando `IsRealisticBleedingActive && IsItemInUse(__instance.Item)`, força `minAlpha = 1f` (via `BindableStateClass<float>(1f)` ou override do resultado para `1f`), mantendo `RemoveError != null` ativo apenas para impedir drag/drop/descarte.
  2. `[HarmonyPostfix]` em `ItemView.UpdateColor()` (`ItemView.cs:980`): força `ColorPanel.color` para vermelho sólido dedicado (`new Color32(180, 28, 28, 220)`) enquanto `IsItemInUse(Item)` for `true`, sem piscar `Animator` e sem tingir `MainImage`.
  3. Tracking fraco de `ItemView` ativos para chamar `UpdateColor()` + `UpdateRemoveError()` imediatamente no `Apply`, `Remove` e no cleanup do True Bypass (`SettingChanged`).

### 🟠 REV-02-03 — Método genérico aberto `InteractionButtonsContainer.method_2<T>` exige `TargetMethod` fechado
- **Causa raiz validada no `Assembly-CSharp`:**
  - Em `InteractionButtonsContainer.cs:475`, `method_2<T>(T interaction, ...)` é um método genérico (`where T : struct, Enum`). Um `[HarmonyPatch(typeof(InteractionButtonsContainer), "method_2")]` sem `TargetMethod()` falharia ou não aplicaria em genéricos abertos no HarmonyX.
- **Resolução aprovada na spec:** Usar `[HarmonyPatch]` com `TargetMethod()` retornando `AccessTools.Method(typeof(InteractionButtonsContainer), "method_2")?.MakeGenericMethod(typeof(EItemInfoButton))` e alterar `ref string caption` somente quando `interaction == EItemInfoButton.Use` e `contextInteractions is ContextInteractionsAbstractClass ctx` com `TourniquetManager.IsItemInUse(ctx.Item_0)`. O duplo clique e o clique do menu direito continuam convergindo num único `[HarmonyPrefix]` em `ContextInteractionsAbstractClass.ExecuteInteractionInternal(EItemInfoButton)`.

### 🟠 REV-02-04 — Medkit NÃO deve virar animação composta quando só está curando HP / `LightBleeding` / Fratura
- **Causa raiz validada em `BleedingPhaseCPatches.cs` e `ActiveHealthController.cs:4231`:**
  - Na `v1.29.1`, `HemostaticMedEffectDurationPatch` (`BleedingPhaseCPatches.cs:310`) e `HemostaticImmersionDriver.Tick` (`L118`) filtravam apenas por `IsHemostaticItem(item)`, que exclui Medkits (`HealAmount > 0`).
  - Se liberarmos para qualquer `MedKitItemClass` com `StopsHeavyBleed == true`, uma Salewa/IFAK usada só para recuperar 20 de HP no braço (sem `HeavyBleeding`) rodaria a animação de seringa + bandagem de ~6s por engano.
- **Resolução aprovada na spec:** Na Fase D, `MedKitItemClass` só estende `WorkStateTime` e entra no `HemostaticImmersionDriver` se, no `DoMedEffect`, o `MedEffect` criado tiver `BodyPart` com `HeavyBleeding` ativa **e** `MedKitComponent.HpResource >= stats.HeavyBleedCost` (rastreando a instância do `MedEffect` / controlador ativo para evitar falso positivo em cura simples de HP).

### 🟡 REV-02-05 — Limpeza e compatibilidade do ramo `fromMedkit` após retirar torniquete de Medkits
- **Causa raiz validada no código atual (`modded-V6`):**
  - Com Medkits tratando `HeavyBleeding` como hemostático:
    - O ramo `MedKitComponent` em `MedEffectResidueBleedingPatch.Prefix` (`RealisticBleedingPatches.cs:418-431`) é **removido**.
    - `MedicalLogic.cs:138` (cura de aliado local com Medkit/Hemostático) passa a chamar `TourniquetManager.MarkWoundTreated(patient.ProfileId, target)` caso remova `HeavyBleeding` de um jogador não-IA que já estivesse com torniquete no membro.
    - O parâmetro `fromMedkit` no `TourniquetManager.Apply` só sobra para o pacote de rede coop (`BandAidNetworkHandler.cs:528` quando um aliado aplica torniquete em paciente remoto sem item local no inventário do paciente). Deve ser documentado/renomeado para `fromRemoteAlly` para não deixar semântica obsoleta de Medkit nem quebrar o wire coop.

---

## 2. Veredito da Review 02
- **Status:** Achados **REV-02-01 a REV-02-05** validados no `Assembly-CSharp` e `modded-V6`, incorporados na Seção 5 de [036-sistema-sangramento-torniquete-02-spec-tech.md](./036-sistema-sangramento-torniquete-02-spec-tech.md).
- **Bloqueadores restantes:** Nenhum. Fase D pronta para implementação no `modded-V6` (`v1.30.0`) assim que você autorizar.
