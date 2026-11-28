# 018 — instrumentacao-tempo-spawn-stutter · Spec Técnica

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [018-instrumentacao-tempo-spawn-stutter-01-spec.md](018-instrumentacao-tempo-spawn-stutter-01-spec.md)
**Criado:** 2026-10-21

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT deve citar `arquivo.cs:linha`. Wiki SPT e fontes externas só como complemento.

## 1. Estratégia

Três componentes de medição, todos gated por uma `ConfigEntry<bool>` nova (`enablePerfInstrumentation`, default `false`) e marcados `// PERF-INSTR AUD-018-NN — temporary, remove after validation` (convenção da skill `spt-performance-analysis` §6):

1. **Monitor de quadro travado** — `Update()` novo em `DynamicSpawnManager` (hoje a classe não tem `Update()`, só coroutines) comparando `Time.unscaledDeltaTime` contra um limite configurável (`hitchThresholdMs`, default 50ms). Zero alocação quando abaixo do limite; só formata/loga no raro caso de detectar um quadro longo.
2. **Marcadores de fase na nossa própria coroutine** — `Time.realtimeSinceStartup` antes/depois de cada `yield return null`/`WaitForSeconds` que já envolve geração de perfil e pré-carregamento em [DynamicSpawnManager.cs:1206-1270](../../modded/Client/Components/DynamicSpawnManager.cs#L1206-L1270) (não precisa de Harmony — é código nosso).
3. **Cronômetro Harmony nos dois métodos internos do motor que já fazem a separação "montar" / "revelar"** — `BotCreatorClass.method_2` (monta + esconde) e `BotCreatorClass.method_3` (revela + ativa), resolvidos por assinatura (não pelo nome ofuscado, que pode mudar — csharp-mod-best-practices §3). Postfix só mede e loga; não alteramos nenhum valor de retorno nem comportamento.

**Por que `method_2`/`method_3` e não só os pontos que já controlamos:** confirmamos nesta sessão que `TryToSpawnInZoneAndDelay` (que é tudo que nosso código chama hoje, [:1282](../../modded/Client/Components/DynamicSpawnManager.cs#L1282), [:1318](../../modded/Client/Components/DynamicSpawnManager.cs#L1318), [:1381](../../modded/Client/Components/DynamicSpawnManager.cs#L1381)) não bloqueia a coroutine pelo tempo real da montagem — o padrão de assinar `OnBotCreated` antes e aguardar um `staggerDelay` fixo depois (em vez de aguardar o retorno da própria chamada) é a evidência disso no nosso código: se `TryToSpawnInZoneAndDelay` bloqueasse até o bot estar pronto, não haveria necessidade do callback. Então medir só "antes/depois dessa chamada" não captura o custo real de montar — só patcheando o método interno do motor (`method_2`) é que conseguimos o número de verdade.

**Confirmação de que isso mede o que queremos:** `method_2` é `async Task`, mas chama `Func_0(...)` → `LocalPlayer.Create` → `Player.Init(..., async: false)` ([LocalPlayer.cs:81](../../../../references/eft-decompiled/Assembly-CSharp/EFT/LocalPlayer.cs#L81), [Player.cs:28592](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L28592)) — com `async: false`, os pontos `if (async) await JobScheduler.Yield();` ([Player.cs:28595-28598](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L28595-L28598), [:28601-28604](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L28601-L28604)) nunca suspendem de verdade — então toda a cadeia até `PlayerBody.Init` ([PlayerBody.cs:575-656](../../../../references/eft-decompiled/Assembly-CSharp/EFT/PlayerBody.cs#L575-L656)) roda sincronamente, sem devolver o controle ao chamador antes de terminar. Isso significa que um Postfix do Harmony em `method_2` dispara **depois** que todo esse trabalho síncrono já aconteceu — captura o custo real. `method_3` ([BotCreatorClass.cs:193-206](../../../../references/eft-decompiled/Assembly-CSharp/BotCreatorClass.cs#L193-L206)) nem é `async` — é `void` comum, então o Postfix é trivialmente correto ali.

**Correlação com "é da nossa onda ou de outro mod/sistema":** o mod já liga/desliga uma flag estática (`IsGeneratingDynamicWave`) exatamente em volta de cada chamada a `TryToSpawnInZoneAndDelay` ([:1279](../../modded/Client/Components/DynamicSpawnManager.cs#L1279), [:1315](../../modded/Client/Components/DynamicSpawnManager.cs#L1315), [:1378](../../modded/Client/Components/DynamicSpawnManager.cs#L1378)). O Postfix dos cronômetros Harmony lê essa mesma flag pra decidir se o log pertence ao nosso fluxo ou a outro criador de bot (vanilla, outro mod) — sem precisar de nenhum estado novo.

**Alternativas descartadas:**
- *Medir só com `Time.realtimeSinceStartup` antes/depois das chamadas a `TryToSpawnInZoneAndDelay`* — descartada porque, como explicado acima, essa chamada não bloqueia pelo tempo real da montagem (o padrão de callback + `WaitForSeconds` fixo no código já prova isso).
- *Patchear por nome literal (`"method_2"`, `"method_3"`)* — descartada; resolvido por predicado de assinatura (tipos e contagem de parâmetros), igual a regra de `csharp-mod-best-practices` §3 pra alvo ofuscado.

## 2. Pontos de patch

| Alvo (Assembly) | Tipo | Motivo |
|---|---|---|
| `BotCreatorClass.method_2` — resolvido por assinatura `(Profile, GClass682, Action<BotOwner>, bool, CancellationToken) → Task`, não pelo nome ([BotCreatorClass.cs:151](../../../../references/eft-decompiled/Assembly-CSharp/BotCreatorClass.cs#L151)) | Prefix + Postfix (via `__state`) | Mede a fase de "montar" (chama a cadeia síncrona até `PlayerBody.Init`) |
| `BotCreatorClass.method_3` — resolvido por assinatura `(BotZone, BotOwner, Action<BotOwner>, Func<BotOwner, BotZone, BotsGroup>) → void` ([BotCreatorClass.cs:193](../../../../references/eft-decompiled/Assembly-CSharp/BotCreatorClass.cs#L193)) | Prefix + Postfix (via `__state`) | Mede a fase de "revelar/ativar" |

Nenhum dos dois patches muda `__result`, `__args` nem qualquer campo do jogo — só leem o relógio antes e depois. Pontos [:1206-1270](../../modded/Client/Components/DynamicSpawnManager.cs#L1206-L1270) (código do mod) recebem só marcadores de tempo inline, sem Harmony.

## 3. Novas propriedades F12 (BepInEx)

| Seção | Nome (EN) | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|---|---|
| `Debug Logs & Developer HUD` | `Enable Perf Instrumentation` | bool | `false` | — | Sim | Liga cronômetros temporários de diagnóstico (tempo de cada fase de spawn de bot + detecção de quadros travados). Gera log extra — deixe desligado em uso normal. Recurso temporário, será removido depois da investigação de stuttering. |
| `Debug Logs & Developer HUD` | `Hitch Threshold (ms)` | float | `50.0` | `16.0`–`500.0` | Sim | Duração de quadro (em milissegundos) a partir da qual é registrado como engasgo. Só tem efeito com "Enable Perf Instrumentation" ligado. |

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Client/Helpers/Settings.cs` | MODIFICAR | Adiciona `enablePerfInstrumentation` e `hitchThresholdMs` na seção de Debug já existente |
| `modded/Client/Components/DynamicSpawnManager.cs` | MODIFICAR | Adiciona `Update()` (monitor de quadro travado) e marcadores de tempo em volta da geração de perfil / pré-carregamento dentro de `SpawnGroupBotsCoroutine` |
| `modded/Client/Patches/PerfInstrumentationPatches.cs` | CRIAR | Dois patches Harmony (Prefix+Postfix) medindo `BotCreatorClass.method_2`/`method_3`, gated pela nova config |
| `PROPRIEDADES.md` | MODIFICAR | Documenta as duas novas `ConfigEntry` (seção Debug ainda não existia no documento — primeira entrada dela) |

## 5. Stubs de código

```csharp
// Trecho de modded/Client/Helpers/Settings.cs — dentro do método que já faz os outros config.Bind de debug
// PERF-INSTR AUD-018-01 — temporary, remove after validation
public static ConfigEntry<bool> enablePerfInstrumentation;
public static ConfigEntry<float> hitchThresholdMs;
// ... (no corpo do Init, junto dos outros binds de debugSection)
enablePerfInstrumentation = config.Bind(debugSection, "Enable Perf Instrumentation", false,
    new ConfigDescription("Liga cronômetros temporários de diagnóstico de stuttering no spawn de bots. Recurso temporário."));
hitchThresholdMs = config.Bind(debugSection, "Hitch Threshold (ms)", 50f,
    new ConfigDescription("Duração de quadro (ms) considerada um engasgo.", new AcceptableValueRange<float>(16f, 500f)));
```

```csharp
// Trecho de modded/Client/Components/DynamicSpawnManager.cs — novo método na classe
// PERF-INSTR AUD-018-02 — temporary, remove after validation
private void Update()
{
    if (!Settings.enablePerfInstrumentation.Value) return;

    float deltaMs = Time.unscaledDeltaTime * 1000f;
    if (deltaMs >= Settings.hitchThresholdMs.Value)
    {
        Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn][PERF-INSTR] Frame hitch: {deltaMs:F1}ms at t={Time.realtimeSinceStartup:F2}s (IsGeneratingDynamicWave={IsGeneratingDynamicWave})");
    }
}
```

```csharp
// Trecho de modded/Client/Components/DynamicSpawnManager.cs — dentro de SpawnGroupBotsCoroutine,
// envolvendo o bloco já existente (ref: DynamicSpawnManager.cs:1206-1270)
// PERF-INSTR AUD-018-03 — temporary, remove after validation
bool perfInstr = Settings.enablePerfInstrumentation.Value;
float t0 = perfInstr ? Time.realtimeSinceStartup : 0f;

var task = BotCreationDataClass.Create(botProfile, _botCreator, groupSize, _botsController.BotSpawner);
while (!task.IsCompleted)
{
    yield return null;
}

if (perfInstr)
    Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][PERF-INSTR] Profile gen: {(Time.realtimeSinceStartup - t0) * 1000f:F1}ms for {role} (group={groupSize})");

// ... (restante do bloco de retry/fallback inalterado) ...

// dentro do bloco de pré-carregamento, em volta de LoadBundlesAndCreatePools:
float t1 = perfInstr ? Time.realtimeSinceStartup : 0f;
var prewarmTask = poolManager.LoadBundlesAndCreatePools(/* ...argumentos inalterados... */);
while (!prewarmTask.IsCompleted)
{
    yield return null;
}
if (perfInstr)
    Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][PERF-INSTR] Pre-warm: {(Time.realtimeSinceStartup - t1) * 1000f:F1}ms for {allResourceKeys.Count} keys ({role})");
```

```csharp
// modded/Client/Patches/PerfInstrumentationPatches.cs
// PERF-INSTR AUD-018-04 — temporary, remove after validation
using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;
using TRLDynamicSpawn.Components;
using TRLDynamicSpawn.Helpers;
using UnityEngine;

namespace TRLDynamicSpawn.Patches
{
    // Mede a fase de "montar" (BotCreatorClass.method_2 — cadeia síncrona até PlayerBody.Init).
    // ref: BotCreatorClass.cs:151 — resolvido por assinatura, nome ofuscado não é pinado (AP-09).
    public class PerfInstrBuildPhasePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.GetDeclaredMethods(typeof(BotCreatorClass))
                .FirstOrDefault(m =>
                {
                    var p = m.GetParameters();
                    return m.ReturnType == typeof(System.Threading.Tasks.Task)
                        && p.Length == 5
                        && p[0].ParameterType == typeof(Profile)
                        && p[2].ParameterType == typeof(Action<BotOwner>)
                        && p[3].ParameterType == typeof(bool)
                        && p[4].ParameterType == typeof(System.Threading.CancellationToken);
                });
            // TODO confirmar: se o alvo não for encontrado (ex: assinatura mudou numa atualização do
            // jogo), GetTargetMethod retorna null — SPT.Reflection.Patching já trata isso sem derrubar
            // o mod (ref: corner case "degradação graciosa" da spec funcional).
        }

        [PatchPrefix]
        private static void Prefix(out Stopwatch __state)
        {
            __state = null;
            try
            {
                if (Settings.enablePerfInstrumentation.Value) __state = Stopwatch.StartNew();
            }
            catch (Exception ex)
            {
                Plugin.LogSource.LogError($"[TRL-DynamicSpawn][PERF-INSTR] Prefix (build) error: {ex.Message}");
            }
        }

        [PatchPostfix]
        private static void Postfix(Stopwatch __state)
        {
            try
            {
                if (__state == null) return;
                __state.Stop();
                Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][PERF-INSTR] BUILD phase: {__state.ElapsedMilliseconds}ms (OurWave={DynamicSpawnManager.IsGeneratingDynamicWave})");
            }
            catch (Exception ex)
            {
                Plugin.LogSource.LogError($"[TRL-DynamicSpawn][PERF-INSTR] Postfix (build) error: {ex.Message}");
            }
        }
    }

    // Mede a fase de "revelar/ativar" (BotCreatorClass.method_3).
    // ref: BotCreatorClass.cs:193 — resolvido por assinatura.
    public class PerfInstrRevealPhasePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.GetDeclaredMethods(typeof(BotCreatorClass))
                .FirstOrDefault(m =>
                {
                    var p = m.GetParameters();
                    return m.ReturnType == typeof(void)
                        && p.Length == 4
                        && p[0].ParameterType == typeof(BotZone)
                        && p[1].ParameterType == typeof(BotOwner)
                        && p[2].ParameterType == typeof(Action<BotOwner>);
                });
        }

        [PatchPrefix]
        private static void Prefix(out Stopwatch __state)
        {
            __state = null;
            try
            {
                if (Settings.enablePerfInstrumentation.Value) __state = Stopwatch.StartNew();
            }
            catch (Exception ex)
            {
                Plugin.LogSource.LogError($"[TRL-DynamicSpawn][PERF-INSTR] Prefix (reveal) error: {ex.Message}");
            }
        }

        [PatchPostfix]
        private static void Postfix(Stopwatch __state)
        {
            try
            {
                if (__state == null) return;
                __state.Stop();
                Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][PERF-INSTR] REVEAL phase: {__state.ElapsedMilliseconds}ms (OurWave={DynamicSpawnManager.IsGeneratingDynamicWave})");
            }
            catch (Exception ex)
            {
                Plugin.LogSource.LogError($"[TRL-DynamicSpawn][PERF-INSTR] Postfix (reveal) error: {ex.Message}");
            }
        }
    }
}
```

> **TODO confirmar (precisa de decisão/validação):** os predicados de assinatura acima foram montados a partir da leitura do decompile desta sessão ([BotCreatorClass.cs](../../../../references/eft-decompiled/Assembly-CSharp/BotCreatorClass.cs)) e **não foram testados compilando contra o Assembly real** — isso só acontece no `/compile-mod`. Se `GClass682`/`BotOwner`/`Profile` não forem exatamente esses tipos no Assembly referenciado pelo projeto, o predicado precisa ajustar. Registrar no as-build se precisou mudar.

## 6. Fluxo de dados

```
[A] SpawnGroupBotsCoroutine inicia (DynamicSpawnManager.cs:1180)
  → [B] marcador de tempo: antes/depois de BotCreationDataClass.Create (:1206) → log "Profile gen: Xms"
  → [C] marcador de tempo: antes/depois de LoadBundlesAndCreatePools (:1258) → log "Pre-warm: Xms"
  → [D] TryToSpawnInZoneAndDelay (:1282/:1318/:1381) → dispara a cadeia interna do motor
        → [E] BotCreatorClass.method_2 (monta) — Harmony Prefix/Postfix mede → log "BUILD phase: Xms"
        → [F] BotCreatorClass.method_3 (revela) — Harmony Prefix/Postfix mede → log "REVEAL phase: Xms"
  → [G] Update() (todo quadro, independente de spawn) → se Time.unscaledDeltaTime > limite → log "Frame hitch: Xms at t=Y"
  → [H] leitura manual do log após a raid: cruzar timestamps de E/F com os de G pra ver qual fase
        coincidiu com cada hitch detectado
```

## 7. Riscos e dependências

- **Patches existentes:** nenhum outro patch do mod toca `BotCreatorClass`. Os dois novos patches são só leitura de tempo (Prefix/Postfix sem modificar `__result`/`__args`) — risco de efeito colateral funcional é mínimo.
- **Resolução de assinatura pode falhar numa atualização do jogo:** coberto pelo corner case "degradação graciosa" da spec funcional — `GetTargetMethod` retornando `null` já é tratado pelo framework de patch do SPT sem derrubar o mod; o log de erro resultante é aceitável (o usuário disse explicitamente que não se preocupa com isso, mas o código não deve crashar).
- **Volume de log:** com a instrumentação ligada numa raid cheia, o `Update()` roda todo quadro (~60-144x/s) — mas só aloca/loga no raro caso de hitch, então o volume de log fica proporcional a quantos engasgos realmente acontecem, não à taxa de quadros. Os logs de fase (B, C, E, F) são por bot/por esquadrão — baixo volume mesmo em raids com muitos spawns.
- **Compatibilidade com outros mods que também criam bots via `BotCreatorClass`:** os Postfixes disparam pra qualquer criação de bot no processo (vanilla, outros mods), não só a nossa — por isso o log inclui `OurWave={IsGeneratingDynamicWave}`, permitindo filtrar depois. Nenhuma mudança de comportamento é introduzida pra esses outros casos.
- **Ordem de inicialização:** os patches Harmony são registrados em `Awake()` do plugin (padrão já usado pelo mod pra todos os outros patches) — sem necessidade de mudança na ordem de registro existente.

## 8. Checklist de implementação

- [x] Adicionar `enablePerfInstrumentation` e `hitchThresholdMs` em `Settings.cs`, seção `Debug Logs & Developer HUD`.
- [x] Adicionar `Update()` em `DynamicSpawnManager.cs` com o monitor de quadro travado.
- [x] Adicionar marcadores de tempo em volta da geração de perfil e do pré-carregamento dentro de `SpawnGroupBotsCoroutine`.
- [x] Criar `PerfInstrumentationPatches.cs` com os dois patches Harmony (build + reveal), registrados em `Plugin.cs` junto dos demais.
- [ ] Compilar (`/compile-mod TRL-DynamicSpawn`, build local — sem instalar no jogo) e confirmar que os predicados de assinatura encontram os métodos (log de sucesso do Harmony, sem exceção de patch ausente). **(pendente)**
- [x] Documentar as duas novas `ConfigEntry` em `PROPRIEDADES.md` (seção Debug, hoje inexistente no documento).
- [ ] Teste manual — raid com `Enable Perf Instrumentation` ligado: confirmar que aparecem logs de `Profile gen`, `Pre-warm`, `BUILD phase`, `REVEAL phase` pra cada bot de uma onda, e que o intervalo entre o `BUILD phase` do líder e do primeiro seguidor de um esquadrão corresponde ao `smoothSpawningDelay` configurado.
- [ ] **Validação da própria medição (PA-01-02):** comparar `BUILD phase` de um bot com equipamento visivelmente pesado (arma toda modada) contra o tempo observado entre o fim do `Pre-warm` e o bot aparecer na tela. Se `BUILD phase` vier consistentemente abaixo de ~5-10ms mesmo pra bots pesados, é sinal de que o Postfix do Harmony está disparando antes do trabalho síncrono terminar (risco de método `async`) — nesse caso, reportar e não confiar nesse número até mover o ponto de medição pra mais perto de `PlayerBody.Init`/`Player.Init`.
- [ ] Teste manual — mesma raid: confirmar que qualquer `Frame hitch` registrado tem uma fase (`BUILD`/`REVEAL`/outra) com timestamp próximo, ou confirmar explicitamente a ausência de correlação se não houver.
- [ ] Teste manual — `Enable Perf Instrumentation` desligado (padrão): confirmar que nenhum log `[PERF-INSTR]` aparece.
- [ ] Atualizar `018-...-05-asbuild.md` com os números reais coletados (tempo médio de BUILD, de REVEAL, se ainda há hitch isolado por bot).

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | N/A | `Update()` e os marcadores de coroutine vivem no mesmo `DynamicSpawnManager` já destruído/recriado por raid (padrão existente, não tocado); patches Harmony são globais e já fazem early-return pelo config check. |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | N/A | Patches não reagem a ação de player; medem criação de bot, que já é host-only (guest nunca chama `BotCreatorClass` pra gerar bot — `DynamicSpawnManagerPatch.cs:25-29`, não tocado). |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; overrides auditados — AP-03 | ✅ | `method_2`/`method_3` resolvidos por predicado de assinatura (tipo de retorno + parâmetros), não por nome literal. §1, §5. `BotCreatorClass` não tem subclasses/overrides conhecidas (classe `public class` sem `virtual` nos métodos alvo) — não há cadeia de override a auditar aqui. |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | N/A | Patches são só leitura de tempo — não escrevem em `__result`/`__args`/nenhum campo do jogo. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | Nenhum estado novo acumulado entre raids — `Update()` só loga no instante, cronômetros Harmony usam `__state` por chamada (sem campo estático). §1 da spec funcional. |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade — AP-05 | ✅ | `enablePerfInstrumentation` (bool, default false) e `hitchThresholdMs` (float, 16-500ms, default 50) documentados em §3, sem ambiguidade de unidade (ms, explícito no nome e no tooltip). |
| 7 | Re-invocação de método patcheado tem reentry-guard — AP-07 | N/A | Patches não re-invocam `method_2`/`method_3`; só leem tempo antes/depois. |
| 8 | Flags/caches de intercept validados contra o contexto atual após troca — AP-08 | N/A | Sem cache de operação/arma/tela envolvido. |
| 9 | Todo patch-point reconfirmado no `.cs` do dump — AP-09 | ✅ | `BotCreatorClass.cs:151` (method_2) e `:193` (method_3) lidos nesta sessão; `LocalPlayer.cs:81`, `Player.cs:28592-28633`, `PlayerBody.cs:575-656` conferidos pra justificar por que medir `method_2` captura o custo real (§1). |
| 10 | Skill EFT usada como lever confirmada não-inerte — AP-10 | N/A | Não usa skill do EFT como alavanca. |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Sem `INetSerializable`; instrumentação é host-only, sem rede. |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-21 | Spec técnica criada via `/create-technical-spec` |
| 2026-10-21 | Review 01 resolvida: PA-01-01 (try/catch adicionado nos 4 métodos de patch) e PA-01-02 (passo de validação da própria medição adicionado ao checklist §8) — ver [018-...-03-spec-tech-review-01.md](018-instrumentacao-tempo-spawn-stutter-03-spec-tech-review-01.md) |
