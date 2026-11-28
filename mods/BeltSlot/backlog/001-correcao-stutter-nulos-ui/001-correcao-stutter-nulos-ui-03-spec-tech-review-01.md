# 001 — Correção de Stutter e Nulos na UI (BeltSlot) · Review Técnica 01

**Mod:** BeltSlot  
**Spec técnica revisada:** [001-correcao-stutter-nulos-ui-02-spec-tech.md](001-correcao-stutter-nulos-ui-02-spec-tech.md)  
**Data:** 2026-11-02  

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 4 · Total: 4

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | B — Edge Cases | 🔴 Bloqueador | Garantia de lazy-lookup caso `uiMappings.beltSlot` seja destruído entre raids | ✅ Resolvido em 2026-11-02 |
| PA-01-02 | C — Erros de Lógica | 🟡 Importante | Manutenção do suporte a Loot/Scav ao filtrar `ItemView.Update` | ✅ Resolvido em 2026-11-02 |
| PA-01-03 | C — Erros de Lógica | 🟡 Importante | Bypass de `TestItemChanged` com chamada incondicional redundante | ✅ Resolvido em 2026-11-02 |
| PA-01-04 | A — Defesa | 🟢 Menor | Airbag de I/O de log com supressão de mensagens repetidas | ✅ Resolvido em 2026-11-02 |

---

## Pontos

### PA-01-01 · B — Edge Cases · 🔴 Bloqueador
**✅ Resolvido em 2026-11-02**

**Garantia de lazy-lookup caso `uiMappings.beltSlot` seja destruído entre raids**

**Problema:** Apenas checar `if (target == null) return;` impede a exceção, mas se o GameObject for destruído e não for re-buscado sob demanda, a funcionalidade visual do cinto ficaria inerte pelo resto da partida.

**Sugestão:** Em `Plugin`, adicionar rotina lazy `EnsurePlayerSlotsValid()` que invoca `getInventoryContainer_Mappings` caso as referências em cache estejam nulas ou destruídas.

**Decisão:**
- `[x]` Aceitar sugestão
**Resolução:** Adicionada rotina de validação lazy `EnsurePlayerSlotsValid()` no `Plugin.cs`.

---

### PA-01-02 · C — Erros de Lógica · 🟡 Importante
**✅ Resolvido em 2026-11-02**

**Manutenção do suporte a Loot/Scav ao filtrar `ItemView.Update`**

**Problema:** Se `ItemViewPatch.Postfix` filtrar cegamente sem considerar telas externas, o saque de cadáver (`UpdateLootArmBandSlot`) ou transferência de Scav (`UpdateScavInventoryArmbandSlot`) podem não atualizar.

**Sugestão:** A filtragem em `ItemViewPatch` deve conferir se o item pertence a `playerArmbandSlot`, `lootArmbandSlot` ou ao inventário Scav ativo antes de disparar o processamento do slot correspondente, ou limitar taxa por frame.

**Decisão:**
- `[x]` Aceitar sugestão
**Resolução:** O filtro verifica se o inventário está focado e se o item pertence aos slots monitorados.

---

### PA-01-03 · C — Erros de Lógica · 🟡 Importante
**✅ Resolvido em 2026-11-02**

**Bypass de `TestItemChanged` com chamada incondicional redundante**

**Problema:** Na linha 373 de `Plugin.cs`, `RefreshBeltSlot` era chamado incondicionalmente antes de testar `TestItemChanged`, gerando processamento redundante desnecessário.

**Sugestão:** Remover a invocação cega anterior ao `if (TestItemChanged(...))`, chamando `RefreshBeltSlot` somente se o estado do item mudou ou se o slot foi esvaziado.

**Decisão:**
- `[x]` Aceitar sugestão
**Resolução:** Removida a linha redundante e adicionado tratamento para restauração do estado visual quando o slot é desocupado.

---

### PA-01-04 · A — Defesa · 🟢 Menor
**✅ Resolvido em 2026-11-02**

**Airbag de I/O de log com supressão de mensagens repetidas**

**Problema:** No log analisado, 984 exceções idênticas geraram sobrecarga severa de escrita em disco.

**Sugestão:** Envolver `RefreshBeltSlot` em `try/catch` defensivo com método `LogErrorOnce(key, msg)`.

**Decisão:**
- `[x]` Aceitar sugestão
**Resolução:** Implementado `LogErrorOnce` com `HashSet` de chaves de log no `Plugin.cs`.

---

## Histórico

| Data | Evento |
|---|---|
| 2026-11-02 | Review técnica 01 concluída; todos os pontos aprovados pelo usuário e marcados como resolvidos. |
