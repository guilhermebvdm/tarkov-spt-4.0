---
title: "041 — As-Built: Distorção Agressiva + Bitcrusher Anti-DAF (v1.18.9)"
date: 2026-12-09
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 041 — wasapi-self-voice-reverb-baixa-latencia — As-Built (Tentativa 3 · `v1.18.9`)

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Versão compilada:** `1.21.0` (`0 erros / 0 avisos` via `dotnet build -c Release --no-restore`) — *atualizado com `Dynamic Reverb Tail Size` (`0.25–2.50`, 192 partições ~1.02 s com envelope exponencial por partição + compensação RMS) e `Dynamic Reverb Tone (Dark <-> Bright)` (`-1.0..+1.0`, Tilt EQ fase-linear na FFT + damping no Schroeder de amigos 3D/R-12)*
- **Artefato local:** `mods/TRL-SpeakFromTarkov/modded-V4/bin/Release/TRL-SpeakFromTarkov.dll` *(isolado — não copiado para `D:/SPT`)*

---

## 1. Arquivos Criados / Modificados

| Arquivo | Resumo |
|---|---|
| `modded-V4/Audio/SelfVoiceDafMasker.cs` *(novo)* | Cadeia DSP zero-GC pré-convolução: distorção assimétrica + wavefolding (`RT-01`), Bitcrusher (sample-and-hold decimation + quantização inteira rápida `RT-03` + soft-gate `RT-02`), DC blocker (`~30 Hz`) e LPF 2 polos em cascata (12 dB/oct). |
| `modded-V4/Audio/WasapiSelfReverbEngine.cs` | Integrou `_dafMasker` entre o Noise Gate e o `BunkerConvolutionReverb`; estendeu `UpdateParameters(...)` com `distortion` e `bitcrush`; unificou clamp do LPF para `200–4000 Hz` (`RT-04`); aplicou `ConfigureBlock(...)` fora do loop de samples e `_dafMasker.Reset()` no bypass. |
| `modded-V4/Audio/RemoteSpeaker.cs` | Paridade no caminho fallback `WetOnlyReverb == true`: instancia `_wetDafMasker`, sincroniza `_wetDistortion` e `_wetBitcrush` na main thread, unifica clamp `200–4000 Hz`, faz hoisting de `ConfigureBlock(...)` antes do loop de `OnAudioFilterRead`, e reseta no bypass. |
| `modded-V4/Core/VoipController.cs` | Passa `SelfVoiceReverbDistortion` e `SelfVoiceReverbBitcrusher` em `wasapiSelfReverb.UpdateParameters(...)`. |
| `modded-V4/VOIPPlugin.cs` | Adicionou `Self-Voice Anti-DAF Distortion` (`0.0–1.0`, default `0.75`) e `Self-Voice Anti-DAF Bitcrusher` (`0.0–1.0`, default `0.70`) em `"Network & 3D Audio"`; atualizou default (`850f`) e descrição de `Self-Voice Reverb Low-Pass (Hz)`; bump para `1.18.9`. |
| `modded-V4/TRL-SpeakFromTarkov.csproj` | Bump `<Version>1.18.9</Version>`. |
| `modded-V4/Properties/AssemblyInfo.cs` | Sincronizado `AssemblyVersion` e `AssemblyFileVersion` para `1.18.9.0`. |

---

## 2. Garantias Verificadas Estáticamente (`✅`)

- **Zero impacto em rede/amigos/rádio:** `SelfVoiceDafMasker` só é instanciado em `WasapiSelfReverbEngine` e no branch `WetOnlyReverb == true` de `RemoteSpeaker` (`RemoteSpeaker.cs:29-34, 1043-1052`).
- **Zero-GC na audio thread:** Nenhum `new`, LINQ ou alocação de string dentro de `SelfVoiceDafMasker.ConfigureBlock` / `ProcessSample` (`SelfVoiceDafMasker.cs:40-139`).
- **Validação pendente (`❓` — AP-06):** Teste auditivo in-game dentro de bunker/subsolo para confirmar eliminação prática do efeito DAF e calibrar os defaults (`Distortion = 0.75`, `Bitcrusher = 0.70`, `Low-Pass = 850 Hz`) ao gosto real.
