# 027 — otimizacao-buffer-microfone — Spec Funcional

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Achado de origem:** `AUD-04-10` ([relatorio-auditoria-codigo-04.md](../../docs/relatorio-auditoria-codigo-04.md))
- **Status:** ⚪ Backlog
- **Data:** 2026-12-08

---

> [!WARNING]
> **ALERTA DE VALIDAÇÃO OBRIGATÓRIA:** O VOIP atual funciona muito bem com o buffer grande (`48.000` floats). Qualquer redução do `micPollBuffer` **DEVE** ser testada em raid real (inclusive sob quedas de FPS / hitching de carregamento) para garantir que não introduza cortes, picotes, estalos ou degradação da qualidade do áudio. Se houver qualquer regressão perceptível, manter o tamanho seguro atual.

---

## 1. Problema (`✅` provado)

Em `Audio/MicrophoneCapturer.cs:43, 227-251, 267-318`:
1. `PollMicrophoneData()` passa um buffer fixo de **48.000 floats (192 KB)** para `micClip.GetData(micPollBuffer, ...)` todo frame (e **2x por frame** no wrap-around), copiando 192 KB do FMOD para ler apenas ~400–800 samples por frame.
2. `BuildNoiseGateConfig()` aloca um `new NoiseGateConfig(...)` todo frame no `Update()` mesmo quando nenhuma configuração mudou.

---

## 2. Proposta

- Reduzir o `micPollBuffer` para chunks menores (ex.: `4.096` floats = 16 KB, em loop se um hitch de FPS acumular mais de 4.096 samples) e unificar o `lock (bufferLock)` em um helper único.
- Só recriar `NoiseGateConfig` quando alguma configuração do F12 ou `CurrentChannel` realmente mudar (zero alocação por frame).

---

## 3. Critérios de Aceite

- [ ] Teste de qualidade em raid (sussurro, voz normal, grito e rádio) sem cortes, estalos ou perda de frames mesmo durante quedas de FPS.
- [ ] Zero alocação de `NoiseGateConfig` por frame em `Update()`.
- [ ] Redução verificável na cópia de memória por frame em `PollMicrophoneData()`.
