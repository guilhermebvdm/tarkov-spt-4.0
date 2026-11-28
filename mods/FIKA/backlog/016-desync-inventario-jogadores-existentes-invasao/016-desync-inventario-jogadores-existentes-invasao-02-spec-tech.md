# 016 — Desync de inventário de jogadores que já estavam na raid ao invadir raid em andamento · Spec Técnica

**Mod:** FIKA
**Target:** `mods/FIKA/modded-V4/`
**Spec funcional:** [016-desync-inventario-jogadores-existentes-invasao-01-spec.md](016-desync-inventario-jogadores-existentes-invasao-01-spec.md)
**Criado:** 2026-10-13

> **Memória consultada:** `mods/FIKA/memory/sessions.md`, topo (snapshot + pendências) + Sessão 16 (2026-10-13), que registra a investigação de código que originou esta spec técnica. Pendências que afetam esta tarefa: `P-16.1` (validação in-game pendente do port 010/014/015 em `modded-V4` — não bloqueia, é validação de outro trabalho no mesmo fork) e `P-16.2` (esta própria avaliação, resolvida por esta spec). Nenhuma pendência 🔴.
>
> **Docs técnicos lidos (gatilho disparado):** `docs/technical/spt-antipatterns.md` (obrigatório) — AP-01 (lifecycle), AP-02 (filtro MainPlayer/Fika), AP-08 (estado stale através de troca de contexto), AP-11 (pacote FIKA próprio) revisados quanto a aplicabilidade (ver §9).
>
> Fonte primária: código do próprio FIKA em `mods/FIKA/modded-V4/` (não é patch sobre Assembly-CSharp — é modificação direta do nosso fork, mesmo padrão dos itens 014/015). Toda referência de linha foi conferida nesta sessão contra o arquivo atual do fork.

## 0. Nota de investigação — dois mecanismos de falha distintos, confirmados por leitura direta do código

A spec funcional (`01-spec.md`) descreve o sintoma ("cópia do invasor diverge e não se recupera") sem nomear classes. Esta investigação achou **dois mecanismos de falha diferentes**, ambos reais e ambos no caminho de `EPacketType.Serializable` (o mesmo canal citado na investigação do item 015):

**Mecanismo 1 — descarte silencioso, sem log nenhum (causa primária, corrigida por esta spec):**

