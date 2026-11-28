# 034 — Esforço, agravante e sub-concussão · Spec Técnica

**Mod:** TRL-ImmersiveCombatMedicine
**Spec funcional:** [034-esforco-agravante-subconcussao-01-spec.md](034-esforco-agravante-subconcussao-01-spec.md)
**Depende de:** [033 spec técnica rev. 2](../033-gatilhos-automaticos-concussao/033-gatilhos-automaticos-concussao-02-spec-tech.md) (medidor de choque, tickets, `ConcussionMeds`, `ConcussionAccumulation`)
**Criado:** 2026-11-11

> Fonte primária de verdade: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/) e o código do próprio mod (`modded-V5`, v1.18.2). **Protótipo:** valores provisórios; **entrega conjunta** com 031, 032 e 033 (um único build).

## 0. Evidência que sustenta as decisões

| Fato | Evidência |
|---|---|
| O giro **comandado** da câmera/corpo passa por `Player.Rotate(Vector2 deltaRotation, bool ignoreClamp = false)` (virtual). O caminho do mouse humano chama `Player.Rotate(new Vector2(Int_0·axes[2], Int_1·axes[3]))`; bots chamam `Rotate` pelo `BotSteering` (`ignoreClamp: true` em parte). **Nenhuma subclasse de `Player` sobrescreve** `Rotate` (os 10 overrides achados são de classes de **estado de movimento**, que `Rotate` chama por `CurrentManagedState`) | [Player.cs:25861-25874](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25861); [Class1728.cs:48](../../../../references/eft-decompiled/Assembly-CSharp/Class1728.cs#L48); [BotSteering.cs:81,175](../../../../references/eft-decompiled/Assembly-CSharp/BotSteering.cs#L81) |
| `Player.Look(deltaLookY, deltaLookX, withReturn)` **não** é o giro principal: é a olhada livre (limites `MOUSE_LOOK_*_LIMIT`, `HeadRotation`); o `ConcussionLookPatch` do ICM usa esse ponto só para somar o balanço da cabeça | [Player.cs:25877-25952](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25877); `ConcussionLookPatch.cs` |
| Entradas de esforço: `Player.IsSprintEnabled` (= `MovementContext.IsSprintEnabled` = `Physical.Sprinting`), `Player.CurrentStateName` (`EPlayerState.Jump`, `Sprint`), `Player.Velocity`, `Player.Pose`/`PoseLevel`, `Player.IsInPronePose`, `Player.Rotation` | [Player.cs:24651, 25173, 24613, 24575, 24591, 24609, 24595](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L24651); [EPlayerState.cs](../../../../references/eft-decompiled/Assembly-CSharp/EPlayerState.cs); [MovementContext.cs:1167](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L1167) |
| O efeito nativo pode ser **estendido** depois de criado: `AddWorkTime(float? time, bool reset)` soma ao `WorkStateTime` quando o estado é `Started` ou posterior (é o estado em que o `Adopt` do 033 roda) | [ActiveHealthController.cs:636-660](../../../../references/eft-decompiled/Assembly-CSharp/EFT.HealthSystem/ActiveHealthController.cs#L636) |
| O desmaio do ICM é um bloco **inline** no `Postfix` de `DamageTriggerPatch` (sorteia a duração, grava `BlackoutTimers`/`BlackoutStartTimes`, zera stamina, tira o controlador de escada, deita, tira a mira, `FikaBridge.SyncFaintStatus`); fora ele só há o espelho remoto em `BandAidNetworkHandler.cs:311` | [HealthPatches.cs:78-122](../../modded-V5/Patches/Trauma/HealthPatches.cs#L78); `BandAidNetworkHandler.cs:311` |
| O ICM já liga o desmaio ao `Plugin.Update` e conhece o despertar (`WakeLocalPlayer`); `TraumaState.IsFainted` é a flag estática do jogador local | `TRLImmersiveCombatMedicinePlugin.cs:689, 782`; [TraumaState.cs:36-55](../../modded-V5/Patches/Trauma/TraumaState.cs#L36) |
| A imagem recebe **um único** `k` (envelope × intensidade) e escala visão dupla, ondulação, aberração, dessaturação e vinheta; a visão dupla vem de `dist = 0,04 × Distance × k` | [ConcussionShaderView.cs:70-117](../../modded-V5/Patches/Trauma/ConcussionShaderView.cs#L70); [ConcussionPrototype.cs:64-117](../../modded-V5/Patches/Trauma/ConcussionPrototype.cs#L64) |
| Pontos de extensão que o 033 já deixou: `EShockKind.Relapse`, `Source.Counts/NoRing`, `RingLevel`, `ConcussionAccumulation.OnNewSource`, `ConcussionMeds.ProtectedUntil`, `ConcussionTriggers.ApplyNative` | 033 spec técnica §1.8, §5 |

## 1. Estratégia

**Uma máquina de estados local, `ConcussionEffort`, por cima do medidor do 033.** Ela lê o medidor, mede o esforço do jogador, e produz quatro saídas para as outras camadas: (1) um **acréscimo** de choque (`Extra`, o agravante), (2) o **aviso** (`WarnLevel`), (3) os **pulsos** da sub-concussão (`PulseLevel`, só visão dupla) e (4) gatilhos que passam pelo caminho do 033 (**recaída** via `ApplyNative`, **desmaio** via um helper extraído). Não cria efeito nativo próprio para os pulsos (sem ícone).

1. **Medição do esforço sem tocar o giro.** Postfix em `Player.Rotate` (`IsYourPlayer`, gate estático `ConcussionEffort.Measuring`): só acumula `|deltaRotation|` do quadro. Em `Tick`, a velocidade é a **média móvel exponencial de 0,5 s** (`tau = 0,5`) de `|Δ|/Δt` em graus/s. Rotações do jogo (queda, tropeço, extração) **não** passam por `Rotate` com comando de mouse, então não contam; o patch **ignora** `ignoreClamp == true`. A unidade do delta é **TODO confirmar** (log de calibração por segundo compara o `Rotate` com a variação de `Player.Rotation`).
2. **Barra de esforço** `bar ∈ [0,1]`: sobe por giro acima da tolerância (`over = clamp01((v − tol)/tol)`; taxa `over / TimeFullTurn`), por sprint (`1/TimeFullRun`) e por pulo (+`EffortPerJump` na borda de `EPlayerState.Jump`), tudo × `Sensitivity` × multiplicador do número da concussão (×1/1,25/1,5). Desce `1/RestSeconds` por segundo no **repouso** (sem sprint, sem giro acima da tolerância e `Velocity < 0,3` m/s **ou** agachado/deitado). Só avança com o jogador local **vivo, não desmaiado/caído, com concussão ou sub-concussão ativa e sem proteção por remédio** (a barra **continua descendo** com proteção). Fora disso: zero.
3. **Agravante.** `Extra = bar × AggravationMax` **suavizado** (subida 1 s, descida 2 s), somado pelo medidor ao nível total das saídas visual, sonora e de movimento (não ao `RingLevel`), com teto do `Combine Cap`. `WarnLevel = clamp01((bar − WarnFrom)/(1 − WarnFrom))` alimenta vinheta extra (030) e abafamento extra (031).
4. **Desmaio por agravante.** `bar ≥ 0,95` por `FullSeconds` contínuos **e** `BaseLevel ≥ MinShock` **e** fora da proteção **e** `ConfigBlackoutEnabled` ⇒ `TraumaFaint.Start(player, "esforço")`. O `TraumaFaint.Start` é o bloco inline do desmaio **extraído sem mudança de comportamento** e usado também pelo `DamageTriggerPatch` e pelo apagão. **Caído (FIKA) = desmaiado (PA-01-06):** `PlayerGate.IsActive(me)` (`!IsFainted && !Downed`, extraído de `ConcussionPrototype.CanRun`) manda; a borda do caído chama `ConcussionShockMeter.OnFaintStarted()`. **O desmaio avisa direto (PA-01-02):** `TraumaFaint.Start` → `Meter.OnFaintStarted` → `ConcussionEffort.OnFaintStarted()` **antes** de limpar as fontes (marca `_clearedByFaint`); a proteção de 60 s começa no **acordar** (e é limitada a 1 h enquanto desmaiado, nunca infinita).
5. **Sub-concussão.** Episódio = período com **fontes vivas** (`ConcussionShockMeter.LiveSourceCount > 0`; PA-01-01). O **pico** do episódio é o maior `Source.Peak` **antes** de máscara, atenuação e multiplicadores (`TakeEpisodePeak`; PA-01-03). No fim, se o episódio **terminou por fim natural** (ou o jogo removeu a concussão por remédio — **não** por desmaio/caído) e `pico ≥ 0,3`, começa a contagem (`SubSeconds` pelo número da concussão). **Recuperação independente (PA-01-04):** o fim de todo episódio arma um **timer de recuperação** no acúmulo (`SubSeconds()`); ao vencer sem novo episódio o contador zera, exista sub-concussão ou não. Pulsos: agendamento sorteado por intervalo médio `Lerp(Start, End, progresso)`, puxado para `FullBarSeconds` pela barra, `× Random(0,6–1,4)`; duração `Random(Min, Max)`; intensidade `PulseMax% × Lerp(1, 0,4, progresso)`; envelope `smoothstep` de entrada/saída (`min(0,5 s, dur/3)`). Pausados com concussão ativa, proteção por remédio, desmaio/caído ou visual indisponível. O 030 **pré-anexa** o view 0,6 s antes do pulso e o desanexa 1 s depois (`NextPulseAt`/`PulseEndAt`; PA-01-05).
6. **Recaída.** Em sub-concussão, sem proteção, com `bar ≥ 0,95` por `RelapseFullSeconds` e ≥ `RelapseMinInterval` desde a última: `ConcussionTriggers.ApplyNative(ahc, RelapseSeconds, RelapseShock, EShockKind.Relapse)` (o `Relapse` não tem zunido no 033) e a barra cai pela metade. A recaída é uma fonte normal do 033: conta no acúmulo (se ligado) e recebe os multiplicadores do número.
7. **Acúmulo** (`ConcussionAccumulation.OnNewSource`, chamado pelo `Adopt` do 033). Conta se a fonte tem `Counts`, intensidade-base ≥ 0,3 e `now − lastCountedAt > Window`; contador `1..3` (não passa de 3); `Wake` ×1 e não conta. Aplica duração/intensidade do número **à fonte** e, se a duração cresceu, **estende o efeito nativo** com `AddWorkTime(extra, false)` para o ícone acompanhar. No 3º, sorteia o **apagão** (deferido ao `Tick`).
8. **Remédios.** Lê `ConcussionMeds.IsProtected(now)` (033 §5): sem pulsos, sem recaída, barra sem subir; a contagem **não para**. Ao fim do prazo, se ainda resta tempo, volta; se acabou, **recuperado** (`count = 0`, barra 0).

*Descartado:* criar os pulsos como efeito nativo de concussão (traria ícone e zunido); medir pelo `Player.Look` (é a olhada livre); medir só por `Player.Rotation` (conta giro do jogo); usar `Update` próprio (usa o `Plugin.Update`, ordem já definida no 033).

## 2. Pontos de patch

| Alvo | Tipo | Motivo |
|---|---|---|
| [`Player.Rotate(Vector2, bool)`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25861) (`virtual`; **sem** override em `Player`) | **Postfix** | Medir o giro comandado (só `IsYourPlayer`, `ignoreClamp == false`) |
| `DamageTriggerPatch` ([HealthPatches.cs:78-122](../../modded-V5/Patches/Trauma/HealthPatches.cs#L78)) | **Refatoração**: bloco inline → `TraumaFaint.Start` | Reusar o desmaio sem duplicar |
| `ConcussionShockMeter.Adopt/Tick` (033) | **Modificação** | Estender efeito nativo (`AddWorkTime`), `Extra`, `BaseLevel` |
| `ConcussionPrototype.Tick` / `ConcussionShaderView.Tick` (030) | **Modificação** | Entrada `pulseK` (só visão dupla) e `WarnLevel` (vinheta) |
| `Plugin.Update` | **Modificação** | `ConcussionEffort.Tick` entre o `Tick` do medidor e o do protótipo |

**AP-03:** `Player.Rotate` virtual **sem** override em `Player` (grep no dump e no FIKA: só estados de movimento, que não são alvo). **AP-02:** o Postfix filtra `IsYourPlayer`; bots (`BotSteering`) ficam de fora.

## 3. Novas propriedades F12 (BepInEx)

Seção **`18. Concussão (Esforço)`** — 45 `ConfigEntry` (41 linhas da spec funcional; as 4 linhas "2ª / 3ª ou mais" viram 2 cada). **Provisórios**; lidas por **cache** (`ConfigFile.SettingChanged` filtrado por seção, mesmo padrão de `ConcussionVisualCfg`); nada por quadro no caminho quente além do cache.

| Nome (EN) | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| `Effort Enabled` | bool | `true` | — | — | Liga o esforço, o agravante e a sub-concussão. Desligado = só a concussão do 033. |
| `Effort Sensitivity` | float | `1.0` | 0–2 | — | Quão rápido o esforço enche a barra. 0 = a barra nunca sobe. |
| `Turn Tolerance Deg Per Sec` | float | `200` | 60–720 | — | Velocidade de giro (graus/s) acima da qual o giro conta como esforço. |
| `Sprint Counts As Effort` | bool | `true` | — | — | Correr conta como esforço. |
| `Jump Counts As Effort` | bool | `true` | — | — | Pular conta como esforço. |
| `Seconds To Fill Turning` | float | `10` | 3–60 | — | Tempo para encher a barra girando a 2× a tolerância. |
| `Seconds To Fill Sprinting` | float | `25` | 5–120 | — | Tempo para encher a barra só correndo. |
| `Effort Per Jump` | float | `0.05` | 0–0.3 | — | Quanto cada pulo soma na barra. 0 = pulo não conta. |
| `Rest Seconds To Empty` | float | `20` | 5–120 | — | Tempo de repouso para esvaziar a barra cheia. |
| `Aggravation Max Shock` | float | `0.3` | 0–0.5 | — | Acréscimo máximo de choque pelo esforço. 0 = sem agravante. |
| `Warning From Bar` | float | `0.7` | 0–1 | — | A partir de quanto da barra o aviso (visão estreita e som abafado) começa. 1 = sem aviso. |
| `Aggravation Faint Enabled` | bool | `true` | — | — | Esforço demais com choque alto pode fazer desmaiar. |
| `Aggravation Faint Min Shock` | float | `0.6` | 0–1 | — | Choque mínimo para desmaiar por esforço. 1 = nunca. |
| `Aggravation Faint Full Seconds` | float | `4` | 1–15 | — | Tempo com a barra cheia para desmaiar. |
| `Faint Protection Seconds` | float | `60` | 10–300 | — | Proteção contra novo desmaio por esforço (e apagão) depois de acordar. |
| `Subconcussion Enabled` | bool | `true` | — | — | Liga a sub-concussão (pulsos e recaída) depois da concussão. |
| `Subconcussion Seconds` | float | `300` | 30–900 | — | Duração da sub-concussão (1ª concussão). |
| `Pulse Min Seconds` | float | `1` | 0.5–5 | — | Duração mínima de um pulso de visão dupla. |
| `Pulse Max Seconds` | float | `5` | 1–10 | — | Duração máxima de um pulso (≥ mínima). |
| `Pulse Max Intensity Percent` | float | `25` | 0–60 | — | Intensidade máxima do pulso (% da visão dupla da concussão). |
| `Pulse Interval Start Seconds` | float | `40` | 5–300 | — | Intervalo médio entre pulsos no início, em repouso. |
| `Pulse Interval End Seconds` | float | `120` | 5–600 | — | Intervalo médio entre pulsos no fim, em repouso. |
| `Pulse Interval Full Bar Seconds` | float | `10` | 3–60 | — | Intervalo médio com a barra cheia. |
| `Relapse Enabled` | bool | `true` | — | — | Esforço na sub-concussão pode causar uma nova concussão. |
| `Relapse Full Bar Seconds` | float | `5` | 1–30 | — | Tempo com a barra cheia para a recaída. |
| `Relapse Shock` | float | `0.5` | 0.1–1 | — | Choque-base da recaída (antes dos multiplicadores). |
| `Relapse Seconds` | float | `8` | 3–30 | — | Duração-base da recaída. |
| `Relapse Min Interval Seconds` | float | `30` | 10–300 | — | Intervalo mínimo entre recaídas. |
| `Meds Protect Subconcussion` | bool | `true` | — | — | Remédios protegem da sub-concussão enquanto fazem efeito. |
| `Accumulation Enabled` | bool | `true` | — | — | Concussões seguidas ficam mais fortes (2ª e 3ª). Desligado = toda concussão vale como a 1ª. |
| `Accumulation Window Seconds` | float | `15` | 0–60 | **sim** | Concussões dentro dessa janela contam como uma. |
| `Relapse Counts In Accumulation` | bool | `true` | — | — | A recaída conta como concussão no acúmulo. |
| `Duration Multiplier 2nd` / `Duration Multiplier 3rd Plus` | float | `2.0` / `2.0` | 1–4 | — | Multiplicador de duração da 2ª e da 3ª concussão em diante. |
| `Intensity Multiplier 2nd` / `Intensity Multiplier 3rd Plus` | float | `1.4` / `1.7` | 1–3 | — | Multiplicador de intensidade (teto 1). |
| `Subconcussion Seconds 2nd` / `Subconcussion Seconds 3rd Plus` | float | `450` / `600` | 30–1200 | — | Duração da sub-concussão após a 2ª e a 3ª concussão. |
| `Effort Multiplier 2nd` / `Effort Multiplier 3rd Plus` | float | `1.25` / `1.5` | 1–3 | — | Quão mais rápido a barra sobe com 2ª e 3ª concussão. |
| `Blackout On Third Enabled` | bool | `true` | — | — | A 3ª concussão forte pode causar apagão (desmaio). |
| `Blackout On Third Chance Percent` | float | `35` | 0–100 | — | Chance de apagão na 3ª concussão. |
| `Blackout On Third Min Intensity` | float | `0.5` | 0–1 | — | Intensidade mínima da 3ª concussão para o apagão. |
| `Test Key Fill Effort Bar` | KeyboardShortcut | nenhuma | — | **sim** | Tecla de teste: enche a barra de esforço. |
| `Test Key Start Subconcussion` | KeyboardShortcut | nenhuma | — | **sim** | Tecla de teste: inicia a sub-concussão agora. |

**Semântica (AP-05):** neutro = comportamento do 033 (`Effort Enabled=false`). Teclas só reagem fora de campo de texto (`GUIUtility.keyboardControl`) e sem tecla = inertes.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded-V5/Patches/Trauma/ConcussionEffort.cs` | CRIAR | Máquina de estados: barra, agravo, aviso, sub-concussão, pulsos, recaída, apagão, recuperação; saídas `Extra`, `WarnLevel`, `PulseLevel` |
| `modded-V5/Patches/Trauma/ConcussionEffortCfg.cs` | CRIAR | Cache dos 45 `ConfigEntry` da seção 18 (`Init(ConfigFile)`) |
| `modded-V5/Patches/Trauma/PlayerGate.cs` | CRIAR | `IsActive(Player)` = vivo, **não** desmaiado e **não** caído (FIKA `Downed`); extraído de `ConcussionPrototype.CanRun` (que passa a usá-lo) |
| `modded-V5/Patches/Trauma/EffortRotatePatch.cs` | CRIAR | Postfix de `Player.Rotate` (mede giro comandado) |
| `modded-V5/Patches/Trauma/ConcussionAccumulation.cs` | MODIFICAR | Substitui o no-op do 033: contador, multiplicadores, janela, apagão deferido, extensão do efeito nativo |
| `modded-V5/Patches/Trauma/TraumaFaint.cs` | CRIAR | `Start(Player, string reason)`: o bloco inline do desmaio, extraído |
| `modded-V5/Patches/Trauma/HealthPatches.cs` | MODIFICAR | O ramo `shouldFaint` passa a chamar `TraumaFaint.Start(...)` (mesmo comportamento); as 2 linhas do 033 (`LastFaintAt`, `OnFaintStarted`) ficam dentro do helper |
| `modded-V5/Patches/Trauma/ConcussionShockMeter.cs` (033) | MODIFICAR | `Extra`, `BaseLevel`, `Adopt` estende o efeito nativo (`AddWorkTime`) quando o acúmulo aumenta a duração |
| `modded-V5/Patches/Trauma/ConcussionPrototype.cs` / `ConcussionShaderView.cs` (030) | MODIFICAR | `View.Tick(now, k, pulseK, opticAds)`: `pulseK` soma **só** à visão dupla; `WarnLevel` soma à vinheta; o visual fica ativo com `k + pulseK > 0` |
| `modded-V5/Patches/Trauma/TraumaState.cs` / `TraumaPurge.cs` | MODIFICAR | `ResetAll` → `ConcussionEffort.ResetAll()`; auditoria de resíduo |
| `modded-V5/TRLImmersiveCombatMedicinePlugin.cs` | MODIFICAR | 45 `ConfigEntry`; `ConcussionEffort.Tick` entre o `Tick` do medidor e o do protótipo; teclas de teste; versão |
| `PROPRIEDADES.md` | MODIFICAR | Seção 18 |

## 5. Stubs de código

```csharp
// modded-V5/Patches/Trauma/EffortRotatePatch.cs
using EFT; using HarmonyLib; using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    // ref: Player.cs:25861 — virtual, SEM override em Player (AP-03); o mouse humano chega por Class1728.cs:48
    [HarmonyPatch(typeof(Player), nameof(Player.Rotate))]
    internal static class EffortRotatePatch
    {
        [HarmonyPostfix]
        static void Postfix(Player __instance, Vector2 deltaRotation, bool ignoreClamp)
        {
            if (!ConcussionEffort.Measuring || ignoreClamp) return;            // caminho quente: 1 bool estático
            if (__instance == null || !__instance.IsYourPlayer || __instance.IsInventoryOpened) return;   // AP-02: bots fora; inventário aberto não conta (Player.cs:24940)
            ConcussionEffort.NoteRotate(Mathf.Abs(deltaRotation.x) + Mathf.Abs(deltaRotation.y));   // graus (TODO confirmar a unidade)
        }
    }
}
```

```csharp
// modded-V5/Patches/Trauma/ConcussionEffort.cs (núcleo) — rev. 2 (review 01)
using EFT; using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    internal static class ConcussionEffort
    {
        // saídas (lidas por 030/031/032 e pelo medidor do 033)
        internal static float Extra, WarnLevel, PulseLevel;
        internal static float NextPulseAt = -1f, PulseEndAt = -1f;            // PA-01-05: o 030 pré-anexa o view em volta do pulso
        internal static bool Measuring;                                       // gate do Postfix de Rotate

        private enum Phase { Idle, Main, Sub }
        private static Phase _phase;
        private static float _bar, _frameTurn, _turnSpeed, _lastRise;         // _turnSpeed = EMA 0,5 s (graus/s)
        private static float _fullSince = -1f, _lastRelapse = -999f;
        private static bool _episode, _clearedByFaint, _wasJump, _wasDown, _warned;
        private static float _subStart, _subDur, _subPausedLeft = -1f, _lastLog;
        private static float _pulseDur, _pulseIntensity, _pulseStartAt;
        private static float _faintProtUntil;
        internal static bool PendingBlackout;                                 // marcado pelo acúmulo (apagão da 3ª), executado no Tick
        private static float _extraSmooth;

        internal static void NoteRotate(float degrees) { _frameTurn += degrees; }

        internal static void Tick(float now, Player me)
        {
            float dt = Time.deltaTime;
            if (!ConcussionEffortCfg.Enabled || !TRLImmersiveCombatMedicinePlugin.ConfigMasterEnabled.Value || me == null || !me.HealthController.IsAlive)
            { if (_phase != Phase.Idle || _bar > 0f || _episode) ResetState(); Measuring = false; return; }

            ConcussionAccumulation.Tick(now);                                  // PA-01-04: timer de recuperação próprio
            PollTestKeys(now);                                                 // PA-01-07

            // desmaiado OU caído (FIKA) — PA-01-02/06: o desmaio avisa direto (TraumaFaint.Start → Meter.OnFaintStarted → Effort.OnFaintStarted);
            // aqui só a borda do CAÍDO e o despertar
            bool down = !PlayerGate.IsActive(me);                              // !TraumaState.IsFainted && !FikaPlayer.Downed
            if (down && !_wasDown) ConcussionShockMeter.OnFaintStarted();      // idempotente
            if (!down && _wasDown) _faintProtUntil = now + ConcussionEffortCfg.FaintProtectionSeconds;
            _wasDown = down;

            // episódio = há fontes vivas (PA-01-01); o pico vem das fontes ANTES de máscara/atenuação (PA-01-03)
            bool live = ConcussionShockMeter.LiveSourceCount > 0;
            if (live && !_episode) { _episode = true; PauseSub(now); ConcussionAccumulation.CancelRecovery(); }
            if (!live && _episode)
            {
                _episode = false;
                float peak = ConcussionShockMeter.TakeEpisodePeak();
                ConcussionAccumulation.ArmRecovery(now);                       // PA-01-04: a recuperação não depende de a sub-concussão existir
                if (_clearedByFaint) _clearedByFaint = false;                  // desmaio/caído limpou o choque: não começa sub nova
                else if (peak >= 0.3f && ConcussionEffortCfg.SubEnabled) StartSub(now, ConcussionAccumulation.SubSeconds());
                else ResumeSub(now);                                           // concussão fraca durante a sub: ela retoma
            }

            bool active = _episode || _phase == Phase.Sub;
            Measuring = active && !down;                                       // só mede com algo a agravar
            if (!active || down) { Extra = WarnLevel = PulseLevel = 0f; _frameTurn = 0f; _extraSmooth = 0f; return; }

            // velocidade de giro (EMA 0,5 s)
            float inst = dt > 0f ? _frameTurn / dt : 0f; _frameTurn = 0f;
            _turnSpeed += (inst - _turnSpeed) * (1f - Mathf.Exp(-dt / 0.5f));

            bool protectedByMed = ConcussionTriggerCfg.Enabled && ConcussionEffortCfg.MedsProtect && ConcussionMeds.IsProtected(now) && !_episode;
            UpdateBar(now, dt, me, protectedByMed);
            UpdateAggravation(dt);                                             // Extra e WarnLevel (+ log do aviso)
            TryFaint(now, me, ConcussionShockMeter.BaseLevel);                 // desmaio por agravante / apagão deferido
            if (_phase == Phase.Sub) TickSub(now, me, protectedByMed); else { PulseLevel = 0f; NextPulseAt = PulseEndAt = -1f; }
            LogSecond(now, me, protectedByMed);                                // PA-01-07
        }

        private static void UpdateBar(float now, float dt, Player me, bool protectedByMed)
        {
            float tol = ConcussionEffortCfg.TurnTolerance;
            float rise = 0f;
            if (!protectedByMed)
            {
                float over = Mathf.Clamp01((_turnSpeed - tol) / tol);                          // 0 em tol, 1 em 2×tol
                rise += over / Mathf.Max(0.1f, ConcussionEffortCfg.SecondsFillTurning);
                if (ConcussionEffortCfg.SprintCounts && me.IsSprintEnabled) rise += 1f / Mathf.Max(0.1f, ConcussionEffortCfg.SecondsFillSprinting);   // ref: Player.cs:24651
                rise *= ConcussionEffortCfg.Sensitivity * ConcussionAccumulation.EffortMultiplier();
                bool jump = me.CurrentStateName == EPlayerState.Jump;                          // ref: Player.cs:25173
                if (jump && !_wasJump && ConcussionEffortCfg.JumpCounts) _bar += ConcussionEffortCfg.EffortPerJump;
                _wasJump = jump;
            }
            bool resting = rise <= 0f && _turnSpeed < tol && !me.IsSprintEnabled &&
                           (me.Velocity.sqrMagnitude < 0.09f || me.Pose == EPlayerPose.Duck || me.IsInPronePose);   // ref: Player.cs:24613,24575,24609
            _lastRise = rise;
            if (rise > 0f) _bar += rise * dt;
            else if (resting || protectedByMed) _bar -= dt / Mathf.Max(0.1f, ConcussionEffortCfg.RestSeconds);
            _bar = Mathf.Clamp01(_bar);
            _fullSince = (_bar >= 0.95f && !protectedByMed) ? (_fullSince < 0f ? now : _fullSince) : -1f;
        }

        private static void UpdateAggravation(float dt)
        {
            float target = _episode ? _bar * ConcussionEffortCfg.AggravationMax : 0f;           // agravo só com concussão principal ativa
            float rate = target > _extraSmooth ? 1f : 0.5f;                                      // sobe em ~1 s, desce em ~2 s
            _extraSmooth = Mathf.MoveTowards(_extraSmooth, target, rate * dt * Mathf.Max(0.01f, ConcussionEffortCfg.AggravationMax));
            Extra = _extraSmooth;
            float w = ConcussionEffortCfg.WarnFrom;
            WarnLevel = (_episode && w < 1f) ? Mathf.Clamp01((_bar - w) / (1f - w)) : 0f;
            if (WarnLevel > 0f && !_warned) { _warned = true; TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Esforco] aviso: barra={_bar:0.00} vinheta/abafamento extra={WarnLevel:0.00}"); }
            else if (WarnLevel <= 0f) _warned = false;
        }

        private static void TryFaint(float now, Player me, float baseLevel)
        {
            bool blocked = !TRLImmersiveCombatMedicinePlugin.ConfigBlackoutEnabled.Value || !PlayerGate.IsActive(me) || now < _faintProtUntil;
            if (blocked) { PendingBlackout = false; return; }                                   // PA-01-09: nenhum apagão antigo vaza
            bool byEffort = ConcussionEffortCfg.FaintEnabled && _episode && baseLevel >= ConcussionEffortCfg.FaintMinShock
                            && _fullSince >= 0f && now - _fullSince >= ConcussionEffortCfg.FaintFullSeconds;
            if (byEffort) { TraumaFaint.Start(me, "esforço"); return; }
            if (PendingBlackout) { PendingBlackout = false; TraumaFaint.Start(me, "apagão (3ª concussão)"); }
        }

        // ----- sub-concussão -----
        private static void StartSub(float now, float seconds)
        { _phase = Phase.Sub; _subStart = now; _subDur = Mathf.Max(1f, seconds); _subPausedLeft = -1f; ScheduleNextPulse(now, firstOne: true);
          TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Esforco] sub-concussão iniciada dur={_subDur:0}s contador={ConcussionAccumulation.Count}"); }
        private static void PauseSub(float now) { if (_phase == Phase.Sub) { _subPausedLeft = _subStart + _subDur - now; _phase = Phase.Idle; PulseLevel = 0f; NextPulseAt = PulseEndAt = -1f; } }
        private static void ResumeSub(float now) { if (_subPausedLeft > 0f) { _subStart = now - (_subDur - _subPausedLeft); _phase = Phase.Sub; _subPausedLeft = -1f; ScheduleNextPulse(now, false); } }

        private static void TickSub(float now, Player me, bool protectedByMed)
        {
            float elapsed = now - _subStart;
            if (elapsed >= _subDur) { Recovered(); return; }                                      // contagem NUNCA para (nem com remédio)
            float progress = elapsed / _subDur;
            if (protectedByMed) { PulseLevel = 0f; NextPulseAt = now + 0.5f; PulseEndAt = -1f; return; }   // sem pulso e sem recaída; o relógio segue
            if (ConcussionEffortCfg.RelapseEnabled && _fullSince >= 0f && now - _fullSince >= ConcussionEffortCfg.RelapseFullSeconds
                && now - _lastRelapse >= ConcussionEffortCfg.RelapseMinInterval && !_episode)
            {
                _lastRelapse = now; _bar *= 0.5f; _fullSince = -1f;
                ConcussionTriggers.ApplyNative(me.ActiveHealthController, ConcussionEffortCfg.RelapseSeconds, ConcussionEffortCfg.RelapseShock, EShockKind.Relapse);   // 033
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo("[Esforco] recaída"); return;
            }
            if (now >= NextPulseAt && PulseEndAt <= now)
            {
                _pulseDur = Random.Range(ConcussionEffortCfg.PulseMin, Mathf.Max(ConcussionEffortCfg.PulseMin, ConcussionEffortCfg.PulseMax));
                _pulseIntensity = ConcussionEffortCfg.PulseMaxPercent / 100f * Mathf.Lerp(1f, 0.4f, progress);
                _pulseStartAt = now; PulseEndAt = now + _pulseDur; ScheduleNextPulse(PulseEndAt, false);
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Esforco] pulso dur={_pulseDur:0.0}s intensidade={_pulseIntensity:0.00}");
            }
            PulseLevel = now < PulseEndAt ? _pulseIntensity * PulseEnvelope(now) : 0f;
        }
        private static float PulseEnvelope(float now)
        { float f = Mathf.Min(0.5f, _pulseDur / 3f); return Mathf.SmoothStep(0f, 1f, Mathf.Min((now - _pulseStartAt) / f, (PulseEndAt - now) / f)); }
        private static void ScheduleNextPulse(float from, bool firstOne)
        {
            float progress = _subDur > 0f ? Mathf.Clamp01((from - _subStart) / _subDur) : 0f;
            float mean = Mathf.Lerp(ConcussionEffortCfg.IntervalStart, ConcussionEffortCfg.IntervalEnd, progress);
            mean = Mathf.Lerp(mean, ConcussionEffortCfg.IntervalFullBar, _bar);
            NextPulseAt = from + mean * (firstOne ? Random.Range(0.3f, 1f) : Random.Range(0.6f, 1.4f));
        }

        private static void Recovered()
        { _phase = Phase.Idle; _bar = 0f; _fullSince = -1f; PulseLevel = 0f; NextPulseAt = PulseEndAt = -1f; ConcussionAccumulation.Recovered();
          TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo("[Esforco] recuperado"); }
        internal static void OnRecoveredByTimer() { if (_phase == Phase.Sub) Recovered(); _bar = 0f; }   // o timer do acúmulo venceu

        // chamado por ConcussionShockMeter.OnFaintStarted ANTES de limpar as fontes (PA-01-02)
        internal static void OnFaintStarted()
        { _clearedByFaint = _episode || ConcussionShockMeter.LiveSourceCount > 0; _bar = 0f; _fullSince = -1f; PulseLevel = 0f; NextPulseAt = PulseEndAt = -1f;
          _faintProtUntil = Time.time + 3600f; }                                                   // vira now+60 s no acordar; teto de segurança (nunca "infinito")

        private static void LogSecond(float now, Player me, bool prot)
        {
            if (now - _lastLog < 1f) return; _lastLog = now;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Esforco] barra={_bar:0.00} giro={_turnSpeed:0}°/s sprint={me.IsSprintEnabled} taxa={_lastRise:0.000}/s extra={Extra:0.00} aviso={WarnLevel:0.00} " +
                $"estado={(_episode ? "concussão" : _phase == Phase.Sub ? "sub" : "ocioso")}{(prot ? "+remédio" : "")} contador={ConcussionAccumulation.Count} prox-pulso={(NextPulseAt > 0f ? (NextPulseAt - now).ToString("0") + "s" : "-")}");
        }

        private static void PollTestKeys(float now)                                              // PA-01-07: no Plugin.Update, junto da tecla do 029
        {
            if (GUIUtility.keyboardControl != 0) return;
            if (ConcussionEffortCfg.KeyFillBar.IsDown()) { _bar = 1f; _fullSince = now; }
            if (ConcussionEffortCfg.KeyStartSub.IsDown() && !_episode) StartSub(now, ConcussionAccumulation.SubSeconds());
        }

        private static void ResetState()
        { _phase = Phase.Idle; _bar = _turnSpeed = _frameTurn = _lastRise = 0f; _fullSince = -1f; _episode = _clearedByFaint = _wasJump = _wasDown = _warned = false; _subPausedLeft = -1f;
          PendingBlackout = false; _faintProtUntil = 0f; _extraSmooth = 0f; Extra = WarnLevel = PulseLevel = 0f; NextPulseAt = PulseEndAt = -1f; ConcussionAccumulation.ResetAll(); }
        internal static void ResetAll() { ResetState(); Measuring = false; _lastRelapse = -999f; }
    }
}
```

```csharp
// modded-V5/Patches/Trauma/ConcussionAccumulation.cs — substitui o no-op do 033 (rev. 2)
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    internal static class ConcussionAccumulation
    {
        internal static int Count { get; private set; }                    // 0..3
        private static float _lastCountedAt = -999f, _recoveryAt = -1f;

        // chamado pelo Adopt do 033 (efeito nativo já em Started, então AddWorkTime estende de verdade)
        internal static void OnNewSource(EShockKind kind, ref float peak, ref float duration)
        {
            if (!ConcussionEffortCfg.AccumEnabled) return;                 // neutro: toda concussão vale como a 1ª
            if (kind == EShockKind.Wake) return;                           // despertar: ×1 e não conta
            float now = Time.time;
            bool newlyCounted = false;                                     // PA-01-10: sem igualdade de float
            bool counts = peak >= 0.3f && (kind != EShockKind.Relapse || ConcussionEffortCfg.RelapseCounts);
            if (counts && (Count == 0 || now - _lastCountedAt > ConcussionEffortCfg.AccumWindow))
            { Count = Mathf.Min(3, Count + 1); _lastCountedAt = now; newlyCounted = true; }
            if (Count < 2) return;
            bool third = Count >= 3;
            peak = Mathf.Min(1f, peak * (third ? ConcussionEffortCfg.IntensityMul3 : ConcussionEffortCfg.IntensityMul2));
            duration *= third ? ConcussionEffortCfg.DurationMul3 : ConcussionEffortCfg.DurationMul2;
            // apagão: sorteio ÚNICO por concussão contada (somente na que acabou de virar a 3ª)
            if (newlyCounted && Count == 3 && ConcussionEffortCfg.BlackoutThirdEnabled && peak >= ConcussionEffortCfg.BlackoutMinIntensity)
            {
                bool hit = Random.value * 100f < ConcussionEffortCfg.BlackoutChance;
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Acumulo] 3ª concussão: sorteio de apagão {(hit ? "ACERTOU" : "errou")} (chance {ConcussionEffortCfg.BlackoutChance:0}%)");
                if (hit) ConcussionEffort.PendingBlackout = true;          // executado no Tick (guardas de desmaiado/caído/proteção)
            }
        }

        // PA-01-04: timer de recuperação PRÓPRIO — zera o contador mesmo se a sub-concussão não existir (desmaio, pico < 0,3, opção desligada)
        internal static void ArmRecovery(float now) { _recoveryAt = Count > 0 ? now + SubSeconds() : -1f; }
        internal static void CancelRecovery() { _recoveryAt = -1f; }
        internal static void Tick(float now)
        {
            if (_recoveryAt < 0f || now < _recoveryAt) return;
            _recoveryAt = -1f; Count = 0; _lastCountedAt = -999f;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo("[Acumulo] recuperado: contador zerado");
            ConcussionEffort.OnRecoveredByTimer();
        }

        internal static float SubSeconds() => !ConcussionEffortCfg.AccumEnabled || Count <= 1 ? ConcussionEffortCfg.SubSeconds : (Count == 2 ? ConcussionEffortCfg.SubSeconds2 : ConcussionEffortCfg.SubSeconds3);
        internal static float EffortMultiplier() => !ConcussionEffortCfg.AccumEnabled || Count <= 1 ? 1f : (Count == 2 ? ConcussionEffortCfg.EffortMul2 : ConcussionEffortCfg.EffortMul3);
        internal static void Recovered() { Count = 0; _lastCountedAt = -999f; _recoveryAt = -1f; }
        internal static void ResetAll() { Count = 0; _lastCountedAt = -999f; _recoveryAt = -1f; }
    }
}
```

```csharp
// modded-V5/Patches/Trauma/ConcussionShockMeter.cs (033) — acréscimos do 034 (rev. 2)
internal static float BaseLevel;                // o que o jogador SENTE (com máscara/atenuação): só para o limiar do desmaio por esforço
private static float _episodePeak;              // PA-01-03: maior Source.Peak ANTES de máscara/atenuação/multiplicadores
internal static int LiveSourceCount => _sources.Count;                    // PA-01-01: o fim do episódio vem daqui, não de BaseLevel
internal static float TakeEpisodePeak() { float p = _episodePeak; _episodePeak = 0f; return p; }

