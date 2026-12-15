# 036 — Novo Sistema de Resolução de Sangramento e Ciclo de Vida do Torniquete (Spec Técnica)

> **Spec Funcional:** [036-sistema-sangramento-torniquete-01-spec.md](./036-sistema-sangramento-torniquete-01-spec.md)
> **Workspace alvo:** `mods/TRL-ImmersiveCombatMedicine/modded-V6` (v1.26.0 → futuro fork/bump ao implementar)
> **Fontes validadas:** `references/eft-decompiled/Assembly-CSharp` (EFT 0.16.9 / SPT 4.0) e `mods/FIKA/modded-V4` (v2.10.8)

---

## 1. Arquitetura e Estratégia em Fases

Por diretriz da memória do ICM (`memory/sessions.md` — área de animação/prefab de cura é frágil), o Item `036` é dividido em **3 fases incrementais** independentes, permitindo validar cada camada em raid antes de avançar para a próxima:

- **Fase A — Núcleo Mecânico, HUD Piscando, Atalho `4`–`0` e Isquemia/Reperfusão** *(risco baixo; não altera state machine de `ObservedMedsControllerClass`)*
- **Fase B — Imersão da Cirurgia (velocidade + gritos de agonia + cargas CMS)** *(risco baixo/médio)*
- **Fase C — Animação Composta do Hemostático** *(implementada em `v1.29.1` via swap in-place seringa → bandagem no mesmo `MedsController`)*
- **Fase D — Medkits como Hemostático (sem Torniquete) e UX de Inventário do Torniquete** *(pendente de implementação — remover aplicação de torniquete nos Medkits fazendo-os agir como hemostático em `HeavyBleeding` + fundo vermelho sólido + duplo clique/clique direito no inventário)*

---

## 2. Mapeamento Exato no `Assembly-CSharp` (Fase A)

### 2.0 True Bypass no F12 (`ConfigRealisticBleedingEnabled`)
- Novo `ConfigEntry<bool>` no menu F12 (BepInEx) controlando **todo** o módulo do Item 036.
- **Contrato de True Bypass:** quando `false`, **todos** os patches e loops do Item 036 (`Bleeding.RegularUpdate`, `CanApplyItem`, `MedEffect.Residue`, `EffectIcon.Show`, `SetQuickSlotItem`/`TranslateCommand`, `TraderControllerClass.CheckItemAction`, `TourniquetManager.Update`, `BandAidUI` ícone de torniquete, Fase B e Fase C) dão early-return na primeira linha — comportamento 100% idêntico ao vanilla (sem desativação parcial).
- **Transição em runtime (`SettingChanged` — REV-01-03):** ao desligar o toggle no meio da raid, executa `TourniquetManager.ClearAllAndRestoreIcons()`, liberando imediatamente quaisquer itens travados no inventário e restaurando os ícones do HUD para o estado padrão.

### 2.0.1 Alinhamento com Código Legado Inerte e Limpeza de Código Morto (REV-01-01, REV-01-02, REV-01-04)
Para evitar código morto ou duplicação sobre a tentativa anterior de torniquete já presente no `modded-V6`:
- **Reescrever in-place:** `Patches/Medical/TourniquetManager.cs` (hoje 100% inerte — `MonoBehaviour` nunca instanciado, dicionário sem `profileId`, dano já aos 30s e constante morta `MAX_DURATION = 300f`). Descartar integralmente o modelo antigo de dano imediato a 30s e evoluir para classe estática + tick único no loop principal do plugin (eliminando `Instance == null`).
- **Remover código morto/comentado:**
  - `Patches/Medical/MedicalLogic.cs`: remover bloco comentado L123–125 e o método privado morto `ApplyTourniquet` (L325–360).
  - `Patches/Medical/BandAidNetworkHandler.cs`: remover bloco comentado L513–522 e substituir pela integração com `TourniquetManager` v2 (gateado por True Bypass).
