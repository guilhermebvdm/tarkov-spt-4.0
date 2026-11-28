# 024 — Item vira "desconhecido" ao mover dentro de corpo compartilhado · Code Review 01

**Mod:** FIKA
**Spec funcional:** [024-item-desconhecido-apos-mover-corpo-01-spec.md](024-item-desconhecido-apos-mover-corpo-01-spec.md)
**Spec técnica:** [024-item-desconhecido-apos-mover-corpo-02-spec-tech.md](024-item-desconhecido-apos-mover-corpo-02-spec-tech.md)
**Asbuild:** [024-item-desconhecido-apos-mover-corpo-05-asbuild.md](024-item-desconhecido-apos-mover-corpo-05-asbuild.md)
**Data:** 2026-10-12

> Análise crítica do código implementado por `/code-mod`. Cada achado recebe um ID `CR-01-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

**Memória consultada:** snapshot de 2026-10-11 (Sessão 15) · pendências que afetam: nenhuma.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 1 · 🟢 Menores: 0 · ✅ Resolvidos: 0 · Total: 1

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-01-01 | B — Bug latente | 🟡 Médio | `GetObserverItemState`/`TryFindChangedContainer` também consomem `IsItemKnown` — impacto em lógica de busca de IA não auditado | Pendente |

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

## Verificação geral

Código implementado ([`StaleSearchKnowledgePatch.cs`](../../modded/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/StaleSearchKnowledgePatch.cs)) **bate exatamente** com o stub da spec técnica (§5, pós-review-01) — nenhum gap vs. spec (Categoria C). Confirmado:
- `AccessTools.Method(typeof(PlayerSearchControllerClass), nameof(PlayerSearchControllerClass.IsItemKnown))` resolve sem ambiguidade — `GClass2234.cs:113` declara o único slot abstrato `IsItemKnown(Item, ItemAddress = null)`; não há segundo overload com nome igual e assinatura diferente nessa cadeia de herança (confirmado por leitura de `GClass2234.cs`).
- `Item` ([Item.cs](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/Item.cs)) **não** sobrescreve `Equals`/`GetHashCode` (grep confirmado, zero ocorrências) — `Dictionary_0.ContainsKey(item)` usa igualdade por referência de fato, como o comentário do código afirma (linhas 45-48).
- Build local: 0 erros, 1 warning benigno e pré-existente (conflito de versão de `System.Runtime.CompilerServices.Unsafe`, não relacionado a este diff).
- `FixGridPrepareItemsPatch.cs:24` (UIFixes) confirmado como terceiro consumidor beneficiado — nenhuma ação necessária, já documentado em §7 da spec técnica (PA-01-01 da review técnica).

## Pontos

### CR-01-01 · B — Bug latente · 🟡 Médio

**`GetObserverItemState`/`TryFindChangedContainer` também consomem `IsItemKnown` — impacto em lógica de busca de IA não auditado**

**Local:** [`mods/FIKA/modded/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/StaleSearchKnowledgePatch.cs:37-53`](../../modded/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/StaleSearchKnowledgePatch.cs#L37)

**Problema:** o Postfix patcheia `PlayerSearchControllerClass.IsItemKnown` diretamente, e qualquer caminho de código que chame esse método (via o `__instance` concreto) recebe o resultado relaxado — isso inclui dois call sites adicionais, não mencionados na spec técnica nem no stub, encontrados em [`GClass2234.cs:135`](../../../../references/eft-decompiled/Assembly-CSharp/GClass2234.cs#L135) (`GetObserverItemState`) e [`:155`](../../../../references/eft-decompiled/Assembly-CSharp/GClass2234.cs#L155) (`TryFindChangedContainer`, chamado com 1 argumento, `itemAddress` default `null`). `GetObserverItemState` é usado majoritariamente em arquivos de busca de IA/bot (`AISearchControllerClass.cs`, `BotSearchControllerClass.cs`, `GClass2237.cs`, `GClass2240.cs` — confirmado por grep; nenhum arquivo de UI/rede do player aparece na lista). Como `PlayerSearchControllerClass` não sobrescreve `GetObserverItemState`/`TryFindChangedContainer` (herda de `GClass2234` sem override — confirmado por leitura completa do arquivo), qualquer código genérico que chame esses métodos num `PlayerSearchControllerClass` também é afetado pela relaxação.

**Por que importa:** não há evidência de que isso cause um bug concreto — os call sites encontrados parecem ser helpers genéricos usados primariamente por IA, e a relaxação é estritamente "item que já foi visto, em qualquer endereço, conta como conhecido" (nunca o contrário), o que é uma mudança conservadora. Mas como a spec técnica e o stub não mencionam esses dois call sites, o escopo real do patch é maior do que o documentado, e não foi validado que a IA/bot (se algum código bot chamar isso através de uma instância `PlayerSearchControllerClass` — ex.: lógica de companheiro/squad bot — ou que algum fluxo de notificação de "container mudou" dependa de `TryFindChangedContainer` retornar `true` nesse caso específico) continua se comportando como esperado.

**Sugestão:** não bloqueia o fechamento do item — os call sites de IA (`BotSearchControllerClass`/`AISearchControllerClass`) usam suas PRÓPRIAS implementações de `IsItemKnown` (sempre `true`, `BotSearchControllerClass.cs:180-183`), então o risco real se limita a código que opere especificamente sobre um `PlayerSearchControllerClass` via essa via genérica — não identificado nesta revisão. Registrar como item de observação na validação in-game (junto do checklist §8 da spec técnica): se depois da instalação aparecer algum comportamento estranho de IA/squad bot em torno de corpos/containers já buscados, ou alguma notificação de "mudança de container" deixar de disparar quando devia, revisitar este achado. Caso contrário, nenhuma ação de código é necessária.

**Decisão:**
- `[ ]` Pendente
- `[ ]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

---

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-12 | Code review 01 criada via `/code-review` |
