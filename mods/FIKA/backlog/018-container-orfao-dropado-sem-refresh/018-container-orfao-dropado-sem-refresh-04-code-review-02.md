# 018 — Container dropado/órfão não sincroniza entre host e convidado (item fantasma travado) · Code Review 02

**Mod:** FIKA
**Spec técnica:** [018-container-orfao-dropado-sem-refresh-02-spec-tech.md](018-container-orfao-dropado-sem-refresh-02-spec-tech.md)
**As-built:** [018-container-orfao-dropado-sem-refresh-05-asbuild.md](018-container-orfao-dropado-sem-refresh-05-asbuild.md)
**Criado:** 2026-09-26

> Memória consultada: `mods/FIKA/memory/sessions.md`, snapshot + Sessão 8-10 — nada novo desde a review 01, nenhuma pendência 🔴 relacionada. Rodada de validação após aplicação dos 3 achados da review 01 (CR-01-01/02/03, todos ✅ Aplicados) — build local confirmado sem erros antes desta rodada.
> Docs técnicos lidos (gatilho disparado): `spt-antipatterns.md` (obrigatório) + `docs/technical/fika-packet-desync-prevention-plan.md` (já coberto na review 01, revalidado aqui contra o código pós-fix).

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 1 · Total: 1

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| [CR-02-01](#cr-02-01--b--bug-latente--🟡-médio--✅-aplicado-em-2026-09-26) | B | 🟡 | Gatilhos (proativo e reativo) só olham o container de ORIGEM (`From`) — inserir item num container órfão (`To`) nunca dispara sync proativo | ✅ Aplicado 2026-09-26 |

## Pontos

### CR-02-01 · B — Bug Latente · 🟡 Médio · ✅ Aplicado em 2026-09-26

**Gatilhos (proativo e reativo) só olham o container de ORIGEM (`From`) — inserir item num container órfão (`To`) nunca dispara sync proativo**

**Local:** [`MoveOperationDescriptorPatch.cs:57-94`](../../modded-V2-instavel/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/MoveOperationDescriptorPatch.cs#L57-L94), [`SplitOperationDescriptorPatch.cs:57-97`](../../modded-V2-instavel/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/SplitOperationDescriptorPatch.cs#L57-L97), [`FikaClient.cs:784-822`](../../modded-V2-instavel/Fika-Plugin/Fika.Core/Networking/FikaClient.cs#L784-L822) (`TryRequestOrphanedContainerResync`)

**Problema:** Tanto o gatilho proativo (broadcast após reconciliação) quanto o reativo (pedido em falha) resolvem `ResolveOwner` **exclusivamente sobre `fromAddress`** — o container de onde o item SAIU:

```csharp
// MoveOperationDescriptorPatch.cs / SplitOperationDescriptorPatch.cs
var resolution = InventoryPatchDiagnostics.ResolveOwner(fromAddress.Value);   // só a origem
```

```csharp
// FikaClient.cs — TryRequestOrphanedContainerResync
var result = Player.ToItemAddress(moveDescriptor.From);   // só a origem, nunca .To
```

Se um jogador MOVE ou DIVIDE um item **pra dentro** de um container órfão (`toAddress`) — por exemplo, guardar um carregador solto dentro de um colete já dropado — nenhum dos dois gatilhos verifica se o **destino** é órfão. O container de destino nunca é sincronizado proativamente com outros peers que já o conheciam.

**Por que importa:** É exatamente a mesma classe de bug que o item 018 existe pra resolver, só que na direção contrária (inserção, não remoção). Não é um buraco permanente — o gatilho REATIVO ainda serve de rede de segurança: se outro peer, mais tarde, tentar uma operação sobre esse container e ela falhar por conflito de conteúdo, o pedido de resync dispara e corrige. Mas até que isso aconteça, qualquer peer que já conhecia esse container fica com uma cópia desatualizada (item inserido que ele não vê) — voltando ao sintoma original (item fantasma) especificamente para o caminho de inserção.

**Sugestão:** Em ambos os patches, checar `ResolveOwner` também sobre `toAddress.Value` (não só `fromAddress.Value`), e disparar o broadcast se QUALQUER um dos dois lados resolver como órfão (a origem OU o destino podem ter mudado de conteúdo relevante). Exemplo pro `MoveOperationDescriptorPatch.cs`:

```csharp
if (FikaBackendUtils.IsServer)
{
    var fromResolution = InventoryPatchDiagnostics.ResolveOwner(fromAddress.Value);
    if (hadDivergence && fromResolution.IsOrphaned)
    {
        var excludePeer = (player is FikaPlayer fikaPlayer) ? Singleton<FikaServer>.Instance.GetPeerById(fikaPlayer.NetId) : null;
        Singleton<FikaServer>.Instance.BroadcastOrphanedContainerSync(fromResolution.RootItem, excludePeer);
    }

    var toResolution = InventoryPatchDiagnostics.ResolveOwner(toAddress.Value);
    if (toResolution.IsOrphaned && (fromResolution.RootItem == null || toResolution.RootItem.Id != fromResolution.RootItem.Id))
    {
        var excludePeer = (player is FikaPlayer fikaPlayer) ? Singleton<FikaServer>.Instance.GetPeerById(fikaPlayer.NetId) : null;
        Singleton<FikaServer>.Instance.BroadcastOrphanedContainerSync(toResolution.RootItem, excludePeer);
    }
}
```

Nota: o broadcast do destino **não deveria** exigir `hadDivergence` (que só mede desvio na ORIGEM) — inserir num container órfão é relevante mesmo quando a origem do item não divergiu nada. A checagem de "mesmo container" (`toResolution.RootItem.Id != fromResolution.RootItem.Id`) evita mandar dois broadcasts redundantes quando origem e destino são o mesmo container órfão (ex.: reorganizar itens dentro do mesmo colete dropado).

Mesmo tratamento em `SplitOperationDescriptorPatch.cs`. Em `FikaClient.cs` (`TryRequestOrphanedContainerResync`), adicionar a mesma checagem sobre `.To` pro gatilho reativo.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada com uma adaptação: como `OwnerResolution` é `readonly struct` (não referência), usei `InventoryPatchDiagnostics.OwnerResolution?` (nullable) pra guardar o resultado da checagem da origem só quando `hadDivergence` for verdadeiro, evitando chamar `ResolveOwner` duas vezes sem necessidade. A checagem do destino (`toAddress`/`toResolution`) é sempre feita, independente de `hadDivergence` — exatamente como a sugestão pedia.

**Aplicação:** `MoveOperationDescriptorPatch.cs`/`SplitOperationDescriptorPatch.cs` — adicionada checagem de `ResolveOwner(toAddress.Value)` com broadcast próprio, evitando duplicar quando origem e destino são o mesmo container. `FikaClient.cs` (`TryRequestOrphanedContainerResync`) — refatorado pra resolver `fromAddress` E `toAddress` do descritor, com novo helper `RequestOrphanedContainerResync(MongoID)` reaproveitado pros dois casos (pode disparar até 2 pedidos se origem e destino forem containers órfãos diferentes).

## Histórico

| Data | Evento |
|---|---|
| 2026-09-26 | Code review 02 criada — 1 achado (0🔴/0🟠/1🟡/0🟢), foco em revalidar os 3 fixes da review 01 (todos corretos) e procurar cobertura ausente |
| 2026-09-26 | Aplicação de 1 achado via `/apply-code-review` — CR-02-01. Build local validado (0 erros). |
