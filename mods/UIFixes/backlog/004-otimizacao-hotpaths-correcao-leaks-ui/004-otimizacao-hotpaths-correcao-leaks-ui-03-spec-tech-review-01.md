# 004 — Otimização de hot-paths e correção de leaks de UI · Review Técnica 01

**Mod:** UIFixes
**Fork:** `modded-V2`
**Spec técnica revisada:** [004-otimizacao-hotpaths-correcao-leaks-ui-02-spec-tech.md](004-otimizacao-hotpaths-correcao-leaks-ui-02-spec-tech.md)
**Data:** 2026-10-28

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 2 · Total: 2

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | B — Edge Case | 🟡 Importante | `WeaponModdingScreenZoomPatch` e `EditBuildScreenZoomPatch` ainda adicionam novo lambda a `OnOnScroll` se `Awake` rodar mais de uma vez | Resolvido na review 02 |
| PA-01-02 | A — Gap | 🟢 Menor | Confirmar equivalência de `Input.anyKeyDown` com modificadores em `KeyboardShortcut.IsDown()` | Resolvido na review 02 |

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

### PA-01-01 · B — Edge Case · 🟡 Importante

**`WeaponModdingScreenZoomPatch` e `EditBuildScreenZoomPatch` podem evitar inscrição duplicada se verificarem a existência prévia de `ScrollTrigger`**

**Problema:** Em `WeaponZoomPatches.cs:32,64` (§1 e §4 da spec técnica), trocar `AddComponent<ScrollTrigger>()` por `GetOrAddComponent<ScrollTrigger>()` evita componentes `ScrollTrigger` duplicados caso `Awake` execute mais de uma vez no mesmo `GameObject`, mas `scrollTrigger.OnOnScroll += ...` logo abaixo ainda adicionaria um segundo lambda ao mesmo `ScrollTrigger` se ele já existisse.

**Por que importa:** Se `ScrollTrigger` já existir no `GameObject`, adicionar `OnOnScroll +=` novamente dobraria a velocidade do zoom (`0.12f * 2`).

**Sugestão:** Em `EditBuildScreenZoomPatch.Prefix` e `WeaponModdingScreenZoomPatch.Prefix` (`WeaponZoomPatches.cs`), checar `if (__instance.gameObject.GetComponent<ScrollTrigger>() != null) return;` antes de `AddComponent<ScrollTrigger>()` (ou limpar o evento antes de inscrever). Assim garantimos tanto 1 único componente quanto 1 único handler `OnOnScroll`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

---

### PA-01-02 · A — Gap · 🟢 Menor

**Confirmar equivalência de `Input.anyKeyDown` com modificadores em `KeyboardShortcut.IsDown()`**

**Problema:** A §1.1 afirma que `Input.anyKeyDown` é sempre `true` quando `KeyboardShortcut.IsDown()` retorna `true`. Vale documentar explicitamente na spec/código que `KeyboardShortcut.IsDown()` exige `Input.GetKeyDown(MainKey)` no frame atual (enquanto as teclas modificadoras `Ctrl`/`Alt`/`Shift` já estão seguradas com `Input.GetKey`), e o `GetKeyDown(MainKey)` é o que garante `Input.anyKeyDown == true` naquele frame.

**Por que importa:** Clareza de manutenção futura para evitar que alguém confunda `IsDown()` (borda de subida, 1 frame) com `IsPressed()` (contínuo).

**Sugestão:** Incluir comentário curto junto ao guard `if (!Input.anyKeyDown)` em `ContextMenuShortcutPatches.cs` e `MultiSelectPatches.cs` explicando que `IsDown()` depende de `Input.GetKeyDown(MainKey)`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________
