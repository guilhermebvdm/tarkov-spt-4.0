# 016 — Desync de inventário de jogadores que já estavam na raid ao invadir raid em andamento · Code Review 01

**Mod:** FIKA
**Spec funcional:** [016-desync-inventario-jogadores-existentes-invasao-01-spec.md](016-desync-inventario-jogadores-existentes-invasao-01-spec.md)
**Spec técnica:** [016-desync-inventario-jogadores-existentes-invasao-02-spec-tech.md](016-desync-inventario-jogadores-existentes-invasao-02-spec-tech.md)
**Asbuild:** [016-desync-inventario-jogadores-existentes-invasao-05-asbuild.md](016-desync-inventario-jogadores-existentes-invasao-05-asbuild.md)
**Data:** 2026-10-13

> **Memória consultada:** `mods/FIKA/memory/sessions.md`, topo + Sessão 16 (2026-10-13). Nenhuma pendência 🔴 que afete esta tarefa; `P-16.2` é exatamente o que esta linha de trabalho completa.
>
> **Docs técnicos:** `docs/technical/spt-antipatterns.md` (AP-01/02/04/08/09/11, já conferidos na spec técnica §9 — revalidados aqui contra o código final, não só contra o stub).

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 1 · Total: 1

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| [CR-01-01](#cr-01-01--b--bug-latente--🟡-médio--✅-aplicado-em-2026-10-13) | B | 🟡 | Teto da fila descarta a operação MAIS ANTIGA, podendo deixar uma operação dependente órfã | ✅ Aplicado 2026-10-13 |

## Categorias

- **A — Crítico** · **B — Bug latente** · **C — Gap vs. spec** · **D — Arquitetura** · **E — Legibilidade/manutenção** · **F — Melhoria opcional**

## Impacto

- 🔴 Bloqueador · 🟠 Forte · 🟡 Médio · 🟢 Menor

---

## Pontos

### CR-01-01 · B — Bug latente · 🟡 Médio · ✅ Aplicado em 2026-10-13

**Teto da fila descarta a operação MAIS ANTIGA, podendo deixar uma operação dependente órfã**

**Local:** [`mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Networking/FikaClient.cs:793-810`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaClient.cs#L793-L810) (`QueuePendingInventoryOperation`) e o equivalente em [`FikaServer.cs`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.cs) (mesmo padrão).

**Problema:**
```csharp
if (queue.Count >= MaxPendingInventoryOperationsPerPlayer)
{
    queue.RemoveAt(0);
    _droppedPendingInventoryOperationsCount++;
    ...
}
queue.Add((packet.CallbackId, packet.Descriptor));
```
Quando a fila de um `netId` atinge o teto (64), a entrada removida é a **mais antiga** (`RemoveAt(0)`), mantendo as mais recentes. Operações de inventário costumam ter dependência sequencial (ex.: "retirar item do slot A" precisa já ter acontecido pra "mover item de A pra B" fazer sentido ao ser reaplicado). Descartar a mais antiga e manter as mais novas inverte a ordem lógica de dependência — a entrada que SOBRA na fila pode depender de um estado que a entrada DESCARTADA é que estabeleceria.

**Por que importa:** Isso só é alcançável num cenário já patológico (64+ operações de inventário acumuladas pra um único jogador na janela de conexão — bem acima do que uma invasão normal geraria), então a probabilidade real é baixa. Mas quando acontece, o efeito é pior que "perder uma operação": a operação mantida pode falhar ao ser reaplicada (seu pré-requisito foi descartado), gerando exatamente o sintoma original do item 016 (`HandleInventoryPacket::Unable to process descriptor`) — só que incapacitando o combate ao problema que este mesmo item resolve.

**Sugestão:** Trocar `RemoveAt(0)` por `RemoveAt(queue.Count - 1)` (descartar a MAIS RECENTE, preservando a base da sequência) — mais consistente com a semântica de "perder o fim da fila é menos pior que perder o começo" quando a fila representa uma sequência causal. Alternativa equivalente: não aceitar novas entradas quando o teto for atingido (descartar a que está CHEGANDO, não nenhuma das já enfileiradas) — mesmo efeito prático, implementação mais simples (`if (queue.Count >= Max) { drop; return; }` antes do `Add`).

**Decisão:**
- `[x]` Aceitar sugestão (variante mais simples: descartar a que está chegando)

**Resolução:** Sugestão aplicada conforme proposto (variante simples).
**Aplicação:** `FikaClient.cs:793-812` e `FikaServer.cs` (`QueuePendingInventoryOperation`, ambos os lados) — removido `queue.RemoveAt(0)`; quando o teto é atingido, a entrada chegando é descartada e a função retorna sem adicionar, preservando intacta a sequência já enfileirada. Mensagem de log ajustada de "dropping oldest" para "dropping incoming". Build `Fika.Core`/`Fika.Headless` revalidado — 0 erros.

---

## Notas de verificação (sem achado — confirmação positiva)

Pontos investigados a fundo nesta rodada, que **não** geraram achado:

- **Ciclo de vida do `InventoryPacket` pooled no caminho de replay do host:** `InventoryPacket.FromValue(netId, result.Value)` pega uma instância do pool (`GenericSubPacketPoolManager`); `SendGenericPacket` → `SendNetReusable` → `packet.Clear()` ([`GenericPacket.cs`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/Packets/Generic/GenericPacket.cs)) devolve o sub-packet pro pool corretamente (`ReturnPacket`). Confirmado: sem leak, sem double-return — o mesmo padrão "pega uma vez, devolve uma vez" do caminho ao vivo original. Resolve o item pendente explícito da spec técnica §7/§8.
- **Ordem `Players.Add` vs. `InventoryController` pronto:** `SpawnObservedPlayer` chama `FlushPendingInventoryOperations` imediatamente após `Players.Add`, mas ANTES de `otherPlayer.InitObservedPlayer()`. Verificado que `InitObservedPlayer` ([`ObservedPlayer.cs:1530+`](../../modded-V4/Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs#L1530)) só configura `PacketSender`, health bar, vaulting — nada relacionado a `InventoryController`, que já é populado durante a construção do `Player` base dentro de `ObservedPlayer.CreateObservedPlayer` (antes do ponto de patch). Ou seja, drenar a fila nesse ponto exato não corre na frente de uma inicialização de inventário ainda pendente.
- **Esgotamento do pool de handlers (`_inventoryOperationHandlerPool`, tamanho 8) sob rajada de replay:** `PacketPool<T>.Get()` ([`PacketPool.cs`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/Pooling/PacketPool.cs)) aloca uma instância nova (com log `#if DEBUG`) quando o pool está vazio, em vez de bloquear ou lançar — uma rajada de replay maior que 8 operações simultâneas gera alocação extra temporária, não um crash/travamento.
- **Build:** `Fika.Core`, `FikaServer-CSharp`, `Fika.Headless` — 0 erros em `modded-V4` após a implementação.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-13 | Code review 01 criada via `/code-review` — 1 achado médio (CR-01-01); 4 pontos investigados sem achado (ver Notas de verificação) |
| 2026-10-13 | Aplicação de 1 achado via `/apply-code-review` — ID: CR-01-01 |
