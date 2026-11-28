# 029 — grupos-lider-chefe-guardas · Spec Técnica

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [029-grupos-lider-chefe-guardas-01-spec.md](029-grupos-lider-chefe-guardas-01-spec.md)
**Criado:** 2026-11-09 · **Reescrita:** 2026-11-09 (regra de liderança do usuário)

> Fonte primária: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/) para a lógica de grupo e chefe do jogo; o restante é código do mod. Linhas do `DynamicSpawnManager.cs` conferidas em 2026-11-09 **depois** dos itens 024, 025 e 026. A versão anterior desta spec (espera do líder de até 20 s, fase 2C condicionada a log) foi substituída pela regra de liderança decidida pelo usuário; as reviews 01 continuam como histórico.

## 0. Diagnóstico confirmado no código

1. **Quem vira chefe no jogo é o primeiro bot criado.** O `ShallBeGroupParams` é compartilhado entre os membros ([`ShallBeGroupParams.cs:3-24`](../../../../references/eft-decompiled/Assembly-CSharp/ShallBeGroupParams.cs#L3)); ao fim da criação de **qualquer** membro, `if (shallBeGroup && !IsBossSetted) { IsBossSetted = true; bot.Boss.SetBoss(StartCount); }` ([`BotSpawner.cs:1012-1016`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs#L1012)). É exatamente a regra do usuário para grupo comum.
2. **`OnBotCreated` dispara antes da nomeação.** A ordem em `method_11` é `OnBotCreated?.Invoke(bot)` (`:1007`) e só depois `SetBoss` (`:1012-1016`). Um handler de `OnBotCreated` que olhe `IamBoss` vê `false` mesmo no bot que o jogo vai nomear. Por isso a checagem "já tem líder?" nunca roda dentro do handler: roda depois (próximo passo do laço ou fim da formação), ou considera `ShallBeGroup.IsBossSetted`.
3. **O mod cria o segundo chefe hoje.** O sucessor do líder é promovido em `SpawnGroupBotsCoroutine` (`DynamicSpawnManager.cs:1741-1749`, `followerBot.Boss.SetBoss(...)`) quando `leaderBot` está nulo. Mas `leaderBot` é nulo também quando o líder **ainda não nasceu** (a captura dura só `staggerDelay`, `:1652-1654`) e o jogo pode tê-lo feito chefe depois. Resultado: dois chefes.
4. **Ninguém do jogo rebaixa chefe.** `IamBoss` só é escrito por `SetBoss` (`BotBoss.cs:151-158`, sempre `true`). `OfferSelf` só aceita quem não é chefe nem seguidor (`BotBoss.cs:195`). O chefe convida membros sem chefe a cada 15 s (`GClass456.cs:80-104`). Na morte do chefe, o jogo sorteia um seguidor do mesmo papel quando havia mais de um seguidor (`BossGroup.cs:18-29`).
5. **Outros mods instalados não mexem na liderança do jogo.** SAIN mantém um líder de esquadrão próprio para as decisões dele (`mods/SAIN/modded/SAIN/Classes/BotManager/Squad.cs:625-673`), sem escrever `IamBoss`. ORBIT, LootingBots e MOAR: nenhuma escrita (grep). QuestingBots escreve (`BotSpawnInfo.cs:110,175,179`, `BotHiveMindMonitor.cs:288-325`), mas **não está instalado** nas duas pastas do jogo. Decisão do usuário: não interceptar; verificar antes de nomear e detectar dois chefes.
6. **Seguidor sem referência quando o líder não nasceu.** O ponto do seguidor é o ponto da zona mais perto de `leaderBot.Position`; com `leaderBot` nulo, `followerPoints = null` e o prefix do mod escolhe outro ponto qualquer. **Nunca passar lista vazia ao jogo:** com `pointsToSpawn` não-nulo o jogo usa só a lista (`BotSpawner.cs:524-526`), e o prefix do mod sai sem preencher para `boss*`/`follower*` (`Patches.cs:663-666`) e quando não acha ponto. O ponto escolhido pelo prefix é lido de `TryToSpawnInZoneAndDelayPatch.LastChosenPoint` logo após a chamada síncrona (corrigido no build, CR-01-03).
7. **Chefe não nativo + guardas nascem soltos e embaralhados.** Em `ProcessWave`, o chefe entra como item de 1 bot (`:986-988`) e cada guarda como outro item (`:1011-1016`); a lista de especiais é embaralhada (`:1188`). Sem `ShallBeGroup`, ninguém chama `SetBoss`; um seguidor só se liga a quem tem `IamBoss` (`BotFollower.cs:203-229`).
8. **Cancelar uma criação é seguro.** `BotCreationDataClass.StopSpawn()` cancela o token (`BotCreationDataClass.cs:142-146`); se o bot terminar de ser criado depois, o jogo o retira do mapa e **não** dispara `OnBotCreated` (`BotSpawner.cs:981-995`). A primeira tentativa do chefe não pode aparecer depois de cancelada.

## 1. Estratégia

**A. Grupo em formação** (instância do `DynamicSpawnManager`, compartilhado com 024, 026, 027, 030)
- `FormingGroup`: `Expected` (ids dos perfis), `Created` (em ordem de nascimento), `Group` (`ShallBeGroupParams`), `StartedAt`, `Deadline`, `Ended`.
- Começa em `SpawnGroupBotsCoroutine` (grupo comum, `squadCount > 1`) logo após a criação dos perfis. Termina quando todos os esperados nasceram (handler), quando o prazo vence (corrotina `FormationWatchdog`, solta), quando todos os criados morreram, ou por `CancelForming` (item 030).
- Prazo: 30 s solo; 150 s se há mais de um humano vivo, `_hadPeerThisRaid` (marcado em `OnPeerJoinStarted`, item 022) ou `IsJoinPauseActive`. O `FormationWatchdog` soma o tempo de pausa ao prazo.
- `IsGroupForming(BotOwner)` (estático) para `IsGroupEligibleForTeleport` (024/027).
- No fim (`EndForming`): `EnsureSingleLeader(g)` e o detector de dois chefes.

**B. Grupo comum: quem nasce primeiro lidera**
- O líder (membro 0) é pedido com `pointsToSpawn = null` por `RequestModSpawn`, que devolve o ponto escolhido pelo prefix (`LastChosenPoint`, §0.6) como `groupPoint`.
- Os seguidores são pedidos em seguida, com o `staggerDelay` atual entre os pedidos e **sem esperar a confirmação do líder**. A referência de ponto é o primeiro membro já nascido; se nenhum nasceu, `groupPoint`.
- Um único handler `onMember` (assinado do início ao fim da formação) registra quem nasce, na ordem.
- O ligador por seguidor deixa de promover. Ele só junta o seguidor ao `BotsGroup` do chefe vivo e chama `OfferSelf` se o chefe tem `IamBoss`.
- `EnsureSingleLeader(g)` roda no fim da formação: se **nenhum** membro vivo tem `IamBoss`, nomeia o primeiro vivo na ordem de nascimento com `SetBoss(vivos − 1)` e grava `IsBossSetted = true`, uma única vez. Nunca escreve `IamBoss = false`.
- O laço da onda continua esperando só a sequência de pedidos do grupo (`yield return StartCoroutine(SpawnGroupBotsCoroutine(...))`, como hoje). Não há espera pelo líder; a formação termina por conta própria.

**C. Chefe com guardas: chefe primeiro, duas tentativas**
- `SpawnGroupData.Guards` (papéis). O ramo não nativo de `ProcessWave` enfileira **uma** unidade (chefe, `GroupSize = 1`, `Guards = [...]`) no lugar de chefe e guardas soltos. O embaralhamento das especiais não separa mais chefe e guardas.
- No laço de grupos, unidade com guardas → `StartCoroutine(SpawnBossWithGuardsCoroutine(gData, zone))` **sem `yield`**: a onda segue.
- `SpawnBossWithGuardsCoroutine`, até 2 tentativas:
  1. Cria o perfil do chefe e o pede (lista vazia para conhecer o ponto).
  2. Espera o `OnBotCreated` daquele `Profile.Id` até o prazo (30/150 s, estendido durante a pausa de join), ou até `SpawnStopped`.
  3. Prazo vencido ou cancelado: `bossData.StopSpawn()`. Na 1ª tentativa, `LogWarning` e repete. Na 2ª, `LogError` e encerra sem guardas. Os dois logs são sempre emitidos, com mapa, chefe, tentativa e espera.
  4. Chefe nasceu: espera um quadro (o jogo pode estar nomeando, §0.2). Se `!IamBoss`, chama `SetBoss(guards.Length)`. Depois cria cada guarda (bot único, ponto mais perto da posição do chefe, `staggerDelay` entre eles), junta ao `BotsGroup` do chefe e chama `chefe.Boss.OfferSelf(guarda)` se o chefe está vivo e com `IamBoss`. Guarda nunca é promovido.
  5. Fim: conta os chefes vivos entre chefe e guardas (detector).
- A unidade não usa `FormingGroup`: chefe e guardas já são especiais e nunca são teleportados (024), e não entram no mínimo de bots (026).

**D. Logs**
- Sempre ligados: falha de tentativa do chefe (aviso/erro) e detector de dois chefes (aviso).
- Só com debug: membro criado (id, papel, `t+`, `IamBoss`, seguidores, tem chefe), grupo formado (motivo, previstos, nascidos, faltantes, quem lidera).

**E. Integração**
- 024/027: `if (DynamicSpawnManager.IsGroupForming(m)) return false;` em `IsGroupEligibleForTeleport`. Conta como pulado por formação no log do 027, quando ele existir.
- 026: os perfis comuns já entram em `_pendingBots` em `SpawnGroupBotsCoroutine`; nada muda.
- 030: chama `CancelForming(...)` e `CancelPending(...)` quando adiar um grupo (API exposta aqui).

Alternativas descartadas:
- Interceptar `BotBoss.SetBoss` (decisão do usuário: quebraria a troca na morte e mods de grupo).
- Esperar o líder antes dos seguidores (contraria a regra: quem nasce primeiro lidera).
- Esperar o chefe dentro do laço da onda (seguraria a onda até 2×150 s).

## 2. Pontos de patch

Sem patch de Harmony novo.

| Alvo | Tipo | Motivo |
|---|---|---|
| [`BotSpawner.cs:1007, 1012-1016`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs#L1007) | leitura | `OnBotCreated` antes de `SetBoss`; primeiro criado = chefe |
| [`BotSpawner.cs:981-995`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs#L981) | leitura | Criação cancelada é retirada do mapa sem `OnBotCreated` |
| [`BotCreationDataClass.cs:142-146`](../../../../references/eft-decompiled/Assembly-CSharp/BotCreationDataClass.cs#L142) `StopSpawn()` | chamada | Cancelar a tentativa do chefe |
| [`ShallBeGroupParams.cs:13`](../../../../references/eft-decompiled/Assembly-CSharp/ShallBeGroupParams.cs#L13) `IsBossSetted` | escrita | Só junto de uma nomeação do mod (nunca para desfazer) |
| [`BotBoss.cs:151-158, 185-202`](../../../../references/eft-decompiled/Assembly-CSharp/BotBoss.cs#L151) `SetBoss`/`OfferSelf` | chamada | Nomear só sem chefe; ligar guardas |
| [`Patches.cs`](../../modded/Client/Patches/Patches.cs) `TryToSpawnInZoneAndDelayPatch.LastChosenPoint` | escrita (campo novo) | O prefix guarda o ponto escolhido; `RequestModSpawn` lê e zera |
| [`DynamicSpawnManager.cs:1458-1770`](../../modded/Client/Components/DynamicSpawnManager.cs#L1458) `SpawnGroupBotsCoroutine` | edição | Formação, pedidos sem espera, ligador sem promoção |
| [`DynamicSpawnManager.cs:986-1017, 1188, 1450`](../../modded/Client/Components/DynamicSpawnManager.cs#L986) | edição | Unidade chefe + guardas; `SpawnGroupData.Guards` |
| [`BotDespawnManager.cs`](../../modded/Client/Components/BotDespawnManager.cs) `IsGroupEligibleForTeleport` | consulta | `IsGroupForming` |

## 3. Novas propriedades F12 (BepInEx)

Nenhuma. Prazos e tentativas são constantes.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Client/Components/DynamicSpawnManager.cs` | MODIFICAR | `FormingGroup`, `BeginForming/EndForming/CancelForming`, `FormationWatchdog`, `IsGroupForming`, `EnsureSingleLeader`, detector, `SpawnBossWithGuardsCoroutine`, `SpawnGroupData.Guards`, ramo não nativo enfileirando unidade, `_hadPeerThisRaid`, limpeza |
| `modded/Client/Components/BotDespawnManager.cs` | MODIFICAR | `IsGroupForming` em `IsGroupEligibleForTeleport` |

## 5. Stubs de código

```csharp
// DynamicSpawnManager.cs — estado
private sealed class FormingGroup
{
    public readonly HashSet<string> Expected = new HashSet<string>();
    public readonly List<BotOwner> Created = new List<BotOwner>();   // ordem de nascimento
    public ShallBeGroupParams Group;                                  // ref: ShallBeGroupParams.cs:13
    public float StartedAt, Deadline;
    public bool Ended;
    public Action<BotOwner> Handler;
    public string Label;                                              // papel + zona, para log
}
private readonly List<FormingGroup> _forming = new List<FormingGroup>();
private readonly Dictionary<string, FormingGroup> _formingByProfile = new Dictionary<string, FormingGroup>();
private const float FormingDeadlineSoloSeconds = 30f, FormingDeadlineGuestSeconds = 150f;
private const int BossMaxAttempts = 2;
private static bool _hadPeerThisRaid;                                // OnPeerJoinStarted = true; ClearStaticState = false

public static bool IsGroupForming(BotOwner bot)
    => Instance != null && bot?.Profile?.Id != null && Instance._formingByProfile.ContainsKey(bot.Profile.Id);

private float CurrentFormingDeadlineSeconds()
    => (GetAliveHumanCount() > 1 || _hadPeerThisRaid || IsJoinPauseActive) ? FormingDeadlineGuestSeconds : FormingDeadlineSoloSeconds;
```

```csharp
// grupo comum (SpawnGroupBotsCoroutine, ramo squadCount > 1)
var g = BeginForming(botResult.Profiles, spawnParams.ShallBeGroup, $"{role}@{zone.NameZone}");
// handler único: registra nascidos (sem olhar IamBoss: §0.2)
g.Handler = b => { var id = b?.Profile?.Id; if (id == null || g.Ended || !g.Expected.Contains(id)) return;
                   g.Created.Add(b); /* log debug */ if (g.Created.Count >= g.Expected.Count) EndForming(g, "completo"); };
_botsController.BotSpawner.OnBotCreated += g.Handler;
StartCoroutine(FormationWatchdog(g));                                   // prazo (com pausa de join) e "todos mortos"

ISpawnPoint groupPoint = RequestModSpawn(zone, leaderCreationData, null);  // §0.6: devolve LastChosenPoint; NUNCA lista vazia
for (int mIdx = 1; mIdx < squadCount; mIdx++)
{
    yield return new WaitForSeconds(staggerDelay);                      // ritmo atual, sem esperar o líder
    Vector3? refPos = FirstAliveCreatedPosition(g) ?? groupPoint?.Position;
    // ponto do seguidor = ponto não-sniper da zona mais perto de refPos (laço atual :1670-1693)
    // pedido do seguidor; ligador: junta ao BotsGroup do chefe vivo e OfferSelf se IamBoss — SEM SetBoss
}

private void EndForming(FormingGroup g, string reason)
{
    if (g.Ended) return; g.Ended = true;
    _botsController.BotSpawner.OnBotCreated -= g.Handler;
    foreach (var id in g.Expected) _formingByProfile.Remove(id);
    _forming.Remove(g);
    EnsureSingleLeader(g);
    DetectTwoChiefs(g.Created, g.Label);
    // log debug: motivo, previstos, nascidos, faltantes, líder
}

private void EnsureSingleLeader(FormingGroup g)
{
    BotOwner firstAlive = null; int alive = 0;
    for (int i = 0; i < g.Created.Count; i++)
    {
        var m = g.Created[i];
        if (m == null || m.IsDead || m.HealthController == null || !m.HealthController.IsAlive) continue;
        if (m.Boss.IamBoss) return;                                       // já tem líder: não mexe
        alive++; if (firstAlive == null) firstAlive = m;
    }
    if (firstAlive == null || alive < 2) return;                          // sozinho não precisa de chefe
    firstAlive.Boss.SetBoss(alive - 1);                                   // ref: BotBoss.cs:151
    if (g.Group != null) g.Group.IsBossSetted = true;                     // ref: ShallBeGroupParams.cs:13
}
```

```csharp
// chefe com guardas
public class SpawnGroupData { public WildSpawnType Role; public BotDifficulty Difficulty; public int GroupSize; public EliteLocationInfo Info; public WildSpawnType[] Guards; }

private IEnumerator SpawnBossWithGuardsCoroutine(SpawnGroupData unit, BotZone zone)
{
    for (int attempt = 1; attempt <= BossMaxAttempts; attempt++)
    {
        // perfil do chefe (BotCreationDataClass.Create, 1 bot); pedido com lista vazia de pontos
        BotOwner boss = null; string bossId = /* Profiles[0].Id */ null;
        Action<BotOwner> onBoss = b => { if (b?.Profile?.Id == bossId) boss = b; };
        _botsController.BotSpawner.OnBotCreated += onBoss;
        float deadline = Time.time + CurrentFormingDeadlineSeconds(), waited = 0f;
        try
        {
            while (boss == null && !bossData.SpawnStopped && Time.time < deadline)
            {
                if (IsJoinPauseActive) deadline += Time.deltaTime;       // item 022
                waited += Time.deltaTime;
                yield return null;
            }
        }
        finally { _botsController.BotSpawner.OnBotCreated -= onBoss; }
        if (boss == null)
        {
            bossData.StopSpawn();                                         // ref: BotCreationDataClass.cs:142; BotSpawner.cs:981-995
            string msg = $"[TRL-DynamicSpawn] Chefe {unit.Role} não nasceu em {waited:F0}s (tentativa {attempt}/{BossMaxAttempts}, mapa {GetCurrentMapName()}, zona {zone?.NameZone}).";
            if (attempt < BossMaxAttempts) Plugin.LogSource.LogWarning(msg + " Tentando de novo.");
            else Plugin.LogSource.LogError(msg + " Chefe e guardas descartados.");
            continue;
        }
        yield return null;                                                // o jogo pode estar nomeando (§0.2)
        if (!boss.Boss.IamBoss) boss.Boss.SetBoss(unit.Guards.Length);    // verifica antes de nomear
        // guardas: ponto mais perto de boss.Position; ligar com AddMember + OfferSelf; nunca promover
        DetectTwoChiefs(/* chefe + guardas criados */, $"{unit.Role}@{zone?.NameZone}");
        yield break;
    }
}
```

```csharp
// detector (sempre ligado)
private void DetectTwoChiefs(List<BotOwner> members, string label)
{
    int chiefs = 0; string ids = "";
    for (int i = 0; i < members.Count; i++)
    {
        var m = members[i];
        if (m != null && !m.IsDead && m.Boss != null && m.Boss.IamBoss) { chiefs++; ids += (ids.Length > 0 ? "," : "") + m.Profile?.Info?.Nickname; }
    }
    if (chiefs > 1)
        Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn] Grupo com {chiefs} chefes: {label} mapa={GetCurrentMapName()} chefes=[{ids}]");
}

// BotDespawnManager.IsGroupEligibleForTeleport: if (DynamicSpawnManager.IsGroupForming(m)) return false;   // ref: 029
// StopSpawnLoops: desassinar Handler de cada _forming, limpar _forming/_formingByProfile
```

## 6. Fluxo de dados

```
grupo comum:  perfis → BeginForming → pedido do líder (null → LastChosenPoint = groupPoint)
              → [stagger] pedido do seguidor 1 (ref = 1º nascido ou groupPoint) → [stagger] ... (sem esperar confirmação)
              jogo: 1º criado → SetBoss(StartCount), IsBossSetted (BotSpawner.cs:1012)
              handler: Created em ordem → todos? EndForming("completo")  |  watchdog: prazo/todos mortos → EndForming
              EndForming → EnsureSingleLeader (só sem chefe vivo) → DetectTwoChiefs → elegível ao teleporte (024/027)
chefe+guardas: unidade → corrotina solta → tentativa 1: pedido → espera OnBotCreated ≤ prazo
              → falhou: StopSpawn + aviso → tentativa 2 → falhou: StopSpawn + erro → fim
              → nasceu: (1 quadro) SetBoss se !IamBoss → guardas perto do chefe → OfferSelf → DetectTwoChiefs
```

## 7. Riscos e dependências

- **Seguidor nascendo antes do líder** é esperado e correto pela regra; o detector não acusa nada porque o jogo nomeia só um.
- **Ponto do grupo:** se o prefix não escolher ponto (lista continua vazia), a referência cai para o primeiro nascido; sem nenhum nascido, o seguidor vai para o ponto que o prefix escolher (comportamento atual).
- **Chefe com guardas solto da onda:** o chefe não conta no `AliveAndLoadingBotsCount` do laço até nascer; como é especial, o teto já não o limita (item 024). Várias unidades podem esperar ao mesmo tempo, cada uma com até 2×150 s com convidado.
- **`IsBossSetted`:** escrito só junto da nomeação manual; o objeto é por grupo (`new ShallBeGroupParams` a cada grupo), não vaza.
- **Itens 024/026/027/030:** 024 (feito) define a função de elegibilidade; 026 (feito) usa `_pendingBots`; 027 conta pulados; 030 chama `CancelForming`.
- **Fika:** prazo de 150 s cobre os 120 s por bot do FIKA; a detecção de convidado usa humanos vivos > 1, `_hadPeerThisRaid` ou a pausa de join.
- **SAIN/ORBIT** reagem a `IamBoss`; a nomeação do mod só acontece sem nenhum chefe vivo no grupo.

## 8. Checklist de implementação

- [x] `FormingGroup`, `BeginForming/EndForming/CancelForming`, `FormationWatchdog`, `IsGroupForming`, limpeza em `StopSpawnLoops`/`ClearStaticState`.
- [x] `_hadPeerThisRaid` em `OnPeerJoinStarted` e `ClearStaticState`.
- [x] Grupo comum: pedido do líder com lista vazia; seguidores sem esperar o líder; referência = 1º nascido ou `groupPoint`; ligador sem `SetBoss`; `EnsureSingleLeader` no fim.
- [x] Logs de debug (membro criado, grupo formado) e detector de dois chefes (sempre).
- [x] `SpawnGroupData.Guards`; ramo não nativo enfileira unidade; `SpawnBossWithGuardsCoroutine` com 2 tentativas, `StopSpawn`, aviso/erro sempre.
- [x] `IsGroupForming` em `IsGroupEligibleForTeleport`.
- [ ] Compilar local (bump) sem instalar.
- [ ] Validar em raid (usuário): grupo com convidado → um chefe; chefe não nativo (ex.: Sanitar na Labs pelo painel) nasce antes dos guardas e termina com seguidores = guardas; grupo em formação não é teleportado; nenhum aviso de dois chefes.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid | ✅ | Estado em campos de instância (componente recriado por raid); handlers desassinados em `EndForming`, no `finally` da corrotina do chefe e em `StopSpawnLoops`; `StopAllCoroutines` mata watchdog e corrotinas de chefe |
| 2 | Filtro MainPlayer/Fika | ✅ | Só no host (`DynamicSpawnManager`); prazo de convidado (§1.A) |
| 3 | Alvos ofuscados/virtuais | N/A | Sem patch; API pública (`SetBoss`, `OfferSelf`, `StopSpawn`, `ShallBeGroupParams`) |
| 4 | API canônica | ✅ | Respeita a regra do jogo (primeiro criado = chefe, §0.1); `SetBoss` só sem chefe vivo; cancelamento pelo `StopSpawn` do jogo (§0.8) |
| 5 | Estado entre raids | ✅ | `_forming*` limpos; `_hadPeerThisRaid` limpo em `ClearStaticState` |
| 6 | ConfigEntry/defaults | N/A | Constantes |
| 7 | Reentry-guard | ✅ | `g.Ended` torna `EndForming` idempotente (handler, watchdog e cancelamento podem chegar juntos) |
| 8 | Flags/caches stale | ✅ | `EnsureSingleLeader` e o detector releem vivos e `IamBoss` no momento; a checagem nunca roda dentro de `OnBotCreated` (§0.2) |
| 9 | Patch-points reconfirmados | ✅ | `BotSpawner.cs:981-995,1007,1012-1016`, `BotCreationDataClass.cs:142-146`, `ShallBeGroupParams.cs:13`, `BotBoss.cs:151-202`, `BossGroup.cs:18-29`, `GClass456.cs:80-104`, `Patches.cs:658,790-791` lidos em 2026-11-09 |
| 10 | Skill EFT inerte | N/A | — |
| 11 | Pacote FIKA próprio | N/A | — |

## 10. Resolução da review 02 (aceita pelo usuário em 2026-11-09)

- **PA-02-01:** extrair `CreateBotDataCoroutine(role, diff, count, spawnParams, Action<BotCreationDataClass> onDone)` de `SpawnGroupBotsCoroutine` (criação, nova tentativa em 0,1 s, recuo para dificuldade normal, pré-carregamento, PERF-INSTR). `SpawnGroupBotsCoroutine` passa a usá-la, sem mudar o comportamento. O chefe e cada guarda usam a mesma corrotina. Perfil nulo do chefe conta como tentativa falha.
- **PA-02-02:** handlers de chefe e de guarda numa lista de instância `_bossUnitHandlers`, removidos ao desassinar. `StopSpawnLoops` desassina todos (e os `g.Handler` de `_forming`) e limpa a lista, porque a Unity não roda o `finally` de corrotina parada.
- **PA-02-03:** guardas nascem em `boss.BotsGroup.BotZone` (recuo para a zona da unidade). O handler dos guardas fica assinado até o prazo da unidade (30/150 s) e liga cada guarda que nascer (`AddMember` + `OfferSelf` se o chefe está vivo e com `IamBoss`). O detector roda quando todos os guardas nasceram ou quando o prazo vence.
- **PA-02-04:** na 2ª tentativa, a zona é escolhida de novo com `GetZoneFromConfig(unit.Info, mapa, unit.Role)`, com recuo para a zona da 1ª. Os logs de aviso e de erro trazem a zona de cada tentativa.
- **PA-02-05:** método único `RequestModSpawn(zone, data, points)` com `IsGeneratingDynamicWave` em `try/finally`, usado por líder, seguidores, chefe e guardas. Janela de materialização do 021 aberta no chefe e nos guardas quando a instrumentação está ligada.
- **PA-02-06:** sem código aqui. O ponto do seguidor não passa pela checagem de bolha/visão do prefix (`Patches.cs:658`); a spec técnica do 030 recebe a obrigação de escolher o ponto do seguidor com `Choose(...)`, usando a referência do grupo.

## Histórico

| Data | Evento |
|---|---|
| 2026-11-09 | Spec técnica criada via `/create-technical-spec` |
| 2026-11-09 | Atualizada após a review 01: espera do líder limitada a 20 s com formação em corrotina separada (PA-01-01), `_hadPeerThisRaid` (PA-01-02), `_lastSpawnDeferred` (PA-01-03), critério de saída da fase 2C (PA-01-04) |
| 2026-11-09 | **Reescrita pela regra de liderança do usuário:** sem espera do líder (quem nasce primeiro lidera), ponto do grupo pela lista preenchida pelo prefix, `EnsureSingleLeader` só sem chefe vivo e nunca rebaixa, detector de dois chefes, chefe com guardas em corrotina solta com 2 tentativas e `StopSpawn`, fase 2C sem depender de log; removidos `LeaderBlockingWaitSeconds`, `FinishFormationDetached` e `_lastSpawnDeferred` |
| 2026-11-09 | Review técnica 02: 6 pontos aceitos pelo usuário e incorporados (§10) |
| 2026-11-09 | Implementado via `/code-mod` (verificação de build do cliente: 0 erros, 0 avisos) |
| 2026-11-09 | CR-01-03 (code review 01): §0.6, §1.B, §2, stub e fluxo corrigidos para `RequestModSpawn` + `LastChosenPoint` (a lista vazia impediria chefe e guardas de nascer) |
