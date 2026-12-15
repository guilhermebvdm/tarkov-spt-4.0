---
title: "041 — Code Review 01: SelfVoiceDafMasker e Integração WASAPI/Fallback (v1.18.9)"
date: 2026-12-09
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 041 — Code Review 01 (`v1.18.9` — Tentativa 3: Anti-DAF Distortion + Bitcrusher)

- **As-Built revisado:** [041-wasapi-self-voice-reverb-baixa-latencia-05-asbuild.md](./041-wasapi-self-voice-reverb-baixa-latencia-05-asbuild.md)
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`

---

## Achados

### [CR-01-01] 🟡 Bitcrusher puro (`Distortion = 0.0`, `Bitcrusher >= 0.70`) pode picotar voz baixa
- **Local:** `modded-V4/Audio/SelfVoiceDafMasker.cs:117-125`
- **Análise (`✅` código / `🔶` efeito auditivo):** Com `_distortion == 0f`, o sinal entra sem overdrive (amplitude típica `0.02–0.12`). Em `bitcrush = 0.70` (`_quantLevels ≈ 9.65`), qualquer amostra com `|s| < 0.052` arredonda para `q = 0`, podendo gerar gating/picote abrupto em sussurros caso o usuário desligue a distorção e mantenha apenas o bitcrusher.
- **Com os defaults (`Distortion = 0.75`, `Bitcrusher = 0.70`):** O overdrive de `~16.4x` eleva a fala para `±0.25–0.38`, mantendo múltiplos degraus ativos sem picote.
- **Ação:** `[ ]` Opcional — se nos testes in-game o usuário quiser usar Bitcrusher sem Distortion, adicionar um auto-ganho leve pré-quantização (ou floor de `drive >= 3.0f` quando `_bitcrush > 0.1f`).

### [CR-01-02] 🟢 Campos `_targetDecay` e `_targetDamp` ociosos em `WasapiSelfReverbEngine`
- **Local:** `modded-V4/Audio/WasapiSelfReverbEngine.cs:168-169, 198-199`
- **Análise (`✅`):** Os campos são atualizados em `UpdateParameters(...)`, mas não são mais consumidos pelo `BunkerConvolutionReverb` (que usa IR fixo de bunker desde a `v1.18.8`). Sem impacto em runtime ou warnings.
- **Ação:** `[ ]` Baixa prioridade — manter por enquanto caso a assinatura seja reaproveitada para múltiplos IRs ou modulação de cauda por sala.

### [CR-01-03] 🟢 `SelfVoiceReverbLowPassHz` em `.cfg` pré-existente da `v1.18.8`
- **Local:** `modded-V4/VOIPPlugin.cs:398`
- **Análise (`✅`):** O default foi ajustado de `1600f` para `850f`, mas quem já salvou o `.cfg` na `v1.18.8` continuará com `1600f` até mover o slider no F12. Se soar com um pouco de "chiado digital" no primeiro teste, basta baixar `Self-Voice Reverb Low-Pass (Hz)` para `600–850 Hz` no F12.
- **Ação:** `[ ]` Informativo para o teste in-game.

---

## Resumo de Conformidade

- **Compilação (`modded-V4`, Release):** ✅ `0 erros / 0 avisos` (`v1.18.9`).
- **Thread safety & Zero-GC:** ✅ Validado em `SelfVoiceDafMasker`, `WasapiSelfReverbEngine` e `RemoteSpeaker`.
- **Bloqueios 🔴:** 0.
- **Próximo passo obrigatório (AP-06):** Teste auditivo in-game dentro de bunker/subsolo (ex.: D-2 Reserve / Factory / Interchange subsolo) calibrando `Distortion`, `Bitcrusher` e `Low-Pass (Hz)` em tempo real pelo F12.
