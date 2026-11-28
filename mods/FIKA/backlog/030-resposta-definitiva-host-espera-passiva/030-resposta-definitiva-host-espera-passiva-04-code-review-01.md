# 030 — Resposta definitiva do host e espera passiva de operações · Code Review 01
> **Nota 2026-11-17:** o fork `modded-V4-teste-sync` citado neste documento foi migrado inteiro para `modded-V4/` (Fika.Core 2.10.6) e pode ser apagado. Onde o texto diz `modded-V4-teste-sync`, leia `modded-V4`; frases como "não aplicado no `modded-V4`" descrevem o estado da época.

**Mod:** FIKA
**Fork:** `modded-V4-teste-sync`
**Spec funcional:** [030-resposta-definitiva-host-espera-passiva-01-spec.md](030-resposta-definitiva-host-espera-passiva-01-spec.md)
**Spec técnica:** [030-resposta-definitiva-host-espera-passiva-02-spec-tech.md](030-resposta-definitiva-host-espera-passiva-02-spec-tech.md)
**Asbuild:** [030-resposta-definitiva-host-espera-passiva-05-asbuild.md](030-resposta-definitiva-host-espera-passiva-05-asbuild.md)
**Data:** 2026-10-23

> Análise crítica do código implementado por `/code-mod`. Cada achado recebe um ID `CR-01-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

Memória consultada: snapshot de 2026-10-21 (Sessão 18) · pendências que afetam: P-16.1 (item 016 sem validação in-game — a fila do 016 mudou). Nenhuma 🔴.

**Método:** diff só dos fontes entre `modded-V4` (commit `ee748934`) e o fork (`FikaPlayer.cs`, `FikaServer.cs`, versão). O foco foi o risco central da espera passiva: **algum caminho em que o host nunca responde** deixaria o jogador esperando até o alarme.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 1 · 🟢 Menores: 1 · ✅ Resolvidos: 0 · Total: 2

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-01-01 | B — Bug latente | 🟡 | Exceção no host depois do `Started` ainda gera "status mismatch" sem desfazer | Pendente |
| CR-01-02 | C — Gap vs. spec | 🟢 | "Registro que não completa" sem descarte enquanto o peer segue conectado | Pendente |

Verificado e **não** levantado:
- **Todo caminho de operação do host responde:** em `ProcessInventoryDescriptor` (`Networking/FikaServer.cs:638-689`), conversão falha → `Failed` (`:651-659`); exceção → `Failed` (`:680-688`); caso normal → `Started` (`:664-665`) e depois `InventoryOperationHandler.HandleResult`, que sempre manda `Failed` ou `Succeeded` (`Networking/InventoryOperationHandler.cs:44-62`). Fila cheia → `Failed` (novo, `:713-718`). Jogador não registrado → fila, reaplicada pelo mesmo `ProcessInventoryDescriptor`.
- **Proceed:** `OnProceedRequestPacketReceived` responde em todos os ramos (`FikaServer.Callbacks.cs:121-161`).
- **Único escritor de `OperationCallbacks`:** `ClientInventoryController.AddOperationCallback` (`:189-195`); único removedor: `HandleCallbackFromServer`. Nada mais ficava dependendo do auto-dreno para remover entradas.
- **Alocação:** o novo `CleanupExpiredCallbacks` não aloca (as listas `expired*` saíram).
- **Lifecycle:** coleções de instância, limpas no `Dispose` (`FikaPlayer.cs`); `DropPendingInventoryOperationsOf` não modifica o dicionário durante a iteração.

## Categorias

- **A — Crítico** — bug grave, crash garantido, corrupção de estado, security issue.
- **B — Bug latente** — comportamento errado em cenário plausível, não acionado pelo caminho golden.
- **C — Gap vs. spec** — código não implementa critério de aceite, corner case, ou AC da spec.
- **D — Arquitetura** — viola padrões do repo, duplica código, leak de estado, abuso de reflection.
- **E — Legibilidade/manutenção** — nomes ruins, comentário "porquê" ausente, código morto, complexidade desnecessária.
- **F — Melhoria opcional** — refactor de qualidade, micro-otimização, simplificação.

## Impacto

- 🔴 **Bloqueador** — fix obrigatório antes de fechar o item.
- 🟠 **Forte** — fix recomendado; pode ser deferido para `06-fix-NN.md` futuro.
- 🟡 **Médio** — anotar, decidir caso a caso.
- 🟢 **Menor** — opcional.

---

## Pontos

### CR-01-01 · B — Bug latente · 🟡 Médio

**Exceção no host depois do `Started` ainda gera "status mismatch" sem desfazer**

**Local:** [`Networking/FikaServer.cs:662-688`](../../modded-V4-teste-sync/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L662)

**Problema:** o `Started` é enviado em `:664-665`; se `InventoryPacket.FromValue`, o broadcast (`:671-672`) ou o `method_1` (`:673`) lançarem exceção, o `catch` (`:680-688`) manda `Failed` para uma operação que o cliente **já aplicou** ao receber o `Started` (`ClientInventoryOperationHandler.cs:46-48`). O cliente só loga `status mismatch` (`:122-125`) e não desfaz nada.

**Por que importa:** é pré-existente (não introduzido por este item) e raro, mas é o mesmo tipo de divergência que o item quer eliminar. Com a espera passiva, deixa de haver `Failed` *sintético*; sobra só este caso real.

**Sugestão:** não corrigir neste item. Registrar como caso de entrada do futuro item de ressincronização de inventário (adiado no 029/030), e acrescentar um teste de log no S2: procurar `ItemControllerExecutePacket::Exception thrown` no host. Se aparecer em raid, priorizar.

**Decisão:**
- `[ ]` Pendente
- `[ ]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

### CR-01-02 · C — Gap vs. spec · 🟢 Menor

**"Registro que não completa" sem descarte enquanto o peer segue conectado**

**Local:** [`Networking/FikaServer.cs:726-757`](../../modded-V4-teste-sync/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L726) e [`:1055`](../../modded-V4-teste-sync/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L1055)

**Problema:** a spec funcional (comportamento desejado 2) diz que as operações guardadas de um jogador cujo registro "não completa, ou convidado que desconecta" são descartadas. O código cobre só a **desconexão**. Se o peer continuar conectado e o registro nunca terminar, as operações ficam na fila sem resposta até o fim da raid.

**Por que importa:** com o item 029, um jogador não registrado fica preso na tela de carregamento e não consegue enviar operação. Na prática o caso não é alcançável. Detectar "registro que nunca termina" exigiria um timeout no host, o que contraria a filosofia do item (não decidir por tempo).

**Sugestão:** aceitar e ajustar o texto da spec funcional para "convidado que desconecta → descartadas; registro que nunca completa → coberto pelo item 029 (jogador não sai da carga)".

**Decisão:**
- `[ ]` Pendente
- `[ ]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-23 | Code review 01 criada via `/code-review`: 0 🔴, 0 🟠, 1 🟡, 1 🟢. |
