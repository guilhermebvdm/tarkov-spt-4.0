---
title: "041 — Spec Técnica: Distorção Agressiva + Bitcrusher Anti-DAF no Self-Voice Reverb"
date: 2026-12-09
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 041 — wasapi-self-voice-reverb-baixa-latencia — Spec Técnica (Tentativa 3: Anti-DAF Distortion + Bitcrusher)

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Versão alvo:** `1.18.9` (bump patch a partir de `1.18.8`)
- **Spec funcional:** [041-wasapi-self-voice-reverb-baixa-latencia-01-spec.md](./041-wasapi-self-voice-reverb-baixa-latencia-01-spec.md)

---

## 1. Estado Atual Provado (`✅`)

1. **Caminho principal (WASAPI Shared Mode ~20 ms):**
   - `WasapiSelfReverbEngine.cs:450-487` — loop em thread dedicada `SFT-WASAPI-SelfReverb`:
     - `x = allowIn ? _captureTemp[i] : 0f;` (`:450`)
     - HPF ~120 Hz (`:453-455`)
     - Noise Gate com envelope rápido + hold de 200 ms (`:458-474`)
     - `float gated = hpf * _gateGain;` (`:477`)
     - LPF 1 polo (`_inLpf += inLpfAlpha * (gated - _inLpf);`, `:478`)
     - `_convolver.ProcessSample(_inLpf, out float convL, out float convR);` (`:479`)
     - Ganho wet + hard clamp `±0.95f` (`:482-486`).
2. **Caminho fallback Unity (`WetOnlyReverb == true`):**
   - `VoipController.cs:99-105` instancia `selfReverbSpeaker` com `WetOnlyReverb = true`.
   - `RemoteSpeaker.cs:1035-1044` (em `OnAudioFilterRead`, audio thread):
     - `_wetLpf += _wetLpfAlpha * (outSample - _wetLpf);` (`:1038`)
     - `_wetConvolver.ProcessSample(_wetLpf, out float convL, out float convR);` (`:1039`)
     - `convMono = (convL + convR) * 0.5f * _reverbSmoothedWet * 1.15f;` (`:1040`).
3. **Configurações F12 e sincronização:**
   - `VOIPPlugin.cs:71-73` e `:394-398` declaram `EnableWasapiSelfReverb` e `SelfVoiceReverbLowPassHz` (default `1600f`, range `200f–4000f`).
   - `VoipController.cs:805, 812-813` chama `wasapiSelfReverb.UpdateParameters(...)` a partir da main thread.
   - `RemoteSpeaker.cs:725-732` atualiza `_wetLpfAlpha` na main thread quando `WetOnlyReverb == true`.
4. **Isolamento de rede:**
   - `WasapiSelfReverbEngine` captura direto do WASAPI e renderiza direto no WASAPI — 0% passa por `VoipProcessor`/`SftNetwork` (`WasapiSelfReverbEngine.cs:15, 271-304`).
   - `selfReverbSpeaker` é alimentado por `processor.OnProcessedPcmReady` localmente (`VoipController.cs:133-141`) apenas quando WASAPI não está ativo.

---

## 2. Arquitetura da Solução DSP (`SelfVoiceDafMasker`)

Para eliminar o efeito DAF (atraso auditivo / repetição perceptível de palavras) mantendo **peso acústico e reverberação realista do bunker**, o sinal de entrada (já filtrado pelo HPF ~120 Hz e pelo Noise Gate) passa por uma cadeia destrutiva de inteligibilidade **antes** do `BunkerConvolutionReverb`:

```
gated (pós-HPF 120Hz + Noise Gate)
  │
  ├─► [1] Distorção Agressiva (Overdrive + Wavefolding Assimétrico)
  │        Esmaga envoltória silábica e preenche espectro com harmônicos
  │
  ├─► [2] Bitcrusher (Sample-and-Hold Decimation + Bit-Depth Quantization)
  │        Aliasing + degraus de quantização destroem formantes (F1/F2/F3) e consoantes
  │
  ├─► [3] LPF 2 Polos em Cascata (12 dB/oct, usando SelfVoiceReverbLowPassHz)
  │        Remove o chiado digital agudo do aliasing, mantendo peso grave/médio-grave orgânico
  │
  └─► BunkerConvolutionReverb.ProcessSample(...) → Saída Estéreo 100% Wet-Only
```

