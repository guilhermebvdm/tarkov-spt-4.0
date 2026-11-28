# 021 — medir-janela-real-spawn-bot · Spec Técnica

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [021-medir-janela-real-spawn-bot-01-spec.md](021-medir-janela-real-spawn-bot-01-spec.md)
**Criado:** 2026-10-23

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT deve citar `arquivo.cs:linha`. Wiki SPT e fontes externas só como complemento.

## 1. Estratégia

**Achado-chave desta investigação:** o gargalo não é falta de instrumentação no Assembly — é que o cronômetro do próprio mod (`IsGeneratingDynamicWave`, [`DynamicSpawnManager.cs:1325-1332`](../../modded/Client/Components/DynamicSpawnManager.cs#L1325)) fecha a janela logo após **disparar** a chamada de spawn, não depois do bot existir. A cadeia real é:

```
DynamicSpawnManager.SpawnGroupBotsCoroutine()
  → BotSpawner.TryToSpawnInZoneAndDelay(...)       [não awaited pelo mod — "fire and forget" do ponto de vista do mod]
    → BotCreatorClass.ActivateBot(...)              [BotCreatorClass.cs:166-173]
      → BotCreatorClass.method_0(...)               [BotCreatorClass.cs:107-132, async Task]
        → BotCreatorClass.method_2(...)             [BotCreatorClass.cs:151-164, async Task — "BUILD phase", já patcheado pelo item 018]
          → await Func_0(gameWorld, profile, pos)   [BotCreatorClass.cs:153 — delegate injetado no construtor]
```

Em partida FIKA Coop no host, `Func_0` **é** `HostGameController.CreateBot` ([`HostGameController.cs:579`](../../../FIKA/modded-V4/Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs#L579): `BotCreatorClass botCreator = new(this, botsPresets, CreateBot);` — a assinatura de `CreateBot` (`private async Task<LocalPlayer> CreateBot(GameWorld, Profile, Vector3)`, [`HostGameController.cs:195`](../../../FIKA/modded-V4/Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs#L195)) bate exatamente com o parâmetro `Func<GameWorld, Profile, Vector3, Task<LocalPlayer>> playerCreator` do construtor de `BotCreatorClass` ([`BotCreatorClass.cs:99`](../../../../references/eft-decompiled/Assembly-CSharp/BotCreatorClass.cs#L99))). E `CreateBot` é exatamente o método que, quando há peers conectados, **aguarda** `WaitForPlayersToLoadBotProfile(netId)` ([`HostGameController.cs:256-258`](../../../FIKA/modded-V4/Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs#L256), implementação em `:308-335`, timeout de 120s em `:83`) antes de criar o bot de fato.

Ou seja: **a espera pelo peer está dentro do `await Func_0(...)` de `method_2`**. Harmony patcheia o método "kick-off" de uma `async Task` — o Postfix dispara quando a *state machine* chega ao primeiro `await` que não completa de forma síncrona, não quando a `Task` retornada efetivamente termina. Como `method_2` começa com `await Func_0(...)` e `Func_0`/`CreateBot` quase sempre não completa de forma síncrona (ele mesmo faz `await Task.Delay(...)` dentro do loop de `WaitForPlayersToLoadBotProfile`), o Postfix de `PerfInstrBuildPhasePatch` ([`PerfInstrumentationPatches.cs:54-67`](../../modded/Client/Patches/PerfInstrumentationPatches.cs#L54)) dispara **quase instantaneamente**, sem medir a espera real. A fase "REVEAL" (`method_3`, [`BotCreatorClass.cs:193-206`](../../../../references/eft-decompiled/Assembly-CSharp/BotCreatorClass.cs#L193)) **não** tem esse problema — é 100% síncrona (sem `await`), então o cronômetro dela já está correto.

**Achado complementar (decisivo pra correção mais simples):** `callback(botOwner)` dentro de `method_2` ([`BotCreatorClass.cs:162`](../../../../references/eft-decompiled/Assembly-CSharp/BotCreatorClass.cs#L162)) só executa **depois** do `await Func_0(...)` terminar — e essa `callback` é a mesma cadeia que termina chamando `method_3` (REVEAL, síncrono) e, por fim, o `callback` original passado para `BotSpawner`, que é o que dispara o evento `OnBotCreated` que `DynamicSpawnManager` já consome hoje ([`DynamicSpawnManager.cs:57`](../../modded/Client/Components/DynamicSpawnManager.cs#L57), e já usado pra correlacionar um bot específico no spawn escalonado de esquadrão em [`:1352-1360`](../../modded/Client/Components/DynamicSpawnManager.cs#L1352)). **Ou seja: `OnBotCreated` já fecha depois da espera de peer do FIKA, sem precisar tocar em nada do FIKA nem do `BotCreatorClass`.** A correção principal deste item é só usar esse evento como sinal de fim de janela no lugar certo, com correlação por `Profile.Id` (mesmo padrão já usado em `:1352-1360`).

**Estratégia (2 patches, nenhum novo arquivo):**
1. **Principal** — `DynamicSpawnManager.cs`: trocar o `IsGeneratingDynamicWave = true/false` do caminho de bot único (`:1325-1332`) por um rastreador de janela por `Profile.Id`, fechado pelo `OnBotCreated` (reaproveitando o padrão de `:1352-1360`), com teto de segurança pra não vazar se o bot nunca for criado (cancelamento, erro). O monitor de hitch (`:79-88`) passa a reportar esse rastreador em vez de (ou junto com) `IsGeneratingDynamicWave`.
2. **Secundário (diagnóstico complementar)** — `PerfInstrumentationPatches.cs`: corrigir o Postfix de `PerfInstrBuildPhasePatch` pra capturar o `Task __result` de `method_2` e só parar o cronômetro quando essa `Task` **de fato completa** (`ContinueWith`), não quando o método kick-off retorna. Mantém o formato de log existente, só corrige o que ele mede.

## 2. Pontos de patch

| Alvo (Assembly/Mod) | Tipo | Motivo |
|---|---|---|
| [`DynamicSpawnManager.cs:1319-1334`](../../modded/Client/Components/DynamicSpawnManager.cs#L1319) | Edição direta (não-patch, código do mod) | Caminho de bot único — trocar janela síncrona por janela correlacionada via `OnBotCreated` |
| [`DynamicSpawnManager.cs:79-88`](../../modded/Client/Components/DynamicSpawnManager.cs#L79) | Edição direta (não-patch, código do mod) | Monitor de hitch — reportar a janela real em vez de `IsGeneratingDynamicWave` sozinho |
| [`PerfInstrumentationPatches.cs:40-67`](../../modded/Client/Patches/PerfInstrumentationPatches.cs#L40) | Edição de Postfix existente | Corrigir medição da fase BUILD pra aguardar a `Task` real de `method_2`, não o retorno do kick-off |
| [`BotCreatorClass.cs:151`](../../../../references/eft-decompiled/Assembly-CSharp/BotCreatorClass.cs#L151) (`method_2`) | Alvo já patcheado (sem mudança de target) | Confirma por que o Postfix atual mede ~0ms em partida com FIKA host — só leitura/evidência, não um novo ponto de patch |

## 3. Novas propriedades F12 (BepInEx)

Nenhuma `ConfigEntry` nova. Reaproveita `enablePerfInstrumentation` e `hitchThresholdMs` já existentes ([`Settings.cs:32-33`](../../modded/Client/Helpers/Settings.cs#L32), documentadas em `PROPRIEDADES.md` § "Debug Logs & Developer HUD").

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Client/Components/DynamicSpawnManager.cs` | MODIFICAR | Janela de materialização por `Profile.Id` no caminho de bot único (substitui `IsGeneratingDynamicWave` nesse trecho); monitor de hitch passa a reportar a janela; limpeza da janela nos hooks de fim de raid; log explícito ao alternar `enablePerfInstrumentation` em runtime |
| `modded/Client/Patches/PerfInstrumentationPatches.cs` | MODIFICAR | Postfix de `PerfInstrBuildPhasePatch` passa a aguardar a conclusão real da `Task` de `method_2` antes de parar o cronômetro |

## 5. Stubs de código

> `IsGeneratingDynamicWave` **permanece inalterado** (outros trechos do mod — ex. esquadrão escalonado, `:1361`/`:1424` — continuam usando-o do jeito que está; não é escopo deste item mexer neles). O novo rastreador é um mecanismo **adicional**, específico pra instrumentação, que cobre o caminho de bot único e serve de base pro monitor.

```csharp
// modded/Client/Components/DynamicSpawnManager.cs — novo bloco de estado, perto de IsGeneratingDynamicWave (linha 22)
// ref: 021 — rastreia, por Profile.Id, o intervalo real entre "mod disparou o spawn" e "OnBotCreated
// confirmou o bot pronto" (cobre a espera de peer do FIKA — ver método_2/CreateBot na spec técnica §1).
// Só populado quando Settings.enablePerfInstrumentation está ligado (zero custo em uso normal).
private static readonly Dictionary<string, float> _materializingWindows = new Dictionary<string, float>();

// Teto de segurança: o próprio FIKA desiste de esperar peer em 120s (HostGameController.cs:83).
// 150s dá margem pra não fechar a janela um instante antes do log de timeout do FIKA aparecer.
private const float MaterializationSafetyTimeoutSeconds = 150f;

public static int MaterializingBotCount => _materializingWindows.Count;

// Chamado antes de disparar TryToSpawnInZoneAndDelay no caminho de bot único.
private static void OpenMaterializationWindow(string profileId)
{
    if (!Settings.enablePerfInstrumentation.Value || string.IsNullOrEmpty(profileId)) return;
    _materializingWindows[profileId] = Time.realtimeSinceStartup;
}

// Assinado em OnBotCreated (filtra pelo Profile.Id, mesmo padrão de onLeaderCreated/onFollowerCreated
// em :1352-1360) e também varrido pelo monitor de hitch (Update(), :79-88) pra fechar janelas órfãs
// que estouraram o teto de segurança (bot cancelado/erro — nunca dispara OnBotCreated).
private static void CloseMaterializationWindow(string profileId, string reason)
{
    if (!_materializingWindows.TryGetValue(profileId, out var startedAt)) return;
    _materializingWindows.Remove(profileId);
    if (Settings.enableDebugLogs.Value)
    {
        float elapsedMs = (Time.realtimeSinceStartup - startedAt) * 1000f;
        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][PERF-INSTR] Bot materialization window closed ({reason}): {elapsedMs:F1}ms");
    }
}

// Chamado em RaidLifecycle.OnWorldDestroyed() / OnRaidEnd() — csharp-mod-best-practices §1:
// coleção estática raid-scoped precisa de ponto de limpeza explícito.
public static void ClearMaterializationWindows()
{
    _materializingWindows.Clear();
}
```

```csharp
// modded/Client/Components/DynamicSpawnManager.cs:1319-1334 — caminho de bot único, versão corrigida
int squadCount = botResult.Profiles.Count;
if (squadCount == 1)
{
    if (Settings.enableDebugLogs.Value)
        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] SINGLE BOT SPAWN: {role} ({diff}) in {zone.NameZone}");

    string targetProfileId = botResult.Profiles[0]?.Id;
    Action<BotOwner> onMaterialized = null;
    if (targetProfileId != null)
    {
        OpenMaterializationWindow(targetProfileId);
        onMaterialized = (b) =>
        {
            if (b?.Profile != null && b.Profile.Id == targetProfileId)
            {
                CloseMaterializationWindow(targetProfileId, "OnBotCreated");
                _botsController.BotSpawner.OnBotCreated -= onMaterialized;
            }
        };
        _botsController.BotSpawner.OnBotCreated += onMaterialized;
    }

    IsGeneratingDynamicWave = true;
    try
    {
        _botsController.BotSpawner.TryToSpawnInZoneAndDelay(zone, botResult, false, true, null, true);
    }
    finally
    {
        IsGeneratingDynamicWave = false;
    }
    // onMaterialized permanece assinado — fecha quando o bot realmente existir, ou é varrido
    // pelo teto de segurança no monitor se o spawn for cancelado/falhar.
}
```

```csharp
// modded/Client/Components/DynamicSpawnManager.cs:79-88 — monitor de hitch, versão corrigida
private void Update()
{
    if (!Settings.enablePerfInstrumentation.Value) return;

    float deltaMs = Time.unscaledDeltaTime * 1000f;
    if (deltaMs >= Settings.hitchThresholdMs.Value)
    {
        // ref: 021 — reporta tanto a chamada síncrona quanto a janela real de materialização
        // (cobre a espera de peer do FIKA no host)
        Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn][PERF-INSTR] Frame hitch: {deltaMs:F1}ms at t={Time.realtimeSinceStartup:F2}s (SyncCall={IsGeneratingDynamicWave}, MaterializingBots={MaterializingBotCount})");
    }

    // Varredura de segurança: fecha janelas órfãs (bot nunca criado — cancelado/erro) sem precisar
    // de evento. Dict pequeno (limitado a bots em voo, tipicamente < 10) — custo desprezível mesmo
    // todo frame, e só roda com a instrumentação ligada (mesmo gate do resto deste monitor).
    if (_materializingWindows.Count > 0)
    {
        float now = Time.realtimeSinceStartup;
        List<string> expired = null;
        foreach (var kv in _materializingWindows)
        {
            if (now - kv.Value >= MaterializationSafetyTimeoutSeconds)
            {
                (expired ??= new List<string>()).Add(kv.Key);
            }
        }
        if (expired != null)
        {
            foreach (var profileId in expired)
            {
                CloseMaterializationWindow(profileId, "safety-timeout");
            }
        }
    }
}
```

```csharp
// modded/Client/Helpers/Settings.cs — log explícito ao alternar a propriedade em runtime
// (resolve o critério de aceite "parada de log sem essa linha = causa foi outra"), chamado uma vez
// no Awake() do Plugin, junto do resto do Settings.Init(config)
enablePerfInstrumentation.SettingChanged += (sender, args) =>
{
    Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][PERF-INSTR] 'Enable Perf Instrumentation' alternado para {enablePerfInstrumentation.Value} via painel F12.");
};
```

```csharp
// modded/Client/Patches/PerfInstrumentationPatches.cs — Postfix corrigido de PerfInstrBuildPhasePatch
// ref: BotCreatorClass.cs:151 — method_2 é `async Task`; o Postfix do Harmony dispara no primeiro
// await que não completa de forma síncrona (praticamente imediato aqui), não na conclusão real da
// Task. Em host FIKA com peers, essa Task só completa depois de CreateBot/WaitForPlayersToLoadBotProfile
// (HostGameController.cs:256-258, :308-335) — corrigir aguardando __result.
[PatchPostfix]
private static void Postfix(System.Threading.Tasks.Task __result, Stopwatch __state)
{
    if (__state == null) return;
    if (__result == null)
    {
        __state.Stop();
        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][PERF-INSTR] BUILD phase: {__state.ElapsedMilliseconds}ms (OurWave={DynamicSpawnManager.IsGeneratingDynamicWave})");
        return;
    }
    // ContinueWith roda a continuação quando a Task real termina — pode cair fora da main thread;
    // só fazemos leitura de campo estático + log (BepInEx ManualLogSource), nunca API da Unity aqui
    // (csharp-mod-best-practices §2).
    __result.ContinueWith(_ =>
    {
        try
        {
            __state.Stop();
            Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][PERF-INSTR] BUILD phase (completo, inclui espera de peer FIKA se host): {__state.ElapsedMilliseconds}ms (OurWave={DynamicSpawnManager.IsGeneratingDynamicWave})");
        }
        catch (System.Exception ex)
        {
            Plugin.LogSource.LogError($"[TRL-DynamicSpawn][PERF-INSTR] Postfix (build, continuation) error: {ex.Message}");
        }
    }, System.Threading.Tasks.TaskScheduler.Default);
}
```

## 6. Fluxo de dados

```
[A] DynamicSpawnManager dispara spawn (bot único)
  → [B] OpenMaterializationWindow(profileId) + assina OnBotCreated correlacionado
    → [C] BotSpawner.TryToSpawnInZoneAndDelay → BotCreatorClass.ActivateBot (BotCreatorClass.cs:166)
      → [D] method_0 → method_2 (BUILD, BotCreatorClass.cs:151) → await Func_0(...)
        → [E] (host FIKA) HostGameController.CreateBot → WaitForPlayersToLoadBotProfile
              (HostGameController.cs:195, :308-335 — até 120s)
        → [F] method_2 retoma após o await, chama callback(botOwner) (BotCreatorClass.cs:162)
          → [G] method_3 (REVEAL, síncrono, BotCreatorClass.cs:193) → callback original
            → [H] BotSpawner dispara OnBotCreated(bot)
              → [I] onMaterialized correlaciona por Profile.Id → CloseMaterializationWindow
                → [J] monitor de hitch (Update(), :79-88) já reporta MaterializingBots=0 corretamente
```

O monitor de hitch amostra o estado a cada frame; qualquer travada detectada entre [B] e [I] é atribuída corretamente à janela de materialização — incluindo o trecho [E], que hoje (`IsGeneratingDynamicWave`/BUILD phase atual) fica invisível.

## 7. Riscos e dependências

- **Dependência do evento `OnBotCreated` em partida sem FIKA (solo/SPT puro):** nesse caso `Func_0` é a implementação vanilla (não `HostGameController.CreateBot`), sem espera de peer — a janela simplesmente fecha rápido, igual hoje. Nenhuma mudança de comportamento funcional, só a métrica passa a ser mais precisa (geralmente ~0 diferença do que já era medido).
- **`OnBotCreated` pode nunca disparar** se o spawn for cancelado/falhar (zona inválida, perfil rejeitado, cancellationToken) — coberto pelo teto de segurança de 150s no monitor (§5), que fecha a janela órfã e loga como `safety-timeout` em vez de travar pra sempre.
- **`ContinueWith` sem `TaskScheduler.FromCurrentSynchronizationContext()`:** a continuação de `PerfInstrBuildPhasePatch` pode rodar numa thread do pool. Só faz log (thread-safe) e leitura de `bool` estático (seguro) — nenhuma API Unity tocada ali (csharp-mod-best-practices §2). Se uma mudança futura quiser tocar algo Unity-side nessa continuação, precisa marshalling explícito pra main thread primeiro.
- **Patches existentes que também tocam `BotCreatorClass`:** `PerfInstrRevealPhasePatch` (mesmo arquivo) — sem conflito, alvo diferente (`method_3`, não `method_2`), e não precisa de correção (síncrono, já mede certo).
- **Reentrância do padrão `OnBotCreated += / -=`:** já existe precedente idêntico no esquadrão escalonado (`:1352-1360`, `:1415-1423`) — este item só adiciona um terceiro assinante independente (não interfere nos outros dois, cada um filtra pelo próprio `Profile.Id`).
- **Compatibilidade com outros mods que também assinam `OnBotCreated`:** evento multicast padrão do `BotSpawner` — qualquer assinante recebe a notificação independentemente dos outros; nenhum risco de conflito.

## 8. Checklist de implementação

- [x] Adicionar `_materializingWindows`, `MaterializationSafetyTimeoutSeconds`, `MaterializingBotCount`, `OpenMaterializationWindow`, `CloseMaterializationWindow` em `DynamicSpawnManager.cs` (limpeza reaproveitou o `ClearStaticState()` já existente em vez de um método novo — ver asbuild).
- [x] Trocar o caminho de bot único (`:1319-1334`) pra abrir/fechar a janela via correlação `OnBotCreated`, mantendo `IsGeneratingDynamicWave` como está.
- [x] Atualizar o monitor de hitch (`Update()`, `:79-88`) pra logar `MaterializingBots` e varrer janelas órfãs pelo teto de segurança.
- [x] Limpar `_materializingWindows` no fim de raid — reaproveitado `DynamicSpawnManager.ClearStaticState()` (já chamado por `RaidLifecycle.OnRaidEnd`, `RaidLifecycle.cs:52-53`), em vez de criar um método de limpeza separado.
- [x] Assinar `enablePerfInstrumentation.SettingChanged` no `Plugin.Awake`, logo após `Settings.Init(Config)`, pra logar toggle manual em runtime.
- [x] Corrigir o Postfix de `PerfInstrBuildPhasePatch` em `PerfInstrumentationPatches.cs` pra aguardar `__result` via `ContinueWith`.
- [ ] Testar em raid solo (sem FIKA) — confirmar que a janela fecha praticamente junto com a chamada síncrona, sem regressão de comportamento.
- [ ] Repetir o cenário de teste de referência (host com ondas ativas + peer entrando em raid em andamento) e confirmar que hitches durante a espera de peer aparecem com `MaterializingBots > 0` no log.
- [ ] Confirmar a causa da parada de log de 2026-10-21: repetir o teste com o fix de toggle-log e ver se a parada se repete (bug real) ou nunca mais acontece (foi toggle manual não registrado antes).

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes (`GameWorld.OnDestroy` + `BaseLocalGame.Stop`) — AP-01 | ✅ | `ClearMaterializationWindows()` chamado em `RaidLifecycle.OnRaidEnd` (`:42`) e `OnWorldDestroyed` (`:59`), ambos já idempotentes/existentes — este item só adiciona uma chamada a mais, não um hook novo |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | N/A | Não reage a ação de player; reage a evento de ciclo de vida de bot (`OnBotCreated`), já filtrado por `Profile.Id` do próprio bot alvo |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; TODOS os overrides auditados — AP-03 | N/A | `PerfInstrBuildPhasePatch` já resolvia `method_2` por assinatura antes deste item (item 018); este item só muda o Postfix, não o `GetTargetMethod()` |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | N/A | Não muta estado de jogo nenhum — só leitura (`Stopwatch`, `Dictionary` interno do mod, logs) |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | `_materializingWindows` é `static`; limpo em `OnRaidEnd`/`OnWorldDestroyed` (§8) — ambos cobrem extração/morte/MIA (`RaidLifecycle.cs:42`) e alt-F4/fim abrupto de cena (`:59`) |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade (incl. estado neutro) — AP-05 | N/A | Nenhuma `ConfigEntry` nova (§3) |
| 7 | Re-invocação de método patcheado tem reentry-guard/`ReversePatch` (sem recursão infinita) — AP-07 | N/A | Nenhum patch chama de volta o método que ele mesmo patcheia |
| 8 | Flags/caches de intercept validados contra o contexto atual após troca (arma/operação/tela) — AP-08 | N/A | Não há cache de contexto de arma/operação/tela envolvido |
| 9 | Todo patch-point reconfirmado no `.cs` do dump (não só no recon); "não existe" conferido no `types-index.json`, nunca num grep vazio — AP-09 | ✅ | `method_2`/`method_3` de `BotCreatorClass` lidos diretamente em `references/eft-decompiled/Assembly-CSharp/BotCreatorClass.cs:99-225` (não é alvo novo — já confirmado pelo item 018; este item só leu o corpo pra entender o comportamento assíncrono) |
| 10 | Skill EFT usada como lever confirmada não-inerte (`SkillsSettings` ≠ `[]` no `globals.json`); se inerte, efeito entregue por patch direto — AP-10 | N/A | Não usa skill do EFT como alavanca |
| 11 | Pacote FIKA próprio: envelope de comprimento + só `TryGet*` + flag `Valid`, campos resetados no `Deserialize`, envio só na main thread, registro por instância/evento (nunca `bool`), zero `UnregisterPacket`, airbag com throttle em todo callback — AP-11 | N/A | Não declara pacote `INetSerializable` próprio |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-23 | Spec técnica criada via `/create-technical-spec` |
