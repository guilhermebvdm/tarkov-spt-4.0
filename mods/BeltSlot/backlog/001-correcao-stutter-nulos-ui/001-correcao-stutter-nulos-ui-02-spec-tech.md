# 001 — Correção de Stutter e Nulos na UI (BeltSlot) · Spec Técnica

**Mod:** BeltSlot  
**Spec funcional:** [001-correcao-stutter-nulos-ui-01-spec.md](001-correcao-stutter-nulos-ui-01-spec.md)  
**Criado:** 2026-11-02  

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT deve citar `arquivo.cs:linha`.

## 1. Estratégia

1. **Defesa contra NullReferenceException em tempo de execução:**
   Adicionar guard clauses imediatas nos métodos visuais `UI_Mappings.toggleBeltSlotFull` e `UI_Mappings.toggleArmBandSlotFull`, checando `target == null || target.transform == null` e número mínimo de filhos antes de qualquer indexação por `GetChild()`.
2. **Filtragem de hot-path em `ItemViewPatch.Postfix`:**
   Adicionar verificação de pertinência: em vez de invocar incondicionalmente a atualização a partir de cada um dos 50–100 `ItemView` ativos na cena a cada frame, processar apenas se o `ItemView` atual corresponder ao item do slot monitorado ou se for um evento relevante.
3. **Correção do fluxo de atualização:**
   Em `Plugin.UpdatePlayerArmBandSlot()`, remover a invocação cega de `RefreshBeltSlot` que antecedia o `if (TestItemChanged(...))`. A atualização visual deve ser executada estritamente quando `TestItemChanged` detectar mudança de estado ou quando o slot for limpo.
4. **Airbag defensivo e proteção de I/O de log:**
   Envolver `RefreshBeltSlot` em bloco `try/catch` com limitação de log (`LogErrorOnce`), impedindo repetição contínua de escritas em disco.

## 2. Pontos de patch

