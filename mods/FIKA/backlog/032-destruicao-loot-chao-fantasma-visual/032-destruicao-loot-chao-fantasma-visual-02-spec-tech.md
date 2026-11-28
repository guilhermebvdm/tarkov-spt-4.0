# 032 — Destruição de Loot do Chão e Auto-Cura de Fantasma Visual · Spec Técnica
> **Nota 2026-11-17:** o fork `modded-V4-teste-sync` citado neste documento foi migrado inteiro para `modded-V4/` (Fika.Core 2.10.6) e pode ser apagado. Onde o texto diz `modded-V4-teste-sync`, leia `modded-V4`; frases como "não aplicado no `modded-V4`" descrevem o estado da época.

**Mod:** FIKA
**Spec funcional:** [032-destruicao-loot-chao-fantasma-visual-01-spec.md](032-destruicao-loot-chao-fantasma-visual-01-spec.md)
**Fork:** `modded-V4-teste-sync`
**Criado:** 2026-11-02

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT deve citar `arquivo.cs:linha`. Wiki SPT e fontes externas só como complemento.

## 1. Estratégia

A correção atua no cliente em `ClientInventoryOperationHandler.cs` em dois momentos estratégicos:
1. **Pós-Execução Bem-Sucedida (`HandleResult`):**
   Quando uma operação de inventário concluir com sucesso no cliente e no servidor, verificamos se a origem da operação era o chão (`moveOp.From is GClass3390`, onde `GClass3390` é o endereço de mundo `OwnerItself`). Se for o caso, localizamos o `LootItem` em `Singleton<GameWorld>.Instance.LootList` correspondente a `moveOp.Item.Id`. Se ele ainda estiver instanciado na cena, chamamos diretamente `Singleton<GameWorld>.Instance.DestroyLoot(lootItem)`. Isso suprime a dependência frágil do evento nativo `RemoveItemEvent`.
2. **Tratamento de Rejeição de Dono Inexistente (`ReceiveStatusFromServer`):**
   Quando `serverStatus.Status == EOperationStatus.Failed` e o erro contiver `"Could not find item owner with id"` (gerado por `GameWorld.cs:2415`), e a operação referenciar uma tentativa de saque do chão (`From is GClass3390`), o cliente executa uma auto-cura: busca o `LootItem` pelo ID do item na cena e chama `DestroyLoot(lootItem)`, removendo o fantasma visual imediatamente.

## 2. Pontos de patch e alvos no Assembly

