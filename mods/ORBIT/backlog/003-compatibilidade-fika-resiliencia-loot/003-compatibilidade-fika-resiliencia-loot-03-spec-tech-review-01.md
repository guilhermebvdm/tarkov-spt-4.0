# 003 — Compatibilidade com FIKA e Resiliência em Rotinas de Loot · Review Técnica 01

**Mod:** ORBIT  
**Target:** modded-V2  
**Fork:** modded-V2  
**Spec técnica revisada:** [003-compatibilidade-fika-resiliencia-loot-02-spec-tech.md](003-compatibilidade-fika-resiliencia-loot-02-spec-tech.md)  
**Data:** 2026-11-02  

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 3 · Total: 3

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | B — Edge Case | 🔴 Bloqueador | Condição de corrida entre verificação de vida e envio de pacote no FIKA | ✅ Resolvido em 2026-11-02 |
| PA-01-02 | A — Gap | 🟡 Importante | Falta de descarte síncrono do waypoint quando item solto é inválido | ✅ Resolvido em 2026-11-02 |
| PA-01-03 | B — Edge Case | 🟡 Importante | Falha de rollback no swap de colete se o colete original ficar sem espaço | ✅ Resolvido em 2026-11-02 |

---

## Pontos

### PA-01-01 · B — Edge Case · 🔴 Bloqueador

**Condição de corrida entre verificação de vida e envio de pacote no FIKA**

**Problema:** Apenas checar `IsBotAliveAndValid()` antes de chamar `vmethod_1` reduz a janela de falha, mas não a elimina totalmente: o bot pode receber dano letal em outra thread ou durante o processamento interno do EFT exatamente enquanto o pacote está sendo montado.

**Por que importa:** Se o bot morrer no milissegundo exato entre a checagem e a execução de `vmethod_1`, `_fikaBot.PacketSender` pode ser anulado por `Dispose()` e o `NullReferenceException` ainda ocorrerá no host cooperativo.

**Sugestão:** Além da guarda prévia `if (!IsBotAliveAndValid()) return;`, envolver as chamadas a `RunGuardedTransactionAsync` e `RunTransactionAsync` com bloco `try/catch` defensivo capturando `NullReferenceException` e `System.Exception` com log atenuado (warning throttled), abortando imediatamente a sessão de saque e marcando-a como cancelada.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo

**Resolução:** Aceito. O `OrbitLootHandler` terá dupla proteção: guarda ativa `IsBotAliveAndValid()` antes da transação e tratamento defensivo `try/catch` na camada de execução da transação com cancelamento do token de saque.

---

### PA-01-02 · A — Gap · 🟡 Importante

**Falta de descarte síncrono do waypoint quando item solto é inválido**

**Problema:** Se `LootLooseItemAsync` apenas setar `InvalidTargetEncountered = true`, pode haver delay de alguns frames até que `LootContainerAction.Tick()` processe essa flag. Enquanto isso, o bot fica agachado esperando e o waypoint permanece no mundo.

**Por que importa:** Outros bots ou o próprio esquadrão podem continuar tentando planejar rotas até esse mesmo item fantasma até que o tick de IA processe o término.

**Sugestão:** No momento exato em que `lootItem.Item == null` for detectado no `OrbitLootHandler.LootLooseItemAsync`, chamar diretamente a remoção do waypoint caso a referência ao `WaypointSystem` esteja acessível, ou em `LootContainerAction` forçar a remoção imediata e expirar a duração do objetivo do esquadrão (`Duration = 0`).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo

**Resolução:** Aceito. `LootContainerAction` detectará se o item solto não tem dados válidos ou se a flag de item inválido foi acionada e removerá o waypoint imediatamente através de `waypointSystem.RemoveWaypoint(location.Id)`.

---

### PA-01-03 · B — Edge Case · 🟡 Importante

**Falha de rollback no swap de colete se o colete original ficar sem espaço**

**Problema:** Ao fazer rollback de itens do colete candidato de volta para o colete original do bot (caso o `SwapInPlaceAsync` falhe), assume-se que os itens caberão perfeitamente. No entanto, se os itens forem colocados em ordem diferente da original, o algoritmo de empacotamento 2D (`QFAP`) pode fragmentar o grid e falhar em realocar o último item.

**Por que importa:** Um item essencial do bot pode ficar retido no colete do cadáver se o rollback não for ordenado por tamanho decrescente de células.

**Sugestão:** Ordenar os itens a serem transferidos e retornados por área (`Width * Height` decrescente) para maximizar o empacotamento e garantir que itens maiores encontrem slots primeiro. Além disso, se a pré-validação de compatibilidade (`CheckCompatibility` e ausência de conflito com `ArmorVest`) for feita ANTES de qualquer transferência de itens, o rollback quase nunca precisará ser acionado.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo

**Resolução:** Aceito. A validação de colisão com `ArmorVest` e regras de vestimenta será feita antes de mover qualquer item. Como camada de segurança adicional, a lista de itens movidos será rastreada e revertida em ordem de área decrescente caso ocorra erro imprevisto.

---

## Histórico

| Data | Evento |
|---|---|
| 2026-11-02 | Review 01 criada e resoluções incorporadas; 0 bloqueadores pendentes. |