// Adopt(): antes de ConcussionAccumulation.OnNewSource(...)
_episodePeak = Mathf.Max(_episodePeak, peak);
// Adopt(): depois de OnNewSource — o ícone acompanha a duração multiplicada
float extend = dur - native.WorkStateTime;
if (extend > 0.01f) ConcussionNative.AddWorkTime(native, extend);        // (native as GClass3008)?.AddWorkTime(extend, false) — ref: ActiveHealthController.cs:636

// Tick(): TODO caminho zera BaseLevel (PA-01-01) — no retorno antecipado, no cálculo normal, em OnFaintStarted e em ResetAll
if (_sources.Count == 0 && _tickets.Count == 0) { VisualLevel = HearingLevel = RingLevel = MoveLevel = BaseLevel = 0f; return; }
// ... depois do cálculo do total:
BaseLevel = Mathf.Max(1f - v, Mathf.Max(1f - h, 1f - m));                // maior dos canais, SEM Extra
float x = ConcussionEffort.Extra;                                         // Extra já vem 0 fora do episódio
VisualLevel  = Mathf.Min(cap, (1f - v) + x);
HearingLevel = Mathf.Min(cap, (1f - h) + x);
MoveLevel    = Mathf.Min(cap, (1f - m) + x);                              // RingLevel NÃO recebe Extra