### 2.1 Classe `Audio/SelfVoiceDafMasker.cs` (Zero-GC, Thread-Isolated)

Classe `sealed` dedicada, instanciada separadamente em `WasapiSelfReverbEngine` (usada só na thread WASAPI) e em `RemoteSpeaker` (criada apenas quando `WetOnlyReverb == true`, usada só em `OnAudioFilterRead`).

**Campos (primitivos apenas — 0 alocações em runtime):**
- `private int _decimCounter;`
- `private float _decimHeld;`
- `private float _lpf1;`
- `private float _lpf2;`
- `private float _dcPrevIn;`
- `private float _dcPrevOut;`

**Parâmetros por sample (lidos via `volatile float` no caller):**
- `distortion` ∈ `[0.0, 1.0]` (default F12: `0.75f`)
- `bitcrush` ∈ `[0.0, 1.0]` (default F12: `0.70f`)
- `lpfAlpha` ∈ `(0.0, 1.0]` (calculado fora do loop na main thread a partir de `SelfVoiceReverbLowPassHz`)

**Algoritmo exato em `ProcessSample(float input, float distortion, float bitcrush, float lpfAlpha)`:**

1. **Etapa 1 — Distorção Agressiva (quando `distortion > 0.001f`):**
   - `float drive = 1.0f + distortion * distortion * 22.0f + distortion * 4.0f;` (em `0.75` → `drive ≈ 16.4x`; em `1.0` → `27.0x`).
   - Assimetria controlada proporcional à amplitude (`bias = 0.12f * distortion * input` — **zero DC quando `input == 0f`**!).
   - Saturação suave + hard-fold agressivo:
     - `float driven = input * drive + bias;`
     - Saturação rápida `float sat = driven / (1.0f + Math.Abs(driven));` (assintótica em `±1.0`, zero `Math.Tanh` caro).
     - Wavefolding de 2º estágio para achatar picos e destruir transientes consonantais:
       `float folded = sat * (1.0f + 1.6f * distortion);`
       `if (folded > 0.85f) folded = 1.70f - folded; else if (folded < -0.85f) folded = -1.70f - folded;`
       Hard clamp de segurança em `[-1.0f, 1.0f]`.
   - Compensação de ganho (`makeup = 1.0f / (1.0f + distortion * 2.2f)`) para que o nível médio entrando no convolver permaneça consistente com a voz natural sem estourar o limiter de saída (`±0.95f`).

2. **Etapa 2 — Bitcrusher (quando `bitcrush > 0.001f`):**
   - **Sample-Rate Reduction (Sample-and-Hold):**
     - `int step = 1 + (int)(bitcrush * bitcrush * 15.0f + bitcrush * 2.0f);`
       - `bitcrush = 0.0` → `step = 1` (48 kHz, bypass)
       - `bitcrush = 0.70` → `step = 9` (~5.3 kHz efetivo — destrói formantes F2/F3 e fricativas)
       - `bitcrush = 1.0` → `step = 18` (~2.66 kHz efetivo — destruição extrema)
     - A cada `step` samples (`if (++_decimCounter >= step)`), atualiza `_decimHeld = s; _decimCounter = 0;`.
     - **Proteção anti-DC/click no silêncio:** se `Math.Abs(input) < 1e-6f`, decai `_decimHeld *= 0.90f` para nunca segurar um degrau DC constante quando o Noise Gate fecha.
   - **Bit-Depth Reduction (Quantização):**
     - `float levels = 24.0f - bitcrush * 20.5f;` (em `0.70` → `~9.6` níveis ≈ 3.2 bits; em `1.0` → `3.5` níveis ≈ 2 bits).
     - `s = (float)Math.Floor(_decimHeld * levels + 0.5f) / levels;`

