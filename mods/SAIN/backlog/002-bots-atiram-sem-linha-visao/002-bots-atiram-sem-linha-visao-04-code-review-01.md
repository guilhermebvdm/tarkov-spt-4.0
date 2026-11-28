# 002 — Bots atiram sem linha de visão e ficam travados como inimigos indefinidamente · Code Review 01

**Mod:** SAIN
**Spec funcional:** [002-bots-atiram-sem-linha-visao-01-spec.md](002-bots-atiram-sem-linha-visao-01-spec.md)
**Spec técnica:** [002-bots-atiram-sem-linha-visao-02-spec-tech.md](002-bots-atiram-sem-linha-visao-02-spec-tech.md)
**Asbuild:** [002-bots-atiram-sem-linha-visao-05-asbuild.md](002-bots-atiram-sem-linha-visao-05-asbuild.md)
**Data:** 2026-09-26

> Análise crítica do código implementado por `/code-mod`. Memória consultada: snapshot de 2026-09-07 (Sessão 2) · pendências que afetam: nenhuma. Docs técnicos lidos: `docs/technical/spt-antipatterns.md` (gatilho sempre disparado, já revalidado nas reviews técnicas 01/02).
>
> Todos os 15 arquivos de `mods/SAIN/modded-multithread/` alterados pelo build foram relidos por completo nesta rodada (não só os stubs da spec), com atenção especial a interações entre as mudanças de §1-9 e §10 que nenhuma das reviews técnicas (que analisaram texto/design, não código) poderia ter capturado.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 4 · Total: 4

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-01-01 | B | 🔴 | Desengajamento por recência esquece inimigo conhecido só por som, mesmo com atualização fresquíssima | ✅ Aplicado |
| CR-01-02 | B | 🟠 | Dispersão maior do caminho de trajetória degrada busca e "sob fogo" nativo pra TODOS os usos, não só a reação pessoal | ✅ Aplicado |
| CR-01-03 | B | 🟡 | `CanShoot` lê `FriendlyFireStatus` desatualizado (do alvo anterior), não do alvo atual | ✅ Aplicado |
| CR-01-04 | E | 🟢 | Branch duplicado em `SeekCoverAction.OnSteeringTicked` | ✅ Aplicado |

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

### CR-01-01 · B — Bug latente · 🔴 Bloqueador · ✅ Aplicado em 2026-09-26

**Desengajamento por recência esquece inimigo conhecido só por som, mesmo com atualização fresquíssima**