// Remove(IEffect) — PA-01-08: se o efeito nativo termina ANTES da fonte (ex.: AddWorkTime não estendeu), a fonte continua
internal static void Remove(IEffect native)
{
    if (native == null) return;
    for (int i = _sources.Count - 1; i >= 0; i--)
    {
        var s = _sources[i]; if (!ReferenceEquals(s.Native, native)) continue;
        bool early = s.Start + s.Duration - Time.time > 1f;
        if (early && !ConcussionNative.RemovalByUs && !ConcussionMeds.VanillaRemoval)                 // não foi pedido por nós nem por remédio vanilla
        { TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning("[033] efeito nativo terminou antes da fonte; fonte mantida até o fim do tempo dela."); s.Native = null; }
        else _sources.RemoveAt(i);
    }
}
// OnFaintStarted(): ConcussionEffort.OnFaintStarted() PRIMEIRO (para ver LiveSourceCount > 0), depois limpar fontes e zerar BaseLevel/_episodePeak
```

```csharp
// modded-V5/Patches/Trauma/TraumaFaint.cs — bloco inline de HealthPatches.cs:78-122, extraído SEM mudar comportamento
internal static class TraumaFaint
{
    /// <summary>reason só para o log ("dano", "esforço", "apagão (3ª concussão)").</summary>
    internal static void Start(Player player, string reason)
    {
        string id = player.ProfileId; float now = Time.time;
        if (TraumaState.BlackoutTimers.ContainsKey(id) || TraumaState.FaintedPlayerIds.Contains(id)) return;      // reentrada
        float rollMin = Mathf.Min(ConfigBlackoutDurationMin, ConfigBlackoutDurationMax), rollMax = Mathf.Max(ConfigBlackoutDurationMin, ConfigBlackoutDurationMax);
        float duration = Random.Range(rollMin, rollMax);
        TraumaState.BlackoutTimers[id] = now + duration; TraumaState.BlackoutStartTimes[id] = now;
        TraumaState.LastFaintAt[id] = now;                                                                         // 033
        ConcussionShockMeter.OnFaintStarted();                                                                     // 033
        TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Blackout] {id} duração sorteada: {duration:F1}s ({reason}; min={rollMin:F0} max={rollMax:F0})");
        // ... zera stamina, remove PlayerLadderController, IsInPronePose = true, SetAim(false), FikaBridge.SyncFaintStatus(player, true) — idêntico ao bloco atual
    }
}
// HealthPatches.cs: if (shouldFaint) { TraumaFaint.Start(__instance, "dano"); return; }
```

```csharp
// modded-V5/Patches/Trauma/ConcussionPrototype.cs (030) — alteração do trecho que alimenta a view (rev. 2)
float k = ConcussionShockMeter.VisualLevel * ConcussionVisualCfg.Intensity;           // 033: o nível vem do medidor (sem ADS Multiplier)
float pulseK = ConcussionEffort.PulseLevel;                                           // 034: só visão dupla (fração do valor cheio)
float warn = ConcussionEffort.WarnLevel;                                              // 034: vinheta extra
// PA-01-05: pré-anexar 0,6 s antes do pulso e desanexar 1 s depois, para não alocar/desalocar por pulso nem perder o começo dele
bool nearPulse = ConcussionEffort.NextPulseAt > 0f && now >= ConcussionEffort.NextPulseAt - 0.6f
              || ConcussionEffort.PulseEndAt > 0f && now <= ConcussionEffort.PulseEndAt + 1f;
