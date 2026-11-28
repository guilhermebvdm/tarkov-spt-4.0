# 002 — Bots atiram sem linha de visão e ficam travados como inimigos indefinidamente · Spec Técnica

**Mod:** SAIN
**Spec funcional:** [002-bots-atiram-sem-linha-visao-01-spec.md](002-bots-atiram-sem-linha-visao-01-spec.md)
**Criado:** 2026-09-24
**Fork alvo:** `mods/SAIN/modded-multithread/` (confirmado: bug pré-existente, igualmente presente em `original/`, `modded/` e `modded-multithread/` — corrigido aqui por ser o fork ativo de desenvolvimento, mesmo padrão do item 001)

> Esta feature é **100% código do próprio mod** (`mods/SAIN/modded-multithread/SAIN/...`), não um patch Harmony contra `Assembly-CSharp`. Não há alvo ofuscado nem `GClassNNNN` envolvido — a hierarquia de evidência aqui é 🥈 (código do mod), citada como `arquivo.cs:linha` de dentro de `modded-multithread/`. Todas as linhas abaixo foram reconferidas por leitura direta do arquivo atual (não vêm do grafo nem de suposição).

## 0. Achado principal — a cadeia real do bug

As 5 pistas técnicas do backlog foram confirmadas (ver §2), mas a investigação encontrou **2 elos adicionais, não citados originalmente**, que fecham a cadeia causal ponta a ponta e explicam exatamente o sintoma relatado (dois bots trocando tiro sustentado e preciso através de 3 prédios, sem nunca ter linha de visão real):

