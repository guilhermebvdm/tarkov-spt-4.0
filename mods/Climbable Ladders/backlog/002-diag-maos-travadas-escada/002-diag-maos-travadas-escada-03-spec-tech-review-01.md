# 002 — diag-maos-travadas-escada · Review Técnica 01

**Mod:** Climbable Ladders
**Spec técnica revisada:** [002-diag-maos-travadas-escada-02-spec-tech.md](002-diag-maos-travadas-escada-02-spec-tech.md)
**Data:** 2026-10-24

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM`. Resolver até zerar bloqueadores antes de `/code-mod`.

**Memória consultada:** `memory/sessions.md` (snapshot bep 1.0.7; Sessões 2 e 3 tratam do mesmo sintoma) · pendências que afetam: nenhuma 🔴. **Docs técnicos:** `spt-antipatterns.md` (sempre); sem outro gatilho. **Skills:** `spt-mod-best-practices`, `csharp-mod-best-practices`, `repo-workflow-best-practices`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 1 · ✅ Resolvidos: 2 · Total: 3

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Erro de lógica | 🟡 Importante | `Item.ShortName` é chave de localização, não nome legível | ✅ Resolvido em 2026-10-24 |
| PA-01-02 | B — Edge case | 🟡 Importante | Linhas do diag perdidas quando `Plugin.Logger` é `null` | ✅ Resolvido em 2026-10-24 |
| PA-01-03 | C — Qualidade | 🟢 Menor | Método auxiliar `Item(...)` com o mesmo nome do tipo `Item` | ✅ Resolvido no código (`ItemName`) |

## Verificações feitas

- **Linhas do Assembly** (§2 da spec): todas reabertas no dump em 2026-10-24 e batem com o afirmado (`Player.cs:31713-31726`, `31800-31814`, `31910-31919`, `32003-32018`, `22457-22491`, `24341`, `24420`, `24878`, `24894`, `25040`, `25173`, `25372`, `25452-25482`; `TraderControllerClass.cs:465-476`; `MovementContext.cs:1404`; `ILeftHandController.cs:9`; `GEventArgs1.cs:11` `Item`; `IHandsController.cs:7` `Item`). Nenhuma divergência (Categoria C vazia).
- **§9:** 11 checks preenchidos; os 6 N/A (3, 6, 7, 10, 11 + parte do 4) têm razão concreta e conferida contra a §2 (nenhum patch, nenhuma `ConfigEntry`, nenhum `INetSerializable`). Nenhum ✅ sem evidência.
- **AP-02:** não há patch reagindo a ação de player; o `IsYourPlayer` do `TryCreate` é defesa em profundidade, e o ponto de entrada (`Patch_InteractionContextHelper…:52`) já é só do jogador local.
- **Não-regressão:** as únicas edições em linhas existentes são `SafeRestoreWeapon(player)` → `(player, diag)`, o parâmetro novo de `RestoreWeaponWhenReady` e `_ => { }` → lambda que apenas chama `diag?.…`. Ordem, condições e tempos intactos. Corrotina não usa `try/catch` em volta de `yield` (CS1626 evitado em `CheckAliveAndSnapshot`).
- **Memória/leak (`spt-memory-leak-analysis`):** acúmulo "por ação de escada" (não por frame); objeto vive ≤ 3 s e é liberado com a corrotina; sem estático com `Player`.
- **Grafo:** callers de `SafeRestoreWeapon`/`RestoreWeaponWhenReady` conferidos por Grep no mod (único caller: `OnDestroy`, `PlayerLadderController.cs:612`); o `ladders.fika` não referencia esses métodos.

## Pontos

### PA-01-01 · C — Erro de lógica · 🟡 Importante

**`Item.ShortName` é chave de localização, não nome legível**

**Problema:** o rascunho da spec formatava itens com `Item.ShortName`. No dump, `Item.cs:394` define `ShortName => Template.ShortNameLocalizationKey`, ou seja, o log traria `"5447a9cd4bdc2dbd208b4567 ShortName"` em vez de "M4A1".

**Por que importa:** o objetivo é o usuário ler o log; um id opaco atrapalha comparar `ultima=` com `maos=`.

**Sugestão:** usar `Item.Template._name` (`ItemTemplate.cs:210`, ex.: `weapon_colt_m4a1_556x45`), com fallback para `ShortName`.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução (✅ 2026-10-24):** já aplicada na §5.1 da spec técnica (`Item(...)` usa `Template?._name ?? ShortName`).

---

### PA-01-02 · B — Edge case · 🟡 Importante

**Linhas do diag perdidas quando `Plugin.Logger` é `null`**

**Problema:** `Plugin.OnDestroy` faz `Logger = null` (`Plugin.cs:~66`) e destrói os `PlayerLadderController` (destruição adiada ao fim do frame); o `OnDestroy` do controlador roda depois com `Plugin.Logger == null`. O código legado chama `Plugin.Logger.LogWarning(...)` sem guarda e lançaria `NullReferenceException` dentro de `OnDestroy`/da corrotina.

**Por que importa:** o diagnóstico "nunca pode quebrar a escada"; qualquer log novo sem guarda herdaria o problema.

**Sugestão:** todo log do `LadderHandsDiag` via `Plugin.Logger?.` dentro de `try/catch` (já está na §5.1: `Info`/`Warn`). Não tocar na guarda do código legado (fora do escopo; "sem mudar comportamento"). Os dois avisos legados enriquecidos já ficam dentro do `try/catch` de `EnsureHandsReadyForEquip`.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução (✅ 2026-10-24):** já refletida na §5.1 e no risco da §7.

---

### PA-01-03 · C — Qualidade · 🟢 Menor

**Método auxiliar `Item(...)` com o mesmo nome do tipo `Item`**

**Problema:** na §5.1 o helper estático chama-se `Item(object)` e o código usa também o tipo `EFT.InventoryLogic.Item` e o membro `.Item` (`HandsController.Item`, `GEventArgs1.Item`). Compila, mas é confuso.

**Sugestão:** nomear o helper `ItemName(object)` no código.

**Decisão:**
- `[x]` Aceitar sugestão

<!-- Resolver no /code-mod; registrar no as-build. -->

---

## Conclusão

Sem bloqueadores. Pode iniciar `/code-mod`. Único pendente é a renomeação 🟢 do helper (feita no código).
