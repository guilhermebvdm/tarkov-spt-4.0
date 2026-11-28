# 018 — Container dropado/órfão não sincroniza entre host e convidado (item fantasma travado) · Spec Técnica

**Mod:** FIKA
**Spec funcional:** [018-container-orfao-dropado-sem-refresh-01-spec.md](018-container-orfao-dropado-sem-refresh-01-spec.md)
**Criado:** 2026-09-26

> Fonte primária: código do fork (`mods/FIKA/modded-V2-instavel/`) + `references/eft-decompiled/Assembly-CSharp/InventoryDescriptorClass.cs` (estrutura nativa reaproveitada, não um novo patch sobre ela).

## 1. Estratégia

Não é necessário interceptar "o momento do drop" (não existe patch algum sobre `ThrowDescriptorClass` hoje, e criar um adicionaria complexidade nova). Em vez disso, reaproveita-se a detecção de "dono órfão" **que já existe** em `InventoryPatchDiagnostics.DescribeGhostOwner` (hoje só usada pra gerar uma string de log) — transformando-a numa checagem programática. Sempre que `MoveOperationDescriptorPatch`/`SplitOperationDescriptorPatch` processam uma operação com sucesso sobre um item cujo container raiz é órfão, o host transmite o estado atual completo daquele container (via `InventoryDescriptorClass`, serializado pelos métodos `PutItemDescriptor`/`GetItemDescriptor` já existentes e corrigidos no item 019) pra todos os outros peers conectados — substituindo a cópia local deles pelo estado real, e disparando o refresh visual que falta hoje.

**Dois gatilhos, não um** (ref: PA-02-02, review 02): o caminho original (proativo — host transmite após reconciliar com sucesso) não fecha o caso onde a divergência já aconteceu antes de qualquer reconciliação bem-sucedida ser observada por um peer específico (ex.: reconexão no meio da raid — confirmado no log do kavera, que reabilitou os patches de rede 5 vezes ao longo da sessão). Por isso, o desenho final tem um segundo caminho, reativo: quando `HandleInventoryPacket` falha ao processar um descritor por conflito de posição/conteúdo num container órfão, o peer que falhou **pede** o estado atual daquele container ao host, em vez de só logar e desistir — mesmo pacote (`OrphanedContainerSyncPacket`), com um campo `IsRequest` (mesmo padrão já usado por `InteractableInitPacket`).

**Só o host transmite** (ref: PA-02-01, review 02): `MoveOperationDescriptorPatch`/`SplitOperationDescriptorPatch` disparam em qualquer peer (confirmado: `ObservedInventoryController`, usada por qualquer cliente espelhando outro jogador, também implementa `Interface18`) — a chamada de broadcast só acontece quando `FikaBackendUtils.IsServer` é verdadeiro.

**Destruir + reconstruir, não "atualizar in-place"** (ref: pesquisa desta rodada — `EFTItemSerializerClass.DeserializeItem` sempre cria um `Item` novo via `ItemFactoryClass`, nunca atualiza um objeto existente; não existe API nativa equivalente a "reaplicar descriptor num item já vivo" pra um container solto no mundo — `ObservedPlayer.SetInventory` é específico de corpo de jogador). O lado que recebe o pacote (proativo ou resposta a pedido) usa o mesmo padrão já existente em `FikaClientGameWorld.CreateReconnectQuestItem` (reconexão no meio da raid): destrói a representação física local antiga (`GameWorld.DestroyLoot`) e recria do zero na mesma posição/rotação (`PoolManagerClass.CreateLootPrefab` + `GameWorld.CreateLootWithRigidbody`/`CreateStaticLoot`, conforme o item antigo usava física ou não).

**Preservação de status "conhecido/pesquisado" por peer** (ref: pesquisa desta rodada): o status "já sei o que tem aqui"/"já pesquisei" não vive no `Item` — vive numa tabela por jogador (`PlayerSearchControllerClass.Dictionary_0`/`HashSet_1`/`HashSet_2`, indexada por **referência de objeto**, não por MongoID). Como o destruir/reconstruir troca a referência, esse status seria perdido por padrão (o item voltaria a aparecer listrado, exigindo "procurar" de novo, mesmo pra quem já tinha pesquisado). Por isso, antes de destruir o item antigo, o handler consulta `MainPlayer.PlayerSearchController.IsItemKnown(...)`/`IsSearched(...)` (estado do jogador LOCAL, não um estado global); depois de criar o item novo, reaplica esse mesmo status via `SetItemAsKnown`/`SetItemAsSearched` (API pública em `IPlayerSearchController`, [IPlayerSearchController.cs:21-23](../../../../references/eft-decompiled/Assembly-CSharp/EFT/IPlayerSearchController.cs)) **só quando o status anterior era "conhecido"** — um peer que nunca viu o container continua sem ver (mecânica nativa de "procurar" preservada), e um peer que já conhecia (ex.: o próprio dono que dropou o item e já sabia o conteúdo) não é forçado a pesquisar de novo.

