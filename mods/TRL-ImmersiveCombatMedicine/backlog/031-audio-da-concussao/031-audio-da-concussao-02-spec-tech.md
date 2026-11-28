# 031 — Áudio da concussão · Spec Técnica

**Mod:** TRL-ImmersiveCombatMedicine
**Spec funcional:** [031-audio-da-concussao-01-spec.md](031-audio-da-concussao-01-spec.md)
**Ordem de implementação:** 033 → 034 → 032 → 031. **Depende de:** [033 spec técnica rev. 2](../033-gatilhos-automaticos-concussao/033-gatilhos-automaticos-concussao-02-spec-tech.md) (`HearingLevel`, `RingLevel`, `PresentingAudio`, supressão do zunido nativo) e [034 spec técnica](../034-esforco-agravante-subconcussao/034-esforco-agravante-subconcussao-02-spec-tech.md) (o agravante entra em `HearingLevel`; `PlayerGate`)
**Contrato com o SFT:** [TRL-SpeakFromTarkov 019](../../../TRL-SpeakFromTarkov/backlog/019-voz-concussao-desmaio/019-voz-concussao-desmaio-01-spec.md)
**Criado:** 2026-11-11

> Fonte primária de verdade: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/) e o código do próprio mod (`modded-V5`, v1.18.2). **Protótipo:** valores provisórios; **entrega conjunta** com 032, 033 e 034 (um único build).

## 0. Evidência que sustenta as decisões

