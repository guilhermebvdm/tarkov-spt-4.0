# 024 — Item vira "desconhecido" ao mover dentro de corpo compartilhado · Review Técnica 01

**Mod:** FIKA
**Spec técnica revisada:** [024-item-desconhecido-apos-mover-corpo-02-spec-tech.md](024-item-desconhecido-apos-mover-corpo-02-spec-tech.md)
**Data:** 2026-10-12

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM`. Resolver até zerar bloqueadores antes de `/code-mod`.

**Memória consultada:** snapshot de 2026-10-11 (Sessão 15) · pendências que afetam: nenhuma.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 3 · Total: 3

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Erro de Lógica | 🟡 Importante | §7 afirma "sem indício de overlap" com UIFixes, mas o indício existe e é direto | ✅ Resolvido |
| PA-01-02 | A — Gap | 🟢 Menor | §6 não registra que UIFixes substitui `GridView.PrepareItems` por completo | ✅ Resolvido |
| PA-01-03 | C — Erro de Lógica | 🟢 Menor | Check 5 (§9) cita evidência que não sustenta a alegação escrita | ✅ Resolvido |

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

### PA-01-01 · C — Erro de Lógica · 🟡 Importante · ✅ Resolvido em 2026-10-12

**§7 afirma "sem indício de overlap" com UIFixes, mas o indício existe e é direto**

**Problema:** §7 ("Riscos e dependências") afirma: *"`UIFixes`... não tem patch conhecido em `PlayerSearchControllerClass`/`GridItemView.UpdateInfo`/`IsItemKnown` — não investigado a fundo nesta spec por não haver indício de overlap."* Um grep de poucos segundos (`IsItemKnown|PlayerSearchControllerClass|SearchController\.` em `mods/UIFixes/modded`) encontra overlap real e direto: [`UIFixes/modded/src/Patches/FixGridPrepareItemsPatch.cs:24`](../../../UIFixes/modded/src/Patches/FixGridPrepareItemsPatch.cs#L24) — `____itemController.SearchController.IsItemKnown(item, item.Parent)` —, dentro de um `Prefix` que **substitui por completo** `GridView.PrepareItems` (`[PatchPrefix] ... return false;`, nunca roda o corpo nativo daquele método).

**Por que importa:** a afirmação "não há indício" é factualmente incorreta e viola a própria cultura de evidência do repo (AP-09 — não inferir ausência sem checar; aqui nem houve o grep). Mais relevante para o conteúdo: existe um **terceiro** call site de `IsItemKnown` (além dos dois já documentados em `GridItemView.cs:244` e `:984`) que a spec não lista. Isso não é um conflito — o `Postfix` beneficia esse call site também, de graça, já que ele chama o mesmo método nativo patcheado — mas a documentação do mod fica incompleta para quem for debugar ou revisar compatibilidade depois.

**Sugestão:** corrigir §7 para citar `FixGridPrepareItemsPatch.cs:24` explicitamente como terceiro consumidor confirmado de `IsItemKnown`, e declarar que o `Postfix` único (§1.4/§5) cobre os três call sites (os dois nativos de `GridItemView` e este do UIFixes) sem necessidade de ação adicional — reforço positivo da escolha do ponto de patch (nível de dados, não de UI), não um risco a mitigar.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Sugestão aplicada conforme proposto — §7 da spec técnica reescrito citando `FixGridPrepareItemsPatch.cs:24` como terceiro consumidor confirmado de `IsItemKnown`, declarando que o Postfix único cobre os três call sites.

---

### PA-01-02 · A — Gap de Especificação · 🟢 Menor · ✅ Resolvido em 2026-10-12

**§6 não registra que UIFixes substitui `GridView.PrepareItems` por completo**

**Problema:** §6 ("Fluxo de dados") traça o passo [D] como "GridItemView reavalia IsSearched... (GridItemView.cs:244 na criação da view)", citando implicitamente o caminho nativo de criação (`GridView.OnItemAdded` → `itemUiContext.CreateItemView`, `GridView.cs:676`, lido durante a criação desta spec). Porém `FixGridPrepareItemsPatch.cs` ([UIFixes/modded/src/Patches/FixGridPrepareItemsPatch.cs:19-36](../../../UIFixes/modded/src/Patches/FixGridPrepareItemsPatch.cs#L19)) substitui integralmente `GridView.PrepareItems` via `Prefix` com `return false`, chamando em seu lugar `__instance.method_4(item, location, ___itemUiContext_0, null)` — um caminho de criação possivelmente diferente do documentado em §6, e não auditado nesta spec.

**Por que importa:** não bloqueia a correção — o ponto de patch escolhido (`IsItemKnown`, nível de dados) é "folha" o suficiente para ser alcançado por qualquer caminho de criação de view que termine chamando-o (confirmado: `FixGridPrepareItemsPatch.cs:24` também chama `IsItemKnown` diretamente, ver PA-01-01). Mas deixa §6 incompleto para quem precisar depurar um caso em que o fix não resolver visualmente (ex.: se `method_4` tiver alguma lógica de cache própria que não rechame `IsItemKnown` em todo refresh).

**Sugestão:** adicionar uma nota em §6 (ou §7) reconhecendo que `GridView.PrepareItems` é substituído por `FixGridPrepareItemsPatch` neste repo (UIFixes está instalado/ativo) e que o caminho exato de criação de view com UIFixes ativo não foi auditado a fundo nesta spec — o fix não depende disso (é alcançado por qualquer caminho, ver PA-01-01), mas a nota evita que uma investigação futura assuma incorretamente que `GridView.OnItemAdded`/`:676` é sempre o caminho ativo neste mod.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Sugestão aplicada conforme proposto — nota adicionada no fluxo de dados (§6) da spec técnica, reconhecendo a substituição de `GridView.PrepareItems` pelo UIFixes e esclarecendo que não afeta a correção.

---

### PA-01-03 · C — Erro de Lógica · 🟢 Menor · ✅ Resolvido em 2026-10-12

**Check 5 (§9) cita evidência que não sustenta a alegação escrita**

**Problema:** §9 check 5 justifica N/A com: *"Dictionary_0/HashSet_1/HashSet_2 são estado NATIVO (...) já gerido pelo ciclo de vida do próprio `PlayerSearchControllerClass` (recriado por raid pelo motor, `Player.cs:22921-22932`)."* A citação (`Player.cs:22907-22932`, lida nesta sessão) mostra **qual subclasse é construída** (`PlayerSearchControllerClass` para jogador humano vs. `BotSearchControllerClass` para bot) — não confirma que essa construção acontece a cada raid (em vez de uma vez por sessão de jogo/processo). A conclusão do check (N/A) está correta, mas por um motivo mais simples que não depende dessa citação.

**Por que importa:** um leitor que confira a citação esperando prova do ciclo-de-vida-por-raid não vai encontrar isso ali — a citação sustenta uma alegação diferente (qual classe é usada) da que está escrita no check (quando ela é recriada).

**Sugestão:** reescrever a razão do check 5 para algo como: *"O patch não introduz NENHUM estado próprio — é um `Postfix` stateless (confirmado no stub §5, sem campo estático nem recurso a limpar). Portanto não há nada de novo a vazar entre raids, independente do ciclo de vida do `Dictionary_0` nativo em si (que é responsabilidade do motor, fora do escopo deste patch)."* Isso remove a dependência da citação `Player.cs:22921-22932` para esta alegação específica — essa citação continua válida e necessária para sustentar a alegação original do §1.1 (qual classe é usada por jogador humano vs. bot), só não prova o ciclo-de-vida-por-raid citado no check 5.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Sugestão aplicada conforme proposto — check 5 (§9) reescrito para justificar o N/A pela ausência de estado próprio do patch, sem depender da citação que não provava o ciclo-de-vida-por-raid.