- **Reaproveitar e alinhar:**
  - `Helpers/ItemDatabase.cs` (`ItemStats.IsTourniquet` em `Esmarch` e `CAT`): manter intacto.
  - `Patches/Medical/BandAidUI.cs` (`_sprTourniquet` já carregado em L31/L277): reativar L1212–1213 usando `TourniquetManager.HasTourniquet(patient.ProfileId, part)` com gate de True Bypass.
  - `Patches/Medical/MedicLocale.cs` (L39–44, L77–82, L112–117): reaproveitar as 6 chaves EN/PT existentes, ajustando `TourniquetRemoved` para diferenciar torniquete físico vs Medkit e adicionando chaves para bloqueio em tronco/cabeça e intoxicação de reperfusão.
  - `Patches/Medical/BandAidController.cs` (L595, L992) e `Patches/Medical/MedicalLogic.cs` (L552): quando `ConfigRealisticBleedingEnabled == true`, não consumir/descartar o torniquete físico como item de uso único (mantê-lo travado em uso até remoção ou fim do vínculo).

### 2.1 Estado do Torniquete por Jogador e Membro (`TourniquetManager` v2)
- Substituir o dicionário legado `Dictionary<EBodyPart, TourniquetData>` em `Patches/Medical/TourniquetManager.cs` por chave composta `(string profileId, EBodyPart bodyPart)` (resolve também `[P-9.2]`).
- **Gate de escopo:** `if (player == null || player.IsAI) return;` — bots nunca entram no sistema.
- **Membros válidos:** `LeftArm`, `RightArm`, `LeftLeg`, `RightLeg` (`IsPeripheralLimb(EBodyPart)`).
- Campos em `TourniquetState`:
  - `float AppliedAt` (tempo de raid / `Time.time`)
  - `Item SourceItem` (`null` se originado de Medkit — anti-exploit)
  - `string SourceItemId` (para trava de inventário e restauração)
  - `bool WarningSent`
  - `bool InCriticalIschemia` (marca que a remoção deve disparar `Intoxication`)
  - `bool WoundTreated` (marcado `true` após hemostático ou cirurgia no membro garroteado)

### 2.2 Contenção e Aceleração de Sangramento (`Bleeding.RegularUpdate`)
- **Alvo:** `ActiveHealthController.Bleeding.RegularUpdate(float deltaTime)` (`ActiveHealthController.cs:921-935`).
- **`[HarmonyPrefix]`:**
  1. Resolve `ownerPlayer` via `HealthController` (apenas jogadores não-IA).
  2. Se `TourniquetManager.HasTourniquet(ownerPlayer.ProfileId, __instance.BodyPart)`:
     - **Retorna `false`** → o efeito `HeavyBleeding` (ou `LightBleeding` pós-cirurgia) continua registrado no `HealthController`, **sem drenar HP (`method_5`) nem Energia (`method_6`)**.
     - Ao remover o torniquete sem curar a ferida, o `Prefix` deixa de bloquear e o sangramento retoma imediatamente no próximo tick.
  3. Caso contrário, se `__instance` é `HeavyBleeding`, `IsPeripheralLimb(__instance.BodyPart)` e o jogador está em cirurgia ativa sobre esse membro (`HandsController is Player.MedsController` com `IsSurgery`):
     - `deltaTime *= ConfigSurgeryNoTourniquetBleedMult.Value;` (default `2.0f`).

### 2.3 Aplicação do Torniquete, Cirurgia em `HeavyBleeding` e Remoção (`MedEffect.Residue` / `CanApplyItem`)
- **Alvo 1 — `ActiveHealthController.CanApplyItem(Item item, EBodyPart bodyPart)`:**
  - **Torniquete em tronco/cabeça:** se `IsTourniquet(item)` e `!IsPeripheralLimb(bodyPart)` → retorna `false` (bloqueia aplicação em cabeça, tórax e estômago).
  - **Torniquete em membro já garroteado:** se `HasTourniquet(profileId, bodyPart)` → retorna `false` (elimina torniquetes duplicados no mesmo membro).
  - **CMS / Surv12 em sangramento pesado:** se `IsSurgery(item)` e o membro tem `HeavyBleeding` ativo (mesmo com HP > 0, não zerado) → permite (`return true`).
