# 006 — walkie-talkie-radio-hideout — Review Técnica 02 (Rodada 2 — v1.8.3)

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Spec revisada:** [006-walkie-talkie-radio-hideout-02-spec-tech.md](./006-walkie-talkie-radio-hideout-02-spec-tech.md) (§5)
- **Data:** 2026-12-07
- **Resultado:** 0 🔴 bloqueadores · 2 🟡 pontos de atenção (mitigados na implementação)

---

## Achados

### PA-02-01 🟡 — Conflito se o jogador usar outro `LeftHandItem` nativo simultaneamente

- **Categoria:** B (State Machine do EFT)
- **Evidência:** `GClass2725.cs:81-84` também controla `PlayerAnimator.USE_LEFT_HAND_BOOL_HASH` no `BodyAnimator`.
- **Análise:** Se o jogador estiver no meio de uma ação do `_leftHandController` nativo, chamar `SetUseLeftHand(false)` ao soltar o PTT poderia baixar o item nativo.
- **Mitigação:** Só chamar `SetUseLeftHand(false)` quando `_isRaised == true` (ou seja, quando **nós** levantamos a mão esquerda) e limpar `_isRaised` em `ForceReset()`.

### PA-02-02 🟡 — Amplitude de saída no `RemoteSpeaker` com `drive = 13.5f` + `RadioVolume = 2.0f`

- **Categoria:** B (DSP / Áudio)
- **Evidência:** `RemoteSpeaker.cs:576-579` aplica clamp `[-0.95f, +0.95f]` após o waveshaper, mas antes de `finalAttenuation`? Não — em `RemoteSpeaker.cs`, `targetSample` já vem multiplicado por `finalAttenuation` (`distanceAttenuation * _volumeGain`), e `radioOut` faz clamp em `[-0.95f, +0.95f]` no final!
- **Atenção crítica:** Como `targetSample` já traz `_volumeGain`, se o waveshaper normalizar o sinal de volta para `~0.95` quando `drive` é alto, **`RadioVolume` (0.1 vs 2.0) perderia efeito de volume se aplicado ANTES da saturação!!**
- **Correção obrigatória na implementação:** Aplicar o DSP de rádio (Bandpass + overdrive + estática) sobre o sinal **antes** do ganho de saída `_volumeGain` (ou aplicar `_volumeGain` **depois** do waveshaper do rádio, antes do clamp final de segurança `[-0.98f, 0.98f]`), garantindo que `RadioVolume = 0.1` fique realmente bem baixo e `RadioVolume = 2.0` fique bem alto independentemente do nível de `RadioVoiceDistortion`!

---

## Veredito

Com a mitigação de **PA-02-02** aplicada (ganho de volume pós-waveshaper), 0 🔴 abertos — liberado para `/code-mod` (`v1.8.3`).
