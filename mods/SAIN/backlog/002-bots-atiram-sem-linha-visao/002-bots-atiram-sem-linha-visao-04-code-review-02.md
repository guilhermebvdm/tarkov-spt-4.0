# 002 — Bots atiram sem linha de visão e ficam travados como inimigos indefinidamente · Code Review 02

**Mod:** SAIN
**Spec funcional:** [002-bots-atiram-sem-linha-visao-01-spec.md](002-bots-atiram-sem-linha-visao-01-spec.md)
**Spec técnica:** [002-bots-atiram-sem-linha-visao-02-spec-tech.md](002-bots-atiram-sem-linha-visao-02-spec-tech.md)
**Asbuild:** [002-bots-atiram-sem-linha-visao-05-asbuild.md](002-bots-atiram-sem-linha-visao-05-asbuild.md)
**Code review anterior:** [002-bots-atiram-sem-linha-visao-04-code-review-01.md](002-bots-atiram-sem-linha-visao-04-code-review-01.md)
**Data:** 2026-09-26

> Segunda rodada de análise crítica, focada em (a) revalidar o achado adiado da rodada 01 (`SAINFriendlyFireClass.ManualUpdate`/`ObstructedBlock`, registrado mas não corrigido) e (b) caçar problemas novos que a própria aplicação da rodada 01 poderia ter introduzido. Memória consultada: snapshot de 2026-09-07 (Sessão 2) · pendências que afetam: nenhuma. Docs técnicos lidos: `docs/technical/spt-antipatterns.md` (gatilho sempre disparado — sem novas violações encontradas nesta rodada).
>
> Os 4 arquivos tocados por `/apply-code-review` (rodada 01) foram relidos por completo, junto com os 3 pontos de consumo de `TimeSinceShotAtToSuppress` e a tabela de personalidades (`PersonalityDefaultsClass.cs`) que alimenta essa propriedade.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 2 · Total: 2

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-02-01 | B | 🟢 | `SAINFriendlyFireClass.ManualUpdate` não reage a `ObstructedBlock`, só a `FriendlyBlock` | ✅ Aplicado |
| CR-02-02 | C | 🟠 | Janela de "ameaça pessoal fresca" usa `TimeSinceShotAtToSuppress` (2-30s por personalidade) em vez de `DisengageWithoutContactTime` (20s fixo) — contradiz o critério de aceite da spec funcional | ✅ Aplicado |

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

### CR-02-01 · B — Bug latente · 🟢 Menor · ✅ Aplicado em 2026-09-26

**`SAINFriendlyFireClass.ManualUpdate` não reage a `ObstructedBlock`, só a `FriendlyBlock`**

