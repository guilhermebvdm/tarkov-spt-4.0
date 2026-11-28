# 002 — Bots atiram sem linha de visão e ficam travados como inimigos indefinidamente · Review Técnica 02

**Mod:** SAIN
**Spec técnica revisada:** [002-bots-atiram-sem-linha-visao-02-spec-tech.md](002-bots-atiram-sem-linha-visao-02-spec-tech.md)
**Data:** 2026-09-25

> Escopo desta review: **§10 (Adendo)** — reação pessoal/de esquadrão a tiro sem confirmação visual. §1-9 já foram revisadas na Review 01 (0 bloqueadores) e não são reavaliadas aqui.
> Memória consultada: snapshot de 2026-09-07 (Sessão 2) · pendências que afetam: nenhuma.
> Docs técnicos lidos (gatilho disparado): `docs/technical/spt-antipatterns.md` (obrigatório, já lido na Review 01, revalidado aqui).
> Todas as citações abaixo foram reconferidas por leitura/grep direto dos arquivos atuais em `mods/SAIN/modded-multithread/`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 1 · ✅ Resolvidos: 3 · Total: 4

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-02-01 | A | 🟡 | Checagem de roteamento pra `SeekCover` não exclui inimigo já conhecido/engajado | ✅ Resolvido |
| PA-02-02 | C | 🟡 | Gatilho de "quase atingido" depende de um valor global (`MaxUnderFireDistance`=2m) já consumido por outros sistemas | ✅ Resolvido |
| PA-02-03 | A | 🟢 | Citação de `CheckAddEnemy` no caminho de som audível sem linha exata | ✅ Resolvido |
| PA-02-04 | B | 🟢 | Timer de transição pra sprint (`CheckStartRun`) não confirmado — pode esvaziar a fase de "tiro desesperado andando" | Pendente |

## Categorias

- **A — Gaps de Especificação:** informações ausentes que ambiguam a implementação
- **B — Edge Cases:** cenários válidos não cobertos
- **C — Erros de Lógica:** pressupostos errados, contradições, código incompatível com SPT 4.0+

## Impacto

- 🔴 **Bloqueador** — impede implementar ou causa bug/crash garantido
- 🟡 **Importante** — pode causar comportamento errado em cenário relevante
- 🟢 **Menor** — qualidade/clareza, não bloqueia

---

## Confirmações positivas (não são pontos de correção)