if (ConcussionVisualCfg.Wanted && ((k + pulseK + warn) > 0f || nearPulse) && !ConcussionVisualCfg.BlockedByUpscaler) { /* ... View.Tick(now, k, pulseK, warn, ads && IsOpticAds(me)); */ }

// ConcussionShaderView.Tick(now, k, pulseK, warn, opticAds): o FadeIn de 0,3 s vale SÓ para k (o pulso tem envelope próprio)
float kFaded = k * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((now - _fadeInStart) / FadeInSeconds));
float dist = ConcussionVisualCfg.DoubleVision ? 0.04f * ConcussionVisualCfg.Distance * (kFaded + pulseK) : 0f;   // pulso = fração da visão dupla cheia
_mat.SetFloat(PVig, 0.9f * ConcussionVisualCfg.Vignette * Mathf.Min(1f, kFaded + 0.5f * warn));
// D (zoom das bordas) já usa 'dist', então cobre os pulsos; a guarda de transição (0,4 s) segue valendo: pulso suspenso = pulso perdido, sem fila
```

## 6. Fluxo de dados

```
ENTRADAS (jogador local)
 Player.Rotate (Postfix) ─▶ NoteRotate(|Δ|) ─▶ EMA 0,5 s (graus/s)          Player.IsSprintEnabled / CurrentStateName==Jump / Velocity / Pose
                                        └─────────────┬──────────────────────────────┘
                                                      ▼
                                 ConcussionEffort.Tick (Plugin.Update: Meter.Tick ▶ Effort.Tick ▶ Prototype.Tick)