**Gatilho proativo exige divergência detectada, transmite pra todos** (decisão final desta rodada, revisada duas vezes — ver Histórico): o broadcast só dispara dentro do `if (!fromAddress.Value.Equals(itemResult.Value.Parent))` que `MoveOperationDescriptorPatch`/`SplitOperationDescriptorPatch` **já têm** (a mesma condição que hoje só gera o log "Desvio de localização detectado") — não em toda operação bem-sucedida sobre qualquer container órfão. Esse sinal (o cliente que originou a operação tinha uma visão desatualizada da posição do item) já é evidência direta de que aquele container específico divergiu de verdade; looting de rotina (ex.: corpo de bot, nunca antes tocado por mais de um peer) praticamente nunca cai nesse branch, porque não há visão desatualizada pra reconciliar. Isso resolve o mesmo problema que uma restrição por tipo de dono (`EOwnerType`) resolveria, sem precisar diferenciar "container que já foi de jogador humano" de "container que sempre foi de bot" — critério que nem estava confirmado como confiável no Assembly. Quando dispara, transmite pra **todos** os peers (não só pra quem já demonstrou interesse) — cogitou-se restringir também o alcance (registrar quais peers já interagiram com aquele container e mandar só pra eles), descartado por adicionar estado novo (uma lista por container, com lifecycle próprio) sem necessidade real, já que o gatilho em si já é raro o bastante.

Alternativas descartadas:
- **Reusar `WorldLootPacket`** — descartado (ver item 018, referências): é um mecanismo de snapshot único de todo o mapa, usado só na entrada em raid, com uma trava que lança erro se vier vazio ("algo deu muito errado") — não foi desenhado pra ser chamado de novo no meio da raid.
- **Interceptar `ThrowDescriptorClass`** — descartado: criaria um NOVO ponto de patch pra detectar "o momento em que um container vira órfão", quando a detecção já existente (`DescribeGhostOwner`, acionada a cada operação sobre o container) já cobre isso de forma reativa e mais simples — não importa quando o container virou órfão, importa que a próxima operação sobre ele detecta essa condição e desencadeia o resync.

## 2. Pontos de patch

