# 001 — Otimizações Arquiteturais, Estabilidade e Resiliência no Fork V2 · Spec Técnica

**Mod:** SPT-ContinuousLoadAmmo  
**Fork:** modded-V2  
**Target:** `mods/SPT-ContinuousLoadAmmo/modded-V2/`  
**Spec Funcional:** [001-v2-otimizacoes-estabilidade-01-spec.md](001-v2-otimizacoes-estabilidade-01-spec.md)  
**Status:** 🟡 Em andamento (Aguardando validação in-game)  
**Criado:** 2026-10-28  

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT cita `arquivo.cs:linha`.

---

## 1. Estratégia Técnica

O objetivo deste item de refatoração no fork `modded-V2` é eliminar gargalos e fragilidades sem alterar a semântica operacional ou as APIs públicas do mod:

1. **Eliminação de Varredura de Assemblies:** Migrar a checagem de interoperabilidade com `LoadAmmoAnim` para o modelo de resolução estática sob demanda com delegate pré-compilado (`Func<bool>`), eliminando chamadas a `AppDomain.GetAssemblies()` no ciclo de jogo.
2. **Encapsulamento Seguro em `ScreensPatches`:** Utilizar padrão `__state` do Harmony em cada tela de inventário (`TasksScreen`, `MapScreen`, `ItemsPanel`, etc.) para garantir que qualquer exceção dentro do método do EFT restaure confiavelmente o status de permissão de cancelamento, evitando soft-lock em `StopProcesses()`.
3. **Proteção Defensiva Assíncrona:** Envolver a espera da `Task<IResult>` nos patches de início de carga/descarga em `try / catch / finally`, assegurando que `OnLoadingEnd` sempre normalize a velocidade e as mãos do jogador mesmo em falhas ou cancelamentos remotos do servidor/Fika.
4. **Ciclo de Vida de UI Desacoplado:** Remover a instanciação prematura de `LoadAmmoUI` do método estático `GetTargetMethod()` do Harmony, instanciando-o sob demanda no `Postfix` do jogador local e descartando-o de forma determinística no descarregamento da raid.
5. **Checagem de Acessibilidade Ascendente $O(1)$:** Substituir a recursão descendente por toda a hierarquia de itens do inventário por uma verificação ascendente de slot raiz (`item.Parent?.Container`), avaliando se o contêiner raiz pertence aos slots autorizados (`TacticalVest`, `Pockets`, `SecuredContainer`).
6. **Zero-Alloc em Yields e Limpeza Diagnóstica:** Cache estático de instâncias `WaitForSeconds` e contingenciamento do utilitário `HandsDiag`.
7. **Normalização de Nomenclatura:** Ajustar a classe do patch em `ShowMagPresetsPatch.cs`.

---

## 2. Pontos de Patch e Referências ao Assembly

