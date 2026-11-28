# 002 — Painéis de container se empilham ao saquear corpos, vaza pro stash · Review Técnica 01

**Mod:** UIFixes
**Spec técnica revisada:** [002-paineis-container-empilham-saque-02-spec-tech.md](002-paineis-container-empilham-saque-02-spec-tech.md)
**Data:** 2026-09-26

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

**Memória consultada:** snapshot de 2026-09-08 (Sessão 9b) — sem pendências que afetem este item.
**Docs técnicos lidos (gatilho disparado):** `spt-antipatterns.md` (sempre) · `spt4-vs-spt41-gclass-deobfuscation.md` (spec cita `GClass3829`/`GClass3831`).
**Grafo de código:** `graphify-eft` (MCP) indisponível nesta sessão (conexão falhou) — auditoria de overrides feita por leitura direta do Assembly (`Grep`/`Read`) em vez de `get_neighbors`; evidência abaixo é leitura de arquivo real, não grafo.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 2 · 🟢 Menores: 0 · ✅ Resolvidos: 2 · Total: 2

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Erro de Lógica | 🟡 Importante | Auditoria AP-03 incompleta: faltam os overrides de `Close()` de `GridWindow` e `InfoWindow` | ✅ Resolvido |
| PA-01-02 | B — Edge Case | 🟡 Importante | Postfix mais amplo (`UIInputNode.Close()`) sem try/catch | ✅ Resolvido |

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

### PA-01-01 · C — Erro de Lógica · 🟡 Importante (✅ Resolvido em 2026-09-26)

**Auditoria AP-03 incompleta: faltam os overrides de `Close()` de `GridWindow` e `InfoWindow`**