- **A afirmação central de §10.1 — que `SeekCoverAction` já reúne cobertura+tiro-enquanto-desloca+inclinação — se sustenta sob verificação mais funda.** Confirmado especificamente: `RegisterEnemyFlyBy()` ([SAINEnemyStatus.cs:264-273](../../modded-multithread/SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs#L264)) seta `ShotAtMe = true` e `TimeLastShotAtMe`, e isso é exatamente o branch que `CanSuppressEnemy` (§3.4, já aprovado) usa para conceder elegibilidade de supressão — ou seja, o caso de "quase-acerto sem dano real" (flyby) **já habilita** `TrySuppressAnyEnemy` via um caminho inteiramente existente, sem precisar de nenhum branch novo em `CanSuppressEnemy` além do que já foi aprovado na Review 01. Isso remove uma preocupação real que eu tinha ao revisar (se o "tiro desesperado" realmente dispararia via `SeekCoverAction` sem mudança nenhuma) — dispara, sim.
- Para o caso de dano real (tiro certeiro não-fatal), `ShotMe`/`TimeLastShotMe` são setados por um caminho de dano separado ([SAINEnemyStatus.cs:162-174/246-249](../../modded-multithread/SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs#L162)), não gated pela distância de flyby — então esse sub-caso não sofre do risco descrito em PA-02-02 abaixo.

---

## Pontos

### PA-02-01 · A — Gap · 🟡 Importante · ✅ Resolvido em 2026-09-26

**Checagem de roteamento pra `SeekCover` (§10.3.1) não especifica exclusão de inimigo já conhecido/engajado**

**Problema:** §10.3.1 propõe uma checagem de alta prioridade em `EnemyDecisionClass.GetDecision` que força `ECombatDecision.SeekCover` quando o `Enemy` em avaliação é a fonte de um alerta "fui atingido/quase atingido agora". A descrição não especifica que essa checagem deve **excluir** um `Enemy` que já é conhecido/engajado há mais tempo (`Enemy.Seen == true` recentemente, ou `Enemy.IsCurrentEnemy == true`).

**Por que importa:** A spec funcional já define esse corner case explicitamente (`01-spec.md`, linha ~72): *"Bot já engajado com um inimigo CONHECIDO (visão confirmada) quando é atingido por um segundo atirador não visto — não abandona o combate confirmado."* Mas o corner case fala de um **segundo** atirador — o problema aqui é sutil e diferente: um inimigo **já conhecido**, com quem o bot já trocou tiros (`Seen=true`, `TimeSinceSeen` pequeno), que se esconde atrás de cobertura e dá um tiro certeiro/quase-acerto de lá — sem a exclusão, esse MESMO inimigo (não um segundo) poderia disparar a checagem de "alerta novo" e forçar `SeekCover`, competindo com o fluxo de combate já apropriado pra um inimigo conhecido que temporariamente saiu de vista (`ShiftCover`/`Freeze`/`Search`, que já existem e já são ajustados pra esse cenário).

**Sugestão:** Adicionar à condição de §10.3.1 uma exclusão explícita: a checagem de roteamento só força `SeekCover` quando `!Enemy.Seen` (o bot nunca confirmou esse inimigo visualmente) — um inimigo com `Seen == true` já tem seu próprio fluxo de decisão (ShiftCover/Freeze/Search) que não deve ser substituído por este novo gatilho.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** `002-...-02-spec-tech.md` §10.2 (item 2) e §10.3.1 atualizados com a exclusão `!Enemy.Seen`; §10.4 também atualizado.

---

### PA-02-02 · C — Erro de Lógica · 🟡 Importante · ✅ Resolvido em 2026-09-26

**Gatilho de "quase atingido sem dano real" depende de um valor global (`MaxUnderFireDistance` = 2m) já consumido por vários outros sistemas do mod**

**Problema:** O sub-caso "bala passou perto sem acertar" depende de `ReactToBulletFlyBy`, que só considera "sob fogo" quando `FlyByDistance <= MindSettings.MaxUnderFireDistance` ([MindSettings.cs:122](../../modded-multithread/SAIN/Preset/GlobalSettings/Categories/MindSettings.cs#L122)), **padrão 2 metros**. Essa é uma distância bem mais estreita do que "tiro próximo" no sentido comum que motivou a spec funcional (uma bala que passa a 8-10m ainda é claramente "por perto" em termos de combate, mas não dispara nada hoje). E `MaxUnderFireDistance` **não é exclusiva deste item** — já é consumida por `SteerPriorityClass.cs:98`, `MoveToEngageAction.cs:63`, `GroupTalk.cs:850`, `SAINBotTalkClass.cs:278`, `EnemyGainSightClass.cs:139` e `DoorOpener.cs:389` (grep confirmado).

**Por que importa:** Se a exigência funcional de "tiro próximo" (não só tiro certeiro) for interpretada literalmente, o valor de referência (2m) pode deixar boa parte dos quase-acertos reais fora do gatilho — a reação nova simplesmente não dispara na maioria dos "quase peguei você" que motivaram o item. Mas aumentar `MaxUnderFireDistance` pra cobrir melhor esse cenário muda o comportamento de TODOS os outros 6 consumidores listados, não é uma mudança isolada — algo que a spec ainda não avaliou.

**Sugestão:** Decidir explicitamente um dos dois caminhos antes do `/code-mod`: (a) aumentar `MaxUnderFireDistance` mesmo assim, documentando os 6 consumidores afetados e validando que a mudança é aceitável pra eles também; ou (b) criar um raio de detecção **próprio** pra este item (nova constante, ex. `PersonalThreatFlyByDistance`, default maior que 2m), deixando `MaxUnderFireDistance` intocado pros consumidores existentes. A opção (b) parece mais segura (isolada, sem efeito colateral), mas usa um segundo `OnBulletFlyBy`/cálculo em paralelo ao que já existe — vale pesar contra o ganho de reaproveitamento total de §10.1.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão (opção b)
- `[ ]` Caminho alternativo: _________________

**Resolução:** `002-...-02-spec-tech.md` §10.1 (tabela), §10.3 (item 5) e §10.4 atualizados — nova propriedade `PersonalThreatFlyByDistance`, isolada do `MindSettings.MaxUnderFireDistance`. Decisão do usuário: manter o item isolado, já que balanceamento de percepção está fora de escopo desta correção.

---

### PA-02-03 · A — Gap · 🟢 Menor · ✅ Resolvido em 2026-09-26

**Citação de `CheckAddEnemy` no caminho de som audível sem linha exata**

**Problema:** §10.1 afirma que `ReactToHeardSound` "já registra o atirador como um `Enemy` real via `Bot.EnemyController.CheckAddEnemy(...)`", mas a linha citada no adendo é só o método `ReactToHeardSound` em si (`SAINHearingSensorClass.cs:64`), que não faz essa chamada diretamente. A chamada real está em `HearingInputClass.cs:110` (`Enemy enemy = Bot.EnemyController.CheckAddEnemy(Sound.GetPlayer());`), num ponto anterior do pipeline de som.

**Por que importa:** Baixo risco — a afirmação está correta, só a citação de linha não aponta pro lugar exato. Um implementador que for confirmar a afirmação lendo só a linha citada não encontraria a chamada.

**Sugestão:** Atualizar a citação em §10.1 pra incluir `HearingInputClass.cs:110` como a linha que efetivamente registra o `Enemy` no caminho de som audível (paralelo à já citada `HearingInputClass.cs:59` do caminho de flyby).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** `002-...-02-spec-tech.md` §10.1 — citação corrigida pra `HearingInputClass.cs:110`.

---

### PA-02-04 · B — Edge Case · 🟢 Menor

**Timer de transição pra sprint (`SAINCoverClass.CheckStartRun`) não confirmado — pode esvaziar a fase de "tiro desesperado andando"**

**Problema:** §10.2 (item 3) descreve uma fase de deslocamento normal (sem sprint) com tiro desesperado, seguida pela transição pra sprint (item 4) que corta o tiro. A duração real dessa primeira fase depende de `SAINCoverClass.CheckStartRun`'s critério `_startRunCoverTimer` (visto en passant em `SAINCoverClass.cs:163-171`, não lido em detalhe nesta sessão) — se esse timer for muito curto (sprint quase imediato), a fase de "atirar enquanto anda" praticamente não existiria na prática, mesmo estando corretamente implementada.

**Por que importa:** Risco baixo de lógica (nada quebra), mas risco de a experiência final não corresponder ao que foi desenhado — o "tiro desesperado enquanto anda" pode ficar tão breve que seja imperceptível em raid.

**Sugestão:** Ler `_startRunCoverTimer`/`CheckStartRun` por completo durante o `/code-mod` e, se necessário, considerar impor um piso mínimo de tempo "sem sprint" especificamente pra este gatilho (ex.: não permitir `_shallSprint=true` nos primeiros ~1-2s após o alerta), garantindo que a fase de tiro-enquanto-anda tenha alguma duração perceptível.

**Decisão:**
- `[ ]` Pendente
- `[ ]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

---

## Histórico

| Data | Evento |
|---|---|
| 2026-09-25 | Review 02 criada via `/review-technical-spec`, com escopo restrito ao §10 (adendo) — §1-9 já revisadas na Review 01 (0 bloqueadores). 0 bloqueadores, 2 importantes, 2 menores. 2 confirmações positivas registradas (o branch `ShotAtMe`/`RegisterEnemyFlyBy` já habilita a supressão do §10 sem mudança nova; o caminho de dano real não sofre do risco de PA-02-02). |
| 2026-09-26 | Usuário aceitou as sugestões dos 2 pontos importantes + o menor de citação (PA-02-01, PA-02-02, PA-02-03), aplicados em `002-...-02-spec-tech.md`. PA-02-04 (timer de transição pro sprint) continua pendente — sem decisão ainda, fica pro `/code-mod` confirmar. |
