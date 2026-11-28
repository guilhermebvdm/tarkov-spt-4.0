# 023 — Item travado permanentemente num corpo compartilhado entre jogadores · Review Técnica 01

**Mod:** FIKA
**Spec técnica revisada:** [023-item-travado-permanente-corpo-compartilhado-02-spec-tech.md](023-item-travado-permanente-corpo-compartilhado-02-spec-tech.md)
**Data:** 2026-10-11

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM`. Resolver até zerar bloqueadores antes de `/code-mod`.

**Memória consultada:** snapshot de 2026-10-11 (Sessão 14) de `mods/FIKA/memory/sessions.md` · pendências que afetam: [P-14.1] — não endereçada diretamente nesta review (é consumida pela spec técnica em si, não pela revisão dela); nenhuma outra pendência relevante.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 8 · Total: 8

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C | 🟡 | Linha de `CheckItemAction` base citada errada | ✅ Resolvido |
| PA-01-02 | A | 🟡 | Patch não guarda contra `args.Item == null` | ✅ Resolvido |
| PA-01-03 | C | 🟡 | Citação de `FikaClient.cs` mistura linha do `original` com arquivo `modded` | ✅ Resolvido |
| PA-01-04 | C | 🟢 | `GClass3113.cs` — linha de `GetOwner` levemente errada | ✅ Resolvido |
| PA-01-05 | C | 🟢 | `BaseInventoryController.cs` — range de `CustomAmmoUnloader` desatualizado | ✅ Resolvido |
| PA-01-06 | C | 🟢 | `ObservedInventoryController.cs` — range de `CheckItemAction` desatualizado | ✅ Resolvido |
| PA-01-07 | C | 🟢 | `ObservedInventoryController.cs` — range do bloco `CompoundItem` desatualizado | ✅ Resolvido |
| PA-01-08 | B | 🟢 | Doc `spt4-items-inventory-hideout.md` listado como lido sem justificar não-aplicação | ✅ Resolvido |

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

### PA-01-01 · C — Erro de Lógica · 🟡 Importante · ✅ Resolvido em 2026-10-11

**Linha de `TraderControllerClass.CheckItemAction` citada errada**

**Problema:** §1.1 cita `TraderControllerClass.cs:1163` como a linha onde `CheckItemAction` "é levantado". Reconferido nesta review: a declaração real do método (`public virtual GStruct155 CheckItemAction(Item item, ItemAddress location)`) está em **`TraderControllerClass.cs:1098`**. A linha 1163 cai no meio do corpo do método, dentro do bloco que trata `GEventArgs17`/`inOutHandsProcess` — código real, mas não é o que a frase afirma estar ali.

**Por que importa:** quem for implementar ou revisar o patch e clicar no link vai cair no meio de um bloco de checagem específico, não na assinatura do método — confunde a leitura de onde o método realmente começa, mesmo o resto da análise (o que o método faz) estando correto.

**Sugestão:** trocar a citação em §1.1 (parágrafo 1) de `TraderControllerClass.cs:1163` para `TraderControllerClass.cs:1098`, em ambos os lugares (texto e link `#L1163` → `#L1098`).

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada conforme proposto — citação corrigida pra `TraderControllerClass.cs:1098` (texto e link) na spec técnica §1.1.

### PA-01-02 · A — Gap de Especificação · 🟡 Importante · ✅ Resolvido em 2026-10-11

**Patch não guarda contra `args.Item == null` ao deduplicar**

**Problema:** o stub §5 testa duplicata com `__instance.List_0.Any(e => e.GetType() == args.GetType() && e.Item == args.Item)`. Se `args.Item` for `null` (não impossível — vários pontos do próprio `CheckItemAction`, inclusive o override em `ObservedInventoryController.cs`, tratam `item`/`.Item` com null-conditional, sugerindo que o motor considera esse caso real), e já existir **qualquer outra entrada pendente do mesmo tipo com `Item` também nulo** (um evento completamente diferente, sem relação nenhuma com o bug deste item), a comparação `null == null` dá `true` e o patch suprime um `Begin` que **não é duplicata nenhuma** — um evento legítimo e distinto seria descartado silenciosamente.