**Problema:** A spec técnica (§1 e §9 check 3) afirma que `Window<TContext>.Close()` ([`Window-1.cs:155-169`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI/Window-1.cs#L155)) é "o único override relevante no caminho de `InfoWindow`/`GridWindow`" e marca o check 3 (AP-03: "TODOS os overrides auditados") como ✅. Isso está incompleto: tanto `GridWindow` quanto `InfoWindow` **também** têm o seu próprio `override void Close()`, que a spec não cita nem audita:
- [`GridWindow.cs:193-210`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI/GridWindow.cs#L193)
- [`InfoWindow.cs:138-153`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI/InfoWindow.cs#L138)

**Por que importa:** AP-03 existe exatamente pra pegar o caso "existe um override que não chama `base.X()` e o patch nunca dispara" — citar só a camada intermediária (`Window<TContext>`) sem confirmar as camadas MAIS derivadas (`GridWindow`/`InfoWindow`, que são os tipos REAIS instanciados em runtime) deixa a alegação de ✅ sem evidência completa, que é precisamente o critério de bloqueio Categoria C descrito no processo de review.

Verificação feita nesta review (leitura direta):
- `GridWindow.Close()` (linha 193-210) executa lógica própria (desinscrição de evento, `DestroyImmediate` da view de sub-grades) e chama `base.Close()` **incondicionalmente** na linha 205, sem nenhum `return` antes disso.
- `InfoWindow.Close()` (linha 138-153) idem — chama `base.Close()` incondicionalmente na linha 149.

Ou seja: a cadeia real é `GridWindow.Close()` → `base.Close()` (`Window<GClass3831>.Close()`) → `base.Close()` (`UIInputNode.Close()`), e simetricamente para `InfoWindow` via `Window<GClass3829>`. Ambas as camadas mais derivadas **chamam base sem exceção** — a conclusão da spec (patchear `UIInputNode.Close()` cobre os dois tipos) **continua correta**, só a evidência citada estava incompleta.

**Sugestão:** Adicionar ao §2 (Pontos de patch) duas linhas novas citando `GridWindow.cs:193-210` e `InfoWindow.cs:138-153` como "Leitura/evidência — confirma que o override mais derivado também chama `base.Close()` incondicionalmente, sem early-return antes disso", e atualizar a evidência do check 3 em §9 para citar essas duas linhas em vez de só `Window-1.cs:155-169`.

**Decisão:**
- [x] Aceitar sugestão
- [ ] Caminho alternativo: _________________

**Resolução:** Spec técnica (`02-spec-tech.md`) atualizada: §2 ganhou duas linhas novas (`GridWindow.cs:193-210`, `InfoWindow.cs:138-153`) e o check 3 do §9 foi reescrito citando as três camadas da cadeia (`GridWindow`/`InfoWindow` → `Window<TContext>` → `UIInputNode`), todas confirmadas chamando `base.Close()` incondicionalmente.

---

### PA-01-02 · B — Edge Case · 🟡 Importante (✅ Resolvido em 2026-09-26)

**Postfix mais amplo (`UIInputNode.Close()`) sem try/catch**

**Problema:** O novo alvo (`UIInputNode.Close()`, [`UIInputNode.cs:19`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI/UIInputNode.cs#L19)) é chamado por **qualquer** subclasse de `UIInputNode` no jogo inteiro — não só `InfoWindow`/`GridWindow`. O stub do `Postfix` em §5 da spec técnica não tem `try/catch`, violando o checklist de `csharp-mod-best-practices` ("Patches: prefix/postfix bodies wrapped in try/catch + log?") e `spt-mod-best-practices` §5 ("Wrap every Harmony patch body in try/catch... An unhandled exception inside a prefix can prevent the original method from running").

**Por que importa:** `WindowManager.Instance` ([`WindowManager.cs:26-37`](../../modded/src/WindowManager.cs#L26)) desreferencia `ItemUiContext.Instance.gameObject` sem nenhum null-check. Levantei a hipótese de que isso pudesse quebrar se algum diálogo antigo do jogo (ex.: `CaptchaWindow`, `BanTimeWindow`, `MessageWindow` — todos em `EFT.UI`, plausivelmente também `UIInputNode`) fechasse **antes** de `ItemUiContext.Instance` existir (ex.: tela de login/captcha, antes do menu principal montar a UI de item). Investigação: `ItemUiContext.Instance` é referenciado sem NENHUM guard em pelo menos 15 pontos diferentes já existentes no mod (`WindowManager.cs:32,125,142,146`, `DrawMultiSelect.cs:207`, `MultiSelectController.cs:25`, `ContextMenuPatches.cs` linhas 76-107, etc.) — ou seja, a suposição "`ItemUiContext.Instance` está sempre disponível quando qualquer patch deste mod roda" já é uma premissa estabelecida em todo o resto do código, não uma introduzida por esta correção. Isso reduz a severidade (não é um risco NOVO), mas o Postfix editado por este item é justamente o que passa a dispersar por uma superfície de disparo muito maior (fechamento de janela de UI em qualquer lugar do jogo, não só a tela de item) — é o ponto mais barato e natural pra adicionar a rede de segurança, já que estamos editando exatamente esta classe.

**Sugestão:** Envolver o corpo do `Postfix` de `WindowClosePatch` em `try/catch (Exception ex) { Plugin.Instance.Logger.LogError(ex); }` (mesmo padrão de log já usado em `ReloadInPlacePatches.cs`/outros patches do repo), sem alterar a lógica — só isolar a chamada a `WindowManager.Instance.OnClose(__instance)` de qualquer exceção inesperada, pra nunca arriscar quebrar o fechamento nativo de uma janela do jogo por causa de um efeito colateral do mod.

**Decisão:**
- [x] Aceitar sugestão
- [ ] Caminho alternativo: _________________

**Resolução:** Stub do `WindowClosePatch.Postfix` em `02-spec-tech.md` §5 atualizado para envolver a chamada em `try/catch`, logando via `Plugin.Instance.Logger.LogError` em caso de exceção — mesmo padrão já usado em outros patches do mod (ex.: `ReloadInPlacePatches.cs`).

---

## Status final

Sem bloqueadores 🔴. Os 2 pontos 🟡 levantados foram aceitos e já aplicados diretamente na spec técnica nesta mesma sessão (ambos eram completude de evidência/robustez, não decisões de design). **Pronto para `/code-mod`.**
