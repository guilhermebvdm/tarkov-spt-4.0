# 018 — Container dropado/órfão não sincroniza entre host e convidado (item fantasma travado) · Review Técnica 02

**Mod:** FIKA
**Spec técnica revisada:** [018-container-orfao-dropado-sem-refresh-02-spec-tech.md](018-container-orfao-dropado-sem-refresh-02-spec-tech.md)
**Data:** 2026-09-26

> Segunda rodada de revisão, focada em lógica/desenho (a rodada 01 pegou só erros de API). Achados desta rodada são mais sérios — um deles faria o código quebrar em runtime, não só não compilar.

## Resumo

> 🔴 Bloqueadores: 1 · 🟡 Importantes: 1 · 🟢 Menores: 1 · ✅ Resolvidos: 3 · Total: 3

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| [PA-02-01](#pa-02-01--c--erro-de-lógica--🔴-bloqueador) | C | 🔴 | Patch dispara em qualquer peer (não só host) — broadcast chamado de onde não existe | ✅ Resolvido 2026-09-26 |
| [PA-02-02](#pa-02-02--b--edge-case--🟡-importante) | B | 🟡 | Desenho só cobre o caminho de sucesso — não fecha o caso onde a divergência já aconteceu e a operação falha do outro lado | ✅ Resolvido 2026-09-26 |
| [PA-02-03](#pa-02-03--c--erro-de-lógica--🟢-menor) | C | 🟢 | Stub do pedido de resync (lado cliente) usa a assinatura de `SendData` do servidor, não do cliente | ✅ Resolvido 2026-09-26 |

## Pontos

### PA-02-01 · C — Erro de Lógica · 🔴 Bloqueador · ✅ Resolvido em 2026-09-26

**Patch dispara em qualquer peer (não só host) — broadcast chamado de onde não existe**

**Problema:** `MoveOperationDescriptorPatch`/`SplitOperationDescriptorPatch` guardam por `player.InventoryController is Interface18`. Confirmado que **tanto** a inventory controller do host processando a ação de um cliente **quanto** `ObservedInventoryController` (usada por QUALQUER peer, inclusive um cliente comum, pra espelhar a ação de outro jogador observado) implementam `Interface18` (`Main/ObservedClasses/ObservedInventoryController.cs:16`). Como o host retransmite o mesmo descritor de operação pra todos os peers (`EGenericSubPacketType.InventoryOperation`, já documentado no fluxo do item 016), o mesmo patch dispara de novo em CADA cliente que recebe essa retransmissão — não só no host. A spec técnica (§5) propôs `BroadcastOrphanedContainerSync` como método de `FikaServer` chamado direto do patch, sem nenhuma guarda — se o patch dispara num cliente comum, essa chamada não existe nesse contexto (não compila, ou pior, se existisse um equivalente em `FikaClient`, um cliente tentaria "broadcastar" pra outros peers, coisa que a topologia estrela do FIKA não permite).

**Por que importa:** Sem essa guarda, a funcionalidade simplesmente não funciona (nem compila) fora do host — que é justamente onde a maior parte das operações reconciliadas realmente acontece.

**Sugestão:** Adicionar checagem explícita (`FikaBackendUtils.IsServer`, mesmo padrão já usado em outros pontos do fork) antes de chamar o broadcast, tanto em `MoveOperationDescriptorPatch` quanto `SplitOperationDescriptorPatch`. Só o host efetivamente transmite; clientes que processam a mesma reconciliação (espelhando outro jogador) não fazem nada além do que já fazem hoje.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada — guarda `FikaBackendUtils.IsServer` adicionada nos dois patches antes da chamada de broadcast (§5 atualizado).

---

### PA-02-02 · B — Edge Case · 🟡 Importante · ✅ Resolvido em 2026-09-26

**Desenho só cobre o caminho de sucesso — não fecha o caso onde a divergência já aconteceu e a operação falha do outro lado**

**Problema:** O broadcast só dispara quando `MoveOperationDescriptorPatch`/`SplitOperationDescriptorPatch` **têm sucesso** (após a reconciliação de origem). Mas a evidência real do bug (log do kavera, item 018 original) mostra exatamente o caso **onde a operação FALHA** do lado de quem recebe (`HandleInventoryPacket::Unable to process descriptor... is taken by another item`/`Cannot put item... because it contains item [fantasma]`) — porque a cópia local já estava divergente **antes** dessa operação específica chegar (provavelmente por reconexões do kavera, confirmadas no log dele: o patch é reabilitado 5 vezes ao longo da sessão, indicando reconexões). Se a primeira operação bem-sucedida no host já tiver disparado o broadcast antes do kavera reconectar, ele perde essa atualização (não estava ouvindo naquele momento) — e o desenho atual não tem nenhum mecanismo pra fechar esse gap depois.

**Por que importa:** Sem esse segundo caminho, o cenário exatamente documentado como evidência original do item 018 (a falha do lado do kavera) continua sem correção — o desenho resolve o caso "flagra a tempo", mas não o caso "já divergiu, e a próxima operação falha".

**Sugestão:** Adicionar um segundo gatilho, reativo: quando `HandleInventoryPacket` (lado de quem recebe, `FikaClient.cs`/`FikaServer.Callbacks.cs`) falha ao processar um descritor especificamente por conflito de posição/conteúdo (`"is taken by another item"`/`"because it contains item"`) num container cujo dono é órfão (mesma checagem `ResolveOwner`), em vez de só logar o erro e desistir, o peer que falhou **pede** um resync daquele container específico ao host (nova mensagem de request, análoga ao padrão já usado por `WorldLootPacket`/`InteractableInitPacket` — `IsRequest`/pedido-resposta). O host responde com o mesmo `OrphanedContainerSyncPacket` do caminho reativo original.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada — adicionado caminho de request/resposta como segundo gatilho, complementar ao broadcast proativo original (§1, §2, §5, §6 atualizados).

---

### PA-02-03 · C — Erro de Lógica · 🟢 Menor · ✅ Resolvido em 2026-09-26

**Stub do pedido de resync (lado cliente) usa a assinatura de `SendData` do servidor, não do cliente**

**Problema:** Ao adicionar o gatilho reativo (PA-02-02), o stub do lado cliente (`FikaClient.cs`, envio do pedido) usou `SendData(ref request, DeliveryMethod.ReliableOrdered, null)` — a assinatura de `FikaServer.SendData` (`NetPeer peerToIgnore`). `FikaClient.SendData<T>` (`FikaClient.cs:367`) tem assinatura diferente: `(ref T packet, DeliveryMethod deliveryMethod, bool broadcast = false)`, sem parâmetro `NetPeer` — o cliente só fala com o host, não faz sentido "ignorar um peer".

**Por que importa:** Não compilaria (`null` não é conversível pra `bool`).

**Sugestão:** Trocar pra `SendData(ref request, DeliveryMethod.ReliableOrdered)`.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada — stub corrigido em §5.

## Histórico

| Data | Evento |
|---|---|
| 2026-09-26 | Review técnica 02 criada — 3 achados (1 bloqueador, 1 importante, 1 menor) resolvidos na mesma passada. Segunda auto-revisão solicitada explicitamente pelo usuário, focada em lógica/desenho após a rodada 01 (só API) |
