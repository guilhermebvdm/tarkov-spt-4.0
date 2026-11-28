# 016 — Desync de inventário de jogadores que já estavam na raid ao invadir raid em andamento · As-Built

**Mod:** FIKA
**Spec funcional:** [016-desync-inventario-jogadores-existentes-invasao-01-spec.md](016-desync-inventario-jogadores-existentes-invasao-01-spec.md)
**Spec técnica:** [016-desync-inventario-jogadores-existentes-invasao-02-spec-tech.md](016-desync-inventario-jogadores-existentes-invasao-02-spec-tech.md)
**Última review técnica:** [016-desync-inventario-jogadores-existentes-invasao-03-spec-tech-review-01.md](016-desync-inventario-jogadores-existentes-invasao-03-spec-tech-review-01.md)
**Build inicial:** 2026-10-13

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Networking/FikaClient.cs` | Novo campo `_pendingInventoryOperations` (fila de `(CallbackId, Descriptor)` por `netId`); `HandleInventoryPacket` refatorado para delegar a `ProcessInventoryDescriptor` (novo, compartilhado com a drenagem); novos métodos `QueuePendingInventoryOperation`/`FlushPendingInventoryOperations`; `OnDestroy` loga filas não-drenadas antes de limpar. |
| MODIFICADO | `mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs` | `OnInventoryPacketReceived` ganha o `else` que antes não existia — enfileira em vez de descartar silenciosamente quando o jogador ainda não está em `_coopHandler.Players`. |
| MODIFICADO | `mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.cs` | Mesmo padrão do lado host (PA-01-01): campo `_pendingInventoryOperations` guardando também `NetPeer`; `ProcessInventoryDescriptor`/`QueuePendingInventoryOperation`/`FlushPendingInventoryOperations` novos; `OnDestroy` loga filas não-drenadas. |
| MODIFICADO | `mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs` | `OnInventoryPacketReceived` refatorado para delegar a `ProcessInventoryDescriptor` e ganhar o `else` que enfileira (PA-01-01). |
| MODIFICADO | `mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs` | `SpawnObservedPlayer` chama `FlushPendingInventoryOperations` do lado certo (`FikaClient` ou `FikaServer`) logo após `Players.Add(netId, otherPlayer)`. |
| MODIFICADO | `mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/FikaPlugin.cs` | `FikaVersion` 2.4.0 → 2.4.1 (patch, fix de bug). |
| MODIFICADO | `mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Fika.Core.csproj` | `<Version>` acompanha o bump acima. |

## PA-NN-MM resolvidos durante o build

> Pontos da última review técnica que foram **aplicados como parte da implementação** (não como `/apply-code-review` posterior — `/review-technical-spec` resolve direto na spec, não via apply).

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | C — Erro de Lógica · 🔴 | Design estendido pra cobrir `FikaServer.cs`/`FikaServer.Callbacks.cs` com a mesma correção do lado cliente, adaptada às diferenças reais do host (guarda `NetPeer`, usa `_inventoryOperationHandlerPool`, rebroadcast via `InventoryPacket.FromValue` no replay). |
| PA-01-02 | C — Erro de Lógica · 🟡 | Citações de linha de `CoopHandler.cs` corrigidas (483→487, 466-471→468, 477→480). |

## Mudanças posteriores

### Rodada `/code-review` 01 (2026-10-13)

- **CR-01-01** (✅ Aplicado) — `FikaClient.cs`/`FikaServer.cs` (`QueuePendingInventoryOperation`): ao atingir o teto da fila, passou a descartar a entrada **chegando** (mais nova) em vez da mais antiga — descartar a mais antiga podia deixar uma operação mais recente sem o pré-requisito que ela dependia, quebrando a sequência causal das operações enfileiradas.

## Riscos residuais conhecidos (não bloqueiam a entrega, ver spec técnica §7)

- **Mecanismo 2** (operação que chega depois do jogador já ser conhecido, mas falha por estado realmente divergente, não por timing) continua sem recuperação automática — já tinha log antes, comportamento inalterado por este item.
- **`OnCommonPlayerPacketReceived`/`OnWeaponPacketReceived`** têm o mesmo padrão de descarte silencioso (`TryGetValue` sem `else`) mas foram deliberadamente deixados fora do escopo — nenhum sintoma observado relacionado a eles no log real que originou este item.
- **Equivalência do rebroadcast via `InventoryPacket.FromValue`** no caminho de replay do host (vs. o packet original, no caminho ao vivo) foi validada por leitura de código (reaproveita um padrão já usado em outros pontos do mod), não por teste em raid real — confirmar na validação in-game.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-13 | Build concluído via `/code-mod` — `Fika.Core` v2.4.1 (fork `modded-V4`). PA-01-01/PA-01-02 da review técnica 01 resolvidos como parte da própria spec técnica antes do build (fluxo normal de `/review-technical-spec`, não `/apply-code-review`) |
| 2026-10-13 | Aplicação de 1 achado de code-review 01 via `/apply-code-review` — ID: CR-01-01 |