**Por que importa:** underminaria a própria proteção que `CheckItemAction` oferece (bloquear colisões genuínas), introduzindo um novo bug sutil (itens que deveriam ficar bloqueados por colisão real passando a ficar livres), possivelmente pior que o que está sendo corrigido.

**Sugestão:** na condição de duplicata, exigir explicitamente `args.Item != null` antes de considerar deduplicar — ou seja, `args.Item != null && __instance.List_0.Any(e => e.GetType() == args.GetType() && e.Item == args.Item)`. Quando `args.Item` for `null`, o Prefix deve sempre retornar `true` (comportamento nativo, sem deduplicar) — mais seguro assumir que esse caso é raro/anômalo do que arriscar suprimir algo legítimo.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada conforme proposto — `var duplicate = args.Item != null && __instance.List_0.Any(...)` no stub §5 da spec técnica, com comentário `// ref: PA-01-02` explicando o porquê.

### PA-01-03 · C — Erro de Lógica · 🟡 Importante · ✅ Resolvido em 2026-10-11

**Citação de `FikaClient.cs` mistura o range do `original` com o arquivo `modded`**

**Problema:** §1.1 (parágrafo final) cita `[FikaClient.cs:646-685]` como texto do link, mas o `href` aponta pra `#L675` dentro de `mods/FIKA/modded/...FikaClient.cs` — o range `646-685` é o do arquivo **`original`** (confirmado nesta review: em `modded`, `HandleInventoryPacket` começa na linha **675**, não 646 — o arquivo cresceu por causa do patch de `TryReadAllPackets`, não relacionado a este item). O texto e o link citam dois arquivos diferentes ao mesmo tempo. A seção §6 (Fluxo de dados) já usa a linha certa isoladamente (`FikaClient.cs:675`), mas sem range — inconsistente com §1.1.

**Por que importa:** alguém abrindo o link em §1.1 esperando ver a linha 646 (onde o método começa no `original`) vai ver outra coisa no `modded` (linha 646 ali é uma parte completamente diferente do arquivo).

**Sugestão:** em §1.1, trocar `[FikaClient.cs:646-685]` por `[FikaClient.cs:675-713]` (range real do método em `modded`, reconfirmado nesta review: `HandleInventoryPacket` vai de `private void HandleInventoryPacket(...)` na linha 675 até o fechamento do método pouco antes de `private void HandleResult`, linha 713), mantendo o `href` em `#L675`.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada conforme proposto — citação corrigida pra `FikaClient.cs:675-713` em §1.1 da spec técnica.

### PA-01-04 · C — Erro de Lógica · 🟢 Menor · ✅ Resolvido em 2026-10-11

**`GClass3113.cs` — linha de `GetOwner` levemente errada**

**Problema:** §1.1 cita `GClass3113.cs:30-42` (href `#L30`) para o método `GetOwner`. Reconferido: a declaração real é `GClass3113.cs:29` (`public static IItemOwner GetOwner(this ItemAddress container)`).

**Por que importa:** diferença de uma linha — não muda o entendimento, mas o link não cai exatamente na declaração.

**Sugestão:** trocar `GClass3113.cs:30-42` → `GClass3113.cs:29-42`, `href` `#L30` → `#L29`.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada conforme proposto.

### PA-01-05 · C — Erro de Lógica · 🟢 Menor · ✅ Resolvido em 2026-10-11

**`BaseInventoryController.cs` — range de `CustomAmmoUnloader` desatualizado**

**Problema:** §1.1 e §6 citam `BaseInventoryController.cs:333-555` para a classe `CustomAmmoUnloader`. Reconferido nesta review (o arquivo foi editado nesta mesma sessão, depois da leitura original que gerou essa citação): a classe hoje vai de `334` (`private sealed class CustomAmmoUnloader : Interface19`) até `572` (fechamento), um range maior do que o citado.