- **Alvo 2 — `ActiveHealthController.MedEffect.Residue()` (`ActiveHealthController.cs:1863-1927`):**
  - **Torniquete físico (`CAT` / `Esmarch`) ou Medkit tratando `HeavyBleeding` em braço/perna:**
    - Em vez de remover `HeavyBleeding` via `method_16<HeavyBleeding>(bodyPart)`, intercepta e chama `TourniquetManager.Apply(player, bodyPart, medItem, fromMedkit)`.
    - Dispara som de dor nativo (`player.Speaker?.Play(EPhraseTrigger.HurtHeavy, ...)` — ou `OnAgony`).
    - Se for torniquete físico (`!fromMedkit`), **não consome/destrói** o item — marca-o como `"Em uso / Aplicado"` no `TourniquetManager` (preservando o item no bolso e o bind `4`–`0`).
  - **Hemostático (`CALOK-B`, etc.) em `HeavyBleeding`:**
    - Deixa `method_16<HeavyBleeding>(bodyPart)` remover o efeito normalmente (limpo, **sem** gerar `LightBleeding`).
    - Marca `TourniquetManager.MarkWoundTreated(profileId, bodyPart)` (se havia torniquete, ele agora pode ser removido sem reabrir sangramento).
  - **Cirurgia (`CMS` / `Surv12`) em membro com `HeavyBleeding`:**
    - Remove `HeavyBleeding` via `method_16<HeavyBleeding>(bodyPart)` (e restaura membro se estava zerado);
    - Chama `HealthController.DoBleed<LightBleeding>(bodyPart)` (`ActiveHealthController.cs:4066`):
      - Se houver torniquete ativo no membro, o `LightBleeding` já entra contido (`RegularUpdate` bloqueado) e piscando; ao remover o torniquete, começa a agir exigindo bandagem.
      - Se não houver torniquete (ex.: tronco/cabeça ou cirurgia sem torniquete), o `LightBleeding` já entra ativo exigindo bandagem.
    - Marca `TourniquetManager.MarkWoundTreated(profileId, bodyPart)`.

### 2.4 Ícone Piscando no HUD de Saúde (`EffectIcon.Show`)
- **Alvo:** `EFT.UI.EffectIcon.Show(GClass3056 variation, SimpleTooltip tooltip, bool blinking)` (`EFT.UI/EffectIcon.cs:83-95`).
- O EFT **já possui suporte nativo** de piscar (`bool blinking` + coroutine interna no `EffectIcon`)!
- **`[HarmonyPrefix]`:**
  - Se `variation` corresponde a `HeavyBleeding` ou `LightBleeding` em um `BodyPart` que possui torniquete ativo no `TourniquetManager` para o `MainPlayer`:
    - Seta `blinking = true;` (e, quando o torniquete é removido, dispara refresh do ícone para `blinking = false`).
- **Risco:** mínimo (somente UI local do `MainPlayer`).

### 2.5 Atalho Nativo `4`–`0` (`Release` = Aplicar / `Hold ~3s` = Remover) e Trava de Inventário
- **Trava de inventário (`TraderControllerClass.CheckItemAction`, `TraderControllerClass.cs:1098`):**
  - Reusa exatamente o mesmo padrão já implementado em `FaintedLootGuard.cs` (`modded-V6`): se `TourniquetManager.IsItemInUse(item)` → retorna `new GClass1561(item, GClass3380.GetRootItem(__instance.ParentItem))`, impedindo dropar/mover/vender o torniquete enquanto ele está preso no membro (mas mantendo-o visível e bindado no slot `4`–`0`).
- **Interceptação do atalho `4`–`0` (`Player.SetQuickSlotItem`, `Player.cs:31860` + `GamePlayerOwner.TranslateCommand`):**
  - Detecta o pressionamento da tecla correspondente ao `EBoundItem` (`Item4`..`Item0`) cujo item bindado é um torniquete:
    - **Soltou rápido (`< 3s` — `Release`):** fluxo de **aplicação**. Se o item do slot já estiver em uso, procura automaticamente outro torniquete livre no inventário (`rig`/`bolsos`/`mochila`) e aplica no membro com `HeavyBleeding` sem torniquete.
    - **Segurou por `>= 3s` (`Hold`, configurável no F12):** fluxo de **remoção**. Seleciona o torniquete alvo (prioridade: `WoundTreated == true` primeiro; em empate, menor `AppliedAt` / mais antigo) e executa `TourniquetManager.Remove(player, bodyPart)`.
- **Fallback no Menu de Saúde:** botão direito no membro garroteado (e via examinador de aliado no `BandAidController`) chama o mesmo `TourniquetManager.Remove(...)`.