3. **Etapa 3 — Remoção de DC + LPF 2 Polos em Cascata (12 dB/oct):**
   - DC blocker leve (`~30 Hz @ 48 kHz`, `R = 0.996f`):
     `float dc = s - _dcPrevIn + 0.996f * _dcPrevOut;`
     `_dcPrevIn = s; _dcPrevOut = dc;`
     (Previne acúmulo de componente DC gerado pela distorção assimétrica e quantização antes da FFT do convolver.)
   - Cascata de 2 filtros 1-pole LPF usando `lpfAlpha`:
     `_lpf1 += lpfAlpha * (dc - _lpf1);`
     `_lpf2 += lpfAlpha * (_lpf1 - _lpf2);`
     Denormal guard (`if (_lpf2 > -1e-15f && _lpf2 < 1e-15f) _lpf2 = 0f;`).
   - Retorna `_lpf2` para alimentar `BunkerConvolutionReverb.ProcessSample(...)`.

4. **Método `Reset()`:**
   - Zera `_decimCounter`, `_decimHeld`, `_lpf1`, `_lpf2`, `_dcPrevIn`, `_dcPrevOut`. Chamado quando o motor entra em bypass (`targetWet <= 0.0005f && _smoothedWet <= 0.0005f`), evitando qualquer resíduo ao entrar no próximo bunker.

---

## 3. Alterações por Arquivo

| Arquivo | Mudança |
|---|---|
| `modded-V4/Audio/SelfVoiceDafMasker.cs` *(novo)* | DSP zero-GC: overdrive assimétrico + wavefolder + sample-and-hold + quantização de bits + DC blocker + LPF 2 polos. |
| `modded-V4/Audio/WasapiSelfReverbEngine.cs` | Substituir `_inLpf` simples pelo `SelfVoiceDafMasker`; adicionar `volatile float _distortionAmount` e `_bitcrushAmount`; estender `UpdateParameters(...)`; chamar `_dafMasker.Reset()` no bypass. |
| `modded-V4/Audio/RemoteSpeaker.cs` | Instanciar `_wetDafMasker` quando `WetOnlyReverb == true`; sincronizar `_wetDistortion` e `_wetBitcrush` na main thread; aplicar `_wetDafMasker.ProcessSample(...)` antes de `_wetConvolver.ProcessSample(...)` no branch `WetOnlyReverb`; `Reset()` no bypass. |
| `modded-V4/Core/VoipController.cs` | Passar `SelfVoiceReverbDistortion.Value` e `SelfVoiceReverbBitcrusher.Value` em `wasapiSelfReverb.UpdateParameters(...)`. |
| `modded-V4/VOIPPlugin.cs` | Adicionar `SelfVoiceReverbDistortion` (`0.0–1.0`, default `0.75f`) e `SelfVoiceReverbBitcrusher` (`0.0–1.0`, default `0.70f`) na seção `"Network & 3D Audio"`; ajustar descrição de `SelfVoiceReverbLowPassHz` (default `850f`, range `200f–4000f`, mantendo exatamente a mesma chave para compatibilidade de `.cfg`); bump `[BepInPlugin(..., "1.18.9")]`. |
| `modded-V4/TRL-SpeakFromTarkov.csproj` | Bump `<Version>1.18.9</Version>`. |
| `modded-V4/Properties/AssemblyInfo.cs` | Sincronizar `AssemblyVersion` e `AssemblyFileVersion` para `"1.18.9.0"`. |

---

## 4. Conformidade (§9 / Best Practices)

- **Zero-GC na audio thread / thread WASAPI:** ✅ Todos os estados em `SelfVoiceDafMasker` são primitivos; nenhuma alocação, nenhum LINQ, nenhuma string no loop de samples.
- **Thread safety:** ✅ Parâmetros escritos na main thread via `volatile float` e lidos em variáveis locais no início do bloco de áudio (`WasapiSelfReverbEngine.cs` e `RemoteSpeaker.cs`).
- **Isolamento de rede / FIKA:** ✅ 0% enviado em rede; voz 3D de amigos e Canal 3 (R-12) intocados.
- **Lifecycle entre raids:** ✅ `WasapiSelfReverbEngine.Dispose()` permanece intacto no `VoipController.Cleanup()`; `_dafMasker.Reset()` limpa estado ao sair de áreas reverberantes.
- **Compatibility netstandard2.1:** ✅ Uso exclusivo de `Math.Abs`, `Math.Floor`, `Mathf.Clamp` (sem APIs `.NET 6+` como `MathF` se desnecessário).
- **Isolamento de build:** ✅ Compilar apenas em `mods/TRL-SpeakFromTarkov/modded-V4/` (`dotnet build -c Release`), nunca copiar para `D:/SPT`.
