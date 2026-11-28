# 002 — diagnostico-maos-vazias-carregador · Review Técnica 01

**Mod:** LoadAmmoAnim (escopo cruzado: SPT-ContinuousLoadAmmo)
**Spec técnica revisada:** [002-diagnostico-maos-vazias-carregador-02-spec-tech.md](002-diagnostico-maos-vazias-carregador-02-spec-tech.md)
**Data:** 2026-10-24

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.
>
> **Contexto da review:** memória LoadAmmoAnim (v1.8.14) e ContinuousLoadAmmo (v1.1.15) sem pendências; `spt-antipatterns.md` relido (AP-01…AP-11 confrontados com a §9); skills `spt-mod-best-practices` e `csharp-mod-best-practices` aplicadas pelos checklists; todas as linhas do Assembly citadas na §2 foram reabertas no dump. Grafo MCP indisponível (conexão fechada) — sem consulta de overrides, mas nenhum alvo virtual novo é patcheado.
>
> **Nota de processo:** a pessoa que pediu o item delegou o ciclo inteiro ao agente ("siga o ritual do repo"), então as decisões abaixo foram marcadas pelo próprio agente. Cada uma é reversível e está sinalizada na resposta final para contestação.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 8 · Total: 8

(Origem: 0 🔴 · 3 🟡 · 5 🟢 — todos resolvidos na própria spec técnica em 2026-10-24.)

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Erro | 🟢 | Quatro linhas do Assembly citadas com deslocamento | ✅ Resolvido |
| PA-01-02 | A — Gap | 🟡 | Caminhos do CLA que terminam **sem** devolver a arma não são instrumentados | ✅ Resolvido |
| PA-01-03 | A — Gap | 🟡 | Stubs 5.4/5.5 têm pseudocódigo (`...`) — regra "stubs compilam" | ✅ Resolvido |
| PA-01-04 | B — Edge | 🟡 | Hipótese de corrida em `LoadingCount` (continuação em thread de pool) ausente da §7 | ✅ Resolvido |
| PA-01-05 | B — Edge | 🟢 | Linhas `delegado` em carga encadeada podem ser lidas como "fim" | ✅ Resolvido |
| PA-01-06 | A — Gap | 🟢 | §7 não declara compatibilidade de API pública (CLA/LAA) | ✅ Resolvido |
| PA-01-07 | A — Gap | 🟢 | Desvios em relação ao texto do pedido não estão listados | ✅ Resolvido |
| PA-01-08 | B — Edge | 🟢 | `MÃO VAZIA` falso positivo se o jogador morrer na janela de 1,5 s | ✅ Resolvido |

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

### PA-01-01 · C — Erro · 🟢 Menor — ✅ Resolvido em 2026-10-24

**Quatro linhas do Assembly citadas com deslocamento**

**Problema:** reaberto `Player.cs`: `TrySaveLastItemInHands` está em **L31695-L31702** (spec: L31691-L31698); `SetFirstAvailableItem` em **L31818** (spec: L31820); `TryProceed` em **L32003** (spec §6: L32005); `SetItemInHands` ocupa **L31910-L31919** (spec ancora em L31912, a linha do `if`).

**Por que importa:** a spec é a fonte de rastreabilidade do `// ref:` no código; linhas erradas viram links quebrados na review de código.

**Sugestão:** corrigir os quatro números na §2 e no diagrama da §6 (ranges acima).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** números corrigidos na §2 e §6 da spec técnica.

---

### PA-01-02 · A — Gap · 🟡 Importante — ✅ Resolvido em 2026-10-24

**Caminhos do CLA que terminam sem devolver a arma não são instrumentados**

**Problema:** a spec só instrumenta onde o CLA **chama** `TrySetLastEquippedWeapon` (ou delega ao LAA). Mas o bug é "ninguém devolveu a arma", e há saídas silenciosas: (1) `StopLoading()` cancela `_stateCoroutine` (`LoadAmmoController.cs:329-333`) — a rotina que restauraria a arma — e só restaura se `!IsInventoryOpened` (`:341`); com o inventário aberto nada restaura e a rotina morreu; (2) `HandsIsEmpty` é `HandsController is EmptyHandsController` (`Player.cs:25040`), logo é **falso quando `HandsController == null`** — tanto em `:341` quanto em `:555` o CLA então não faz nada. Nesses dois casos o diagnóstico atual não emite uma linha sequer, exatamente quando o usuário reporta o problema.

**Por que importa:** o log ficaria vazio no cenário que se quer explicar; o usuário concluiria "diagnóstico não pegou".

**Sugestão:** adicionar `DiagSemDevolucao(acao, tipo, mag)` nos dois pontos (ramo `else` de `StopLoadingInternal` e da rotina de fim): se `HandsController == null` ou `HandsIsEmpty`, emitir snapshot com `evento=sem-devolucao:maos-null|inventario-aberto` + "depois" de 1,5 s; se as mãos seguram algo, ficar em silêncio.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** §1 (tabela de pontos), §5.5 e checklist atualizados; `DiagSemDevolucao` especificado.

---

### PA-01-03 · A — Gap · 🟡 Importante — ✅ Resolvido em 2026-10-24

**Stubs 5.4/5.5 têm pseudocódigo (`...`)**