| Fato | Evidência |
|---|---|
| O zunido nativo é uma **corrotina do `BetterAudio`**: toma uma fonte do grupo Speech, reroteia para `MasterMixerGroup`, `spatialBlend = 0`, `loop = true` com o clip de zunido, e anima 4 parâmetros do mixer (`GunsMixerVolume`, `MainMixerVolume` e os envios `Tinnitus1`/`Tinnitus2`) por curvas de `EFTHardSettings` (`TinnitusLowpas`, `MainChannelLevel`, `TinnitusSound`); ao fim restaura `GunsVolume = CurrentHeadphonesTemplate.DryVolume`, `MainVolume = 0` e os envios a −80. Duração mínima 15 s | [BetterAudio.cs:1281-1335](../../../../references/eft-decompiled/Assembly-CSharp/BetterAudio.cs#L1281); [EFTHardSettings.cs:128-134](../../../../references/eft-decompiled/Assembly-CSharp/EFTHardSettings.cs#L128) |
| O clip do zunido é o campo **privado** `Player._tinnitus` (`= _playerSounds.TinnitusSound`) | [Player.cs:24194, 27261, 29013-29020](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L24194) |
| O **mixer do jogo expõe um grupo "World"** (volume, corte de agudos e reverb) **separado** dos grupos de voz (`ClientPlayer/ClientPlayerSpeech`, `ObservedPlayer/ObservedPlayerSpeech`, `Voip`): `WorldVolume`, `WorldLowpassFreq`, `WorldReverbLevel`, `GunsVolume`, `MainVolume`, `Tinnitus1/2` | [GClass1174.cs](../../../../references/eft-decompiled/Assembly-CSharp/GClass1174.cs) (rótulo 4.1 `AudioMixerDataContainer`: **não pinar**); [BetterAudio.cs:990-1010, 616](../../../../references/eft-decompiled/Assembly-CSharp/BetterAudio.cs#L990) |
| **O jogo já tem um "debuff de audição" sobre esse grupo** (usado pelo efeito de infecção): `SetHearingDebuff(percent, fadeTime)` escreve `WorldVolume`/`WorldLowpassFreq`/`WorldReverbLevel` no mixer e `ResetWorldMixerValues()` devolve `0 dB`, reverb `−10000` e `sampleRate/2` | [EffectsController.cs:1098-1125](../../../../references/eft-decompiled/Assembly-CSharp/EffectsController.cs#L1098); [BetterAudio.cs:914-922](../../../../references/eft-decompiled/Assembly-CSharp/BetterAudio.cs#L914) |
| `AudioListener.volume` é **global do Unity** (afeta toda fonte, inclusive a voz do SFT); o ICM já o usa para o abaixamento do **desmaio** (`Lerp(1; 0,05; EffectIntensity)`) e o reseta no início da raid | `TRLImmersiveCombatMedicinePlugin.cs:664, 706, 773`; `BandAidController.cs:1344-1346`; `TraumaPurge.cs:57,104` |
| O SFT toca cada voz numa fonte com `bypassListenerEffects = true` e saída em `ObservedPlayerSpeechMixer`: **filtros no ouvinte não a alteram** e o grupo de voz **não está** sob o grupo "World"; já o `AudioListener.volume` **a alteraria** | spec do SFT 019 (§Comportamento atual); `RemoteSpeaker.cs` do SFT (linhas 125, 140) |
| Supressão do zunido nativo e `AudioLayerAvailable`/`PresentingAudio` já especificados no 033; `HearingLevel` (abafamento/distorção/volume; headset só em fonte acústica; inclui o agravante do 034) e `RingLevel` (zunido; ignora `NoRing`) saem do medidor | 033 spec técnica §1.1, §1.4, §5 |
| Headset: `Equipment.GetSlot(EquipmentSlot.Earpiece).ContainedItem is HeadphonesItemClass` (lido no `Tick` do medidor) | [Player.cs:29012](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L29012) |

## 1. Estratégia

**Reusar o mixer do jogo para o que ele já sabe fazer e acrescentar só o que falta.** O abafamento e o volume do mundo vão pelos parâmetros do **grupo "World"** do mixer (e a queda do "Guns", como o zunido nativo faz), que **não** atingem as vozes; a distorção e o eco são filtros temporários no **ouvinte**; o zunido é uma **fonte própria** que toca o clip do jogo em laço. Tudo é dirigido por `ConcussionAudio.Tick` a partir de `HearingLevel`/`RingLevel` do medidor (033).

1. **Camadas e mapeamento** (todas com o `Tick` por quadro, `Time.deltaTime`, e suavização de ~0,15 s para não haver estalo):
   - **Zunido** — `AudioSource` próprio (um `GameObject` criado sob demanda): clip = `Player._tinnitus` (lido por reflexão uma vez por jogador local; sem clip ⇒ camada indisponível e o vanilla segue), `loop = true`, `spatialBlend = 0`, `bypassListenerEffects = true` (não leva a distorção/eco), saída em `BetterAudio.MasterMixerGroup` (**respeita os controles de volume do jogo**), volume = `RingLevel × RingVolume`.
   - **Abafamento** — `WorldLowpassFreq`: `f = lerp-log(sampleRate/2 → MuffleMinHz, HearingLevel × MuffleIntensity)` (padrão `MuffleMinHz = 800`).
   - **Volume do mundo** — `WorldVolume` e `GunsVolume` (dB): `20·log10(1 − WorldReduction × HearingLevel)`; com a redução padrão 0,35 o fator mínimo é **0,65** (critério). `GunsVolume` soma o mesmo delta sobre o valor-base lido no início.
   - **Distorção** — `AudioDistortionFilter.distortionLevel = 0,6 × HearingLevel × DistortionIntensity`.
   - **Eco curto** — `AudioEchoFilter { delay = EchoDelayMs (80), decayRatio = 0,4, wetMix = 0,5 × HearingLevel × EchoIntensity, dryMix = 1 }`.
2. **Cauda só do zunido (PA do 033).** O medidor mantém, para cada fonte adotada, uma entrada de **cauda do zunido** `{Peak, Start, Duration × RingTail, acústica/NoRing}` numa lista própria (`_ring`), com o mesmo patamar-constante + dissipação dos últimos `min(5 s, dur/2)`; `RingLevel` é calculado dela e **sobrevive** à fonte (a fonte termina com o visual; a cauda, 1,5× depois).
3. **Volume geral com dono único (decisão de projeto, abaixo).** `ConcussionAudio` passa a ser o **único escritor** do volume: `AudioListener.volume` carrega **só** o fator do **desmaio** (como hoje) e a concussão age pelos parâmetros do mixer. O volume final é o **produto** (`faint × concussão`) por construção física e o log informa os dois fatores e o produto.
4. **Ciclo de vida sem custo fora do efeito.** A suavização (τ ≈ 0,15 s) roda **sempre**, inclusive na descida a zero (PA-01-03): componentes, fonte e filtros só são destruídos depois que ambos os níveis suavizados ficam ≤ 0,005 por 0,3 s; no desmaio o alvo cai a zero e as camadas somem em < 0,5 s sem corte. Os parâmetros do mixer são escritos de forma **relativa** (`base + delta`), com **detecção de escritor externo** (troca de headset, tween do jogo ⇒ re-baseline; PA-01-02), e ao fim voltam ao **base mais recente** (nunca a valores fixos). `ResetAll` (início de raid) desfaz tudo; o `SetFaintFactor` **não** destrói nada.
5. **Supressão do zunido nativo.** O `SuppressNativeTinnitus` (033) passa a contar as tentativas suprimidas (`ConcussionAudio.SuppressedCount`, log por efeito); a opção `Suppress Native Tinnitus` (avançada, padrão ligada) entra em `PresentingAudio`. **Logs (PA-01-04):** `[ConcussaoAudio]` por segundo, `inicio` (fatores a 50%/100% em ms, ouvinte e filtros) e `resumo` (duração, fim do visual e do zunido, fator mínimo do mundo, suprimidos, `fps-antes`/`fps-durante`); "efeito de áudio" = do primeiro quadro com nível > 0,02 até o `Teardown`; `ConcussionPrototype.WindowFps` (novo, somente leitura) reaproveita a medida de fps do 030.
6. **Contrato com o SFT.** Classe **pública e estável** `IcmAudioContract` (em `TRLImmersiveCombatMedicine.Contract`): `Version = 1`, `HearingLevel` (0–1, já com dissipação, headset e agravante) e `IsFaintedOrDowned`; atualizada 1× por `Tick`; zero com o áudio desligado. O SFT lê por **dependência suave com referência direta isolada** (GUID `com.trl.immersivecombatmedicine`, como o ICM já faz com FIKA e BigBrain) — **sem reflexão por quadro**; reflexão com delegate criado uma vez é só a alternativa; sem o ICM o código de leitura nunca é executado; o ICM **não** depende do SFT.

**Decisão de projeto (delegada pelo usuário, registrada):** a **redução do volume do mundo da concussão não usa `AudioListener.volume`**, apesar de a spec funcional falar em "volume geral". Esse volume é global do Unity e reduziria também a **voz do SFT**, contrariando o critério "os filtros e o volume do mundo do ICM não alteram a voz". Pelo mixer do jogo o grupo de voz fica intacto. O "dono único" continua valendo: um só código escreve `AudioListener.volume` (desmaio) **e** os parâmetros do mixer (concussão).

*Descartado:* (a) `AudioListener.volume` para a concussão (atinge a voz do SFT); (b) reaproveitar `StartTinnitusEffect` (duração mínima de 15 s, curvas próprias, ignora headset por design e brigaria com o dono único); (c) clipes novos (spec funcional: nenhum arquivo de som novo); (d) filtros de áudio **sempre** presentes (custo fora do efeito).

## 2. Pontos de patch

| Alvo | Tipo | Motivo |
|---|---|---|
| [`BetterAudio.StartTinnitusEffect`](../../../../references/eft-decompiled/Assembly-CSharp/BetterAudio.cs#L1281) (033: `SuppressNativeTinnitus`) | **Prefix** (já existe) | Conta as tentativas suprimidas; só suprime com `PresentingAudio` |
| `TRLImmersiveCombatMedicinePlugin.Update` (faint) e resets | **Modificação** | `AudioListener.volume` passa pelo dono único (`ConcussionAudio.SetFaintFactor`/`ResetAll`) |
| `ConcussionShockMeter` (033) | **Modificação** | Lista `_ring` com a cauda; `RingLevel` dela; publica `HearingLevel` ao contrato |

Nenhum patch novo de Harmony: o áudio é dirigido pelo `Tick`. **AP-03:** o único alvo patcheado (`StartTinnitusEffect`) é público não virtual e já auditado no 033. **AP-02:** tudo é do jogador local (o `Tick` só roda para `me` ativo; áudio é local por natureza, sem pacote).

## 3. Novas propriedades F12 (BepInEx)

Seção **`15. Concussão (Áudio)`** — 11 `ConfigEntry` (9 da spec funcional + 2 avançadas); **provisórios**; lidas por **cache** (`ConfigFile.SettingChanged` filtrado por seção).

| Nome (EN) | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| `Audio Enabled` | bool | `true` | — | — | Liga o áudio da concussão. Desligado = o efeito fica só visual. |
| `Ring Volume` | float | `0.6` | 0–1 | — | Volume do zunido. 0 = sem zunido. |
| `Muffle Intensity` | float | `0.6` | 0–1 | — | Intensidade do abafamento (ouvido tampado). 0 = sem abafamento. |
| `Distortion Intensity` | float | `0.35` | 0–1 | — | Intensidade da distorção do som do mundo. 0 = sem distorção. |
| `Echo Intensity` | float | `0.3` | 0–1 | — | Intensidade do eco curto. 0 = sem eco. |
| `World Volume Reduction` | float | `0.35` | 0–0.7 | — | Quanto o volume do mundo cai com choque máximo. 0 = inalterado. |
| `Ring Tail Multiplier` | float | `1.5` | 1–3 | — | A duração total do zunido é a do efeito visual × este valor. 1 = acaba junto. |
| `Headset Reduction` | float | `0.4` | 0–0.8 | — | Quanto um headset reduz o som do efeito em fontes acústicas (explosão, mina, luz e som). Nunca anula. |
| `Suppress Native Tinnitus` | bool | `true` | — | **sim** | Suprime o zunido nativo do jogo enquanto o do ICM está no ar. Desligado = os dois podem tocar. |
| `Muffle Min Frequency Hz` | float | `800` | 300–4000 | **sim** | Frequência de corte com abafamento máximo. |
| `Echo Delay Ms` | float | `80` | 30–120 | **sim** | Atraso do eco curto (milissegundos). |

**Nota entre specs:** `HeadsetReduction` passa a viver em `ConcussionAudioCfg` (esta seção); o medidor do 033 (`ConcussionTriggerCfg.HeadsetReduction`) deve **ler** `ConcussionAudioCfg.HeadsetReduction`. **Semântica (AP-05):** neutro = vanilla (`Audio Enabled=false` ⇒ `AudioLayerAvailable = false` ⇒ o jogo toca o zunido nativo como hoje, sem camada do ICM). Caches lidos como campos estáticos; nada por quadro além deles.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded-V5/Patches/Trauma/ConcussionAudio.cs` | CRIAR | Dono único do áudio: camadas, mixer (World/Guns), filtros do ouvinte, fonte do zunido, fator do desmaio, contrato, logs, `ResetAll` |
| `modded-V5/Patches/Trauma/ConcussionAudioCfg.cs` | CRIAR | Cache dos 11 `ConfigEntry` da seção 15 (`Init(ConfigFile)`) |
| `modded-V5/Contract/IcmAudioContract.cs` | CRIAR | Classe pública estática para o SFT (versão, nível de ouvido ferido, desmaiado/caído) |
| `modded-V5/Patches/Trauma/ConcussionShockMeter.cs` (033) | MODIFICAR | `_ring` (cauda do zunido), `RingLevel` da lista, `HeadsetReduction` de `ConcussionAudioCfg` |
| `modded-V5/Patches/Trauma/ConcussionAdoptPatches.cs` (033) | MODIFICAR | `SuppressNativeTinnitus` conta tentativas (`SuppressedCount`) |
| `modded-V5/Patches/Trauma/ConcussionPresentation.cs` (033) | MODIFICAR | `AudioLayerAvailable` vem do `ConcussionAudio`; `Audio` inclui `Suppress Native Tinnitus` |
| `modded-V5/TRLImmersiveCombatMedicinePlugin.cs` | MODIFICAR | 11 `ConfigEntry`; faint → `ConcussionAudio.SetFaintFactor`; resets → `ConcussionAudio.ResetAll`; `ConcussionAudio.Tick` entre `ConcussionMove.Tick` e `ConcussionPrototype.Tick`; versão |
| `modded-V5/Patches/Trauma/TraumaState.cs` / `TraumaPurge.cs` | MODIFICAR | `ResetAll` → `ConcussionAudio.ResetAll()`; auditoria conta filtros/fonte/overrides de mixer ativos |
| `PROPRIEDADES.md` | MODIFICAR | Seção 15 |
| `mods/TRL-SpeakFromTarkov/backlog/019-…` | ATUALIZAR | Nome e local do contrato (`IcmAudioContract`, `Version`) |

## 5. Stubs de código

```csharp
// modded-V5/Contract/IcmAudioContract.cs — API ESTÁVEL para outros mods (SFT). Não renomear nem mudar assinatura (Version sobe se mudar).
namespace TRLImmersiveCombatMedicine.Contract
{
    public static class IcmAudioContract
    {
        public const int Version = 1;
        /// <summary>Nível de "ouvido ferido" 0..1 (já com dissipação, headset e agravante). 0 com o áudio desligado.</summary>
        public static float HearingLevel { get; internal set; }
        /// <summary>Jogador local desmaiado (ICM) ou caído (FIKA).</summary>
        public static bool IsFaintedOrDowned { get; internal set; }
    }
}
```

```csharp
// modded-V5/Patches/Trauma/ConcussionAudio.cs (núcleo) — rev. 2 (review 01)
using System; using System.Collections.Generic; using System.Reflection; using EFT; using HarmonyLib; using UnityEngine; using UnityEngine.Audio;
using TRLImmersiveCombatMedicine.Contract;

namespace TRLImmersiveCombatMedicine.Trauma
{
    internal static class ConcussionAudio
    {
        internal static int SuppressedCount;                                           // 033: tentativas do zunido nativo suprimidas no efeito
        private static AudioSource _ring; private static GameObject _ringGo;           // fonte do zunido (própria)
        private static AudioDistortionFilter _dist; private static AudioEchoFilter _echo; private static AudioListener _listener;
        private static AudioClip _clip; private static FieldInfo _tinnitusField;
        private static float _faint = 1f, _curHear, _curRing, _idleSince = -1f, _lastLog, _startAt = -1f, _minWorld = 1f;
        private static string _pWorldVol = "WorldVolume", _pWorldLow = "WorldLowpassFreq", _pGunsVol = "GunsVolume";   // fallback literal; ResolveParamNames() lê de AudioMixerData (PA-01-06)

        // PA-01-02: escrita RELATIVA com detecção de escritor externo (headset, tween do jogo)
        private sealed class Param { public string Name; public float Base, LastWritten; public bool Owned, Broken; }
        private static readonly Param _world = new Param(), _low = new Param(), _guns = new Param();

        // ---- dono único do volume do DESMAIO (AudioListener.volume): só este código escreve (PA-01-01: NÃO destrói nada) ----
        internal static void SetFaintFactor(float f) { _faint = Mathf.Clamp01(f); if (!Mathf.Approximately(AudioListener.volume, _faint)) AudioListener.volume = _faint; }

        internal static void Tick(float now, Player me)
        {
            // PA-01-06: depende só do áudio e do mestre (a tecla de teste funciona com os gatilhos desligados); o Triggers Enabled só manda na SUPRESSÃO (033)
            bool on = ConcussionAudioCfg.Enabled && TRLImmersiveCombatMedicinePlugin.ConfigMasterEnabled.Value && me != null && PlayerGate.IsActive(me);
            float tHear = 0f, tRing = 0f;
            if (on) { EnsureClip(me); tHear = ConcussionShockMeter.HearingLevel; tRing = ConcussionShockMeter.RingLevel; }
            ConcussionPresentation.AudioLayerAvailable = ConcussionAudioCfg.Enabled && _clip != null && Singleton<BetterAudio>.Instantiated;   // 033: PresentingAudio
            IcmAudioContract.HearingLevel = on ? tHear : 0f;                           // contrato SFT (1x por quadro, thread principal)
            IcmAudioContract.IsFaintedOrDowned = me != null && !PlayerGate.IsActive(me);

            // PA-01-03: SUAVIZAÇÃO SEMPRE (inclusive a descida a zero) — τ ≈ 0,15 s ⇒ 50% em ~0,1 s; sem congelar nem cortar de uma vez
            float k = 1f - Mathf.Exp(-Time.deltaTime / 0.15f);
            _curHear += (tHear - _curHear) * k; _curRing += (tRing - _curRing) * k;
            bool active = _curHear > 0.005f || _curRing > 0.005f;
            if (!active)
            {
                if (HasResources()) { if (_idleSince < 0f) _idleSince = now; if (now - _idleSince >= 0.3f) Teardown("ocioso"); }
                return;
            }
            _idleSince = -1f;
            if (_startAt < 0f) OnEffectStart(now);                                     // 'inicio' (log único) — PA-01-04
            ApplyRing(_curRing);                                                       // volume do zunido (contínuo, 1 reprodução por vez)
            ApplyMixer(_curHear);                                                      // World: lowpass + volume; Guns: volume (relativo, com re-baseline)
            ApplyListenerFilters(_curHear);                                            // distorção + eco (no ouvinte HABILITADO)
            if (now - _lastLog >= 1f) LogSecond(now);                                  // por camada, faint × concussão = produto, suprimidos, publicado
        }

        // delta (dB) aplicado SOBRE o valor que o jogo tem agora: detecta escrita externa e re-baseia (PA-01-02)
        private static void Drive(AudioMixer mx, Param p, float delta, Func<float, float> combine)
        {
            if (p.Broken) return;
            if (!mx.GetFloat(p.Name, out float cur)) { p.Broken = true; TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"[ConcussaoAudio] parâmetro '{p.Name}' não exposto; camada desligada"); return; }
            if (!p.Owned || Mathf.Abs(cur - p.LastWritten) > 0.01f) { p.Base = cur; p.Owned = true; }     // alguém escreveu (headset, tween): novo base
            float v = combine(p.Base) + delta; p.LastWritten = v; mx.SetFloat(p.Name, v);
        }

        private static void ApplyMixer(float hear)
        {
            var ba = Singleton<BetterAudio>.Instance; AudioMixer mx = ba != null && ba.WorldMixer != null ? ba.WorldMixer.audioMixer : null;   // mesmo mixer que EffectsController.cs:1111 usa
            if (mx == null) return;                                                    // sem mixer/áudio: sem erro, o visual segue
            float vol = Mathf.Max(0.01f, 1f - ConcussionAudioCfg.WorldReduction * hear);                // fator linear (mínimo 0,65 no padrão)
            float db = 20f * Mathf.Log10(vol); _minWorld = Mathf.Min(_minWorld, vol);
            float nyq = AudioSettings.outputSampleRate * 0.5f;
            float t = Mathf.Clamp01(hear * ConcussionAudioCfg.Muffle);
            float freq = Mathf.Exp(Mathf.Lerp(Mathf.Log(nyq), Mathf.Log(ConcussionAudioCfg.MuffleMinHz), t));     // log-lerp
            Drive(mx, _world, db, b => b); Drive(mx, _guns, db, b => b);
            Drive(mx, _low, 0f, b => Mathf.Min(b, freq));                              // nunca ACIMA do corte que o jogo já aplica
        }

        // Teardown(why): restaura o BASE MAIS RECENTE de cada parâmetro que possuímos (nunca valores fixos; ResetWorldMixerValues() do jogo só se o base não pôde ser lido),
        //   destrói _ringGo e os filtros, emite o 'resumo' (PA-01-04) e zera _startAt/_minWorld
        // OnEffectStart(now): _startAt = now; ResolveParamNames(); log 'inicio' (fatores a 50%/100% em ms, ouvinte=<nome>, filtros=<ok>) e, ao fim, 'resumo'
        // ResolveParamNames(): lê WorldMixerVolume/WorldMixerLowpassFreq/GunsMixerVolume de BetterAudio.AudioMixerData por reflexão (nome do campo); fallback = literais
        // FindListener(): FindObjectsOfType<AudioListener>() → o habilitado e ativo; re-resolvido a cada efeito (PA-01-05)
        // ApplyRing: cria _ringGo/_ring sob demanda (clip, loop, spatialBlend 0, bypassListenerEffects, outputAudioMixerGroup = BetterAudio.MasterMixerGroup), volume = ring × RingVolume
        // ApplyListenerFilters: AddComponent<AudioDistortionFilter/AudioEchoFilter> (distortionLevel = 0,6×hear×Distortion; echo: delay=EchoDelayMs, decay 0,4, wet = 0,5×hear×Echo)
        // EnsureClip: _tinnitusField = AccessTools.Field(typeof(Player), "_tinnitus"); _clip = (AudioClip)_tinnitusField.GetValue(me)   // ref: Player.cs:24194
        internal static void ResetAll() { Teardown("reset"); _faint = 1f; AudioListener.volume = 1f; SuppressedCount = 0; _clip = null; _curHear = _curRing = 0f; IcmAudioContract.HearingLevel = 0f; IcmAudioContract.IsFaintedOrDowned = false; }
        private static bool HasResources() => _ringGo != null || _dist != null || _echo != null || _world.Owned || _guns.Owned || _low.Owned;
        private static void Teardown(string why) { /* ver comentário acima */ }
        private static void OnEffectStart(float now) { _startAt = now; }
        private static void LogSecond(float now) { _lastLog = now; /* [ConcussaoAudio] zunido=… abafamento=… distorcao=… eco=… mundo=… faint=… produto=… suprimidos=… publicado=… */ }
        private static void ApplyRing(float ring) { } private static void ApplyListenerFilters(float hear) { } private static void EnsureClip(Player me) { }
    }
}
```

```csharp
// modded-V5/Patches/Trauma/ConcussionShockMeter.cs (033) — cauda do zunido (acréscimos do 031)
private struct RingSrc { public float Peak, Start, Duration; public bool Acoustic; }              // Duration = Duration_da_fonte × RingTail
private static readonly List<RingSrc> _ring = new List<RingSrc>(8);
// Adopt(): depois de OnNewSource e do extend
bool acoustic = kind == EShockKind.Acoustic;                                                       // PA-01-06 (b): variável local do Adopt
if (kind != EShockKind.Relapse)                                                                   // Relapse = NoRing (034)
    _ring.Add(new RingSrc { Peak = peak, Start = Time.time, Duration = dur * ConcussionAudioCfg.RingTail, Acoustic = acoustic });
// Tick(): RingLevel vem de _ring (sobrevive à fonte), mesma forma do fade final
float r = 1f;
for (int i = _ring.Count - 1; i >= 0; i--)
{
    var q = _ring[i]; float t = now - q.Start;
    if (t >= q.Duration) { _ring.RemoveAt(i); continue; }
    float F = Mathf.Min(5f, q.Duration * 0.5f);
    float env = t <= q.Duration - F ? 1f : 1f - Mathf.SmoothStep(0f, 1f, (t - (q.Duration - F)) / F);
    r *= 1f - q.Peak * env * mask * (q.Acoustic ? 1f - cut : 1f);                                 // cut = headset (ConcussionAudioCfg.HeadsetReduction), só acústica
}
RingLevel = Mathf.Min(cap, 1f - r);
// OnFaintStarted()/ResetAll(): _ring.Clear() (o desmaio encerra também o zunido da concussão)
// o Tick NÃO sai cedo enquanto _ring.Count > 0 (a cauda continua depois que as fontes acabam)
```

```csharp
// Plugin.cs — o desmaio passa pelo dono único (linhas ~664, ~706, ~773) — PA-01-01
// ~664 (início de raid):                    AudioListener.volume = 1f;  →  ConcussionAudio.ResetAll();                  // única chamada de ResetAll no Plugin
// ~706 (desmaio desligado; roda TODO quadro): AudioListener.volume = 1f; →  ConcussionAudio.SetFaintFactor(1f);          // idempotente; NÃO destrói fonte/filtros/mixer
// ~773 (desmaio ativo):  AudioListener.volume = Mathf.Lerp(1f, 0.05f, TraumaState.EffectIntensity);
//                         →  ConcussionAudio.SetFaintFactor(Mathf.Lerp(1f, 0.05f, TraumaState.EffectIntensity));          // só o fator do DESMAIO vai ao volume global
```

## 6. Fluxo de dados

```
MEDIDOR (033/034): fontes ─▶ HearingLevel (abafamento/distorção/volume; headset só acústica; + agravo 034)
                          └▶ _ring (cauda ×1,5, sobrevive à fonte) ─▶ RingLevel (zunido; ignora Relapse)
                              │      Plugin.Update: Meter ▶ Effort ▶ Move ▶ Audio ▶ Prototype
                              ▼
ConcussionAudio.Tick (suavização 0,15 s; só com nível > 0,02; destrói após 1 s ocioso)
  ├─ ZUNIDO   : AudioSource própria (clip = Player._tinnitus, loop, bypassListenerEffects, MasterMixerGroup) volume = RingLevel × RingVolume
  ├─ ABAFAR   : mixer World ─ WorldLowpassFreq = log-lerp(Nyquist → 800 Hz; HearingLevel × Muffle)        ┐ não atingem
  ├─ MUNDO    : mixer World ─ WorldVolume  += 20·log10(1 − 0,35 × HearingLevel);  Guns ─ GunsVolume += idem ┘ as vozes (grupos separados)
  ├─ DISTORÇÃO/ECO : AudioDistortionFilter + AudioEchoFilter no AudioListener (a voz do SFT e o zunido têm bypassListenerEffects)
  ├─ DESMAIO  : AudioListener.volume = faint (único escritor) ──▶ volume final = faint × (World/Guns do mixer) = produto
  └─ CONTRATO : IcmAudioContract.HearingLevel / IsFaintedOrDowned (o SFT lê por referência direta isolada)

SUPRESSÃO: Player.OnHealthEffectAdded ─▶ method_88 ─▶ BetterAudio.StartTinnitusEffect ─ Prefix(PresentingAudio ∧ Suppress Native) ─▶ PULADO (SuppressedCount++)
FIM: nível ≤ 0,02 por 1 s ─▶ Teardown: mixer volta ao valor-base (World: ResetWorldMixerValues), fonte e filtros destruídos
DESMAIO/CAÍDO/MORTE/FIM DE RAID: meter limpa fontes e _ring ─▶ Tick ocioso ─▶ Teardown; ResetAll: AudioListener.volume = 1
```

## 7. Riscos e dependências

- **Topologia do mixer (TODO confirmar em jogo).** Não há como ler no código quais fontes caem sob "World" e quais sob "Guns"/"Main"; o vanilla abaixa `GunsVolume` **e** `MainVolume` no zunido e o debuff de infecção só mexe no "World". Esta spec abaixa **World e Guns**. O teste 1 confere ouvindo passos, tiros e ambiente; se algo ficar sem filtro, entra `MainVolume`/`Tinnitus1/2` (os envios de zunido do mixer, que o próprio jogo usa) como fallback. O log do início do efeito registra os valores-base lidos.
- **Brigas com o jogo sobre os mesmos parâmetros.** O efeito de infecção usa `DOSetFloat` nos mesmos parâmetros do "World" (`audioMixer.DOKill()`); o fade de cena do `BetterAudio` usa `MainVolume`. Escrevemos só durante o efeito e restauramos o valor-base lido no início (nunca valores fixos); se um tween de outro efeito estiver ativo, o último a escrever vence — risco baixo (infecção é rara no PvE comum), registrado no teste de corner case "outros mods de áudio".
- **Filtros no ouvinte e voz.** `AudioDistortionFilter`/`AudioEchoFilter` no `AudioListener` afetam fontes **sem** `bypassListenerEffects`; a voz do SFT e o zunido têm bypass. A voz do **VOIP do FIKA** (quando o SFT não está) passa pelos filtros — aceitável (SFT 019 não cobre o FIKA). **TODO confirmar** em jogo que a voz do SFT fica limpa com o tratamento do SFT desligado (critério do contrato). **Distorção/eco (PA-01-05):** o ouvinte é o **habilitado** (`FindObjectsOfType<AudioListener>`), re-resolvido por efeito; se o teste 1 não ouvir a distorção/eco nas fontes do jogo (filtro de ouvinte sobre fontes de mixer **não verificado**), o fallback aprovado é deixar essas duas camadas em 0 por padrão com aviso único, mantendo mixer + zunido.
- **Clip do zunido.** `Player._tinnitus` é campo privado do `Player`; por reflexão com cache. Se não resolver, `AudioLayerAvailable = false` ⇒ `PresentingAudio` falso ⇒ o zunido vanilla toca e o ICM **não** apresenta áudio (sem duplicata nem silêncio).
- **Volume do mundo × spec funcional.** A decisão de usar o mixer (e não `AudioListener.volume`) está registrada na §1 e na spec funcional (§Comportamento desejado, "Volume geral com dono único"). O critério "o volume mínimo não fica abaixo de 65%" é medido pelo log do fator do mundo.
- **Pausa/menu.** Nada roda em corrotina; o `Tick` usa `Time.deltaTime` (parado com a pausa) e restaura no `Teardown`; menu/hideout: `ResetAll` no início da raid e `Teardown` por ociosidade.
- **FIKA/SFT.** Áudio é local; nenhum pacote. O contrato é lido pelo SFT na thread principal por acesso estático direto; mudar a assinatura exige subir `Version`.
- **Desempenho.** Sem componentes ativos fora do efeito; dentro dele: 3 `SetFloat` do mixer por quadro **só quando o valor muda > ε**, 2 filtros leves e 1 `AudioSource` em laço. Medir `fps-durante` × `fps-antes` no resumo do log.

## 8. Checklist de implementação

- [x] `ConcussionAudioCfg.cs` (cache por `SettingChanged`) + 11 `ConfigEntry` da seção 15 + `PROPRIEDADES.md`; `ConcussionShockMeter` lê `HeadsetReduction` daqui.
- [x] `IcmAudioContract.cs` (público, `Version = 1`) e atualizar o item 019 do SFT com o nome e o local.
- [x] `ConcussionShockMeter`: lista `_ring` (cauda), `RingLevel` dela, `Tick` sem saída antecipada com `_ring.Count > 0`, `_ring.Clear()` em `OnFaintStarted`/`ResetAll`.
- [x] `ConcussionAudio.cs`: camadas (zunido, mixer World/Guns, distorção, eco), suavização **sempre ligada** (liberação), escrita relativa com re-baseline, `Teardown` ocioso (0,3 s), `SetFaintFactor`, contrato, logs `inicio`/por segundo/`resumo`, `ResetAll`; `ConcussionPrototype.WindowFps`.
- [x] `Plugin.cs`: faint → `SetFaintFactor`; desmaio desligado (~706) → `SetFaintFactor(1f)`; **só** o início de raid (~664) chama `ResetAll`; `Tick` entre `Move` e `Prototype`; `TraumaState.ResetAll`/`TraumaPurge` (auditoria: filtros, fonte, override de mixer).
- [x] `ConcussionAdoptPatches`: `SuppressedCount`; `ConcussionPresentation.AudioLayerAvailable` do `ConcussionAudio`; opção `Suppress Native Tinnitus` em `PresentingAudio`.
- [x] `dotnet build -c Release` com **0 erros e 0 avisos** (pasta temporária; build conjunto das 4 partes). O `/compile-mod` (versão e `builds/`) fica por conta do usuário/próximo passo.
- [ ] Teste 1 (camadas): tecla de teste (**com os gatilhos desligados também**); zunido + abafamento em ≤ 0,3 s, distorção/eco e cada camada some com a opção em 0; **distorção/eco audíveis nas fontes do jogo** (senão fallback da §7); **topologia** (passos, tiros, ambiente, voz de aliado) e valores-base no log.
- [ ] Teste 2 (cauda e fim): visual 10 s ⇒ zunido 15 s, demais camadas acabam com o visual; dissipação sem estalo; uma reprodução ativa do zunido por vez.
- [ ] Teste 3 (volume): fator mínimo do mundo ≥ 0,65; volume do jogo no mínimo sem erro; controles de volume do jogo escalam o zunido.
- [ ] Teste 4 (headset): explosão com headset = 60% (nunca zero); tiro na cabeça/queda sem redução; **trocar de headset durante o efeito** sem salto e o `GunsVolume` final igual ao do novo headset.
- [ ] Teste 5 (dono único): desmaio + concussão ⇒ o log mostra os dois fatores e o produto; ao fim volta a 100% exato; **com o 'Sistema de Desmaio' desligado a concussão continua com áudio**; nada preso após morte/extração (3 raids).
- [ ] Teste 6 (supressão e contrato): zunido nativo não toca (contador no log); com a supressão desligada vale o vanilla; SFT lê o nível e a voz do aliado fica limpa.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | ✅ | `ConcussionAudio.ResetAll` (início e fim de raid, via `TraumaState.ResetAll` e os resets do Plugin): restaura mixer, destrói fonte e filtros, `AudioListener.volume = 1`; `Teardown` idempotente; `TraumaPurge` audita; `_ring` limpa no medidor. |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | Não há patch novo; o `Tick` só roda para o jogador local ativo; áudio é local e nenhum pacote é enviado. |
| 3 | Alvos ofuscados/virtuais por assinatura; TODOS os overrides auditados — AP-03 | ✅ | Único alvo: `StartTinnitusEffect` (público, não virtual, auditado no 033); os parâmetros do mixer vêm de `AudioMixerData` por **nome de campo** com fallback literal (sem pinar `GClass1174`); clip por reflexão em campo nomeado `_tinnitus`. |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | `AudioMixer.SetFloat/GetFloat` (mesma superfície que `SetHearingDebuff` e o zunido nativo usam), escrita relativa com re-baseline; `ResetWorldMixerValues()` do jogo só como último recurso; fonte e filtros próprios do ICM; efeito colateral (tweens do jogo nos mesmos parâmetros) documentado na §7. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | `ResetAll` + `Teardown` + auditoria; morte → `PlayerGate` falso ⇒ ocioso ⇒ `Teardown`; alt-F4: N/A. |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade — AP-05 | ✅ | §3 (11 entradas; neutro = vanilla; nota do `HeadsetReduction`). |
| 7 | Re-invocação de método patcheado tem reentry-guard — AP-07 | ✅ | O prefix de `StartTinnitusEffect` só decide e conta; o áudio não chama método patcheado; `Teardown` idempotente. |
| 8 | Flags/caches de intercept validados contra o contexto atual — AP-08 | ✅ | `AudioLayerAvailable` recalculado a cada `Tick` (opção, clip, `BetterAudio`); valores-base do mixer lidos no início de **cada** efeito. |
| 9 | Todo patch-point reconfirmado no `.cs` do dump; "não existe" conferido no `types-index.json` — AP-09 | ✅ | Linhas lidas: `BetterAudio.cs:495-543,616,914-922,990-1010,1281-1335`, `GClass1174.cs`, `EffectsController.cs:1098-1125`, `EFTHardSettings.cs:128-134`, `Player.cs:24194,27261,29012-29020`; mod: `Plugin.cs:664,706,773`, `BandAidController.cs:1344-1346`, `TraumaPurge.cs:57,104`. Aliases só como rótulo (`GClass1174`). Pendentes (TODO): topologia do mixer e voz limpa do SFT, a conferir em jogo. |
| 10 | Skill EFT usada como lever confirmada não-inerte — AP-10 | N/A | Não usa skill do EFT como lever. |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Nenhum pacote: o áudio é local; o contrato com o SFT é uma classe estática lida por acesso direto, não rede. |

## Histórico

| Data | Evento |
|---|---|
| 2026-11-11 | Spec técnica criada via `/create-technical-spec` |
| 2026-11-11 | Revisão técnica 01 aplicada (6 pontos): `SetFaintFactor` separado de `ResetAll` (desmaio desligado não destrói o áudio), escrita relativa no mixer com re-baseline (headset), liberação suave antes do `Teardown`, logs `inicio`/`resumo` e fps, ouvinte habilitado + fallback de distorção/eco, ajustes entre specs (`HeadsetReduction`, `acoustic`, tecla de teste com gatilhos desligados) |
| 2026-11-11 | Contrato lido pelo SFT por referência direta isolada (dependência suave), não por reflexão por quadro |
