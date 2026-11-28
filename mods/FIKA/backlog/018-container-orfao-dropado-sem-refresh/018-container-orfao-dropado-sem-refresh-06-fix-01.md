# 018 — Fix 01 · Sync do item 018 destrói/recria corpo de bot/jogador em vez de ignorá-lo

**Mod:** FIKA
**Item raiz:** [018-container-orfao-dropado-sem-refresh-01-spec.md](018-container-orfao-dropado-sem-refresh-01-spec.md)
**Asbuild:** [018-container-orfao-dropado-sem-refresh-05-asbuild.md](018-container-orfao-dropado-sem-refresh-05-asbuild.md)
**Criado:** 2026-09-26
**Disparado por:** feedback in-raid (usuário + amigos de teste)

## Contexto

Usuários de teste reportaram que, jogando com um build já contendo o item 018 (v2.5.0, code-review 01 aplicado), o "rig fantasma" continuava acontecendo — tanto ao reabrir um rig dropado várias vezes quanto ao **saquear corpos de bot/jogador morto**, com cada tentativa adicionando mais uma cópia bugada. Não acontecia na primeira tentativa, só depois de algumas interações (aleatório).

Investigação em conversa (várias teorias descartadas ao longo do caminho — SPT-Foldables/`FoldableComponent` foi cogitado e **descartado** após confirmar no Assembly que esse componente é nativo e já serializado corretamente, `EFTItemSerializerClass.cs:577-582`) convergiu pra uma teoria do usuário: será que estamos tratando o corpo como se fosse um item dropado comum?

## Causa raiz

Confirmado: `Corpse` (a classe que representa qualquer corpo de bot/jogador morto) **é uma subclasse de `LootItem`** ([Corpse.cs:16](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Interactive/Corpse.cs#L16) — `public class Corpse : LootItem`).

`InventoryPatchDiagnostics.ResolveOwner` (usado por todo o item 018) resolve o "dono" de um item comparando contra `CoopHandler.Players` — um corpo nunca aparece ali (não é jogador ativo), então **qualquer item equipado num corpo morto é classificado como "órfão"**, exatamente como um rig dropado. Isso já era sabido e intencional desde a review 03 (PA-03-01) — mas o problema é o que acontece DEPOIS dessa classificação:

O handler de recepção (`FikaClient.Callbacks.cs`, `OnOrphanedContainerSyncPacketReceived`) localiza o container pelo `MongoID` via `gameWorld.LootList.OfType<LootItem>().FirstOrDefault(...)`. Como `Corpse` é um `LootItem`, essa busca **encontra o corpo** quando o item raiz resolvido é um corpo — e o handler prossegue chamando `GameWorld.DestroyLoot` seguido de `PoolManagerClass.CreateLootPrefab` + `CreateLootWithRigidbody`/`CreateStaticLoot`, exatamente como faria pra um rig dropado comum.

Só que um corpo tem uma representação MUITO mais complexa (malha do corpo, ragdoll, customização visual, animação) do que um item de loot simples — recriá-lo como "item genérico" produz um resultado incompleto/quebrado, plausivelmente explicando o "fantasma acumulando".

Confirmado contra o FIKA original (`mods/FIKA/original/`, a pedido do usuário) que reforça essa conclusão: existe um sistema **dedicado e separado** só pra corpo (`CorpsePositionSyncer.cs`, `CorpsePositionPacket.cs`, `ObservedCorpseCulling.cs`) que sincroniza **apenas a posição do ragdoll**, nunca o conteúdo/inventário. Em nenhum lugar do FIKA original existe (ou existiu) um mecanismo de resincronizar conteúdo de corpo via destruir/recriar — confirma que corpo nunca foi projetado pra passar por esse tipo de operação.

## Mudanças aplicadas

| Arquivo | Mudança |
|---|---|
| `Main/Patches/InventoryPatches/InventoryPatchDiagnostics.cs` | `OwnerResolution` ganha novo campo `IsCorpse`; `ResolveOwner` passa a checar se o root item corresponde a um `Corpse` em `GameWorld.LootList` |
| `Main/Patches/InventoryPatches/MoveOperationDescriptorPatch.cs` | Gatilho proativo (origem e destino) passa a exigir `IsOrphaned && !IsCorpse` |
| `Main/Patches/InventoryPatches/SplitOperationDescriptorPatch.cs` | Mesmo tratamento |
| `Networking/FikaClient.cs` | Gatilho reativo (origem e destino) passa a exigir `IsOrphaned && !IsCorpse` |
| `Networking/FikaClient.Callbacks.cs` | Segunda camada de proteção: `OnOrphanedContainerSyncPacketReceived` retorna cedo se `oldLootItem is Corpse`, mesmo que algo bypasse a checagem de `ResolveOwner` |
| `FikaPlugin.cs` / `Fika.Core.csproj` | Versão 2.5.1 → 2.5.2 (patch) |

## Checklist de validação (obrigatório antes de marcar o fix como entregue)

- [x] Compila via build local sem erros (0 erros; DLL: `mods/FIKA/builds/Fika.Core-v2.5.2.dll`)
- [ ] **In-raid:** comportamento corrigido observado em raid real (saquear corpo repetidamente + reabrir rig dropado repetidamente, sem acúmulo de fantasma)
- [ ] **Fika/multiplayer:** sem regressão com outros players — validar que rig dropado continua sincronizando normalmente (não regrediu o item 018 original)
- [ ] **raid1 → exit → raid2:** sem estado vazado entre raids
- [ ] **alt-F4 / morte / MIA:** teardown idempotente, sem exceção no LogOutput.log
- [ ] Memória do mod atualizada (`/update-memory`) com a lição do fix

## Histórico

| Data | Evento |
|---|---|
| 2026-09-26 | Fix criado e implementado — causa raiz confirmada via leitura direta do Assembly (`Corpse : LootItem`) e do FIKA original (sistema dedicado de corpo, nunca ressincroniza conteúdo) |
