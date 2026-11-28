# 031 — Grupo fechado e facção mista · Code Review 01

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [031-grupo-fechado-faccao-mista-01-spec.md](031-grupo-fechado-faccao-mista-01-spec.md)
**Spec técnica:** [031-grupo-fechado-faccao-mista-02-spec-tech.md](031-grupo-fechado-faccao-mista-02-spec-tech.md)
**Asbuild:** [031-grupo-fechado-faccao-mista-05-asbuild.md](031-grupo-fechado-faccao-mista-05-asbuild.md)
**Data:** 2026-11-10

> Análise crítica do código implementado por `/code-mod`. Cada achado recebe um ID `CR-01-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 1 · Total: 1

Contexto: memória do mod sem snapshot recente, nenhuma pendência 🔴. Docs: `spt-antipatterns.md` (AP-03: alvos não virtuais; AP-07: sem reentrada, as flags `[ThreadStatic]` são zeradas no começo do Prefix e no Finalizer) e a skill de memory-leak (tickets e vigias limpos em `StopSpawnLoops`).

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-01-01 | C — Gap vs. spec | 🟡 Médio | A troca de líder não vale para chefe + guardas, mas a spec funcional diz "todos os grupos do mod" | ✅ Aplicado |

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

### CR-01-01 · C — Gap vs. spec · 🟡 Médio · ✅ Aplicado em 2026-11-10

**A troca de líder não vale para chefe + guardas, mas a spec funcional diz "todos os grupos do mod"**

**Local:** `DynamicSpawnManager.cs`, `WatchChief` (chamado só em `EndForming`, que não existe para a unidade chefe + guardas) e `SpawnGuardsForBoss`

**Problema:** a spec funcional do 031 (após a PA-01-03 b) diz que a troca de líder do mod "vale para todos os grupos do mod". A spec do 029 diz que "guarda nunca é promovido pelo mod". O código seguiu o 029: quando um chefe não nativo morre, os guardas ficam sem chefe. É o mesmo que o jogo faz: ele só promove seguidor do mesmo papel do chefe (`BossGroup.cs:20-26`), e guarda nunca tem o papel do boss.

**Por que importa:** as duas specs se contradizem. Quem ler a do 031 espera um guarda promovido.

**Sugestão:** manter o código (guardas não são promovidos, como no jogo e no 029) e corrigir o texto da spec funcional do 031: "vale para todos os esquadrões do mod (PMC, Scav, Raider, Rogue, Bloodhound); na unidade chefe + guardas, os guardas não são promovidos (item 029)". A alternativa (promover um guarda) muda a regra do 029 e exige decisão sua.

**Decisão:**
- `[ ]` Pendente
- `[ ]` Aceitar sugestão
- `[x]` Aceitar com modificação: regra do usuário — chefe morto → um guarda vira líder; se esse guarda morrer, outro guarda vira líder.
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Aceito com modificação (regra do usuário): em vez de só corrigir o texto, a troca de líder passa a valer também para a unidade chefe + guardas. Quando o chefe morre, um guarda vira líder; se esse guarda morrer, outro guarda vira líder. Usa a mesma `ChiefSuccession` dos esquadrões (2 s, checa antes, nunca rebaixa). Os guardas de um chefe são compatíveis entre si no jogo (`BotSettingsRepoClass.cs:286-380`), e um guarda promovido recebe lógica de chefe (`BotBoss.cs:204-275`).
**Aplicação:** `DynamicSpawnManager.cs`: no fim de `SpawnGuardsForBoss`, `WatchChief(unitTicket, boss)` com o chefe vivo, ou `ChiefSuccession` imediata se o chefe morreu enquanto os guardas nasciam; `LinkGuardNextFrame` liga o guarda ao chefe atual (o original ou o guarda promovido). Specs funcionais do 031 e do 029 atualizadas.

---

## Verificado sem achado

- **Grupo fechado:**
  - Todo grupo do mod recebe ticket: bot sozinho, esquadrão (misto ou não) e chefe com guardas, cujos guardas entram no ticket do chefe.
  - O primeiro bot a nascer cria o grupo pelo próprio fluxo do jogo, com a busca vetada só durante a chamada, e o mod o trava.
  - Os demais entram pelo ticket, mesmo com o grupo travado, porque "tem bot vivo" vem de `ticket.Bots`: o líder ainda não ativado conta (PA-01-01).
  - Bots do jogo não encontram grupos travados (`BotZoneGroupsDictionary.cs:66`).
- **Scav sem órfão (PA-01-02):** o Postfix só devolve o anterior quando o registro atual é exatamente o grupo novo, depois registra o novo com `AddNoKey`. Para boss/follower nada muda.
- **Flags `[ThreadStatic]`:** zeradas no início de cada Prefix, no `catch` e no Finalizer, então uma exceção do jogo não deixa o veto ligado.
- **Grupo misto:**
  - Os perfis de BEAR e USEC compartilham o mesmo `BotSpawnParams`/`ShallBeGroupParams` ("primeiro criado é o chefe" vale para o grupo).
  - Cada membro usa o `_profileData` da sua facção.
  - O membro de outra facção é retirado da lista de inimigos do grupo no `OnBotCreated` e de novo no fim da formação. O SAIN lê essa lista e ignora membros do grupo.
- **Distribuição:** o saco usa os totais `bearSlots`/`usecSlots` da onda (inalterados). Líder com peso pelos restantes, tamanho e zona pelos ajustes da facção do líder, demais membros sorteados livremente (decisões A1/B1). A reposição (026) e a zona alternativa (030) usam o mesmo caminho.
- **Troca de líder:**
  - Só age depois de 2 s se nenhum bot vivo do ticket for chefe.
  - Solta as referências ao chefe morto antes do `SetBoss`.
  - Roda o detector de dois chefes depois.
  - Nunca rebaixa ninguém.
  - As assinaturas de `OnBossDead` são desfeitas no fim da raid (o jogo também zera o evento no `Dispose`, `BotBoss.cs:331`).
- **Painel:**
  - A chave global é lida, gravada e marca o painel como alterado.
  - Entra na conferência pós-gravação (`VERIFIED_GLOBAL_FIELDS`).
  - JS validado.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-10 | Code review 01 criada via `/code-review` |
| 2026-11-10 | Aplicação de 1 achado via `/apply-code-review` — CR-01-01 aceito com modificação (guardas viram líder em sequência) |
