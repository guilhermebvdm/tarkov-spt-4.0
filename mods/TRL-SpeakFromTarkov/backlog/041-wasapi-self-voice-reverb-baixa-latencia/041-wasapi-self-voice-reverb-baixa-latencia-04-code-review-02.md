---
title: "041 — Code Review 02: Laboratório Modular Anti-DAF (v1.19.0)"
date: 2026-12-09
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 041 — Code Review 02 (`v1.19.0` — Tentativa 4: 5 Módulos Anti-DAF Combináveis)

- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`

---

## Achados

### [CR-02-01] 🔴→✅ Rede de Hilbert (Mod 3) usava `z^-1` em vez de `z^-2`
- **Local:** `modded-V4/Audio/SelfVoiceReverbModules.cs:54-62, 160-185`
- **Problema:** Os coeficientes de Olli Niemitalo (`0.6923878, 0.93606543, 0.98822952, 0.99874885` e par Q) exigem Allpass de 2ª ordem `y[n] = a * (x[n] + y[n-2]) - x[n-2]` (`z^-2`) para manter 90° exatos entre os ramos I e Q. Com `z^-1`, a rejeição de banda lateral degradava para modulação em anel parcial.
- **Resolução aplicada (`✅`):** Corrigido imediatamente para `z^-2` (`_hilbIX1/2`, `_hilbIY1/2`, `_hilbQX1/2`, `_hilbQY1/2`) com denormal guard e limpeza completa no `Reset()`. Recompilado com `0 erros / 0 avisos`.

### [CR-02-02] 🟢 `Math.Sin` por sample no LFO do Mod 1 (`Allpass Diffusion`)
- **Local:** `modded-V4/Audio/SelfVoiceReverbModules.cs:111-116`
- **Análise (`✅`):** Quando `_allpassAmount > 0.001f`, chama `Math.Sin` 2× por sample (custo ~0.015% de 1 core; 0% quando desligado). Caso Mod 1 seja escolhido como definitivo após o teste em jogo, pode ser substituído por onda triangular ou tabela de seno.

### [CR-02-03] 🟢 Valores persistidos no `.cfg` da `v1.18.9`
- **Local:** `modded-V4/VOIPPlugin.cs:399-404`
- **Análise (`✅`):** Usuários que rodaram a `v1.18.9` ainda terão `Self-Voice Anti-DAF Distortion = 0.75` e `Self-Voice Anti-DAF Bitcrusher = 0.70` salvos no `.cfg` local. É necessário zerar esses dois sliders no F12 para ouvir os novos módulos (Mod 1–5) limpos.

---

## Veredito

- **Build (`v1.19.0`, Release):** ✅ `0 erros / 0 avisos` (`modded-V4/bin/Release/TRL-SpeakFromTarkov.dll`).
- **Thread safety & Zero-GC:** ✅ Validado em `SelfVoiceReverbModules`, `SelfVoiceDafMasker`, `BunkerConvolutionReverb`, `WasapiSelfReverbEngine` e `RemoteSpeaker`.
- **Bloqueios 🔴:** 0 em aberto.