1. **`SquadDecisionClass.shallSuppressEnemy`** ([SquadDecisionClass.cs:167-190](../../modded-multithread/SAIN/Classes/Bot/Decision/SquadDecisionClass.cs#L167)) decide se um bot entra em `ESquadDecision.Suppress` para ajudar um membro do esquadrão, e só exige `Bot.GoalEnemy?.SuppressionTarget != null` — **nunca checa `Enemy.Seen`** (confirmação visual pessoal, em algum momento). Como `SuppressionTarget` ([Enemy.cs:182-201](../../modded-multithread/SAIN/Classes/Bot/EnemyClasses/Enemy.cs#L182)) só depende de `KnownPlaces.LastKnownPosition` — que é alimentado por relatos do esquadrão sem checagem de alcance (pista técnica #3) — um bot pode entrar em modo de supressão contra um inimigo que **ele mesmo nunca viu nem ouviu**.
2. **Tiro de "Suppress" não tem nenhum espalhamento/imprecisão aplicado.** `SAINBotSuppressClass.UpdateSuppressionVector`/`SuppressPosition` ([SAINBotSuppressClass.cs:80-95](../../modded-multithread/SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs#L80), [:294-313](../../modded-multithread/SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs#L294)) definem `Bot.ManualShoot.ShootPosition = suppressionTarget.Value` **diretamente, sem jitter** — ao contrário do `BlindFireController.TryShoot` ([BlindFireController.cs:117-127](../../modded-multithread/SAIN/Classes/Bot/Mover/BlindFireController.cs#L117)), que aplica `Vector.Rotate(direction, Vector.RandomRange(3), ...)` antes de mirar. Como `SuppressionTarget` é um ponto **geometricamente confirmado como visível** por raycast (via `EnemyPathVisibilityRaycastJob`), o resultado é fogo **preciso e sustentado** apontado para um ponto muito próximo da posição real do inimigo — apesar de rotulado "supressão em área".

O gatilho que sustenta a troca de tiros por muito tempo é o **elo #3, já mapeado**: `EnemyKnownChecker.ShallKnowEnemy` ([EnemyKnownChecker.cs:39-81](../../modded-multithread/SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs#L39)) mantém `Enemy.EnemyKnown = true` enquanto `Time.time - KnownPlaces.TimeLastKnownUpdated <= forgetEnemyTime` (padrão: `SearchBaseTime + random(20-60s)`, [SAINBotInfoClass.cs:142-148](../../modded-multithread/SAIN/Classes/Bot/Info/SAINBotInfoClass.cs#L142)) — e `TimeLastKnownUpdated` é atualizado por relatos do esquadrão da mesma forma que por visão pessoal ([EnemyKnownPlaces.cs:320-333](../../modded-multithread/SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs#L320)), sem distinguir a fonte. Enquanto qualquer membro do esquadrão continuar relatando (mesmo sem range check), o "conhecimento" do inimigo nunca expira — exatamente o "ficam travados... por muito tempo" da spec funcional.

**Cadeia completa (bootstrapping plausível):** contato visual real breve entre dois bots (ex.: atravessam um vão por 1s) → `StandAndShoot`/`ShootDistantEnemy` (ambos já exigem `enemy.IsVisible`, [EnemyDecisionClass.cs:490](../../modded-multithread/SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs#L490)/[:457](../../modded-multithread/SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs#L457) — **esses dois já são seguros hoje, não precisam de correção**) trocam alguns tiros reais → cada lado registra `Status.ShotAtMe`/`ShotMe` pro outro → os bots se separam atrás de 3 prédios → `SAINBotSuppressClass.CanSuppressEnemy` ([:276-292](../../modded-multithread/SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs#L276)) libera supressão pelas próximas 12-60s (config por personalidade) baseada só em `ShotAtMe`/`ShotMe`, sem exigir visão → cada supressão é mirada com precisão total (achado #2) num ponto raycast-visível próximo da posição relatada pelo esquadrão (achado #1 + pista #3) → `EnemyKnownChecker` mantém ambos "conhecidos" por 20-90s+ enquanto o ciclo se retroalimenta.

**Conclusão de escopo:** a correção NÃO precisa tocar `StandAndShoot`/`ShootDistantEnemy` (mira real já exige visão). Precisa tocar: alcance de relato (pista #3), janela/critério de elegibilidade de supressão (pista #5 + achado #1), imprecisão da supressão (achado #2), checagem de obstrução sólida (pistas #1/#2) e o critério de "esquecer" o inimigo (pista #4/EnemyKnownChecker).

## 1. Estratégia

Não há Harmony/patch — são **7 edições diretas** no código-fonte do mod (`modded-multithread/`), cada uma cirúrgica e isolada, reutilizando infraestrutura já existente sempre que possível (`isInCommunicationRange`, `LayerMaskClass.HighPolyWithTerrainMask`, o padrão `Vector.Rotate`/`Vector.RandomRange` do `BlindFireController`). 3 novas propriedades de Preset (F6/JSON, categoria `PersonalityGeneralSettings` — este mod não usa `Config.Bind`/F12 do BepInEx para tuning de IA, ver `PROPRIEDADES.md`) formalizam os valores adotados na revisão funcional (5s / 20s) e o espalhamento angular da supressão.

**Achado que resolve um item aberto da spec funcional:** o marcador `<!-- review: -->` sobre "alcance de comunicação plausível" (01-spec.md, Comportamento desejado) **pode ser fechado** — a infraestrutura já existe (`isInCommunicationRange`, usada por `UpdateSharedEnemyStatus`) e só precisa ser estendida para `ReportEnemyPosition` (§3.1). Recomendo remover aquele marcador ao aprovar esta spec.

**Item que permanece deliberadamente NÃO tocado:** o marcador sobre "fogo de supressão de retorno ao ser atingido sem ver o atirador" (`SAINBotSuppressClass.CanSuppressEnemy`'s branches `ShotAtMe`/`ShotMe`) — a spec funcional ainda não decidiu se isso é permitido. Os stubs abaixo **preservam esse comportamento exatamente como está hoje**; nenhuma mudança de comportamento é proposta ali até a decisão humana.

## 2. Confirmação das pistas técnicas originais

| # | Pista | Status | Evidência |
|---|---|---|---|
| 1 | `ManualShootClass.CanShoot` — early-return de fogo limpo desativado | ✅ Confirmado, código idêntico ao descrito | [ManualShootClass.cs:108-114](../../modded-multithread/SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs#L108) — `if (checkFF && !Bot.FriendlyFire.ClearShot) { //BotOwner.ShootData.EndShoot(); //return false; }` |
| 2 | `SAINFriendlyFireClass` — raycast só testa `PlayerMask` | ✅ Confirmado | [SAINFriendlyFireClass.cs:76-91](../../modded-multithread/SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs#L76) — `Physics.SphereCastNonAlloc(..., LayerMaskClass.PlayerMask)`. Também: se o esquadrão tem ≤1 membro, retorna `None` sem nem raycastar ([:51-57](../../modded-multithread/SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs#L51)) — bots solo nunca passam por nenhuma checagem aqui. |
| 3 | `Squad.ReportEnemyPosition` sem alcance/visão vs. `UpdateSharedEnemyStatus` com `isInCommunicationRange` | ✅ Confirmado, método-irmão existe e funciona | `ReportEnemyPosition` [Squad.cs:88-128](../../modded-multithread/SAIN/Classes/BotManager/Squad.cs#L88) só rola uma % de chance (`finalChance`, baseada em `CoordinationLevel`) — nenhum teste de distância. `UpdateSharedEnemyStatus` [:527-572](../../modded-multithread/SAIN/Classes/BotManager/Squad.cs#L527) chama `isInCommunicationRange(sain, member)` [:511-525](../../modded-multithread/SAIN/Classes/BotManager/Squad.cs#L511) na linha 547 antes de aplicar. |
| 4 | `EnemyKnownPlaces` — posição relatada armazenada/usada sem distinção de confiança | ✅ Confirmado | `UpdateSquadSeenPlace`/`UpdateSquadHeardPlace` [:255-274](../../modded-multithread/SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs#L255) e [:293-318](../../modded-multithread/SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs#L293) chamam `SetLastKnown` — o mesmo caminho usado por `UpdateSeenPlace` (visão pessoal). `TimeLastKnownUpdated` [:335](../../modded-multithread/SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs#L335) não guarda a origem do update. |
| 5 | `SAINBotSuppressClass.CanSuppressEnemy` — `ShotAtMe`/`ShotMe` liberam supressão sem exigir visão | ✅ Confirmado | [SAINBotSuppressClass.cs:276-292](../../modded-multithread/SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs#L276) — 3 branches (`Seen`, `ShotAtMe`, `ShotMe`); só o primeiro exige `Enemy.Seen`. |

## 3. Pontos de modificação

| # | Arquivo | Método | Mudança |
|---|---|---|---|
| 3.1 | [Squad.cs](../../modded-multithread/SAIN/Classes/BotManager/Squad.cs) | `ReportEnemyPosition` | Novo parâmetro `fromBot`; gate por `isInCommunicationRange` antes do roll de chance |
| 3.2 | [Enemy.cs](../../modded-multithread/SAIN/Classes/Bot/EnemyClasses/Enemy.cs) `UpdateLastSeenPosition` (:630), `UpdateCurrentEnemyPos` (:639) e [EnemyHearing.cs](../../modded-multithread/SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs) `UpdateHeardPosition` (:143) | 3 call sites de `ReportEnemyPosition` (visão + som) | Passar `Bot`/`this.Bot` no novo parâmetro `fromBot` nos 3 |
| 3.3 | [EnemyKnownPlaces.cs](../../modded-multithread/SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs) | `UpdateSquadSeenPlace`, `UpdateSquadHeardPlace`, `clearAllPlaces` | Novo campo `TimeLastSquadPositionUpdate` + propriedade `TimeSinceSquadPositionUpdated` |
| 3.4 | [SAINBotSuppressClass.cs](../../modded-multithread/SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs) | `CanSuppressEnemy` | Novo branch explícito para relato de esquadrão, bound à janela de 5s |
| 3.5 | [SAINBotSuppressClass.cs](../../modded-multithread/SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs) | `UpdateSuppressionVector` | Aplicar jitter angular (mesmo padrão do `BlindFireController`) |
| 3.6 | [ManualShootClass.cs](../../modded-multithread/SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs) | `CanShoot` | Reativar o early-return comentado |
| 3.7 | [SAINFriendlyFireClass.cs](../../modded-multithread/SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs) | Ambas sobrecargas de `CheckFriendlyFireStatus`, `UpdateFriendlyFireStatus` | Raycast contra `HighPolyWithTerrainMask` ANTES do gate de tamanho de esquadrão (cobre bot solo) |
| 3.8 | [SAINEnum.cs](../../modded-multithread/SAIN/SAINEnum.cs) | `FriendlyFireStatus` (:34-39) | Novo valor `ObstructedBlock`; `ClearShot` passa a checar positivamente |
| 3.9 | [EnemyKnownChecker.cs](../../modded-multithread/SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs) | `ShallKnowEnemy` | Novo branch: sem contato pessoal + sem relato fresco por 20s → esquece |
| 3.10 | [PersonalityGeneralSettings.cs](../../modded-multithread/SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs) | — | 2 novas propriedades de Preset |

## 4. Novas propriedades de Preset (F6/JSON — categoria `PersonalityGeneralSettings`)

> Este mod configura IA via o sistema de Preset (editor F6 in-game / JSON), não via `Config.Bind` do BepInEx F12 — ver `mods/SAIN/PROPRIEDADES.md`. Seguindo o padrão exato de `TimeSinceSeenToSuppress` ([PersonalityGeneralSettings.cs:87-89](../../modded-multithread/SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs#L87)).

| Categoria | Nome (EN) | Tipo | Padrão | Faixa (`MinMax`) | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| `Enemy Suppression` | `TimeSinceSquadReportToSuppress` | float | `5f` | 0–30 (rounding 10) | "Por quanto tempo, após o último relato de posição do esquadrão, um bot pode continuar dando fogo de supressão numa posição que ele mesmo nunca confirmou visualmente. Cada novo relato renova essa janela." |
| `Enemy Suppression` | `SuppressionSpreadAngle` | float | `3f` | 0–15 (rounding 10) | "Espalhamento angular (graus) aplicado ao fogo de supressão, para que não seja tiro preciso." |
| `General` | `DisengageWithoutContactTime` | float | `20f` | 0–120 (rounding 10) | "Tempo sem contato visual próprio E sem atualização de posição do esquadrão antes de um bot desistir de tratar o alvo como inimigo ativo travado." |

Valores adotados na revisão da spec funcional (histórico, 2026-09-24), ancorados em `TimeSinceSeenToSuppress` (3s) e nos limiares de `SelfActionDecisionClass` (2-20s por distância).

## 5. Stubs de código

```csharp
// modded-multithread/SAIN/Classes/BotManager/Squad.cs
// Assinatura ANTES: public void ReportEnemyPosition(Enemy reportedEnemy, EnemyPlace place, bool seen, float currentTime)
// ref: Squad.cs:88 — método original, sem checagem de alcance
public void ReportEnemyPosition(BotComponent fromBot, Enemy reportedEnemy, EnemyPlace place, bool seen, float currentTime)
{
    if (Members == null || Members.Count <= 1)
    {
        return;
    }
    if (place == null)
    {
#if DEBUG
        Logger.LogError($"Tried to report enemy position for Squad [{Id}] but Place is null!");
#endif
        return;
    }

    float squadCoordination = 3f;
    if (SquadPersonalitySettings != null)
    {
        squadCoordination = SquadPersonalitySettings.CoordinationLevel;
        squadCoordination = Mathf.Clamp(squadCoordination, 1f, 5f);
    }
    float baseChance = 25f;
    float finalChance = baseChance + (squadCoordination * 15f);

    foreach (var member in Members.Values)
    {
        // ref: PA — reusa isInCommunicationRange, já usado por UpdateSharedEnemyStatus (Squad.cs:547)
        // fecha o marcador "alcance de comunicação plausível" da spec funcional 01-spec.md.
        // Falha FECHADO (review PA-01-06): sem fromBot conhecido, não entrega — nunca
        // regredir silenciosamente pro comportamento sem checagem de alcance.
        if (fromBot == null || !isInCommunicationRange(fromBot, member))
        {
            continue;
        }
        if (EFTMath.RandomBool(finalChance))
        {
            if (
                member?.Player != null
                && reportedEnemy.Player != null
                && reportedEnemy.EnemyPlayer != null
                && reportedEnemy.Player.ProfileId != member.ProfileId
            )
            {
                member
                    .EnemyController.GetEnemy(reportedEnemy.EnemyPlayer.ProfileId, true)
                    ?.EnemyPositionReported(place, seen, currentTime);
            }
        }
    }
}
```

```csharp
// modded-multithread/SAIN/Classes/Bot/EnemyClasses/Enemy.cs
// ref: Enemy.cs:630 e :639 — 2 dos 3 call sites (visão), passar "this.Bot" no novo parâmetro fromBot
public void UpdateLastSeenPosition(Vector3 position, float currentTime)
{
    var place = KnownPlaces.UpdateSeenPlace(position, currentTime);
    if (place == null)
    {
#if DEBUG
        Logger.LogError($"Failed to update last seen position for {EnemyName} at {position}");
#endif
        return;
    }
    Bot.Squad.SquadInfo?.ReportEnemyPosition(Bot, this, place, true, currentTime);
}

public void UpdateCurrentEnemyPos(Vector3 position, float currentTime)
{
    var place = KnownPlaces.UpdateSeenPlace(position, currentTime);
    if (_nextReportSightTime < currentTime)
    {
        _nextReportSightTime = currentTime + SQUADREPORT_SIGHT_INTERVAL;
        Bot.Squad.SquadInfo?.ReportEnemyPosition(Bot, this, place, true, currentTime);
    }
}
```

```csharp
// modded-multithread/SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs
// ref: EnemyHearing.cs:137-146 — 3º call site (som), achado da review 01/PA-01-01:
// faltava neste caminho na primeira versão da spec; sem este ajuste o build quebra
// (assinatura de ReportEnemyPosition muda em §3.1/§5)
public EnemyPlace UpdateHeardPosition(SAINHearingReport report, float currentTime)
{
    EnemyPlace place = Enemy.KnownPlaces.UpdatePersonalHeardPosition(report, currentTime);
    if (report.shallReportToSquad && place != null && _nextReportHeardTime < currentTime)
    {
        _nextReportHeardTime = currentTime + REPORT_HEARD_FREQUENCY;
        Bot.Squad?.SquadInfo?.ReportEnemyPosition(Bot, Enemy, place, false, currentTime);
    }
    return place;
}
```

```csharp
// modded-multithread/SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs
// ref: EnemyKnownPlaces.cs:255-274, :293-318, :153-162 — distinguir update de esquadrão de update pessoal

public float TimeLastSquadPositionUpdate { get; private set; } = -1000f;
public float TimeSinceSquadPositionUpdated
{
    get { return Time.time - TimeLastSquadPositionUpdate; }
}

public void UpdateSquadSeenPlace(EnemyPlace memberPlace, float currentTime)
{
    if (Enemy.IsVisible)
    {
        return;
    }
    if (LastSquadSeenPlace == null)
    {
        LastSquadSeenPlace = new EnemyPlace(_placeData, memberPlace.Position, true, EEnemyPlaceType.Vision, null)
        {
            HasSeenSquad = true,
        };
        AllEnemyPlaces.Add(LastSquadSeenPlace);
    }
    else
    {
        LastSquadSeenPlace.UpdatePosition(memberPlace.Position);
    }
    TimeLastSquadPositionUpdate = currentTime;
    SetLastKnown(LastSquadSeenPlace, currentTime);
}

public void UpdateSquadHeardPlace(EnemyPlace memberPlace, float currentTime)
{
    if (Enemy.IsVisible)
    {
        return;
    }

    if (LastSquadHeardPlace != null)
    {
        LastSquadHeardPlace.IsDanger = memberPlace.IsDanger;
        LastSquadHeardPlace.SoundType = memberPlace.SoundType;
        LastSquadHeardPlace.UpdatePosition(memberPlace.Position);
    }
    else
    {
        LastSquadHeardPlace = new EnemyPlace(
            _placeData,
            memberPlace.Position,
            memberPlace.IsDanger,
            memberPlace.PlaceType,
            memberPlace.SoundType
        );
        AllEnemyPlaces.Add(LastSquadHeardPlace);
    }
    TimeLastSquadPositionUpdate = currentTime;
    SetLastKnown(LastSquadHeardPlace, currentTime);
}

// ref: EnemyKnownPlaces.cs:153-162 — método inteiro, com a nova linha já inserida
// (review PA-01-07: versão anterior mostrava só um comentário-instrução)
private void clearAllPlaces()
{
    AllEnemyPlaces.Clear();
    LastSeenPlace = null;
    LastHeardPlace = null;
    LastSquadSeenPlace = null;
    LastSquadHeardPlace = null;
    LastKnownPlace = null;
    TimeLastKnownUpdated = -1000f;
    TimeLastSquadPositionUpdate = -1000f;
}
```

```csharp
// modded-multithread/SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs
// ref: SAINBotSuppressClass.cs:276-292 — preserva Seen/ShotAtMe/ShotMe EXATAMENTE como hoje
// (marcador de review "fogo de retorno sem ver o atirador" NÃO decidido nesta spec — não tocar)
// Adiciona só o 4º branch, formalizando a Exceção de supressão da spec funcional.
private bool CanSuppressEnemy(Enemy Enemy)
{
    if (Enemy.Seen && Enemy.TimeSinceSeen <= TimeSinceSeenToSuppress)
    {
        return true;
    }
    var status = Enemy.Status;
    if (status.ShotAtMe && Time.time - status.TimeLastShotAtMe <= TimeSinceShotAtToSuppress)
    {
        return true;
    }
    if (status.ShotMe && Time.time - status.TimeLastShotMe <= TimeSinceShotToSuppress)
    {
        return true;
    }
    // ref: PA — novo branch, formaliza a "Exceção — fogo de supressão pra apoiar o
    // avanço do esquadrão" da spec funcional 01-spec.md. Só vale enquanto o esquadrão
    // segue relatando (janela renovável). Independente dos branches acima (união
    // lógica, não exclusiva) — review PA-01-04: exigir "!Enemy.Seen" sub-entregaria a
    // Exceção pra qualquer bot que já tenha visto o inimigo uma vez, há muito tempo.
    if (Enemy.KnownPlaces.TimeSinceSquadPositionUpdated <= TimeSinceSquadReportToSuppress)
    {
        return true;
    }
    return false;
}

public float TimeSinceSquadReportToSuppress
{
    get { return Bot.Info.PersonalitySettings.General.TimeSinceSquadReportToSuppress; }
}

// UpdateSuppressionVector (:80-95) — adiciona jitter angular, mesmo padrão do
// BlindFireController.TryShoot (BlindFireController.cs:121-127), pra que "Suppress"
// deixe de ser tiro preciso e passe a ser fogo em área de verdade.
// Review PA-01-05: o jitter é recalculado só a cada _nextSuppressionJitterTime (não
// todo tick), igual ao throttle _nextUpdateAimTargetTime do BlindFireController
// (BlindFireController.cs:117-119) — evita a mira "vibrar" a cada frame.
private void UpdateSuppressionVector()
{
    Enemy enemy = EnemyBeingSuppressed;
    if (enemy == null)
    {
        ResetSuppressing();
        return;
    }
    var suppressionTarget = enemy.SuppressionTarget;
    if (suppressionTarget == null)
    {
        ResetSuppressing();
        return;
    }

    if (_nextSuppressionJitterTime < Time.time || _cachedJitteredShootPosition == Vector3.zero)
    {
        _nextSuppressionJitterTime = Time.time + 1.5f;
        Vector3 firePort = Bot.Transform.WeaponData.FirePort;
        Vector3 direction = suppressionTarget.Value - firePort;
        float spreadAngle = Bot.Info.PersonalitySettings.General.SuppressionSpreadAngle;
        Vector3 jitteredDirection = Vector.Rotate(
            direction,
            Vector.RandomRange(spreadAngle),
            Vector.RandomRange(spreadAngle),
            Vector.RandomRange(spreadAngle)
        );
        _cachedJitteredShootPosition = firePort + jitteredDirection;
    }
    Bot.ManualShoot.ShootPosition = _cachedJitteredShootPosition;
}

private float _nextSuppressionJitterTime;
private Vector3 _cachedJitteredShootPosition;

// ref: SAINBotSuppressClass.cs:315-329 — ResetSuppressing() existente. Adicionar as
// 2 linhas abaixo dentro do corpo já existente, senão um novo alvo de supressão
// reusaria por até 1.5s o ponto cacheado do alvo/posição ANTERIOR.
public void ResetSuppressing()
{
    if (EnemyBeingSuppressed != null)
    {
        EnemyBeingSuppressed.Status.EnemyIsSuppressed = false;
        LastSuppressedEnemy = EnemyBeingSuppressed;
        EnemyBeingSuppressed = null;
    }
    SuppressingTarget = false;
    Bot.ManualShoot.Reset();
    _suppressTime = 0;
    _nextSuppressionJitterTime = 0;
    _cachedJitteredShootPosition = Vector3.zero;
}
```

```csharp
// modded-multithread/SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs
// ref: ManualShootClass.cs:108-114 — reativa o early-return desativado
public bool CanShoot(bool checkFF = true)
{
    if (checkFF && !Bot.FriendlyFire.ClearShot)
    {
        BotOwner.ShootData.EndShoot();
        return false;
    }
    BotWeaponManager weaponManager = BotOwner.WeaponManager;
    if (weaponManager.IsMelee)
    {
        return false;
    }
    if (!weaponManager.IsWeaponReady)
    {
        return false;
    }
    if (weaponManager.Reload.Reloading)
    {
        return false;
    }
    if (!BotOwner.ShootData.CanShootByState)
    {
        return false;
    }
    if (!weaponManager.HaveBullets)
    {
        return false;
    }
    return true;
}
```

```csharp
// modded-multithread/SAIN/SAINEnum.cs
// ref: SAINEnum.cs:34-39
public enum FriendlyFireStatus
{
    None,
    FriendlyBlock,
    ObstructedBlock,
    Clear,
}
```

```csharp
// modded-multithread/SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs
// ref: SAINFriendlyFireClass.cs:9-12 — ClearShot passa a ser positivo (None ou Clear)
public bool ClearShot
{
    get { return FriendlyFireStatus == FriendlyFireStatus.None || FriendlyFireStatus == FriendlyFireStatus.Clear; }
}

// Review PA-01-02: o raycast de terreno NÃO fica dentro de CheckFriendlyFire — esse
// método só é chamado quando members.Count > 1 (ver os 2 early-returns abaixo, já
// existentes e citados em §2/pista #2), então um bot solo nunca o alcançaria e
// continuaria sem qualquer checagem de obstrução. O raycast de terreno entra nas DUAS
// sobrecargas de CheckFriendlyFireStatus, ANTES do gate de tamanho de esquadrão —
// roda pra qualquer bot, com ou sem squad.
public bool UpdateFriendlyFireStatus(Vector3 target, Vector3 weaponFirePort, Vector3 weaponPointDirection, BotComponent bot)
{
    FriendlyFireStatus = CheckFriendlyFireStatus(target, weaponFirePort, weaponPointDirection, bot);
    return FriendlyFireStatus != FriendlyFireStatus.FriendlyBlock && FriendlyFireStatus != FriendlyFireStatus.ObstructedBlock;
}

public bool UpdateFriendlyFireStatus(float distance, Vector3 weaponFirePort, Vector3 weaponPointDirection, BotComponent bot)
{
    FriendlyFireStatus = CheckFriendlyFireStatus(distance, weaponFirePort, weaponPointDirection, bot);
    return FriendlyFireStatus != FriendlyFireStatus.FriendlyBlock && FriendlyFireStatus != FriendlyFireStatus.ObstructedBlock;
}

// ref: SAINFriendlyFireClass.cs:44-57 — reusa a MESMA layer mask já usada por
// BlindFireController.checkBlindFire (BlindFireController.cs:177) e por
// EnemyPathVisibilityRaycastJob (:37) — não introduz conceito novo de colisão no mod.
public static FriendlyFireStatus CheckFriendlyFireStatus(
    float distance,
    Vector3 weaponFirePort,
    Vector3 weaponPointDirection,
    BotComponent bot
)
{
    if (Physics.Raycast(weaponFirePort, weaponPointDirection, distance, LayerMaskClass.HighPolyWithTerrainMask))
    {
        return FriendlyFireStatus.ObstructedBlock;
    }
    var members = bot.Squad?.Members;
    if (members == null || members.Count <= 1)
    {
        return FriendlyFireStatus.None;
    }
    return CheckFriendlyFire(weaponFirePort, distance, weaponPointDirection, bot);
}

// ref: SAINFriendlyFireClass.cs:59-72
public static FriendlyFireStatus CheckFriendlyFireStatus(
    Vector3 target,
    Vector3 weaponFirePort,
    Vector3 weaponPointDirection,
    BotComponent bot
)
{
    float distance = (weaponFirePort - target).magnitude;
    if (Physics.Raycast(weaponFirePort, weaponPointDirection, distance, LayerMaskClass.HighPolyWithTerrainMask))
    {
        return FriendlyFireStatus.ObstructedBlock;
    }
    var members = bot.Squad?.Members;
    if (members == null || members.Count <= 1)
    {
        return FriendlyFireStatus.None;
    }
    return CheckFriendlyFire(weaponFirePort, distance, weaponPointDirection, bot);
}

// ref: SAINFriendlyFireClass.cs:76-131 — sem mudanças além do que já existe hoje;
// continua cuidando só de fogo amigo (PlayerMask), o terreno já foi checado acima.
public static FriendlyFireStatus CheckFriendlyFire(
    Vector3 weaponFirePort,
    float distance,
    Vector3 weaponPointDirection,
    BotComponent bot
)
{
    const float sphereCastRadius = 0.2f;
    int count = Physics.SphereCastNonAlloc(
        weaponFirePort,
        sphereCastRadius,
        weaponPointDirection,
        _friendlyFireHitBuffer,
        distance,
        LayerMaskClass.PlayerMask
    );

    if (count == 0)
    {
        return FriendlyFireStatus.None;
    }

    var gameWorld = GameWorldComponent.Instance?.GameWorld;
    if (gameWorld == null)
    {
        return FriendlyFireStatus.None;
    }

    for (int i = 0; i < count; i++)
    {
        var collider = _friendlyFireHitBuffer[i].collider;
        if (collider == null)
        {
            continue;
        }

        Player player = gameWorld.GetPlayerByCollider(collider);
        if (player == null)
        {
            continue;
        }

        if (player.ProfileId == bot.ProfileId)
        {
            continue;
        }

        if (bot == null || bot.EnemyController?.IsPlayerAnEnemy(player.ProfileId) == false)
        {
            return FriendlyFireStatus.FriendlyBlock;
        }
    }
    return FriendlyFireStatus.Clear;
}
```

```csharp
// modded-multithread/SAIN/Components/BotComponentSpace/Classes/EnemyClasses/EnemyKnownChecker.cs
// ref: EnemyKnownChecker.cs:39-81 — novo branch de desengajamento (spec funcional:
// "Bots que perdem contato visual por 20s, e cujo esquadrão para de atualizar, se
// desengajam"). Preserva o forgetEnemyTime existente para quem JÁ teve contato pessoal.
// Review PA-01-03: a guarda usa RECÊNCIA (TimeSinceSeen / TimeLastShotAtMe /
// TimeLastShotMe comparados contra disengageTime), não os booleanos permanentes
// Enemy.Seen/ShotAtMe/ShotMe — senão o branch nunca dispararia para dois bots que
// tiveram um contato real breve e depois seguem só se metralhando via ShotAtMe/ShotMe
// (o cenário central do bug relatado), já que esses booleanos ficam "true" pra sempre.
private bool ShallKnowEnemy(float currentTime, float forgetEnemyTime, bool searching)
{
    if (!Enemy.IsEnemyActive(Enemy))
    {
        return false;
    }

    var places = Enemy.KnownPlaces;
    if (places.LastKnownPlace == null)
    {
        return false;
    }

    float timeSinceUpdate = currentTime - places.TimeLastKnownUpdated;

    if (timeSinceUpdate > LAST_KNOWN_TIME_UPDATE_UPPER_LIMIT)
    {
        return false;
    }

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

    if (searching && BotIsSearchingForMe())
    {
        return true;
    }

    return false;
}
```

```csharp
// modded-multithread/SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs
// ref: PersonalityGeneralSettings.cs:87-97 — mesmo padrão de TimeSinceSeenToSuppress
[Category("Enemy Suppression")]
[Description(
    "Por quanto tempo, após o último relato de posição do esquadrão, um bot pode continuar "
        + "dando fogo de supressão numa posição que ele mesmo nunca confirmou visualmente. "
        + "Cada novo relato renova essa janela."
)]
[MinMax(0f, 30f, 10f)]
public float TimeSinceSquadReportToSuppress = 5f;

[Category("Enemy Suppression")]
[Description("Espalhamento angular (graus) aplicado ao fogo de supressão, para que não seja tiro preciso.")]
[MinMax(0f, 15f, 10f)]
public float SuppressionSpreadAngle = 3f;

[Category("General")]
[Description(
    "Tempo sem contato visual próprio E sem atualização de posição do esquadrão antes de um "
        + "bot desistir de tratar o alvo como inimigo ativo travado."
)]
[MinMax(0f, 120f, 10f)]
public float DisengageWithoutContactTime = 20f;
```

## 6. Fluxo de dados

```
[A] Bot-A vê/ouve Bot-B          EnemyVisionClass.UpdateVisibleState (:150/:157) — visão
                                  ou EnemyHearing.UpdateHeardPosition (:137) — som
        │                         chama Enemy.UpdateCurrentEnemyPos/UpdateLastSeenPosition (visão)
        │                         ou Squad.ReportEnemyPosition direto (som)
        ▼
[B] Enemy.UpdateCurrentEnemyPos/UpdateLastSeenPosition    Enemy.cs:620-641 (visão)
        │  chama Bot.Squad.SquadInfo.ReportEnemyPosition(fromBot=Bot-A, ...) — 3 call
        │  sites no total, incl. EnemyHearing.cs:143 (som) — todos atualizados em §3.2
        ▼
[C] Squad.ReportEnemyPosition                             Squad.cs:88 (após fix: §3.1)
        │  🔒 NOVO: isInCommunicationRange(Bot-A, membro)? senão, membro nem recebe
        │  passa: membro.EnemyController.GetEnemy(...).EnemyPositionReported(place, seen, t)
        ▼
[D] Enemy.EnemyPositionReported (do lado do Bot-C, membro do esquadrão)   Enemy.cs:643
        │  chama KnownPlaces.UpdateSquadSeenPlace/UpdateSquadHeardPlace
        ▼
[E] EnemyKnownPlaces.UpdateSquadSeenPlace/UpdateSquadHeardPlace           EnemyKnownPlaces.cs:255/:293 (após fix: §3.3)
        │  🔒 NOVO: TimeLastSquadPositionUpdate = currentTime (rastreado separado de contato pessoal)
        │  SetLastKnown(place, t) → LastKnownPlace, TimeLastKnownUpdated
        ▼
[F] Enemy.SuppressionTarget (Bot-C)                        Enemy.cs:182 — ponto raycast-visível
        │  via EnemyPathVisibilityRaycastJob (terrain-aware, já correto)
        ▼
[G] SquadDecisionClass.shallSuppressEnemy → ESquadDecision.Suppress       SquadDecisionClass.cs:167
        ▼
[H] SAINBotSuppressClass.TrySuppressAnyEnemy → CanSuppressEnemy           SAINBotSuppressClass.cs:276 (após fix: §3.4)
        │  🔒 NOVO branch: !Seen && TimeSinceSquadPositionUpdated <= 5s → elegível
        ▼
[I] SuppressPosition → UpdateSuppressionVector                            SAINBotSuppressClass.cs:80/:294 (após fix: §3.5)
        │  🔒 NOVO: jitter angular — deixa de ser tiro preciso
        ▼
[J] ManualShootClass.TryShoot → CanShoot                                  ManualShootClass.cs:68/:108 (após fix: §3.6)
        │  🔒 NOVO: clean-shot early-return reativado
        ▼
[K] SAINFriendlyFireClass.CheckFriendlyFireStatus                         SAINFriendlyFireClass.cs:44/:59 (após fix: §3.7)
        │  🔒 NOVO: raycast contra HighPolyWithTerrainMask ANTES do gate de squad.Count
        │  → ObstructedBlock (roda pra bot solo também, não só com esquadrão)
        ▼
[L] BotOwner.ShootData.Shoot() — dispara (ou não, se qualquer 🔒 acima bloquear)

[M] (paralelo, todo tick) EnemyKnownChecker.ShallKnowEnemy                 EnemyKnownChecker.cs:39 (após fix: §3.9)
        │  🔒 NOVO: sem Seen/ShotAtMe/ShotMe e sem relato fresco por 20s → Enemy.EnemyKnown = false
        ▼
        Bot-C desengaja (Enemy removido de KnownEnemies pelo ciclo normal do EnemyController)
```

## 7. Riscos e dependências

- **`SAINBotSuppressClass.CanSuppressEnemy` — branches `ShotAtMe`/`ShotMe` intencionalmente não tocados.** A spec funcional ainda tem um marcador `<!-- review: -->` não resolvido sobre se isso deveria ser permitido/limitado. Esta spec não inventa essa decisão — o novo branch (§3.4) é aditivo, não substitui os existentes.
- **`Squad.OnMemberHeardEnemy`** ([Squad.cs:219](../../modded-multithread/SAIN/Classes/BotManager/Squad.cs#L219)) é um caminho de compartilhamento de informação **paralelo** a `ReportEnemyPosition`, usado para sons/pontos de busca (`AddPointToSearch`/`AddPlaceForCheck`). Não foi auditado nesta spec (fora do escopo das 5 pistas técnicas originais) — se também carecer de checagem de alcance, é candidato a um item de backlog futuro, não desta correção.
- **`FriendlyFireStatus.ObstructedBlock` é um valor novo no enum.** Único consumidor confirmado é `ClearShot` (grep completo em `modded-multithread/`, nenhum outro `switch`/comparação direta contra `FriendlyBlock` encontrado) — mudança de baixo risco, mas reconfirmar com `grep -r "FriendlyFireStatus\."` durante `/code-mod` antes de finalizar, caso algum patch externo (outro mod) dependa do valor numérico do enum via reflection.
- **Compatibilidade com outros mods:** nenhuma assinatura pública alterada exceto `Squad.ReportEnemyPosition` (novo parâmetro `fromBot` — método é `public`, mudança de assinatura é breaking). Confirmar via `docs/technical/spt-antipatterns.md` AP-05/checklist de API pública se algum mod externo (FIKA, TRL-*) chama esse método diretamente — não encontrado nesta investigação, mas `/code-review` deve reconfirmar com grep no restante do repo.
- **Ordem de inicialização:** nenhuma — todas as mudanças são leitura/escrita de estado já existente por tick, sem novo hook de lifecycle.
- **Performance:** o novo raycast fica em `CheckFriendlyFireStatus` (§3.7 — não em `CheckFriendlyFire`, ver PA-01-02), então agora roda também pra bots solo (`members.Count <= 1`), que antes retornavam `None` sem nenhum raycast. É 1 `Physics.Raycast` simples por chamada de `ManualShootClass.TryShoot`/`CanShoot`, mesma ordem de grandeza do que `BlindFireController.checkBlindFire` já faz no mesmo subsistema; não introduz alocação (sem `new` por chamada). Ainda assim, bots solo passam a pagar um raycast que nunca pagavam — aceitável (é exatamente a checagem que faltava), mas vale observar em `/audit-mod-code --perf` se o volume de bots solo em raids grandes justifica throttling futuro.

## 8. Checklist de implementação

- [x] 3.1 — `Squad.ReportEnemyPosition`: adicionar parâmetro `fromBot`, gate por `isInCommunicationRange` (fail-closed, PA-01-06)
- [x] 3.2 — atualizar os 3 call sites: `Enemy.cs` (`UpdateLastSeenPosition`, `UpdateCurrentEnemyPos`) e `EnemyHearing.cs` (`UpdateHeardPosition`, achado PA-01-01) para passar `Bot`
- [x] 3.3 — `EnemyKnownPlaces`: campo `TimeLastSquadPositionUpdate` + propriedade `TimeSinceSquadPositionUpdated`; resetar em `clearAllPlaces` (stub completo, PA-01-07)
- [x] 3.4 — `SAINBotSuppressClass.CanSuppressEnemy`: novo branch de relato de esquadrão (5s renovável), sem exigir `!Enemy.Seen` (PA-01-04)
- [x] 3.5 — `SAINBotSuppressClass.UpdateSuppressionVector`: jitter angular com throttle de 1.5s (PA-01-05); resetar cache em `ResetSuppressing`
- [x] 3.6 — `ManualShootClass.CanShoot`: reativar early-return
- [x] 3.7 — `SAINFriendlyFireClass`: raycast de terreno nas DUAS sobrecargas de `CheckFriendlyFireStatus`, antes do gate `members.Count <= 1` (PA-01-02 — cobre bot solo); `UpdateFriendlyFireStatus` também passa a checar `ObstructedBlock`
- [x] 3.8 — `SAINEnum.FriendlyFireStatus`: novo valor `ObstructedBlock`; `ClearShot` positivo
- [x] 3.9 — `EnemyKnownChecker.ShallKnowEnemy`: branch de desengajamento por RECÊNCIA (não pelos booleanos permanentes `Seen`/`ShotAtMe`/`ShotMe`, PA-01-03)
- [x] 3.10 — `PersonalityGeneralSettings.cs`: 5 novas propriedades no total (3 de §1-9 + `BlindSuppressionSpreadAngle`/`PersonalThreatFlyByDistance` de §10)
- [x] Atualizar `mods/SAIN/PROPRIEDADES.md` com as novas propriedades (repo-workflow-best-practices §7)
- [x] Callers de `ReportEnemyPosition` fora de `Enemy.cs` — confirmado via grep na review 01: 3 call sites totais (2 em `Enemy.cs`, 1 em `EnemyHearing.cs`), todos cobertos em §3.2/§5
- [x] Confirmar com `grep -r "FriendlyFireStatus\."` que nenhum consumidor externo depende do valor numérico do enum — reconfirmado no `/code-mod`, só o próprio arquivo usa
- [x] §10.1 — `EnemyDecisionClass.GetDecision`: checagem de roteamento pra `SeekCover` (`!Enemy.Seen && Enemy.Status.PersonalThreat` recente), excluindo inimigo já conhecido (PA-02-01)
- [x] §10.1 — `SAINEnemyStatus.cs`: novo sinal `PersonalThreat`/`TimeLastPersonalThreat`/`RegisterPersonalThreat()`, distinto de `ShotAtMe`/`ShotMe`
- [x] §10.1 — `SAINHearingSensorClass.cs`: `PersonalThreatFlyByDistance` cablado nos dois caminhos (som e trajetória)
- [x] CR-01-02 (code review 01) — dispersão diferenciada por caso foi tentada e **revertida**: a posição mais dispersa não era consumida em nenhum lugar da reação pessoal (roteamento/espalhamento usam `Enemy.SuppressionTarget`/`LastKnownPosition`, não essa variável local) e só degradava `Bot.Memory.SetUnderFire`/`Squad.AddPointToSearch` pra usos não relacionados. `ReactToBulletFlyBy` volta a usar `CalcRandomizedPosition(sound, 1f)`, igual ao caminho de som audível.
- [x] §10.1 — `SAINBotSuppressClass.UpdateSuppressionVector`: seleciona `BlindSuppressionSpreadAngle` vs `SuppressionSpreadAngle` conforme `PersonalThreat`
- [x] §10.5 — `SquadDecisionClass.shallSuppressEnemy`: gate estendido de `Retreat`-only pra também aceitar `SeekCover`
- [x] §10.5 — repasse da estimativa pro esquadrão: **achado durante o `/code-mod`** — já acontecia sem mudança nenhuma (`AddPointToSearch` → `AddPlaceForCheck` → `EnemyHearing.SetHeard` → `UpdateHeardPosition` já chama `ReportEnemyPosition`); nenhum código novo necessário aqui
- [x] §10.3.2 (parcial) — `SeekCoverAction.setLean`: timer 1-5s pra ameaça pessoal; para de atirar de vez ao chegar na cobertura (`OnSteeringTicked`)
- [ ] §10.3.2 (pendente, não implementado) — "raio de checagem crescente de 50m por tentativa": sem encaixe direto no mecanismo de inclinação real (que opera a curta distância sobre `VisiblePathPoint`, ~12m); deixado como item pendente pra um `06-fix` futuro em vez de inventado — ver nota inline em `SeekCoverAction.cs`
- [ ] PA-02-04 (pendente) — ler `SAINCoverClass.CheckStartRun`/`_startRunCoverTimer` por completo e confirmar/ajustar se a fase de "tiro desesperado andando" tem duração perceptível
- [ ] Validar em raid: 2 bots sem LOS real (bloqueados por construção) não trocam tiro preciso mesmo após contato breve inicial
- [ ] Validar em raid: bot SOLO (sem esquadrão) também não atira através de obstáculo sólido
- [ ] Validar em raid: supressão em área ainda ajuda avanço do esquadrão (não foi eliminada, só imprecisa + com janela) e a mira não "vibra" a cada frame
- [ ] Validar em raid: bots se desengajam ~20s depois de perder contato E o esquadrão parar de atualizar, mesmo quando já tiveram contato real breve antes (cenário central do bug)
- [ ] Validar em raid: bot atingido/quase atingido sem ver o atirador vai pra cobertura do lado certo, atira torto andando, para de atirar ao sprintar, e fica inclinando ao chegar
- [ ] Validar em raid: parceiro dá supressão de apoio pra quem está correndo pra cobertura (Caso C)

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start/stop hooks idempotentes — AP-01 | N/A | Não há novo recurso raid-scoped (`GameObject`, `CancellationTokenSource`, coroutine). Todos os campos novos (`TimeLastSquadPositionUpdate` etc.) são `float` simples, já limpos pelo `Dispose()`/`clearAllPlaces()` existentes de `EnemyKnownPlaces.cs:132-143`/`:153-162`. |
| 2 | Filtro MainPlayer/Fika em patch que reage a ação de player — AP-02 | N/A | Decisão de IA bot-a-bot; nenhum dos métodos tocados distingue `IsYourPlayer`/humano hoje (confirmado por leitura completa de cada método), e a correção preserva essa uniformidade — funciona igual para bot-vs-bot e bot-vs-humano, conforme critério Fika da spec funcional. |
| 3 | Alvos virtuais: todos os overrides auditados — AP-03 | N/A | Nenhum método `virtual`/`abstract` sendo interceptado; edições diretas em métodos concretos do próprio mod, sem Harmony. |
| 4 | Mudança de estado via API canônica; side-effects mapeados — AP-04 | ✅ | Todas as mudanças usam a própria API interna do SAIN (`SetLastKnown`, `ManualShoot.TryShoot`, etc.), já canônica para este subsistema — nenhum campo privado do EFT sendo escrito diretamente. |
| 5 | Estado entre raids: raid1→raid2, alt-F4/morte/MIA | ✅ | Novos campos vivem em `EnemyKnownPlaces`/`Enemy`, objetos por-raid já destruídos/limpos junto com `EnemyController`/`Squad` no fim de raid (`Squad.Dispose()`, `Squad.cs:477-509`, já limpa `Members`/`MemberInfos`/eventos). Nenhum novo estado `static`. |
| 6 | Semântica/defaults/faixas de cada Preset sem ambiguidade — AP-05 | ✅ | §4 — 3 propriedades com `[Category]`, `[Description]` em pt-BR, `[MinMax]`, default explícito, seguindo o padrão exato de `TimeSinceSeenToSuppress`. |
| 7 | Reentry-guard em método re-invocado — AP-07 | N/A | Nenhum método patcheado chamando a si mesmo/original. |
| 8 | Flags/caches revalidados após troca de contexto — AP-08 | ✅ | `TimeLastSquadPositionUpdate` é resetado em `clearAllPlaces()` (chamado quando `OnEnemyKnownChanged(false, ...)`, i.e. o inimigo é esquecido) — não sobrevive a uma troca de "conhecimento" do inimigo. `_cachedJitteredShootPosition`/`_nextSuppressionJitterTime` (§3.5, review PA-01-05) são resetados em `ResetSuppressing()` — não sobrevivem a uma troca de alvo/posição de supressão. |
| 9 | Todo patch-point reconfirmado no `.cs` atual (não só recon) — AP-09 | ✅ | Todas as 10 linhas de §3 e as 5 pistas técnicas de §2 foram lidas diretamente do arquivo atual nesta sessão (não vêm de grafo nem de suposição); não há tipo ofuscado envolvido (código 100% do mod). |
| 10 | Skill EFT como lever confirmada não-inerte — AP-10 | N/A | Não aplicável — feature não usa o sistema de Skills do EFT. |
| 11 | Pacote FIKA próprio (`INetSerializable`) — AP-11 | N/A | Nenhum pacote de rede novo. A simulação de IA do SAIN roda independentemente em cada peer/headless (arquitetura já existente, não alterada por este item). |

## 10. Adendo (2026-09-24, revisado 2026-09-25) — Reação pessoal a tiro sem confirmação visual

> Cobre a expansão da spec funcional (ver Histórico de `01-spec.md`) que formaliza como o bot reage ao ser atingido/quase atingido sem ver quem atirou. **Revisão 2026-09-25:** os antigos "Caso A" (som audível) e "Caso B" (sem direção pelo som) foram **unificados** depois de uma discussão de doutrina de combate real — cobertura é sempre a prioridade imediata nos dois, nunca existe uma fase de "olhar antes de se abrigar". A peça de maior risco da versão anterior (varredura andando em círculos crescentes) foi **descartada** por não ser realista (nenhum soldado sai andando 100m a descoberto pra procurar quem está atirando nele) e substituída por um ciclo de inclinação a partir da cobertura, que reaproveita muito mais infraestrutura já existente. **Risco geral desta versão é bem menor que a anterior** — ainda assim, pede uma rodada própria de `/review-technical-spec` antes do `/code-mod` (não se beneficia da review 01, que cobriu só §1-9).

### 10.1 Infraestrutura já existente confirmada (nada disto precisa ser criado — só conectado ao novo gatilho)

| Mecanismo | Onde | O que já faz hoje |
|---|---|---|
| "Ouvi o disparo" (direção conhecida) | [`SAINHearingSensorClass.ReactToHeardSound`](../../modded-multithread/SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs#L64), gate em [`HearingAnalysisClass.CheckIfSoundHeard`](../../modded-multithread/SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs#L12) | Propagação real de som do disparo (reduzida por silenciador/distância/ambiente); se percebido, calcula posição estimada. Já registra o atirador como um `Enemy` real via `Bot.EnemyController.CheckAddEnemy(...)` — não é anônimo (chamada exata: [`HearingInputClass.cs:110`](../../modded-multithread/SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs#L110), review PA-02-03) |
| "Não ouvi, mas a bala passou perto" (direção por trajetória) | [`HearingInputClass.OnBulletFlyBy`](../../modded-multithread/SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs#L56), evento **nativo** do EFT (`PlayerComponent.OnBulletFlyBy`) → [`SAINHearingSensorClass.ReactToBulletFlyBy`](../../modded-multithread/SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs#L51) | Dispara com a posição REAL da bala (`Bullet.CurrentPosition`), independente de som — funciona mesmo com supressor/distância. Mesma linha (`:59`) também já registra o atirador como `Enemy` real (`CheckAddEnemy`). **Review PA-02-02:** o "sob fogo" nativo (`ReactToBulletFlyBy`'s `underFire`) usa `MindSettings.MaxUnderFireDistance` (2m default, [MindSettings.cs:122](../../modded-multithread/SAIN/Preset/GlobalSettings/Categories/MindSettings.cs#L122)) — valor global já consumido por 6 outros lugares do mod (`SteerPriorityClass.cs:98`, `MoveToEngageAction.cs:63`, `GroupTalk.cs:850`, `SAINBotTalkClass.cs:278`, `EnemyGainSightClass.cs:139`, `DoorOpener.cs:389`). Pra não alterar percepção nesses 6 lugares (fora de escopo, ver `01-spec.md`), este item usa seu PRÓPRIO raio (`PersonalThreatFlyByDistance`, §10.3.3) — a distância de flyby que dispara `Bot.Memory.SetUnderFire`/`ShotAtMe` nativo continua 2m sem mudança; a checagem NOVA e adicional deste item compara `ProjectionPointDistance` contra `PersonalThreatFlyByDistance` de forma independente, só pra decidir se ESTA reação (cobertura+tiro desesperado+inclinação) dispara, sem tocar o gatilho nativo existente |
| Posição estimada já é imprecisa nos dois casos | `HearingDispersionClass.CalcRandomizedPosition` (chamado nos dois métodos acima) | Já aplica dispersão/erro — só falta calibrar o erro do caso "trajetória" pra ser bem maior que o do caso "som", pra nunca virar um "GPS do atirador" |
| **`SeekCoverAction` já faz cobertura + tiro-enquanto-desloca + inclinação repetida, como um pacote só** | [`SeekCoverAction.cs`](../../modded-multithread/SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs) | **Achado principal desta revisão.** `Update`/`OnSteeringTicked` já chamam `Bot.Cover.UpdateCover(enemy)` (cobertura relativa ao `Enemy` atual — o próprio sistema de cobertura já é construído em torno de bloquear a linha de visão de um inimigo, não é "cobertura qualquer") **e** `Bot.Suppression.TrySuppressAnyEnemy(enemy, KnownEnemies)` (:52 — a mesma supressão com jitter já aprovada em §3.5, que já para sozinha durante sprint) **e** `checkSetLean()` (:64-89, usa `FindLeanFromBlindCornerAngle`, com temporizador aleatório já existente). Ou seja: se o `Enemy` criado por `ReactToHeardSound`/`ReactToBulletFlyBy` virar o `Bot.GoalEnemy`, o resto do fluxo (cobertura do lado certo, tiro desesperado enquanto anda, silêncio ao sprintar, inclinação repetida) **já acontece sozinho**, sem código novo |
| `Retreat` e `SeekCover` já executam a MESMA action | [`CombatSoloLayer.cs:43-55`](../../modded-multithread/SAIN/Layers/Combat/Solo/CombatSoloLayer.cs#L43) | Os dois `case` do switch retornam `new Action(typeof(SeekCoverAction), ...)` — confirma que estender `shallSuppressEnemy` (§10.5) de `Retreat` pra também aceitar `SeekCover` não introduz uma ação nova, só amplia quando a MESMA ação já reconhecida é considerada |
| Cobertura do lado protegido em relação a uma direção específica (não só a um `Enemy`) | [`SAINCoverClass.FindPointInDirection(direction, dotThreshold, minDistance)`](../../modded-multithread/SAIN/Classes/Bot/SAINCoverClass.cs#L339) | Helper especializado (usado hoje só por `MoveToEngageAction.cs:56`) pra quando se quer cobertura relativa a uma DIREÇÃO bruta, não a um `Enemy`. Alternativa/complemento ao `UpdateCover(enemy)` genérico da linha acima — útil caso o `Enemy` sintético não seja o caminho escolhido |
| Inclinar repetidamente com espera entre tentativas | [`LeanClass`](../../modded-multithread/SAIN/Classes/Bot/Mover/LeanClass.cs)/`SeekCoverAction.setLean` | Já tem o padrão de temporizador aleatório entre tentativas de lean (hoje 0.5-2s) — só precisa mudar a faixa pra 1-5s e ligar ao crescimento de raio (§10.3) |
| Alcance de comunicação do esquadrão | [`HearingSettings.MaxRangeToReportEnemyActionNoHeadset`](../../modded-multithread/SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs#L492) = **50f** (sem fone de ouvido) | Resolve a pendência de "alcance de comunicação plausível" da spec funcional — reusado sem mudança, já usado por `isInCommunicationRange` |
| Tiro "as cegas" impreciso | Jitter de supressão já aprovado nesta spec (§3.5) | Mecanismo pronto — só precisa de uma constante de espalhamento própria, bem mais larga, pra este gatilho |

### 10.2 Estratégia (fluxo unificado — reaproveitando `SeekCoverAction` quase inteiro)

1. Quando `ReactToHeardSound` ou `ReactToBulletFlyBy` disparam pra um `Enemy` sem `IsVisible`/`Seen` recente, registrar a ameaça pessoal (`RegisterPersonalThreat`). **Atualização pós-code-review (CR-01-02):** a ideia original de usar um multiplicador de dispersão MAIOR pro caminho de trajetória foi tentada e revertida — a posição com dispersão maior não é consumida em nenhum lugar da reação pessoal (o roteamento e o espalhamento do tiro usam `Enemy.SuppressionTarget`/`LastKnownPosition`, alimentados pela dispersão normal, `CalcRandomizedPosition(sound, 1f)`, igual nos dois caminhos) — só degradava `Bot.Memory.SetUnderFire`/`Squad.AddPointToSearch` pra usos não relacionados a este item.
2. **Garantir que esse `Enemy` se torne o `Bot.GoalEnemy` e que a decisão resultante seja `ECombatDecision.SeekCover`.** Este é o único passo genuinamente novo do fluxo principal (ver §10.3.1) — hoje a cascata de `EnemyDecisionClass.GetDecision` pode mandar um inimigo só-ouvido pra `Search` (investigar andando, sem prioridade de cobertura) em vez de `SeekCover`, dependendo da personalidade (`WillSearchFromAudio`). Precisamos de uma checagem que force `SeekCover` especificamente quando o gatilho foi "acabei de ser atingido/quase atingido agora" **e** o bot nunca confirmou esse `Enemy` visualmente (`!Enemy.Seen`, review PA-02-01) — um `Enemy` já conhecido/engajado mantém o fluxo de decisão que já tem hoje (`ShiftCover`/`Freeze`/`Search`), não é substituído por este gatilho novo.
3. A partir daí, **`SeekCoverAction` já faz o resto sem mudança**: escolhe cobertura relativa a esse `Enemy` (item da tabela §10.1), dispara supressão (com a nova constante `BlindSuppressionSpreadAngle`) enquanto se desloca sem sprintar, para de disparar quando sprinta, e ao chegar à cobertura entra no ciclo de inclinação (`checkSetLean`).
4. Ciclo de inclinação com raio crescente: ver §10.3.2.

### 10.3 O que é genuinamente novo (bem menos que nas duas versões anteriores)

1. **Checagem de roteamento pra `SeekCover`.** Adicionar em `EnemyDecisionClass.GetDecision` (ou num ponto equivalente) uma checagem de alta prioridade: se o `Enemy` em avaliação é a fonte de um alerta "fui atingido/quase atingido agora" (ex.: um flag/timestamp recente setado por `ReactToHeardSound`/`ReactToBulletFlyBy` especificamente pra esse caso, distinto de um som qualquer ouvido à distância) **e `!Enemy.Seen`** (review PA-02-01 — exclui inimigo já conhecido/engajado), retornar `ECombatDecision.SeekCover` antes de chegar em `shallSearch`/`shallFreezeAndWait`. **Importante:** não é pra mudar o comportamento de `Search` pra sons genéricos/distantes, nem pra um `Enemy` que o bot já viu antes — só pra este gatilho específico de ameaça pessoal nova.
2. **Ciclo de inclinação com raio crescente**, substituindo a ideia (já descartada nas duas revisões anteriores) de "varredura andando": a cada tentativa de inclinação, o raio de tolerância ao redor da posição estimada cresce em 50m (1ª até 50m, 2ª até 100m, ...), com espera aleatória de 1-5s entre tentativas — reusando o temporizador aleatório que `checkSetLean` já tem, só trocando a faixa e somando o raio crescente como parâmetro extra. Sem disparo durante essas tentativas. Continua até `Enemy.IsVisible` virar verdadeiro (a partir daí o resto da spec, mira real, já cobre o caminho) ou até os 20s de desengajamento já definidos.
3. Constante `BlindSuppressionSpreadAngle` — nova propriedade de Preset, mesmo padrão de `SuppressionSpreadAngle` (§3.10).
4. Multiplicador de dispersão diferenciado por caso (item 1 de §10.2).
5. **Constante `PersonalThreatFlyByDistance`** (review PA-02-02) — nova propriedade de Preset, raio PRÓPRIO deste item pra decidir se uma bala que passou perto conta como "quase atingido" pra fins desta reação, isolado do `MindSettings.MaxUnderFireDistance` global (que continua 2m, intocado, pros outros 6 consumidores existentes). Default proposto: maior que 2m (ex.: 8-10m — a confirmar/tunar em raid), já que "tiro por perto" no sentido da spec funcional é mais largo que o "quase-acerto literal" que o valor nativo cobre.

### 10.4 Riscos e dúvidas abertas

- **Risco geral bem menor que as duas versões anteriores desta spec** — a peça mais arriscada (varredura andando) já tinha sido descartada, e agora a maior parte de "cobertura + tiro + inclinação" nem precisa de código novo, só de garantir que o `Enemy` certo chegue no `SeekCoverAction` já existente.
- **A checagem de roteamento (§10.3.1) precisa de cuidado pra não competir mal com `Search`/combate já em andamento.** Um `Enemy` só-ouvido, sem ameaça pessoal real (ex.: tiro distante entre outros dois jogadores), deve continuar caindo em `Search` como hoje — só o gatilho específico de "eu fui atingido/quase atingido" **e nunca visto** (`!Enemy.Seen`, PA-02-01 já incorporado em §10.2/§10.3.1) deve forçar `SeekCover`. Confirmar exatamente qual sinal usar pra essa distinção durante `/code-mod` (candidatos: `BotOwner.Memory.IsUnderFire`, ou um novo timestamp curto tipo `TimeLastPersonalThreat`).
- **Resolvido (PA-02-02):** o raio de "quase atingido" usa uma constante própria (`PersonalThreatFlyByDistance`, §10.3.5), não o `MindSettings.MaxUnderFireDistance` global — evita efeito colateral nos 6 outros consumidores desse valor.
- `FindLeanFromBlindCornerAngle` hoje recebe um `Enemy` (usa `enemy.VisiblePathPoint`/`VisiblePathPointSignedAngle`) — como o `Enemy` do flyby/hearing já é real (item confirmado em §10.1), isso deve funcionar sem adaptação, mas vale confirmar em teste que `VisiblePathPoint` é calculado corretamente pra um `Enemy` que nunca foi `IsVisible`.
- Confirmar em raid a ordem exata da transição "para de atirar → sprinta" (não deveria haver um frame tentando fazer as duas coisas, mas vale observar).
- Este adendo precisa de uma rodada de `/review-technical-spec` própria antes do `/code-mod` — diferente de §1-9 (já revisadas, 0 bloqueadores).

### 10.4.1 Novas propriedades de Preset introduzidas pelo adendo (mesmo formato de §4)

| Categoria | Nome (EN) | Tipo | Padrão | Faixa (`MinMax`) | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| `Enemy Suppression` | `BlindSuppressionSpreadAngle` | float | `22f` | 10–35 (rounding 10) | "Espalhamento angular (graus) do tiro desesperado que o bot dá ao ser atingido/quase atingido sem ver o atirador — bem mais largo que o espalhamento de supressão de apoio ao esquadrão, pra nunca parecer tiro mirado." |
| `General` | `PersonalThreatFlyByDistance` | float | `8f` | 2–20 (rounding 10) | "Distância de passagem de bala considerada 'tiro por perto' pra esta reação (susto + cobertura), independente do limiar nativo de 'sob fogo' usado em outras partes do mod." |

Valores de referência pra personalidade "Default"; configuráveis por personalidade, mesmo padrão das demais propriedades desta spec. `PersonalThreatFlyByDistance` = 8f é uma proposta inicial (review PA-02-02) — a confirmar/tunar em raid.

### 10.5 Caso C — pedido de apoio em nível de esquadrão (adicionado 2026-09-25)

> Bot sob fogo/supressão prioriza cobertura (mesmo fluxo unificado de §10.2) **e** sinaliza pro esquadrão que precisa de apoio; parceiros dentro do alcance de comunicação (50m sem fone, §10.1) dão supressão na direção estimada enquanto ele corre, cessando quando ele chega ou deixa de ser fonte válida.

**Infraestrutura já existente — este caso é o que mais reaproveita de tudo o que já foi investigado:**

| Mecanismo | Onde | O que já faz hoje |
|---|---|---|
| "Ajudar um membro do esquadrão com supressão" | [`SquadDecisionClass.shallSuppressEnemy`](../../modded-multithread/SAIN/Classes/Bot/Decision/SquadDecisionClass.cs#L167) → `ESquadDecision.Suppress` → `SuppressAction` (já usados/citados em §0 e §7) | **Já existe hoje**, mas só dispara quando `member.Decision.CurrentCombatDecision == ECombatDecision.Retreat` ([:177](../../modded-multithread/SAIN/Classes/Bot/Decision/SquadDecisionClass.cs#L177)) — não cobre `ECombatDecision.SeekCover`, que é o caso pedido aqui (correr pra cobertura, não fugir da raid) |
| Checar quem está em alcance pra "ouvir o pedido" | `isInCommunicationRange` (já adicionado ao vocabulário desta spec em §3.1) | Reusar sem mudança |
| "Avisar o esquadrão que algo mudou" | `Squad.OnMemberDecisionMade` (evento já existente, `Squad.cs:19`, disparado em `memberMadeDecision`) | Já broadcast pro esquadrão toda vez que um membro muda de decisão — inclui a transição para `SeekCover` sob fogo, então o "aviso" em si não precisa de mecanismo novo |
| Imprecisão/janela da supressão de apoio | Jitter (§3.5) + janela renovável de 5s (`TimeSinceSquadReportToSuppress`, §3/§4) | Reusar exatamente como já aprovado — não precisa de propriedade nova |

**O que é novo:**

1. Estender o gate de `shallSuppressEnemy` (linha 177) pra também aceitar `ECombatDecision.SeekCover`, não só `Retreat`.
2. **Repasse da estimativa de ameaça pro esquadrão.** Hoje `shallSuppressEnemy` exige `Bot.GoalEnemy?.SuppressionTarget != null` — ou seja, o membro que VAI DAR cobertura precisa ter, ele mesmo, uma noção de onde está o inimigo. Isso funciona quando o esquadrão já tinha reportado aquele inimigo antes (via `Squad.ReportEnemyPosition`, já corrigido em §3.1), mas não cobre o caso de uma ameaça nova, furtiva ou silenciada, que só o membro atingido percebeu (via `ReactToHeardSound`/`ReactToBulletFlyBy`, §10.1). Pra isso funcionar de ponta a ponta, o membro sob fogo precisa repassar a própria estimativa (a mesma posição/direção estimada de §10.2) pro esquadrão como um pedido de apoio — reaproveitando o padrão já corrigido de `ReportEnemyPosition`/`isInCommunicationRange`, não inventando um canal novo.
3. Parar a supressão de apoio quando o membro alvo chega à cobertura, morre, ou fica inconsciente — reusar o mesmo padrão já usado pra "fonte de informação que não existe mais" (corner case já coberto na spec funcional pra outros casos), aplicado aqui à chegada em `Bot.Cover.CoverInUse`.

**Riscos/dúvidas:** menor risco que o ciclo de inclinação (§10.3.2) — é sobretudo estender um gate existente (`Retreat` → `Retreat` OU `SeekCover`) e criar um pequeno repasse de estimativa, ambos com precedente direto no código (`ReportEnemyPosition` já corrigido é o modelo). Confirmar durante `/code-mod`: se estender o gate de `Retreat` para incluir `SeekCover` não amplia demais o mecanismo original (ex.: um bot recuando por falta de munição, sem estar sob fogo de verdade, também passaria a receber cobertura — provavelmente aceitável, mas vale checar em raid).

## Histórico

| Data | Evento |
|---|---|
| 2026-09-24 | Spec técnica criada via `/create-technical-spec`. Confirmadas as 5 pistas técnicas originais + 2 achados novos (`SquadDecisionClass.shallSuppressEnemy` sem exigir `Seen`; fogo de "Suppress" sem jitter) que fecham a cadeia causal completa do bug. Fechamento recomendado do marcador de review "alcance de comunicação plausível" (infraestrutura já existe, só precisa ser reutilizada). Marcador sobre "fogo de supressão de retorno ao ser atingido" deliberadamente não resolvido — decisão humana pendente. |
| 2026-09-24 | Aplicadas as 7 sugestões da review técnica 01 (todos `[ ]` bloqueadores + não-bloqueadores aceitos): PA-01-01 (3º caller `EnemyHearing.cs:143`, antes ausente), PA-01-02 (raycast de terreno movido pra `CheckFriendlyFireStatus`, antes do gate de squad — agora cobre bot solo), PA-01-03 (desengajamento por recência, não pelos booleanos permanentes `Seen`/`ShotAtMe`/`ShotMe`), PA-01-04 (removida exigência redundante `!Enemy.Seen` no 4º branch de `CanSuppressEnemy`), PA-01-05 (throttle de 1.5s no jitter de supressão + reset em `ResetSuppressing`), PA-01-06 (gate de alcance falha fechado), PA-01-07 (stub de `clearAllPlaces()` completo). Ver [...-03-spec-tech-review-01.md](002-bots-atiram-sem-linha-visao-03-spec-tech-review-01.md). |
| 2026-09-24 | Adicionado §10 (adendo) cobrindo a reação pessoal a tiro sem confirmação visual, expansão pedida pelo usuário na spec funcional. Investigação encontrou infraestrutura pronta pra quase tudo (hearing com 2 caminhos distintos já separados para os casos A/B, lean/inclinar já implementado, cover-seeking e search decisions já existentes, posição estimada já imprecisa por natureza) — só a varredura por raio crescente (50m/1s) é mecânica genuinamente nova. Adendo ainda não revisado — pendente `/review-technical-spec` própria antes do `/code-mod`. |
| 2026-09-25 | Adicionado §10.5 (Caso C, nível de esquadrão): pedido de apoio ao ser alvejado. Achado importante: `SquadDecisionClass.shallSuppressEnemy`/`ESquadDecision.Suppress` já implementam "esquadrão cobre membro em apuros", só que hoje restrito a `ECombatDecision.Retreat` — precisa estender pra também aceitar `SeekCover`. Único componente genuinamente novo: repasse da estimativa de ameaça pro esquadrão como pedido de apoio, reaproveitando o padrão de `ReportEnemyPosition` já corrigido em §3.1. Risco bem menor que o ciclo de inclinação. |
| 2026-09-25 | **Reescrito §10.1-10.4 por completo** após discussão de doutrina de combate real com o usuário: os antigos "Caso A" (som audível) e "Caso B" (sem direção pelo som) foram unificados — cobertura é sempre a prioridade imediata, nunca existe fase de "olhar antes de se abrigar" (não é realista). A varredura andando em círculos crescentes (peça de maior risco da versão anterior) foi descartada e substituída por um ciclo de inclinação a partir da cobertura, com raio crescente de 50m por tentativa e espera aleatória de 1-5s. Confirmações técnicas novas: `SAINCoverClass.FindPointInDirection` já escolhe cobertura do lado protegido em relação a uma direção (zero código novo); `Bot.Mover.Running` = sprint especificamente (não deslocamento normal) — atirar enquanto se desloca sem sprintar já funciona hoje, e a transição pra sprint já corta o tiro automaticamente, sem ajuste necessário; `HearingSettings.MaxRangeToReportEnemyActionNoHeadset = 50f` resolve a pendência de alcance de comunicação; `OnBulletFlyBy` é evento nativo do EFT com a posição real da bala, confirmando a ideia de "trajetória como referência" sem precisar de nada novo. Risco geral da spec caiu bastante em relação à versão anterior. |
| 2026-09-25 | **2ª reescrita de §10.1-10.4** — usuário pediu checar se o fluxo já não existia pra evitar duplicidade. Achado grande: `SeekCoverAction` (já existente, sem mudança) já faz cobertura-relativa-ao-inimigo + supressão-enquanto-desloca (já para sozinha no sprint) + inclinação repetida com temporizador aleatório, tudo junto, sempre que o bot tem um `GoalEnemy` não-visível. Como `ReactToHeardSound`/`ReactToBulletFlyBy` já registram o atirador como um `Enemy` real (`CheckAddEnemy`), e `Retreat`/`SeekCover` já executam a MESMA `SeekCoverAction` (confirmado em `CombatSoloLayer.cs:43-55`), a maior parte do fluxo passou de "construir" pra "reaproveitar". O único passo genuinamente novo na cadeia principal é garantir que a decisão priorize `SeekCover` em vez de cair no `Search` genérico já existente (que não prioriza cobertura) quando o gatilho é especificamente "fui atingido/quase atingido agora". Risco caiu de novo. |
| 2026-09-26 | Review técnica 02 criada e resolvida (escopo: só §10). 2 pontos importantes aplicados: (PA-02-01) checagem de roteamento pra `SeekCover` agora exige `!Enemy.Seen`, evitando competir com o fluxo já existente pra inimigo conhecido/engajado; (PA-02-02) o raio de "quase atingido" passou a usar uma constante própria (`PersonalThreatFlyByDistance`, nova propriedade de Preset), em vez do `MindSettings.MaxUnderFireDistance` global — evita efeito colateral nos 6 outros consumidores desse valor (decisão do usuário: manter o item isolado, já que balanceamento de percepção está fora de escopo). Citação de linha da PA-02-03 também corrigida (`HearingInputClass.cs:110`). 2 pontos menores continuam pendentes (PA-02-04, sem mudança pedida ainda). Ver [...-03-spec-tech-review-02.md](002-bots-atiram-sem-linha-visao-03-spec-tech-review-02.md). |