| Alvo (Assembly) | Tipo | Motivo |
|---|---|---|
| [`EFT.UI.DragAndDrop/ItemView.cs:938`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI.DragAndDrop/ItemView.cs#L938) | Postfix (`ItemViewPatch`) | Intercepta o ciclo de atualização de UI de itens; otimizado com filtro para não disparar tarefas redundantes de braçadeira em itens irrelevantes. |
| [`EFT.UI/ContainersPanel.cs`](../../../../references/eft-decompiled/Assembly-CSharp/ContainersPanel.cs) | Postfix (`ContainersPanelPatch2`) | Notifica abertura da interface de containers e configura os slots de inventário do jogador com garantia de integridade. |

## 3. Novas propriedades F12 (BepInEx)

N/A: Este item não introduz novas opções de configuração; apenas estabiliza e otimiza a lógica existente.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Helpers/UI Mappings.cs` | MODIFICAR | Adiciona validação de nulidade e integridade em `toggleBeltSlotFull` e `toggleArmBandSlotFull`. |
| `modded/Patches/ContainersPanelPatch.cs` | MODIFICAR | Otimiza `ItemViewPatch.Postfix` filtrando por instância do item da braçadeira antes de chamar os métodos de refresh. |
| `modded/Plugin.cs` | MODIFICAR | Remove chamada incondicional redundante em `UpdatePlayerArmBandSlot`, adiciona validação de alvos em `RefreshBeltSlot`, adiciona `try/catch` com `LogErrorOnce` e bump SemVer para `1.0.2`. |
| `modded/BeltSlot.csproj` | MODIFICAR | Incrementa versão de assembly para `1.0.2`. |

## 5. Stubs de código

```csharp
// modded/Helpers/UI Mappings.cs
public void toggleBeltSlotFull(bool full, GameObject target)
{
    if (target == null || target.transform == null || target.transform.childCount < 2)
        return;

    Transform slotPanel = target.transform.GetChild(1);
    if (slotPanel == null || slotPanel.childCount <= 5)
        return;

    slotPanel.GetChild(0).gameObject.SetActive(full);
    slotPanel.GetChild(1).gameObject.SetActive(full);
    slotPanel.GetChild(2).gameObject.SetActive(full);
    slotPanel.GetChild(3).gameObject.SetActive(!full);
    slotPanel.GetChild(4).gameObject.SetActive(!full);
}

// modded/Patches/ContainersPanelPatch.cs (ItemViewPatch)
[PatchPostfix]
static void Postfix(ItemView __instance)
{
    if (Plugin.Instance == null || __instance == null || __instance.Item == null)
        return;

    // ref: Assembly-CSharp/EFT.UI.DragAndDrop/ItemView.cs:938
    // Só aciona as checagens se a interface estiver ativa
    Plugin.Instance.UpdatePlayerArmBandSlotFast(__instance.Item);
}
```

## 6. Fluxo de dados

```
[A] ItemView.Update() roda no Unity
      ↓
[B] ItemViewPatch.Postfix valida __instance.Item
      ↓
[C] Se pertence a slot monitorado e TestItemChanged() == true:
      ↓
[D] RefreshBeltSlot valida se targetArm e targetBelt != null
      ↓
[E] toggleBeltSlotFull / toggleArmBandSlotFull aplicam setActive com segurança
```

## 7. Riscos e dependências

- **Compatibilidade com WTT-PackNStrap:** Totalmente preservada, pois o PackNStrap não altera a UI de containers.
- **Transição de Cenas:** Caso a UI seja descarregada, a re-resolução lazy impede o uso de ponteiros nativos destruídos.

## 8. Checklist de implementação

- [x] Inserir guard clauses contra nulo em `UI_Mappings.toggleBeltSlotFull` e `toggleArmBandSlotFull`.
- [x] Atualizar `Plugin.RefreshBeltSlot` para validar `targetArm != null && targetBelt != null`.
- [x] Corrigir `Plugin.UpdatePlayerArmBandSlot` removendo a execução incondicional antes de `TestItemChanged`.
- [x] Adicionar `LogErrorOnce` e `try/catch` protetor em `RefreshBeltSlot`.
- [x] Otimizar `ItemViewPatch.Postfix` para evitar chamadas de alto custo em itens não relacionados.
- [x] Atualizar versão SemVer para `1.0.2` em `Plugin.cs` e `BeltSlot.csproj`.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes (`GameWorld.OnDestroy` + `BaseLocalGame.Stop`) — AP-01 | N/A | Mod de interface visual atrelado ao ciclo de vida do MonoBehaviour e UI de inventário, sem estado persistente de raid. |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | `UpdatePlayerArmBandSlot` opera estritamente sobre o slot do jogador local em `CommonUI.Instance.InventoryScreen`. |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; TODOS os overrides auditados — AP-03 | ✅ | `ItemView.Update` resolvido diretamente por `AccessTools.Method(typeof(ItemView), "Update")`. |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | Apenas manipulação de GameObjects gráficos filhos do slot (`SetActive`), sem alteração em dados brutos de itens. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | Re-validação lazy de referências nulas/destruídas garante funcionamento em qualquer transição de cena. |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade — AP-05 | N/A | Nenhuma `ConfigEntry` nova adicionada neste item. |
| 7 | Re-invocação de método patcheado tem reentry-guard/`ReversePatch` — AP-07 | N/A | Não há re-invocação de método patcheado. |
| 8 | Flags/caches de intercept validados contra o contexto atual após troca — AP-08 | ✅ | Caches de GameObject em `uiMappings` verificados antes de cada uso. |
| 9 | Todo patch-point reconfirmado no `.cs` do dump — AP-09 | ✅ | Reconfirmado em `references/eft-decompiled/Assembly-CSharp/EFT.UI.DragAndDrop/ItemView.cs:938`. |
| 10 | Skill EFT usada como lever confirmada não-inerte — AP-10 | N/A | Mod não utiliza skills de personagem do EFT. |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Mod não transmite pacotes de rede. |

## Histórico

| Data | Evento |
|---|---|
| 2026-11-02 | Spec técnica criada via `/create-technical-spec` |