EPISÓDIO (do medidor 033)
 BaseLevel > 0 ─▶ Main (agravo + aviso + desmaio por esforço)          BaseLevel→0 por fim natural e pico ≥ 0,3 ─▶ StartSub(duração pelo nº da concussão)
 desmaio ─▶ OnFaintStarted: barra 0, sem sub nova; acordou ─▶ +60 s de proteção

BARRA ─▶ Extra = barra × AggravationMax ─▶ Meter: soma em Visual/Hearing/Move (não no Ring) ─▶ 030/031/032
      ─▶ WarnLevel ─▶ vinheta extra (030) / abafamento extra (031)
      ─▶ cheia 4 s + choque ≥ 0,6 ─▶ TraumaFaint.Start("esforço")

SUB-CONCUSSÃO (contagem corre sempre)
 pulsos: PulseLevel ─▶ View.Tick(pulseK) (só visão dupla; sem ícone/som)       IsProtected(remédio) ─▶ sem pulso, sem recaída, barra não sobe
 barra cheia 5 s ─▶ ApplyNative(Relapse) ─▶ DoContusion ─▶ Started ─▶ Adopt (Relapse, NoRing) ─▶ OnNewSource (conta + multiplica + AddWorkTime)
 fim da contagem ─▶ Recovered: Count=0, barra 0

