# 028 — otimizacao-remote-speaker-thread-safety — Spec Funcional

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Achado de origem:** `AUD-04-11` ([relatorio-auditoria-codigo-04.md](../../docs/relatorio-auditoria-codigo-04.md))
- **Status:** ⚪ Backlog
- **Data:** 2026-12-08

---

## 1. Problema (`✅` provado)

Em `Audio/RemoteSpeaker.cs:311-327, 485-486, 535, 553-737`:
1. `OnAudioFilterRead` (audio thread) lê `transform.position` e `audioSource.minDistance` diretamente da Unity API fora da main thread.
2. No ramo de rádio (`_isRadioProfile`), constantes por callback (`dist`, `decimStep`, `drive`, `clipCeil`, `cVol`, `targetCarrierFade`) são recalculadas dentro do loop de ~1.024 samples; e `targetSample` é calculado antes do `if (_isRadioProfile)` sem ser usado no ramo de rádio.
3. `CurrentOutputLevel` (RMS) é calculado em todos os `RemoteSpeaker`s, mas só é lido no `echoSpeaker`.
4. `Update()` chama `Camera.main` 2x por frame e recalcula os coeficientes do Bandpass (`RefreshRadioDspConfig()`) todo frame mesmo sem mudança no F12.

---

## 2. Proposta

- Cachear `_cachedSpeakerPos` e `_cachedMinDistance` em `Update()` (main thread) e ler apenas campos cacheados em `OnAudioFilterRead`.
- Fazer hoisting das constantes do DSP de rádio para fora do loop `for` de samples e pular o cálculo de `targetSample` no ramo de rádio.
- Só calcular `CurrentOutputLevel` quando `MeasureOutputLevel == true` (ativado apenas no `echoSpeaker`).
- Cachear `Camera.main` 1x em `Update()` e só recalcular coeficientes do Bandpass quando `LowCutHz`/`HighCutHz`/`sampleRate` mudarem.

---

## 3. Critérios de Aceite

- [ ] Zero acesso a `transform.position` ou `audioSource.minDistance` dentro de `OnAudioFilterRead`.
- [ ] Áudio 3D, rádio e eco local mantêm qualidade idêntica com menor custo de CPU por callback.