### 2.6 Isquemia, Necrose e Reperfusão Tóxica (`Intoxication`)
*(Substitui integralmente o modelo legado do `TourniquetManager.cs` antigo, que punia com 5 HP a cada 30s desde o início sem janela segura e tinha a constante morta `MAX_DURATION = 300f`.)*

Loop em `TourniquetManager.Tick()` (apenas para `MainPlayer` — autoridade dono-only, gateado por `ConfigRealisticBleedingEnabled`):
- `elapsed = Time.time - state.AppliedAt`
- **Fase 1 — Janela segura (`elapsed < ConfigIschemiaStartSeconds`, default `180f` = 3 min):** 0 dano de isquemia; remoção limpa sem toxina.
- **Fase 2 — Isquemia progressiva → Necrose (`elapsed >= ConfigIschemiaStartSeconds`):**
  - Na entrada da fase: envia notificação de aviso (`TourniquetNecrosisWarning`) + som de dor (1× via `WarningSent`) e marca `state.InCriticalIschemia = true`;
  - A cada `ConfigIschemiaTickInterval` (ex.: `15s`–`30s`, configurável): aplica dano gradual no membro (`ActiveHealthController.ApplyDamage(bodyPart, dmgPerTick, ...)`). Ao zerar o membro (**necrose**), dispara notificação `TourniquetDestroyed`.
- **Fase 3 — Reperfusão tóxica (`TourniquetManager.Remove`):**
  - Se `state.InCriticalIschemia == true`: chama `player.ActiveHealthController.DoIntoxication()` (`ActiveHealthController.cs:4076`) — aplica `Intoxication` nativa (dor + filtro visual de veneno + dano periódico em todos os membros, sem drenar energia/hidratação, curável com `Augmentin` ou `xTG-12`) e exibe notificação de reperfusão tóxica.
  - Libera `SourceItem` (se `!fromMedkit`, volta a ficar disponível no próprio slot `4`–`0`; se veio de Medkit, apenas libera o membro).

### 2.7 Sincronização Coop (Fika)
- Estado do torniquete é autoritativo no dono (`MainPlayer`); para que um aliado médico veja o torniquete no examinador do ICM (ou remova um torniquete do aliado), adicionar um subpacote/campo no canal isolado `BandAidNetworkHandler` (com stub legado se alterar wire format, seguindo `AP-11` da memória do ICM).

---

## 3. Fase B — Imersão da Cirurgia (Velocidade, Voz e Cargas)
- **Velocidade da animação:** `FirearmsAnimator.SetUseTimeMultiplier(mult)` (já usado em `MedicHealPatch.cs:503`), reduzindo velocidade (ex.: `0.6f`–`0.75f`, configurável) — com opção de desacelerar especificamente na janela da fase 2 (extração do projétil).
- **Gritos de agonia:** disparar `player.Speaker?.Play(EPhraseTrigger.OnAgony, ...)` na janela da fase 2 se `!player.HealthController.IsOnPainkillers` (ou configurável).
- **Cargas do CMS:** ajuste opcional de `MaxHpResource` do CMS (ex.: `5` ou `6`) via config/patch de template ou no servidor SPT.

---

## 4. Fase C — Animação Composta do Hemostático e Bundle/Animação dos Medkits (Alto Risco — Spike Prévio)
> [!WARNING]
> Conforme lição histórica do ICM (`memory/sessions.md` Sessão 13), criar `Process<>` encadeados ou manipular `ObservedMedsControllerClass` durante transições de mãos é a principal fonte de trava de mãos.

1. **Hemostático composto (seringa → bandagem + grito de dor):**
   - **Abordagem segura (recomendada no spike):** em vez de encadear dois `SetInHands` (dois `Process<>` consecutivos, alto risco de colisão), avaliar desacelerar `SetUseTimeMultiplier` ou só disparar a animação de bandagem **no callback confirmado** do 1º `MedsController` se o jogador não tiver cancelado/morrido.
   - **Áudio de dor no preenchimento (packing):** ao iniciar a etapa de bandagem (simulando enfiar gaze/estopa no ferimento), disparar `player.Speaker?.Play(EPhraseTrigger.OnAgony / HurtHeavy, ...)` (respeitando `ConfigTourniquetPainVoiceEnabled` / analgésico).
