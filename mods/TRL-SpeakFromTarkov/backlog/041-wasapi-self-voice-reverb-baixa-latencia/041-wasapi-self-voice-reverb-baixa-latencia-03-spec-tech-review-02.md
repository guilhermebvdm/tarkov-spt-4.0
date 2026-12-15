---
title: "041 — Revisão Técnica 02: Laboratório Modular Anti-DAF (v1.19.0)"
date: 2026-12-09
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 041 — Revisão Técnica 02 (Tentativa 4: 5 Módulos Anti-DAF Combináveis · `v1.19.0`)

- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Escopo:** `SelfVoiceReverbModules.cs` (Mod 1 Allpass Diffusion, Mod 2 Granular Reverse Cloud, Mod 3 Hilbert Frequency Shifter), `BunkerConvolutionReverb.cs` (Mod 4 Spectral Phase Smear + Mod 5 Dual-IR Late-Tail Only), `WasapiSelfReverbEngine.cs`, `RemoteSpeaker.cs`, `VoipController.cs`, `VOIPPlugin.cs`.

---

## Riscos Identificados & Mitigações Obrigatórias Antes do Código

### [RT-02-01] 🔴 Instabilidade numérica do oscilador em quadratura (Mod 3 Frequency Shifter)
- **Problema:** Um oscilador rotacional `cos_n = c * cos - s * sin` acumula erro de ponto flutuante (`float` 24 bits) após minutos de raid, fazendo a amplitude crescer (explosão/NaN) ou cair a zero.
- **Mitigação obrigatória:** Renormalizar `invLen = 1.5f - 0.5f * (oscCos * oscCos + oscSin * oscSin)` a cada sample (1 multiplicação rápida de Newton-Raphson) ou a cada 64 samples, garantindo magnitude `1.0000` indefinidamente.

### [RT-02-02] 🔴 Artefato de borda (ringing/clicks) no Spectral Phase Smear (Mod 4) em Overlap-Add
- **Problema:** Na convolução FFT particionada (`BlockSize = 256`, `FftSize = 512`), a entrada é zero-padded (256 samples de sinal + 256 zeros). Se aleatorizarmos a fase diretamente sobre o espectro zero-padded sem cuidado, a IFFT do bloco `X` espalha energia na segunda metade (256..511), o que **é perfeitamente tratado** pelo Overlap-Add do `ConvolveBlock`, **mas** a descontinuidade de fase entre blocos consecutivos pode soar levemente "granulada" em `187.5 Hz` (`48000 / 256`) se a fase mudar 100% abruptamente em bins graves (`k = 1..4`, `< 375 Hz`).
- **Mitigação obrigatória:**
  - Suavizar a magnitude (`_smoothMag[k]`) com ataque lento (`~40 ms`, evitando picos bruscos) e release natural.
  - Aplicar aleatorização de fase com rotação progressiva (ou fase aleatória nova por bloco atenuada em `k = 0` DC = `0` e suavizada), e deixar o IR de bunker (96 partições = `512 ms` de convolução contínua) somar ~96 blocos sobrepostos — essa soma de 96 partições descorrelacionadas elimina completamente qualquer artefato de borda de `256` samples!

### [RT-02-03] 🟡 Latência/Sincronismo de ponteiro no Granular Reverse Cloud (Mod 2)
- **Problema:** Se a voz de grão reverso ler na mesma posição onde o buffer de escrita está gravando, pode cruzar o ponteiro de escrita e gerar um clique audível.
- **Mitigação obrigatória:** Buffer circular de `4096` samples (`85 ms`) para grãos de `2048` samples (`42.6 ms`, potência de 2 → máscara `& 4095` sem módulo `%`). Ao iniciar cada grão, fixar `startIdx = (_writePos - 1) & 4095` e ler decrementando `(startIdx - pos) & 4095`. Como o grão lê para trás enquanto `_writePos` avança para frente e `GrainLen (2048) < BufLen (4096) / 2`? Quase (`2048 == 4096/2`), então usar `BufLen = 8192` (`& 8191`) garante distância de segurança de `> 6000` samples entre escrita e leitura — **impossível cruzar o ponteiro de escrita!**

### [RT-02-04] 🟡 Ganho consistente ao alternar IR Full vs Late-Tail Only (Mod 5)
- **Problema:** Remover os 8 `AddEarlyTap` e aumentar o fade-in de `18 ms` para `65 ms` reduz a energia inicial do IR, podendo fazer o modo Late-Tail parecer mais baixo que o Full.
- **Mitigação obrigatória:** Normalizar **ambos** os IRs (`Full` e `Late`) pelo mesmo alvo de energia RMS (`0.85 / sqrt(sumSq * 0.5)`) em `BuildBunkerImpulseResponse`, garantindo volume percebido equivalente no teste A/B.

### [RT-02-05] 🟢 Bypass de 0% CPU por módulo
- **Requisito:** Cada módulo desligado (`<= 0.001f` ou `|shiftHz| < 0.25f`) deve ser pulado com um único `if` sem executar o loop interno, e o `Reset()` deve limpar todos os buffers ao sair do bunker.

---

## Veredito

- **Bloqueios 🔴:** 2 (`RT-02-01`, `RT-02-02`), ambos com mitigação exata especificada acima.
- **Liberado para implementação (`v1.19.0`)**.