| Alvo (Assembly) | Papel / Conceito | Motivo |
|---|---|---|
| [`GClass3390.cs:1-68`](../../../../references/eft-decompiled/Assembly-CSharp/GClass3390.cs#L1) | `EFT.InventoryLogic.OwnerItself` | Identifica se a origem da operação de inventário é o chão do mundo. |
| [`EFT/GameWorld.cs:1570-1597`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L1570) | `GameWorld.DestroyLoot(IKillableLootItem loot)` | Método canônico do EFT para remover o `LootItem` da `LootList` e devolver o GameObject ao pool (`AssetPoolObject.ReturnToPool`). |
| [`EFT/GameWorld.cs:2411-2415`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L2411) | `GameWorld.ToItemAddress` | Lança o erro `GClass1524` (`"Could not find item owner with id: " + ItemOwnerId`) quando o dono no mundo não existe mais. |

## 3. Novas propriedades F12 (BepInEx)

N/A: Comportamento corretivo interno transparente, sem necessidade de configuração pelo usuário.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs` | MODIFICAR | Adicionar verificação e destruição ativa de `LootItem` em `HandleResult` (sucesso) e em `ReceiveStatusFromServer` (auto-cura de rejeição de dono inexistente). |
| `Fika.Core/FikaPlugin.cs` | MODIFICAR | Bump de versão SemVer: `2.10.5` -> `2.10.6`. |
| `Fika.Core/Fika.Core.csproj` | MODIFICAR | Bump de versão SemVer: `<Version>2.10.5</Version>` -> `<Version>2.10.6</Version>`. |

## 5. Stubs de código

```csharp
// mods/FIKA/modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs
// ref: item 032 — Prevenção de resíduo 3D de loot do chão
private void CleanupWorldLootItemIfPresent(Item item)
{
    if (item == null || !Singleton<GameWorld>.Instantiated)
    {
        return;
    }

    try
    {
        var gameWorld = Singleton<GameWorld>.Instance;
        var lootItem = gameWorld.LootList.OfType<LootItem>().FirstOrDefault(x => x.ItemId == item.Id);
        if (lootItem != null)
        {
            gameWorld.DestroyLoot(lootItem);
        }
    }
    catch (Exception ex)
    {
        FikaGlobals.LogError($"CleanupWorldLootItemIfPresent falhou para item {item?.Id}: {ex}");
    }
}
```

## 6. Fluxo de dados

```
[A] Convidado clica em "Take" no item do chão
       ↓
[B] ClientInventoryController envia InventoryPacket ao Host
       ↓
[C] Host processa operação com sucesso, move item para o perfil do convidado e destrói LootItem no Host
       ↓
[D] Host responde EOperationStatus.Succeeded
       ↓
[E] ClientInventoryOperationHandler.HandleResult no cliente:
    1. Executa Operation.Dispose()
    2. Identifica From is GClass3390
    3. Chama CleanupWorldLootItemIfPresent(item)
    4. GameWorld.DestroyLoot remove o 3D físico da cena imediatamente
```

E no fluxo de recuperação (Auto-Cura):
```
[A] Convidado clica em resíduo fantasma
       ↓
[B] Host rejeita com "Could not find item owner with id"
       ↓
[C] ClientInventoryOperationHandler.ReceiveStatusFromServer detecta rejeição de item do chão
       ↓
[D] Localiza o LootItem fantasma pelo ID e chama GameWorld.DestroyLoot
       ↓
[E] Modelo 3D desaparece da tela e raycast é limpo
```

## 7. Riscos e dependências

- **Risco de destruir loot que não deveria ser destruído:**
  - *Mitigação:* Apenas destrói se a operação for `MoveOperationClass` e `From is GClass3390` com `ItemId` estritamente idêntico ao item movido.
- **Risco de concorrência com pool de objetos (`AssetPoolObject`):**
  - *Mitigação:* `DestroyLoot` é o método canônico do EFT e já faz a checagem de pool internamente; a chamada é executada na Unity Main Thread durante `HandleResult`.

## 8. Checklist de implementação

- [ ] Implementar helper `CleanupWorldLootItemIfPresent(string itemId)` em `ClientInventoryOperationHandler.cs`.
- [ ] Chamar `CleanupWorldLootItemIfPresent` em `HandleResult` para operações concluídas com sucesso onde `Operation is MoveOperationClass moveOp && moveOp.From is GClass3390`.
- [ ] Chamar `CleanupWorldLootItemIfPresent` em `ReceiveStatusFromServer` para rejeições com erro `"Could not find item owner"` onde a operação tentava mover do chão.
- [ ] Atualizar versão SemVer para `2.10.6` em `FikaPlugin.cs` e `Fika.Core.csproj`.
- [ ] Compilar localmente na pasta do mod e certificar 0 erros.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | ✅ | N/A: opera sobre `GameWorld.LootList` que só existe durante raid ativa e é descartada pelo Unity na destruição da cena. |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | `ClientInventoryOperationHandler` é instanciado e operado exclusivamente para o jogador local (`FikaPlayer.IsYourPlayer`). |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; TODOS os overrides auditados — AP-03 | ✅ | `GClass3390` resolvido como `OwnerItself` e `DestroyLoot` como método público direto de `GameWorld`. |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | Utiliza `GameWorld.DestroyLoot`, a mesmíssima API chamada nativamente por `LootItem.RemoveLootItem`. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | Objetos em `LootList` são descarregados com a cena de raid. |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade — AP-05 | ✅ | N/A: sem novas `ConfigEntry`. |
| 7 | Re-invocação de método patcheado tem reentry-guard — AP-07 | ✅ | N/A: não utiliza Harmony Patch nem interceptação de método recursivo. |
| 8 | Flags/caches de intercept validados contra o contexto atual — AP-08 | ✅ | Checagem instantânea direta em `GameWorld.LootList`. |
| 9 | Todo patch-point reconfirmado no `.cs` do dump — AP-09 | ✅ | Confirmado em `references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs:1570`. |
| 10 | Skill EFT confirmada não-inerte — AP-10 | ✅ | N/A: sem manipulação de skills EFT. |
| 11 | Pacote FIKA próprio: envelope, validação, airbag — AP-11 | ✅ | N/A: sem novos pacotes de rede; utiliza callbacks existentes de inventário. |

## Histórico

| Data | Evento |
|---|---|
| 2026-11-02 | Spec técnica elaborada |

