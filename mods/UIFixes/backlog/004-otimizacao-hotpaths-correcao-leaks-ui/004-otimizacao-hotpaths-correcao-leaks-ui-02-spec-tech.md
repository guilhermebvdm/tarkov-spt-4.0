# 004 — Otimização de hot-paths e correção de leaks de UI · Spec Técnica

**Mod:** UIFixes
**Fork:** `modded-V2`
**Spec funcional:** [004-otimizacao-hotpaths-correcao-leaks-ui-01-spec.md](004-otimizacao-hotpaths-correcao-leaks-ui-01-spec.md)
**Criado:** 2026-10-28

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT deve citar `arquivo.cs:linha`. Wiki SPT e fontes externas só como complemento.

**Memória consultada:** snapshot de 2026-10-12 (Sessão 10) — sem pendências 🔴; pendências `P-8.1` e `P-9.1` são resolvidas nos fixes dos itens `003` e `001` respectivamente.
**Docs técnicos lidos (gatilho disparado):** [`spt-antipatterns.md`](../../../../docs/technical/spt-antipatterns.md) (sempre — AP-01, AP-02, AP-08, AP-09).

## 1. Estratégia

Intervenções cirúrgicas diretamente nos patches e classes existentes em `mods/UIFixes/modded-V2/src/` (nenhum novo ponto de patch Harmony criado):

