# 004 — Otimização de hot-paths e correção de leaks de UI · Code Review 01

**Mod:** UIFixes
**Fork:** `modded-V2`
**Spec funcional:** [004-otimizacao-hotpaths-correcao-leaks-ui-01-spec.md](004-otimizacao-hotpaths-correcao-leaks-ui-01-spec.md)
**Spec técnica:** [004-otimizacao-hotpaths-correcao-leaks-ui-02-spec-tech.md](004-otimizacao-hotpaths-correcao-leaks-ui-02-spec-tech.md)
**Asbuild:** [004-otimizacao-hotpaths-correcao-leaks-ui-05-asbuild.md](004-otimizacao-hotpaths-correcao-leaks-ui-05-asbuild.md)
**Data:** 2026-10-28

> Análise crítica do código implementado por `/code-mod`. Cada achado recebe um ID `CR-01-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 2 · Total: 2

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-01-01 | B — Bug latente | 🟠 Forte | Indexador `WeaponBuildsStorageClass.this[MongoID]` lança `KeyNotFoundException` em vez de retornar `null` | ✅ Aplicado |
| CR-01-02 | B — Bug latente | 🟠 Forte | Preservar o caminho nativo (`itemAddress = candidateAddress; return true;`) quando `candidateAddress` não tem interseção com `magAddress` | ✅ Aplicado |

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

### CR-01-01 · B — Bug latente · 🟠 Forte · ✅ Aplicado em 2026-10-28

**Indexador `WeaponBuildsStorageClass.this[MongoID]` lança `KeyNotFoundException` em vez de retornar `null`**

**Local:** [`mods/UIFixes/modded-V2/src/Patches/FilterStockPresetsPatches.cs:110`](../../modded-V2/src/Patches/FilterStockPresetsPatches.cs#L110)

**Problema:** Em `CloneAndFilter`, o código usa `builds[node.Data.Id]?.FromPreset == true`. Porém, no Assembly ([`WeaponBuildsStorageClass.cs:71-72`](../../../../references/eft-decompiled/Assembly-CSharp/WeaponBuildsStorageClass.cs#L71-L72)), embora a BSG tenha anotado `[CanBeNull]`, a implementação real é:
```csharp
[CanBeNull]
public WeaponBuildClass this[MongoID id] => Dictionary_0[id];
```
Ou seja, se `node.Data.Id` não existir em `builds.Dictionary_0`, o indexador lança `KeyNotFoundException` antes do operador `?.` ser avaliado.

**Por que importa:** Presets órfãos ou de mods removidos na árvore `OriginalChildren` causariam `KeyNotFoundException` ao abrir a tela de presets com `Show Stock Presets = false`.

**Sugestão:** Trocar `builds[node.Data.Id]?.FromPreset == true` por `builds.Dictionary_0.TryGetValue(node.Data.Id, out WeaponBuildClass build) && build != null && build.FromPreset` em `FilterStockPresetsPatches.cs:110`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `mods/UIFixes/modded-V2/src/Patches/FilterStockPresetsPatches.cs:110` — substituído indexador `builds[node.Data.Id]` por `builds.Dictionary_0.TryGetValue(...)`.

---

### CR-01-02 · B — Bug latente · 🟠 Forte · ✅ Aplicado em 2026-10-28

**Preservar o caminho nativo (`itemAddress = candidateAddress; return true;`) quando `candidateAddress` não tem interseção com `magAddress`**

**Local:** [`mods/UIFixes/modded-V2/src/Patches/ReloadInPlacePatches.cs:214-240`](../../modded-V2/src/Patches/ReloadInPlacePatches.cs#L214-L240)

**Problema:** No Fix 02 do item `001`, substituir `if (candidateAddress.Equals(magAddress))` por executar `InteractionsHandlerClass.Swap` para todo `candidateAddress != null` resolve a sobreposição parcial ("meio espaço vazio"), mas também força `Swap` sem animação de recarga quando `candidateAddress` **não tem nenhuma sobreposição** com `magAddress` (por exemplo: quando o carregador novo veio da mochila e havia outro espaço livre separado na mochila, ou quando `AlwaysSwapMags = true` e o carregador antigo é um tambor `2x2` indo para um bolso `2x2` livre separado do slot `1x2` do carregador novo).

**Por que importa:** Quando `candidateAddress` e `magAddress` não se sobrepõem em nenhuma célula, passar `itemAddress = candidateAddress; return true;` permite que `Player.FirearmController.ReloadMag` / `FikaClientFirearmController.ReloadMag` execute a animação completa de recarga nas mãos sem risco de `GridSpaceTakenError`. Já quando há sobreposição total ou parcial ("meio espaço vazio") entre `(currentMagazine, candidateAddress)` e `(magazine, magAddress)`, o `InteractionsHandlerClass.Swap` atômico é obrigatório.

**Sugestão:** Adicionar o helper `LocationsOverlap(Item itemA, ItemAddress addressA, Item itemB, ItemAddress addressB)` em `ReloadInPlacePatches.cs` (comparando retângulos `LocationInGrid` + `CalculateRotatedSize` quando ambos são `GridItemAddress` no mesmo `Grid`, ou `addressA.Equals(addressB)` caso contrário):
- Se `LocationsOverlap(currentMagazine, candidateAddress, magazine, magAddress)` for `true`: executar `InteractionsHandlerClass.Swap` atômico e retornar `false`.
- Se for `false` (vaga 100% livre sem interseção com `magazine`): atribuir `itemAddress = candidateAddress; return true;` para rodar a recarga nativa com animação completa.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `mods/UIFixes/modded-V2/src/Patches/ReloadInPlacePatches.cs:219-269` — adicionado `LocationsOverlap` cobrindo colisão total e parcial no grid e preservando `itemAddress = candidateAddress; return true;` quando não há interseção.

---

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-28 | Code review 01 criada via `/code-review` |
| 2026-10-28 | Aplicação automática de 2 achados via `/apply-code-review` — IDs aplicados: CR-01-01, CR-01-02 |
