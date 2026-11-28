# 029 — Protótipo de concussão visual própria · Spec Técnica

**Mod:** TRL-ImmersiveCombatMedicine
**Spec funcional:** [029-prototipo-concussao-visual-propria-01-spec.md](029-prototipo-concussao-visual-propria-01-spec.md)
**Criado:** 2026-11-11

> Fonte primária de verdade: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/) e [references/fika-plugin/Fika.Core/](../../../../references/fika-plugin/Fika.Core/). Toda referência cita `arquivo.cs:linha`. Fork de trabalho: `modded-V5`. **Protótipo:** todas as decisões desta spec são provisórias até o teste em jogo (decisão do usuário, 2026-11-11).

## 0. O que o jogo faz hoje (evidência que sustenta as decisões)

| Fato | Evidência |
|---|---|
| A câmera do jogador é `CameraClass.Instance.Camera`; o FIKA a usa para o `DeathFade`/`FastBlur` do caído | [CameraClass.cs:197,322](../../../../references/eft-decompiled/Assembly-CSharp/CameraClass.cs#L197); [FikaPlayer.cs:633-645](../../../../references/fika-plugin/Fika.Core/Main/Players/FikaPlayer.cs#L633) |
| A rotação local da câmera é `base × Euler(CameraRotation + _headRotationVec) × offset`: `_headRotationVec` é um `Vector3` **completo** (X = cima/baixo, Y = lados, **Z = inclinação**), e o Z hoje é sempre 0 | [ProceduralWeaponAnimation.cs:1893,1962,2087](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Animations/ProceduralWeaponAnimation.cs#L1893); [Player.cs:25950-25951](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25950) (`HeadRotation = new Vector3(x2, _horizontal, 0f)`) |
| `_headRotationVec` é campo **privado com nome real** (não ofuscado); `SetHeadRotation(Vector3)` só o atribui | [ProceduralWeaponAnimation.cs:488,1859-1862](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Animations/ProceduralWeaponAnimation.cs#L488) |
| `Player.Look` **recalcula e reaplica** `SetHeadRotation` do zero a cada chamada (sem retorno antecipado) → somar depois do `Look` não acumula | [Player.cs:25877-25952](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25877) |
| `Look` é chamado a cada tick de entrada: `TranslateAxes` → `Player_0.Look(axes[4], axes[5])` (conceito: `Class1728` = `EFT.MoveInputTranslator`, rótulo 4.1 — AP-09) | [Class1728.cs:39-41](../../../../references/eft-decompiled/Assembly-CSharp/Class1728.cs#L39); `consolidated-mappings.txt:3072` |
| A arma **não** acompanha a câmera: a rotação das mãos/arma vem de `HandsRotation` por `RotationAction`; a câmera só soma o vetor da cabeça (é o mesmo mecanismo do olhar livre) | [MovementContext.cs:554-562](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L554) |
| O FIKA sincroniza `Player.HeadRotation` (campo público) pela rede, **só 2 eixos** (`Vector2`); `_headRotationVec` não é sincronizado | [ObservedPlayer.cs:994-995](../../../../references/fika-plugin/Fika.Core/Main/Players/ObservedPlayer.cs#L994); [FikaSerializationExtensions.cs:1119](../../../../references/fika-plugin/Fika.Core/Networking/FikaSerializationExtensions.cs#L1119) |
| O jogo desenha overlays de tela como image effects da câmera (`OnRenderImage` + `SSAAPropagator`); o tipo `SSAAPropagator` **não está** no dump do Assembly-CSharp | [DeathFade.cs:115-143](../../../../references/eft-decompiled/Assembly-CSharp/DeathFade.cs#L115); [FastBlur.cs:117-128](../../../../references/eft-decompiled/Assembly-CSharp/FastBlur.cs#L117) |
| **TarkovIRL** (mod externo, só no repo — não instalado no jogo) e **TRL-ActionPOV** (mod do usuário) patcheiam `Player.Look` (Postfix) e `ProceduralWeaponAnimation.SetHeadRotation` (Prefix que **retorna false**, escreve `_headRotationVec` por reflection e atribui `Player.HeadRotation`) | [Patch_Look.cs:15-30](../../../TarkovIRL-SPT4.0/Patch_Look.cs); [Patch_SetHeadRotation.cs:36-52](../../../TarkovIRL-SPT4.0/Patch_SetHeadRotation.cs) |

## 1. Estratégia

Três peças independentes, todas locais e sem rede:

1. **Balanço de câmera (Postfix em `Player.Look`).** Depois do `Look` do jogador local, soma `(pitch, yaw, roll)` ao campo `_headRotationVec` da `ProceduralWeaponAnimation` **escrevendo o campo direto** (`FieldRefAccess`, como o TarkovIRL), com `[HarmonyPriority(Priority.Last)]` para rodar depois do Postfix do TarkovIRL. Escrever o campo — e **não** chamar `SetHeadRotation` — evita (a) que o Prefix do TarkovIRL multiplique/deforme a nossa oscilação e (b) que o valor vá parar em `Player.HeadRotation`, que o FIKA transmite aos peers. Como `Look` reaplica o vetor limpo a cada chamada, nada acumula e, ao zerar a amplitude, a câmera volta sozinha no quadro seguinte. A oscilação é função pura do tempo (`Time.time`): duas senoides por eixo com frequências incomensuráveis ≤ 1,3 Hz (ritmo irregular, no máximo ~1,3 ciclo/s — cumpre o limite de conforto de 2 ciclos/s).
2. **Visão dupla (fotos pequenas + overlay).** A foto é tirada por um `CommandBuffer` anexado à câmera principal em `CameraEvent.BeforeImageEffects` com **um** `Blit(CameraTarget → RenderTexture pequena)`; o buffer é anexado só no quadro da captura e removido no quadro seguinte (fora do efeito e entre capturas: **custo zero**). Esse caminho **não** precisa do `SSAAPropagator` (cópia pura, sem entrar na cadeia de `source/destination`). Um anel de `K+1` `RenderTexture` (K = nº de cópias, 2–3) guarda as últimas fotos; cada foto é exibida por um `RawImage` num Canvas `ScreenSpaceOverlay` (material de UI padrão, sem shader novo) com alpha `Aα × fadeIn(idade/T) × fadeOut((K·T−idade)/T)` — o **crossfade é a própria vida útil de cada foto** e dura exatamente o intervalo `T = 1/fps` entre fotos. A "dança" é um deslocamento senoidal por cópia (fases diferentes) somado ao deslocamento de **âncora no mundo**: a rotação da câmera na hora da foto é guardada e, a cada quadro, a diferença (yaw/pitch/roll) vira pixels (`Δyaw / FOVh × largura`); fora do campo de visão a cópia some. O Canvas fica **abaixo** do HUD (`sortingOrder` negativo) e não intercepta cliques.
3. **Controle e medição (`ConcussionPrototype`, novo).** Máquina de estados `Off → Running → Ending → Off` dirigida por `Tick(now)` chamado no **topo** de `Plugin.Update` (antes de qualquer early-return — lição PA-01-04 da review do 027). A tecla (`KeyboardShortcut`, padrão `Keypad Period`) liga/desliga; o efeito encerra na hora se o jogador desmaiar, cair (FIKA) ou morrer; `ResetAll` (início e fim de raid) libera tudo. Ao encerrar grava o **resumo no log** (fotos, ms de captura, FPS durante × 2 s antes).

*Descartado:* `OnRenderImage` próprio na câmera (obriga a replicar o padrão `SSAAPropagator` do `DeathFade`, cujo tipo não temos no dump — fica como plano B, §7); chamar `SetHeadRotation` (passaria pelo Prefix do TarkovIRL e contaminaria `Player.HeadRotation`); girar a câmera pelo `Transform` (brigaria com o `RotationAction` e com a mira).

## 2. Pontos de patch

| Alvo | Tipo | Motivo |
|---|---|---|
| [`Player.cs:25877`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25877) `Look(float, float, bool)` | **Postfix** (novo, `Priority.Last`) | Soma o balanço ao vetor da cabeça depois que o `Look` (e o TarkovIRL) terminaram |
| [`ProceduralWeaponAnimation.cs:488`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Animations/ProceduralWeaponAnimation.cs#L488) `_headRotationVec` | **Escrita de campo** (`FieldRefAccess`) | Aplica o vetor sem passar por `SetHeadRotation` |
| [`CameraClass.cs:322`](../../../../references/eft-decompiled/Assembly-CSharp/CameraClass.cs#L322) `Camera` | **Leitura** | Câmera para o `CommandBuffer` e para ler FOV/rotação |
| [`Plugin.cs Update`](../../modded-V5/TRLImmersiveCombatMedicinePlugin.cs) (`:583`) | **Edição direta** | `ConcussionPrototype.Tick(Time.time)` como primeira linha |
| [`TraumaState.cs:42`](../../modded-V5/Patches/Trauma/TraumaState.cs#L42) `ResetAll` | **Edição direta** | Chama `ConcussionPrototype.ResetAll()` |

**AP-03 (virtual):** `Player.Look` é `public virtual` ([Player.cs:25877](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25877)); varredura por `override void Look(` em `Assembly-CSharp` e `Fika.Core` achou **apenas** `GClass279.Look()` (método **sem argumentos**, outra classe) — nenhum override da assinatura `(float, float, bool)`. O patch na base cobre o jogador local (inclusive `FikaPlayer`); o filtro `IsYourPlayer` descarta o resto. `SetHeadRotation` é não-virtual e **não** é patcheado por nós. Pendente de confirmação pelo grafo/`il-index`: **TODO confirmar** `scripts/il-index.sh overrides EFT.Player::Look`.

## 3. Novas propriedades F12 (BepInEx)

Seção nova **`14. Concussão (Protótipo)`** (sem renomear nada existente). Padrões e faixas da spec funcional; todas lidas no momento do uso, exceto onde indicado (AP-05).

| Seção | Nome (EN) | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|---|---|
| `14. Concussão (Protótipo)` | `Test Key Enabled` | bool | `true` | — | — | Liga a tecla de teste da concussão própria do ICM. Desligado = a tecla não faz nada. |
| `14. Concussão (Protótipo)` | `Test Key` | KeyboardShortcut | `Keypad Period` | — | — | Tecla que liga/desliga o efeito de concussão de teste (padrão: ponto do teclado numérico). |
| `14. Concussão (Protótipo)` | `Test Duration Seconds` | float | `10` | 1–60 | — | Quanto tempo o efeito de teste dura antes de sair sozinho (a saída suave vem depois). |
| `14. Concussão (Protótipo)` | `Intensity` | float | `0.5` | 0–1 | — | Intensidade geral do efeito. 0 = nenhuma alteração visível. |
| `14. Concussão (Protótipo)` | `Ghost Vision Enabled` | bool | `true` | — | — | Liga a visão dupla (cópias semitransparentes da imagem). |
| `14. Concussão (Protótipo)` | `Camera Sway Enabled` | bool | `true` | — | — | Liga o balanço de câmera nos três eixos (a arma não acompanha). |
| `14. Concussão (Protótipo)` | `Ghost Photos Per Second` | float | `10` | 2–30 | — | Quantas fotos da tela por segundo alimentam a visão dupla. Mais fotos = cópias mais atuais, custo um pouco maior. Mudar durante o efeito recria as imagens. |
| `14. Concussão (Protótipo)` | `Ghost Resolution Divisor` | int | `4` | 2–16 | — | Divisor da resolução das fotos (4 = um quarto da largura e altura). Maior = mais leve e mais borrado. Mudar durante o efeito recria as imagens. |
| `14. Concussão (Protótipo)` | `Ghost Copies` | int | `3` | 2–3 | — | Número de cópias semitransparentes na tela. |
| `14. Concussão (Protótipo)` | `Ghost Max Alpha` | float | `0.35` | 0–0.8 | — | Transparência máxima de cada cópia. 0 = cópias invisíveis. |
| `14. Concussão (Protótipo)` | `Sway Pitch Degrees` | float | `4` | 0–20 | — | Amplitude máxima do balanço de cima para baixo, em graus (na intensidade 1). 0 = eixo parado. |
| `14. Concussão (Protótipo)` | `Sway Yaw Degrees` | float | `5` | 0–20 | — | Amplitude máxima do balanço para os lados, em graus (na intensidade 1). 0 = eixo parado. |
| `14. Concussão (Protótipo)` | `Sway Roll Degrees` | float | `8` | 0–20 | — | Amplitude máxima da inclinação lateral da câmera, em graus (na intensidade 1). 0 = eixo parado. |
| `14. Concussão (Protótipo)` | `Ramp In Seconds` | float | `0.5` | 0–5 | — | Tempo para o efeito chegar à intensidade total. 0 = entra na hora. |
| `14. Concussão (Protótipo)` | `Ramp Out Seconds` | float | `1.0` | 0–5 | — | Tempo da saída suave do efeito. 0 = sai na hora. |
| `14. Concussão (Protótipo)` | `Ghost World Anchored` | bool | `true` | — | — | As cópias acompanham o mundo quando você gira a câmera (e somem se a foto sair do campo de visão). Desligado = cópias presas à tela. |
| `14. Concussão (Protótipo)` | `Ghost Fade On Fast Turn` | bool | `true` | — | — | Reduz a transparência das cópias quando você gira rápido. |
| `14. Concussão (Protótipo)` | `Ghost Extra Rate On Fast Turn` | bool | `false` | — | — | Aumenta a frequência de fotos (até 30/s) quando você gira rápido. |
| `14. Concussão (Protótipo)` | `ADS Multiplier` | float | `1.0` | 0–1 | — | Multiplicador da intensidade enquanto você mira. 1 = sem redução. |
| `14. Concussão (Protótipo)` | `Capture Point` | enum | `AfterImageEffects` | `BeforeImageEffects` \| `AfterImageEffects` | **sim** | Ferramenta de teste: em que ponto da renderização a foto é tirada. "Depois" casa com a cor que você vê; "Antes" evita pegar efeitos de imagem. Vale na próxima vez que a visão dupla for ligada. |
| `14. Concussão (Protótipo)` | `Ghost Flip Vertical` | bool | `false` | — | **sim** | Ferramenta de teste: inverte verticalmente as cópias se a captura sair de cabeça para baixo nesta GPU/API gráfica. |

**Semântica (AP-05):** estado neutro de cada opção = comportamento de hoje (sem efeito): `Test Key Enabled=false` → tecla inerte; `Intensity=0`, ambas as camadas desligadas ou `Ghost Max Alpha=0`/amplitudes 0 → sem alteração visível. `Duration`, `Ramp In/Out` são lidos **na entrada/saída** do efeito; `Intensity`, `Ghost Max Alpha`, `Ghost Copies` (≤ K do anel), amplitudes, `ADS Multiplier` e `World Anchored` são lidos **a cada quadro** (ao vivo); `Ghost Photos Per Second` e `Ghost Resolution Divisor` são relidos na **próxima captura** e, se mudarem, o anel é recriado.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded-V5/Patches/Trauma/ConcussionPrototype.cs` | CRIAR | Máquina de estados, tecla, envelope, função de balanço, guardas de estado, resumo de log, `ResetAll`, `ResidualCount` |
| `modded-V5/Patches/Trauma/ConcussionGhostView.cs` | CRIAR | Anel de `RenderTexture`, `CommandBuffer` de captura, Canvas + `RawImage`s, alpha/offset por cópia, liberação |
| `modded-V5/Patches/Trauma/ConcussionLookPatch.cs` | CRIAR | Postfix em `Player.Look` (soma o balanço ao vetor da cabeça) |
| `modded-V5/TRLImmersiveCombatMedicinePlugin.cs` | MODIFICAR | 21 `ConfigEntry` da seção 14; `Tick` no topo do `Update`; bump de versão |
| `modded-V5/Patches/Trauma/TraumaState.cs` | MODIFICAR | `ResetAll` chama `ConcussionPrototype.ResetAll()` |
| `modded-V5/Patches/Trauma/TraumaPurge.cs` | MODIFICAR | Resíduo inclui `ConcussionPrototype.ResidualCount` (RTs alocadas, buffer anexado, estado ≠ Off) |
| `modded-V5/TRL-ImmersiveCombatMedicine.csproj` | MODIFICAR | `<Version>` (minor) e `UnityEngine.IMGUIModule` como referência (checagem de foco em campo de texto) — **TODO confirmar** que a DLL já está em `References/` (está listada) |
| `PROPRIEDADES.md` | MODIFICAR | Seção 14 (21 entradas) |

## 5. Stubs de código

```csharp
// modded-V5/Patches/Trauma/ConcussionLookPatch.cs
using System;
using EFT;
using EFT.Animations;
using HarmonyLib;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>Item 029 — soma o balanço de câmera ao vetor da cabeça DEPOIS do Look (e do TarkovIRL).
    /// Escreve o campo direto: não passa por SetHeadRotation (Prefix do TarkovIRL) nem toca Player.HeadRotation (rede FIKA).</summary>
    [HarmonyPatch(typeof(Player), nameof(Player.Look))] // ref: Player.cs:25877 — virtual, sem override da assinatura (AP-03)
    internal static class ConcussionLookPatch
    {
        // ref: ProceduralWeaponAnimation.cs:488 — campo privado de nome real (não ofuscado).
        // PA-01-09: resolvido UMA vez em ConcussionPrototype.Init() (chamado no Awake) com try/catch, como o PlayerRef do plugin;
        // null = indisponível. NUNCA em inicializador estático deste patch (TypeInitializationException derrubaria o Look a cada quadro).
        private static AccessTools.FieldRef<ProceduralWeaponAnimation, Vector3> HeadVec => ConcussionPrototype.HeadVec;

        [HarmonyPostfix]
        [HarmonyPriority(Priority.Last)]                                   // roda depois do Postfix de Look do TarkovIRL
        private static void Postfix(Player __instance)
        {
            if (!ConcussionPrototype.SwayActive) return;                   // caminho quente: 1 leitura de bool
            try
            {
                if (__instance == null || !__instance.IsYourPlayer) return; // AP-02
                var pwa = __instance.ProceduralWeaponAnimation;             // ref: Player.cs:25951
                if (pwa == null || HeadVec == null) return;
                bool ads = __instance.HandsController != null && __instance.HandsController.IsAiming; // ref: Player.cs:25879
                Vector3 sway = ConcussionPrototype.SwayAt(Time.time, ads);
                if (sway == Vector3.zero) return;
                HeadVec(pwa) += sway;                                       // Look já reaplicou o vetor limpo neste frame: não acumula
                ConcussionPrototype.NoteSwayApplied(sway);
            }
            catch (Exception ex)
            {
                ConcussionPrototype.Fail("Look.Postfix", ex);               // encerra o efeito e loga uma vez
            }
        }
    }
}
```

```csharp
// modded-V5/Patches/Trauma/ConcussionPrototype.cs
using System;
using System.Diagnostics;
using System.Reflection;
using Comfort.Common;
using EFT;
using HarmonyLib;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>Item 029 — concussão visual própria (protótipo). Estado estático LIMPO por ResetAll (AP-01).</summary>
    internal static class ConcussionPrototype
    {
        private enum State { Off, Running, Ending }

        private static State _state;
        private static float _startAt, _endAt, _outStart, _outFrom;
        private static float _inFrom, _rampIn, _rampOut;     // PA-01-02/10: rampas capturadas em Start/BeginOut; _inFrom = envelope ao religar
        private static bool _ghostWanted;                    // PA-01-01: espelho de 'Ghost Vision Enabled' (SettingChanged); o Tick so compara bools
        private static double _frameMsMaxOther;              // PA-01-07: maior quadro SEM captura durante o efeito
        private static float _lastLogAt;
        private static Vector3 _maxApplied;                  // |sway| máximo por eixo na janela de 1 s (log)
        private static Vector3 _lastSway; private static int _lastSwayFrame = -1;

        // medição (resumo ao fim)
        private static int _photos; private static double _captureMsSum, _captureMsMax, _frameMsMaxOnCapture;
        private static double _fpsDuringSum; private static int _fpsDuringFrames; private static float _fpsPre;
        // janela de 2 s de FPS ANTES do efeito (gated pela tecla de teste habilitada)
        private static float _winSum; private static int _winFrames; private static float _lastWinFps;

        private static readonly Type FikaPlayerType = AccessTools.TypeByName("Fika.Core.Main.Players.FikaPlayer");
        private static readonly PropertyInfo DownedProp = FikaPlayerType != null ? AccessTools.Property(FikaPlayerType, "Downed") : null; // ref: FikaPlayer.cs:91

        private static readonly ConcussionGhostView Ghost = new ConcussionGhostView();

        // PA-01-09: resolve o FieldRef uma vez (Awake) + assina SettingChanged (PA-01-01). null = balanço indisponível (loga 1 aviso).
        internal static AccessTools.FieldRef<EFT.Animations.ProceduralWeaponAnimation, Vector3> HeadVec;
        internal static void Init()
        {
            try { HeadVec = AccessTools.FieldRefAccess<EFT.Animations.ProceduralWeaponAnimation, Vector3>("_headRotationVec"); }
            catch (Exception ex) { HeadVec = null; TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"[Concussao] _headRotationVec indisponível, balanço desligado: {ex.Message}"); }
            var g = TRLImmersiveCombatMedicinePlugin.ConfigConcussionGhostEnabled;
            _ghostWanted = g.Value;
            g.SettingChanged += (s, e) => _ghostWanted = g.Value;           // inscrição ÚNICA no Awake (plugin vive a sessão): sem vazamento por raid
        }

        internal static bool SwayActive => _state != State.Off && HeadVec != null && TRLImmersiveCombatMedicinePlugin.ConfigConcussionSwayEnabled.Value;
        internal static int ResidualCount => (_state != State.Off ? 1 : 0) + Ghost.AllocatedCount;

        // ---------- Tick: chamado no TOPO de Plugin.Update (antes dos early-returns) ----------
        internal static void Tick(float now)
        {
            // PA-01-08: chave mestra 'Ativar Mod' - desligar o mod encerra o efeito (limpeza garantida) e deixa a tecla inerte
            if (!TRLImmersiveCombatMedicinePlugin.ConfigMasterEnabled.Value)
            { if (_state != State.Off) End("mod desligado", immediate: true); return; }
            bool keyEnabled = TRLImmersiveCombatMedicinePlugin.ConfigConcussionTestKeyEnabled.Value;
            if (_state == State.Off && !keyEnabled) return;                  // custo ~0 com a tecla desligada

            TrackFps(Time.unscaledDeltaTime);
            if (keyEnabled && TRLImmersiveCombatMedicinePlugin.ConfigConcussionTestKey.Value.IsDown() && !TextFieldFocused())
                OnKey(now);
            if (_state == State.Off) return;

            if (!TryGetLocalPlayer(out Player me) || !CanRun(me))
            { End("estado do personagem mudou (desmaio/queda/morte)", immediate: true); return; }

            if (_state == State.Running && now >= _endAt) BeginOut(now);
            float env = EnvelopeAt(now);
            if (_state == State.Ending && now >= _outStart + Mathf.Max(0.01f, _rampOut))
            { End("fim", immediate: false); return; }

            // PA-01-01: reconciliacao unica por quadro (2 bools). O ligar/desligar real so acontece quando o valor MUDA.
            if (_ghostWanted) { if (!Ghost.IsActive) Ghost.Begin(); Ghost.Tick(now, env); }
            else if (Ghost.IsActive) Ghost.End();                            // desanexa o buffer, libera as RTs, esconde o Canvas
            _fpsDuringSum += Time.unscaledDeltaTime; _fpsDuringFrames++;
            if (!Ghost.CaptureFrameNow) _frameMsMaxOther = Math.Max(_frameMsMaxOther, Time.unscaledDeltaTime * 1000.0);  // PA-01-07
            if (now - _lastLogAt >= 1f) LogSecond(now);
        }

        private static void OnKey(float now)
        {
            if (_state == State.Running) { BeginOut(now); return; }          // apertar durante o efeito = encerrar com saída suave
            if (_state == State.Ending)                                      // PA-01-02: durante a saída o toque RELIGA a partir do valor atual
            { _inFrom = EnvelopeAt(now); _startAt = now; _endAt = now + TRLImmersiveCombatMedicinePlugin.ConfigConcussionDuration.Value;
              _rampIn = TRLImmersiveCombatMedicinePlugin.ConfigConcussionRampIn.Value; _state = State.Running; return; }
            if (!TryGetLocalPlayer(out Player me) || !CanRun(me)) return;    // fora de raid/desmaiado/caído/morto: inerte
            Start(now);
        }

        private static void Start(float now)
        {
            _state = State.Running; _startAt = now; _endAt = now + TRLImmersiveCombatMedicinePlugin.ConfigConcussionDuration.Value;
            _inFrom = 0f; _rampIn = TRLImmersiveCombatMedicinePlugin.ConfigConcussionRampIn.Value; _frameMsMaxOther = 0;
            _photos = 0; _captureMsSum = _captureMsMax = _frameMsMaxOnCapture = 0; _fpsDuringSum = 0; _fpsDuringFrames = 0;
            _fpsPre = _lastWinFps; _lastLogAt = now; _maxApplied = Vector3.zero;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Concussao] ligada dur={_endAt - _startAt:0.#}s intensidade={TRLImmersiveCombatMedicinePlugin.ConfigConcussionIntensity.Value:0.##}");
        }

        private static void BeginOut(float now)
        { _outFrom = EnvelopeAt(now); _outStart = now; _rampOut = TRLImmersiveCombatMedicinePlugin.ConfigConcussionRampOut.Value; _state = State.Ending; }  // PA-01-10

        // Envelope 0..1 (função pura do tempo; usado pelo Look e pelo Ghost no mesmo quadro)
        internal static float EnvelopeAt(float now)
        {
            if (_state == State.Off) return 0f;
            if (_state == State.Running)
            {
                return _rampIn <= 0f ? 1f : Mathf.Lerp(_inFrom, 1f, Smooth((now - _startAt) / _rampIn));   // PA-01-02: parte de _inFrom
            }
            return _rampOut <= 0f ? 0f : _outFrom * (1f - Smooth((now - _outStart) / _rampOut));
        }

        // Balanço: duas senoides por eixo, |valor|<=1, f<=1,31 Hz (período >= 0,76 s — conforto: <= 2 ciclos/s)
        internal static Vector3 SwayAt(float t, bool ads)
        {
            float k = EnvelopeAt(t) * TRLImmersiveCombatMedicinePlugin.ConfigConcussionIntensity.Value
                      * (ads ? TRLImmersiveCombatMedicinePlugin.ConfigConcussionAdsMultiplier.Value : 1f);
            if (k <= 0f) return Vector3.zero;
            float p = Wave(t, 0.41f, 1.13f, 0.0f, 1.7f);
            float y = Wave(t, 0.53f, 0.97f, 2.1f, 0.6f);
            float r = Wave(t, 0.37f, 1.31f, 4.0f, 3.2f);
            return new Vector3(p * TRLImmersiveCombatMedicinePlugin.ConfigConcussionSwayPitch.Value,
                               y * TRLImmersiveCombatMedicinePlugin.ConfigConcussionSwayYaw.Value,
                               r * TRLImmersiveCombatMedicinePlugin.ConfigConcussionSwayRoll.Value) * k;
        }
        private static float Wave(float t, float f1, float f2, float ph1, float ph2) =>
            0.6f * Mathf.Sin(6.2831853f * f1 * t + ph1) + 0.4f * Mathf.Sin(6.2831853f * f2 * t + ph2);
        private static float Smooth(float x) => Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(x));

        internal static void NoteSwayApplied(Vector3 s)
        {
            _lastSway = s; _lastSwayFrame = Time.frameCount;
            _maxApplied = new Vector3(Mathf.Max(_maxApplied.x, Mathf.Abs(s.x)), Mathf.Max(_maxApplied.y, Mathf.Abs(s.y)), Mathf.Max(_maxApplied.z, Mathf.Abs(s.z)));
        }

        // Guardas: personagem vivo, consciente (ICM) e não caído (FIKA)
        private static bool TryGetLocalPlayer(out Player me)
        {
            me = Singleton<GameWorld>.Instance?.MainPlayer;                  // AP-02: só o jogador local
            return me != null;
        }
        private static bool CanRun(Player me) =>
            me.HealthController != null && me.HealthController.IsAlive && !TraumaState.IsFainted
            && !(DownedProp != null && (bool)DownedProp.GetValue(me));

        private static bool TextFieldFocused() => GUIUtility.keyboardControl != 0; // F12 aberto com foco em campo de texto: não dispara

        // Fim: immediate=true (desmaio/queda/morte/ResetAll) desfaz o balanço do quadro corrente
        internal static void End(string why, bool immediate)
        {
            if (_state == State.Off) return;
            if (immediate && _lastSwayFrame == Time.frameCount)             // remove o que este quadro já somou (Look só reaplica no próximo)
            {
                var me = Singleton<GameWorld>.Instance?.MainPlayer;
                var pwa = me?.ProceduralWeaponAnimation;
                if (pwa != null) { try { var f = AccessTools.FieldRefAccess<EFT.Animations.ProceduralWeaponAnimation, Vector3>("_headRotationVec"); f(pwa) -= _lastSway; } catch { } }
            }
            _state = State.Off;
            Ghost.End();                                                     // libera RTs, desanexa o buffer, esconde o Canvas
            LogSummary(why);
        }

        internal static void Fail(string where, Exception ex)
        {
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogError($"[Concussao] {where}: {ex.Message}");
            End("erro em " + where, immediate: true);
        }

        internal static void ResetAll()                                      // início E fim de raid — idempotente
        {
            if (_state != State.Off) End("fim de raid", immediate: true); else Ghost.End();
            _lastSwayFrame = -1; _winSum = 0f; _winFrames = 0; _lastWinFps = 0f;
        }

        // ---------- medição ----------
        private static void TrackFps(float dt)
        {
            if (_state != State.Off) return;                                 // janela pré-efeito só fora do efeito
            _winSum += dt; _winFrames++;
            if (_winSum >= 2f) { _lastWinFps = _winFrames / _winSum; _winSum = 0f; _winFrames = 0; }
        }
        internal static void NoteCapture(double ms) { _photos++; _captureMsSum += ms; _captureMsMax = Math.Max(_captureMsMax, ms); }
        internal static void NoteCaptureFrame(double frameMs) => _frameMsMaxOnCapture = Math.Max(_frameMsMaxOnCapture, frameMs);  // PA-01-07
        private static void LogSecond(float now)
        {
            _lastLogAt = now;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Concussao] balanco max pitch={_maxApplied.x:0.##} yaw={_maxApplied.y:0.##} roll={_maxApplied.z:0.##} graus");
            _maxApplied = Vector3.zero;
        }
        private static void LogSummary(string why)
        {
            double fpsDuring = _fpsDuringSum > 0 ? _fpsDuringFrames / _fpsDuringSum : 0;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                $"[Concussao] resumo ({why}): fotos={_photos} cpu-agendar(ms) med={(_photos > 0 ? _captureMsSum / _photos : 0):0.###} max={_captureMsMax:0.###} " +
                $"quadro-max-na-captura={_frameMsMaxOnCapture:0.#}ms quadro-max-outros={_frameMsMaxOther:0.#}ms fps-durante={fpsDuring:0.#} " +
                $"fps-antes={(_fpsPre > 0f ? _fpsPre.ToString("0.#") : "n/d")} imagens-alocadas={Ghost.AllocatedCount} (custo de GPU = fps-durante x fps-antes)");
        }
    }
}
```

```csharp
// modded-V5/Patches/Trauma/ConcussionGhostView.cs
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>Item 029 — fotos pequenas + overlay. Tudo alocado em Begin e liberado em End (zero fora do efeito).
    /// NOTA DO STUB: `Present` e `UpdateTurnSpeed` estão só descritos (corpo no `/code-mod`); `TRLImmersiveCombatMedicinePlugin.ConcussionCfg`
    /// é um helper estático a CRIAR (lê os ConfigEntry da seção 14 em campos simples: PhotosPerSecond, ResolutionDivisor, ExtraRateOnFastTurn…).</summary>
    internal sealed class ConcussionGhostView
    {
        private const int MaxCopies = 3;                 // anel = MaxCopies + 1 fotos
        private const int SortingOrder = -100;           // abaixo do HUD (TODO confirmar a ordem dos Canvas do HUD em jogo)
        private const float RefW = 1920f, RefH = 1080f;  // só referência do CanvasScaler; tamanho/posição usam o rect REAL do Canvas (PA-01-05)
        private CameraEvent _event;                      // PA-01-04: lido de 'Capture Point' no Begin
        internal bool IsActive => _ring != null;         // PA-01-01
        internal bool CaptureFrameNow => _attached;      // PA-01-07: este quadro executa o buffer de captura

        private struct Photo { public RenderTexture Rt; public float Time; public Quaternion Rot; public bool Valid; }
        private Photo[] _ring;
        private RawImage[] _imgs;
        private GameObject _root;
        private CommandBuffer _cb;
        private Camera _cam;
        private int _writeIdx, _w, _h, _divisor;
        private float _nextAt, _prevAngleTime; private Quaternion _prevRot; private float _fastFactor;
        private bool _attached; private float _attachedAt;

        internal int AllocatedCount { get { int n = 0; if (_ring != null) foreach (var p in _ring) if (p.Rt != null) n++; return n; } }

        internal void Begin()
        {
            if (IsActive) return;                                                       // PA-01-01: Begin idempotente
            _cam = CameraClass.Instance != null ? CameraClass.Instance.Camera : null;   // ref: CameraClass.cs:197,322
            if (_cam == null) return;
            _event = TRLImmersiveCombatMedicinePlugin.ConfigConcussionCapturePoint.Value == ECapturePoint.BeforeImageEffects
                ? CameraEvent.BeforeImageEffects : CameraEvent.AfterImageEffects;       // PA-01-04 (padrão After)
            EnsureRoot();
            Allocate();
            _nextAt = 0f; _fastFactor = 0f; _prevRot = _cam.transform.rotation;
            _root.SetActive(true);
        }

        internal void Tick(float now, float env)
        {
            if (_ring == null || _cam == null) return;
            if (_attached) Detach(now);                                                 // buffer rodou no quadro anterior
            var cfg = TRLImmersiveCombatMedicinePlugin.ConcussionCfg;                    // atalhos para os ConfigEntry
            float fps = Mathf.Clamp(cfg.PhotosPerSecond, 2f, 30f);
            UpdateTurnSpeed(now);
            if (cfg.ExtraRateOnFastTurn) fps = Mathf.Lerp(fps, 30f, _fastFactor);
            float T = 1f / fps;
            if (now >= _nextAt) { Capture(now); _nextAt = now + T; }
            Present(now, env, T);
        }

        // ref (fonte externa): Unity manual — CommandBuffer/CameraEvent.BeforeImageEffects; TODO confirmar no protótipo (foto preta/ordem)
        private void Capture(float now)
        {
            var sw = Stopwatch.StartNew();
            if (_divisor != cfgDivisor() || _w != Screen.width / cfgDivisor()) { Release(); Allocate(); }   // resolução/divisor mudou
            var slot = _writeIdx; _writeIdx = (_writeIdx + 1) % _ring.Length;
            _cb.Clear();
            _cb.Blit(BuiltinRenderTextureType.CurrentActive, _ring[slot].Rt);          // PA-01-04: fonte do exemplo oficial; CameraTarget = alternativa
            _cam.AddCommandBuffer(_event, _cb);
            _attached = true; _attachedAt = now;
            _ring[slot].Time = now; _ring[slot].Rot = _cam.transform.rotation; _ring[slot].Valid = true;
            sw.Stop();
            ConcussionPrototype.NoteCapture(sw.Elapsed.TotalMilliseconds);             // só CPU de agendar (o custo de GPU sai do FPS/quadro-max)
        }
        private void Detach(float now)
        {
            _cam.RemoveCommandBuffer(_event, _cb); _attached = false;
            ConcussionPrototype.NoteCaptureFrame(Time.unscaledDeltaTime * 1000.0);     // PA-01-07: dt visto agora = duração do quadro que executou o buffer
        }

        // alpha = Aα·fadeIn(idade/T)·fadeOut((K·T−idade)/T); offset = âncora no mundo + dança por cópia
        private void Present(float now, float env, float T) { /* ... loop sobre _ring/_imgs: alpha, anchoredPosition, rotation(z), uvRect flip ... */ }

        private void UpdateTurnSpeed(float now) { /* Quaternion.Angle(_prevRot, cur)/dt → _fastFactor suavizado 0..1 */ }
        private static int cfgDivisor() => Mathf.Clamp(TRLImmersiveCombatMedicinePlugin.ConcussionCfg.ResolutionDivisor, 2, 16);

        private void EnsureRoot()
        {
            if (_root != null) return;
            _root = new GameObject("ICM_ConcussionGhost");                              // padrão BandAidUI.cs:316-327
            Object.DontDestroyOnLoad(_root);
            var canvas = _root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = SortingOrder;
            var scaler = _root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(RefW, RefH);
            _imgs = new RawImage[MaxCopies + 1];
            for (int i = 0; i < _imgs.Length; i++)
            {
                var go = new GameObject("Ghost" + i, typeof(RawImage));
                go.transform.SetParent(_root.transform, false);
                var img = go.GetComponent<RawImage>();
                img.raycastTarget = false;                                              // não intercepta cliques (sem GraphicRaycaster)
                var rt = img.rectTransform; rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;   // PA-01-05: estica ao Canvas (sem 1920x1080 fixo)
                _imgs[i] = img;
            }
            _root.SetActive(false);
            _cb = new CommandBuffer { name = "ICM_ConcussionCapture" };
        }

        private void Allocate()
        {
            _divisor = cfgDivisor(); _w = Mathf.Max(32, Screen.width / _divisor); _h = Mathf.Max(18, Screen.height / _divisor);
            _ring = new Photo[MaxCopies + 1];
            for (int i = 0; i < _ring.Length; i++)
            {
                var fmt = _event == CameraEvent.BeforeImageEffects ? RenderTextureFormat.DefaultHDR : RenderTextureFormat.Default;   // PA-01-04
                var rt = new RenderTexture(_w, _h, 0, fmt) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, name = "ICM_GhostRT" + i };
                rt.Create();
                _ring[i].Rt = rt;
            }
            _writeIdx = 0; _w = Screen.width / _divisor;
        }

        private void Release()
        {
            if (_ring == null) return;
            for (int i = 0; i < _ring.Length; i++) if (_ring[i].Rt != null) { _ring[i].Rt.Release(); Object.Destroy(_ring[i].Rt); _ring[i].Rt = null; }
            _ring = null;
        }

        internal void End()
        {
            if (_attached && _cam != null && _cb != null) { try { _cam.RemoveCommandBuffer(_event, _cb); } catch { } }
            _attached = false;
            if (_root != null) _root.SetActive(false);
            Release();
        }
    }
}
```

```csharp
// modded-V5/TRLImmersiveCombatMedicinePlugin.cs — declarações + binds (seção 14) e Tick no topo do Update
public static ConfigEntry<bool> ConfigConcussionTestKeyEnabled;
public static ConfigEntry<KeyboardShortcut> ConfigConcussionTestKey;
public static ConfigEntry<float> ConfigConcussionDuration, ConfigConcussionIntensity, ConfigConcussionRampIn, ConfigConcussionRampOut, ConfigConcussionAdsMultiplier;
public static ConfigEntry<bool> ConfigConcussionGhostEnabled, ConfigConcussionSwayEnabled;
public static ConfigEntry<float> ConfigConcussionSwayPitch, ConfigConcussionSwayYaw, ConfigConcussionSwayRoll;
// (demais: fotos/s, divisor, cópias, alpha, world anchored, fade no giro, taxa extra no giro, flip vertical [IsAdvanced])

ConfigConcussionTestKeyEnabled = Config.Bind("14. Concussão (Protótipo)", "Test Key Enabled", true,
    "Liga a tecla de teste da concussão própria do ICM. Desligado = a tecla não faz nada.");
ConfigConcussionTestKey = Config.Bind("14. Concussão (Protótipo)", "Test Key", new KeyboardShortcut(KeyCode.KeypadPeriod),
    "Tecla que liga/desliga o efeito de concussão de teste (padrão: ponto do teclado numérico).");
ConfigConcussionIntensity = Config.Bind("14. Concussão (Protótipo)", "Intensity", 0.5f,
    new ConfigDescription("Intensidade geral do efeito. 0 = nenhuma alteração visível.", new AcceptableValueRange<float>(0f, 1f)));
// ... (mesmo padrão para as demais; flip vertical com ConfigurationManagerAttributes { IsAdvanced = true } — Plugin.cs:145)

private void Update()
{
    ConcussionPrototype.Tick(Time.time);      // item 029 — ANTES de qualquer early-return (ref: Plugin.cs:597-615)
    // ... corpo existente ...
}
```

```csharp
// modded-V5/Patches/Trauma/TraumaState.cs — ResetAll(): após TraumaBotDaze.ResetAll();
ConcussionPrototype.ResetAll();   // item 029 — encerra efeito, libera RenderTextures, desanexa o buffer (início E fim de raid)
```

## 6. Fluxo de dados

```
TECLA (Keypad .) ─▶ Plugin.Update ─▶ ConcussionPrototype.Tick (topo, antes dos early-returns)
   ├─ guardas: MainPlayer vivo · !IsFainted · !FikaPlayer.Downed · foco fora de campo de texto
   ├─ Off→Running (ou Running→Ending) · envelope = rampa(in/out) · fim por duração
   │
   ├─▶ BALANÇO
   │     Input ─▶ MoveInputTranslator.TranslateAxes (Class1728.cs:41) ─▶ Player.Look (Player.cs:25877)
   │        └─ SetHeadRotation(HeadRotation)  [limpo; TarkovIRL pode alterar]  (Player.cs:25950-25951)
   │        └─ ConcussionLookPatch.Postfix (Priority.Last): _headRotationVec += sway(Time.time)   (PWA.cs:488)
   │             └─ câmera: base × Euler(CameraRotation + _headRotationVec) × offset (PWA.cs:1893/1962/2087)
   │     (Player.HeadRotation → rede FIKA: INTACTO; arma/direção real: INTACTAS)
   │
   └─▶ VISÃO DUPLA (a cada T = 1/fps, em tempo real)
         Capture: CommandBuffer{Blit(CameraTarget → RT pequena)} anexado em BeforeImageEffects no quadro N
         Tick(N+1): desanexa · registra {RT, tempo, rotação da câmera}
         Present (todo quadro): alpha = Aα·fadeIn·fadeOut · pos = âncora(Δyaw/Δpitch/Δroll) + dança · RawImage no Canvas overlay (sortingOrder < HUD)

FIM: duração → Ending (rampa de saída) → End(): desanexa buffer · Release() das RTs · esconde Canvas · LOG resumo
     desmaio/queda/morte/ResetAll → End(immediate): remove o balanço do quadro corrente
```

## 7. Riscos e dependências

- **TarkovIRL (informativo — NÃO está instalado no jogo do usuário, confirmado em 2026-11-11).** Ele patcheia `Look` (Postfix) e `SetHeadRotation` (Prefix que retorna `false` e atribui `Player.HeadRotation`). Por não estar aplicado, não há teste com ele neste protótipo; `Priority.Last` e a escrita direta do campo ficam como proteção barata, sem custo.
- **TRL-ActionPOV (mod do próprio usuário, hoje fora do jogo; pode voltar).** Tem o **mesmo desenho** do TarkovIRL: Prefix em `SetHeadRotation` que soma pitch/yaw/**roll** (`CurrentHeadRoll`, tranco de tiro, offsets F12), atribui `Player.HeadRotation`, escreve `_headRotationVec` e retorna `false` ([ActionPOVPatches.cs:43-98](../../../TRL-ActionPOV/Patches/ActionPOVPatches.cs#L43), [EFTBindings.cs:20,43](../../../TRL-ActionPOV/Core/EFTBindings.cs#L20)). Compatibilidade **por construção**: nosso balanço é aditivo, roda depois do `Look` e não passa pelo Prefix dele, então os dois somam sem se anular; o que fica para estudar é a **soma dos rolls/amplitudes** (efeito acumulado) e a leitura de `Player.HeadRotation` contaminada por ele. Registrado no backlog do TRL-ActionPOV para estudo futuro (fora do escopo deste protótipo). O uso do eixo Z (roll) em `_headRotationVec` por esse mod é, de quebra, evidência de que o roll da câmera por esse campo funciona em jogo.
- **Captura por `CommandBuffer` (principal incerteza).** `CameraTarget` em `BeforeImageEffects` pode devolver foto preta, de cabeça para baixo (`Ghost Flip Vertical` é a ferramenta de teste) ou já com/sem parte do pós-processamento. **Plano B:** componente `OnRenderImage` na câmera, ligado por **um quadro** por captura, no padrão do `DeathFade`/`FastBlur` (`SSAAPropagator` por reflection — o tipo não está no dump; **TODO confirmar** em qual assembly mora). **Plano C:** `CameraEvent.AfterImageEffects`.
- **HUD.** O Canvas tem `sortingOrder` negativo para ficar sob o HUD; **TODO confirmar** a ordem dos Canvas do HUD do EFT. Se as cópias aparecerem sobre o HUD, a limitação é aceitável (decisão do usuário) e deve ser registrada.
- **`Look` congelado.** Se o jogo parar de chamar `Look` (entrada ignorada), o vetor da cabeça fica com o último balanço somado até a próxima chamada; `End(immediate)` desfaz o balanço do quadro corrente, mas não um residual antigo. **TODO confirmar** com inventário/menu abertos.
- **Escada (Climbable Ladders).** O mod só preenche `axes[4/5]` ([PlayerLadderController.cs:134-153](../../../Climbable%20Ladders/modded/ladders.bep/PlayerLadderController.cs#L134)); o `Look` segue o mesmo caminho e o balanço soma por cima.
- **Inclinar (Q/E) e mods de postura:** o roll do balanço soma-se ao `CameraRotation` do jogo (que já carrega o tilt, `PWA.cs:1903`). Sem teto próprio além da amplitude configurada (máx. 20°).
- **MegaMod FSR3** (`Fsr3UpscalerImageEffect`) é um image effect na câmera; a captura por `CommandBuffer` não entra na cadeia `source/destination`, então não deve conflitar — **TODO confirmar** com ele ativo.
- **Desempenho.** Fora do efeito: custo zero (tecla desligada: retorno antes de qualquer trabalho; tecla ligada: só a janela de FPS de 2 s). Dentro: 1 `Blit` pequeno a cada T + 3–4 `RawImage` por quadro. A GPU **não** é medível pela CPU; o número que decide é o **FPS durante × antes** no resumo do log.
- **SSAA / resolução:** as RTs seguem `Screen.width/height ÷ divisor` e são recriadas se a resolução ou o divisor mudarem; foto em resolução de render diferente é redimensionada pelo `Blit`.
- **Pausa:** o tempo do efeito usa `Time.time` (escalado); com `timeScale = 0` ele para e retoma sem salto. O inventário **não** pausa o jogo no EFT, então o efeito segue.
- **Memória (AP-01):** RTs alocadas só durante o efeito e liberadas em `End`/`ResetAll`; o Canvas e o `CommandBuffer` são criados uma vez e reutilizados (sem alocação por raid). `AllocatedCount` entra no `TraumaPurge`.
- **Sem pacote de rede:** nada é enviado; `Player.HeadRotation` (que o FIKA transmite) não é tocado.
- **`UnityEngine.IMGUIModule`:** necessário para `GUIUtility.keyboardControl`; a DLL está em `References/` mas não está declarada no `.csproj` — adicionar a referência.

## 8. Checklist de implementação

- [x] Referenciar `UnityEngine.IMGUIModule` no `.csproj`; bump de versão (minor).
- [x] Plugin: 21 `ConfigEntry` da seção 14 (faixas, tooltips pt-BR; flip vertical como avançado) e `ConcussionCfg` (acesso agrupado aos valores).
- [x] Criar `ConcussionPrototype.cs` (estado, tecla, envelope, `SwayAt`, guardas, `End/Fail/ResetAll`, resumo de log).
- [x] Criar `ConcussionLookPatch.cs` (Postfix `Priority.Last`, escreve `_headRotationVec`).
- [x] Criar `ConcussionGhostView.cs` (anel de RTs, `CommandBuffer`, Canvas/RawImages, `Present`, `UpdateTurnSpeed`, `End`).
- [x] `Plugin.Update`: `ConcussionPrototype.Tick(Time.time)` como primeira linha.
- [x] `TraumaState.ResetAll` → `ConcussionPrototype.ResetAll()`; `TraumaPurge` conta `ResidualCount`.
- [x] `dotnet build -c Release` (0 erros/0 avisos) em `builds/V5-x.y.z`; `PROPRIEDADES.md` seção 14.
- [ ] Teste 1 (liga/desliga): tecla liga em ≤ 0,2 s; segunda pressão sai em ≤ 1 s; N toques rápidos; fora de raid inerte; NumLock ligado e desligado; F12 aberto (com e sem foco em campo de texto).
- [ ] Teste 2 (visão): cópias visíveis, sem corte seco entre fotos (2, 10 e 30 fotos/s); `Flip Vertical` se invertido; giro de 180° em ≤ 0,5 s (cópia some); ordem em relação ao HUD.
- [ ] Teste 3 (câmera): log informa pitch/yaw/roll por segundo; arma parada na gravação (±2 %); registrar para onde saem os tiros; ADS com ponto vermelho e luneta; escada; Q/E; com e sem TarkovIRL.
- [ ] Teste 4 (desempenho): 30 s com × sem efeito, 3 medições, mesmo mapa; ler o resumo do log (FPS durante × antes, ms de captura, quadro máximo na captura).
- [ ] Teste 5 (estado): desmaio/queda/morte com o efeito ativo; sair de raid com o efeito ligado ×3 (imagens alocadas = 0 no log); host e client; segundo jogador não vê balanço.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | ✅ | `ConcussionPrototype.ResetAll()` chamado por `TraumaState.ResetAll()` (início de raid `Plugin.cs:560`; fim/troca de mundo `BandAidController.cs:1345`); `End` desanexa o buffer, libera as RTs e esconde o Canvas; Canvas e `CommandBuffer` são criados uma vez (sem alocação por raid); `AllocatedCount` auditado no `TraumaPurge`. |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | `ConcussionLookPatch`: `IsYourPlayer`; `Tick` usa `GameWorld.MainPlayer`; efeito 100 % local, sem pacote. |
| 3 | Alvos ofuscados/virtuais por assinatura; TODOS os overrides auditados — AP-03 | ✅ | §2: `Player.Look` virtual, **sem** override da assinatura `(float,float,bool)` (só `GClass279.Look()` sem args); `SetHeadRotation` não patcheado; `Class1728` citado só com o conceito `MoveInputTranslator` (AP-09). Confirmação por `il-index overrides` listada como TODO. |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | Escrita direta em `_headRotationVec` é **deliberada** e mapeada: `Look` o reaplica limpo a cada chamada (não acumula, `Player.cs:25950-25951`); evitamos `SetHeadRotation` para não passar pelo Prefix do TarkovIRL nem sujar `Player.HeadRotation` (rede, `ObservedPlayer.cs:994`). `End(immediate)` desfaz o que o quadro somou. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | `ResetAll` em início e fim; morte/desmaio/queda → `End(immediate)` no próximo `Tick`; alt-F4: N/A (processo termina). |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade — AP-05 | ✅ | §3: estado neutro, momento de leitura (ao vivo × entrada/saída × próxima captura), faixas e padrões. |
| 7 | Re-invocação de método patcheado tem reentry-guard — AP-07 | ✅ | O Postfix de `Look` não chama `Look` nem `SetHeadRotation`; `Tick` é chamado uma vez por `Update`; `Capture`/`Detach` alternam por `_attached`. |
| 8 | Flags/caches de intercept validados contra o contexto atual — AP-08 | ✅ | `Tick` revalida `MainPlayer`, vida, `IsFainted` e `Downed` a cada quadro; `_cam` revalidado em `Begin`/`Tick` (câmera nula = `End`); `SwayAt` é função pura do tempo. |
| 9 | Todo patch-point reconfirmado no `.cs` do dump; "não existe" conferido no `types-index.json` — AP-09 | ✅ | Linhas lidas: `Player.cs:25877-25952`, `ProceduralWeaponAnimation.cs:488/1859-1866/1893/1962/2087/1903`, `Class1728.cs:39-41`, `MovementContext.cs:554-562`, `DeathFade.cs:115-143`, `FastBlur.cs:117-128`, `CameraClass.cs:197/322`, `FikaPlayer.cs:91/633-645`, `ObservedPlayer.cs:994`, `Patch_Look.cs`/`Patch_SetHeadRotation.cs`. `SSAAPropagator` **não** está no dump (não usado neste caminho). Pendentes (TODO): foto preta/ordem do `CommandBuffer`, ordem de Canvas do HUD, `Look` sem entrada. |
| 10 | Skill EFT usada como lever confirmada não-inerte — AP-10 | N/A | O efeito não usa skill do EFT. |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Nenhum pacote novo; `Player.HeadRotation` (que o FIKA sincroniza, só 2 eixos) não é alterado. |

## 10. Resoluções da Review 01 (normativas — valem sobre os stubs da §5 onde diferirem)

Todas as decisões continuam **provisórias, para teste**. Os stubs da §5 já foram atualizados no lugar (PA-01-01, -02, -04, -05, -07, -08, -09, -10); o que segue complementa o que não cabe em stub.

- **PA-01-01 (visão dupla ao vivo).** O `Tick` só compara dois bools (`_ghostWanted` × `Ghost.IsActive`); `_ghostWanted` é um espelho de `Ghost Vision Enabled` atualizado pelo evento `SettingChanged`, **inscrito uma vez** em `ConcussionPrototype.Init()`. Ligar/desligar de verdade (alocar/liberar RTs, anexar/remover o buffer) só ocorre quando o valor muda. `Plugin.Awake` chama `ConcussionPrototype.Init()` **depois** de criar os `ConfigEntry` da seção 14.
- **PA-01-02 (toque na saída).** Durante `Ending` o toque religa de onde está (`_inFrom`); a paridade dos toques passa a valer em qualquer ritmo (Teste 1 inclui três toques seguidos).
- **PA-01-03 (fórmulas de `Present`/`UpdateTurnSpeed`).** Todas com **TODO calibrar em jogo** (o primeiro ajuste esperado é o sinal de yaw/pitch):
  ```
  vFov = cam.fieldOfView;  hFov = 2·atan(tan(vFov/2·deg2rad)·cam.aspect)·rad2deg
  d    = Quaternion.Inverse(photo.Rot) * cam.transform.rotation  → (yaw, pitch, roll) Euler normalizado em [-180,180]
  canvasRect = ((RectTransform)_root.transform).rect     // PA-01-05: dimensões REAIS do Canvas
  offsetX = -yaw/hFov · canvasRect.width ;  offsetY = +pitch/vFov · canvasRect.height ;  rotZ = roll
  visível se |yaw| < hFov/2·1,1 e |pitch| < vFov/2·1,1 ; senão alpha=0 e RawImage.enabled=false (sem overdraw)
  alpha_i = Aα · env · intensidade · fadeIn(a/T) · fadeOut((K·T − a)/T) · (1 − fastFactor·fadeOnFastTurn)   (a = idade da foto; K = cópias ao vivo, ≤ 3)
  dança_i = ( sin(2π·f_i·t+φ_i)·0,5·amp , sin(2π·g_i·t+ψ_i)·0,5·amp ) com f_i,g_i ≤ 1,3 Hz  (limite de conforto)
  ω = Quaternion.Angle(prevRot, cur)/dt ;  fastTarget = clamp01((ω − 90)/(360 − 90)) ;  fastFactor = lerp(fastFactor, fastTarget, 1 − exp(−dt/0,15))
  Begin: foreach img → img.texture = ring[i].Rt ; img.uvRect = flip ? (0,1,1,−1) : (0,0,1,1)   // RTs são recriadas: reatribuir sempre
  ```
  Se `Ghost World Anchored` está desligado: `offsetX/Y = 0` e `rotZ = 0` (cópias presas à tela). `Ghost Extra Rate On Fast Turn`: `fps = lerp(fps, 30, fastFactor)`.
- **PA-01-04 (captura).** Fonte do `Blit` = `BuiltinRenderTextureType.CurrentActive` (exemplo oficial do Unity `[fonte externa]`); `CameraTarget` é a alternativa. Ponto de captura = opção avançada `Capture Point` (padrão `AfterImageEffects`; enum `ECapturePoint { BeforeImageEffects, AfterImageEffects }` a declarar no plugin). Formato da RT: `DefaultHDR` para `Before…`, `Default` para `After…`. Teste 2 compara a cor da cópia com a imagem real; se a foto sair preta nos dois pontos, aciona-se o plano B da §7.
- **PA-01-05 (geometria).** `RawImage` esticada ao Canvas (âncoras 0–1); posição em `anchoredPosition` com o `rect` real do Canvas; sem `RefW/RefH` fixos no cálculo. Teste 2 confere 16:9 e uma proporção diferente.
- **PA-01-06 (HUD).** A garantia "abaixo do HUD" **não** é dada pelo `sortingOrder`: ele só ordena entre Canvas `ScreenSpaceOverlay`; se o HUD for `ScreenSpaceCamera`/`WorldSpace` as cópias ficam por cima (o jogo usa os três modos — [CameraViewporter.cs:37-55](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI/CameraViewporter.cs#L37)). Limitação já aceita pelo usuário. Diagnóstico: **no primeiro `Begin` da raid** logar (`LogInfo`) cada Canvas ativo com `renderMode` e `sortingOrder` (`Object.FindObjectsOfType<Canvas>()`, custo único, só no protótipo).
- **PA-01-07 (medição).** O log de resumo traz: `cpu-agendar(ms)` (só agendar o buffer), `quadro-max-na-captura` (o `unscaledDeltaTime` visto no `Detach`, isto é, a duração do quadro que executou o buffer), `quadro-max-outros` (maior quadro sem captura durante o efeito), `fps-durante`, `fps-antes` (`n/d` se a janela de 2 s ainda não fechou — o teste espera 2 s depois de entrar na raid) e `imagens-alocadas`. O custo de GPU é lido por `fps-durante × fps-antes` e `quadro-max-na-captura × quadro-max-outros`. O Teste 4 exige os três números.
- **PA-01-08 (chave mestra).** `Tick` respeita `ConfigMasterEnabled` (desliga = encerra o efeito e a tecla fica inerte).
- **PA-01-09 (robustez).** O `FieldRef` é resolvido uma vez em `ConcussionPrototype.Init()` com `try/catch`; indisponível ⇒ só a camada de balanço fica desligada (um `LogWarning`) e o `Look` nunca falha por causa dele.
- **PA-01-10 (AP-05).** `_rampIn` capturada em `Start`/religar e `_rampOut` em `BeginOut`; mudar a rampa durante o efeito vale no **próximo** ciclo (a §3 já dizia "na entrada/saída").
- **Checklist (§8) — acréscimos.** (a) `ConcussionPrototype.Init()` no `Awake`; (b) `ECapturePoint` + entrada `Capture Point` (21 entradas na seção 14); (c) Teste 1: três toques seguidos; (d) Teste 2: desligar e religar a visão dupla durante o efeito (imagens alocadas → 0 → N), cor da cópia × imagem real, 16:9 × outra proporção, log dos Canvas; (e) Teste 4: os três números de medição.

## Histórico

| Data | Evento |
|---|---|
| 2026-11-11 | Spec técnica criada via `/create-technical-spec` |
| 2026-11-11 | Review 01 resolvida (10 pontos aceitos pelo usuário; variante de evento + variável no PA-01-01) — spec atualizada |
| 2026-11-11 | Build concluído via `/code-mod` (v1.17.0, `builds/V5-1.17.0`) — testes 1–5 pendentes de jogo |
