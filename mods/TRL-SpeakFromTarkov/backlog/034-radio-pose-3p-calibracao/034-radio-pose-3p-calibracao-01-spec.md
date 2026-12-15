---
title: "034 — Correção da Pose 3ª Pessoa do R-12 + Controles de Ajuste Exclusivos 3P"
date: 2026-12-08
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 034 — radio-pose-3p-calibracao — Spec Funcional

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Status:** ⚪ Backlog
- **Data:** 2026-12-08

---

## 1. Problema (`✅` provado)

Em `Radio/ObservedRadioHandController.cs:148-151`, o alvo `mouthTarget` durante TX em 3ª pessoa usa `_headTransform.forward / up / right` (eixos locais do osso Biped `Head` do EFT, que são rotacionados em relação ao padrão da Unity). Isso puxa o braço esquerdo do `ObservedPlayer` para cima e para trás do capacete (dentro da mochila) em vez da frente do rosto.

---

## 2. Escopo

1. **Alvo em coordenadas de mundo do `ObservedPlayer`:**
   - Substituir os eixos locais do osso `_headTransform` por `lookForward = _observedPlayer.LookDirection.normalized`, `worldUp = Vector3.up` e `lookRight = Vector3.Cross(worldUp, lookForward).normalized` (com fallback para `_observedPlayer.Transform.Original.right`).
2. **Controles de ajuste fino exclusivos de 3ª pessoa no F12 (sem afetar a 1ª pessoa):**
   - Nova seção dedicada `Walkie-Talkie (R-12) — 3P Hand Calibration`:
     - `3P TX Forward Offset` (default `0.16f`, range `-0.20` a `0.40`)
     - `3P TX Up Offset` (default `-0.08f`, range `-0.35` a `0.25`)
     - `3P TX Right Offset` (default `-0.04f`, range `-0.30` a `0.30`)
     - `3P TX Wrist Rot X / Y / Z` (defaults `0f / 18f / 12f`, range `-180` a `180`)
     - `3P Prop Pos X / Y / Z` e `3P Prop Rot X / Y / Z` (opcional: herdam defaults calibrados, mas independentes da 1ª pessoa para ajuste fino em coop sem mexer na 1P).
   - Aplicação ao vivo em `ObservedRadioHandController.ApplyThirdPersonPose()` para permitir ajuste em tempo real vendo o amigo no F12.

---

## 3. Critérios de Aceite

- [ ] Em 3ª pessoa (coop), durante TX o braço esquerdo do aliado leva o R-12 na frente do rosto/queixo (nunca atrás da cabeça/mochila).
- [ ] Todos os controles na seção `Walkie-Talkie (R-12) — 3P Hand Calibration` alteram **exclusivamente** o `ObservedPlayer` (3P), com zero efeito na câmera/mão em 1ª pessoa.
