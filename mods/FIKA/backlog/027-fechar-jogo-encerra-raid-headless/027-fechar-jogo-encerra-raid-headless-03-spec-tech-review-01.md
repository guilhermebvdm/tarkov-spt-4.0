# 027 — Headless encerra raid na hora ao fechar o jogo sem extrair · Review Técnica 01

**Mod:** FIKA
**Spec técnica revisada:** [027-fechar-jogo-encerra-raid-headless-02-spec-tech.md](027-fechar-jogo-encerra-raid-headless-02-spec-tech.md)
**Data:** 2026-10-15

> **Memória consultada:** topo de `mods/FIKA/memory/sessions.md` (snapshot Sessão 17, 2026-10-14) + grep por "027" — sem entradas prévias sobre este item. Nenhuma pendência 🔴 afeta esta revisão.

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM`. Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 3 · Total: 3

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | A — Gap | 🟡 Importante | Desconexão antes do jogador entrar em `HumanPlayers` (loading) pula a janela indevidamente | ✅ Resolvido em 2026-10-15 |
| PA-01-02 | A — Gap | 🟡 Importante | §7 sobrestima a folga de tempo da corrida pacote×desconexão no caminho `AutoExtract`/Transit | ✅ Resolvido em 2026-10-15 |
| PA-01-03 | B — Edge case | 🟢 Menor | Checklist §8 não testa "jogador diferente entra durante a janela de espera" | ✅ Resolvido em 2026-10-15 |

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

### PA-01-01 · A — Gap · 🟡 Importante · ✅ Resolvido em 2026-10-15

**Desconexão durante o carregamento (antes de entrar em `HumanPlayers`) pula a janela indevidamente**

**Problema:** O critério escolhido em §1/§5 (`someoneHasNotExtractedYet = _coopHandler == null || _coopHandler.HumanPlayers.Count > 0`) assume que "`HumanPlayers.Count == 0`" só acontece quando todo mundo já extraiu de verdade. Mas isso também é verdade **antes** de qualquer jogador ter sido adicionado a `HumanPlayers` — o que acontece só depois do `FikaPlayer` terminar de spawnar no mundo (confirmado pelo padrão já documentado no item 016 desta mesma memória do mod: existe uma janela assíncrona entre a conexão e o registro em `CoopHandler.Players`/`HumanPlayers`). Se o único jogador de um Headless cair (crash, queda de rede, fechar o jogo) **durante essa janela de carregamento**, antes de ter sido adicionado a `HumanPlayers`, o campo já está vazio por um motivo que não tem nada a ver com extração — e o código, como está, trataria isso como "`someoneHasNotExtractedYet == false`" e chamaria `DisconnectHeadless()` na hora, exatamente o bug que este item existe pra corrigir, só que num ponto mais cedo do ciclo de vida.

**Por que importa:** Esse é precisamente o tipo de cenário que a spec funcional pede pra cobrir ("Fika/multiplayer: a janela de espera se aplica sempre que o Headless fica sem nenhum jogador humano conectado") — uma queda durante o carregamento inicial é um caso real (rede instável bem no início da conexão) e ficaria sem a proteção que o resto do item concede.

**Sugestão:** Trocar a condição pra exigir também que pelo menos uma extração real tenha acontecido: `var someoneHasNotExtractedYet = _coopHandler == null || _coopHandler.ExtractedPlayers.Count == 0 || _coopHandler.HumanPlayers.Count > 0;` (ou, de forma equivalente e um pouco mais legível: `var everyoneExtracted = _coopHandler != null && _coopHandler.ExtractedPlayers.Count > 0 && _coopHandler.HumanPlayers.Count == 0; if (!everyoneExtracted) { ...WaitBeforeStopping... }`). Isso cobre os três casos corretamente: (a) alguém ainda em `HumanPlayers` → espera; (b) ninguém jamais chegou a extrair (`ExtractedPlayers` vazio, incluindo o caso de cair durante o carregamento) → espera; (c) `HumanPlayers` vazio E pelo menos uma extração real já ocorreu → encerra na hora. Atualizar o stub §5 e o fluxo de dados §6 de acordo.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Sugestão aplicada conforme proposto. Condição trocada de `_coopHandler == null || _coopHandler.HumanPlayers.Count > 0` pra `!(coopHandler != null && ExtractedPlayers.Count > 0 && HumanPlayers.Count == 0)` (ver `02-spec-tech.md` §1, §5 e §6, variável renomeada pra `everyoneExtracted`). Checklist §8 ganhou teste dedicado pra esse cenário.

---

### PA-01-02 · A — Gap · 🟡 Importante · ✅ Resolvido em 2026-10-15

**§7 sobrestima a folga de tempo da corrida pacote×desconexão no caminho `AutoExtract`/Transit**

**Problema:** §7 ("Riscos e dependências") afirma que "a folga de 2s+2s do fade de tela... deve ser suficiente" pra garantir que o pacote `ClientExtract` chegue no servidor antes da desconexão real. Isso é verdade só quando `FikaPlugin.Instance.Settings.AutoExtract.Value` é `false` e não é um Transit — nesse caso, `coopGame.Stop(...)` só é chamado depois (fora do método onde a spec olhou). Mas `ClientGameController.cs:489-492` mostra que, quando `AutoExtract.Value == true` **ou** `FikaBackendUtils.IsTransit`, `coopGame.Stop(...)` é chamado **na mesma execução do método**, imediatamente após o envio do pacote (`:454-456`) — sem esperar o fade de tela (`:467`) terminar. A folga real nesse caminho é a duração de uma chamada de método, não 2s+2s.

**Por que importa:** Não muda a conclusão de segurança do design (pior caso continua sendo "espera 5min à toa", nunca "quebra algo"), mas a spec dá uma garantia de timing que não é real pra uma configuração padrão real do mod (`AutoExtract` é uma opção legítima do F12, não um caso exótico) — se alguém ler só §7 pra decidir que o teste de corrida é dispensável, vai testar só o caminho com folga grande e nunca validar o caminho mais apertado.

**Sugestão:** Reescrever a frase final de §7 (primeiro bullet) pra: "a folga real depende da configuração `AutoExtract`/Transit: no caminho sem `AutoExtract` e sem Transit, há ~4s de fade antes da desconexão real (`ClientGameController.cs:467`); no caminho com `AutoExtract.Value == true` ou `IsTransit` (`:489-492`), `coopGame.Stop(...)` roda imediatamente após o envio do pacote, então a folga é só a ordem de entrega dentro do mesmo canal confiável, não um buffer de tempo. Ambos os casos devem ser testados (ver checklist §8)." Adicionar ao checklist §8 um teste explícito com `AutoExtract` habilitado.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Sugestão aplicada conforme proposto. §7 reescrito distinguindo os dois caminhos de timing (com/sem `AutoExtract`/Transit); checklist §8 ganhou teste dedicado com `AutoExtract` habilitado.

---

### PA-01-03 · B — Edge case · 🟢 Menor · ✅ Resolvido em 2026-10-15

**Checklist §8 não testa "jogador diferente entra durante a janela de espera"**

**Problema:** A spec funcional lista explicitamente o corner case "durante a janela de espera, um jogador **diferente** (não o mesmo que saiu) entra na raid — a raid deve continuar normalmente". O checklist §8 da spec técnica não tem nenhum teste dedicado a esse cenário (só testa reconexão do mesmo fluxo multiplayer, não a entrada de um terceiro jogador novo durante a espera).

**Por que importa:** Qualidade/cobertura de teste — o mecanismo em si não precisa de código extra pra esse caso (nada no fix impede uma nova conexão normal), mas vale confirmar explicitamente, já que é um corner case nomeado na spec funcional.

**Sugestão:** Adicionar ao checklist §8: "Teste manual dedicado (corner case): fechar o jogo sem extrair sozinho num Headless; durante a janela de espera, um jogador **diferente** (perfil distinto) conecta — confirmar que a conexão é aceita normalmente e a raid continua."

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Sugestão aplicada conforme proposto. Adicionado ao checklist §8.
