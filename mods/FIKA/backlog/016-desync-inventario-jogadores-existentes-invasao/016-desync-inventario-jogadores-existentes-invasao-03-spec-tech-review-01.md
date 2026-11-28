# 016 — Desync de inventário de jogadores que já estavam na raid ao invadir raid em andamento · Review Técnica 01

**Mod:** FIKA
**Target:** `mods/FIKA/modded-V4/`
**Spec técnica:** [016-desync-inventario-jogadores-existentes-invasao-02-spec-tech.md](016-desync-inventario-jogadores-existentes-invasao-02-spec-tech.md)
**Criado:** 2026-10-13

> **Memória consultada:** `mods/FIKA/memory/sessions.md`, topo + Sessão 16. Nenhuma pendência 🔴 que afete esta tarefa. `P-16.2` é exatamente o que esta linha de trabalho está resolvendo.
>
> **Docs técnicos:** `docs/technical/spt-antipatterns.md` (AP-01/02/04/08/09/11 conferidos contra a §9 da spec técnica — ver análise abaixo).
>
> **Grafo de código:** `graphify-eft` (MCP) não conectou nesta sessão (`CONNECTION_CLOSED`) — análise de callers/overrides feita por leitura direta e `grep -rn` em todo `Fika-Plugin/Fika.Core`, não via grafo. Risco disso ser insuficiente é baixo: nenhum dos alvos de patch é virtual/ofuscado do Assembly-CSharp (AP-03 N/A, confirmado na spec), então não há overrides pra enumerar — mas essa mesma varredura textual foi o que revelou o achado PA-01-01 abaixo (o grafo teria achado mais rápido).

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 2 · Total: 2

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| [PA-01-01](#pa-01-01--c--erro-de-lógica--🔴-bloqueador) | C | 🔴 | `FikaServer.cs` tem o mesmo gap de descarte silencioso e NÃO é coberto pela spec — afirmação em §8 de que não precisa de mudança é falsa | ✅ Resolvido 2026-10-13 |
| [PA-01-02](#pa-01-02--c--erro-de-lógica--🟡-importante) | C | 🟡 | Citações de linha em `CoopHandler.cs` estão com drift de 2-3 linhas | ✅ Resolvido 2026-10-13 |

---

## Pontos

### PA-01-01 · C — Erro de Lógica · 🔴 Bloqueador

**`FikaServer.cs` tem o mesmo gap de descarte silencioso e NÃO é coberto pela spec — afirmação em §8 de que não precisa de mudança é falsa**

**Problema:** A spec técnica (§8, checklist) afirma: *"Confirmar que o host (`FikaServer`) nunca entra nesse caminho (ele não recebe `InventoryPacket` de si mesmo) — não precisa de nenhuma mudança espelhada em `FikaServer.cs`."* Essa afirmação está **errada**, confirmada por leitura direta do código atual:

[`FikaServer.Callbacks.cs:838-889`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs#L838-L889) (`OnInventoryPacketReceived(InventoryPacket packet, NetPeer peer)`) tem exatamente o mesmo padrão de descarte silencioso que o Mecanismo 1 da spec descreve pro lado cliente:

```csharp
private void OnInventoryPacketReceived(InventoryPacket packet, NetPeer peer)
{
    if (_coopHandler.Players.TryGetValue(packet.NetId, out var playerToApply))
    {
        // ... processa, envia OperationCallbackPacket, broadcast pra outros peers ...
    }
    // nenhum `else` — se o jogador (humano OU bot) ainda não está em _coopHandler.Players
    // do lado do HOST, o pacote é descartado sem log nenhum, igual ao lado cliente.
}
```

O host também usa `CoopHandler.SpawnObservedPlayer` (o mesmo método citado na spec, compartilhado entre host e cliente — não há dois arquivos/classes diferentes) pra registrar o `ObservedPlayer` de CADA peer conectado, incluindo os humanos que se juntam à raid — e esse registro também é assíncrono (`await ObservedPlayer.CreateObservedPlayer(...)`, [`CoopHandler.cs:468`](../../modded-V4/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs#L468)). Um cliente que acabou de conectar e já começou a gerar operações de inventário sobre o PRÓPRIO personagem, antes do host terminar de registrar o `ObservedPlayer` correspondente a esse cliente em `_coopHandler.Players`, sofre a mesma perda — só que essa cópia perdida é a **autoritativa** (o host nunca processa a operação, então ela nunca é propagada pra MAIS NINGUÉM, não só pro invasor).

**Por que importa:** A spec, como está, resolveria só a metade cliente do problema. O critério de aceite da spec funcional (`01-spec.md`, linha 28) exige que "invadir uma raid já em andamento... não produz falhas de processamento" — sem distinguir se a falha é do lado de quem invade ou do lado de quem recebe a invasão. Deixar o lado host sem a mesma correção significa que o item continuaria incompleto mesmo depois de implementado e code-reviewed — um retrabalho quase garantido numa validação in-game futura (o mesmo padrão de sintoma, "operações falhando perto da entrada", reapareceria, só que origem diferente).

**Sugestão:** Estender o design da spec (§1/§5) pra espelhar a correção em `FikaServer.cs`, com as diferenças de implementação explícitas (não é um "copy-paste" direto do lado cliente — a lógica do host é mais rica):

1. `FikaServer.cs` ganha sua própria fila `_pendingInventoryOperations` (estrutura análoga, mas guardando também o `NetPeer peer` — necessário pra `SendGenericPacketToPeer`/`SendDataToPeer` quando a operação for reprocessada, diferente do cliente que não precisa de `peer`).
2. `FikaServer.Callbacks.cs:838` (`OnInventoryPacketReceived`) ganha um `else` que enfileira (`CallbackId`, `Descriptor`, `peer`) por `netId`, mesma extração-antes-do-pool do Mecanismo 1 (`InventoryPacket` é pooled igualmente aqui).
3. Extrair o corpo de processamento atual (linhas 842-887) pra um método compartilhável, análogo ao `ProcessInventoryDescriptor` do lado cliente, mas preservando o fluxo específico do host: `SendGenericPacketToPeer(OperationCallback, ...)`, `_inventoryOperationHandlerPool.Get()`/`handler.Set(...)`, `SendGenericPacket(InventoryOperation, packet, true, peer)` (broadcast), e o envio de `ResyncInventoryIdPacket` nos dois caminhos de falha (linhas 860-862 e 885-886).
4. `CoopHandler.cs`, no mesmo ponto já previsto (logo após `Players.Add`, linha real 487 — ver PA-01-02), estender o `if (Singleton<IFikaNetworkManager>.Instance is FikaClient fikaClient)` existente com um `else if (Singleton<IFikaNetworkManager>.Instance is FikaServer fikaServer)` chamando o método equivalente do host — **não precisa de um segundo ponto de patch em `CoopHandler.cs`, só estender a condicional já planejada.**
5. Atualizar §9 (conformidade) pra refletir que a mudança agora toca `FikaServer.cs` também — reavaliar check 2 (AP-02) nesse contexto: operações que o PRÓPRIO host está enfileirando/processando sobre um peer ainda não registrado não são "ação do MainPlayer" nem precisam de filtro adicional (host processa igual pra qualquer peer), mas vale deixar essa frase explícita em vez de omitida.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada na spec técnica (§0, §1, §2, §4, §5, §6, §7, §8, §9) — design estendido pra cobrir `FikaServer.cs`/`FikaServer.Callbacks.cs` com a mesma correção, adaptada às diferenças reais do lado host (guarda `NetPeer`, usa `_inventoryOperationHandlerPool`, rebroadcast via `InventoryPacket.FromValue` no caminho de replay). Incerteza sobre a equivalência do rebroadcast via `ToDescriptor()` registrada explicitamente em §7 como item a validar no `/code-review`, não escondida.

---

### PA-01-02 · C — Erro de Lógica · 🟡 Importante

**Citações de linha em `CoopHandler.cs` estão com drift de 2-3 linhas**

**Problema:** Reconferindo `arquivo:linha` contra o arquivo atual (`grep -n` direto, não a leitura sem numeração usada ao escrever a spec):

| Citado na spec | Real |
| --- | --- |
| `CoopHandler.cs:483` (`Players.Add(netId, otherPlayer)`) | **linha 487** |
| `CoopHandler.cs:466-471` (`await ObservedPlayer.CreateObservedPlayer`) | **linha 468** |
| `CoopHandler.cs:477` (`Singleton<IFikaNetworkManager>.Instance.ObservedPlayers.Add`) | **linha 480** |

O conteúdo citado está certo (é exatamente o trecho descrito); só os números de linha estão off-by-poucos — mesma classe de lição já registrada no item 023 desta sessão ("reconferir citações depois de ler o arquivo sem numeração explícita").

**Por que importa:** Links clicáveis (`#L483` etc.) apontam pra linha errada; se a PA-01-01 for aceita e o patch mudar as linhas de novo, a imprecisão composta dificulta auditoria futura do `/code-mod`.

**Sugestão:** Atualizar as 3 citações em §0, §1, §2 e §5 da spec técnica pras linhas reais (487/468/480) — mecânico, sem mudança de design.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Corrigido diretamente na spec técnica (mesma sessão, antes de prosseguir) — sem necessidade de rodada adicional de review só pra isso.

---

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-13 | Review técnica 01 criada via `/review-technical-spec` — 1 bloqueador (PA-01-01, gap espelhado em `FikaServer.cs`) + 1 importante (PA-01-02, drift de linha, já corrigido) |
