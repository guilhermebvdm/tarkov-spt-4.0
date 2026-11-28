# 027 — Desmaio: áudio atrasado, sem grito, transição de visão e concussão ao acordar · Spec Técnica

**Mod:** TRL-ImmersiveCombatMedicine
**Spec funcional:** [027-desmaio-audio-grito-concussao-01-spec.md](027-desmaio-audio-grito-concussao-01-spec.md)
**Atualizada em 2026-11-11 para o item 033:** a concussão do despertar entra no **medidor de choque** como fonte `Wake` por **uma única** chamada `ConcussionTriggers.ApplyNative` (sem o laço de reaplicação) e o visual/zunido nativos são apresentados pelo ICM (030/031). Ver [033 spec técnica](../033-gatilhos-automaticos-concussao/033-gatilhos-automaticos-concussao-02-spec-tech.md).
**Criado:** 2026-11-11

> Fonte primária de verdade: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/) e [references/fika-plugin/Fika.Core/](../../../../references/fika-plugin/Fika.Core/). Toda referência cita `arquivo.cs:linha`. Fork de trabalho: `modded-V5`.

## 0. O que o jogo/FIKA fazem hoje (evidência que sustenta as decisões)

| Fato | Evidência |
|---|---|
| O desmaio do ICM **reaproveita** o `ToggleDowned` do FIKA: `Plugin.Update` chama `ToggleDowned(true)` no frame seguinte ao hit e `WakeLocalPlayer` chama `ToggleDowned(false)` | [Plugin.cs:~619-632, ~672-690](../../modded-V5/TRLImmersiveCombatMedicinePlugin.cs); [FikaPlayer.cs:595](../../../../references/fika-plugin/Fika.Core/Main/Players/FikaPlayer.cs#L595) |
| O **grito** é uma chamada direta `Speaker.Play(OnAgony)` dentro do `ToggleDowned(true)` (e repetida a cada 10 s pelo `Bleedout`), **depois** de `Downed = true` — por isso o silenciador `Player.Say` do ICM não a vê | [FikaPlayer.cs:609,613](../../../../references/fika-plugin/Fika.Core/Main/Players/FikaPlayer.cs#L609); [Bleedout.cs:38,104](../../../../references/fika-plugin/Fika.Core/Main/Components/Bleedout.cs#L104) |
| `ToggleDowned(true)` pausa **todos** os efeitos e põe `DamageCoeff=0`; `ToggleDowned(false)` os religa e põe `IsAlive=true`, `DamageCoeff=1` | [FikaPlayer.cs:614-616](../../../../references/fika-plugin/Fika.Core/Main/Players/FikaPlayer.cs#L614) (`SetDamageCoeff(0f)`, `PauseAllEffects()`); wake: `SetDamageCoeff(1f)`, `UnpauseAllEffects()`, `IsAlive = true` |
| `DoContusion` **ignora em silêncio** se `!IsAlive` ou `DamageCoeff<=0` — é por isso que concussão aplicada durante o desmaio some | [ActiveHealthController.cs:4174-4180](../../../../references/eft-decompiled/Assembly-CSharp/EFT.HealthSystem/ActiveHealthController.cs#L4174) |
| A concussão nativa traz **motion blur + balanço de câmera + zunido** (consumidores do efeito de concussão), **mas a partir do item 033 o ICM suprime esses três e apresenta a própria concussão** (visual do 030 e áudio do 031 lendo o medidor de choque); o efeito nativo continua existindo (ícone, remédios) e a **concussão do despertar entra no medidor como fonte `Wake`** (não conta no acúmulo do 034) | [EffectsController.cs:764,781,859-860](../../../../references/eft-decompiled/Assembly-CSharp/EffectsController.cs#L764) (`Class646` = MotionBlur) ; [Player.cs:28982](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L28982) (`method_88` → zunido) |
| Visão do caído no FIKA: `DeathFade.EnableEffect` fecha a tela em ~2 s (cor) + olhos aos 1,8 s; **`DisableEffect` zera tudo na hora** (`_disableTime = 0.001`); `FastBlur.Die` usa a "potência" da **última `Hit`** (default 0 → sem blur) e `Reset` zera o blur na hora | [DeathFade.cs:22-25,66-83,96-112](../../../../references/eft-decompiled/Assembly-CSharp/DeathFade.cs#L66); [FastBlur.cs:75-105](../../../../references/eft-decompiled/Assembly-CSharp/FastBlur.cs#L75) |
| `ToggleDowned` é `virtual`; **um** override (`ObservedPlayer`, selado, só peers remotos). Revive de aliado e queda real chegam ao **mesmo** método para o jogador local | [ObservedPlayer.cs:1283](../../../../references/fika-plugin/Fika.Core/Main/Players/ObservedPlayer.cs#L1283); [RevivedPlayerPacket.cs:27](../../../../references/fika-plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/RevivedPlayerPacket.cs#L27); [ClientHealthController.cs:171](../../../../references/fika-plugin/Fika.Core/Main/ClientClasses/ClientHealthController.cs#L171) |

## 1. Estratégia

Quatro peças independentes, na ordem de menor risco:

1. **Atraso do áudio (Plugin.Update, sem patch):** a rampa deixa de ser por três ramos e vira `alvo = min(subida, descida)`, com `subida = clamp01((t − atraso)/1 s)` e `descida = clamp01((duração − t)/2 s)`. É matematicamente igual à curva atual quando `atraso = 0`, não dá salto com atraso grande e trata sozinho "atraso ≥ duração". O atraso é **capturado na entrada do desmaio** (vale no próximo desmaio).
2. **Grito (Prefix em `PhraseSpeakerClass.Play`):** alvo **não virtual** do jogo ([PhraseSpeakerClass.cs:176](../../../../references/eft-decompiled/Assembly-CSharp/PhraseSpeakerClass.cs#L176)). Retorna `false` quando `trigger == OnAgony`, o falante é o do jogador local e ele está **desmaiado pelo ICM** (`TraumaState.IsFainted`) **ou caído pelo FIKA** (`FikaPlayer.Downed`, propriedade pública — [FikaPlayer.cs:91](../../../../references/fika-plugin/Fika.Core/Main/Players/FikaPlayer.cs#L91), lida por reflection cacheada para não amarrar o JIT ao tipo do FIKA). Como o som nem toca, `OnPhraseTold` não dispara e **nada vai para a rede**. Cobre o grito da queda e os de 10 s do `Bleedout`. *Descartado:* patch no `ToggleDowned` (o grito é uma linha no meio do método; pular o método pularia a queda inteira) e transpiler (frágil).
3. **Despertar (Prefix+Postfix em `FikaPlayer.ToggleDowned`):** o Prefix guarda `wasDowned = Downed`; o Postfix, se `wasDowned && !Downed && IsYourPlayer`, dispara `TraumaWakeEffects.BeginWake`. É **um único ponto** para os três tipos de despertar do jogador local (fim do desmaio, revive de aliado, revive de caído real) — AP-03 auditado (§2). O despertar por "desmaio desligado no F12" liga um flag `SuppressNextWake` antes de chamar `WakeLocalPlayer`, e o Postfix o consome (acorda normal, decisão do usuário). Sem FIKA, `WakeLocalPlayer` chama `BeginWake` direto (o `ToggleDowned` não existe).
4. **Visão e concussão garantida (`TraumaWakeEffects`, novo):**
   - **Concussão garantida (UMA única, via medidor — item 033):** `ConcussionTriggers.ApplyNative(ahc, work, Strength, EShockKind.Wake)` **depois** do `ToggleDowned(false)` (aí `IsAlive`/`DamageCoeff` já voltaram). `ApplyNative` empilha o ticket do tipo e chama `DoContusion` **uma vez**; como `Contusion` é empilhável, **não há laço de reaplicação por quadro**. A **confirmação** é do próprio medidor: `ConcussionShockMeter.HasKind(Wake)` (fonte adotada ~0,1 s depois, no evento de início do efeito) ou `HasPendingTicket(Wake)`; se após 0,25 s não houver nem fonte nem ticket (o `DoContusion` foi ignorado), tenta de novo, **no máximo 3 tentativas**, sempre **só se não existir fonte/ticket `Wake`** (nunca duas concussões empilhadas); falha persistente vira `LogError` (nunca silêncio). A fonte `Wake` **não conta** no acúmulo do 034 e tem multiplicador ×1.
   - **Acordar sem quadro limpo:** como o `DeathFade.DisableEffect` clareia a tela **na hora**, o Postfix **não** tenta segurá-lo; em vez disso o ICM põe um **véu preto de tela cheia** (Canvas `ScreenSpaceOverlay`, uma `Image` criada uma vez e reaproveitada) com alpha 1→0 em `Wake Blur Seconds` (1 s). Por baixo do véu a imagem já é a do **visual do ICM** (030) lendo a fonte `Wake` do medidor (o nativo é suprimido — 033). O requisito "nenhum quadro de visão limpa" **não depende** de curva do `FastBlur` nem do motion blur nativo: depende do véu (determinístico) e da entrada suavizada do 030. *Removido:* o `FastBlur.Hit/Update` no despertar (era a causa do ponto "blur sem garantia" da review 01); o blur **na entrada** do desmaio (`FastBlur.Hit(1f)`) continua, só estético.
   - **Embaçar antes de apagar:** na entrada do desmaio o ICM chama `FastBlur.enabled = true; Hit(1f)` **imediatamente** (potência determinística, em vez de herdar a da última bala) e **adia** o `ToggleDowned(true)` por `Blackout Blur Lead Seconds` (0,5 s). O FIKA então faz o escurecimento gradual (2 s) por cima do blur já em curso. As proteções do desmaio (imunidade a dano de combate, aggro) **não** esperam: vêm de `FaintedPlayerIds` desde o hit.

**Opções (F12), seção `11. Trauma 2.0 (Desmaio)` (existente, sem renomear nada):** atraso do áudio, liga/desliga do silenciamento do grito, liga/desliga da concussão, duração da concussão, lead do blur e duração do blur do despertar (§3).

## 2. Pontos de patch

| Alvo | Tipo | Motivo |
|---|---|---|
| [`PhraseSpeakerClass.cs:176`](../../../../references/eft-decompiled/Assembly-CSharp/PhraseSpeakerClass.cs#L176) `Play(EPhraseTrigger, ETagStatus, bool, int?)` | **Prefix** (novo) | Silencia `OnAgony` do jogador local caído/desmaiado |
| [`FikaPlayer.cs:595`](../../../../references/fika-plugin/Fika.Core/Main/Players/FikaPlayer.cs#L595) `ToggleDowned(bool)` (resolvido por `AccessTools.TypeByName`, padrão `FikaReviveReflection`) | **Prefix + Postfix** (novo) | Detecta o despertar do jogador local e aplica concussão/blur/véu |
| [`ActiveHealthController.cs:4174`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.HealthSystem/ActiveHealthController.cs#L4174) `DoContusion` | **Chamada** | Concussão (fora do estado caído) |
| [`FastBlur.cs:75`](../../../../references/eft-decompiled/Assembly-CSharp/FastBlur.cs#L75) `Hit` / [`:105`](../../../../references/eft-decompiled/Assembly-CSharp/FastBlur.cs#L105) `Update` | **Chamada** | Blur determinístico na entrada e no despertar |
| [`Plugin.cs Update`](../../modded-V5/TRLImmersiveCombatMedicinePlugin.cs) (faixa ~600-640) | **Edição direta** | Curva de áudio com atraso; `ToggleDowned(true)` adiado; `Tick` do véu/concussão |

**AP-03 (virtual):** `ToggleDowned` é `public virtual` com **um** override, `ObservedPlayer` ([ObservedPlayer.cs:1283](../../../../references/fika-plugin/Fika.Core/Main/Players/ObservedPlayer.cs#L1283), classe `sealed`, só peers remotos). O patch na base cobre o jogador local (instância `FikaPlayer`/`LocalPlayer`, que **não** sobrescreve) e o filtro `IsYourPlayer` descarta qualquer caso remoto. Os dois chamadores relevantes (`RevivedPlayerPacket.Execute`, `ClientHealthController`) e o ICM chamam o mesmo método.
**`PhraseSpeakerClass.Play`** é não-virtual — sem overrides a auditar.

## 3. Novas propriedades F12 (BepInEx)

Seção **existente** `11. Trauma 2.0 (Desmaio)` (não renomeia seção, sem quebra de config).

| Seção | Nome (EN) | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|---|---|
| `11. Trauma 2.0 (Desmaio)` | `Blackout Audio Delay Seconds` | float | `1` | 0 a 5 | — | Atraso (segundos) antes de o som do jogo começar a abaixar quando você desmaia, para dar tempo de ouvir o corpo cair. 0 = abaixa na hora, como antes. Vale a partir do próximo desmaio. |
| `11. Trauma 2.0 (Desmaio)` | `Silence Downed Scream` | bool | `true` | — | — | Silencia o grito de dor do seu personagem quando ele está desmaiado ou caído (FIKA). Desligado = o FIKA grita como antes. |
| `11. Trauma 2.0 (Desmaio)` | `Wake Concussion Enabled` | bool | `true` | — | — | Ao acordar (fim do desmaio ou revive de aliado) o personagem recebe uma concussão garantida. Desligado = acorda sem concussão. Despertar forçado por desligar o desmaio nunca concussiona. |
| `11. Trauma 2.0 (Desmaio)` | `Wake Concussion Seconds` | float | `15` | 1 a 60 | — | Duração total (segundos) da concussão ao acordar, incluindo o decaimento do efeito. |
| `11. Trauma 2.0 (Desmaio)` | `Blackout Blur Lead Seconds` | float | `0.5` | 0 a 2 | — | Segundos de visão embaçada ANTES de a tela escurecer ao desmaiar. 0 = o escurecimento começa na hora. Vale a partir do próximo desmaio. |
| `11. Trauma 2.0 (Desmaio)` | `Wake Blur Seconds` | float | `1` | 0 a 3 | — | Segundos em que a tela clareia com a visão já embaçada ao acordar. 0 = clareia na hora (sem véu). |

**Semântica (AP-05):** estado neutro de cada opção = comportamento de hoje (`Delay=0`, `Silence=false`, `Concussion=false`, `Lead=0`, `Wake Blur=0`). Os valores de desmaio (`Delay`, `Lead`) são lidos **uma vez na entrada** do desmaio; `Silence`/`Concussion`/`Seconds`/`Wake Blur` são lidos no momento do evento (grito/despertar), logo valem na próxima ocorrência.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded-V5/Patches/Trauma/TraumaWakeEffects.cs` | CRIAR | Estado + véu + blur de entrada + concussão `Wake` única via `ApplyNative` (confirmação pelo medidor, até 3 tentativas sem empilhar) + `ResetAll` |
| `modded-V5/Patches/Trauma/FikaDownedPatches.cs` | CRIAR | Prefix+Postfix em `FikaPlayer.ToggleDowned` (despertar) |
| `modded-V5/Patches/Trauma/DownedScreamPatch.cs` | CRIAR | Prefix em `PhraseSpeakerClass.Play` (grito) |
| `modded-V5/TRLImmersiveCombatMedicinePlugin.cs` | MODIFICAR | 6 `ConfigEntry`; curva de áudio com atraso; `ToggleDowned(true)` adiado; `Tick`; flag do despertar forçado; bump de versão |
| `modded-V5/Patches/Trauma/TraumaState.cs` | MODIFICAR | `BlackoutAudioDelay`, `DownedPendingAt/DownedPending`; `ResetAll` chama `TraumaWakeEffects.ResetAll()` |
| `modded-V5/Patches/Trauma/TraumaPurge.cs` | MODIFICAR | Audit de resíduo inclui véu visível/concussão pendente/`DownedPending` |
| `modded-V5/TRL-ImmersiveCombatMedicine.csproj` | MODIFICAR | `<Version>` (bump minor) |
| `PROPRIEDADES.md` | MODIFICAR | 6 entradas na seção 11 |

## 5. Stubs de código

```csharp
// modded-V5/Patches/Trauma/DownedScreamPatch.cs
using System;
using System.Reflection;
using Comfort.Common;
using EFT;
using HarmonyLib;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>Item 027 — silencia o grito OnAgony do jogador local desmaiado (ICM) ou caído (FIKA).
    /// Alvo não-virtual (AP-03 ok). Sem OnPhraseTold => nada vai para a rede.</summary>
    [HarmonyPatch(typeof(PhraseSpeakerClass), nameof(PhraseSpeakerClass.Play))] // ref: PhraseSpeakerClass.cs:176
    internal static class DownedScreamPatch
    {
        // Downed é propriedade pública do FikaPlayer (FikaPlayer.cs:91). Reflection cacheada: o Prefix não referencia o tipo.
        private static readonly Type FikaPlayerType = AccessTools.TypeByName("Fika.Core.Main.Players.FikaPlayer");
        private static readonly PropertyInfo DownedProp = FikaPlayerType != null ? AccessTools.Property(FikaPlayerType, "Downed") : null;

        [HarmonyPrefix]
        private static bool Prefix(PhraseSpeakerClass __instance, EPhraseTrigger trigger)
        {
            try
            {
                if (trigger != EPhraseTrigger.OnAgony) return true;                  // caminho quente: 1 comparação
                if (!TRLImmersiveCombatMedicinePlugin.ConfigSilenceDownedScream.Value) return true;
                Player me = Singleton<GameWorld>.Instance?.MainPlayer;               // AP-02: só o jogador local
                if (me == null || !ReferenceEquals(me.Speaker, __instance)) return true; // ref: Player.cs:24347
                bool downed = TraumaState.IsFainted
                              || (DownedProp != null && (bool)DownedProp.GetValue(me));
                return !downed;                                                      // false => não toca
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogError($"[Wake] DownedScreamPatch: {ex.Message}");
                return true;                                                         // nunca engolir o original por exceção nossa
            }
        }
    }
}
```

```csharp
// modded-V5/Patches/Trauma/FikaDownedPatches.cs
using System;
using System.Reflection;
using EFT;
using HarmonyLib;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>Item 027 — detecta o despertar do jogador local (fim do desmaio, revive de aliado, revive de caído real).
    /// Padrão FikaRevivePatch: alvo resolvido por nome; ausente => null (Harmony não aplica).</summary>
    [HarmonyPatch]
    internal static class FikaToggleDownedPatch
    {
        private static readonly Type FikaPlayerType = AccessTools.TypeByName("Fika.Core.Main.Players.FikaPlayer");
        private static readonly PropertyInfo DownedProp = FikaPlayerType != null ? AccessTools.Property(FikaPlayerType, "Downed") : null;

        static MethodBase TargetMethod() =>
            FikaPlayerType == null ? null : AccessTools.Method(FikaPlayerType, "ToggleDowned"); // ref: FikaPlayer.cs:595

        [HarmonyPrefix]
        private static void Prefix(Player __instance, out bool __state)
        {
            __state = false;
            try { __state = __instance != null && __instance.IsYourPlayer && DownedProp != null && (bool)DownedProp.GetValue(__instance); }
            catch (Exception ex) { TRLImmersiveCombatMedicinePlugin.ModLogger.LogError($"[Wake] ToggleDowned.Prefix: {ex.Message}"); }
        }

        [HarmonyPostfix]
        private static void Postfix(Player __instance, bool __state, bool downed)
        {
            try
            {
                if (downed) return;                                                 // só o despertar
                if (!__state) return;                                               // não estava caído: ToggleDowned fez early-return
                if (__instance == null || !__instance.IsYourPlayer) return;         // AP-02 (ObservedPlayer/peers fora)
                if (DownedProp != null && (bool)DownedProp.GetValue(__instance)) return; // ainda caído: nada a fazer
                TraumaWakeEffects.BeginWake(__instance);
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogError($"[Wake] ToggleDowned.Postfix: {ex.Message}");
            }
        }
    }
}
```

```csharp
// modded-V5/Patches/Trauma/TraumaWakeEffects.cs
using System;
using EFT;
using EFT.HealthSystem;
using UnityEngine;
using UnityEngine.UI;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>Item 027 — visão e concussão no desmaio/despertar do jogador local. Estado estático LIMPO por ResetAll (AP-01).</summary>
    internal static class TraumaWakeEffects
    {
        private const float Strength = 0.75f;          // força média (grau fino: item de concussão nativa). TODO calibrar em jogo
        private const float VerifyWindow = 0.5f;       // janela para confirmar a concussão
        private const float DedupWindow = 0.5f;        // BeginWake idempotente por despertar

        // ---- concussão garantida ----
        private static bool _pendingConcussion;
        private static float _concussionUntil;          // fim da janela de confirmação
        private static float _concussionSeconds;
        private static float _lastWake = -10f;
        private static int _attempts;                  // tentativas de ApplyNative (máx. 3; nunca com fonte/ticket Wake já existente)
        private static float _nextAttemptAt;

        // ---- véu do despertar ----
        private static GameObject _veilObj;
        private static Image _veil;
        private static float _veilStart, _veilDuration;
        private static bool _veilActive;

        /// <summary>true enquanto o próximo ToggleDowned(false) deve acordar normal (despertar forçado pelo F12).</summary>
        internal static bool SuppressNextWake;

        internal static bool HasPending => _pendingConcussion || _veilActive;

        /// <summary>Entrada do desmaio do ICM: blur determinístico (não herda a potência da última bala).</summary>
        internal static void OnFaintEntered()
        {
            BlurHit();                                                              // ref: FastBlur.cs:75
        }

        internal static void BeginWake(Player p)
        {
            float now = Time.time;
            if (SuppressNextWake) { SuppressNextWake = false; return; }            // F12: acorda normal
            if (now - _lastWake < DedupWindow) return;                             // dedup
            _lastWake = now;

            if (TRLImmersiveCombatMedicinePlugin.ConfigWakeConcussionEnabled.Value)
            {
                _concussionSeconds = TRLImmersiveCombatMedicinePlugin.ConfigWakeConcussionSeconds.Value;
                _pendingConcussion = true;
                _concussionUntil = now + VerifyWindow;
                _attempts = 0; _nextAttemptAt = 0f;
                TryApplyConcussion(p, firstAttempt: true);                         // após ToggleDowned(false): IsAlive/DamageCoeff já voltaram
            }

            float blur = TRLImmersiveCombatMedicinePlugin.ConfigWakeBlurSeconds.Value;
            if (blur > 0f)
            {
                ShowVeil(now, blur);
            }
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                $"[Wake] despertar: concussao={(TRLImmersiveCombatMedicinePlugin.ConfigWakeConcussionEnabled.Value ? _concussionSeconds.ToString("0.#") + "s" : "off")} veu={blur:0.#}s");
        }

        /// <summary>Chamado por Plugin.Update a cada frame (barato fora do efeito) — ver PA-01-04 da review: roda ANTES dos early-returns.</summary>
        internal static void Tick(float now)
        {
            if (_veilActive) UpdateVeil(now);
            if (!_pendingConcussion) return;
            Player me = Comfort.Common.Singleton<GameWorld>.Instance?.MainPlayer;
            if (me == null) { _pendingConcussion = false; return; }
            // confirmação pelo MEDIDOR (033): fonte Wake adotada, ou ticket Wake ainda pendente (o evento de início chega ~0,1 s depois do DoContusion)
            if (ConcussionShockMeter.HasKind(EShockKind.Wake)) { _pendingConcussion = false; Log("confirmada"); return; }
            if (ConcussionShockMeter.HasPendingTicket(EShockKind.Wake)) return;
            if (now < _nextAttemptAt) return;
            if (_attempts >= 3)
            {
                _pendingConcussion = false;
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogError("[Wake] concussao NAO confirmada apos 3 tentativas");
                return;
            }
            TryApplyConcussion(me, firstAttempt: false);                           // sem fonte nem ticket: o DoContusion anterior foi ignorado — tenta de novo (nunca empilha)
        }

        private static void TryApplyConcussion(Player p, bool firstAttempt)
        {
            var ahc = p?.ActiveHealthController;                                   // ref: Player.cs:25291
            if (ahc == null) return;
            // duração TOTAL = delay 0,1 + trabalho*1,5 (residue = trabalho/2) — AddEffect<Contusion>(Head, 0.1f, t, t/2, força)
            float work = Mathf.Max(0.5f, (_concussionSeconds - 0.1f) / 1.5f);      // ref: ActiveHealthController.cs:4174-4180
            ConcussionTriggers.ApplyNative(ahc, work, Strength, EShockKind.Wake);  // 033: UMA chamada, ticket Wake; o medidor adota o efeito no evento de início
            _attempts++;
            _nextAttemptAt = Time.time + 0.25f;
            if (firstAttempt) Log("aplicada");
        }

        // ---- blur (FastBlur da câmera principal; mesma câmera que o FIKA usa em ToggleDowned) ----
        private static void BlurHit(bool updateNow = false)
        {
            Camera cam = CameraClass.Instance != null ? CameraClass.Instance.Camera : null; // ref: FikaPlayer.cs:628
            var fb = cam != null ? cam.GetComponent<FastBlur>() : null;
            if (fb == null) return;
            fb.enabled = true;
            fb.Hit(1f);                                                            // ref: FastBlur.cs:75 (só vale se !Die)
            if (updateNow) fb.Update();                                            // ref: FastBlur.cs:105
        }

        // ---- véu preto (Canvas overlay criado UMA vez, reaproveitado) ----
        private static void ShowVeil(float now, float duration)
        {
            EnsureVeil();
            if (_veil == null) return;
            _veilStart = now; _veilDuration = Mathf.Max(0.05f, duration); _veilActive = true;
            _veilObj.SetActive(true);
            _veil.color = new Color(0f, 0f, 0f, 1f);                               // primeiro quadro: preto, com blur por baixo
        }

        private static void UpdateVeil(float now)
        {
            float s = Mathf.Clamp01((now - _veilStart) / _veilDuration);
            _veil.color = new Color(0f, 0f, 0f, 1f - Mathf.SmoothStep(0f, 1f, s));
            if (s >= 1f) HideVeil();
        }

        private static void HideVeil()
        {
            _veilActive = false;
            if (_veilObj != null) _veilObj.SetActive(false);
        }

        private static void EnsureVeil()
        {
            if (_veilObj != null) return;
            _veilObj = new GameObject("ICM_WakeVeil");                              // padrão BandAidUI.CreateCanvas (BandAidUI.cs:316-327)
            UnityEngine.Object.DontDestroyOnLoad(_veilObj);
            var canvas = _veilObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 30000;
            var img = new GameObject("Veil").AddComponent<Image>();
            img.transform.SetParent(_veilObj.transform, false);
            img.raycastTarget = false;
            var rt = img.rectTransform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            _veil = img;
            _veilObj.SetActive(false);
        }

        /// <summary>Início e fim de raid (TraumaState.ResetAll). Idempotente.</summary>
        internal static void ResetAll()
        {
            _pendingConcussion = false;
            SuppressNextWake = false;
            _lastWake = -10f;
            HideVeil();
            TraumaState.DownedPending = false;
        }

        private static void Log(string what) =>
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Wake] concussao {what} dur={_concussionSeconds:0.#}s");
    }
}
```

```csharp
// modded-V5/TRLImmersiveCombatMedicinePlugin.cs — Update(), trecho do desmaio (substitui os 3 ramos de áudio e o ToggleDowned imediato)
if (Time.time < wakeDeadline)
{
    if (!TraumaState.IsFainted)
    {
        TraumaState.IsFainted = true;
        TraumaState.BlackoutAudioDelay = ConfigBlackoutAudioDelay.Value;            // capturado: vale no próximo desmaio
        TraumaWakeEffects.OnFaintEntered();                                          // blur determinístico JÁ
        TraumaState.DownedPendingAt = Time.time + ConfigBlackoutBlurLead.Value;      // adia ToggleDowned(true)
        TraumaState.DownedPending = true;
        // log "[Wake] entrou em desmaio dur=… atraso-audio=… lead-blur=…"
    }

    if (TraumaState.DownedPending && Time.time >= TraumaState.DownedPendingAt)
    {
        TraumaState.DownedPending = false;
        var fikaPlayer = gameWorld.MainPlayer as global::Fika.Core.Main.Players.FikaPlayer;
        if (fikaPlayer != null)
        {
            fikaPlayer.ToggleDowned(true);
            var bleedout = fikaPlayer.gameObject.GetComponent("Bleedout");
            if (bleedout != null) UnityEngine.Object.Destroy(bleedout);
        }
    }

    // Áudio: alvo = min(subida atrasada, descida) — igual à curva antiga com atraso 0 (subida 1 s, platô, descida 2 s)
    float up = Mathf.Clamp01((timeElapsed - TraumaState.BlackoutAudioDelay) / 1f);
    float down = Mathf.Clamp01((duration - timeElapsed) / 2f);
    targetIntensity = Mathf.Min(up, down);
}
```

```csharp
// WakeLocalPlayer — cancela o ToggleDowned adiado; caminho sem FIKA chama BeginWake direto
if (TraumaState.DownedPending)                          // acordou antes de o FIKA "derrubar": nada a desfazer
{
    TraumaState.DownedPending = false;
}
else if (fikaPlayer != null)
{
    fikaPlayer.ToggleDowned(false);                     // Postfix (FikaDownedPatches) aplica concussão/blur/véu
}
if (fikaPlayer == null) TraumaWakeEffects.BeginWake(gameWorld.MainPlayer);   // sem FIKA não há ToggleDowned

// ramo "desmaio desligado no F12" (topo do Update): acorda normal
TraumaWakeEffects.SuppressNextWake = true;
WakeLocalPlayer(gwOff, gwOff.MainPlayer.ProfileId);
TraumaWakeEffects.SuppressNextWake = false;            // limpa mesmo se o Postfix não rodou
```

## 6. Fluxo de dados

```
DESMAIO ICM
 hit ─▶ DamageTriggerPatch (HealthPatches.cs) ─▶ BlackoutTimers/FaintedPlayerIds (imunidade, aggro: JÁ)
   └▶ Plugin.Update: IsFainted=true · BlackoutAudioDelay capturado · FastBlur.Hit(1) · DownedPendingAt = agora + lead (0,5 s)
        └▶ [t = lead] ToggleDowned(true) (FikaPlayer.cs:595) ─▶ Speaker.Play(OnAgony) ──X── DownedScreamPatch.Prefix (false: mudo, sem rede)
             └▶ FIKA: DeathFade fecha a tela em ~2 s (DeathFade.cs:96-112) sobre o blur já em curso
 áudio: AudioListener.volume = lerp(1, 0,05, min((t−atraso)/1 s, (duração−t)/2 s))      [Plugin.Update]

DESPERTAR (3 origens → 1 ponto)
 fim do desmaio ─▶ WakeLocalPlayer ─┐
 revive de aliado ─▶ RevivedPlayerPacket.Execute (RevivedPlayerPacket.cs:27) ─┼▶ FikaPlayer.ToggleDowned(false)
 revive de caído real ─▶ (mesmo)                                                 │   FIKA: IsAlive=true, DamageCoeff=1, DeathFade.Disable (instantâneo), FastBlur.Reset
                                                                                 ▼
                       FikaToggleDownedPatch.Postfix (wasDowned && !Downed && IsYourPlayer) ─▶ TraumaWakeEffects.BeginWake
                          ├▶ ApplyNative(Wake): UMA chamada de DoContusion; medidor (033) adota ~0,1 s depois; Tick confirma por HasKind/HasPendingTicket (até 3 tentativas, nunca empilha)
                          ├▶ visual do ICM (030) pela fonte Wake do medidor (nativo suprimido) — sem FastBlur no despertar
                          └▶ véu preto alpha 1→0 em 1 s (Canvas overlay) ─ 1º quadro não-preto já embaçado
 F12 desligando o desmaio: SuppressNextWake=true ─▶ Postfix consome ─▶ acorda normal (sem concussão/véu)
```

## 7. Riscos e dependências

- **Curvas do `FastBlur`/`DeathFade` não legíveis no dump (o despertar **não** depende mais delas; só o blur da entrada do desmaio)** (são `AnimationCurve` serializadas no prefab): por isso o véu é a garantia de "nenhum quadro limpo". Se o `Hit` mostrar blur fraco, o motion blur da concussão nativa e o véu cobrem; calibrar `Hit(1f)` em jogo (teste 3). **TODO confirmar:** potência máxima 1 do `Hit`.
- **Adiar `ToggleDowned(true)` por 0,5 s:** nesse intervalo o FIKA ainda não marcou o caído (`SetDamageCoeff(0)`/`PauseAllEffects`). A imunidade já vem do ICM (`FaintedPlayerIds` + `DamageTriggerPatch`, que bloqueia dano de combate a **humanos** desmaiados — `HealthPatches.cs:~38`). Dano ambiental (queda, fogo) não é bloqueado nesse meio segundo — comportamento já existente entre o hit e o `ToggleDowned` do frame seguinte, só mais longo. Aceitável; documentado.
- **`WakeLocalPlayer` com `DownedPending`:** desmaio de duração mínima (5 s) nunca fica menor que o lead (máx 2 s), mas o código cobre o cancelamento mesmo assim.
- **Confirmação pelo medidor (033):** `HasKind(Wake)`/`HasPendingTicket(Wake)` são dois membros novos do `ConcussionShockMeter` (somente leitura). A fonte nasce no **evento de início** do efeito (~0,1 s); por isso o `Tick` espera o ticket (válido por 1 s) antes de considerar a tentativa perdida. O peso do tipo `Wake` (×1, sem acúmulo) é do 034.
- **Duração total da concussão:** `DoContusion(t, força)` cria o efeito com `delay 0,1 + trabalho t + residue t/2`; a conta `t = (config − 0,1)/1,5` faz a duração **visível total** = a configurada. Se o jogo exibir o ícone só durante o "trabalho", o critério "15 s" pode parecer 10 s — conferir no teste e ajustar para `t = config`.
- **BringBackConcussion instalado:** continua somando concussão (cabeça/estilhaço) e **bloqueando o zunido** nativo (`OnTinnitusPatch`). Sem conflito de código; o efeito visual/balanço do ICM aparece, o zunido não, até a remoção do outro mod (decisão do usuário, item de concussão nativa).
- **Véu e UI do FIKA/EFT:** `sortingOrder 30000`, `raycastTarget=false` (não rouba clique). **TODO confirmar** em jogo que fica acima do HUD do FIKA.
- **Patches existentes que interagem:** `FreezeAxesPatch`/`FreezeCommandPatch` (input travado durante `BlackoutTimers` — inalterado), `SilenceVoicePatch` (`Player.Say`; complementa o novo patch de `Speaker.Play`), `MainLoopPatch` (wake dos bots — não toca o jogador local).
- **Ordem de inicialização:** `FikaToggleDownedPatch` precisa de `Fika.Core` carregado; `TargetMethod() == null` quando ausente (padrão `FikaRevivePatch`); `Plugin.Awake` já aplica as classes uma a uma com `try/catch`.
- **Sem pacote novo:** nada novo vai pela rede (o `DownedSyncPacket` do FIKA continua igual).

## 8. Checklist de implementação

- [ ] Criar `TraumaWakeEffects.cs` (concussão `Wake` por `ApplyNative` única + confirmação pelo medidor, véu, blur só na entrada, `ResetAll`, `SuppressNextWake`); acrescentar `HasKind`/`HasPendingTicket` ao `ConcussionShockMeter`.
- [ ] Criar `FikaDownedPatches.cs` e `DownedScreamPatch.cs`.
- [ ] `TraumaState.cs`: campos `BlackoutAudioDelay`, `DownedPending`, `DownedPendingAt` + `ResetAll` chama `TraumaWakeEffects.ResetAll()`.
- [ ] Plugin: 6 `ConfigEntry` na seção 11 (faixas e tooltips pt-BR), declarações `public static`.
- [ ] Plugin `Update`: curva de áudio `min(subida, descida)` com atraso; entrada do desmaio captura atraso e adia o `ToggleDowned(true)`; `TraumaWakeEffects.Tick(Time.time)` a cada frame.
- [ ] Plugin `WakeLocalPlayer`: cancelar o `DownedPending`, caminho sem FIKA chama `BeginWake`, flag `SuppressNextWake` no ramo "desmaio desligado no F12".
- [ ] `TraumaPurge`: contar `HasPending`/`DownedPending` no resíduo.
- [ ] `dotnet build -c Release` (0 erros/0 avisos); bump de versão (minor); `PROPRIEDADES.md`.
- [ ] Teste 1 (áudio): desmaiar e confirmar 1 s de volume 100% (log `[Wake]`) com atraso 0/1/5 e desmaio curto.
- [ ] Teste 2 (grito): 10 desmaios (≥4 tórax, ≥4 cabeça) sem nenhum grito; caído real do FIKA 30 s sem grito; após revive, fala de dor volta.
- [ ] Teste 3 (visão): embaçar antes de apagar; gravar a tela quadro a quadro no despertar (nenhum quadro limpo); calibrar `Hit` e véu.
- [ ] Teste 4 (concussão): 10 despertares seguidos com ícone de concussão em ≤0,5 s (log) e **uma única fonte `Wake` por despertar** (contador do log do medidor); revive de aliado; F12 desligado = acorda normal.
- [ ] Teste 5 (estado entre raids/Fika): sair de raid desmaiado, morrer desmaiado, transit; host e client; peers não escutam grito.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | ✅ | `TraumaWakeEffects.ResetAll()` chamado por `TraumaState.ResetAll()` (início de raid `Plugin.cs:529`; fim/troca de mundo `BandAidController.cs:1345`); restaura volume (`AudioListener.volume = 1`, já existente), esconde o véu, zera pendências e `DownedPending`; véu é **um** GameObject criado uma vez (sem alocação por raid). |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | `DownedScreamPatch`: `ReferenceEquals(MainPlayer.Speaker, __instance)`; `FikaToggleDownedPatch`: `IsYourPlayer` no Prefix e no Postfix (descarta `ObservedPlayer`/peers). |
| 3 | Alvos ofuscados/virtuais por assinatura; TODOS os overrides auditados — AP-03 | ✅ | §2: `ToggleDowned` virtual com **um** override (`ObservedPlayer`, `sealed`, remoto) — patch na base cobre o local; `Play` não-virtual; alvo do FIKA resolvido por `AccessTools.TypeByName`; a concussão é reconhecida pelo tipo aninhado nomeado (033; AP-09), sem pinar `GInterface352`. |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | Concussão por `DoContusion` (API do jogo; guard de `IsAlive`/`DamageCoeff` mapeado); blur por `FastBlur.Hit/Update`; áudio já era `AudioListener.volume`; sem escrever em campo interno. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | `ResetAll` (início e fim); morrer desmaiado → `ResetAll` no fim; alt-F4: N/A (processo termina). |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade — AP-05 | ✅ | §3: estado neutro de cada opção, quando cada valor é lido, faixas e padrões. |
| 7 | Re-invocação de método patcheado tem reentry-guard — AP-07 | ✅ | O Postfix de `ToggleDowned` **não** chama `ToggleDowned`; `WakeLocalPlayer` (ICM) chama `ToggleDowned(false)` uma vez e o `SuppressNextWake` evita efeito duplo. |
| 8 | Flags/caches de intercept validados contra o contexto atual — AP-08 | ✅ | `SuppressNextWake` é limpo no `finally` do ramo F12 e no `ResetAll`; `BeginWake` tem dedup de 0,5 s; `Tick` revalida `MainPlayer` a cada frame. |
| 9 | Todo patch-point reconfirmado no `.cs` do dump; "não existe" conferido no `types-index.json` — AP-09 | ✅ | Linhas lidas: `PhraseSpeakerClass.cs:176`, `ActiveHealthController.cs:4174`, `FastBlur.cs:75/86/97/105`, `DeathFade.cs:66-112`, `FikaPlayer.cs:91/595/609/613`, `ObservedPlayer.cs:1283`, `Bleedout.cs:38/104`, `IHealthController.cs:90`, `Player.cs:24347/25291`. Pendentes de build/jogo (marcados TODO): `FindActiveEffect` direto; potência máxima do `Hit`; sortingOrder do véu. |
| 10 | Skill EFT usada como lever confirmada não-inerte — AP-10 | N/A | A feature não usa skill do EFT. |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Nenhum pacote novo: o grito é silenciado **antes** de existir e o `DownedSyncPacket` do FIKA não muda. |

## Atualização 2026-11-12 — decisões do usuário (prevalecem sobre o texto acima)

- **Voz:** o Prefix de `PhraseSpeakerClass.Play` silencia **qualquer** fala de quem está desmaiado (`BlackoutTimers`) ou caído (FIKA `Downed`), jogador local e bots; morto não é silenciado. Opção `Silence Downed Voice` (substitui `Silence Downed Scream`). Arquivo: `DownedVoicePatch.cs`.
- **Visão ao acordar:** sem `FastBlur` e sem véu preto. A concussão `Wake` entra no medidor **sem zunido** (`NoRing`); uma ponte no medidor trata o ticket `Wake` como concussão nos ~0,1 s antes de a fonte nascer (evita visão limpa). Um quadro limpo ainda é possível no instante exato da chamada.
- **Revive:** Postfix em `FikaPlayer.ToggleDowned` (`FikaDownedPatches.cs`), com `Prepare` (nem aplica sem FIKA); ignora o revive enquanto o ICM está desmaiado; `TraumaWakeConcussion.Begin` é idempotente; `SuppressNext` cobre o despertar forçado pelo F12 (acorda normal).
- **Áudio:** curva `min(subida, descida)` com atraso capturado na entrada (`TraumaState.BlackoutAudioDelay`); só o áudio é afetado (`EffectIntensity` só alimenta o volume).
- **Lead antes de apagar (implementado em 2026-11-12, 1 s, F12 `Blackout Blur Lead Seconds` 0–2):** sem `FastBlur`. `TraumaFaint.Start` captura o lead e liga `ConcussionShockMeter.StartFaintLead` (só `VisualLevel`, pico 0,9, sobe em 0,3 s, dura lead + 2 s e some em 0,6 s; fora das fontes, do acúmulo, do esforço, do som e do movimento). O `ToggleDowned(true)` do FIKA espera o lead (`TraumaState.DownedPendingAt`, dispara no `Update` só se ainda vivo e não caído — PA-01-05; cancelado no despertar). O protótipo mostra a concussão com o jogador já "desmaiado" enquanto vivo (`FaintLeadActive`). Proteções e input travado valem desde o golpe; os peers veem o jogador em pé durante o lead.

## Histórico

| Data | Evento |
|---|---|
| 2026-11-11 | Spec técnica criada via `/create-technical-spec` |
| 2026-11-11 | Atualização para o item 033: a concussão do despertar vira **uma** fonte `Wake` via `ConcussionTriggers.ApplyNative` (some o laço de reaplicação por quadro — ponto PA-01-01 da review 01 — e o `FastBlur` do despertar — PA-01-02); confirmação pelo medidor, véu mantido como garantia dos primeiros quadros. Os demais pontos da review 01 (03–07) seguem pendentes |
