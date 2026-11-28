# 026 — quantidade-minima-bots-vivos · Spec Técnica

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [026-quantidade-minima-bots-vivos-01-spec.md](026-quantidade-minima-bots-vivos-01-spec.md)
**Criado:** 2026-11-09

> Fonte primária: Assembly do EFT em [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/) para os eventos do jogo; o restante é código do mod, com `arquivo:linha` conferidas em 2026-11-09. Depende dos itens 024 (definição de bot comum/especial), 025 (padrão de campo por mapa no painel), 022 (pausa de join) e 029 (grupo em formação).

## 0. Diagnóstico confirmado no código

1. **Cooldown cego.** Depois que o mapa enche, o laço principal faz uma única espera `yield return new WaitForSeconds(waitNormal)` ([`DynamicSpawnManager.cs:778-779`](../../modded/Client/Components/DynamicSpawnManager.cs#L778)), sem reavaliar nada. O estágio de reenchimento só roda no começo do ciclo seguinte.
2. **Eventos que o jogo já dá.** `BotSpawner.OnBotCreated` ([`BotSpawner.cs:202`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs#L202), disparado em `:1007`) e `BotSpawner.OnBotRemoved` ([`:204`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs#L204), disparado em `:672` dentro de `BotDied`, `:657-677`). O mod já assina o primeiro em `Init()` ([`DynamicSpawnManager.cs:167`](../../modded/Client/Components/DynamicSpawnManager.cs#L167)) e o solta em `StopSpawnLoops` (`:507`). O jogo zera ambos no fim (`BotSpawner.cs:638-639`).
3. **Contagem atual é cara e inclui especiais.** `GetRealAliveBotsCount` faz `BotOwners.ToArray()` a cada chamada ([`:453-469`](../../modded/Client/Components/DynamicSpawnManager.cs#L453)) e conta todos os bots vivos; `GetSpecialBotsCount` usa LINQ sobre `RegisteredPlayers` (`:526-535`). Nenhum dos dois serve para uso frequente.
4. **Cálculo de déficit já existe em `ProcessWave`.** Ele distribui PMC (BEAR/USEC) e Scav conforme o preset, as regras da Labs (só PMC) e o teto (`DynamicSpawnManager.cs:1001-1111`) e gera os grupos com `GenerateAndEnqueueGroups`. Os grupos nascem em sequência: `yield return StartCoroutine(SpawnGroupBotsCoroutine(...))` ([`:1346`](../../modded/Client/Components/DynamicSpawnManager.cs#L1346)), ou seja, um grupo por vez.
5. **Disparos de onda param e reiniciam a onda anterior.** O `SpawnHordeLoop` faz `StopCoroutine(_activeWaveCoroutine)` antes de iniciar a próxima onda (`:723-725`). A reposição precisa de corrotina e variável próprias para não ser cortada por isso, nem cortar a onda em curso.
6. **Painel sem o campo.** O painel antigo tinha `minAliveBots`, o código C# atual nunca o leu ([`original/Server/wwwroot/index.html:213-215`](../../original/Server/wwwroot/index.html)).

## 1. Estratégia

Reposição **orientada a evento**, em corrotina independente do laço de ondas (o cooldown segue contando e não reinicia):

1. **Contagem mantida (`_commonAlive`)**, campo de instância, incrementado em `OnBotCreated` e decrementado em `OnBotRemoved` apenas para papéis comuns (`SpawnPointHelper.IsNormalBotRole`, item 024). Custo por evento: uma comparação.
2. **Registro de "a caminho" (`_pendingBots`)**: `Dictionary<string, WildSpawnType>` por `Profile.Id`, preenchido em `SpawnGroupBotsCoroutine` para todos os membros previstos de papel comum, esvaziado em `OnBotCreated` e varrido por prazo de 150 s. Cobre reposição, ondas normais e membros de grupo ainda por nascer (item 029).
   **Reserva do planejamento (PA-01-01):** `_pendingBots` só enxerga grupos que já criaram perfis; os ainda não iniciados de uma onda em andamento ficam fora. Por isso `ProcessWave` soma ao contador de instância `_plannedCommon` os slots comuns de cada grupo da `spawnList` logo ao fim do planejamento (`:1157`) e subtrai no `finally` de cada grupo (nasceu, foi descartado ou adiado). A conta da reposição usa `_commonAlive + _pendingBots.Count + _plannedCommon`.
3. **Gatilho**: no `OnBotRemoved` de bot comum, se `_commonAlive + pendentes < mínimo` e não há verificação agendada, agenda `MinAliveCheck` para dali a ~5 s (`_minCheckScheduled`). Várias mortes seguidas caem na mesma verificação.
4. **Verificação (`MinAliveCheck`)**: confere as condições de porta (abaixo); faz **uma** contagem real (`CountCommonAlive`, laço sem alocação por `foreach`) e reconcilia `_commonAlive`; calcula `faltam = min(mínimo, playerCap) − (vivos + a caminho + reservados)`; se `faltam > 0`, inicia `ReplenishRoutine(faltam)`. Se após a reposição ainda faltar, reagenda em ~10 s.
5. **Reposição = `ProcessWave` em modo reposição**: `ProcessWave(isFirstWave:false, slotLimit:faltam, replenish:true)`. No modo reposição ele (a) pula bosses, Raiders e Rogues aleatórios; (b) limita `availableSlots` a `slotLimit`; (c) soma os pendentes por tipo às contagens de PMC e Scav vivos antes de calcular o déficit. Tudo o mais (distribuição por preset, Labs só PMC, zona, regras de bolha e visão) é reaproveitado.
6. **Rede de segurança**: um temporizador de ~15 s só compara `_commonAlive + pendentes` com o mínimo (O(1)); a cada ~60 s reconcilia `_commonAlive` com a contagem real. Cobre bots que somem sem passar por `BotDied`.
7. **Portas** (nenhuma reposição quando): mínimo 0 no mapa; `IsWarmupActive` (espera inicial); primeira onda do mod ainda não disparada (`_firstWaveDispatched`, novo campo marcado em `:725`); `GetAliveHumanCount() == 0`; `IsJoinPauseActive` (item 022; reagenda quando a pausa termina); reposição já em andamento (`_replenishCoroutine != null`).
8. **Campo por mapa/perfil**: `MapSettings.MinAliveBots` (0 a 10, padrão 3), padrão do item 025.
9. **Resolução única por raid (PA-01-02):** mapa, `MapSettings`, `playerCap` e o mínimo efetivo são resolvidos **uma vez**, ao fim de `FetchServerConfigAndStart` (a config é lida 1×/raid, item 009), em `_mapKey`, `_playerCapCached` e `_minAlive`; o evento de morte só compara inteiros. No mesmo ponto, `_commonAlive = CountCommonAlive()` (PA-01-04) para contar os bots comuns que já existiam. O aviso de "mínimo maior que o teto" usa a flag de instância `_minCappedWarned` (um aviso por raid).

Alternativa descartada: varredura a cada quadro ou a cada poucos segundos de `BotOwners` (aloca e custa sem necessidade); alterar o cooldown para esperar em fatias (muda o contrato do laço de ondas e arrisca reiniciar o cooldown).

## 2. Pontos de patch

Sem patch de Harmony: assinaturas de evento do jogo.

| Alvo | Tipo | Motivo |
|---|---|---|
| [`BotSpawner.cs:204`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs#L204) `OnBotRemoved` / [`:672`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs#L672) | assinatura | Gatilho de morte/saída de bot (disparado dentro de `BotDied`, uma vez por bot por causa de `IsDead`, `:659-661`) |
| [`BotSpawner.cs:202`/`:1007`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs#L1007) `OnBotCreated` | assinatura (já existe) | Atualiza `_commonAlive` e esvazia `_pendingBots` |
| [`DynamicSpawnManager.cs:723-725`](../../modded/Client/Components/DynamicSpawnManager.cs#L723) | edição | Marca `_firstWaveDispatched` |
| [`DynamicSpawnManager.cs:1372-1436`](../../modded/Client/Components/DynamicSpawnManager.cs#L1372) `SpawnGroupBotsCoroutine` | edição | Registra os perfis em `_pendingBots` assim que a criação de perfis termina |
| [`DynamicSpawnManager.cs:802-1111`](../../modded/Client/Components/DynamicSpawnManager.cs#L802) `ProcessWave` | edição | Parâmetros `slotLimit` e `replenish` |

## 3. Novas propriedades F12 (BepInEx)

Nenhuma `ConfigEntry`. O mínimo é do painel web: `mapConfigs[mapa].minAliveBots`, faixa 0 a 10, padrão 3, no perfil ativo (mesmo modelo do item 025). `PROPRIEDADES.md` não muda. Texto do painel, pt-BR/EN: `min_alive_bots` — "QUANTIDADE MÍNIMA DE BOTS COMUNS VIVOS" / "MINIMUM COMMON BOTS ALIVE", com a dica "abaixo disso o mod repõe bots sem esperar o cooldown (0 = desligado)".

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Server/Models/TRLConfig.cs` | MODIFICAR | `MapSettings.MinAliveBots = 3` |
| `modded/Client/Models/TRLConfig.cs` | MODIFICAR | Idem |
| `modded/Client/Components/DynamicSpawnManager.cs` | MODIFICAR | Contagem mantida, `_pendingBots`, `MinAliveCheck`, `ReplenishRoutine`, modo reposição em `ProcessWave`, assinatura de `OnBotRemoved`, limpeza no fim da raid |
| `modded/Server/Web/Pages/Index.razor` | MODIFICAR | Slider por mapa, texto pt/en, padrão em `ensureMapConfig` |

## 5. Stubs de código

```csharp
// modded/Server/Models/TRLConfig.cs e modded/Client/Models/TRLConfig.cs  (MapSettings)
[JsonPropertyName("minAliveBots")] public int MinAliveBots { get; set; } = 3;   // cliente: [JsonProperty("minAliveBots")]  — ref: 026
```

```csharp
// modded/Client/Components/DynamicSpawnManager.cs
private int _plannedCommon;                 // PA-01-01: slots comuns planejados e ainda sem perfil
private int _minAlive = 3, _playerCapCached; private string _mapKey; private bool _minCappedWarned;   // PA-01-02: resolvidos 1x/raid
private int _commonAlive;                                                    // bots comuns vivos (contagem mantida)
private readonly Dictionary<string, WildSpawnType> _pendingBots = new Dictionary<string, WildSpawnType>();
private readonly Dictionary<string, float> _pendingSince = new Dictionary<string, float>();
private bool _firstWaveDispatched, _minCheckScheduled;
private Coroutine _replenishCoroutine;
private const float MinCheckDebounceSeconds = 5f, MinCheckRetrySeconds = 10f, MinSafetyPollSeconds = 15f,
                    MinReconcileSeconds = 60f, PendingExpirySeconds = 150f;

// Init(): assinar também OnBotRemoved; StopSpawnLoops() (:507): soltar e zerar tudo (ref: 026)
_botsController.BotSpawner.OnBotRemoved += OnCommonBotRemoved;               // ref: BotSpawner.cs:204

private void OnCommonBotCreatedCount(BotOwner bot)                            // chamado de OnBotCreatedSafetySnap (:2152), antes do early-return de sniper
{
    var p = bot?.Profile; if (p == null) return;
    if (!SpawnPointHelper.IsNormalBotRole(p.Info.Settings.Role)) return;
    _commonAlive++;
    _pendingBots.Remove(p.Id); _pendingSince.Remove(p.Id);
}

private void OnCommonBotRemoved(BotOwner bot)                                // ref: BotSpawner.cs:672
{
    var p = bot?.Profile; if (p == null) return;
    if (!SpawnPointHelper.IsNormalBotRole(p.Info.Settings.Role)) return;
    if (_commonAlive > 0) _commonAlive--;
    ScheduleMinCheckIfBelowMinimum(MinCheckDebounceSeconds);
}

private void ScheduleMinCheckIfBelowMinimum(float delay)
{
    if (_minCheckScheduled) return;
    int min = GetMinAliveForCurrentMap();
    if (min <= 0 || _commonAlive + _pendingBots.Count + _plannedCommon >= min) return;
    _minCheckScheduled = true;
    StartCoroutine(MinAliveCheck(delay));
}

// PA-01-02: resolvido UMA vez por raid, no fim de FetchServerConfigAndStart (depois de _serverConfig e do perfil)
private void ResolveMinAliveOncePerRaid()
{
    _mapKey = MapNameHelper.Normalize(GetCurrentMapName());
    var ms = MapNameHelper.GetMapSettings(_serverConfig, _mapKey);                 // perfil do F12 > servidor (item 025)
    _playerCapCached = Settings.GetMapCap(_mapKey);
    int min = ms != null ? Mathf.Clamp(ms.MinAliveBots, 0, 10) : 3;
    if (min > _playerCapCached)
    {
        if (!_minCappedWarned) { _minCappedWarned = true; Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn] Mínimo de bots ({min}) maior que o limite do mapa ({_playerCapCached}); usando {_playerCapCached}."); }
        min = _playerCapCached;
    }
    _minAlive = min;
    _commonAlive = CountCommonAlive();                                              // PA-01-04: bots comuns que já existiam
}
private int GetMinAliveForCurrentMap() => _minAlive;                                // O(1) por morte

private IEnumerator MinAliveCheck(float delay)
{
    yield return new WaitForSeconds(delay);
    _minCheckScheduled = false;
    if (!_firstWaveDispatched || IsWarmupActive || GetAliveHumanCount() == 0) yield break;
    if (IsJoinPauseActive) { ScheduleMinCheckIfBelowMinimum(MinCheckRetrySeconds); yield break; }   // item 022: reagenda
    if (_replenishCoroutine != null) yield break;

    SweepExpiredPending();                                                        // descarta pendências com mais de 150 s
    _commonAlive = CountCommonAlive();                                            // contagem real única (reconcilia)
    int min = GetMinAliveForCurrentMap();
    int missing = min - (_commonAlive + _pendingBots.Count + _plannedCommon);
    if (missing <= 0) yield break;

    if (Settings.enableDebugLogs.Value)
        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Min-alive: mapa={GetCurrentMapName()} vivos={_commonAlive} a_caminho={_pendingBots.Count} reservados={_plannedCommon} minimo={min} repondo={missing}");
    _replenishCoroutine = StartCoroutine(ReplenishRoutine(missing));
}

private IEnumerator ReplenishRoutine(int missing)
{
    yield return StartCoroutine(ProcessWave(false, slotLimit: missing, replenish: true));
    _replenishCoroutine = null;
    ScheduleMinCheckIfBelowMinimum(MinCheckRetrySeconds);                         // ainda abaixo? tenta de novo em ~10 s
}

private int CountCommonAlive()                                                    // sem LINQ; uma passada
{
    int n = 0;
    foreach (var b in _botsController.Bots.BotOwners)
        if (b != null && b.GetPlayer != null && b.HealthController != null && b.HealthController.IsAlive
            && SpawnPointHelper.IsNormalBotRole(b.Profile.Info.Settings.Role)) n++;
    return n;
}

// PA-01-01 — ProcessWave, ao fim do planejamento (~:1157) e no laço (~:1160-1361):
if (!replenish) { }                                                                // a reserva vale para ondas normais e reposição
_plannedCommon += spawnList.Where(t => SpawnPointHelper.IsNormalBotRole(t.Item1.Role)).Sum(t => t.Item1.GroupSize);   // uma vez, 1 alocação por onda
foreach (var tuple in spawnList)
{
    int slots = SpawnPointHelper.IsNormalBotRole(tuple.Item1.Role) ? tuple.Item1.GroupSize : 0;
    try { /* corpo atual do laço: escolher zona, yield return StartCoroutine(SpawnGroupBotsCoroutine(...)), espera suave */ }
    finally { _plannedCommon = Mathf.Max(0, _plannedCommon - slots); }            // nasceu, descartado ou adiado: sai da reserva
}
// StopSpawnLoops/ClearStaticState: _plannedCommon = 0

// SpawnGroupBotsCoroutine (~:1436), assim que botResult.Profiles existe:
foreach (var pr in botResult.Profiles)
    if (pr != null && SpawnPointHelper.IsNormalBotRole(role)) { _pendingBots[pr.Id] = role; _pendingSince[pr.Id] = Time.time; }

// usado pelo item 030 quando um grupo é adiado por falta de ponto fora de vista
public void CancelPending(IEnumerable<Profile> profiles)
{
    if (profiles == null) return;
    foreach (var pr in profiles) if (pr != null) { _pendingBots.Remove(pr.Id); _pendingSince.Remove(pr.Id); }
}

// ProcessWave(bool isFirstWave, int slotLimit = int.MaxValue, bool replenish = false):
//  - replenish: pular o bloco de elites/bosses (:870-966) e os grupos aleatórios de Raider/Rogue (:973-994)
//  - availableSlots = Mathf.Min(availableSlots, slotLimit)           (após :812)
//  - replenish: somar os pendentes por tipo a aliveBears/aliveUsecs/aliveNormalScavs (:1006-1013) antes do déficit
//  - gate do :1162 inalterado ("Max dynamic cap reached")

// SpawnHordeLoop (:725): após StartCoroutine(ProcessWave(isFirstWave)):  _firstWaveDispatched = true;
```

Temporizadores de segurança (corrotina única iniciada em `Init()` depois da injeção, `WaitForSeconds(15)`, comparação O(1) com `ScheduleMinCheckIfBelowMinimum`; a cada 4 ciclos, `_commonAlive = CountCommonAlive()`). Reinício de estado: `ClearStaticState`/`StopSpawnLoops` zeram `_commonAlive`, `_pendingBots`, `_pendingSince`, `_minCheckScheduled`, `_replenishCoroutine` (campos de instância, mas o `StopAllCoroutines` de `:509` já mata as corrotinas).

## 6. Fluxo de dados

```
[jogo] BotDied → OnBotRemoved (BotSpawner.cs:672)      → OnCommonBotRemoved: _commonAlive-- (se comum)
        → abaixo do mínimo? agenda MinAliveCheck(5 s)                              (várias mortes = 1 agendamento)
[+5 s] portas (1ª onda, espera inicial, humano vivo, pausa de join, reposição em curso)
        → CountCommonAlive() (1 varredura) → faltam = min − (vivos + a caminho)
        → ReplenishRoutine → ProcessWave(replenish, slotLimit=faltam)  → SpawnGroupBotsCoroutine (1 grupo por vez)
        → _pendingBots[perfis] ... OnBotCreated → _commonAlive++, _pendingBots.Remove
[+10 s] ainda faltando? reagenda    [15 s] poll O(1)    [60 s] reconcilia contagem
```

## 7. Riscos e dependências

- **Item 022:** `IsJoinPauseActive` é consultado na porta e a verificação é reagendada em 10 s. Sem isso o mapa pode ficar abaixo do mínimo durante a pausa (até 90 s), que é a decisão do usuário.
- **Item 024:** `IsNormalBotRole` define "comum". Ordem de implementação: 024 antes de 026.
- **Item 025:** `MinAliveBots` entra em `MapSettings` junto de `DelayBeforeFirstWave`; implementar no mesmo passo do painel.
- **Item 029:** membros de grupo em formação entram em `_pendingBots` por perfil (previstos), então a reposição não duplica grupo que ainda está nascendo.
- **Item 030:** quando o nascimento é adiado (sem ponto fora de vista), os perfis registrados ficam pendentes até a expiração de 150 s. O adiamento precisa remover os pendentes desse grupo (`CancelPending(profiles)`), senão a contagem "a caminho" ficaria inflada e bloquearia a reposição. Ponto de integração marcado no item 030.
- **`StopCoroutine(_activeWaveCoroutine)` (`:714`)**: a reposição usa corrotina própria; uma onda normal que dispara durante a reposição não a corta, e vice-versa. As contas de déficit de cada uma enxergam os pendentes da outra no modo reposição (só nele); a onda normal continua sem somar pendentes, como hoje.
- **Bots sem `OnBotRemoved`:** despawn/saída de mapa não disparam `BotDied`; a rede de 15 s e a reconciliação de 60 s cobrem.
- **Custo:** `_commonAlive` e `_pendingBots` são O(1) por evento; a única varredura é a de `CountCommonAlive` na verificação (≈20 a 60 bots, sem LINQ nem `ToArray`).
- **P-6.2 (aquecimento que não converge):** a reposição só cobre o piso e respeita `playerCap`; não cria ondas pequenas em laço porque `_replenishCoroutine` e a porta de "a caminho" impedem sobreposição.

## 8. Checklist de implementação

- [x] `MapSettings.MinAliveBots` (servidor e cliente) + painel (slider 0 a 10, pt/en, padrão em `ensureMapConfig`).
- [x] Contagem mantida, `_pendingBots`, assinatura/liberação de `OnBotRemoved`.
- [x] Reserva do planejamento `_plannedCommon` em `ProcessWave` (soma ao planejar, subtrai no `finally` de cada grupo) — PA-01-01.
- [x] `ResolveMinAliveOncePerRaid()` ao fim de `FetchServerConfigAndStart`, com `_commonAlive = CountCommonAlive()` — PA-01-02/04.
- [x] `MinAliveCheck`, `ReplenishRoutine`, `CountCommonAlive`, portas, reagendamento.
- [x] `ProcessWave` em modo reposição (`slotLimit`, `replenish`, pendentes somados).
- [x] Rede de segurança de 15 s + reconciliação de 60 s.
- [x] `_firstWaveDispatched` em `SpawnHordeLoop`.
- [x] Limpeza de estado no fim da raid (`StopSpawnLoops`/`ClearStaticState`).
- [ ] Compilar local (bump de versão) sem instalar.
- [ ] Validar em raid (usuário): matar os bots no cooldown → primeiro bot reposto em ≤ 20 s; mínimo 0 → nada; Labs só PMC; Raiders vivos não contam; pausa de join suspende; log `Min-alive`.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid | ✅ | §5/§7: assinaturas de `OnBotCreated`/`OnBotRemoved` soltas em `StopSpawnLoops` (`:507`); estado em campos de instância; `StopAllCoroutines` (`:509`) mata as corrotinas |
| 2 | Filtro MainPlayer/Fika | ✅ | Roda no `DynamicSpawnManager` (host/solo); porta de humano vivo via `GetAliveHumanCount` (headless excluído) |
| 3 | Alvos ofuscados/virtuais | N/A | Sem patch; eventos públicos `OnBotCreated`/`OnBotRemoved` |
| 4 | API canônica | ✅ | Reposição usa o fluxo de ondas do mod; sem mutar contagens do jogo |
| 5 | Estado entre raids | ✅ | §5: tudo zerado no fim; contagem reconcilia no início por varredura real |
| 6 | ConfigEntry/defaults | ✅ | Faixa 0 a 10, padrão 3, 0 = desligado, clamp ao teto do mapa (§5) |
| 7 | Reentry-guard | ✅ | `_minCheckScheduled` e `_replenishCoroutine` impedem reentrada |
| 8 | Flags/caches stale | ✅ | A verificação refaz a contagem real e relê mínimo/teto a cada execução |
| 9 | Patch-points reconfirmados | ✅ | Linhas do jogo (`BotSpawner.cs:202,204,638-639,657-677,672,1007`) e do mod (§0) lidas |
| 10 | Skill EFT inerte | N/A | — |
| 11 | Pacote FIKA próprio | N/A | Sem `INetSerializable` |

## Histórico

| Data | Evento |
|---|---|
| 2026-11-09 | Spec técnica criada via `/create-technical-spec` |
| 2026-11-09 | Atualizada após a review 01: reserva do planejamento `_plannedCommon` (PA-01-01), mínimo/mapa resolvidos uma vez por raid (PA-01-02), `_commonAlive` iniciado com varredura (PA-01-04), linhas `:723-725` (PA-01-03) |
| 2026-11-09 | Implementado via `/code-mod` (verificação de build: cliente 0 erros/0 avisos; servidor 0 erros, 5 avisos antigos; JS do painel validado com `node --check`) |