| Alvo (Assembly) | Tipo | Motivo / Referência |
|---|---|---|
| [`EFT.GameWorld::RegisterPlayer`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L182) | Postfix | Inicialização limpa do `LoadAmmoController`, `LoadAmmoComponent` e `LoadAmmoUI` para o jogador local (`iPlayer.IsYourPlayer`). |
| [`EFT.Player/PlayerInventoryController/Class1204::Start`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L260) | Postfix | Notificação assíncrona segura do término da operação de carregar carregador. |
| [`EFT.Player/PlayerInventoryController/Class1207::Start`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L465) | Postfix | Notificação assíncrona segura do término da operação de descarregar carregador. |
| [`EFT.Player/PlayerInventoryController::StopProcesses`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L368) | Prefix | Supressão seletiva e segura durante transição entre abas de inventário. |
| [`EFT.UI.InventoryScreen::Close`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/UI/InventoryScreen.cs#L664) | Prefix / Postfix | Preservação de carregamento contínuo ao fechar o inventário sem disparar `StopProcesses()` desnecessário. |
| [`EFT.UI.ItemUiContext::ShowMagPresetsWindow`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/UI/ItemUiContext.cs#L1410) | Prefix | Bloqueio de criação de novos presets complexos no meio de raids. |

---

## 3. Arquivos do Mod afetados no Fork `modded-V2`

| Arquivo | Ação | Resumo da Alteração |
|---|---|---|
| `modded-V2/Controllers/LoadAmmoController.cs` | MODIFICAR | Cache estático para interoperabilidade com `LoadAmmoAnim`, verificação $O(1)$ de slots alcançáveis em `IsAtReachablePlace` e cache estático de `WaitForSeconds(0.8f)`. |
| `modded-V2/Patches/RegisterPlayerPatch.cs` | MODIFICAR | Desacoplamento da criação de `LoadAmmoUI` do `GetTargetMethod()` para o ciclo de vida do jogador local. |
| `modded-V2/Patches/ScreensPatches.cs` | MODIFICAR | Substituição do flag estático desprotegido por gerenciamento seguro de estado com fallback garantido contra soft-lock de `StopProcesses()`. |
| `modded-V2/Patches/LoadMagazineStartPatch.cs` | MODIFICAR | Adição de bloco `try / catch / finally` no método assíncrono para garantir execução incondicional de `OnLoadingEnd`. |
| `modded-V2/Patches/UnloadMagazineStartPatch.cs` | MODIFICAR | Adição de bloco `try / catch / finally` no método assíncrono para garantir execução incondicional de `OnLoadingEnd`. |
| `modded-V2/Patches/ShowMagPresetsPatch.cs` | MODIFICAR | Renomeação da classe interna para `ShowMagPresetsWindowPatch` eliminando ambiguidade de nomenclatura. |
| `modded-V2/Utils/HandsDiag.cs` | MODIFICAR | Adição de guarda de depuração evitando overhead e chamadas redundantes em builds de uso diário. |
| `modded-V2/ContinuousLoadAmmo.cs` | MODIFICAR | Sincronização de versão SemVer para o fork V2. |
| `modded-V2/ContinuousLoadAmmo.csproj` | MODIFICAR | Sincronização de versão SemVer para o fork V2. |

---

## 4. Stubs e Detalhamento da Implementação

### 4.1 Caching Estático de Reflexão (`LoadAmmoController.cs`)
```csharp
// Em LoadAmmoController.cs
private static bool _loadAmmoAnimChecked;
private static Func<bool> _isLoadAmmoAnimActiveDelegate;

private static bool IsLoadAmmoAnimActiveOrPending(Player player)
{
    if (player == null) return false;
    // ref: Assembly-CSharp/EFT/Player.cs:20033
    if (player.HandsController?.GetType().Name == "LoadAmmoBundleController") return true;

    if (!_loadAmmoAnimChecked)
    {
        _loadAmmoAnimChecked = true;
        try
        {
            var animStateType = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(a => { try { return a.GetTypes(); } catch { return Array.Empty<Type>(); } })
                .FirstOrDefault(t => t.FullName == "Manimal.LoadAmmoAnim.Patches.LoadAmmoAnimState");

            if (animStateType != null)
            {
                var method = animStateType.GetMethod("AnyIsOurAnimation", BindingFlags.Public | BindingFlags.Static);
                if (method != null)
                {
                    _isLoadAmmoAnimActiveDelegate = (Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>), method);
                }
            }
        }
        catch (Exception ex)
        {
            ContinuousLoadAmmo.LogSource.LogWarning($"ContinuousLoadAmmo: Falha ao resolver LoadAmmoAnimState: {ex.Message}");
        }
    }

    return _isLoadAmmoAnimActiveDelegate?.Invoke() == true;
}
```

### 4.2 Verificação Ascendente $O(1)$ de Acessibilidade (`LoadAmmoController.cs`)
```csharp
// Subida direta na hierarquia de contêineres sem recursão de toda a árvore
private bool IsItemInReachableSlot(Item item)
{
    if (item?.CurrentAddress == null) return false;

    // Sobe recursivamente os pais até encontrar o slot raiz no inventário
    Item current = item;
    while (current.Parent != null)
    {
        if (current.Parent.Container is Slot slot)
        {
            var slotId = slot.ID;
            if (ContinuousLoadAmmo.ReachableOnly.Value)
            {
                return slotId == EquipmentSlot.TacticalVest.ToString()
                    || slotId == EquipmentSlot.Pockets.ToString()
                    || slotId == EquipmentSlot.SecuredContainer.ToString()
                    || slotId == EquipmentSlot.ArmBand.ToString();
            }
            return slotId == EquipmentSlot.TacticalVest.ToString()
                || slotId == EquipmentSlot.Pockets.ToString()
                || slotId == EquipmentSlot.SecuredContainer.ToString()
                || slotId == EquipmentSlot.ArmBand.ToString()
                || slotId == EquipmentSlot.Backpack.ToString();
        }
        current = current.Parent.Container.ParentItem;
        if (current == null) break;
    }
    return false;
}
```

### 4.3 Proteção contra Soft-Lock em `ScreensPatches.cs`
```csharp
// Em ScreensPatches.cs
private static int _activeScreenDepth;

public static void EnterScreen()
{
    if (ContinuousLoadAmmo.InventoryTabs.Value)
    {
        Interlocked.Increment(ref _activeScreenDepth);
    }
}

public static void ExitScreen()
{
    if (ContinuousLoadAmmo.InventoryTabs.Value)
    {
        var current = Interlocked.Decrement(ref _activeScreenDepth);
        if (current < 0) Interlocked.Exchange(ref _activeScreenDepth, 0);
    }
}

public static bool ShouldSkipStopProcesses => _activeScreenDepth > 0;
```
Cada tela usa `__state` ou blocos `try/finally` seguros para garantir que `ExitScreen()` seja chamado mesmo se ocorrer erro na tela do EFT.

### 4.4 Tratamento Robusto em `LoadMagazineStartPatch.cs` e `UnloadMagazineStartPatch.cs`
```csharp
[PatchPostfix]
protected static async void Postfix(Player.PlayerInventoryController.Class1204 __instance, Task<IResult> __result)
{
    try
    {
        await __result;
    }
    catch (Exception ex)
    {
        ContinuousLoadAmmo.LogSource.LogWarning($"ContinuousLoadAmmo: LoadMagazine Task falhou/cancelou: {ex.Message}");
    }
    finally
    {
        OnLoadingEnd?.Invoke();
    }
}
```

---

## 5. Matriz de Risco e Segurança

| Área | Risco Identificado | Mitigação Técnica |
|---|---|---|
| Compatibilidade Fika | Rejeição assíncrona de ação de item por lock concorrente no servidor Fika. | O bloco `finally` garante que `OnLoadingEnd` sempre normalize a FSM local e o estado do jogador. |
| Preservação de Presets | Carregamento de munições mistas em carregadores complexos. | O algoritmo sequencial Top/Loop/Bottom permanece 100% inalterado. |
| Desconexão / Morte | Evento de morte durante execução de coroutine. | Todas as referências a `_player` e `MovementContext` verificam nulidade e são canceladas no `OnDestroy`. |