ACÚMULO
 Adopt ─▶ OnNewSource: conta (≥0,3, janela 15 s, ≤3) ─▶ ×duração/×intensidade ─▶ 3ª: sorteio 35% ─▶ PendingBlackout ─▶ Tick ─▶ TraumaFaint.Start("apagão")
```

## 7. Riscos e dependências

- **Unidade de `deltaRotation` (TODO confirmar).** O delta de `Player.Rotate` pode não estar em graus. O log de calibração (por segundo: velocidade média pelo `Rotate` e pela variação de `Player.Rotation`) valida; se houver fator, entra uma constante de conversão no `NoteRotate`. A tolerância (200 graus/s) é o parâmetro a calibrar em jogo.
- **Refatoração do desmaio.** Extrair o bloco inline para `TraumaFaint.Start` toca código **testado** (007/008). Mitigação: cópia literal do bloco, `/code-review` com diff lado a lado, e o ramo `shouldFaint` mantém o `return`.
- **Efeito nativo estendido.** `AddWorkTime` só estende com estado `Started` ou posterior; o `Adopt` roda no evento de início (já `Started`). Se a extensão falhar, o `Remove` do 033 **mantém a fonte** até o fim do tempo dela (regra do PA-01-08: só remove cedo se foi pedido por nós ou por remédio vanilla) e registra um aviso único; o ícone acompanha o tempo original nesse caso.
- **Pulsos × guardas do 030.** Os pulsos usam a mesma `View`; se o visual estiver suspenso (troca de óptica, DLSS/FSR), o pulso também (sem fila); `ConcussionPresentation.Visual` (033) decide se o visual é do ICM.
- **Medição só com algo a agravar.** `Measuring` só liga com concussão/sub-concussão e jogador vivo/em pé; o Postfix em `Rotate` custa 1 bool fora disso.
- **Remédios (033).** A proteção vem de `ConcussionMeds.IsProtected` (tabela do 033: ibuprofeno, morfina, estimulantes, eTG-change; bálsamo e Grizzly não). Se o 033 não fornecer a duração, a tabela por `TemplateId` é o fallback.
- **FIKA.** Tudo é local; o desmaio por agravante/apagão usa `FikaBridge.SyncFaintStatus` já existente (via `TraumaFaint.Start`). Nenhum pacote novo.
- **Desempenho.** `Tick` sai cedo sem concussão; `Random` e logs só em eventos; `Rotate` Postfix com gate estático.
- **Interação com ActionPOV/TarkovIRL.** A medição usa o giro comandado (`Rotate`), não a câmera final, então balanços de outros mods não contam.

## 8. Checklist de implementação

- [x] `PlayerGate.cs` (extrair de `ConcussionPrototype.CanRun`; caído = desmaiado) e usar em `ConcussionEffort`/`ConcussionPrototype`.
- [x] `ConcussionEffortCfg.cs` (cache por `SettingChanged`) + 45 `ConfigEntry` da seção 18 + teclas de teste + `PROPRIEDADES.md`.
- [x] `EffortRotatePatch.cs` (Postfix com gate estático) e log de calibração da unidade.
- [x] `TraumaFaint.cs` (extração do bloco inline) e `HealthPatches.cs` chamando-o; conferir diff lado a lado.
- [x] `ConcussionAccumulation.cs` real (contador, janela, multiplicadores, apagão deferido) e `Adopt` do 033 estendendo o efeito nativo (`AddWorkTime`).
- [x] `ConcussionShockMeter`: `BaseLevel` (zerado em **todo** caminho), `EpisodePeak`/`TakeEpisodePeak`, `LiveSourceCount`, `Extra`, `Remove` que mantém a fonte (PA-01-08), `OnFaintStarted` avisando o 034 primeiro.
- [x] Timer de recuperação do acúmulo (`ArmRecovery`/`Tick`), logs por segundo, tecla de teste e guarda de inventário (PA-01-04/07).
- [x] `ConcussionEffort.cs` (barra, agravo, aviso, desmaio, sub-concussão, pulsos, recaída, recuperação) + `ResetAll` em `TraumaState.ResetAll`/`TraumaPurge`.
- [x] 030: `View.Tick(now, k, pulseK, warn, opticAds)` (FadeIn só em `k`) e `ConcussionPrototype` lendo `VisualLevel`, `PulseLevel`, `WarnLevel`, com pré-anexar/desanexar em volta do pulso (PA-01-05).
- [x] `Plugin.Update`: `ConcussionShockMeter.Tick` ▶ `ConcussionEffort.Tick` ▶ `ConcussionPrototype.Tick`.
- [x] `dotnet build -c Release` sem erros (parte 2 do build conjunto; 1 aviso esperado `AudioLayerAvailable`, que some com a parte 031). O build único e o `/compile-mod` ficam para o fim.
- [ ] Teste 1: barra por giro/sprint/pulo e esvaziamento (taxas do critério); log de calibração.
- [ ] Teste 2: agravante, aviso e desmaio (choque ≥ 0,6, 4 s, proteção de 60 s).
- [ ] Teste 3: sub-concussão (início só por fim natural, 2–7 pulsos em 300 s, pulsos 1–5 s, sem ícone/som).
- [ ] Teste 4: remédio protege (contagem não para; volta ou "recuperado"); bálsamo e Grizzly não protegem.
- [ ] Teste 5: recaída (0,7/16 s na 2ª), acúmulo (1ª, 2ª, 3ª, janela 15 s, tecla de teste conta), apagão 35%; estado entre raids (3×).

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | ✅ | `ConcussionEffort.ResetAll` e `ConcussionAccumulation.ResetAll` em `TraumaState.ResetAll` (início e fim de raid); `Measuring=false`; nenhuma inscrição de evento nova (o Postfix de `Rotate` é patch estático). |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | `EffortRotatePatch` filtra `IsYourPlayer` e `ignoreClamp`; bots (`BotSteering.cs:81,175`) fora; `Tick` usa só o jogador local. |
| 3 | Alvos ofuscados/virtuais por assinatura; TODOS os overrides auditados — AP-03 | ✅ | §0/§2: `Player.Rotate` virtual **sem** override em `Player` (grep: só estados de movimento, `ClimbOverStateClass.cs:50` etc., que não são o alvo) e sem override no FIKA; nenhum alvo ofuscado novo (`TraumaFaint` é código do mod). |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | A recaída usa `ApplyNative`/`DoContusion` (033); o desmaio, o bloco existente do ICM; `AddWorkTime` é API pública do efeito; os pulsos não criam efeito nativo. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | `ResetAll` zera barra, fase, contador, proteção de desmaio, `PendingBlackout`; morte → `IsAlive` falso → `ResetState`; alt-F4: N/A. |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade — AP-05 | ✅ | §3 (45 entradas, neutro = comportamento do 033, faixas e dependências `Pulse Max ≥ Min`). |
| 7 | Re-invocação de método patcheado tem reentry-guard — AP-07 | ✅ | Nenhum método patcheado é reinvocado pelo patch; `TraumaFaint.Start` tem guarda de reentrada (`BlackoutTimers`/`FaintedPlayerIds`); `ApplyNative` já tem `OursBypass` (033). |
| 8 | Flags/caches de intercept validados contra o contexto atual — AP-08 | ✅ | `Measuring` recalculado a cada `Tick`; `PendingBlackout` revalida desmaiado/proteção antes de agir; proteção por remédio lida na hora (`now`). |
| 9 | Todo patch-point reconfirmado no `.cs` do dump; "não existe" conferido no `types-index.json` — AP-09 | ✅ | Linhas lidas: `Player.cs:24575,24591,24595,24609,24613,24651,25173,25861-25952`, `Class1728.cs:48`, `BotSteering.cs:81,175`, `ActiveHealthController.cs:636-660`, `EPlayerState.cs`, `MovementContext.cs:1167`; código do mod: `HealthPatches.cs:78-122`, `ConcussionShaderView.cs:70-117`, `ConcussionPrototype.cs:64-117`, `TraumaState.cs:36-55`, `Plugin.cs:689`. Pendentes (TODO): unidade de `deltaRotation`, estado do efeito no `AddWorkTime`. |
| 10 | Skill EFT usada como lever confirmada não-inerte — AP-10 | N/A | Não usa skill do EFT como lever. |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Nenhum pacote novo; o desmaio por esforço/apagão reaproveita `FikaBridge.SyncFaintStatus` e o resto é local. |

## Histórico

| Data | Evento |
|---|---|
| 2026-11-11 | Spec técnica criada via `/create-technical-spec` |
| 2026-11-11 | Revisão técnica 01 aplicada (10 pontos): `BaseLevel` zerado em todo caminho e fim do episódio por `LiveSourceCount`; desmaio avisa direto e caído = desmaiado (`PlayerGate`); pico do episódio medido antes de máscara/atenuação; timer de recuperação próprio do acúmulo; pré-anexar o view em volta dos pulsos (FadeIn só em `k`); logs por segundo, teclas de teste e guarda de inventário; `Remove` mantém a fonte estendida; `newlyCounted` no apagão; `ConcussionMeds.IsProtected` registrado no 033 |
