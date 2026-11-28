# 030 — Resposta definitiva do host e espera passiva de operações · Review Técnica 01

**Mod:** FIKA
**Spec técnica revisada:** [030-resposta-definitiva-host-espera-passiva-02-spec-tech.md](030-resposta-definitiva-host-espera-passiva-02-spec-tech.md)
**Data:** 2026-10-23

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM`. Resolver até zerar bloqueadores antes de `/code-mod`.

Memória consultada: snapshot de 2026-10-21 (Sessão 18) · pendências que afetam: P-16.1 (item 016 sem validação in-game — este item muda a fila do 016 no host).

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 3 · Total: 3

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Erro de lógica | 🟡 | Fato 9 cita a linha errada para o transporte `ReliableOrdered` | ✅ Resolvido |
| PA-01-02 | C — Erro de lógica | 🟢 | Stub desconstrói `KeyValuePair`, que pode não existir no framework alvo | ✅ Resolvido |
| PA-01-03 | B — Edge case | 🟢 | Aviso de 3 s e alarme de 60 s dependem de alguém consultar `WaitingForCallback` | ✅ Resolvido |

Verificado e **não** levantado:
- **Modificar listas da fila enquanto itera o dicionário:** `RemoveAll` altera só o conteúdo de cada `List`, não o `Dictionary`; as chaves vazias são removidas depois do laço. Seguro.
- **`Failed` da fila cheia para operação nunca iniciada no cliente:** o cliente trata pelo ramo `Failed` (`ClientInventoryOperationHandler.cs:52-70`), que dá refresh visual e conclui a operação como recusada, sem tentar desfazer nada que não foi aplicado.
- **Tupla da fila:** `(ushort CallbackId, BaseDescriptorClass Descriptor, NetPeer Peer)` (`FikaServer.cs:150`), então `entry.Peer` existe.

## Categorias

- **A — Gaps de Especificação:** informações ausentes que ambiguam a implementação
- **B — Edge Cases:** cenários válidos não cobertos
- **C — Erros de Lógica:** pressupostos errados, contradições, código incompatível com SPT 4.0+

## Impacto

- 🔴 **Bloqueador** — impede implementar ou causa bug/crash garantido
- 🟡 **Importante** — pode causar comportamento errado em cenário relevante
- 🟢 **Menor** — qualidade/clareza, não bloqueia

---

## Pontos

### PA-01-01 · C — Erro de lógica · 🟡 Importante · ✅ Resolvido em 2026-10-23

**Fato 9 cita a linha errada para o transporte `ReliableOrdered`**

**Problema:** a §0 apontava `FikaServer.cs:131` como prova de que as respostas usam `ReliableOrdered`; a linha 131 é a declaração de `_coopHandler`.

**Por que importa:** a espera passiva inteira depende de as respostas não se perderem; a prova precisa estar certa.

**Sugestão:** citar `FikaServer.cs:754-760` (`SendGenericPacketToPeer` → `SendNetReusableToPeer(..., DeliveryMethod.ReliableOrdered, peer)`), que é o caminho usado por todas as respostas de operação.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** fato 9 corrigido na spec técnica.

### PA-01-02 · C — Erro de lógica · 🟢 Menor · ✅ Resolvido em 2026-10-23

**Stub desconstrói `KeyValuePair`, que pode não existir no framework alvo**

**Problema:** `DropPendingInventoryOperationsOf` usava `foreach (var (netId, queue) in _pendingInventoryOperations)`. O `.csproj` do `Fika.Core` não declara o framework alvo (vem de import), e `KeyValuePair.Deconstruct` não existe em .NET Framework. O código existente do fork só desconstrói **tuplas** (`FikaServer.cs:731`, `FikaClient.cs:923`).

**Por que importa:** erro de compilação.

**Sugestão:** iterar com `kvp.Key`/`kvp.Value`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** stub atualizado.

### PA-01-03 · B — Edge case · 🟢 Menor · ✅ Resolvido em 2026-10-23

**Aviso de 3 s e alarme de 60 s dependem de alguém consultar `WaitingForCallback`**

**Problema:** `CleanupExpiredCallbacks` só roda dentro do getter `WaitingForCallback` (`FikaPlayer.cs:65-78`). Se nada consultar esse getter durante a espera, os logs e o alarme atrasam.

**Por que importa:** só afeta quando o aviso aparece, não o resultado da operação (que continua esperando a resposta real). Mover a checagem para um `Update` próprio custaria trabalho por frame em todo convidado por um aviso.

**Sugestão:** aceitar e documentar na §7 como best-effort.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** registrado na §7 da spec técnica.

## Histórico

| Data | Evento |
|---|---|
| 2026-10-23 | Review 01 criada via `/review-technical-spec`: 1 🟡, 2 🟢, todos resolvidos na própria rodada. |