| Alvo (fork FIKA) | Tipo | Motivo |
|---|---|---|
| [`InventoryPatchDiagnostics.cs`](../../modded-V2-instavel/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/InventoryPatchDiagnostics.cs) | Refatorar `DescribeGhostOwner` pra também expor um resultado programático (item raiz + booleano "é órfão") | Hoje só retorna string de log; a lógica de resolução já existe, só precisa ser reaproveitável |
| [`MoveOperationDescriptorPatch.cs:54-60`](../../modded-V2-instavel/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/MoveOperationDescriptorPatch.cs#L54-L60) | Dentro do `if (!fromAddress.Value.Equals(...))` (divergência JÁ detectada) **e `FikaBackendUtils.IsServer`** (ref: PA-02-01), se o container é órfão, disparar broadcast proativo do estado atual | Ponto onde a divergência foi observada em log real (rig do usuário) |
| [`SplitOperationDescriptorPatch.cs:54-60`](../../modded-V2-instavel/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/SplitOperationDescriptorPatch.cs#L54-L60) | Mesmo tratamento de `MoveOperationDescriptorPatch` | Mesma classe de operação, mesmo risco |
| `Networking/Packets/World/` (novo arquivo) | CRIAR novo pacote `OrphanedContainerSyncPacket` (com campo `IsRequest`, mesmo padrão de `InteractableInitPacket`) | Carrega o `InventoryDescriptorClass` do container órfão (resposta) ou só o `MongoID` (pedido), reaproveitando `PutItemDescriptor`/`GetItemDescriptor` (item 019) |
| `Networking/FikaServer.cs`/`FikaClient.cs` (registro de pacote) | MODIFICAR | Registrar o novo pacote, seguindo o padrão "Frame Zero" já usado pelos demais |
| `Networking/FikaClient.cs`/`FikaServer.Callbacks.cs` (`HandleInventoryPacket`) | MODIFICAR (ref: PA-02-02) | No caminho de falha ("is taken by another item"/"because it contains item") sobre container órfão, envia pedido de resync (`IsRequest = true`) em vez de só logar |

## 3. Novas propriedades F12 (BepInEx)

N/A — não introduz nenhuma `ConfigEntry`.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `Main/Patches/InventoryPatches/InventoryPatchDiagnostics.cs` | MODIFICAR | `DescribeGhostOwner` refatorado; nova sobrecarga/método retorna o item raiz do container e se ele é órfão, sem quebrar a assinatura existente usada nos logs |
| `Main/Patches/InventoryPatches/MoveOperationDescriptorPatch.cs` | MODIFICAR | Após `moveResult` ter sucesso, se o container era órfão **e `FikaBackendUtils.IsServer`**, chama o broadcast proativo do novo pacote |
| `Main/Patches/InventoryPatches/SplitOperationDescriptorPatch.cs` | MODIFICAR | Mesmo tratamento |
| `Networking/Packets/World/OrphanedContainerSyncPacket.cs` | CRIAR | Pacote novo — `IsRequest` (bool) + `MongoID` do item raiz do container + `InventoryDescriptorClass` serializado via `PutItemDescriptor` (só presente quando `!IsRequest`) |
| `Networking/FikaServer.cs` | MODIFICAR | Método de broadcast (`BroadcastOrphanedContainerSync`, chamado só pelo host) — envia pra todos os peers exceto quem originou a operação. Handler de pedido (`OnOrphanedContainerSyncPacketReceived` do lado servidor): recebe `IsRequest = true`, responde com o estado atual direto pro peer que pediu |
| `Networking/FikaClient.Callbacks.cs` | MODIFICAR | Handler de recepção do broadcast/resposta (`IsRequest = false`): desserializa, localiza o `LootItem` local por `MongoID`, captura status conhecido/pesquisado + posição/rotação/modo física, destrói e recria (`GameWorld.DestroyLoot` + `PoolManagerClass.CreateLootPrefab` + `CreateLootWithRigidbody`/`CreateStaticLoot`), reaplica o status conhecido/pesquisado se já existia (`SetItemAsKnown`/`SetItemAsSearched`) |
| `Networking/FikaClient.cs` (`HandleInventoryPacket`) | MODIFICAR | Novo método `TryRequestOrphanedContainerResync`, chamado no branch de falha (`!result.Succeeded`) — resolve o container raiz da operação e, se órfão, envia `OrphanedContainerSyncPacket` com `IsRequest = true` pro host, em vez de só logar o erro |

## 5. Stubs de código

```csharp
// Main/Patches/InventoryPatches/InventoryPatchDiagnostics.cs
// ref: item 018 do backlog — refatoração pra expor resultado programático,
// mantendo DescribeGhostOwner (log) funcionando como já funciona hoje.
internal static class InventoryPatchDiagnostics
{
    public readonly record struct OwnerResolution(Item RootItem, bool IsOrphaned, string OwnerNetId);

    public static OwnerResolution ResolveOwner(ItemAddress address)
    {
        var containerItem = address?.Container?.ParentItem;
        var rootItem = containerItem?.Owner?.RootItem;
        if (rootItem == null)
        {
            return new(rootItem, false, null); // sem árvore resolvível — não tratar como órfão sem certeza
        }

        var players = Singleton<IFikaNetworkManager>.Instance?.CoopHandler?.Players;
        if (players != null)
        {
            foreach (var kvp in players)
            {
                if (kvp.Value?.InventoryController?.RootItem?.Id == rootItem.Id)
                {
                    return new(rootItem, false, kvp.Key.ToString());
                }
            }
        }

        return new(rootItem, true, null);
    }

    public static string DescribeGhostOwner(ItemAddress ghostAddress)
    {
        // corpo existente mantido, agora podendo internamente chamar ResolveOwner
        // pra evitar duplicar a lógica de busca em CoopHandler.Players.
    }
}
```

```csharp
// Main/Patches/InventoryPatches/MoveOperationDescriptorPatch.cs — trecho já existente
// (linhas 54-60, item 012), só com a chamada nova adicionada dentro do branch de
// divergência JÁ detectada. Mesmo tratamento em SplitOperationDescriptorPatch.cs.
if (!fromAddress.Value.Equals(itemResult.Value.Parent))
{
    FikaGlobals.LogWarning($"[MoveOperationDescriptorPatch] Desvio de localização detectado para item {itemResult.Value.Id} (esperado: {fromAddress.Value}, real no host: {itemResult.Value.Parent}). Dono do container esperado: {InventoryPatchDiagnostics.DescribeGhostOwner(fromAddress.Value)}. Auto-reconciliando origem.");

    // ref: item 018 do backlog — decisão final (ver Histórico): só transmite quando a
    // divergência foi detectada de verdade (este branch), nunca em toda operação
    // bem-sucedida — exclui naturalmente looting de rotina sobre corpo de bot etc.
    if (FikaBackendUtils.IsServer)
    {
        var resolution = InventoryPatchDiagnostics.ResolveOwner(fromAddress.Value);
        if (resolution.IsOrphaned)
        {
            // TODO confirmar durante /code-mod: resolver o NetPeer de `player` (via
            // FikaServer.GetPeerById + algum NetId exposto por IPlayer/FikaPlayer) pra
            // excluir quem originou a operação do broadcast — evita que o próprio autor
            // veja o container "piscar" (destruir/recriar) logo depois da própria ação
            // bem-sucedida. Sem isso, passar null funciona (o handler de recepção
            // simplesmente reconstrói igual ao que já tinha — sem dado incorreto, só
            // um flicker visual evitável).
            Singleton<FikaServer>.Instance.BroadcastOrphanedContainerSync(resolution.RootItem, null);
        }
    }
}
```

```csharp
// Networking/Packets/World/OrphanedContainerSyncPacket.cs
// ref: item 018 do backlog — dois usos do mesmo pacote (ref: PA-02-02):
// IsRequest=true (peer -> host): "meu container X está divergente, manda o estado real" (Data vazio).
// IsRequest=false (host -> peer(s)): estado atual completo do container, proativo (após
// reconciliação com sucesso) ou em resposta a um pedido. Mesmo padrão de InteractableInitPacket.
// Reusa PutItemDescriptor/GetItemDescriptor (já corrigidos, item 019).
public class OrphanedContainerSyncPacket : INetSerializable
{
    public bool IsRequest;
    public MongoID RootItemId;
    public byte[] Data; // InventoryDescriptorClass serializado — só presente quando !IsRequest

    public void Serialize(NetDataWriter writer)
    {
        writer.Put(IsRequest);
        writer.PutMongoID(RootItemId);
        if (!IsRequest)
        {
            writer.PutBytesWithLength(Data);
        }
    }

    public void Deserialize(NetDataReader reader)
    {
        IsRequest = reader.GetBool();
        RootItemId = reader.GetMongoID();
        if (!IsRequest)
        {
            Data = reader.GetBytesWithLength();
        }
    }
}
```

```csharp
// Networking/FikaServer.cs — método de broadcast proativo, chamado pelos patches de
// Move/Split só quando FikaBackendUtils.IsServer (ref: PA-02-01) e o container é órfão.
// ref: PA-01-01 — assinaturas corrigidas contra o código real (FikaPlayer.cs:1643
// pro padrão de SerializeItem; FikaServer.cs:683 pro método de envio correto).
public void BroadcastOrphanedContainerSync(Item rootContainerItem, NetPeer excludePeer)
{
    var writer = new NetDataWriter();
    var descriptor = EFTItemSerializerClass.SerializeItem(rootContainerItem, FikaGlobals.SearchControllerSerializer);
    writer.PutItemDescriptor(descriptor);
    OrphanedContainerSyncPacket packet = new()
    {
        IsRequest = false,
        RootItemId = rootContainerItem.Id,
        Data = writer.Data
    };
    SendData(ref packet, DeliveryMethod.ReliableOrdered, excludePeer);
}

// Networking/FikaServer.Callbacks.cs — lado servidor: responde a um pedido pontual
// (ref: PA-02-02), reusando o mesmo serializador do broadcast proativo.
private void OnOrphanedContainerSyncPacketReceived(OrphanedContainerSyncPacket packet, NetPeer peer)
{
    if (!packet.IsRequest)
    {
        return; // servidor só responde a pedidos; não deveria receber uma resposta
    }

    var rootItem = FikaGlobals.FindItemById(packet.RootItemId);
    if (rootItem == null)
    {
        return; // container não existe mais (extraído, destruído) — nada a responder
    }

    var writer = new NetDataWriter();
    writer.PutItemDescriptor(EFTItemSerializerClass.SerializeItem(rootItem, FikaGlobals.SearchControllerSerializer));
    OrphanedContainerSyncPacket response = new()
    {
        IsRequest = false,
        RootItemId = rootItem.Id,
        Data = writer.Data
    };
    SendDataToPeer(ref response, DeliveryMethod.ReliableOrdered, peer);
}
```

```csharp
// Networking/FikaClient.Callbacks.cs — recepção de uma resposta/broadcast (IsRequest=false).
// Não existe API nativa pra "atualizar in-place" a árvore de um item já vivo no mundo
// (EFTItemSerializerClass.DeserializeItem sempre cria um Item novo via ItemFactoryClass) —
// mesma conclusão que levou FikaClientGameWorld.CreateReconnectQuestItem (reconexão em raid)
// a destruir + recriar a representação física. Reaproveitamos o mesmo padrão aqui:
// GameWorld.DestroyLoot + PoolManagerClass.CreateLootPrefab + CreateLootWithRigidbody/CreateStaticLoot
// (GameWorld.cs:1557-1581, 1616, 1812; PoolManagerClass.cs:1233; FikaClientGameWorld.cs:162-203).
private void OnOrphanedContainerSyncPacketReceived(OrphanedContainerSyncPacket packet)
{
    if (packet.IsRequest)
    {
        return; // cliente nunca deveria receber um pedido, só respostas/broadcasts
    }

    if (!Singleton<GameWorld>.Instantiated)
    {
        return;
    }

    var gameWorld = Singleton<GameWorld>.Instance;
    var idString = (string)packet.RootItemId;

    // Mesmo padrão de busca usado internamente por GameWorld.DestroyLoot(string id)
    // (GameWorld.cs:1559) — não existe lookup público dedicado por MongoID pra loot solto.
    var oldLootItem = gameWorld.LootList.OfType<LootItem>().FirstOrDefault(x => x.ItemId.Equals(idString));
    if (oldLootItem == null)
    {
        return; // este peer nunca teve esse container "conhecido" localmente — nada a atualizar
    }

    var oldItem = oldLootItem.Item;
    var mainPlayer = gameWorld.MainPlayer;
    var playerSearchController = mainPlayer?.PlayerSearchController; // IPlayerSearchController — expõe SetItemAsKnown/SetItemAsSearched (ISearchController, tipo de Player.SearchController, não expõe)
    var wasKnown = playerSearchController != null && playerSearchController.IsItemKnown(oldItem);
    var wasSearched = wasKnown && oldItem is SearchableItemItemClass oldSearchable && playerSearchController.IsSearched(oldSearchable);

    var position = oldLootItem.transform.position;
    var rotation = oldLootItem.transform.rotation;
    var hadRigidbody = oldLootItem.RigidBody != null;

    var reader = new NetDataReader(packet.Data);
    var descriptor = reader.GetItemDescriptor();
    var newItem = descriptor.Deserialize();

    gameWorld.DestroyLoot(oldLootItem);

    var gameObject = Singleton<PoolManagerClass>.Instance.CreateLootPrefab(newItem, ECameraType.Default, null);
    gameObject.SetActive(true);
    gameObject.transform.position = position;
    gameObject.transform.rotation = rotation;

    if (hadRigidbody)
    {
        gameWorld.CreateLootWithRigidbody(gameObject, newItem, newItem.ShortName, false, null, out var _, false, true, 0f);
    }
    else
    {
        gameWorld.CreateStaticLoot(gameObject, newItem, newItem.ShortName, false, null);
    }

    // Preserva o status "conhecido/pesquisado" DESTE peer — nunca marca como conhecido algo
    // que ele não sabia antes (mecânica nativa de "procurar" continua valendo pra quem nunca
    // viu o container); só carrega o status pra frente quando já existia.
    if (wasKnown)
    {
        playerSearchController.SetItemAsKnown(newItem, raiseEvents: false);
        if (wasSearched && newItem is SearchableItemItemClass newSearchable)
        {
            playerSearchController.SetItemAsSearched(newSearchable);
        }
    }
}

// Networking/FikaClient.cs (HandleInventoryPacket) — ref: PA-02-02, gatilho reativo: quando a
// operação falha (qualquer motivo — sem depender do texto da mensagem, mesma filosofia "amplo
// e barato" do gatilho proativo) sobre um endereço de origem cujo container raiz é órfão, pede
// resync ao host em vez de só logar e desistir.
private void TryRequestOrphanedContainerResync(BaseDescriptorClass descriptor)
{
    ItemAddress fromAddress;
    if (descriptor is MoveDescriptorClass moveDescriptor)
    {
        var result = Player.ToItemAddress(moveDescriptor.From);
        if (result.Failed) { return; }
        fromAddress = result.Value;
    }
    else if (descriptor is SplitDescriptorClass splitDescriptor)
    {
        var result = Player.ToItemAddress(splitDescriptor.From);
        if (result.Failed) { return; }
        fromAddress = result.Value;
    }
    else
    {
        return; // item 018 só cobre Move/Split — mesmo escopo de MoveOperationDescriptorPatch/SplitOperationDescriptorPatch
    }

    var resolution = InventoryPatchDiagnostics.ResolveOwner(fromAddress);
    if (!resolution.IsOrphaned)
    {
        return;
    }

    OrphanedContainerSyncPacket request = new()
    {
        IsRequest = true,
        RootItemId = resolution.RootItem.Id
    };
    // ref: assinatura de FikaClient.SendData é diferente da de FikaServer.SendData
    // (cliente só fala com o host — sem NetPeer, só broadcast:false por padrão).
    SendData(ref request, DeliveryMethod.ReliableOrdered);
}

// Chamada no branch de falha já existente de HandleInventoryPacket:
// if (!result.Succeeded)
// {
//     _logger.LogError($"HandleInventoryPacket::Unable to process descriptor from netId {packet.NetId}, error: {result.Error}");
//     TryRequestOrphanedContainerResync(packet.Descriptor);
//     return;
// }
```

## 6. Fluxo de dados

```
Gatilho proativo (caminho de sucesso):
[A] Item dropado (equipado → chão) → nenhuma ação nova necessária nesse instante.
[B] Qualquer jogador manda operação (Move/Split) sobre item dentro do container órfão
  → [C] Patch reconcilia a operação (já existente, item 012), SÓ no host
       (FikaBackendUtils.IsServer — ref: PA-02-01; nos demais peers, que também
       processam o mesmo patch espelhando o jogador observado, nada de novo acontece)
  → [D] SÓ SE a reconciliação pegou uma divergência de verdade (`!fromAddress.Value.Equals(
       itemResult.Value.Parent)` — a mesma condição que já gera o log "Desvio de localização
       detectado") E o container é órfão (OwnerResolution.IsOrphaned): host serializa o estado
       ATUAL do container inteiro (pós-operação) e transmite (OrphanedContainerSyncPacket,
       IsRequest=false) pra todos os outros peers. Looting de rotina (sem divergência prévia
       pra reconciliar) não passa por este branch — não dispara nada.
  → [E] Cada peer que recebe: localiza seu `LootItem` local pelo mesmo `MongoID` (se não
       encontrar, não conhecia esse container — descarta a custo zero); captura status
       conhecido/pesquisado + posição/rotação/modo física; destrói a representação antiga
       (`GameWorld.DestroyLoot`) e recria do zero na mesma posição (`CreateLootPrefab` +
       `CreateLootWithRigidbody`/`CreateStaticLoot`); reaplica o status conhecido/pesquisado
       só se já existia (`SetItemAsKnown`/`SetItemAsSearched`) — nunca revela pra quem nunca
       tinha visto o container.

Gatilho reativo (caminho de falha — ref: PA-02-02, fecha o caso observado no log do kavera):
[F] Um peer recebe uma operação relayada (relay normal já existente) sobre um container
     órfão, mas sua cópia local já estava divergente o bastante pra a operação falhar
     ("is taken by another item"/"because it contains item [fantasma]").
  → [G] Em vez de só logar o erro, o peer que falhou identifica que o container é órfão
       e manda OrphanedContainerSyncPacket (IsRequest=true) pro host.
  → [H] Host responde com o estado atual (IsRequest=false, mesmo formato do gatilho
       proativo) direto pro peer que pediu.
  → [E] Mesmo tratamento de recepção do gatilho proativo.
```

## 7. Riscos e dependências

- **Não deve virar loop:** a recepção do pacote (passo [E]) faz destruir+recriar direto, nunca reprocessa como uma operação nova — não deve re-disparar `MoveOperationDescriptorPatch` nem gerar novo broadcast/pedido.
- **Só o host transmite/responde** (ref: PA-02-01) — `FikaBackendUtils.IsServer` guarda o gatilho proativo; o gatilho reativo (pedido) só é montado do lado cliente, e o host é o único que processa `IsRequest = true`.
- **Tamanho de payload e frequência:** um container com conteúdo é bem menor que o snapshot completo do mapa (`WorldLootPacket`) ou o perfil completo de um jogador (`SendCharacterPacket`); e o gatilho proativo só dispara dentro do branch de divergência já detectada (ver §1/§6[D]) — looting de rotina (corpo de bot, container nunca antes divergido) não gera tráfego nenhum. Resolve PA-03-01 (review 03) sem precisar diferenciar tipo de dono.
- **Destruir/recriar tem custo visual local, mas só pro peer que já conhecia o container** — o `LootItem` físico pisca (destrói + recria no mesmo instante), aceitável porque só acontece em resposta a uma operação real de outro jogador sobre aquele container, não em loop nem por polling.
- **Status conhecido/pesquisado é por peer, não global** — `MainPlayer.PlayerSearchController` é sempre o do jogador LOCAL rodando o código; cada peer aplica a própria preservação de status de forma independente, sem depender do que outros peers sabiam.
- **Interação em andamento com o item destruído** — se o próprio peer local estivesse com um menu/drag aberto sobre o item exato que acabou de ser destruído (cenário raro: outro jogador mexeu no MESMO container que este peer está olhando no mesmo instante), a UI pode referenciar um objeto morto por um frame. Não tratado nesta rodada — mesma categoria de corner case que `RaiseRefreshEvent` (TRL-Fixes #2) já assume aceitável hoje; registrar como débito técnico se aparecer em teste real.
- **Depende do item 019** (correção do `PutItemDescriptor`) já estar aplicada — está (v2.4.9), então serializar o container repetidamente (uma vez por operação reconciliada ou por pedido) não corre risco de deixar `_bufferWriter` sujo entre chamadas.
- **Interação com item 012** (`MoveOperationDescriptorPatch`/`SplitOperationDescriptorPatch`) — este item só adiciona uma chamada extra no fim do caminho de sucesso já existente; a reconciliação de origem em si não muda.
- **Não fecha 100% dos casos instantaneamente** — o gatilho reativo (pedido) só dispara na PRÓXIMA tentativa de operação sobre o container; um container nunca mais tocado por ninguém depois de divergir fica com a cópia velha até alguém tentar mexer nele de novo. Aceitável dado o corner case já registrado na spec funcional ("container nunca reaberto — não deve gerar overhead desnecessário").

## 8. Checklist de implementação

- [x] Refatorar `InventoryPatchDiagnostics.cs`: extrair `ResolveOwner` programático, mantendo `DescribeGhostOwner` funcionando (chama `ResolveOwner` internamente).
- [x] Criar `OrphanedContainerSyncPacket.cs` (com campo `IsRequest`).
- [x] Registrar o pacote novo em `FikaServer.cs`/`FikaClient.cs` (padrão "Frame Zero").
- [x] `FikaServer.cs`: `BroadcastOrphanedContainerSync` (broadcast proativo, chamado só pelo host).
- [x] `FikaServer.Callbacks.cs`: handler que responde a `IsRequest=true` com o estado atual (via `gameWorld.FindItemById`, `SendDataToPeer`).
- [x] `MoveOperationDescriptorPatch.cs`: dentro do branch de divergência já detectada (`!fromAddress.Value.Equals(itemResult.Value.Parent)`), checar `FikaBackendUtils.IsServer && ResolveOwner(fromAddress.Value).IsOrphaned` e chamar `Singleton<FikaServer>.Instance.BroadcastOrphanedContainerSync` (ref: PA-02-01, decisão final sobre PA-03-01).
- [x] `SplitOperationDescriptorPatch.cs`: mesmo tratamento.
- [x] `FikaClient.cs` (`HandleInventoryPacket`): criado `TryRequestOrphanedContainerResync(BaseDescriptorClass)` (pattern-match `MoveDescriptorClass`/`SplitDescriptorClass` → `Player.ToItemAddress(.From)` → `ResolveOwner` → se órfão, `SendData(ref request, DeliveryMethod.ReliableOrdered)`); chamado no branch `!result.Succeeded` (ref: PA-02-02/PA-02-03).
- [x] Handler de recepção em `FikaClient.Callbacks.cs` (`OnOrphanedContainerSyncPacketReceived`): ignora se `IsRequest=true`; localiza `LootItem` local por `MongoID` (`GameWorld.LootList.OfType<LootItem>()`); captura status conhecido/pesquisado (`MainPlayer.PlayerSearchController.IsItemKnown`/`IsSearched`) + posição/rotação/modo física (`RigidBody != null`); `GameWorld.DestroyLoot` + desserializa (`descriptor.Deserialize()`) + `PoolManagerClass.CreateLootPrefab` + `CreateLootWithRigidbody`/`CreateStaticLoot`; reaplica status via `SetItemAsKnown`/`SetItemAsSearched` só se já era conhecido. Guard `Singleton<PoolManagerClass>.Instantiated` adicionado (ref: PA-03-02); `performPickUpValidation: false` na recriação com física (ref: PA-03-03).
- [x] Bump de versão do `Fika.Core` (minor — funcionalidade nova, não só bugfix pontual): 2.4.9 → 2.5.0.
- [x] Atualizar `mods/FIKA/mod-backlog.md` (linha do item 018 → 🟢).

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid — AP-01 | ✅ | Pacote/estado não persiste entre raids; `_bufferWriter`/pool de pacotes já seguem o ciclo de vida padrão do `FikaServer`/`FikaClient`, recriados por raid (confirmado no item 015, `NetManagerUtils.cs:55-56`) |
| 2 | Filtro MainPlayer/Fika — AP-02 | N/A | Já roda em contexto Fika (rede) por definição |
| 3 | Alvos ofuscados/virtuais — AP-03 | N/A | Não é patch sobre Assembly-CSharp; extensão do fork + pacote novo |
| 4 | Mudança de estado via API canônica — AP-04 | ✅ | Reusa `EFTItemSerializerClass`/`InventoryDescriptorClass` nativos, `GameWorld.DestroyLoot`/`CreateLootWithRigidbody`/`CreateStaticLoot` (mesmo padrão de `FikaClientGameWorld.CreateReconnectQuestItem`) e `IPlayerSearchController.SetItemAsKnown`/`SetItemAsSearched` — todas APIs públicas nativas, nenhuma reimplementação própria |
| 5 | Estado entre raids | N/A | Container órfão e seu conteúdo só existem durante a raid |
| 6 | ConfigEntry — AP-05 | N/A | Nenhuma `ConfigEntry` nova |
| 7 | Reentry-guard — AP-07 | ✅ | Recepção faz destruir+recriar direto, não reprocessa como operação — sem risco de recursão |
| 8 | Flags/caches revalidados — AP-08 | ✅ | Status conhecido/pesquisado é lido do `PlayerSearchController` do peer LOCAL **antes** de destruir o objeto antigo e reaplicado no objeto novo condicionalmente (nunca marcado como conhecido se não era) — revalida contra o estado atual do peer receptor, não assume nada do remetente |
| 9 | Patch-point reconfirmado no dump — AP-09 | ✅ | `InventoryDescriptorClass` confirmado em `references/eft-decompiled/Assembly-CSharp/InventoryDescriptorClass.cs` |
| 10 | Skill EFT como lever — AP-10 | N/A | Não usa skill do EFT |
| 11 | Pacote FIKA próprio — AP-11 | ✅ | `OrphanedContainerSyncPacket` segue o padrão: campos simples + `TryGet*` implícito via `INetSerializable`, sem estado estático próprio além do já existente (`_bufferWriter`, já corrigido no item 019) |

## Histórico

| Data | Evento |
|---|---|
| 2026-09-26 | Spec técnica criada via `/create-technical-spec` — desenho reaproveita `InventoryPatchDiagnostics` (diagnóstico já existente), `PutItemDescriptor`/`GetItemDescriptor` (corrigidos no item 019) e o padrão de `RaiseRefreshEvent` (TRL-Fixes #2); `WorldLootPacket` e interceptar `ThrowDescriptorClass` descartados como alternativas |
| 2026-09-26 | Review técnica 01 — achado PA-01-01 (🟡) resolvido: `SerializeItem` corrigido pra 2 argumentos (confirmado contra `EFTItemSerializerClass.cs:103` e precedente em `FikaPlayer.cs:1643`); `SendDataToAll` (inexistente) trocado por `SendData` (confirmado em `FikaServer.cs:683`) |
| 2026-09-26 | Review técnica 02 (autoiniciada, a pedido do usuário) — 3 achados resolvidos: PA-02-01 (🔴, guarda `FikaBackendUtils.IsServer` — o patch dispara em qualquer peer, não só host), PA-02-02 (🟡, adicionado gatilho reativo de pedido de resync, fechando o caso observado no log do kavera onde a operação falha em vez de suceder), PA-02-03 (🟢, assinatura de `SendData` do cliente corrigida) |
| 2026-09-26 | Spec técnica atualizada (fora de rodada de review formal, a pedido do usuário) — mecanismo de "atualizar item existente" (bloqueado desde a review 02) resolvido: destruir + recriar via `GameWorld.DestroyLoot`/`CreateLootWithRigidbody`/`CreateStaticLoot` (mesmo padrão de `FikaClientGameWorld.CreateReconnectQuestItem`); adicionada preservação de status conhecido/pesquisado por peer (`IPlayerSearchController.SetItemAsKnown`/`SetItemAsSearched`), evitando regressão na mecânica nativa de "procurar"; decisão de manter o gatilho proativo amplo (sem exigir divergência detectada) reavaliada e confirmada após considerar e descartar uma versão mais restrita; stubs de `OnOrphanedContainerSyncPacketReceived` (cliente) e `TryRequestOrphanedContainerResync` completados com API real |
| 2026-09-26 | Review técnica 03 (autoiniciada) — 3 achados (PA-03-01 🟡, PA-03-02/03 🟢) sobre o mecanismo de destruir/recriar recém-fechado. **Revisão da entrada anterior:** a decisão "manter gatilho amplo" registrada acima foi revertida após discussão adicional com o usuário sobre PA-03-01 — gatilho proativo final exige divergência já detectada (`!fromAddress.Value.Equals(itemResult.Value.Parent)`, mesmo branch do log "Desvio de localização detectado"), mas continua transmitindo pra todos os peers (não só quem demonstrou interesse) — resolve o tráfego desnecessário em looting de corpo de bot sem precisar diferenciar tipo de dono nem rastrear interesse por peer (ambas alternativas consideradas e descartadas). PA-03-02/03 permanecem pendentes pro `/code-mod`. |