**Problema:** `/create-technical-spec` exige stubs compiláveis, sem pseudocódigo. A §5.5 usa `...`, `break-before-invoke` e "mesma estrutura do 5.1"; a §5.4 omite as assinaturas de `Begin/ReequipCallback/ScheduleAfter` do CLA.

**Por que importa:** o `/code-mod` teria que inventar assinatura; risco de divergência entre as duas cópias do helper (o formato do log deve ser idêntico).

**Sugestão:** reescrever §5.4 com as assinaturas e corpos que diferem de 5.1 e §5.5 como código concreto (campos, `LoadingStart`, `StopLoadingInternal`, `LoadingEnd`, rotina, helpers `DiagDevolve/DiagDelegado/DiagSemDevolucao/DiagEstado`).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** §5.4 e §5.5 reescritas com código concreto.

---

### PA-01-04 · B — Edge · 🟡 Importante — ✅ Resolvido em 2026-10-24

**Hipótese de corrida em `LoadingCount` ausente da §7**

**Problema:** `LoadAmmoAnimDetectPatch.Postfix` (`LoadAmmoAnimDriver.cs:726`) usa `__result?.ContinueWith(_ => OnLoadingEnded(player))` sem scheduler: a continuação roda onde a Task completar (potencialmente thread de pool), e `OnLoadingEnded` faz `--s.LoadingCount` não atômico (`:141-146`) enquanto o `++` do `OnLoadingStarted` roda na main thread (`:132`). Uma corrida deixaria `LoadingCount > 0` para sempre → `IsLoading` verdadeiro → `ClaSetEmptyHandsPatch` engole todo `SetEmptyHands` futuro e o `AnimLoop` nunca vê `!IsLoading`. É exatamente a "sessão presa" do pedido.

**Por que importa:** é uma causa candidata concreta; sem registrá-la a leitura do log não saberia que `laa.carga>0` depois do fim aponta para ela.

**Sugestão:** acrescentar como hipótese 6 da §7 (sem mudar código): `laa.carga` já está nas linhas; `laa.carga>=1` no snapshot "depois" com `proc=None` e fila vazia = contagem presa.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** hipótese 6 adicionada à §7.

---

### PA-01-05 · B — Edge · 🟢 Menor — ✅ Resolvido em 2026-10-24

**Linhas `delegado` em carga encadeada podem ser lidas como "fim"**

**Problema:** no CLA, se o próximo `LoadingStart` ocorre depois dos 0,8 s da rotina de fim, a rotina emite `delegado` para o carregador anterior mesmo com a cadeia continuando (o `StopCoroutine` só pega o intervalo dentro dos 0,8 s). A spec funcional pede que a troca intermediária não gere snapshot de "fim".

**Por que importa:** ruído/confusão na leitura; não afeta o jogo.

**Sugestão:** documentar na §7 que `delegado` marca "o CLA terminou a operação e deixou a devolução com o LAA" (não "a cadeia acabou"), e que linhas `delegado` seguidas de `LoadingStart` no log são cadeia, não fim. Sem código.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** nota adicionada à §7.

---

### PA-01-06 · A — Gap · 🟢 Menor — ✅ Resolvido em 2026-10-24

**§7 não declara compatibilidade de API pública**

**Problema:** `LoadAmmoController.StopLoading()` é `public` num mod upstream (CLA) e a memória do usuário registra que compatibilidade vale para qualquer consumidor externo futuro. A spec o preserva (`StopLoading() => StopLoadingInternal(...)`) mas não diz.

**Por que importa:** guarda explícita contra um "refactor" no `/code-mod` que adicione parâmetro à assinatura pública.

**Sugestão:** declarar na §7: nenhuma assinatura pública/`protected` muda em nenhum dos dois mods; `PlayPutawayThenRestore` é `internal` (param opcional novo).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** declaração adicionada à §7.

---

### PA-01-07 · A — Gap · 🟢 Menor — ✅ Resolvido em 2026-10-24

**Desvios em relação ao texto do pedido não estão listados**

**Problema:** o pedido diz "Item (ShortName/Id)" e "`_leftHandController.InAction` via reflection com fallback". A spec usa `Template._name` + `Id` (porque `Item.ShortName` é chave de localização — `Item.cs:394`) e a propriedade pública `LeftHandController` (`Player.cs:24894`), sem reflection. Também acrescenta campos (`origem`, `#N`, `tipo`, `evento`) e o caso `delegado`/`sem-devolucao`.

**Por que importa:** quem pediu precisa saber o que mudou em relação ao que escreveu.

**Sugestão:** bloco "Desvios do pedido" na §1 e repetir na resposta final.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** bloco adicionado à §1.

---

### PA-01-08 · B — Edge · 🟢 Menor — ✅ Resolvido em 2026-10-24

**`MÃO VAZIA` falso positivo se o jogador morrer na janela de 1,5 s**

**Problema:** `AfterRoutine` só aborta se o `Player` foi destruído (`player == null`). Um jogador morto continua existindo, com mãos vazias; a linha `MÃO VAZIA` apareceria e seria lida como o bug.

**Por que importa:** falso positivo no log que se quer usar como prova.

**Sugestão:** suprimir a linha `MÃO VAZIA` (mantendo o snapshot) se `player.HealthController` for nulo ou `!IsAlive`; o snapshot ganha `vivo=<bool>`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** `AfterRoutine` e snapshot atualizados (§5.1).