**Local:** [`mods/SAIN/modded-multithread/SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs:22-30`](../../modded-multithread/SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs#L22)

**Problema:**
```csharp
public override void ManualUpdate()
{
    if (FriendlyFireStatus == FriendlyFireStatus.FriendlyBlock)
    {
        BotOwner?.ShootData?.EndShoot();
    }
    base.ManualUpdate();
}
```
O `/code-mod` original adicionou `FriendlyFireStatus.ObstructedBlock` (raycast de terreno, `SAINFriendlyFireClass.cs:53-56` e `73-76`) e o incluiu corretamente em `UpdateFriendlyFireStatus`'s valor de retorno (`CheckFriendlyFireStatus.cs:35,41` — `!= FriendlyBlock && != ObstructedBlock`), mas esqueceu de incluir o novo valor aqui. Esse achado já havia sido descoberto durante a aplicação de CR-01-03 (ver Histórico de `04-code-review-01.md`) e registrado para esta rodada.

**Por que importa:** `ManualUpdate` roda todo tick enquanto o bot está em combate (`TickRequirement = ESAINTickState.OnlyBotInCombat`) e é o único caminho que encerra um tiro **fora** de uma chamada a `TryShoot` (ex.: bot girando a mira e cruzando um obstáculo de terreno entre dois ticks de `TryShoot`). Hoje esse encerramento proativo só acontece pra `FriendlyBlock`; pra `ObstructedBlock` o tiro só é cortado na próxima chamada de `TryShoot`/`CanShoot`, que já faz `Reset()`→`EndShoot()` de qualquer forma quando a condição falha (`ManualShootClass.cs:71-104`). Ou seja, o efeito prático é o mesmo em 1 tick — impacto real baixo, mas a inconsistência entre os dois valores do enum é uma dívida de legibilidade/correção que deveria eventualmente reunificar.

**Sugestão:**
```csharp
if (FriendlyFireStatus == FriendlyFireStatus.FriendlyBlock || FriendlyFireStatus == FriendlyFireStatus.ObstructedBlock)
{
    BotOwner?.ShootData?.EndShoot();
}
```

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `SAINFriendlyFireClass.cs:22-30` — condição do `ManualUpdate` passou a incluir `FriendlyFireStatus.ObstructedBlock` junto de `FriendlyBlock`.

---

### CR-02-02 · C — Gap vs. spec · 🟠 Forte · ✅ Aplicado em 2026-09-26

**Janela de "ameaça pessoal fresca" usa `TimeSinceShotAtToSuppress` (2-30s por personalidade) em vez de `DisengageWithoutContactTime` (20s fixo) — contradiz o critério de aceite da spec funcional**

**Local (3 sites, mesma constante usada com o mesmo propósito):**
- [`mods/SAIN/modded-multithread/SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:68-76`](../../modded-multithread/SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs#L68) (roteamento pra `SeekCover`)
- [`mods/SAIN/modded-multithread/SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:104-105`](../../modded-multithread/SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs#L104) (seleção de espalhamento — normal vs. desesperado)
- [`mods/SAIN/modded-multithread/SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:109-115`](../../modded-multithread/SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs#L109) (timer de inclinação 1-5s vs. padrão)

**Problema:** os três pontos usam a mesma condição pra decidir "essa ameaça pessoal ainda está fresca":
```csharp
Time.time - enemy.Status.TimeLastPersonalThreat <= Bot.Suppression.TimeSinceShotAtToSuppress
```
`TimeSinceShotAtToSuppress` é uma propriedade **pré-existente**, criada pra outro propósito (janela de supressão por "fui atingido") e **sobrescrita por personalidade** em `PersonalityDefaultsClass.cs`:

| Personalidade | Valor | Linha |
| --- | --- | --- |
| Default (`PersonalityGeneralSettings.cs:93`) | `12f` | — |
| Wreckless | `30f` | `PersonalityDefaultsClass.cs:143` |
| Timmy | `30f` | `PersonalityDefaultsClass.cs:419` |
| Coward | `2f` | `PersonalityDefaultsClass.cs:496` |

Enquanto isso, a spec funcional (`01-spec.md` §10, critério de aceite) e o desengajamento real (`EnemyKnownChecker.cs:75`, `float disengageTime = ...General.DisengageWithoutContactTime;`) usam `DisengageWithoutContactTime = 20f` (`PersonalityGeneralSettings.cs:132`), **fixo pra todas as personalidades** (nenhum override em `PersonalityDefaultsClass.cs` — confirmado via grep).

**Por que importa:** o caso concreto que mais expõe o problema é **Coward** (`TimeSinceShotAtToSuppress = 2f`) — justamente a personalidade que mais deveria se beneficiar da doutrina "corre pra cobertura, atira torto de desespero, espia repetidamente" descrita na spec. Com a janela em 2s:
- O roteamento pra `SeekCover` (`EnemyDecisionClass.cs:71`) deixa de tratar a ameaça como pessoal 2s depois do tiro — se o bot ainda está a caminho da cobertura (o "tiro desesperado andando" da spec, que a própria spec estima levar mais que isso), o **próximo tick** de decisão já cai no fluxo genérico (`Search`/etc.), abandonando a doutrina no meio do trajeto.
- O espalhamento de supressão (`SAINBotSuppressClass.cs:106-108`) troca de `BlindSuppressionSpreadAngle` pro `SuppressionSpreadAngle` normal (mais preciso) igualmente rápido — o "tiro bem espalhado no desespero" que o usuário pediu explicitamente ("esse tiro tem que ser MUITO espalhado no desespero") vira tiro de supressão comum em 2s.
- O ciclo de inclinação com timer 1-5s (`SeekCoverAction.cs:114`,`128`,`137`) volta ao timer padrão de combate igualmente rápido — a "varredura repetida procurando o atirador" que é o núcleo do Caso A/B unificado nem chega a rodar por tempo suficiente.

Pro lado oposto (Wreckless/Timmy, `30f`), o efeito é o inverso e mais brando: a reação pessoal continuaria "fresca" por até 10s **depois** do ponto em que `EnemyKnownChecker` já teria esquecido o inimigo por completo (`disengageTime = 20f`), que é um estado inatingível na prática (o inimigo já foi esquecido antes da janela de 30s fechar) — não chega a ser um bug funcional, só uma inconsistência de design que não se manifesta.

Em ambos os casos, a causa raiz é a mesma: uma propriedade criada pra um sistema de supressão pré-existente foi reaproveitada como a "janela de frescor da ameaça pessoal" sem uma constante dedicada — o mesmo padrão de acoplamento indevido que a Review Técnica 02 (PA-02-02) já havia identificado e corrigido pra `MaxUnderFireDistance`/`PersonalThreatFlyByDistance`, mas que passou batido aqui porque `TimeSinceShotAtToSuppress` já existe desde antes deste item (não foi criada por ele) e por isso não apareceu como propriedade "nova" nas reviews de spec técnica.

**Sugestão:** trocar as 3 ocorrências de `Bot.Suppression.TimeSinceShotAtToSuppress` (e `TimeSinceShotAtToSuppress` local em `SAINBotSuppressClass.cs:105`, que é a mesma propriedade via `this`) por `Bot.Info.PersonalitySettings.General.DisengageWithoutContactTime` — a mesma constante que já governa o desengajamento em `EnemyKnownChecker.cs:75`, garantindo que a reação pessoal (roteamento, espalhamento, timer de inclinação) permaneça "ativa" pelo mesmo intervalo que o inimigo continua "conhecido". Isso também remove a variância indesejada por personalidade (2f-30f) desse comportamento específico, mantendo o comportamento **combate normal** (que já usa `TimeSinceShotAtToSuppress` legitimamente noutros lugares de `SAINBotSuppressClass.cs`, ex. linha 314) intocado.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `EnemyDecisionClass.cs:68-76`, `SAINBotSuppressClass.cs:95-118`, `SeekCoverAction.cs:109-115` — as 3 ocorrências de `Bot.Suppression.TimeSinceShotAtToSuppress`/`TimeSinceShotAtToSuppress` (local) trocadas por `Bot.Info.PersonalitySettings.General.DisengageWithoutContactTime`. Uso legítimo pré-existente da propriedade original (`SAINBotSuppressClass.cs:317`, janela de supressão por `ShotAtMe`) não foi tocado.

---

## Histórico

| Data | Evento |
| --- | --- |
| 2026-09-26 | Code review 02 criada via `/code-review`. 0 bloqueadores, 1 forte (janela de frescor da ameaça pessoal usa constante errada, com efeito concreto e verificável na personalidade Coward), 1 menor (inconsistência de enum adiada da rodada 01, revalidada — ainda presente). Os 4 arquivos tocados pela rodada 01 e a tabela de personalidades foram relidos por completo nesta rodada. |
| 2026-09-26 | Aplicação automática dos 2 achados via `/apply-code-review` — IDs aplicados: CR-02-01, CR-02-02. 0 bloqueadores restantes. |