**Local:** [`mods/SAIN/modded-multithread/SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs:67-81`](../../modded-multithread/SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs#L67)

**Problema:**
```csharp
float disengageTime = Enemy.Bot.Info.PersonalitySettings.General.DisengageWithoutContactTime;
var status = Enemy.Status;
bool noRecentPersonalSignal =
    !Enemy.IsVisible
    && (!Enemy.Seen || Enemy.TimeSinceSeen > disengageTime)
    && (!status.ShotAtMe || currentTime - status.TimeLastShotAtMe > disengageTime)
    && (!status.ShotMe || currentTime - status.TimeLastShotMe > disengageTime);
if (noRecentPersonalSignal && places.TimeSinceSquadPositionUpdated > disengageTime)
{
    return false;
}

if (timeSinceUpdate <= forgetEnemyTime)
{
    return true;
}
```
`noRecentPersonalSignal` só considera `Seen`/`ShotAtMe`/`ShotMe` — nunca `Enemy.Heard`/`Enemy.TimeSinceHeard` (que existem e são exatamente o sinal de "ouvi este inimigo", `Enemy.cs:270-288`). Um inimigo conhecido **só por som** (nunca visto, nunca atingiu/foi atingido) tem os três como `false`, então `noRecentPersonalSignal` é sempre `true` pra ele, **independente de quão recente foi o último som ouvido**. Como esse novo branch roda **antes** do `timeSinceUpdate <= forgetEnemyTime` já existente (que corretamente manteria o inimigo conhecido, já que `timeSinceUpdate` é baixíssimo — o som acabou de atualizar `TimeLastKnownUpdated` via `SetLastKnown`), o `return false` do meu branch **intercepta e descarta esse caminho antes dele rodar**, sempre que `places.TimeSinceSquadPositionUpdated > disengageTime` (o que é o padrão — esse campo só é populado por relato do esquadrão, `EnemyKnownPlaces.cs:255-274`/`293-318`, então fica em `-1000f` pra um inimigo só rastreado localmente).

**Por que importa:** Isso não é um edge case raro — é o caminho mais comum de "conheço um inimigo só de ouvir tiros/passos, nunca vi, nunca troquei tiro". Com esse bug, `Enemy.EnemyKnown` viraria `false` a cada tick pra esse inimigo, mesmo ouvindo sons dele a cada segundo, porque o branch novo intercepta antes do check de `timeSinceUpdate` que deveria mantê-lo conhecido. Isso quebra o comportamento de busca por som que já existia (`SearchDeciderClass`) e, mais grave ainda, quebra a própria reação nova (§10) que este item constrói: um bot que acabou de ouvir um tiro perto (gatilho de `PersonalThreat`, sem `Seen`/`ShotAtMe`/`ShotMe`) teria o inimigo esquecido no mesmo tick em que a reação deveria começar.

**Sugestão:** Adicionar a checagem de `Heard`/`TimeSinceHeard` na condição, na mesma forma dos outros três sinais:
```csharp
bool noRecentPersonalSignal =
    !Enemy.IsVisible
    && (!Enemy.Seen || Enemy.TimeSinceSeen > disengageTime)
    && (!Enemy.Heard || Enemy.TimeSinceHeard > disengageTime)
    && (!status.ShotAtMe || currentTime - status.TimeLastShotAtMe > disengageTime)
    && (!status.ShotMe || currentTime - status.TimeLastShotMe > disengageTime);
```

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `EnemyKnownChecker.cs:67-83` — adicionada a condição `(!Enemy.Heard || Enemy.TimeSinceHeard > disengageTime)` em `noRecentPersonalSignal`.

---

### CR-01-02 · B — Bug latente · 🟠 Forte · ✅ Aplicado em 2026-09-26

**Dispersão maior do caminho de trajetória degrada busca e "sob fogo" nativo pra TODOS os usos, não só a reação pessoal**

**Local:** [`mods/SAIN/modded-multithread/SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:51-66,110-130`](../../modded-multithread/SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs#L51)

**Problema:**
```csharp
private const float FLYBY_DISPERSION_MULTIPLIER = 2.5f;

public void ReactToBulletFlyBy(AISoundData sound, float FlyByDistance)
{
    ...
    Vector3 EstimatedPosition = Dispersion.CalcRandomizedPosition(sound, FLYBY_DISPERSION_MULTIPLIER);
    ReactToBulletFlyBy(sound, FlyByDistance, EstimatedPosition, underFire);
    ...
}

private void ReactToBulletFlyBy(AISoundData sound, float ProjectionPointDistance, Vector3 EstimatedPosition, bool UnderFire)
{
    ...
    if (UnderFire)
    {
        ...
        Bot.Memory.SetUnderFire(enemy, EstimatedPosition);   // usa a MESMA EstimatedPosition, agora 2.5x mais dispersa
        ...
    }
    ...
    Bot.Squad.SquadInfo?.AddPointToSearch(enemy, EstimatedPosition, sound, Bot);   // idem
    ...
}
```
O `EstimatedPosition` com dispersão aumentada (pra evitar que a reação pessoal §10 vire um "GPS do atirador") é a **mesma variável** usada por `Bot.Memory.SetUnderFire` (rastreamento nativo de "sob fogo", consumido por `SteerPriorityClass.cs:98`, `MoveToEngageAction.cs:63`, `GroupTalk.cs:850`, `SAINBotTalkClass.cs:278`, `EnemyGainSightClass.cs:139`, `DoorOpener.cs:389`) e por `Squad.AddPointToSearch` (geração de ponto de busca — comportamento de busca já existente, não relacionado a este item). A mudança de multiplicador vale pra **toda** reação a flyby, não só quando a reação pessoal do §10 é acionada.

**Por que importa:** Isso é exatamente o tipo de efeito colateral que a Review Técnica 02 (PA-02-02) identificou e pediu pra evitar — só que daquela vez era sobre a distância (`MaxUnderFireDistance`), resolvido com uma propriedade isolada (`PersonalThreatFlyByDistance`). Aqui o mesmo problema reaparece pela dispersão: bots ficam com estimativa de "sob fogo" e pontos de busca menos precisos em **todo** combate com flyby, mesmo raids sem nenhuma ocorrência do bug original deste item — regressão de qualidade de IA fora do escopo declarado ("balanceamento de percepção... fora do escopo", `01-spec.md`, Fora de escopo).

**Sugestão:** Calcular uma SEGUNDA posição estimada, com a dispersão maior, só pra uso da reação pessoal (`RegisterPersonalThreat`/roteamento §10), sem alterar a `EstimatedPosition` compartilhada usada por `SetUnderFire`/`AddPointToSearch`. Ex.: dentro do bloco que já existe pra registrar a ameaça pessoal, calcular localmente: `Vector3 personalThreatEstimate = Dispersion.CalcRandomizedPosition(sound, FLYBY_DISPERSION_MULTIPLIER);` — sem passar isso pra `SetUnderFire`/`AddPointToSearch`. Como a posição estimada da ameaça pessoal hoje não é armazenada em lugar nenhum (só o timestamp `TimeLastPersonalThreat` é usado, e o roteamento em `EnemyDecisionClass`/o cone de tiro em `SAINBotSuppressClass` já usam `Enemy.SuppressionTarget`/`LastKnownPosition`, não esta variável local), a dispersão extra pode nem ser necessária agora — vale reavaliar se ela é mesmo consumida em algum lugar antes de decidir onde ela deveria viver.

**Decisão:**
- `[ ]` Pendente
- `[ ]` Aceitar sugestão
- `[x]` Aceitar com modificação: confirmado por grep que a posição com dispersão maior não é consumida em nenhum lugar da reação pessoal (`RegisterPersonalThreat` não recebe posição; roteamento/espalhamento usam `SuppressionTarget`/`LastKnownPosition`, que vêm da dispersão normal) — em vez de calcular uma segunda posição não usada, revertendo o multiplicador por completo e removendo `FLYBY_DISPERSION_MULTIPLIER`.
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Aplicado com modificação — revertido por completo em vez de duplicar o cálculo (a posição mais dispersa nunca era usada pela reação pessoal).
**Aplicação:** `SAINHearingSensorClass.cs:51-61` — `FLYBY_DISPERSION_MULTIPLIER` removida; `ReactToBulletFlyBy` volta a chamar `CalcRandomizedPosition(sound, 1f)`, igual ao caminho de som audível. Spec técnica (`02-spec-tech.md` §10) também precisa de um ajuste de documentação (ver Histórico do asbuild).

---

### CR-01-03 · B — Bug latente · 🟡 Médio · ✅ Aplicado em 2026-09-26

**`CanShoot` lê `FriendlyFireStatus` desatualizado (do alvo anterior), não do alvo atual**

**Local:** [`mods/SAIN/modded-multithread/SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:68-114`](../../modded-multithread/SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs#L68)

**Problema:**
```csharp
public bool TryShoot(Enemy Enemy, Vector3 targetPos, bool checkFF = true, EShootReason reason = EShootReason.None)
{
    if (
        Enemy != null
        && CanShoot(checkFF)                                                    // (1) lê Bot.FriendlyFire.ClearShot — valor da chamada ANTERIOR
        && Bot.Steering.AngleToPointFromLookDir(targetPos) <= 10
        && Bot.FriendlyFire.UpdateFriendlyFireStatus(targetPos, ..., Bot)        // (2) calcula o status FRESCO pro targetPos atual
    )
    ...
}

public bool CanShoot(bool checkFF = true)
{
    if (checkFF && !Bot.FriendlyFire.ClearShot)   // lê o campo cacheado, só atualizado em (2) da chamada anterior
    {
        BotOwner.ShootData.EndShoot();
        return false;
    }
    ...
}
```
Reativar o early-return de `CanShoot` (pista técnica #1, já aprovada) expôs uma ordem de avaliação que estava dormant enquanto o bloco ficava comentado: `CanShoot` lê `Bot.FriendlyFire.ClearShot`, mas esse campo só é recalculado por `UpdateFriendlyFireStatus`, que roda **depois**, na mesma expressão `&&`, pro `targetPos` **atual**. Ou seja, `CanShoot` está sempre avaliando o obstáculo/fogo-amigo do alvo da chamada **anterior**, não do alvo desta chamada.

**Por que importa:** Não é uma falha de segurança — `UpdateFriendlyFireStatus(targetPos, ...)` continua rodando depois, na mesma expressão, e é ele quem efetivamente bloqueia o tiro se o alvo atual estiver obstruído (então nunca dispara através de parede por causa disso). O efeito real é um falso-negativo ocasional: se o `FriendlyFireStatus` da chamada anterior ficou em `FriendlyBlock`/`ObstructedBlock` (de um alvo diferente) e agora o bot troca de alvo, `CanShoot` bloqueia esse primeiro frame por engano — corrigido sozinho no próximo tick porque `TryShoot` roda continuamente. Comportamento errado, mas de baixo impacto (hesitação de 1 frame, não uma falha de disparo permanente nem um "atira através de parede").

**Sugestão:** Não é urgente resolver agora — o pior caso é cosmético. Se quiser resolver: mover a chamada de `Bot.FriendlyFire.UpdateFriendlyFireStatus(...)` para ANTES de `CanShoot(checkFF)` dentro de `TryShoot`, aceitando o custo do raycast mesmo quando `CanShoot` teria retornado falso por outro motivo (arma recarregando, sem munição, etc.) — troca simplicidade por um raycast ocasionalmente desnecessário. Alternativa sem esse custo: aceitar como dívida documentada (o próprio `UpdateFriendlyFireStatus` já é a fonte de verdade real).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada — `UpdateFriendlyFireStatus` movido para antes de `CanShoot` dentro de `TryShoot`.
**Aplicação:** `ManualShootClass.cs:68-83` (assinatura de `TryShoot`, ordem da expressão `&&`).
**Achado novo durante a aplicação (fora do escopo desta rodada, não corrigido agora):** `SAINFriendlyFireClass.ManualUpdate` (linha 24) só chama `EndShoot()` quando `FriendlyFireStatus == FriendlyBlock`, nunca quando `== ObstructedBlock` — inconsistência introduzida ao adicionar o novo valor do enum no `/code-mod`. Impacto real é baixo (o `Reset()` de `TryShoot` já chama `EndShoot()` de qualquer forma sempre que a condição falha), mas vale corrigir numa próxima rodada de `/code-review` por consistência.

---

### CR-01-04 · E — Legibilidade/manutenção · 🟢 Menor · ✅ Aplicado em 2026-09-26

**Branch duplicado em `SeekCoverAction.OnSteeringTicked`**

**Local:** [`mods/SAIN/modded-multithread/SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:49-76`](../../modded-multithread/SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs#L49)

**Problema:**
```csharp
if (
    !stopFiringInCover
    && !Shoot.ShootAnyVisibleEnemies(enemy)
    && !Bot.Suppression.TrySuppressAnyEnemy(enemy, Bot.EnemyController.KnownEnemies)
)
{
    Bot.Aim.LoseAimTarget();
    Bot.Suppression.ResetSuppressing();
}
else if (stopFiringInCover)
{
    Bot.Aim.LoseAimTarget();
    Bot.Suppression.ResetSuppressing();
}
```
Os dois blocos fazem exatamente a mesma coisa. Funciona corretamente (short-circuit do `&&` já evita chamar `ShootAnyVisibleEnemies`/`TrySuppressAnyEnemy` quando `stopFiringInCover` é `true`), mas é redundante e um pouco confuso de ler.

**Por que importa:** Só clareza — não afeta comportamento.

**Sugestão:**
```csharp
if (
    stopFiringInCover
    || (!Shoot.ShootAnyVisibleEnemies(enemy) && !Bot.Suppression.TrySuppressAnyEnemy(enemy, Bot.EnemyController.KnownEnemies))
)
{
    Bot.Aim.LoseAimTarget();
    Bot.Suppression.ResetSuppressing();
}
```

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `SeekCoverAction.cs:56-63` — branches unificados num só `if`.

---

## Histórico

| Data | Evento |
| --- | --- |
| 2026-09-26 | Code review 01 criada via `/code-review`. 1 bloqueador (regressão real no desengajamento por som, afeta tanto comportamento pré-existente quanto a própria feature nova), 1 forte (efeito colateral de dispersão fora do escopo declarado), 1 médio (staleness de baixo impacto), 1 menor (legibilidade). Todos os 15 arquivos do build relidos por completo nesta rodada. |
| 2026-09-26 | Aplicação automática dos 4 achados via `/apply-code-review` — IDs aplicados: CR-01-01, CR-01-02 (com modificação — revertido em vez de duplicar), CR-01-03, CR-01-04. 0 bloqueadores restantes. 1 achado novo (inconsistência em `SAINFriendlyFireClass.ManualUpdate`/`ObstructedBlock`) descoberto durante a aplicação de CR-01-03, deliberadamente NÃO corrigido nesta rodada (fora do escopo do achado original) — registrado pra uma próxima `/code-review`. |