**Por que importa:** drift pequeno vindo da própria instrumentação de diagnóstico adicionada nesta sessão — não muda a análise, mas a citação não bate mais com o arquivo real.

**Sugestão:** trocar `BaseInventoryController.cs:333-555` → `BaseInventoryController.cs:334-572` nas duas ocorrências (§1.1 e §6).

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada conforme proposto, nas duas ocorrências (§1.1 e §6).

### PA-01-06 · C — Erro de Lógica · 🟢 Menor · ✅ Resolvido em 2026-10-11

**`ObservedInventoryController.cs` — range de `CheckItemAction` desatualizado**

**Problema:** §1.1 cita `ObservedInventoryController.cs:70-213` para o método `CheckItemAction`. Reconferido: o método hoje vai de `70` até `228` (mesma causa do PA-01-05 — arquivo editado nesta sessão depois da citação original ter sido escrita).

**Por que importa:** mesmo caso do PA-01-05 — drift de citação, não de análise.

**Sugestão:** trocar `ObservedInventoryController.cs:70-213` → `ObservedInventoryController.cs:70-228`.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada conforme proposto.

### PA-01-07 · C — Erro de Lógica · 🟢 Menor · ✅ Resolvido em 2026-10-11

**`ObservedInventoryController.cs` — range do bloco `CompoundItem` desatualizado**

**Problema:** §1.1 cita `ObservedInventoryController.cs:85-120` para o bloco que trata itens compostos dentro de `CheckItemAction`. Reconferido: o bloco (incluindo o log de diagnóstico adicionado nesta sessão) vai até aproximadamente a linha `124`, não `120`.

**Por que importa:** mesmo caso dos dois pontos anteriores — drift pequeno de citação.

**Sugestão:** trocar `ObservedInventoryController.cs:85-120` → `ObservedInventoryController.cs:85-124`.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada conforme proposto.

### PA-01-08 · B — Edge Case · 🟢 Menor · ✅ Resolvido em 2026-10-11

**Doc `spt4-items-inventory-hideout.md` listado como lido sem justificar não-aplicação**

**Problema:** o cabeçalho da spec técnica lista `spt4-items-inventory-hideout.md` como doc lido (gatilho "item/inventário/container" disparado), mas o conteúdo desse doc (estrutura **server-side** do inventário: `Item.cs` do SPT server, `parentId`/`slotId`, grades) não é referenciado nem aplicado em nenhum lugar do resto da spec — porque a causa raiz e o fix deste item são inteiramente **client-side** (Assembly do EFT, `TraderControllerClass`), sem nenhuma relação com o modelo de dados do servidor SPT.

**Por que importa:** não é um erro de fato (a spec não contradiz o doc, nem precisa dele), mas a regra do processo é "doc com gatilho disparado e ignorado = achado" — sem uma linha explicando o porquê, fica ambíguo se foi lido e descartado conscientemente ou só listado por hábito.

**Sugestão:** adicionar uma frase curta no cabeçalho junto da citação do doc, algo como: "conteúdo é sobre o modelo de dados do servidor SPT (`parentId`/`slotId`/grades) — não se aplica aqui, já que a causa raiz e o fix são 100% client-side (bookkeeping nativo do Assembly do EFT), sem nenhum envolvimento do modelo de item do servidor."

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada conforme proposto — frase de justificativa adicionada direto na linha "Docs técnicos lidos" do cabeçalho da spec técnica.

## Histórico

| Data | Evento |
|---|---|
| 2026-10-11 | Review `/review-technical-spec` 01 criada — 0 bloqueadores, 3 importantes (2 citações de linha erradas que mudam de método/arquivo, 1 gap real de null-safety), 5 menores (drift de citação de linha por edição própria nesta sessão, 1 doc sem justificativa de não-aplicação) |
| 2026-10-11 | Todos os 8 achados aceitos e aplicados na spec técnica. 0 bloqueadores pendentes — pronto para `/code-mod` |