2. ~~Medkits trocando bundle/animação em `HeavyBleeding`~~ *(Revogado pela Fase D — Medkits deixam de tratar `HeavyBleeding` completamente).*

---

## 5. Fase D — Medkits como Hemostático (sem Torniquete) e UX de Inventário do Torniquete

### 5.1 Medkits tratam `HeavyBleeding` sempre como Hemostático (sem aplicar Torniquete)
- **Remoção do ramo de torniquete em Medkits (`MedEffectResidueBleedingPatch`, `RealisticBleedingPatches.cs:418-431`):**
  - Remover o bloco `MedKitComponent` no `Prefix` que aplicava `TourniquetManager.Apply(..., fromMedkit: true)`. Quando `IsRealisticBleedingActive` está ligado, o `Residue()` vanilla roda normalmente para `MedKitItemClass`, removendo `HeavyBleeding` de forma limpa (sem gerar `LightBleeding`) e debitando `HeavyBleedCost` da carga original do MedKit.
  - No `Postfix` (`MedEffectResidueBleedingPatch` + `MedicalLogic.cs:138`), chamar `TourniquetManager.MarkWoundTreated(patient.ProfileId, bodyPart)` também para MedKit que removeu `HeavyBleeding` (caso o membro estivesse garroteado antes do Medkit).
  - Ajustar `fromMedkit` em `TourniquetManager`: Medkits não geram mais torniquete; manter compatibilidade apenas caso exista aplicação remota via `BandAidNetworkHandler.cs:528` (renomear semanticamente ou separar `fromRemoteAlly` para não confundir com Medkit).
- **Bundle/animação de Medkits tratando `HeavyBleeding` (`BleedingPhaseCPatches.cs`):**
  - Em `MedkitHeavyBleedPrefabSwapPatch` (`PoolManagerClass.CreateItemUsablePrefabAsync`): remover o cálculo de `wantTourniquet` (`L280-284`) e passar **sempre** `wantTourniquet: false` (`CALOK-B` prefab) em qualquer parte do corpo quando o MedKit vai tratar `HeavyBleeding` (com fallback silencioso para o prefab original caso o bundle do CALOK-B não esteja no pool).
  - Em `HemostaticMedEffectDurationPatch` (`DoMedEffect` Postfix) e `HemostaticImmersionDriver`: estender o fluxo composto (seringa `1.0x` ~2.6s → swap in-place para `Aseptic Bandage` + `EPhraseTrigger.OnAgony`) para `MedKitItemClass` **somente quando** o `MedEffect` criado em `DoMedEffect` for para uma `BodyPart` que possui `HeavyBleeding` ativa e o Medkit tiver `StopsHeavyBleed && medKit.HpResource >= stats.HeavyBleedCost`. Caso contrário (ex.: Medkit apenas curando HP, `LightBleeding` ou `Fracture`), mantém velocidade e animação 100% originais do MedKit!

### 5.2 UX de Inventário do Torniquete em Uso (`ItemView` + Menu de Contexto + Duplo Clique)
Todos os pontos abaixo são gateados por `TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive`:

- **1. Fundo vermelho sólido (sem piscar e sem opacidade) no inventário e barra `4`–`0` (`ItemView.UpdateColor()`, `ItemView.cs:978-980`, `ItemView.Transparency`, `ItemView.cs:500-512` e `GridItemView.UpdateInfo()`, `GridItemView.cs:1145-1163`):**
  - Registrar as instâncias ativas de `ItemView` (fraco/limpo, cobrindo `GridItemView` do inventário e `QuickSlotItemView` dos atalhos `4`–`0`) e aplicar:
    - `[HarmonyPostfix]` em `ItemView.UpdateColor()`: quando `TourniquetManager.IsItemInUse(__instance.Item)` for `true`, força `ColorPanel.color` para **vermelho sólido** dedicado (ex.: `new Color32(180, 28, 28, 220)`), mantendo `MainImage.color = Color.white` e sem acionar `Animator` para piscar;
    - `[HarmonyPostfix]` no getter `ItemView.Transparency` (`ItemView.cs:500-512`, ou método gerado `method_0`): enquanto `IsItemInUse(Item)` for `true`, mantém `alpha = 1f` (evita que `RemoveError != null` do `CheckItemAction` deixe o item com opacidade `0.6f`, preservando `RemoveError` só para travar o arraste/descarte).
  - Ao aplicar ou remover um torniquete (`TourniquetManager.Apply` / `Remove` / `ClearAllAndRestoreIcons`), chamar `TourniquetManager.RefreshTrackedItemViews()` para atualizar `UpdateColor()` e `UpdateRemoveError()` imediatamente com o inventário aberto ou fechado.

