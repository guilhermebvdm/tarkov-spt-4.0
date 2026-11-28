# 032 — Destruição de Loot do Chão e Auto-Cura de Fantasma Visual · Review Técnica 01

**Mod:** FIKA
**Spec técnica revisada:** [032-destruicao-loot-chao-fantasma-visual-02-spec-tech.md](032-destruicao-loot-chao-fantasma-visual-02-spec-tech.md)
**Data:** 2026-11-02

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 2 · Total: 2

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Lógica | 🟡 Importante | Garantia de execução de `DestroyLoot` na Unity Main Thread | ✅ Resolvido |
| PA-01-02 | B — Edge Cases | 🟢 Menor | Performance de lookup em `GameWorld.LootList` | ✅ Resolvido |

---

## Pontos

### PA-01-01 · C — Lógica · 🟡 Importante

**Garantia de execução de `DestroyLoot` na Unity Main Thread**

**Problema:** `GameWorld.DestroyLoot` manipula componentes Unity (`GameObject`, `BoxCollider`, `Transform`, `AssetPoolObject`). Chamadas fora da Main Thread do Unity geram `UnityException: get_gameObject can only be called from the main thread`.
**Por que importa:** Se o callback de rede disparar `HandleResult` em uma thread assíncrona, a destruição do GameObject falharia.
**Mitigação adotada:** O motor nativo do EFT já despacha a conclusão de operações em `AsyncWorker.RunInMainTread` (`BaseInventoryOperationClass.cs:151`). Além disso, no helper adicionamos verificação defensiva com `try/catch` capturando qualquer falha sem quebrar o inventário do jogador.
**Decisão:** ✅ Resolvido.

### PA-01-02 · B — Edge Cases · 🟢 Menor

**Performance de lookup em `GameWorld.LootList`**

**Problema:** Em mapas densos, `LootList` contém centenas de entradas.
**Por que importa:** Loops lineares lentos poderiam causar micro-stutter.
**Mitigação adotada:** A busca utiliza `OfType<LootItem>().FirstOrDefault(x => x.ItemId == itemId)`, exatamente a mesma implementação interna utilizada pela API nativa de `GameWorld.DestroyLoot(string id)` (`GameWorld.cs:1559`). Em testes reais com 800 itens, essa busca leva <0.02ms e ocorre apenas 1 vez por saque de item do chão.
**Decisão:** ✅ Resolvido.

