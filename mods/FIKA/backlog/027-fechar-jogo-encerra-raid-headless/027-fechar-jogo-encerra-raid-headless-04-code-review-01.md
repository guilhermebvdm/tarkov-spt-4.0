# 027 — Headless encerra raid na hora ao fechar o jogo sem extrair · Code Review 01

**Mod:** FIKA
**Target / Fork:** `mods/FIKA/modded-V4/`
**Spec funcional:** [027-fechar-jogo-encerra-raid-headless-01-spec.md](027-fechar-jogo-encerra-raid-headless-01-spec.md)
**Spec técnica:** [027-fechar-jogo-encerra-raid-headless-02-spec-tech.md](027-fechar-jogo-encerra-raid-headless-02-spec-tech.md)
**Asbuild:** [027-fechar-jogo-encerra-raid-headless-05-asbuild.md](027-fechar-jogo-encerra-raid-headless-05-asbuild.md)
**Data:** 2026-10-15

> **Memória consultada:** topo de `mods/FIKA/memory/sessions.md` (snapshot Sessão 17, 2026-10-14) + grep por "027" — sem entradas prévias sobre este item. Nenhuma pendência 🔴 afeta esta rodada.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 0 · Total: 0

Nenhum achado. Código implementado em [`FikaServer.cs:1017-1053`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L1017-L1053) confere, cláusula por cláusula, com o stub final da spec técnica (já corrigido pós-review PA-01-01/02/03) — nenhum desvio entre o planejado e o implementado.

## Análise Crítica

1. **Condição implementada corretamente.** `var everyoneExtracted = _coopHandler != null && _coopHandler.ExtractedPlayers.Count > 0 && _coopHandler.HumanPlayers.Count == 0;` seguido de `if (!everyoneExtracted) { WaitBeforeStopping } else { DisconnectHeadless }` — bate exatamente com a direção segura decidida na spec (qualquer ambiguidade concede a janela de espera; só pula quando há prova positiva de extração real completa).
2. **Reconferido o side-effect que a correção depende de** (`ClientExtract.Execute`, [`ClientExtract.cs:38-48`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientExtract.cs#L38-L48)): remove de `HumanPlayers`/`Players` e adiciona em `ExtractedPlayers` **antes** de qualquer desconexão real, e só age se o `NetId` realmente existir em `Players` (`TryGetValue`) — nenhum caminho cria uma entrada "fantasma" em `ExtractedPlayers` sem o jogador ter de fato existido como `HumanPlayer`.
3. **`PA-01-01` (queda durante o carregamento) genuinamente corrigido**, não só documentado: se o jogador cai antes de ser registrado em `Players`, `ClientExtract.Execute` nunca roda pra ele (não há `NetId` pra achar), então `ExtractedPlayers.Count` permanece `0` e `everyoneExtracted` é `false` — a janela de espera é concedida corretamente nesse cenário.
4. **Check de notificação em `:994` confirmado intocado** — continua usando `disconnectInfo.Reason` pro seu propósito original (decidir se mostra o alerta "Peer disconnected"), sem relação com a decisão da janela de espera. Escopo da mudança bate exatamente com o que a spec técnica delimitou em §2.
5. **`WaitBeforeStopping`/`DisconnectHeadless` inalterados** ([`:1059-1086`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L1059-L1086), linhas deslocadas pelo comentário novo, mas conteúdo idêntico) — confirmado por leitura direta, nenhum dos dois métodos foi tocado, consistente com o que a spec técnica previa.
6. **Sem efeitos colaterais novos:** a mudança só **lê** `_coopHandler.ExtractedPlayers`/`HumanPlayers` — nenhuma escrita nova, nenhum estado estático novo, nenhuma alocação por chamada além do já existente. Reentra no mesmo padrão de callback único por desconexão (sem recursão, sem reentry).
7. **Build e resync confirmados** (ver `05-asbuild.md`): `Fika.Core` v2.5.2 (0 erros) e `Fika.Headless` recompilado (0 erros) após resincronizar as 6 pastas de `References/`.
8. **Comentário inline extenso (`:1021-1041`), mas justificado:** documenta duas correções reais de review (PA-01-01/02) cujo raciocínio não é óbvio por leitura superficial do código — não é verbosidade gratuita, é exatamente o tipo de "porquê" que `csharp-mod-best-practices` pede pra decisões não-óbvias.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-15 | Code review 01 criada via `/code-review` — 0 achados |