`FikaClient.OnInventoryPacketReceived` ([`FikaClient.Callbacks.cs:885-891`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs#L885-L891)):

```csharp
private void OnInventoryPacketReceived(InventoryPacket packet)
{
    if (_coopHandler.Players.TryGetValue(packet.NetId, out var playerToApply))
    {
        HandleInventoryPacket(packet, playerToApply);
    }
}
```

Se `_coopHandler.Players.TryGetValue(packet.NetId, ...)` retornar `false` — ou seja, o invasor ainda não processou o registro desse jogador — **o pacote é descartado sem nenhum log, sem nenhuma métrica, sem absolutamente nenhum rastro.** Isso não é um bug de exceção/crash (como o item 015); é um `if` sem `else`.

A janela exata em que isso acontece: `CoopHandler.Players` só ganha a entrada do `netId` em [`CoopHandler.cs:487`](../../modded-V4/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs#L487) (`Players.Add(netId, otherPlayer);`), dentro de `SpawnObservedPlayer` — um método **assíncrono** (`await ObservedPlayer.CreateObservedPlayer(...)`, [`CoopHandler.cs:468`](../../modded-V4/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs#L468), que carrega assets/animator/etc. e leva frames reais). O jogador já é CONHECIDO pelo sistema antes disso (`SendCharacterPacket.Execute` chama `CoopHandler.QueueProfile` tão logo o pacote chega, [`SendCharacterPacket.cs:39`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs#L39)), mas só vira uma entrada em `Players` depois de passar pela fila (`_spawnQueue`) e pelo carregamento assíncrono. Qualquer `InventoryPacket` referente a esse `netId` que chegue nesse intervalo — que pode ser vários frames, não um instante — é perdido sem rastro algum.

Este mecanismo cobre exatamente o cenário documentado no log real do usuário (vários jogadores do esquadrão, invasão de raid): operações chegando pro invasor logo depois da conexão, referentes a jogadores cujo `SendCharacterPacket` ainda estava em trânsito/carregamento.

**Mecanismo 2 — falha logada mas sem recuperação, pra jogador já conhecido (fora de escopo desta spec, ver §7):**

`FikaClient.HandleInventoryPacket` ([`FikaClient.cs:719-758`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaClient.cs#L719-L758)) já loga explicitamente quando `CreateOperationFromDescriptor` falha (linha 737: `"HandleInventoryPacket::Unable to process descriptor from netId {packet.NetId}, error: {result.Error}"` — a mensagem EXATA citada no log real do usuário e nas Referências da spec funcional). Esse caminho já tem rastro (não é silencioso) e já é parcialmente mitigado pelo mecanismo de correção de localização do item 012 ([`ClientInventoryOperationHandler.cs`](../../modded-V4/Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs)). Resolver esse mecanismo por completo exigiria um protocolo de resync de estado (pedir ao host o estado atual de um item específico) que não existe hoje — escopo maior, tratado como risco residual aceito nesta primeira iteração (§7), não como bloqueador.

**Armadilha de implementação identificada antes de escrever o stub (importante):** `InventoryPacket` é um **pacote pooled** (`IPoolSubPacket`, [`InventoryPacket.cs:7`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/InventoryPacket.cs#L7)) — seu `Dispose()` zera `NetId`/`CallbackId`/`Descriptor` quando o pacote volta pro pool, o que acontece logo depois do handler retornar. **Guardar a referência ao `InventoryPacket` em si numa fila pra processar depois é incorreto** — por isso o design abaixo extrai `CallbackId` e `Descriptor` (este último não é pooled; é alocado por `reader.GetPolymorph<BaseDescriptorClass>()` a cada pacote) **antes** de retornar do handler, guardando só esses dois valores — nunca o `InventoryPacket` goleado em si.

**Mecanismo 1b — o mesmo gap existe no HOST, não só no invasor (achado em `/review-technical-spec` 01, PA-01-01):**

`FikaServer.OnInventoryPacketReceived(InventoryPacket packet, NetPeer peer)` ([`FikaServer.Callbacks.cs:838-889`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs#L838-L889)) tem o **mesmo** `if (_coopHandler.Players.TryGetValue(...)) { ... }` sem `else` — e o host usa o MESMO `CoopHandler.SpawnObservedPlayer` (método compartilhado, não duplicado entre host/cliente) pra registrar o `ObservedPlayer` de cada peer humano que se conecta. Um jogador que acabou de entrar (invadindo ou não) e já começou a gerar operações sobre o PRÓPRIO inventário, antes do HOST terminar de registrá-lo em `_coopHandler.Players`, tem essa operação descartada do lado **autoritativo** — pior que perder no invasor, porque aí a operação nunca chega a mais ninguém (nem é broadcast pros outros peers). Esta spec cobre os dois lados (ver §1, §5).

## 1. Estratégia

Sem patch Harmony — modificação direta de cinco arquivos já nossos (`FikaClient.cs`, `FikaClient.Callbacks.cs`, `FikaServer.cs`, `FikaServer.Callbacks.cs`, `CoopHandler.cs`), mesmo padrão dos itens 014/015 (guarda defensiva + fila, não patch sobre Assembly-CSharp).

**Correção (Mecanismo 1, lado cliente):** quando `OnInventoryPacketReceived` não encontrar o jogador em `_coopHandler.Players`, em vez de descartar, **enfileirar** os dados essenciais do pacote (`CallbackId` + `Descriptor`, nunca o `InventoryPacket` pooled em si) numa fila por `netId`, com teto de tamanho (proteção contra crescimento ilimitado se um `netId` nunca se resolver — ex.: bot/jogador que nunca termina de spawnar). Quando `CoopHandler.SpawnObservedPlayer` finalmente registra esse `netId` em `Players` ([`CoopHandler.cs:487`](../../modded-V4/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs#L487)), a fila pendente desse `netId` é **drenada em ordem** (FIFO), processando cada operação enfileirada contra o jogador recém-registrado — exatamente como se tivesse chegado um instante depois, não perdida.

**Correção (Mecanismo 1b, lado host):** mesma ideia, fila própria em `FikaServer.cs`, mas a entrada guardada precisa incluir também o `NetPeer peer` (o host precisa dele pra `SendGenericPacketToPeer`/`SendDataToPeer` quando a operação for reprocessada — o cliente não precisa, só o host fala com múltiplos peers). O corpo de processamento do host é mais rico que o do cliente (monta `OperationCallbackPacket`, usa `_inventoryOperationHandlerPool`, faz broadcast via `SendGenericPacket`, envia `ResyncInventoryIdPacket` em caso de falha) — extraído pra um método compartilhável próprio do host, análogo mas **não idêntico** ao `ProcessInventoryDescriptor` do cliente. O ponto de drenagem é o MESMO `CoopHandler.cs:487` (método compartilhado entre host e cliente) — só a condicional que decide qual lado chamar muda (ver stub §5).

**Alternativas descartadas:**
- *Bloquear/esperar sincronamente dentro de `OnInventoryPacketReceived` até o jogador aparecer* — descartado: `OnNetworkReceive` roda no caminho de rede principal; bloquear ali travaria o processamento de TODOS os outros pacotes da conexão (prejudicaria até os jogadores já conhecidos), trocando um bug silencioso por uma trava perceptível. O padrão de fila-e-drena (já usado pelo próprio `CoopHandler` via `_spawnQueue`/`QueueProfile` pra resolver exatamente esse mesmo tipo de corrida de outra forma) é não-bloqueante.
- *Reenviar/pedir retransmissão ao host quando o pacote falha* — descartado para esta iteração: exigiria um novo protocolo de pedido-resposta (ACK negativo), superfície de mudança maior e arriscada; a fila local já resolve o caso concreto (dado já está em trânsito, só falta o destino existir) sem precisar de nova comunicação de rede.
- *Resolver via `RequestCharactersPacket` já existente, acelerando o carregamento* — descartado: `RequestCharactersPacket`/`SpawnObservedPlayer` já rodam o mais rápido possível; o gargalo é o carregamento assíncrono de assets do personagem (`ObservedPlayer.CreateObservedPlayer`), não algo que deva ser apressado (risco de regressão de performance/estabilidade pra ganho marginal). Enfileirar o lado que PODE esperar (uma operação de inventário, que não é visualmente perceptível por si só) é mais seguro que apressar o lado que não pode (carregamento do personagem).

## 2. Pontos de patch

| Alvo (fork FIKA) | Tipo | Motivo |
|---|---|---|
| [`FikaClient.Callbacks.cs:885-891`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs#L885-L891) (`OnInventoryPacketReceived`) | Modificar | Enfileira em vez de descartar quando o jogador ainda não é conhecido. |
| [`FikaClient.cs:719-758`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaClient.cs#L719-L758) (`HandleInventoryPacket`) | Modificar | Extrai a lógica central (resolução de controller + `CreateOperationFromDescriptor` + enqueue) pra um método novo compartilhável pelo caminho ao vivo e pela drenagem da fila. |
| [`FikaClient.cs:351-365`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaClient.cs#L351-L365) (`OnDestroy`) | Modificar | Loga (incondicional, mesmo espírito do item 014) qualquer fila pendente que nunca foi drenada até o fim da raid — rastro pro cenário residual "jogador nunca terminou de spawnar". |
| [`FikaServer.Callbacks.cs:838-889`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs#L838-L889) (`OnInventoryPacketReceived`) | Modificar | Mesma correção do lado cliente, espelhada: enfileira (`CallbackId`, `Descriptor`, `peer`) quando o jogador ainda não é conhecido (PA-01-01). |
| [`FikaServer.cs:586-610`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L586-L610) (`OnDestroy`) | Modificar | Mesmo log de fila não-drenada do lado cliente (PA-01-01). |
| [`CoopHandler.cs:487`](../../modded-V4/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs#L487) (`SpawnObservedPlayer`, logo após `Players.Add`) | Modificar | Dispara a drenagem da fila pendente desse `netId` no lado certo (cliente OU host), usando o acesso já existente a `Singleton<IFikaNetworkManager>.Instance` ([`CoopHandler.cs:480`](../../modded-V4/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs#L480), linha imediatamente anterior, mesmo padrão já em uso no método). |

Referências usadas pra confirmar a causa raiz (não são pontos de patch): `SendCharacterPacket.cs:39`, `RequestSubPackets.cs:387-428`, `InventoryPacket.cs` (inteiro, pra confirmar pooling).

## 3. Novas propriedades F12 (BepInEx)

N/A — correção de bug interno de rede, sem trade-off de UX que justifique um toggle. O teto de fila fica como constante interna.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs` | MODIFICAR | Novo campo `_pendingInventoryOperations` (fila por `netId`); `HandleInventoryPacket` refatorado para delegar a um novo método `ProcessInventoryDescriptor`; novo método público `FlushPendingInventoryOperations(int netId, FikaPlayer player)`; `OnDestroy` loga filas não-drenadas. |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs` | MODIFICAR | `OnInventoryPacketReceived` ganha o `else` que hoje não existe — enfileira em vez de descartar. |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs` | MODIFICAR | Mesmo padrão do lado host (PA-01-01): campo `_pendingInventoryOperations` (guardando também `NetPeer`), método compartilhável extraído do corpo atual de `OnInventoryPacketReceived`, `FlushPendingInventoryOperations(int netId, FikaPlayer player)`, `OnDestroy` loga filas não-drenadas. |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs` | MODIFICAR | `OnInventoryPacketReceived` ganha o `else` que hoje não existe — enfileira em vez de descartar (PA-01-01). |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs` | MODIFICAR | `SpawnObservedPlayer` chama `FlushPendingInventoryOperations` do lado certo (cliente ou host) logo após `Players.Add`. |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs` | MODIFICAR | Bump de versão (patch — fix de bug). |
| `Fika-Plugin/Fika.Core/Fika.Core.csproj` | MODIFICAR | `<Version>` acompanha o bump acima. |

## 5. Stubs de código

```csharp
// Networking/FikaClient.cs — novo campo + refatoração de HandleInventoryPacket

// ref: item 016 — fila de operações de inventário que chegaram ANTES do invasor terminar de
// registrar o jogador referido em CoopHandler.Players (CoopHandler.cs:487, assíncrono via
// SpawnObservedPlayer). Guarda só CallbackId+Descriptor, NUNCA o InventoryPacket em si (é
// IPoolSubPacket — Dispose() zera os campos assim que o handler ao vivo retorna).
private readonly Dictionary<int, List<(ushort CallbackId, BaseDescriptorClass Descriptor)>> _pendingInventoryOperations = new();
private const int MaxPendingInventoryOperationsPerPlayer = 64;
private int _droppedPendingInventoryOperationsCount;

// ref: item 016 — chamado pelo caminho ao vivo (via HandleInventoryPacket) e pela drenagem
// (via FlushPendingInventoryOperations). Lógica idêntica à que já existia em
// HandleInventoryPacket, só parametrizada por netId em vez de ler packet.NetId direto.
private void ProcessInventoryDescriptor(BaseDescriptorClass descriptor, ushort callbackId, int netId, FikaPlayer player)
{
    if (descriptor == null)
    {
        _logger.LogError("HandleInventoryPacket::Descriptor was null!");
        return;
    }

    var controller = player.InventoryController;
    if (controller != null)
    {
        try
        {
            if (controller is Interface18 networkController)
            {
                var result = networkController.CreateOperationFromDescriptor(descriptor);
                if (!result.Succeeded)
                {
                    _logger.LogError($"HandleInventoryPacket::Unable to process descriptor from netId {netId}, error: {result.Error}");
                    return;
                }

                _inventoryOperations.Enqueue(result.Value);
                HandleInventoryOperations();
            }
            else
            {
                _logger.LogError($"Player {player.Profile.GetCorrectedNickname()} is not allowed to process inventory operations. Operation: {descriptor.GetType().Name}");
            }
        }
        catch (Exception exception)
        {
            _logger.LogError($"HandleInventoryPacket::Exception thrown: {exception}");
        }
    }
    else
    {
        _logger.LogError("HandleInventoryPacket: inventory was null!");
    }
}

private void HandleInventoryPacket(InventoryPacket packet, FikaPlayer player)
{
    ProcessInventoryDescriptor(packet.Descriptor, packet.CallbackId, packet.NetId, player);
}

// ref: item 016 — chamado por OnInventoryPacketReceived (FikaClient.Callbacks.cs) quando
// _coopHandler.Players ainda não conhece netId. Extrai os dados ANTES do packet (pooled)
// voltar pro pool — nunca guarda o InventoryPacket em si.
private void QueuePendingInventoryOperation(InventoryPacket packet)
{
    if (!_pendingInventoryOperations.TryGetValue(packet.NetId, out var queue))
    {
        queue = [];
        _pendingInventoryOperations[packet.NetId] = queue;
    }

    if (queue.Count >= MaxPendingInventoryOperationsPerPlayer)
    {
        queue.RemoveAt(0);
        _droppedPendingInventoryOperationsCount++;
        if (_droppedPendingInventoryOperationsCount == 1 || _droppedPendingInventoryOperationsCount % 50 == 0)
        {
            _logger.LogWarning($"[CLIENT] Pending inventory queue for netId {packet.NetId} exceeded {MaxPendingInventoryOperationsPerPlayer} entries -- dropping oldest (#{_droppedPendingInventoryOperationsCount} so far). Jogador pode nunca ter terminado de spawnar.");
        }
    }

    queue.Add((packet.CallbackId, packet.Descriptor));
}

// ref: item 016 — chamado por CoopHandler.SpawnObservedPlayer logo após Players.Add(netId, ...).
public void FlushPendingInventoryOperations(int netId, FikaPlayer player)
{
    // ref: item 016 — TryGetValue + Remove em 2 passos de propósito (não o overload
    // Remove(key, out value)): não confirmado se a BCL exposta pelo runtime Mono/netstandard2.1
    // do jogo expõe esse overload (sem precedente de uso no resto do mod) — evitar risco de
    // erro de compilação por uma troca sem ganho real.
    if (!_pendingInventoryOperations.TryGetValue(netId, out var queue))
    {
        return;
    }
    _pendingInventoryOperations.Remove(netId);

#if DEBUG
    _logger.LogInfo($"FlushPendingInventoryOperations: Replaying {queue.Count} queued inventory operation(s) for netId {netId} ({player.Profile.GetCorrectedNickname()}).");
#endif
    foreach (var (callbackId, descriptor) in queue)
    {
        ProcessInventoryDescriptor(descriptor, callbackId, netId, player);
    }
}
```

```csharp
// Networking/FikaClient.cs — OnDestroy (trecho modificado)
private void OnDestroy()
{
    _netClient?.Stop();
    _genericPacket.Clear();
    _inventoryOperations?.Clear();

    // ref: item 016 — rastro incondicional (sem #if DEBUG) de qualquer fila que nunca foi
    // drenada até o fim da raid: o jogador referido nunca terminou de ser registrado em
    // CoopHandler.Players (cenário residual, ex.: ele saiu/caiu durante o próprio spawn).
    if (_pendingInventoryOperations.Count > 0)
    {
        var totalPending = 0;
        foreach (var queue in _pendingInventoryOperations.Values)
        {
            totalPending += queue.Count;
        }
        _logger.LogWarning($"[CLIENT] {totalPending} pending inventory operation(s) across {_pendingInventoryOperations.Count} netId(s) never flushed before raid end.");
    }
    _pendingInventoryOperations.Clear();

    PoolUtils.ReleaseAll();

    if (_fikaChat != null)
    {
        Destroy(_fikaChat);
    }

    FikaEventDispatcher.DispatchEvent(new FikaNetworkManagerDestroyedEvent(this));
}
```

```csharp
// Networking/FikaClient.Callbacks.cs — OnInventoryPacketReceived (trecho modificado)
private void OnInventoryPacketReceived(InventoryPacket packet)
{
    // ref: item 016 — antes, o `else` simplesmente não existia: um InventoryPacket pra um
    // netId ainda não registrado em _coopHandler.Players (janela assíncrona de
    // CoopHandler.SpawnObservedPlayer) era descartado sem log nenhum, pra sempre.
    if (_coopHandler.Players.TryGetValue(packet.NetId, out var playerToApply))
    {
        HandleInventoryPacket(packet, playerToApply);
    }
    else
    {
        QueuePendingInventoryOperation(packet);
    }
}
```

```csharp
// Networking/FikaServer.cs — mesmo padrão do cliente, mas guardando NetPeer também, e com
// o corpo de processamento específico do host (OperationCallbackPacket, pool de handlers,
// broadcast, ResyncInventoryIdPacket em caso de falha). ref: PA-01-01 (review 01)
private readonly Dictionary<int, List<(ushort CallbackId, BaseDescriptorClass Descriptor, NetPeer Peer)>> _pendingInventoryOperations = new();
private const int MaxPendingInventoryOperationsPerPlayer = 64;
private int _droppedPendingInventoryOperationsCount;

private void ProcessInventoryDescriptor(BaseDescriptorClass descriptor, ushort callbackId, int netId, FikaPlayer player, NetPeer peer)
{
    try
    {
        if (player.InventoryController is Interface18 inventoryController)
        {
            var result = inventoryController.CreateOperationFromDescriptor(descriptor);
#if DEBUG
            if (result.Succeeded)
            {
                ConsoleScreen.Log($"Received InvOperation: {result.Value.GetType().Name}, Id: {result.Value.Id}");
            }
#endif
            if (result.Failed)
            {
                _logger.LogError($"ItemControllerExecutePacket::Operation conversion failed: {result.Error}");
                SendGenericPacketToPeer(EGenericSubPacketType.OperationCallback,
                    OperationCallbackPacket.FromValue(netId, callbackId, EOperationStatus.Failed, result.Error.ToString()), peer);

                ResyncInventoryIdPacket resyncPacket = new(player.NetId);
                SendDataToPeer(ref resyncPacket, DeliveryMethod.ReliableOrdered, peer);
                return;
            }

            var handler = _inventoryOperationHandlerPool.Get();
            handler.Set(result, callbackId, netId, peer, this);
            SendGenericPacketToPeer(EGenericSubPacketType.OperationCallback,
                OperationCallbackPacket.FromValue(netId, callbackId, EOperationStatus.Started), peer);

            InventoryPacket replayPacket = InventoryPacket.FromValue(netId, result.Value);
            SendGenericPacket(EGenericSubPacketType.InventoryOperation, replayPacket, true, peer);
            handler.OperationResult.Value.method_1(handler.HandleResultDelegate);
        }
        else
        {
            throw new InvalidTypeException($"Inventory controller was not of type {nameof(Interface18)}!");
        }
    }
    catch (Exception exception)
    {
        _logger.LogError($"ItemControllerExecutePacket::Exception thrown: {exception}");
        SendGenericPacketToPeer(EGenericSubPacketType.OperationCallback,
            OperationCallbackPacket.FromValue(netId, callbackId, EOperationStatus.Failed, exception.Message), peer);

        ResyncInventoryIdPacket resyncPacket = new(player.NetId);
        SendDataToPeer(ref resyncPacket, DeliveryMethod.ReliableOrdered, peer);
    }
}

private void OnInventoryPacketReceived(InventoryPacket packet, NetPeer peer)
{
    if (_coopHandler.Players.TryGetValue(packet.NetId, out var playerToApply))
    {
        ProcessInventoryDescriptor(packet.Descriptor, packet.CallbackId, packet.NetId, playerToApply, peer);
    }
    else
    {
        // ref: item 016 (PA-01-01) — antes, o `else` não existia: operação do PRÓPRIO
        // personagem de um peer recém-conectado, chegando antes do host terminar de
        // registrá-lo em _coopHandler.Players, era descartada SEM propagar pra ninguém.
        QueuePendingInventoryOperation(packet, peer);
    }
}

private void QueuePendingInventoryOperation(InventoryPacket packet, NetPeer peer)
{
    if (!_pendingInventoryOperations.TryGetValue(packet.NetId, out var queue))
    {
        queue = [];
        _pendingInventoryOperations[packet.NetId] = queue;
    }

    if (queue.Count >= MaxPendingInventoryOperationsPerPlayer)
    {
        queue.RemoveAt(0);
        _droppedPendingInventoryOperationsCount++;
        if (_droppedPendingInventoryOperationsCount == 1 || _droppedPendingInventoryOperationsCount % 50 == 0)
        {
            _logger.LogWarning($"[SERVER] Pending inventory queue for netId {packet.NetId} exceeded {MaxPendingInventoryOperationsPerPlayer} entries -- dropping oldest (#{_droppedPendingInventoryOperationsCount} so far).");
        }
    }

    queue.Add((packet.CallbackId, packet.Descriptor, peer));
}

public void FlushPendingInventoryOperations(int netId, FikaPlayer player)
{
    if (!_pendingInventoryOperations.TryGetValue(netId, out var queue))
    {
        return;
    }
    _pendingInventoryOperations.Remove(netId);

#if DEBUG
    _logger.LogInfo($"FlushPendingInventoryOperations: Replaying {queue.Count} queued inventory operation(s) for netId {netId} ({player.Profile.GetCorrectedNickname()}).");
#endif
    foreach (var (callbackId, descriptor, peer) in queue)
    {
        ProcessInventoryDescriptor(descriptor, callbackId, netId, player, peer);
    }
}
```

```csharp
// Networking/FikaServer.cs — OnDestroy (trecho modificado, mesmo espírito do lado cliente)
private void OnDestroy()
{
    StopNatIntroduceRoutine();
    _cts?.Dispose();
    _cts = null;

    _netServer?.Stop();
    _genericPacket.Clear();

    // ref: item 016 (PA-01-01) — mesmo rastro incondicional do lado cliente.
    if (_pendingInventoryOperations.Count > 0)
    {
        var totalPending = 0;
        foreach (var queue in _pendingInventoryOperations.Values)
        {
            totalPending += queue.Count;
        }
        _logger.LogWarning($"[SERVER] {totalPending} pending inventory operation(s) across {_pendingInventoryOperations.Count} netId(s) never flushed before raid end.");
    }
    _pendingInventoryOperations.Clear();

    PoolUtils.ReleaseAll();
    _inventoryOperationHandlerPool?.Dispose();

    if (_fikaChat != null)
    {
        Destroy(_fikaChat);
    }
    if (_raidAdminUIScript != null)
    {
        Destroy(_raidAdminUIScript);
    }

    BotInventoryOperationHandlerPool.Clear();

    FikaEventDispatcher.DispatchEvent(new FikaNetworkManagerDestroyedEvent(this));
}
```

```csharp
// Main/Components/CoopHandler.cs — SpawnObservedPlayer (trecho modificado, logo após Players.Add)
// ref: item 016 (PA-01-01) — estende a condicional já planejada pro lado cliente com um
// braço pro host; mesmo ponto de patch, sem duplicar o `if (!Players.ContainsKey(netId))`.
if (!Players.ContainsKey(netId))
{
    Players.Add(netId, otherPlayer);

    // ref: item 016 — drena qualquer InventoryPacket que chegou ANTES deste exato ponto,
    // enquanto netId ainda não existia em Players (ver FikaClient/FikaServer.QueuePendingInventoryOperation).
    // Mesmo acesso a Singleton<IFikaNetworkManager>.Instance já usado na linha anterior deste
    // método (ObservedPlayers.Add).
    if (Singleton<IFikaNetworkManager>.Instance is FikaClient fikaClient)
    {
        fikaClient.FlushPendingInventoryOperations(netId, otherPlayer);
    }
    else if (Singleton<IFikaNetworkManager>.Instance is FikaServer fikaServer)
    {
        fikaServer.FlushPendingInventoryOperations(netId, otherPlayer);
    }
}
else
{
    _logger.LogError($"Trying to add {otherPlayer.Profile.Nickname} to list of players but it was already there!");
}
```

## 6. Fluxo de dados

```
Cenário A (jogador já conhecido -- sem regressão):
[Host] InventoryOperation acontece -> broadcast InventoryPacket -> [Invasor] OnInventoryPacketReceived
  -> _coopHandler.Players.TryGetValue(netId) == true -> HandleInventoryPacket (agora delega pra
  ProcessInventoryDescriptor) -> comportamento idêntico ao de hoje, 0 mudança perceptível.

Cenário B (bug original -- corrigido):
[Host] SendCharacterPacket do jogador X chega no invasor -> QueueProfile -> _spawnQueue
  -> (alguns frames depois) SpawnPlayer -> SpawnObservedPlayer (await CreateObservedPlayer,
  carregamento de assets) -- NESSE INTERVALO, [Host] já fez X mover um item -> InventoryPacket
  chega pro invasor -> OnInventoryPacketReceived -> Players.TryGetValue(netId de X) == false
  -> QueuePendingInventoryOperation (extrai CallbackId+Descriptor, NUNCA o InventoryPacket
  pooled) -> minutos/frames depois, SpawnObservedPlayer termina -> Players.Add(netId, X)
  -> FlushPendingInventoryOperations(netId, X) -> ProcessInventoryDescriptor roda a operação
  enfileirada contra X, já registrado -> resultado idêntico a se o pacote tivesse chegado um
  instante depois (não antes) do registro.

Cenário C (jogador nunca termina de spawnar -- residual, com rastro):
Fila de netId nunca é drenada (SpawnObservedPlayer nunca chama Players.Add pra esse netId,
ex.: X desconectou durante o próprio carregamento) -> FikaClient.OnDestroy (fim de raid)
loga incondicionalmente quantas operações ficaram pendentes e de quantos netIds -> visível
em qualquer log, sem precisar de build DEBUG.

Cenário D (Mecanismo 2 -- fora de escopo, comportamento inalterado):
Jogador já conhecido, mas CreateOperationFromDescriptor falha (estado realmente divergente,
não timing) -> log já existente de HandleInventoryPacket (linha 737) dispara igual a hoje --
este item não muda esse caminho (ver §7).

Cenário E (Mecanismo 1b, lado host -- PA-01-01, corrigido):
[Peer recém-conectado] já manda InventoryOperation sobre o PRÓPRIO personagem -> [Host]
  OnInventoryPacketReceived -> _coopHandler.Players.TryGetValue(netId do peer) == false
  (host ainda não terminou SpawnObservedPlayer pra esse peer) -> QueuePendingInventoryOperation
  (extrai CallbackId+Descriptor+peer) -> SpawnObservedPlayer termina -> Players.Add
  -> FlushPendingInventoryOperations -> ProcessInventoryDescriptor roda a operação, envia
  OperationCallbackPacket pro peer original E broadcast (via InventoryPacket.FromValue, não
  o packet original -- já descartado) pros demais -> todo mundo (não só o peer original)
  vê o resultado, diferente de hoje (onde a operação nunca saía do host).
```

## 7. Riscos e dependências

- **Escopo deliberadamente restrito a `InventoryPacket`.** O mesmo padrão de descarte silencioso (`if (_coopHandler.Players.TryGetValue(...)) { ... }` sem `else`) existe também em `OnCommonPlayerPacketReceived` e `OnWeaponPacketReceived` ([`FikaClient.Callbacks.cs:877-883`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs#L877-L883), `:893-899`). Não foram incluídos nesta correção: a spec funcional e o log real do usuário falam especificamente de operações de **inventário** (mover/juntar/adicionar item), não de posição/estado comum ou de arma. Replicar o mesmo tratamento pra esses dois casos, se algum dia produzirem sintoma observável, deve ser um item de backlog próprio — **não bundlar aqui** (lição explícita da Sessão 11 sobre o fork `modded-V2-instavel` ter agregado funcionalidades demais de uma vez, dificultando isolar causa raiz).
- **Mecanismo 2 (§0) é risco residual aceito, não resolvido por esta spec.** Uma operação que chega depois do jogador já ser conhecido, mas falha porque o estado local já divergiu de outra forma, continua caindo no log existente de `HandleInventoryPacket` sem recuperação automática. O item 012 (`ClientInventoryOperationHandler`) já mitiga parte desses casos; resolver o restante exigiria um protocolo de resync de item específico (pedido ao host), fora do escopo desta iteração.
- **`InventoryPacket` é pooled (`IPoolSubPacket`) — risco já neutralizado no design (§0), mas crítico de não regredir em `/code-mod`:** qualquer alteração futura que volte a guardar a referência ao `packet` em si (em vez de extrair `CallbackId`/`Descriptor` antes de retornar) reintroduziria um bug sutil de dados corrompidos/zerados na hora da drenagem — **conferir explicitamente no code-review.**
- **Incerteza explícita no stub do host (PA-01-01):** o caminho ao vivo de `FikaServer.OnInventoryPacketReceived` rebroadcast o `InventoryPacket` ORIGINAL recebido (`SendGenericPacket(..., packet, true, peer)`). No caminho de replay (fila drenada), esse `packet` original já foi descartado pelo pool — o stub §5 cria um `InventoryPacket` NOVO via `InventoryPacket.FromValue(netId, result.Value)`, reaproveitando o padrão já usado em outros pontos do mod pra originar um broadcast a partir de uma `BaseInventoryOperationClass` já criada (round-trip `Descriptor` → `CreateOperationFromDescriptor` → `ToDescriptor()` novamente). **Esta equivalência (`ToDescriptor()` reproduz um descriptor funcionalmente igual ao original) não foi confirmada por teste, só por leitura — validar explicitamente em `/code-review` e, se possível, com um teste manual onde a operação enfileirada seja observável pelos outros peers (não só pelo host).**
- **Ordem de registro em `Players` é FIFO por natureza da fila `_spawnQueue`** (`Queue<SpawnObject>`), então a ordem de chegada dos `SendCharacterPacket` é preservada; a fila de operações pendentes desta spec também é FIFO (`List<T>` com `Add`/iteração em ordem), preservando a ordem relativa das operações de um mesmo jogador — não introduz uma nova fonte de reordenação.
- **Bots passam pelo mesmo caminho que jogadores humanos** em `SpawnObservedPlayer` (parâmetro `isAi`, mesma linha `Players.Add`) — a correção beneficia igualmente operações de inventário de bots (ex.: looting) que cheguem durante a mesma janela, sem código extra.
- **Item 010 (Join In Progress)** é o cenário onde esta janela fica exposta com maior probabilidade (jogador entra bem depois do início real da raid, com mais operações acumuladas no sistema); nenhuma mudança de código no item 010 é necessária.
- **Itens 014/015** resolveram corridas análogas em pontos de patch vizinhos (`AddClientToBotEnemies`, `OnNetworkReceive` cases `PlayerState`/`BTR`) — este item completa a mesma classe de problema pro case `InventoryPacket`, que ambos deixaram deliberadamente intocado em seu próprio escopo.

## 8. Checklist de implementação

- [x] Adicionar `_pendingInventoryOperations`, `MaxPendingInventoryOperationsPerPlayer`, `_droppedPendingInventoryOperationsCount` em `FikaClient.cs`.
- [x] Extrair `ProcessInventoryDescriptor` a partir do corpo atual de `HandleInventoryPacket`; `HandleInventoryPacket` passa a delegar pra ela.
- [x] Adicionar `QueuePendingInventoryOperation` e `FlushPendingInventoryOperations` em `FikaClient.cs`, conforme stub §5.
- [x] Modificar `OnDestroy` pra logar filas não-drenadas antes de limpar `_pendingInventoryOperations`.
- [x] Modificar `OnInventoryPacketReceived` (`FikaClient.Callbacks.cs`) pra enfileirar no `else` que hoje não existe.
- [x] Adicionar os mesmos 3 campos (`_pendingInventoryOperations` com `NetPeer` na tupla, `MaxPendingInventoryOperationsPerPlayer`, `_droppedPendingInventoryOperationsCount`) em `FikaServer.cs` (PA-01-01).
- [x] Extrair `ProcessInventoryDescriptor` a partir do corpo atual de `OnInventoryPacketReceived` em `FikaServer.Callbacks.cs`; `OnInventoryPacketReceived` ganha o `else` que enfileira (PA-01-01).
- [x] Adicionar `QueuePendingInventoryOperation`/`FlushPendingInventoryOperations` em `FikaServer.cs`, conforme stub §5 (PA-01-01).
- [x] Modificar `OnDestroy` de `FikaServer.cs` pra logar filas não-drenadas (PA-01-01).
- [x] Modificar `SpawnObservedPlayer` (`CoopHandler.cs`) pra chamar `FlushPendingInventoryOperations` do lado certo logo após `Players.Add`, cobrindo `is FikaClient` E `is FikaServer`.
- [x] Validar manualmente (leitura, não só compilação) que `InventoryPacket.FromValue(netId, result.Value)` no caminho de replay do host produz um broadcast equivalente ao do caminho ao vivo — confirmado no `/code-review` 01 (`GenericPacket.Clear()` retorna o sub-packet pro pool corretamente nos dois caminhos, sem leak nem double-return; ver notas de verificação do CR).
- [x] Bump de versão (patch) em `FikaPlugin.cs` e `Fika.Core.csproj`.
- [x] Build Release (0 erros) em `modded-V4` — confirmado via `/code-mod` (`Fika.Core` v2.4.1).
- [ ] Validar em raid real: invadir uma raid em andamento com múltiplos jogadores do mesmo esquadrão já presentes, confirmar ausência das falhas `HandleInventoryPacket::Unable to process descriptor` que hoje aparecem pra jogadores "recém-conhecidos" (cenário do log original do usuário).
- [ ] Validar em raid real, especificamente o cenário do lado host (PA-01-01): jogador que acabou de invadir mexe no próprio inventário rapidamente — confirmar que os OUTROS jogadores (não só ele) veem a operação refletida, não apenas que ele mesmo não trava.
- [ ] Validar em raid real: entrada normal (não-invasão) continua sem regressão perceptível (0 operações deveriam cair no caminho de fila, já que não há corrida nesse fluxo).
- [ ] Se possível, confirmar via log `#if DEBUG` que `FlushPendingInventoryOperations` de fato disparou com >0 itens durante uma invasão real, nos dois lados (cliente e host) — prova de que o mecanismo novo foi exercitado, não só "funcionou por sorte de timing".

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | ✅ | `_pendingInventoryOperations` é campo de instância de `FikaClient`/`FikaServer`, ambos recriados por raid (confirmado em item 015: instância nova por raid, destruída no fim — `NetManagerUtils.cs`). `OnDestroy` de ambos (stub §5) limpa e loga explicitamente qualquer resíduo antes de descartar a instância. |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | N/A | Código já roda exclusivamente dentro do próprio `FikaClient` (contexto Fika por definição); a correção trata pacotes recebidos de QUALQUER jogador remoto (humano ou bot) de forma simétrica, sem distinção MainPlayer. |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; overrides auditados — AP-03 | N/A | Não é patch sobre Assembly-CSharp; edição direta do fork, sem dispatch virtual novo. |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | A mutação real (`CreateOperationFromDescriptor`/`HandleInventoryOperations`) já existia e não muda — só o *quando* ela é chamada muda (imediato vs. drenado da fila), via `Interface18.CreateOperationFromDescriptor`, já em uso pelo código atual. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | Ver check 1 — `_pendingInventoryOperations` não sobrevive além do `FikaClient` que o criou, que é raid-scoped. |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade — AP-05 | N/A | Nenhuma `ConfigEntry` nova (§3). |
| 7 | Re-invocação de método patcheado tem reentry-guard — AP-07 | N/A | Não é patch Harmony; `ProcessInventoryDescriptor` não se reinvoca (cada chamada processa uma entrada da fila, sequencialmente, sem recursão). |
| 8 | Flags/caches de intercept validados contra o contexto atual após troca — AP-08 | ✅ | O `Descriptor`/`CallbackId` enfileirados são dados imutáveis extraídos no momento da chegada (não um cache que precise revalidação de contexto); a única "troca de contexto" relevante é `netId` passar de "desconhecido" pra "conhecido" em `Players`, que é exatamente o gatilho de drenagem — não há janela de staleness adicional introduzida. |
| 9 | Todo patch-point reconfirmado no `.cs` do dump — AP-09 | ✅ | Todas as refs (`FikaClient.Callbacks.cs:885-891`, `FikaClient.cs:719-758`/`:351-365`, `FikaServer.Callbacks.cs:838-889`, `FikaServer.cs:586-610`, `CoopHandler.cs:487`/`:480`/`:468`, `SendCharacterPacket.cs:39`, `InventoryPacket.cs` inteiro) foram lidas diretamente nesta sessão, com trechos citados literalmente em §0 e §1. Linhas de `CoopHandler.cs` corrigidas na review 01 (PA-01-02) após drift inicial. |
| 10 | Skill EFT usada como lever confirmada não-inerte — AP-10 | N/A | Não usa skill do EFT como mecanismo. |
| 11 | Pacote FIKA próprio: envelope + TryGet* + Valid + campos resetados + envio só main thread + registro por instância + zero UnregisterPacket + airbag com throttle — AP-11 | N/A | Não introduz nem modifica o protocolo/serialização de `InventoryPacket` nenhuma — a correção é inteiramente sobre o tratamento *local* (client-side) de um pacote já existente e já registrado; nenhum campo novo é serializado pela rede. |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-13 | Spec técnica criada via `/create-technical-spec`, a partir da investigação de código que também motivou a revisão da spec funcional (`/review-spec` 02, mesma data) |
| 2026-10-13 | Review técnica 01 — achado PA-01-01 (🔴) resolvido: estendido o design pra cobrir o mesmo gap em `FikaServer.cs` (host), não só `FikaClient.cs`. PA-01-02 (🟡, drift de linha em `CoopHandler.cs`) corrigido inline |
