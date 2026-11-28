# 003 — Compatibilidade com FIKA e Resiliência em Rotinas de Loot · Spec Técnica

**Mod:** ORBIT  
**Target:** modded-V2  
**Fork:** modded-V2  
**Spec funcional:** [003-compatibilidade-fika-resiliencia-loot-01-spec.md](003-compatibilidade-fika-resiliencia-loot-01-spec.md)  
**Criado:** 2026-11-02  

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/) e [references/fika-plugin/](../../../../references/fika-plugin/). Toda referência ao código do EFT/FIKA/ORBIT cita `arquivo.cs:linha`.

---

## 1. Estratégia

As falhas observadas em raids coop (FIKA / SPT 4.0) decorrem de desacoplamento de ciclo de vida entre o descarte/morte de entidades no cliente host e as rotinas assíncronas do ORBIT que continuam executando ticks e transações de inventário em frames subsequentes. A estratégia de resolução se estrutura em 5 frentes defensivas coordenadas:

1. **Guarda de Higidez do Bot (`IsBotAliveAndValid`):** Criar um método centralizado no `OrbitLootHandler` que valida se o bot e seu jogador não foram destruídos pelo Unity (`IsUnityNull()`), se `HealthController.IsAlive` é verdadeiro e se os subsistemas essenciais (`Mover`, `Transform`) não foram desalocados por `BotOwner.Dispose()`. Usar essa guarda em `FreezeBotForLootSession`, `UnfreezeBotAfterLootSession`, `RunTransactionAsync`, `PickupLooseAsync` e em cada etapa assíncrona do drain loop.
2. **Prevenção de NRE em `BotInventoryController.vmethod_1` (FIKA):** Antes de invocar qualquer operação que acione `vmethod_1` no FIKA (`references/fika-plugin/Fika.Core/Main/BotClasses/BotInventoryController.cs:64-72`), verificar explicitamente se o bot está vivo e ativo. Se o bot morreu durante a espera do `Task.Delay` ou durante o planejamento de transação, abortar imediatamente a transação e cancelar a sessão de loot via `CancellationTokenSource`.
3. **Erradicação do Loop de Item Solto Fantasma (`lootItem.Item == null`):** Em `OrbitLootHandler.LootLooseItemAsync`, quando `lootItem.Item == null`, remover ativamente o waypoint correspondente do `WaypointSystem` e registrar a falha definitiva, de modo que `LootContainerAction` não re-adquira o mesmo waypoint no frame imediatamente posterior.
4. **Blindagem Contra Unity Fake Null em `LootContainerAction`:** Substituir as 4 ocorrências remanescentes de `m?.Player?.gameObject` (linhas 127, 307, 372 e 419) pela checagem segura com a extensão `IsUnityNull()`, que já foi adotada na linha 254 no item 002.
5. **Suporte a Plate Carriers Modulares no `RigScorer` e Swap Seguro no `RigSwapper`:**
   - Atualizar `RigScorer.IsArmoredRig` para checar `rig.GetItemComponent<ArmorHolderComponent>() != null` além de `ArmorComponent`.
   - No `RigSwapper.TryHandleAsync`, verificar a compatibilidade mútua de armadura corporal com o slot `ArmorVest` antes de iniciar a transferência de itens. Implementar rollback em `TransferRigContentsAsync` de modo que, se a transferência ou o swap final falharem, todos os itens movidos retornem ao colete de origem.

---

## 2. Pontos de patch e referências de código