1. **Hot-paths por frame (`P-01` a `P-04`):** Inserir guard `if (!Input.anyKeyDown) return;` na primeira linha de `ContextMenuShortcutPatches.ItemUiContextPatch.Postfix` (`ItemUiContext.Update`), `ScrollPatches.EnhanceStashScrollingPatch.Prefix` (`SimpleStashPanel.Update`), `ScrollPatches.HandleInput` e `MultiSelectPatches.SelectAllPatch.Postfix` (`ItemView.Update`). No Unity (`UnityEngine.Input`), `Input.anyKeyDown` retorna `true` em qualquer frame onde `Input.GetKeyDown(KeyCode)` é `true` (incluindo `KeyCode.Mouse0..Mouse6`, os únicos códigos suportados por `BepInEx.Configuration.KeyboardShortcut.IsDown()`). Em `QuestKeysPatches.ButtonListener.Update` (`P-02`), checar `Input.GetKeyDown(KeyCode.Return)` e `Button.Interactable` antes de invocar `ItemUiContext.Instance.R().DelayTypeWindow`. Isso elimina 100% das alocações de `new R.ItemUiContext` (`R.cs:906`) e chamadas `PropertyInfo.GetValue` nos frames sem tecla pressionada.
2. **Cache de reflection em `ReloadPatch.GetInputTranslator` (`P-05`):** Cachear `_cachedGameType` e `_cachedPlayerOwnerProperty` estaticamente em `QueueInputPatches.ReloadPatch`, invalidando apenas se `game.GetType() != _cachedGameType` (AP-08).
3. **Substituição limpa de callbacks em `HoverTrigger` (`B-01`):** Em `QuickAccessPanelPatches.ShortenText`, substituir `hoverTrigger.OnHoverStart += ...` / `OnHoverEnd += ...` por `hoverTrigger.Init(onHoverStart, onHoverEnd)` ([`EFT.UI/HoverTrigger.cs:78-82`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI/HoverTrigger.cs#L78-L82)), que sobrescreve diretamente `action_0` e `action_1` em vez de encadear delegates repetidos a cada `Show`.
4. **Reuso de `ScrollTrigger` e avaliação dinâmica de config (`B-02`, `B-04`, `PA-01-01`):** Em `PlayerModelViewPatches.cs:55` (onde o método `OnScroll` nomeado permite `-= OnScroll; += OnScroll;`), trocar `AddComponent<ScrollTrigger>()` por `GetOrAddComponent<ScrollTrigger>()`. Em `WeaponZoomPatches.cs:32,64` (onde `OnOnScroll` recebe uma lambda em `Awake`), checar `if (__instance.gameObject.GetComponent<ScrollTrigger>() != null) return;` antes de `AddComponent<ScrollTrigger>()` (garantindo 1 único componente e 1 única inscrição `OnOnScroll`) e mover `if (!Settings.WeaponZoomScroll.Value) return;` para dentro do handler `OnOnScroll` em `WeaponModdingScreenZoomPatch`.
5. **Prevenção de execução dupla e null-safety em `FilterStockPresetsPatches` (`B-03`):** Em `BuildsCategoriesPanelPatch.Postfix`, filtrar por `if (!InPatch && Settings.AutoExpandCategories.Value)` para não executar `AutoExpandCategories()` duas vezes quando o `Prefix` chama `__instance.Show(...)` recursivamente com `InPatch = true`; usar `builds[node.Data.Id]?.FromPreset == true` em `CloneAndFilter`; e checar `if (stockCheckbox != null)` no callback de `Settings.ShowStockPresets.Bind`.
6. **Delegate estático em `RepairInteractions` (`B-05`) e guard `IsYourPlayer` no Sprint (`B-06`):** Em `RepairInteractions..ctor`, usar `private static readonly Action Noop = static () => { };` com `-= Noop; += Noop;`. Em `ContextMenuPatches.CreateSubInteractionsTradingPatch.Prefix`, remover a linha 282 duplicada. Em `QueueInputPatches.SprintPatch.Prefix` (`Player.ToggleSprint`) e `PreSprintPatch.Prefix` (`MovementContext.PreSprintAcceleration`, [`EFT/MovementContext.cs:2526-2542`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L2526-L2542)), adicionar guard `!__instance.IsYourPlayer` e `____player == null || !____player.IsYourPlayer` (AP-02).

## 2. Pontos de patch

| Alvo (Assembly) | Tipo | Motivo |
|---|---|---|
| [`EFT.UI/HoverTrigger.cs:78-82`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI/HoverTrigger.cs#L78-L82) | Consumo de API canônica (`Init`) | Sobrescreve `action_0` e `action_1` sem acumular delegates (`B-01`) |
| [`EFT/MovementContext.cs:2526-2542`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L2526-L2542) | Prefix existente (`PreSprintPatch`) | Confirma o campo privado `_player` (`Player ____player`) usado para filtrar `!____player.IsYourPlayer` (`B-06.2`) |
| [`EFT.UI/BuildsCategoriesPanel.cs:56-77`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI/BuildsCategoriesPanel.cs#L56-L77) | Prefix/Postfix existente (`BuildsCategoriesPanelPatch`) | Confirma ciclo de chamada de `Show` e proteção `!InPatch` no `Postfix` (`B-03`) |

## 3. Novas propriedades F12 (BepInEx)

> Omitida — este item não introduz novas `ConfigEntry`.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded-V2/src/Patches/ContextMenuShortcutPatches.cs` | MODIFICAR | Guard `if (!Input.anyKeyDown \|\| ___itemContextClass != null) return;` antes de `__instance.R().ItemContext` (`P-01`) |
| `modded-V2/src/Patches/QuestKeysPatches.cs` | MODIFICAR | Checar `Input.GetKeyDown(KeyCode.Return)` e `Button.Interactable` antes de `ItemUiContext.Instance.R().DelayTypeWindow` (`P-02`) |
| `modded-V2/src/Patches/ScrollPatches.cs` | MODIFICAR | Guard `if (!Input.anyKeyDown) return;` em `EnhanceStashScrollingPatch.Prefix` e `HandleInput` (`P-03`) |
| `modded-V2/src/Patches/MultiSelectPatches.cs` | MODIFICAR | Guard `!Input.anyKeyDown` antes de `Settings.SelectAllOfTypeKeyBind.Value.IsDown()` (`P-04`) |
| `modded-V2/src/Patches/QueueInputPatches.cs` | MODIFICAR | Cache de `PropertyInfo` em `ReloadPatch.GetInputTranslator` (`P-05`); guard `IsYourPlayer` em `SprintPatch` e `PreSprintPatch` (`B-06.2`) |
| `modded-V2/src/Patches/QuickAccessPanelPatches.cs` | MODIFICAR | Usar `HoverTrigger.Init(...)` em vez de `+=` e limpar com `Init(null, null)` antes de destruir (`B-01`) |
| `modded-V2/src/Patches/PlayerModelViewPatches.cs` | MODIFICAR | Trocar `AddComponent<ScrollTrigger>()` por `GetOrAddComponent<ScrollTrigger>()` (`B-02`) |
| `modded-V2/src/Patches/FilterStockPresetsPatches.cs` | MODIFICAR | Guard `!InPatch` no `Postfix`, null-check em `builds[node.Data.Id]?.FromPreset` e `stockCheckbox != null` (`B-03`) |
| `modded-V2/src/Patches/WeaponZoomPatches.cs` | MODIFICAR | Evitar duplicar `ScrollTrigger`/`OnOnScroll` checando `GetComponent<ScrollTrigger>() != null` (`PA-01-01`) e mover check `WeaponZoomScroll.Value` para dentro do callback em `WeaponModdingScreenZoomPatch` (`B-04`) |
| `modded-V2/src/ContextMenus/RepairInteractions.cs` | MODIFICAR | Usar `static readonly Action Noop` com `-= Noop; += Noop;` (`B-05`) |
| `modded-V2/src/Patches/ContextMenuPatches.cs` | MODIFICAR | Remover instanciação descartada na linha 282 (`B-06.1`) |

## 5. Stubs de código

```csharp
// modded-V2/src/Patches/ContextMenuShortcutPatches.cs (P-01, PA-01-02)
[PatchPostfix]
public static void Postfix(ItemUiContext __instance, DragItemContext ___itemContextClass)
{
    // KeyboardShortcut.IsDown() exige Input.GetKeyDown(MainKey) no frame atual (modificadores usam GetKey),
    // logo Input.anyKeyDown é sempre true no frame em que qualquer atalho dispara.
    if (!Input.anyKeyDown || ___itemContextClass != null)
    {
        return;
    }

    ItemContextAbstractClass itemContext = __instance.R().ItemContext;
    if (itemContext == null)
    {
        return;
    }
    // ... demais checks de atalhos inalterados
}
```

```csharp
// modded-V2/src/Patches/QuestKeysPatches.cs (P-02)
public void Update()
{
    if (!Input.GetKeyDown(KeyCode.Return) || Button == null || !Button.Interactable || ItemUiContext.Instance == null)
    {
        return;
    }

    bool questDialogVisible = ItemUiContext.Instance.R().DelayTypeWindow.gameObject.activeSelf;
    if (!questDialogVisible)
    {
        Button.OnClick.Invoke();
    }
}
```

```csharp
// modded-V2/src/Patches/QueueInputPatches.cs (P-05 e B-06.2)
// Em ReloadPatch:
private static Type _cachedGameType;
private static PropertyInfo _cachedPlayerOwnerProperty;

private static FirearmHandsInputTranslator GetInputTranslator()
{
    var game = Singleton<AbstractGame>.Instance;
    if (game == null) return null;
    if (game is HideoutGame hideoutGame) return hideoutGame.PlayerOwner.HandsInputTranslator as FirearmHandsInputTranslator;
    if (game is LocalGame localGame) return localGame.PlayerOwner.HandsInputTranslator as FirearmHandsInputTranslator;

    Type gameType = game.GetType();
    if (gameType != _cachedGameType)
    {
        _cachedGameType = gameType;
        _cachedPlayerOwnerProperty = gameType.GetProperty("PlayerOwner", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
    }

    if (_cachedPlayerOwnerProperty != null && _cachedPlayerOwnerProperty.GetValue(game) is PlayerOwner playerOwner)
    {
        return playerOwner.HandsInputTranslator as FirearmHandsInputTranslator;
    }

    var mainPlayerOwner = Singleton<GameWorld>.Instance?.MainPlayer?.GetComponentInChildren<PlayerOwner>();
    return mainPlayerOwner?.HandsInputTranslator as FirearmHandsInputTranslator;
}

// Em SprintPatch.Prefix:
[PatchPrefix]
public static bool Prefix(Player __instance)
{
    if (!Settings.QueueHeldInputs.Value || !__instance.IsYourPlayer)
    {
        return true;
    }
    bool enable = !__instance.Physical.Sprinting;
    __instance.CurrentManagedState.EnableSprint(enable, false);
    return false;
}

// Em PreSprintPatch.Prefix:
// ref: Assembly-CSharp/EFT/MovementContext.cs:2526-2542 (_player field)
[PatchPrefix]
public static bool Prefix(MovementContext __instance, Player ____player)
{
    if (!Settings.QueueHeldInputs.Value || ____player == null || !____player.IsYourPlayer)
    {
        return true;
    }
    if (____player.UsedSimplifiedSkeleton)
    {
        return false;
    }
    if (__instance.MovementDirection.y < 0.1f)
    {
        return false;
    }
    return true;
}
```

```csharp
// modded-V2/src/Patches/QuickAccessPanelPatches.cs (B-01)
// ref: Assembly-CSharp/EFT.UI/HoverTrigger.cs:78-82 — Init(Action<PointerEventData>, Action<PointerEventData>)
var hoverTrigger = bindPanel.GetOrAddComponent<HoverTrigger>();
hoverTrigger.Init(
    _ =>
    {
        if (itemUiContext != null && itemUiContext.Tooltip != null)
        {
            itemUiContext.Tooltip.Show(originalText);
        }
    },
    _ =>
    {
        if (itemUiContext != null && itemUiContext.Tooltip != null)
        {
            itemUiContext.Tooltip.Close();
        }
    });
```

## 6. Fluxo de dados

```
[A] Frame de UI (ItemUiContext.Update / SimpleStashPanel.Update / ItemView.Update / ButtonListener.Update)
      → [B] Guard rápido Input.anyKeyDown / Input.GetKeyDown(KeyCode.Return)
            ├── false (99%+ dos frames) → return imediato (0 B alocados, 0 reflection)
            └── true → [C] Lê contexto (.R().ItemContext / .R().ContextType / .R().DelayTypeWindow) e despacha interação
```

## 7. Riscos e dependências

- **Patches existentes em `modded-V2/src/Patches/`:** Nenhuma assinatura de alvo Harmony é alterada; apenas guards internos e métodos de inicialização de componentes são refinados.
- **Compatibilidade com outros mods:** `SprintPatch` e `PreSprintPatch` passam a ignorar bots e jogadores observados no FIKA (`!IsYourPlayer`), evitando interferência com mods de IA (SAIN/BigBrain) e replicação de movimento do FIKA.
- **Ordem de inicialização:** Inalterada.

## 8. Checklist de implementação

- [x] Aplicar guard `!Input.anyKeyDown` em `ContextMenuShortcutPatches.cs` (`P-01`).
- [x] Reordenar guard em `QuestKeysPatches.cs` (`P-02`).
- [x] Aplicar guard `!Input.anyKeyDown` em `ScrollPatches.cs` (`P-03`).
- [x] Aplicar guard `!Input.anyKeyDown` em `MultiSelectPatches.cs` (`P-04`).
- [x] Adicionar cache de `PropertyInfo` e guard `IsYourPlayer` em `QueueInputPatches.cs` (`P-05`, `B-06.2`).
- [x] Substituir `+=` por `HoverTrigger.Init(...)` em `QuickAccessPanelPatches.cs` (`B-01`).
- [x] Trocar `AddComponent` por `GetOrAddComponent` em `PlayerModelViewPatches.cs` (`B-02`) e proteger `GetComponent<ScrollTrigger>() != null` em `WeaponZoomPatches.cs` (`B-04`, `PA-01-01`), movendo o check `WeaponZoomScroll.Value` para dentro do callback.
- [x] Proteger `BuildsCategoriesPanelPatch.Postfix` com `!InPatch`, null-check em `CloneAndFilter` e `stockCheckbox != null` em `FilterStockPresetsPatches.cs` (`B-03`).
- [x] Usar delegate estático `Noop` em `RepairInteractions.cs` (`B-05`) e remover instanciação duplicada em `ContextMenuPatches.cs` (`B-06.1`).

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes (`GameWorld.OnDestroy` + `BaseLocalGame.Stop`) — AP-01 | ✅ | Nenhum estado raid-scoped retido; `_cachedGameType`/`_cachedPlayerOwnerProperty` em `QueueInputPatches.cs` guardam apenas metadados de `Type`/`PropertyInfo` válidos por todo o processo (§1, §5) |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | `SprintPatch.Prefix` e `PreSprintPatch.Prefix` (`QueueInputPatches.cs`) passam a validar `__instance.IsYourPlayer` e `____player != null && ____player.IsYourPlayer`, alinhando-se a `AimPatch` e `BreathPatch` (§1, §5) |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; TODOS os overrides auditados — AP-03 | ✅ | Nenhum alvo Harmony foi adicionado ou alterado; alvos existentes verificados via `il-index patches` (§1) |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | `QuickAccessPanelPatches.ShortenText` passa a usar `HoverTrigger.Init` (`EFT.UI/HoverTrigger.cs:78-82`) em vez de somar nos eventos (§1, §2, §5) |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | Elimina acúmulo de delegates em `RepairControllerClass.OnSuccessfulRepairChangedEvent` (`RepairInteractions.cs`), `HoverTrigger` (`QuickAccessPanelPatches.cs`) e `ScrollTrigger` (`PlayerModelViewPatches.cs`, `WeaponZoomPatches.cs`), além de proteger `stockCheckbox != null` contra objeto destruído (§1, §4) |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade (incl. estado neutro) — AP-05 | N/A | Nenhuma `ConfigEntry` criada ou modificada neste item (§3) |
| 7 | Re-invocação de método patcheado tem reentry-guard/`ReversePatch` (sem recursão infinita) — AP-07 | ✅ | `BuildsCategoriesPanelPatch.Postfix` (`FilterStockPresetsPatches.cs`) passa a respeitar a flag de reentrância `!InPatch` já usada pelo `Prefix` ao re-invocar `Show` (§1, §4) |
| 8 | Flags/caches de intercept validados contra o contexto atual após troca (arma/operação/tela) — AP-08 | ✅ | `_cachedPlayerOwnerProperty` em `ReloadPatch.GetInputTranslator` valida `game.GetType() != _cachedGameType` a cada chamada, atualizando o `PropertyInfo` quando a sessão alterna entre tipos de `AbstractGame` (§1, §5) |
| 9 | Todo patch-point reconfirmado no `.cs` do dump (não só no recon); "não existe" conferido no `types-index.json`, nunca num grep vazio — AP-09 | ✅ | `EFT/MovementContext.cs:2526-2542`, `EFT.UI/HoverTrigger.cs:78-82` e `EFT.UI/BuildsCategoriesPanel.cs:56-77` reconfirmados diretamente nos `.cs` do dump via `il-index source` (§2) |
| 10 | Skill EFT usada como lever confirmada **não-inerte** (`SkillsSettings` ≠ `[]` no `globals.json`); se inerte, efeito entregue por patch direto — AP-10 | N/A | O item não utiliza nenhuma skill do EFT como alavanca |
| 11 | Pacote FIKA próprio: envelope de comprimento + só `TryGet*` + flag `Valid`, campos resetados no `Deserialize`, envio só na main thread, registro por instância/evento (nunca `bool`), zero `UnregisterPacket`, airbag com throttle em todo callback — AP-11 | N/A | O item não declara nem altera nenhum pacote `INetSerializable` |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-28 | Spec técnica criada via `/create-technical-spec` (fork `modded-V2`) |
| 2026-10-28 | Resolvidos `PA-01-01` (guard `GetComponent<ScrollTrigger>() != null` em `WeaponZoomPatches.cs`) e `PA-01-02` (comentário explicativo de `Input.anyKeyDown` + `IsDown()`) da Review Técnica 01 |
