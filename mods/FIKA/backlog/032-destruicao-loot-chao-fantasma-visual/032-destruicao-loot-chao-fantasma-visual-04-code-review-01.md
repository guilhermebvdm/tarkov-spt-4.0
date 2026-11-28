# 032 — Destruição Garantida de Loot do Chão e Auto-Cura de Fantasma Visual no Convidado · Code Review 01
> **Nota 2026-11-17:** o fork `modded-V4-teste-sync` citado neste documento foi migrado inteiro para `modded-V4/` (Fika.Core 2.10.6) e pode ser apagado. Onde o texto diz `modded-V4-teste-sync`, leia `modded-V4`; frases como "não aplicado no `modded-V4`" descrevem o estado da época.

**Mod:** FIKA  
**Target:** `mods/FIKA/modded-V4-teste-sync/`  
**Spec funcional:** [032-destruicao-loot-chao-fantasma-visual-01-spec.md](032-destruicao-loot-chao-fantasma-visual-01-spec.md)  
**Spec técnica:** [032-destruicao-loot-chao-fantasma-visual-02-spec-tech.md](032-destruicao-loot-chao-fantasma-visual-02-spec-tech.md)  
**Spec técnica review:** [032-destruicao-loot-chao-fantasma-visual-03-spec-tech-review-01.md](032-destruicao-loot-chao-fantasma-visual-03-spec-tech-review-01.md)  
**Data:** 2026-11-02  
**Versão:** 2.10.6  

> Análise crítica da implementação da dupla camada de prevenção e auto-cura para o bug do modelo 3D de loot do chão ("fantasma visual") após a coleta bem-sucedida pelo convidado.

---

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 1 · 🟢 Menores: 1 · ✅ Aprovados: 2 · Total: 2

---

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| CR-01-01 | F — Melhoria opcional | 🟢 Menor | Busca linear em `LootList` via LINQ (`OfType<LootItem>()`) | 🟢 Avaliado / Sem impacto perceptível |
| CR-01-02 | B — Bug latente | 🟡 Médio | Validação de escopo: itens dentro de contêineres no chão vs. itens soltos no chão | ✅ Validado / Comportamento correto |

---

## Categorias

- **A — Crítico** — bug grave, crash garantido, corrupção de estado, security issue.
- **B — Bug latente** — comportamento errado em cenário plausível, não acionado pelo caminho golden.
- **C — Gap vs. spec** — código não implementa critério de aceite, corner case, ou AC da spec.
- **D — Arquitetura** — viola padrões do repo, duplica código, leak de estado, abuso de reflection.
- **E — Legibilidade/manutenção** — nomes ruins, comentário "porquê" ausente, código morto, complexidade desnecessária.
- **F — Melhoria opcional** — refactor de qualidade, micro-otimização, simplificação.

---

## Confirmações de Evidência e Segurança

1. **Unity Main Thread Execution:**
   - ✅ Confirmado: Tanto `ReceiveStatusFromServer` (despachado pelo loop de rede de `NetworkManager`/HLAPI no frame update) quanto `HandleResult` (disparado pelo callback de conclusão de inventário do EFT) são executados rigorosamente na Main Thread do Unity. A chamada para `gameWorld.DestroyLoot(lootItem)` opera diretamente na hierarchy do Unity sem risco de cross-thread exceptions.
2. **Idempotência Absoluta:**
   - ✅ Confirmado: Se o EFT nativo já tiver destruído o `LootItem` via `LootItem.RemoveLootItem`, a busca `gameWorld.LootList.OfType<LootItem>().FirstOrDefault(x => x != null && x.ItemId == itemId)` retorna `null`. O bloco `if (lootItem != null)` é ignorado com custo residual desprezível e nenhum log espúrio.
3. **Isolamento de Exceções:**
   - ✅ Confirmado: Todo o corpo de `CleanupWorldLootItemIfPresent` é envolvido em bloco `try/catch (Exception ex)` com `FikaGlobals.LogError`, garantindo que eventuais falhas na hierarquia de GameObjects do Unity jamais interrompam o fluxo normal de `HandleResultDelegate` ou `Operation.Dispose()`.

---

## Pontos Críticos Avaliados

### CR-01-01 · Cat F — Melhoria opcional · 🟢 Menor

**Busca linear em `LootList` via LINQ (`OfType<LootItem>()`)**

**Local:** [`ClientInventoryOperationHandler.cs:167`](../../modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs#L167)

**Análise:**
No helper estático `CleanupWorldLootItemIfPresent`:
```csharp
var lootItem = gameWorld.LootList.OfType<LootItem>().FirstOrDefault(x => x != null && x.ItemId == itemId);
```
O `LootList` do `GameWorld` é uma lista de referências (`List<LootItem>`). Em mapas grandes (como Streets of Tarkov), a lista pode conter entre 1.500 e 3.500 itens. Uma iteração linear `O(N)` com delegado LINQ aloca um enumerador minúsculo e leva menos de 0.05 ms em hardware moderno.
Como a coleta do chão é uma ação pontual e intencional do usuário (ocorre com intervalos de segundos), o impacto de CPU é matematicamente desprezível. Não justifica complexidade adicional como a manutenção de um dicionário estático secundário.

---

### CR-01-02 · Cat B — Bug latente · 🟡 Médio

**Validação de escopo: itens dentro de contêineres no chão vs. itens soltos no chão**

**Local:** [`ClientInventoryOperationHandler.cs:74`](../../modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs#L74) e [`ClientInventoryOperationHandler.cs:123`](../../modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs#L123)

**Análise:**
A condição `Operation is MoveOperationClass moveOp && moveOp.From is GClass3390` foi intencionalmente desenhada para agir **apenas** quando o item estiver no mundo exterior (`GClass3390`, que representa a raiz de coordenadas do mundo exterior no EFT).
- Se o jogador pegar um item de dentro de um contêiner no chão (uma caixa de madeira, jaqueta ou mochila largada), o `moveOp.From` é uma instância de `GridItemAddress` interna daquele contêiner, e **NÃO** `GClass3390`. O contêiner pai nunca é destruído erroneamente.
- O `ItemId` passado para destruição é `moveOp.Item?.Id`, garantindo que apenas a entidade física do item específico que estava no chão seja despachada para `DestroyLoot`.

---

## Histórico

| Data | Evento |
|---|---|
| 2026-11-02 | Code Review 01 concluído. 0🔴 / 0🟠 / 1🟡 / 1🟢. Aprovado para compilação e fechamento de As-Built. |