| Alvo | Tipo / Papel | Motivo e Evidência |
|---|---|---|
| [`references/fika-plugin/Fika.Core/Main/BotClasses/BotInventoryController.cs:64-72`](../../../../references/fika-plugin/Fika.Core/Main/BotClasses/BotInventoryController.cs#L64-L72) | Referência FIKA | `vmethod_1` lança NRE em `[0x00000]` quando `_fikaBot.PacketSender` é anulado em `FikaPlayer.Dispose()`. |
| [`references/eft-decompiled/Assembly-CSharp/EFT/BotOwner.cs:1120-1123`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotOwner.cs#L1120-L1123) | Referência EFT | `public void SetPose(float targetPose) { Mover.SetPose(targetPose); }` — lança NRE se `Mover` for nulo após descarte. |
| [`references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/ArmorHolderComponent.cs:36`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/ArmorHolderComponent.cs#L36) | Referência EFT | Componente de placas modulares introduzido no EFT 0.14+ para coletes e plate carriers. |
| `mods/ORBIT/modded-V2/Orbit/Looting/OrbitLootHandler.cs:242-275` | Código Mod | `FreezeBotForLootSession` e `UnfreezeBotAfterLootSession` manipulam `_bot.SetPose` sem checar se o bot está vivo/válido. |
| `mods/ORBIT/modded-V2/Orbit/Looting/OrbitLootHandler.cs:1046-1057` | Código Mod | `LootLooseItemAsync` retorna sem limpar o waypoint quando `lootItem.Item == null`. |
| `mods/ORBIT/modded-V2/Orbit/Tasks/Actions/LootContainerAction.cs:127, 307, 372, 419` | Código Mod | Acessos inseguros a `m?.Player?.gameObject` vulneráveis a MissingReferenceException / Fake Null. |
| `mods/ORBIT/modded-V2/Orbit/Looting/WeaponSwap/RigScorer.cs:36-37` | Código Mod | `IsArmoredRig` ignora `ArmorHolderComponent`. |
| `mods/ORBIT/modded-V2/Orbit/Looting/WeaponSwap/RigSwapper.cs:120-128` | Código Mod | Transfere conteúdo para o colete do cadáver antes de confirmar o swap; sem rollback em caso de falha. |

---

## 3. Novas propriedades F12 (BepInEx)

N/A: As correções são puramente corretivas e de estabilidade interna, sem novas configurações no menu F12.

---

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `mods/ORBIT/modded-V2/Orbit/Orbit.csproj` | MODIFICAR | Atualizar versão para `1.2.3` e remover o Target PostBuild de cópia para pasta externa do SPT. |
| `mods/ORBIT/modded-V2/Orbit/Plugin.cs` | MODIFICAR | Bump de versão SemVer para `1.2.3`. |
| `mods/ORBIT/modded-V2/Orbit/Looting/OrbitLootHandler.cs` | MODIFICAR | Adicionar guarda `IsBotAliveAndValid`, validação antes de transações, descarte de waypoints fantasmas em loose item nulo e proteção no freeze/unfreeze. |
| `mods/ORBIT/modded-V2/Orbit/Tasks/Actions/LootContainerAction.cs` | MODIFICAR | Substituir acessos de jogador destruído por `player.IsUnityNull()`, tratar waypoint de loose item inválido e evitar loop de 1 frame. |
| `mods/ORBIT/modded-V2/Orbit/Looting/WeaponSwap/RigScorer.cs` | MODIFICAR | Suportar `ArmorHolderComponent` na detecção de coletes blindados / plate carriers. |
| `mods/ORBIT/modded-V2/Orbit/Looting/WeaponSwap/RigSwapper.cs` | MODIFICAR | Pré-validação de compatibilidade com colete de armadura corporal (`ArmorVest`) e rollback de itens caso a transferência falhe. |

---

## 5. Stubs de código

### 5.1 Guarda de higidez e proteção em `OrbitLootHandler.cs`

```csharp
// mods/ORBIT/modded-V2/Orbit/Looting/OrbitLootHandler.cs
// ref: Assembly-CSharp/EFT/BotOwner.cs:1120
// ref: references/fika-plugin/Fika.Core/Main/BotClasses/BotInventoryController.cs:64
public bool IsBotAliveAndValid()
{
    if (_bot == null || _bot.IsUnityNull()) return false;
    if (_bot.Transform == null || _bot.Transform.IsUnityNull()) return false;
    if (_bot.Mover == null) return false;
    var player = _bot.GetPlayer;
    if (player == null || player.IsUnityNull()) return false;
    if (player.HealthController == null || !player.HealthController.IsAlive) return false;
    return true;
}

private void FreezeBotForLootSession()
{
    try
    {
        if (!IsBotAliveAndValid()) return;
        try { _bot.PatrollingData?.Pause(); } catch (System.Exception e) { Log.Warning($"OrbitLootHandler.FreezeBotForLootSession({Nick}): PatrollingData.Pause THREW {e.Message}"); }
        try { _bot.Mover?.Stop(); } catch (System.Exception e) { Log.Warning($"OrbitLootHandler.FreezeBotForLootSession({Nick}): Mover.Stop THREW {e.Message}"); }
        try { if (_bot.Mover != null) _bot.Mover.Pause = true; } catch (System.Exception e) { Log.Warning($"OrbitLootHandler.FreezeBotForLootSession({Nick}): Mover.Pause THREW {e.Message}"); }
        try { if (_bot.Mover != null) _bot.SetPose(0f); } catch (System.Exception e) { Log.Warning($"OrbitLootHandler.FreezeBotForLootSession({Nick}): SetPose THREW {e.Message}"); }
    }
    catch (System.Exception e)
    {
        Log.Warning($"OrbitLootHandler.FreezeBotForLootSession({Nick}) THREW: {e}");
    }
}

private void UnfreezeBotAfterLootSession()
{
    try
    {
        if (!IsBotAliveAndValid()) return;
        try { _bot.PatrollingData?.Unpause(); } catch (System.Exception e) { Log.Warning($"OrbitLootHandler.UnfreezeBotAfterLootSession({Nick}): PatrollingData.Unpause THREW {e.Message}"); }
        try { if (_bot.Mover != null) _bot.Mover.Pause = false; } catch (System.Exception e) { Log.Warning($"OrbitLootHandler.UnfreezeBotAfterLootSession({Nick}): Mover.Pause THREW {e.Message}"); }
        try { if (_bot.Mover != null) _bot.SetPose(1f); } catch (System.Exception e) { Log.Warning($"OrbitLootHandler.UnfreezeBotAfterLootSession({Nick}): SetPose THREW {e.Message}"); }
    }
    catch (System.Exception e)
    {
        Log.Warning($"OrbitLootHandler.UnfreezeBotAfterLootSession({Nick}) THREW: {e}");
    }
}
```

### 5.2 Limpeza de Loose Item com `lootItem.Item == null`

```csharp
// mods/ORBIT/modded-V2/Orbit/Looting/OrbitLootHandler.cs:1046
private async Task LootLooseItemAsync(LootItem lootItem, CancellationToken ct)
{
    if (lootItem == null || lootItem.Item == null)
    {
        Log.Warning($"OrbitLootHandler.Loose({Nick}, {lootItem?.name ?? "null"}): lootItem ou lootItem.Item é nulo — cancelando e invalidando alvo");
        // Sinaliza alvo inválido para que BotLootState purgue o waypoint
        InvalidTargetEncountered = true;
        return;
    }
    Log.Debug($"OrbitLootHandler.Loose({Nick}, {lootItem.name}): awaiting 0.5s, item={lootItem.Item.LocalizedName()}");
    _currentSourceRoot = lootItem.Item;
    await Task.Delay(500, ct);
    if (!IsBotAliveAndValid()) return;
    await PickupLooseAsync(lootItem.Item, ct);
}
```

### 5.3 Correção de Fake Null em `LootContainerAction.cs`

```csharp
// mods/ORBIT/modded-V2/Orbit/Tasks/Actions/LootContainerAction.cs:307, 372, 419
// Linha 307:
var player = m?.Player;
if (player.IsUnityNull()) continue;
var go = player.gameObject;
if (go.IsUnityNull()) continue;

// Linha 372:
var mPlayer = m?.Player;
if (mPlayer.IsUnityNull()) continue;
var mGo = mPlayer.gameObject;
if (mGo.IsUnityNull()) continue;

// Linha 419:
var p = agent.Player;
var go = !p.IsUnityNull() ? p.gameObject : null;
var ownLooted = !go.IsUnityNull() ? (go.GetComponent<OrbitLootHandler>()?.Stats?.TotalGained ?? 0f) : 0f;
```

### 5.4 Suporte a `ArmorHolderComponent` em `RigScorer.cs`

```csharp
// mods/ORBIT/modded-V2/Orbit/Looting/WeaponSwap/RigScorer.cs
// ref: Assembly-CSharp/EFT.InventoryLogic/ArmorHolderComponent.cs:36
// ref: Assembly-CSharp/EFT.InventoryLogic/ArmorComponent.cs
public static bool IsArmoredRig(Item rig)
{
    if (rig == null) return false;
    return rig.GetItemComponent<ArmorComponent>() != null 
        || rig.GetItemComponent<ArmorHolderComponent>() != null;
}
```

### 5.5 Rollback seguro em `RigSwapper.cs`

```csharp
// mods/ORBIT/modded-V2/Orbit/Looting/WeaponSwap/RigSwapper.cs
// Validação prévia de colisão entre ArmoredRig e ArmorVest do bot:
var currentBodyArmor = equipment?.GetSlot(EquipmentSlot.ArmorVest)?.ContainedItem;
var candidateIsArmored = RigScorer.IsArmoredRig(candidate);
if (candidateIsArmored && currentBodyArmor != null)
{
    Log.Debug($"RigSwap({nick}): candidato {candidate.LocalizedName()} tem armadura/placas e bot já veste {currentBodyArmor.LocalizedName()} — swap bloqueado para evitar build FAILED");
    return Outcome.Skipped;
}
```

---

## 6. Fluxo de dados

```
[Morte / Descarte do Bot]
       │
       ▼
[OrbitLootHandler.Tick] ───► IsBotAliveAndValid() == false ───► Cancela _cts e encerra sessão
       │
       ▼ (se vivo no início da tx)
[RunTransactionAsync] ───► IsBotAliveAndValid() conferido imediatamente antes de chamar vmethod_1
       │
       ├── Se bot morreu ───► Aborta sem chamar vmethod_1 (evita NRE no host FIKA)
       └── Se bot vivo   ───► Executa transação com segurança
```

---

## 7. Riscos e dependências

- **Compatibilidade FIKA:** A guarda evita invocar o despacho de rede para entidades destruídas, resolvendo a causa raiz do NRE no host headless.
- **Rollback de Itens:** Requer rastrear quais itens foram movidos no `TransferRigContentsAsync`. Se o `SwapInPlaceAsync` falhar, uma passagem reversa recoloca os itens no colete original.
- **Isolamento de Compilação:** Compilar com `Orbit.csproj` direcionado para pastas de build locais sem tocar em `.spt-path` ou `D:/SPT`.

---

## 8. Checklist de implementação

- [ ] Modificar `mods/ORBIT/modded-V2/Orbit/Orbit.csproj` (remover PostBuild externo, SemVer `1.2.3`).
- [ ] Modificar `mods/ORBIT/modded-V2/Orbit/Plugin.cs` (atualizar `OrbitVersion = "1.2.3"`).
- [ ] Implementar `IsBotAliveAndValid()` e guardas em `mods/ORBIT/modded-V2/Orbit/Looting/OrbitLootHandler.cs`.
- [ ] Implementar descarte de waypoints de loose loot inválidos em `OrbitLootHandler.cs` e `LootContainerAction.cs`.
- [ ] Substituir acessos inseguros de `gameObject` por `player.IsUnityNull()` em `LootContainerAction.cs` (linhas 127, 307, 372, 419).
- [ ] Atualizar `RigScorer.IsArmoredRig` para checar `ArmorHolderComponent`.
- [ ] Implementar guarda de incompatibilidade com `ArmorVest` e rollback em `RigSwapper.cs`.

---

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | ✅ | Limpeza e cancelamento de `CancellationTokenSource` por sessão de raid, sem timers pendentes. |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | Operações de loot de bot isoladas exclusivamente para instâncias de `BotOwner`, respeitando `_fikaBot`. |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; TODOS os overrides auditados — AP-03 | ✅ | Invocação e verificação direta via APIs públicas de `BotOwner`, `InventoryController` e componentes EFT. |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | Manipulação de inventário via `InteractionsHandlerClass.QuickFindAppropriatePlace` e `MoveItemOrder`. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | Nenhum estado estático retém referências de bots, itens ou waypoints de raids anteriores. |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade — AP-05 | N/A | Este item não adiciona novas propriedades BepInEx. |
| 7 | Re-invocação de método patcheado tem reentry-guard/`ReversePatch` — AP-07 | N/A | Nenhuma chamada recursiva aos métodos patcheados. |
| 8 | Flags/caches de intercept validados contra o contexto atual após troca — AP-08 | ✅ | `InvalidTargetEncountered` e listas de armas são resetados a cada sessão de saque iniciada. |
| 9 | Todo patch-point reconfirmado no `.cs` do dump; "não existe" conferido no `types-index.json` — AP-09 | ✅ | `ArmorHolderComponent` verificado no `types-index.json` e no dump de `Assembly-CSharp`. |
| 10 | Skill EFT usada como lever confirmada não-inerte — AP-10 | N/A | Nenhuma skill do EFT usada como alavanca funcional. |
| 11 | Pacote FIKA próprio: envelope de comprimento + só `TryGet*` — AP-11 | N/A | O mod não cria pacote de rede próprio, apenas utiliza o `InventoryController` canônico. |
