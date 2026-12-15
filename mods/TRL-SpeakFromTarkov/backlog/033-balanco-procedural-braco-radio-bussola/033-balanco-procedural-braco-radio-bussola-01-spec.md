---
title: "033 — Balanço Procedural (Walk Bob + Inércia de Câmera) no Braço com Rádio / Bússola"
date: 2026-12-08
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 033 — balanco-procedural-braco-radio-bussola — Spec Funcional

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Status:** ⚪ Backlog
- **Data:** 2026-12-08

---

## 1. Contexto (`✅` provado)

Ao segurar o Walkie-Talkie R-12 (ou a bússola vanilla do Tarkov) via `PlayerAnimator.SetUseLeftHand(true)` (`WalkieTalkieHandController.cs:463`), o braço esquerdo fica visualmente rígido/travado enquanto o jogador caminha:
- A layer nativa da bússola do EFT já aplica pouca movimentação de passo ao braço esquerdo.
- No R-12, o `2-Bone IK` (`WalkieTalkieHandController.cs:286-294`) soma um offset estático relativo à câmera sem balanço procedural de caminhada nem inércia de rotação.

---

## 2. Escopo

1. **Walk Bob procedural (movimento de passo):**
   - Calcular ciclo senoidal suave proporcional à velocidade horizontal real do `MainPlayer` (`player.Velocity`, levando em conta andar vs. andar agachado vs. parado) e aplicar pequeno deslocamento + leve inclinação de pulso na mão esquerda em `ApplyLeftHandPoseOverride()`.
   - Zerar suavemente quando o jogador para de andar (respiração/idle bem sutil opcional).
2. **Inércia / Camera Sway (lag ao virar a mira):**
   - Aplicar leve atraso amortecido (*SmoothDamp* / spring) oposto à velocidade de rotação horizontal/vertical da câmera, dando sensação de peso natural ao aparelho na mão.
   - Reduzir intensidade automaticamente durante TX (quando o rádio está junto ao rosto) para não atrapalhar a leitura visual.
3. **Extensão opcional à bússola vanilla:**
   - Se o resultado ficar natural no R-12, oferecer opção no F12 para aplicar o mesmo balanço procedural suave quando o jogador estiver usando a bússola nativa (`SetUseLeftHand(true)` sem o rádio sacado).
4. **Ajuste no F12:**
   - Intensidade configurável (`0.0` = desligado até `2.0`, default calibrado `1.0`).

---

## 3. Critérios de Aceite

- [ ] Andar com o R-12 na mão apresenta balanço natural de passo e leve inércia ao virar a câmera, eliminando o aspecto "colado na tela / braço duro".
- [ ] Ao parar de andar, o braço estabiliza suavemente sem tremores ou saltos.
- [ ] Pode ser ligado/desligado ou ajustado no F12 e opcionalmente aplicado também à bússola vanilla.
