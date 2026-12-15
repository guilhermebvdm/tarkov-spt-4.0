---
title: "041 — Self-Voice Reverb Ultra-Baixa Latência via WASAPI Shared Mode"
date: 2026-12-09
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 041 — wasapi-self-voice-reverb-baixa-latencia — Spec Funcional

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Relacionado a:** [Item 040 — reverb-eco-dinamico-bunker-subsolo](../040-reverb-eco-dinamico-bunker-subsolo/)
- **Status:** 🟡 Em Teste (`v1.19.0` — Laboratório Modular Anti-DAF: 5 módulos independentes combináveis no F12)
- **Data:** 2026-12-09

---

## 1. Contexto (`✅` provado)

- No Item `040` (`v1.17.2`), o reverb dinâmico em bunkers/subsolos funciona com **0 ms de defasagem** na voz de outros jogadores e no rádio R-12 em 3D.
- Porém, na **própria voz do jogador (`selfReverbSpeaker`)**, mesmo alimentando PCM direto pós-RNNoise sem Opus e sem jitter buffer, existe um piso físico de **~100–135 ms** imposto pelo caminho `UnityEngine.Microphone` (driver Windows ~30–60 ms + `MicrophoneCapturer.cs:115` `captureFrameSize = 40 ms` + `Update()` poll + buffer de saída `AudioSource` ~21 ms), fazendo o retorno local soar como eco atrasado em relação à voz real da boca (`0 ms`).

---

## 2. Escopo

1. **Motor WASAPI isolado exclusivamente para o Self-Voice Reverb local (`WasapiSelfReverbEngine`):**
   - Implementar captura e reprodução em **WASAPI Shared Mode** (`AUDCLNT_SHAREMODE_SHARED`) via COM Interop nativo do Windows em C# puro (**zero DLL externa**).
   - **Nunca alterar** o fluxo principal do mod (`UnityEngine.Microphone` → RNNoise → Opus → Rede / Rádio / Bots).
   - Latência alvo ponta a ponta: **~20–30 ms** (captura ~10 ms + render ~10 ms).
   - Loop interno em thread dedicada: `WASAPI Capture → HPF + Noise Gate leve (threshold calibrado) → Reverb Schroeder Wet-Only → WASAPI Render`.
   - Lê os mesmos parâmetros de sala (`_reverbTargetWet`, `_reverbTargetDecay`, `_reverbTargetDamp`) atualizados em O(1) pelo `SpatialAudioSystem.Instance.ListenerCurrentRoom`, ficando em silêncio absoluto fora de ambientes reverberantes, mutado, no Menu ou no Canal 2.
2. **Segurança e Fallback Automático:**
   - Abrir **exclusivamente em Shared Mode** (nunca Exclusive) para evitar conflito com Tarkov/FMOD, Discord, OBS etc.
   - Leitura dinâmica do `GetMixFormat()` (suportando 48 kHz / 44.1 kHz, mono/stereo).
   - Isolado em `try/catch`: se o dispositivo (ex.: Bluetooth HFP ou driver restritivo) recusar abrir ou desconectar, desliga silenciosamente o motor WASAPI e faz fallback seguro sem afetar o VoIP principal.
   - `Dispose()` garantido ao sair da raid ou fechar o jogo.
3. **Controles no F12 (`Network & 3D Audio`):**
   - Toggle dedicado para habilitar/desabilitar o modo WASAPI de baixa latência no Self-Voice Reverb (com fallback para o `selfReverbSpeaker` padrão se desligado).

---

## 3. Critérios de Aceite

- [ ] Ao falar dentro de um bunker/subsolo/escadaria, o jogador ouve a cauda de reverb da própria voz com resposta imediata (~20–30 ms), sem sensação de eco atrasado e sem voz seca duplicada.
- [ ] **0% transmitido pela rede** (amigos continuam recebendo áudio 100% limpo/seco, sem duplo reverb).
- [ ] Nenhum conflito com `UnityEngine.Microphone`, FMOD do Tarkov, Discord ou OBS; se o driver recusar, fallback silencioso sem erros ou travamentos.
- [ ] Ao sair da raid ou fechar o jogo, handles COM/WASAPI são liberados integralmente.

---

## 4. Plano de Tentativas para Eliminar DAF no Self-Voice Reverb

- ~~**Descartada (`v1.18.5`):** Ruído rosa + 3 ressonadores modais por envelope~~ *(removida integralmente — gerou som de pancada/tambor em picos e batidas na mesa)*.
- ~~**Tentativa 1 (`v1.18.6`):** Sidechain Ducking Reverb (sobre Comb/Allpass Schroeder)~~ *(testada e descartada pelo usuário — avançamos para Tentativa 2)*.
- ~~**Tentativa 2 (`v1.18.8`):** Reverb de Convolução FFT Estéreo puro (`BunkerConvolutionReverb`, IR orgânico multi-banda de bunker de concreto)~~ *(cauda realista, mas os formantes inteligíveis ainda provocavam efeito DAF / repetição perceptível de palavras)*.
- ~~**Tentativa 3 (`v1.18.9`):** Distorção Agressiva + Bitcrusher Anti-DAF pré-convolução (`SelfVoiceDafMasker`)~~ *(descartada como padrão — distorção/bitcrusher soaram artificiais; mantidos como módulos opcionais com default `0.0` no laboratório F12)*.
- **Tentativa 4 (ativa na `v1.19.0`):** **Laboratório Modular Anti-DAF no F12** — 5 módulos independentes, cada um ativável isoladamente ou em conjunto em tempo real:
  1. `Mod 1: Allpass Diffusion` (`0.0–1.0`): cascata de 6 Allpass modulados por LFO para *smearing* temporal.
  2. `Mod 2: Granular Reverse Cloud` (`0.0–1.0`): 2 vozes de micro-grãos reversos (`45 ms`, overlap 50% Hann) mantendo timbre natural sem direção silábica.
  3. `Mod 3: Frequency Shift (Hz)` (`-40..+40 Hz`): *Single-Sideband* (rede de Hilbert 4+4 Allpass) deslocando frequências sem distorção.
  4. `Mod 4: Spectral Phase Smear` (`0.0–1.0`, default `0.85`): aleatorização de fase na FFT do `BunkerConvolutionReverb` + suavização de ataque da magnitude.
  5. `Mod 5: Late-Tail Only (No Early Echo)` (`bool`, default `true`): IR dual no `BunkerConvolutionReverb` removendo *early reflections* (`11–46 ms`) com fade-in macio de `65 ms`.
  - Mantém `Self-Voice Anti-DAF Distortion` e `Self-Voice Anti-DAF Bitcrusher` disponíveis (default `0.0`) para comparação A/B direta.
