# 028 — Bot acorda do desmaio desorientado · Spec Técnica

**Mod:** TRL-ImmersiveCombatMedicine
**Spec funcional:** [028-bot-acorda-desorientado-01-spec.md](028-bot-acorda-desorientado-01-spec.md)
**Criado:** 2026-11-08

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT cita `arquivo.cs:linha`. Fork de trabalho: `modded-V5` (decisão do usuário: sem fork V6).

## 1. Estratégia

**Não há Harmony patch novo no caminho quente de tiro.** O efeito é uma pequena máquina de estados por bot (`TraumaBotDaze`) disparada no ponto em que o ICM já acorda o bot (`MainLoopPatch`, ramo `IsAI`, CASO 2 — [MovementPatches.cs:53-84](../../modded-V5/Patches/Trauma/MovementPatches.cs)) e conduzida pelo mesmo `Player.LateUpdate` (Postfix já existente), **só enquanto houver entradas ativas** (early-out por contador — zero custo fora do efeito).

**Fase 1 (desorientado), só com APIs canônicas do próprio bot (AP-04):**

| Necessidade | API canônica | Evidência |
|---|---|---|
| Não atirar / não mirar | `ShootData.BlockFor(period)` renovado a cada tick — empurra `NextFingerDownCan` e solta o dedo; `Shoot()` é o gargalo único (vanilla **e** SAIN chamam `ShootData.Shoot()`; `il-index callers ShootData::Shoot`: `UpdateNodeByBrain` ×2, `BotReload.TryStopReload`, `SAINShootData.ShootWhenAimComplete`, `ManualShootClass.TryShoot`) | [ShootData.cs:164](../../../../references/eft-decompiled/Assembly-CSharp/ShootData.cs#L164), [:206](../../../../references/eft-decompiled/Assembly-CSharp/ShootData.cs#L206), [:339](../../../../references/eft-decompiled/Assembly-CSharp/ShootData.cs#L339); uso vanilla de `BlockFor`: `GClass441.cs:229`, `GClass109.cs:122` |
| Perder o alvo e baixar a mira | `AimingManager.CurrentAiming.LoseTarget()` em **todo tick** da fase 1 (`Status=NoTarget`, `HardAim=false`, `SetAim(false)`; mesma chamada do `AggroHelper.PauseBot`) | [BotOwner.cs:186](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotOwner.cs#L186), [BotAimingClass.cs:377](../../../../references/eft-decompiled/Assembly-CSharp/BotAimingClass.cs#L377); `AggroHelper.cs` (PauseBot) |
| Sem sprint | `Mover.SprintPause(period)` → `NoSprint` → `Sprint()` chama `Player.EnableSprint(false)` | [BotMover.cs:203](../../../../references/eft-decompiled/Assembly-CSharp/BotMover.cs#L203), [:412](../../../../references/eft-decompiled/Assembly-CSharp/BotMover.cs#L412), [:432-448](../../../../references/eft-decompiled/Assembly-CSharp/BotMover.cs#L432) |
| Cambalear (devagar + irregular) | cap de velocidade por causa própria `ESpeedLimit 1002` (`AddStateSpeedLimit`/`RemoveStateSpeedLimit`, min-composição — o mesmo mecanismo que o ICM já aplica a bots nas linhas de perna) **+** `Mover.MovementPause(t)` curtos e aleatórios (anda-e-para) | [MovementContext.cs:1672](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L1672), [BotMover.cs:392](../../../../references/eft-decompiled/Assembly-CSharp/BotMover.cs#L392); padrão `TraumaSpeedCap.cs:29-48` |
| Sem granada | Prefix em `BotGrenadeController.DoThrow()` (não-virtual, ponto de arremesso; callers por `il-index`: `GClass195/286/287/296::UpdateNodeByBrain`, `GClass296::method_0`, `GClass80::GetDecision` e `GClass274::UpdateTryThrow`) | [BotGrenadeController.cs:154](../../../../references/eft-decompiled/Assembly-CSharp/BotGrenadeController.cs#L154) |

**Fase 2 (recuperação), via modificador nativo de dificuldade — o mesmo que o jogo usa para bot flasheado/ferido:** `BotOwner.Settings.Current.Apply(BotLastBlindEffectModifierClass)` / `Dismiss(...)`. Os coeficientes são **multiplicativos e reversíveis por divisão**, então compõem com qualquer outro mod/vanilla que também use `Apply`/`Dismiss` (flashbang, `BotScatteringDataClass.GetHit`, `BotMemoryClass.CheckIsPeace`, SAIN) sem sobrescrever ninguém. A melhora gradual é uma **sequência de passos**: a cada 0,5 s, `Dismiss(modif)` → ajustar os campos do **mesmo objeto** → `Apply(modif)` (zero alocação por passo).

**Alternativas descartadas:**
- *Camada BigBrain (prio 90) como no `TraumaBotFall`:* a lista `LayerBrains` **exclui bosses/seguidores** ([TraumaBotFall.cs:~40](../../modded-V5/Patches/Trauma/TraumaBotFall.cs)); a spec funcional exige todos os bots. Descartada.
- *Manter `StandByType.paused`:* o standby é o "sono" do bot; ele **reativa por proximidade de jogador** ([BotStandBy.cs:116-122](../../../../references/eft-decompiled/Assembly-CSharp/BotStandBy.cs#L116)) e congela o bot — não permite cambalear.
- *Escrever `_scatteringCoef`/`_accuratySpeedCoef` por reflection:* contorna a API canônica (AP-04) e quebra a composição com outros mods (valor "congelado").
- *Patch em `SetTriggerPressed`/armas:* alvo virtual com 14 overrides (AP-03); `ShootData.Shoot` já é o gargalo não-virtual.

## 2. Pontos de patch

| Alvo (Assembly) | Tipo | Motivo |
|---|---|---|
| [`BotGrenadeController.cs:154`](../../../../references/eft-decompiled/Assembly-CSharp/BotGrenadeController.cs#L154) `DoThrow()` | **Prefix** (novo) | Retorna `false` sem arremessar enquanto o bot está na fase 1 |
| [`MovementPatches.cs`](../../modded-V5/Patches/Trauma/MovementPatches.cs) (`MainLoopPatch`, ramo bot CASO 2) | **Chamada nova** no código existente | `TraumaBotDaze.Begin(bot, now)` logo após `UnpauseBot` |
| `MainLoopPatch.Postfix` (topo, depois do guard `IsAlive`) | **Chamada nova** | `if (TraumaBotDaze.ActiveCount > 0 && __instance.IsAI) TraumaBotDaze.Tick(__instance, now)` |
| [`ShootData.cs:339`](../../../../references/eft-decompiled/Assembly-CSharp/ShootData.cs#L339) `BlockFor` | **Chamada** (não patch) | Bloqueio de tiro |
| [`BotMover.cs:392`](../../../../references/eft-decompiled/Assembly-CSharp/BotMover.cs#L392) / [`:412`](../../../../references/eft-decompiled/Assembly-CSharp/BotMover.cs#L412) | **Chamada** | `MovementPause` / `SprintPause` |
| [`GClass615.cs:107`](../../../../references/eft-decompiled/Assembly-CSharp/GClass615.cs#L107) / [`:133`](../../../../references/eft-decompiled/Assembly-CSharp/GClass615.cs#L133) `Apply`/`Dismiss` (GClass615 = BotCurrentSettings, nome 4.1 projetado — AP-09) acessado por [`BotDifficultySettingsClass.cs:71`](../../../../references/eft-decompiled/Assembly-CSharp/BotDifficultySettingsClass.cs#L71) `Current` | **Chamada** | Penalidade de precisão gradual |
| [`BotLastBlindEffectModifierClass.cs`](../../../../references/eft-decompiled/Assembly-CSharp/BotLastBlindEffectModifierClass.cs) | **Tipo usado** | 10 coeficientes públicos + `IsApplyed` |
| [`MovementContext.cs:1672`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L1672) `AddStateSpeedLimit` | **Chamada** | Cap de velocidade (causa 1002) |
| [`Player.cs:25510`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25510) `OnPlayerDeadOrUnspawn` | **Evento (+=/-=)** | Limpeza quando o bot morre/despawna |

**AP-03 (alvos virtuais):** nenhum alvo patcheado é virtual — `DoThrow` é `public bool DoThrow()` não-virtual ([BotGrenadeController.cs:154](../../../../references/eft-decompiled/Assembly-CSharp/BotGrenadeController.cs#L154)); `BlockFor`, `SprintPause`, `MovementPause` são não-virtuais. `BotMover.Sprint` é virtual ([:432](../../../../references/eft-decompiled/Assembly-CSharp/BotMover.cs#L432)) mas só é **chamada**, não patcheada.

## 3. Novas propriedades F12 (BepInEx)

Seção nova **`13. Bots (Desmaio)`** (numeração segue as existentes 1–12).

| Seção | Nome (EN) | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|---|---|
| `13. Bots (Desmaio)` | `Bot Daze Enabled` | bool | `true` | — | — | Liga a desorientação de bots ao acordar do desmaio: ficam sem reagir e depois atiram com mira péssima que melhora aos poucos. Desligado = o bot acorda ativo, como antes. Vale a partir do próximo despertar. |
| `13. Bots (Desmaio)` | `Bot Daze Intensity` | float | `1.0` | 0 a 2 | — | Multiplicador de intensidade para bots. Escala a duração das duas fases; abaixo de 1 também suaviza a penalidade de mira inicial, acima de 1 só alonga as durações. 0 desliga o efeito. |
| `13. Bots (Desmaio)` | `Bot Daze Idle Min Seconds` | float | `2` | 0,5 a 15 | — | Tempo MÍNIMO (segundos) em que o bot acorda desorientado: não atira, não mira e cambaleia. Sorteado entre mínimo e máximo a cada despertar. |
| `13. Bots (Desmaio)` | `Bot Daze Idle Max Seconds` | float | `4` | 0,5 a 15 | — | Tempo MÁXIMO (segundos) da fase desorientada. Se for menor que o mínimo, os dois são trocados. |
| `13. Bots (Desmaio)` | `Bot Daze Recovery Min Seconds` | float | `10` | 1 a 60 | — | Tempo MÍNIMO (segundos) da recuperação: o bot já atira, mas com precisão péssima que melhora até o normal. |
| `13. Bots (Desmaio)` | `Bot Daze Recovery Max Seconds` | float | `15` | 1 a 60 | — | Tempo MÁXIMO (segundos) da recuperação. Se for menor que o mínimo, os dois são trocados. |
| `13. Bots (Desmaio)` | `Bot Daze Stagger Speed Percent` | float | `30` | 10 a 100 | — | Velocidade máxima do bot na fase desorientada, em % da velocidade normal. Cambaleio = essa velocidade + paradas curtas aleatórias. |

**Semântica sem ambiguidade (AP-05):** estado neutro = `Enabled=false` **ou** `Intensity=0` (o bot acorda exatamente como hoje). `min>max` é normalizado por troca (sem erro). Durações efetivas = sorteio × `Intensity`. Mudar qualquer valor vale no **próximo** despertar (os valores são lidos uma vez em `Begin`). Os coeficientes do "pior nível" são **constantes de código** (§5), a calibrar em jogo — não são opção do F12 (decisão do usuário: só tempos + multiplicador).

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded-V5/Patches/Trauma/TraumaBotDaze.cs` | CRIAR | Máquina de estados por bot: `Begin`/`Tick`/`End`/`ResetAll`/`ActiveCount`/`ResidualCount`; cap 1002; modificador de precisão em passos |
| `modded-V5/Patches/Trauma/BotDazeGrenadePatch.cs` | CRIAR | Prefix em `BotGrenadeController.DoThrow` |
| `modded-V5/Patches/Trauma/MovementPatches.cs` | MODIFICAR | `Begin` no despertar do bot + `Tick` no topo do Postfix |
| `modded-V5/Patches/Trauma/TraumaState.cs` | MODIFICAR | `ResetAll()` chama `TraumaBotDaze.ResetAll()` |
| `modded-V5/Patches/Trauma/TraumaPurge.cs` | MODIFICAR | Audit de resíduo inclui `TraumaBotDaze.ResidualCount` (item 020) |
| `modded-V5/TRLImmersiveCombatMedicinePlugin.cs` | MODIFICAR | 7 `ConfigEntry` novas (seção 13) + bump de versão |
| `modded-V5/TRL-ImmersiveCombatMedicine.csproj` | MODIFICAR | `<Version>` (bump patch) |
| `PROPRIEDADES.md` | MODIFICAR | Documentar a seção 13 |

## 5. Stubs de código

```csharp
// modded-V5/Patches/Trauma/TraumaBotDaze.cs
using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>Item 028 — bot acorda desorientado. Só opera em bots deste processo (BotOwner != null: host/headless);
    /// humano e espelho Fika nunca entram (AP-02).</summary>
    internal static class TraumaBotDaze
    {
        // Causa própria de cap de velocidade (padrão 1000/1001 do 003/004; consumidores novos 1002+)
        internal const Player.ESpeedLimit DazeCause = (Player.ESpeedLimit)1002;

        private const float BlockPeriod = 0.3f;        // renovado a cada tick (BlockFor é "até agora+period")
        private const float RecoveryStep = 0.5f;       // passo da melhora de precisão (>=20 passos em 10 s => sem degrau)

        // Pior nível (TODO calibrar em jogo contra o AC "<=10% de acerto a 10 m" — valores iniciais, teste 3)
        private const float WorstPrecicing = 0.25f;    // BotLastBlindEffectModifierClass.PrecicingSpeedCoef
        private const float WorstAccuraty = 0.20f;     // AccuratySpeedCoef (SAIN lê em AimTimePatch.CalcAimTime)
        private const float WorstScatter = 5.0f;       // ScatteringCoef (SAIN também usa ScatteringCoef via Apply)
        private const float WorstPriorityScatter = 3.0f; // PriorityScatteringCoef
        private const float WorstTriggerDelay = 1.5f;  // TriggerDownDelay

        private sealed class Entry
        {
            internal Player Bot;
            internal string Id;
            internal Vector3 StartPos;    // PA-01-04: mede o deslocamento da fase 1
            internal float IdleEnd;       // fim da fase 1
            internal float RecoveryStart; // = IdleEnd
            internal float RecoveryEnd;
            internal float Severity;      // expoente aplicado ao pior nível: min(intensity, 1)
            internal float NextStep;
            internal float NextStagger;
            internal bool IdleLogged;
            internal bool CapApplied;
            internal bool ModifApplied;
            internal BotLastBlindEffectModifierClass Modif; // UM objeto por entrada, reaproveitado a cada passo
        }

        private static readonly Dictionary<string, Entry> _entries = new Dictionary<string, Entry>();
        private static readonly List<string> _scratch = new List<string>(); // reuso; ResetAll itera sobre CÓPIA das chaves

        internal static int ActiveCount => _entries.Count;
        internal static int ResidualCount => _entries.Count; // item 020 (audit de resíduo)
        internal static bool IsInIdlePhase(string profileId, float now) =>
            profileId != null && _entries.TryGetValue(profileId, out Entry e) && now < e.IdleEnd;

        internal static void Begin(Player bot, float now)
        {
            if (bot == null || !bot.IsAI || bot.IsYourPlayer) return;          // AP-02
            BotOwner bo = bot.AIData?.BotOwner;
            if (bo == null) return;                                            // espelho Fika / sem IA local
            if (!TRLImmersiveCombatMedicinePlugin.ConfigBotDazeEnabled.Value) return;
            float m = TRLImmersiveCombatMedicinePlugin.ConfigBotDazeIntensity.Value;
            if (m <= 0f) return;                                               // estado neutro: acorda como hoje

            string id = bot.ProfileId;
            if (_entries.TryGetValue(id, out Entry old)) End(old, "re-faint");  // AP-08: ciclo novo nunca herda estado

            float idle = Draw(TRLImmersiveCombatMedicinePlugin.ConfigBotDazeIdleMin.Value,
                              TRLImmersiveCombatMedicinePlugin.ConfigBotDazeIdleMax.Value) * m;
            float rec = Draw(TRLImmersiveCombatMedicinePlugin.ConfigBotDazeRecMin.Value,
                             TRLImmersiveCombatMedicinePlugin.ConfigBotDazeRecMax.Value) * m;
            var e = new Entry
            {
                Bot = bot, Id = id, StartPos = bot.Position,
                IdleEnd = now + idle, RecoveryStart = now + idle, RecoveryEnd = now + idle + rec,
                Severity = Mathf.Min(m, 1f), NextStep = now + idle, NextStagger = now,
                Modif = new BotLastBlindEffectModifierClass()                  // ref: BotLastBlindEffectModifierClass.cs
            };
            _entries[id] = e;
            bot.OnPlayerDeadOrUnspawn += OnBotGone;                            // ref: Player.cs:25510 (+= / -= simétrico)
            ApplySpeedCap(e);
            SuppressIdle(bo, e, now);                                          // PA-01-02: bloqueio JÁ no frame do despertar
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                $"[Daze] bot {id} desorientado idle={idle:0.#}s recuperacao={rec:0.#}s intensidade={m:0.##}");
        }

        internal static void Tick(Player bot, float now)
        {
            if (!_entries.TryGetValue(bot.ProfileId, out Entry e) || !ReferenceEquals(e.Bot, bot)) return; // AP-08
            BotOwner bo = bot.AIData?.BotOwner;
            if (bo == null) { End(e, "sem BotOwner"); return; }

            if (now < e.IdleEnd) { SuppressIdle(bo, e, now); return; }

            if (!e.IdleLogged)                                                 // PA-01-04: evidência para o teste "<= 3 m"
            {
                e.IdleLogged = true;
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                    $"[Daze] bot {e.Id} fim da fase 1 deslocamento={(bot.Position - e.StartPos).magnitude:0.##}m");
            }
            if (e.CapApplied) RemoveSpeedCap(e);                               // fase 2: velocidade normal
            if (now >= e.RecoveryEnd) { End(e, "recuperado"); return; }
            if (now < e.NextStep) return;

            e.NextStep = now + RecoveryStep;
            float s = Mathf.Clamp01((now - e.RecoveryStart) / Mathf.Max(0.01f, e.RecoveryEnd - e.RecoveryStart));
            float f = (1f - s) * e.Severity;                                   // 1->0 ao longo da recuperação (log-linear)
            var settings = bo.Settings?.Current;                               // PA-01-01: sem nomear o tipo ofuscado (BotCurrentSettings)
            if (settings == null) { End(e, "sem Settings.Current"); return; }
            if (e.ModifApplied) settings.Dismiss(e.Modif);                     // ref: GClass615.cs:133 (conceito: BotCurrentSettings)
            Set(e.Modif, f);
            settings.Apply(e.Modif);                                           // ref: GClass615.cs:107 (sem timer: duração -1)
            e.ModifApplied = true;
        }

        /// <summary>Supressão da fase 1 — chamada no Begin (frame do despertar) e em TODO Tick (PA-01-02/03).</summary>
        private static void SuppressIdle(BotOwner bo, Entry e, float now)
        {
            bo.ShootData?.BlockFor(BlockPeriod);                               // ref: ShootData.cs:339
            bo.Mover?.SprintPause(BlockPeriod);                                // ref: BotMover.cs:412
            bo.AimingManager?.CurrentAiming?.LoseTarget();                     // ref: BotAimingClass.cs:377 — todo tick (poucos bots; custo desprezível)
            if (now >= e.NextStagger)                                          // anda-e-para irregular
            {
                bo.Mover?.MovementPause(UnityEngine.Random.Range(0.3f, 0.8f)); // ref: BotMover.cs:392
                e.NextStagger = now + UnityEngine.Random.Range(0.8f, 1.8f);
            }
        }

        // Pior nível ^ f  (f=0 => 1.0 neutro). Escala log-linear => passos ~constantes em %.
        private static void Set(BotLastBlindEffectModifierClass m, float f)
        {
            m.PrecicingSpeedCoef = Mathf.Pow(WorstPrecicing, f);
            m.AccuratySpeedCoef = Mathf.Pow(WorstAccuraty, f);
            m.ScatteringCoef = Mathf.Pow(WorstScatter, f);
            m.PriorityScatteringCoef = Mathf.Pow(WorstPriorityScatter, f);
            m.TriggerDownDelay = Mathf.Pow(WorstTriggerDelay, f);
            // demais campos ficam 1f (neutros)
        }

        /// <summary>IDEMPOTENTE (PA-01-09): Tick, morte e ResetAll podem chamar; a 2ª chamada não encontra nada a desfazer.</summary>
        private static void End(Entry e, string why)
        {
            if (e == null) return;
            if (_entries.TryGetValue(e.Id, out Entry cur) && ReferenceEquals(cur, e)) _entries.Remove(e.Id); // nunca remove entrada NOVA do mesmo id
            try
            {
                var s = e.Bot?.AIData?.BotOwner?.Settings?.Current;
                if (e.ModifApplied && s != null) s.Dismiss(e.Modif);           // ref: GClass615.cs:133
            }
            catch (Exception ex) { TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"[Daze] Dismiss {e.Id}: {ex.Message}"); }
            e.ModifApplied = false;
            if (e.CapApplied) RemoveSpeedCap(e);
            try { if (!(e.Bot is null)) e.Bot.OnPlayerDeadOrUnspawn -= OnBotGone; } catch { /* bot destruído */ }
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Daze] bot {e.Id} fim ({why}) — valores restaurados");
        }

        private static void OnBotGone(Player p)
        {
            if (p is null) return;
            if (_entries.TryGetValue(p.ProfileId, out Entry e)) End(e, "bot morto/despawn");
        }

        /// <summary>Início e fim de raid (TraumaState.ResetAll). Itera sobre CÓPIA das chaves porque End remove do dicionário.</summary>
        internal static void ResetAll()
        {
            if (_entries.Count == 0) return;
            _scratch.Clear();
            _scratch.AddRange(_entries.Keys);
            for (int i = 0; i < _scratch.Count; i++)
                if (_entries.TryGetValue(_scratch[i], out Entry e)) End(e, "reset");
            _scratch.Clear();
            _entries.Clear();
        }

        private static void ApplySpeedCap(Entry e)
        {
            MovementContext mc = e.Bot != null ? e.Bot.MovementContext : null; // fake-null da Unity coberto por ==
            if (mc == null) return;
            float pct = TRLImmersiveCombatMedicinePlugin.ConfigBotDazeStaggerPercent.Value;
            float cap = Mathf.Clamp01(pct / 100f) * mc.MaxSpeed;               // ref: MovementContext.cs:910 (baseline composto)
            mc.RemoveStateSpeedLimit(DazeCause);                               // Add é no-op com causa existente (MovementContext.cs:1672-1679)
            mc.AddStateSpeedLimit(cap, DazeCause);                             // ref: MovementContext.cs:1672 (min-composição)
            mc.EnableSprint(false);                                            // corta sprint em curso (padrão TraumaSpeedCap.cs:45)
            e.CapApplied = true;
        }

        private static void RemoveSpeedCap(Entry e)
        {
            MovementContext mc = e.Bot != null ? e.Bot.MovementContext : null;
            if (mc != null) mc.RemoveStateSpeedLimit(DazeCause);               // ref: MovementContext.cs:1790
            e.CapApplied = false;
        }

        private static float Draw(float a, float b) => UnityEngine.Random.Range(Mathf.Min(a, b), Mathf.Max(a, b));
    }
}
```

```csharp
// modded-V5/Patches/Trauma/BotDazeGrenadePatch.cs
using HarmonyLib;
using EFT;

namespace TRLImmersiveCombatMedicine.Trauma
{
    // Fase 1: o bot desorientado não arremessa granada. ref: BotGrenadeController.cs:154 (DoThrow é não-virtual — AP-03 ok)
    [HarmonyPatch(typeof(BotGrenadeController), nameof(BotGrenadeController.DoThrow))]
    internal static class BotDazeGrenadePatch
    {
        [HarmonyPrefix]
        private static bool Prefix(BotGrenadeController __instance, ref bool __result)
        {
            try
            {
                if (TraumaBotDaze.ActiveCount == 0) return true;               // caminho quente: 1 comparação
                // PA-01-08: BotOwner_0 é campo PÚBLICO herdado de GClass429 (BotData) — GClass429.cs:8; BotGrenadeController.cs:10
                BotOwner bo = __instance.BotOwner_0;
                if (bo != null && TraumaBotDaze.IsInIdlePhase(bo.ProfileId, UnityEngine.Time.time))
                {
                    __result = false;                                          // não arremessou
                    return false;
                }
            }
            catch (System.Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogError($"[Daze] GrenadePatch: {ex.Message}");
            }
            return true;                                                       // nunca engolir o original por exceção nossa
        }
    }
}
```

```csharp
// MovementPatches.cs — ramo do bot (trecho)
if (__instance.IsAI && __instance.AIData?.BotOwner != null)
{
    AggroHelper.UnpauseBot(__instance);
    // ... (CR-01-19 / CR-02 / CR-04-13 inalterados) ...
    if (__instance.Physical != null) __instance.Physical.Stamina.Current = __instance.Physical.Stamina.TotalCapacity;
    TraumaBotDaze.Begin(__instance, now);   // item 028 — desorientado ao acordar (no-op se desligado/intensidade 0)
}

// topo do Postfix, depois do guard IsAlive:
if (TraumaBotDaze.ActiveCount > 0 && __instance.IsAI) TraumaBotDaze.Tick(__instance, now);
```

## 6. Fluxo de dados

```
dano pesado em bot ──▶ DamageTriggerPatch (HealthPatches.cs) ──▶ BlackoutTimers[bot]  (desmaio inalterado)
    │
    ▼  [t = fim do desmaio] MainLoopPatch (Player.LateUpdate) CASO 2, ramo IsAI  ─ MovementPatches.cs
AggroHelper.UnpauseBot ──▶ SyncFaintStatus(false) ──▶ BotFaintCooldowns +8 s ──▶ Stamina cheia
    │
    ▼  TraumaBotDaze.Begin(bot)  [sorteia idle 2–4 s e recuperação 10–15 s, × intensidade]
    │      cap de velocidade 1002 (30%) + OnPlayerDeadOrUnspawn += + supressão JÁ NESTE FRAME
    ▼
FASE 1 (Begin + todo Tick):  ShootData.BlockFor(0.3)  ┐  ShootData.Shoot() recusa (vanilla + SAIN)
                            Mover.SprintPause(0.3)    │  BotGrenadeController.DoThrow → Prefix retorna false
                            LoseTarget (todo tick)    │
                            MovementPause aleatório   ┘  (cambaleio)
    │  t ≥ IdleEnd
    ▼
FASE 2 (a cada 0,5 s):      Settings.Current.Dismiss(modif) → Set(modif, f) → Apply(modif)
                            f = (1 − s)·severidade; coeficientes = pior^f   (s: 0→1 em 10–15 s)
    │  t ≥ RecoveryEnd  ou  bot morre/despawna  ou  ResetAll (início/fim de raid)
    ▼
End: Dismiss final · RemoveStateSpeedLimit(1002) · OnPlayerDeadOrUnspawn −= · remove entrada · log "restaurado"
```

Ordem dentro do frame: a IA do bot roda em `BotOwner.UpdateManual` (`BotsClass.UpdateByUnity`, main thread — `il-index callers BotOwner::UpdateManual`) antes do `LateUpdate` do `Player`; como `BlockFor` ajusta `NextFingerDownCan` e `Shoot()` o consulta ([ShootData.cs:206](../../../../references/eft-decompiled/Assembly-CSharp/ShootData.cs#L206)), o bloqueio renovado no `LateUpdate` já vale no `UpdateManual` do frame seguinte; o `Begin` **já aplica a supressão** (`BlockFor`, `SprintPause`, `LoseTarget`) no `LateUpdate` do despertar (frame N); como o `UpdateManual` do frame N+1 roda antes do `Tick` de N+1, é essa chamada no `Begin` que cobre o frame N+1 (PA-01-02); depois o `Tick` renova a cada `LateUpdate`.

## 7. Riscos e dependências

- **Calibração do AC de precisão (≤10% a 10 m):** os coeficientes "pior nível" (§5) são **valores iniciais**; o resultado exige uma rodada em jogo (log `[Daze]` + 20 tiros, teste 3) e ajuste das constantes. **Viabilidade confirmada (PA-01-06):** o SAIN aplica seus próprios `ScatteringCoef`/dificuldade pela mesma API `Apply`/`Dismiss` (`BotDifficultyClass.cs:119-142`) e lê `Settings.Current.CurrentAccuratySpeed` (`AimDataPatches.cs:276`), então os coeficientes chegam ao tempo de mira e ao espalhamento; o que resta é só calibrar.
- **Contrato com o Cortex (PA-01-07):** o ICM depende de (a) `ShootData.Shoot()` continuar sendo o gargalo de tiro e (b) `BotOwner.Settings.Current.Apply/Dismiss` serem respeitados. `mods/TRL-Cortex` hoje só tem docs/backlog (sem código), então isso é **requisito** a registrar no backlog do Cortex, não um TODO deste item.
- **Pose ao despertar (PA-01-05):** o ICM força `IsInPronePose = true` por frame durante o desmaio ([MovementPatches.cs:37-40](../../modded-V5/Patches/Trauma/MovementPatches.cs)) e só para de forçar no despertar. Se o teste 2 mostrar o bot deitado/arrastando na fase 1, aplicar no `Begin`: `bo.Mover.SetPose(1f)` ([BotMover.cs:427](../../../../references/eft-decompiled/Assembly-CSharp/BotMover.cs#L427)) e `bo.BotLay.IsLay = false` (campo que `TraumaBotFall.cs:390` usa no sentido inverso). Decisão final registrada no as-build.
- **Não persegue (PA-01-04):** o cambaleio é garantido por velocidade (30%) e paradas aleatórias, **não** por intenção da IA (`MovementPause` só interrompe o seguimento do caminho — [BotMover.cs:835-848](../../../../references/eft-decompiled/Assembly-CSharp/BotMover.cs#L835)). O critério é medido: deslocamento na fase 1 ≤ 3 m (log `[Daze] fim da fase 1 deslocamento=…`). Plano B se falhar: `Bot Daze Stagger Speed Percent` padrão 15 e pausas mais longas (`MovementPause` 0,5–1,0 s, intervalo 0,3–0,8 s).
- **Deriva de ponto flutuante:** `Dismiss` divide pelos coeficientes aplicados; um ciclo completo pode deixar resíduo ≈1e-7 relativo (`GClass615.cs:133-147`). A spec funcional diz "exatamente os valores originais" — interpretar como igualdade prática (tolerância ≤1e-4). Restaurar por reflection descartado (AP-04).
- **`IsParametersChanged`:** o modificador faz `IsParametersChanged()` ficar `true` enquanto o produto dos coeficientes sair de [0,99; 1,01] ([GClass615.cs:151](../../../../references/eft-decompiled/Assembly-CSharp/GClass615.cs#L151)); o jogo copia esse flag para o dado do ator ([ActorDataStruct.cs:673](../../../../references/eft-decompiled/Assembly-CSharp/ActorDataStruct.cs#L673)). Efeito colateral esperado e inofensivo; **TODO confirmar** em jogo que não dispara reavaliação cara.
- **Patches/código existentes que interagem:** `MainLoopPatch` (muda: 2 linhas), `BotUpdateManualPatch`/`BotCalcGoalPatch` (BotPatches.cs — limpam inimigos desmaiados; sem relação com o despertar), `TraumaBotFall` (hold de bot em queda: roda em paralelo; Daze só toca tiro/sprint/velocidade/precisão — sem conflito de postura; **validar** bot que acorda com pernas quebradas, corner case da spec), `CanSprintPatch` (afeta só quem tem linha de perna — bots já passam por ele, ok).
- **Bosses/seguidores:** o efeito **não depende** de BigBrain; vale para todos os brains.
- **Ordem de inicialização:** nenhuma nova (sem componente Unity; estado estático limpo por `TraumaState.ResetAll`).
- **Fika:** efeito só no processo com `BotOwner` (host/headless). Clients veem o resultado pela sincronização normal do bot; **nenhum pacote novo**. O ICM precisa estar na versão nova no host/headless para o efeito existir.

## 8. Checklist de implementação

- [x] Criar `TraumaBotDaze.cs` completo (stubs §5): `Begin`, `Tick`, `End`, `OnBotGone`, `ResetAll`, `ApplySpeedCap`/`RemoveSpeedCap`, contadores.
- [x] Criar `BotDazeGrenadePatch.cs` usando `__instance.BotOwner_0` direto (campo público herdado de `GClass429`, PA-01-08).
- [x] Adicionar as 7 `ConfigEntry` (seção 13) com `AcceptableValueRange`, tooltips pt-BR e declarações `public static ConfigEntry<…>` no plugin.
- [x] `MovementPatches.cs`: `TraumaBotDaze.Begin(...)` no despertar do bot e `Tick` no topo do Postfix (contador-gated).
- [x] `TraumaState.ResetAll()` → `TraumaBotDaze.ResetAll()`; `TraumaPurge` → `ResidualCount`.
- [x] Compilar `dotnet build` (0 erros/0 avisos) e bump de versão patch.
- [ ] Teste 1 (cenário do relato): derrubar bot a 10 m, observar ≥2 s sem disparo (log `[Daze]`).
- [ ] Teste 2: fase 1 — bot não corre, anda devagar com paradas, não arremessa granada, **mira baixada** (PA-01-03), **em pé/agachado em até 1 s do despertar** (PA-01-05) e **deslocamento total ≤ 3 m** pelo log `[Daze] fim da fase 1` (PA-01-04).
- [ ] Teste 3 (calibração): 20 tiros no início da fase 2 (alvo parado, ≤10 m) ≤10% de acerto; ao fim, igual a um bot de controle; ajustar constantes.
- [ ] Teste 4: bot morto/despawnado em cada fase; re-desmaio na fase 2; raid1→raid2 (resíduo = 0 no audit); intensidade 0 e `Enabled=false`.
- [ ] Teste 5: Fika (host e headless) — client com versão antiga vê o mesmo bot.
- [x] Atualizar `PROPRIEDADES.md`; `05-asbuild.md` criado pelo `/code-mod`.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | ✅ | Estado estático limpo por `TraumaState.ResetAll()` (início de raid: `Plugin.cs:529`; troca/fim de mundo: `BandAidController.cs:1345`); `End` idempotente (remove entrada + `-=`); morte/despawn via `OnPlayerDeadOrUnspawn` (§5). Sem componente Unity novo. |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | `Begin`/`Tick` exigem `IsAI && !IsYourPlayer && AIData.BotOwner != null` (espelho Fika e humano nunca entram); Prefix da granada só age quando há entrada do bot (§5). |
| 3 | Alvos ofuscados/virtuais por assinatura; TODOS os overrides auditados — AP-03 | ✅ | §2: `DoThrow`/`BlockFor`/`SprintPause`/`MovementPause` não-virtuais; `Sprint` virtual só é chamada. `GClass615` só aparece em comentário/prosa como conceito (BotCurrentSettings); o código usa `var settings = bo.Settings?.Current` (PA-01-01); o patch usa `BotGrenadeController` (nome legível, não ofuscado). |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | §1: `BlockFor`, `SprintPause`, `MovementPause`, `AddStateSpeedLimit`, `Settings.Current.Apply/Dismiss` (a mesma usada por flashbang/`GetHit`); reflection em campos de coeficiente descartada. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | `ResetAll` no início e no fim de raid; `ResidualCount` no audit do item 020; morte/MIA/transit → `End`. Alt-F4: N/A (processo termina). |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade — AP-05 | ✅ | §3: estado neutro (`Enabled=false` ou `Intensity=0`), normalização `min>max`, "vale no próximo despertar", faixas e padrões explícitos. |
| 7 | Re-invocação de método patcheado tem reentry-guard — AP-07 | N/A | O Prefix de `DoThrow` não re-invoca `DoThrow`; `Begin`/`Tick` não chamam métodos patcheados. |
| 8 | Flags/caches de intercept validados contra o contexto atual — AP-08 | ✅ | `Tick` confere `ReferenceEquals(e.Bot, bot)` e `BotOwner`; `Begin` sempre faz `End` da entrada anterior (re-desmaio na fase 2). |
| 9 | Todo patch-point reconfirmado no `.cs` do dump; "não existe" conferido no `types-index.json` — AP-09 | ✅ | Linhas lidas no dump: `ShootData.cs:164/206/339`, `BotMover.cs:392/412/432`, `GClass615.cs:107/133/151`, `BotGrenadeController.cs:154`, `MovementContext.cs:1672`. Callers por `il-index` (Shoot, DoThrow, UpdateManual, GClass615 getters). Nenhuma conclusão de "não existe" por grep vazio. `BotOwner_0` é campo público herdado de `GClass429` (`GClass429.cs:8`, PA-01-08); SAIN usa `Apply`/`Dismiss` e `CurrentAccuratySpeed` (PA-01-06). Sem pendências. |
| 10 | Skill EFT usada como lever confirmada não-inerte — AP-10 | N/A | A feature não usa skill do EFT. |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Nenhum pacote novo: o efeito é local ao processo que hospeda os bots; o estado de desmaio do bot já tem sync próprio (item 026) e não muda. |

## Histórico

| Data | Evento |
|---|---|
| 2026-11-08 | Spec técnica criada via `/create-technical-spec` |
| 2026-11-08 | Review 01 aplicada (PA-01-01 a PA-01-09 aceitos): `var` no lugar de `GClass615`, supressão no `Begin`, `LoseTarget` todo tick, teste de ≤3 m e de pose, TODOs fechados, corpos de `End`/`ResetAll` explícitos |
| 2026-11-10 | Implementação concluída via `/code-mod` (build 1.16.0, 0 erros/0 avisos); testes 1–5 pendentes em jogo |
