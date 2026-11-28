# 003 — Recarga por arrastar/R trava arma do convidado no FIKA · Review Técnica 01

**Mod:** UIFixes
**Spec técnica revisada:** [003-recarga-arrastar-trava-convidado-fika-02-spec-tech.md](003-recarga-arrastar-trava-convidado-fika-02-spec-tech.md)
**Data:** 2026-10-23

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

**Memória consultada:** snapshot de 2026-10-12 (Sessão 10) — sem pendências 🔴; nenhuma pendência 🟡 ignorada pela spec técnica.
**Docs técnicos lidos (gatilho disparado):** `spt-antipatterns.md` (sempre) · `spt4-vs-spt41-gclass-deobfuscation.md` (aliases já conferidos na spec).
**Verificações adicionais feitas nesta review:**
- Confirmado por leitura direta que `FikaBackendUtils.IsServer` ([`mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:126-128`](../../../FIKA/modded-V4/Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs#L126)) é uma **propriedade** pública (`GetProperty`, não `GetField`, está correto no stub) — e que o próprio comentário XML dessa propriedade documenta explicitamente: *"Headless clients are always raid hosts (`IsServer` is always `true`)"*. Isso confirma que em uma sessão com Headless, **todo jogador humano** (incluindo quem seria "o host" numa sessão sem Headless) é `IsServer == false` — ou seja, `FikaIsClient()` retorna `true` pra qualquer jogador humano nesse topology, aplicando o fallback seguro universalmente. Comportamento correto, mas não estava dito explicitamente na spec (ver PA-01-01).
- Confirmado que `FikaClientFirearmController` (`mods/FIKA/modded-V4/.../FikaClientFirearmController.cs`) também **não sobrescreve `Execute`** — reforça que a auditoria AP-03 da spec está completa (nenhum terceiro override de `Execute` existe em nenhum dos dois lados, cliente ou observado).
- Retracei manualmente os dois pontos de entrada no guard (`SwapIfNoSpacePatch.Prefix` e `WeaponApplyPatch.Postfix`) contra os bails já existentes no código atual — nenhuma interação inesperada com `AlwaysSwapMags`/`itemAddress` incoming não-nulo (ver PA-01-02).

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 2 · ✅ Resolvidos: 2 · Total: 2

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | A — Gap | 🟢 Menor | Comportamento em Headless (todo humano = "convidado") não documentado explicitamente | ✅ Resolvido |
| PA-01-02 | A — Gap | 🟢 Menor | Stub não deixa explícito que `itemAddress` fica no valor de entrada (não forçado a `null`) quando o guard do convidado dispara | ✅ Resolvido |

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

### PA-01-01 · A — Gap · 🟢 Menor (✅ Resolvido em 2026-10-23)

**Comportamento em Headless (todo jogador humano = "convidado") não documentado explicitamente**

**Problema:** A spec técnica (§1.3, §7) descreve a guarda como "convidado vs. host/solo", mas não menciona o caso de sessão via **Headless** — onde, pelo próprio comentário XML de `FikaBackendUtils.IsServer`, **todo jogador humano** conectado é `IsServer == false` (só o processo Headless em si é `IsServer == true`). Isso significa que `FikaIsClient()` retorna `true` pra qualquer humano numa sessão Headless, inclusive quem seria "o dono da sessão" numa sessão sem Headless.

**Por que importa:** O comportamento resultante está **correto** (todo humano numa sessão Headless se beneficia do fallback seguro, o que é exatamente o desejado, já que logs anteriores deste mesmo backlog confirmaram o bug acontecendo especificamente em sessões Headless) — mas um leitor da spec/código no futuro pode se confundir achando que a guarda "só" afeta convidados numa sessão host-comum, e não perceber que ela também cobre (corretamente) o caso Headless.

**Sugestão:** Adicionar uma frase explícita em §7 (Riscos e dependências) confirmando esse comportamento como intencional e correto, citando o comentário XML de `FikaBackendUtils.cs:56`.

**Decisão:** `[x]` Aceitar sugestão

**Resolução:** Adicionada frase em §7 da spec técnica confirmando que, em sessão Headless, todo jogador humano é tratado como "convidado" (comportamento correto e intencional, não um descuido).

---

### PA-01-02 · A — Gap · 🟢 Menor (✅ Resolvido em 2026-10-23)

**Stub não deixa explícito que `itemAddress` fica no valor de entrada quando o guard do convidado dispara**

**Problema:** No stub de `SwapIfNoSpacePatch.Prefix` (§5), quando `Plugin.FikaIsClient()` é verdadeiro, o código faz `return true;` sem tocar em `itemAddress`. A spec descreve isso em prosa como "deixa `itemAddress` null", mas isso só é estritamente verdade quando `itemAddress` já chegou `null` nesta chamada (o caso real do bug relatado — rig 100% cheio). Não fica registrado no próprio stub que, em tese, `itemAddress` poderia já ter um valor não-nulo de entrada (ex.: com `AlwaysSwapMags` ligado) — retracei esse caminho nesta review e confirmei que, nesse sub-caso, a busca própria do método (`candidateAddress`) não bateria com `magAddress` de qualquer forma (porque geuinamente existe outra vaga livre), então o guard do convidado não chegaria a disparar — mas isso não estava registrado como evidência na spec, só verificado agora.

**Por que importa:** Sem esse registro, um futuro code review poderia levantar a mesma dúvida do zero, ou pior, "corrigir" o código pra forçar `itemAddress = null` explicitamente sem necessidade (mudança sem efeito prático, mas que adicionaria confusão sobre por que foi feita).

**Sugestão:** Adicionar um comentário de uma linha no stub explicando que `itemAddress` permanece com o valor de entrada (na prática `null`, porque o guard só é alcançado quando a busca própria deste método encontra `candidateAddress.Equals(magAddress)`, o que correlaciona com "não há vaga genuína em lugar nenhum").

**Decisão:** `[x]` Aceitar sugestão

**Resolução:** Comentário adicionado ao stub em §5 da spec técnica.

---

## Status final

Sem bloqueadores 🔴 nem pontos 🟡. Os 2 pontos 🟢 foram esclarecimentos de documentação, já aplicados diretamente na spec técnica nesta mesma sessão. **Pronto para `/code-mod`.**