- **2. Desbloqueio da interação `EItemInfoButton.Use` para torniquete travado (`GClass3009-1.cs:1189`):**
  - Na cadeia nativa, tanto o duplo clique (`ItemView.OnClick`, `ItemView.cs:1086`) quanto o menu direito (`ContextInteractionSwitcherClass.IsInteractive(EItemInfoButton.Use)`, `ContextInteractionSwitcherClass.cs:604`) validam `IHealthController.HasPartsToApply(item)` (`GClass3009<GClass3008>.HasPartsToApply`).
  - Como `CanApplyItemBleedingPatch` retorna `false` para torniquete já em uso, adicionar `[HarmonyPostfix]` em `GClass3009<GClass3008>.HasPartsToApply(Item item)`: se `IsTourniquetItem(item) && IsItemInUse(item)` e pertencer ao `MainPlayer` em raid, retornar `SuccessfulResult.New` para que o botão continue clicável e o duplo clique chegue em `ExecuteInteractionInternal`.
  - *(Nota de segurança)*: manter `CanApplyItemBleedingPatch` retornando `false` quando `IsItemInUse(item)`, evitando que atalhos ou auto-cura tentem re-aplicar um torniquete já em uso.

- **3. Interceptação unificada do duplo clique e clique no menu direito (`ContextInteractionsAbstractClass.ExecuteInteractionInternal`, `ContextInteractionsAbstractClass.cs:190,215`):**
  - Tanto o duplo clique (`ItemView.OnClick` → `newContextInteractions.ExecuteInteraction(EItemInfoButton.Use)`) quanto o botão do menu de contexto (`InteractionButtonsContainer.method_2` → `contextInteractions.ExecuteInteraction(interaction)`) convergem em `ContextInteractionsAbstractClass.ExecuteInteractionInternal(EItemInfoButton)`.
  - **`[HarmonyPrefix]` em `ExecuteInteractionInternal(EItemInfoButton interaction)`:** se `interaction == EItemInfoButton.Use`, `__instance.Item_0 != null` e `TourniquetManager.TryGetAppliedBodyPartByItem(mainPlayer.ProfileId, __instance.Item_0, out var appliedPart)`:
    - Chama `TourniquetManager.Remove(localPlayer, appliedPart)` diretamente, fecha o menu (`__instance.Action_6?.Invoke();`) e retorna `false` (não inicia `UseItem` / animação de aplicar).

- **4. Troca do rótulo `Usar` → `Remover` no menu direito (`InteractionButtonsContainer.method_2`, `InteractionButtonsContainer.cs:475`):**
  - `InteractionButtonsContainer.Show` e seus redraws (`method_4` / `Event_0`) passam por `method_2<T>(T interaction, ItemInfoInteractionsAbstractClass<T> contextInteractions, ref string caption, ...)`.
  - **`[HarmonyPrefix]` em `InteractionButtonsContainer.method_2`:** se `interaction is EItemInfoButton.Use` e `contextInteractions is ContextInteractionsAbstractClass ctx` cujo `ctx.Item_0` está em `TourniquetManager.IsItemInUse(ctx.Item_0)`:
    - Substitui `caption` por `MedicLocale.Get(MedicTextId.ContextRemoveTourniquet)` (`"Remove tourniquet"` / `"Remover torniquete"`, exibido em caixa alta por `ContextMenuButton.Show` em `ContextMenuButton.cs:28`).

- **5. Nova API auxiliar em `TourniquetManager`:**
  - `TryGetAppliedBodyPartByItem(string profileId, Item item, out EBodyPart bodyPart)` para resolver exatamente qual membro está usando aquele torniquete específico (suportando perfeitamente múltiplos torniquetes aplicados em braços/pernas diferentes).

---

## 6. Limpeza e Purga
- `TourniquetManager.ClearAll()` chamado em `TRLImmersiveCombatMedicinePlugin.OnRaidStartCleanup()` (zero resíduo entre raids, padrão Item `020`).
