---
title: "041 — Revisão Técnica 01: Anti-DAF Distortion + Bitcrusher"
date: 2026-12-09
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 041 — Revisão Técnica 01 (Tentativa 3: `SelfVoiceDafMasker`)

- **Spec revisada:** [041-wasapi-self-voice-reverb-baixa-latencia-02-spec-tech.md](./041-wasapi-self-voice-reverb-baixa-latencia-02-spec-tech.md)
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`

---

## Achados

### [RT-01] 🔴 Erro matemático na assimetria da distorção (geraria apenas harmônicos ímpares)
- **Local:** Spec Técnica §2.1 Etapa 1 (`bias = 0.12f * distortion * input`).
- **Problema:** Somar `0.12f * distortion * input` a `input * drive` é algebricamente equivalente a `input * (drive + 0.12f * distortion)`, que continua sendo uma função ímpar/simétrica — não gera harmônicos pares (`2f, 4f`), reduzindo o poder de mascaramento dos formantes vocais.
- **Correção obrigatória antes do código:** Aplicar saturação assimétrica real por semiciclo:
  - Semiciclo positivo (`driven >= 0f`): `driven / (1.0f + driven)`
  - Semiciclo negativo (`driven < 0f`): `(driven * negScale) / (1.0f - driven * negScale)` com `negScale = 1.0f - 0.35f * distortion` (ou termo quadrático `0.35f * distortion * x * |x|`). Garante `f(0) = 0` (zero DC em silêncio) e gera espectro rico em harmônicos pares + ímpares.

### [RT-02] 🟡 Estalo de quantização no fade-in / fade-out do Noise Gate
- **Local:** Spec Técnica §2.1 Etapa 2 + `WasapiSelfReverbEngine.cs:477`.
- **Problema:** Com `drive` entre `16x` e `27x`, durante o fechamento do Noise Gate (`_gateGain` caindo para `0`), sinais muito baixos ainda ultrapassam o primeiro degrau de quantização (`0.5 / levels`) e causam um degrau audível (clique/estalo) ao zerar.
- **Correção recomendada:** Aplicar envelope de fechamento suave (ex.: multiplicar o sinal pós-bitcrusher por um *soft-gate* baseado na amplitude de entrada `Math.Min(1f, |input| * 35f)` ou no `_gateGain` no `WasapiSelfReverbEngine`) para que a transição de entrada/saída do gate seja 100% contínua.

### [RT-03] 🟡 Hoisting de constantes DSP e arredondamento sem cast `double`
- **Local:** Spec Técnica §2.1 (`drive`, `step`, `levels`, `makeup` e `Math.Floor`).
- **Problema:** Recalcular `drive`, `step`, `levels` e `makeup` a cada sample (48.000×/s) e usar `Math.Floor(double)` desperdiça ciclos na thread de tempo real.
- **Correção recomendada:** Preparar `SelfVoiceDafMasker.UpdateSettings(float distortion, float bitcrush, float lpfAlpha)` chamado uma vez por bloco (ou via campos atualizados antes do loop `for (int i = 0; i < n; i++)`) e usar quantização inteira rápida `(int)(v >= 0f ? v + 0.5f : v - 0.5f)` (zero conversão `double`).

### [RT-04] 🟢 Divergência de clamp do LPF entre WASAPI e Fallback Unity
- **Local:** `WasapiSelfReverbEngine.cs:200` (`Mathf.Clamp(lowPassHz, 250f, 4000f)`) vs `RemoteSpeaker.cs:730` (`Mathf.Clamp(hz, 200f, 2500f)`).
- **Correção recomendada:** Unificar ambos os clamps para `Mathf.Clamp(hz, 200f, 4000f)`, batendo 1:1 com `AcceptableValueRange<float>(200f, 4000f)` em `VOIPPlugin.cs:398`.

---

## Veredito

- **Bloqueios 🔴:** 1 (`RT-01`), **resolvido com especificação exata** para aplicação imediata no código.
- **Trade-off aceito:** Usuários que já possuem `Self-Voice Reverb Low-Pass (Hz) = 1600` salvo no `.cfg` da `v1.18.8` manterão esse valor até ajustarem no F12 (sem quebrar compatibilidade de chave). O novo default `850f` aplica-se a novos `.cfg` ou reset da opção.
- **Liberado para `/code-mod`** aplicando integralmente `RT-01`, `RT-02`, `RT-03` e `RT-04`.
