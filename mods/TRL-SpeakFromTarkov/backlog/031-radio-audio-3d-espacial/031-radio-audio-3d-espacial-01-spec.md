---
title: "031 — Áudio 3D Espacial do Walkie-Talkie R-12 (Nível 1 + Nível 2)"
date: 2026-12-08
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 031 — radio-audio-3d-espacial — Spec Funcional

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Status:** ⚪ Backlog
- **Data:** 2026-12-08

---

## 1. Contexto (`✅` provado)

Atualmente toda a recepção do Walkie-Talkie R-12 (Canal 3) toca em **2D global** diretamente nos dois ouvidos do jogador:
- `Network/SftNetwork.cs:690-709`: força `speaker.SetEmergency2DMode(true)` e posiciona o `RemoteSpeaker` em `Vector3.zero` sem parent.
- `Radio/RadioSquelchPlayer.cs:83-85`: cria o `AudioSource` dos bips/chiado com `spatialBlend = 0f` e `spatialize = false`.

---

## 2. Escopo

### Nível 1 — R-12 do próprio jogador em 3D espacial
1. **Ancoragem dinâmica no aparelho 3D do `MainPlayer`:**
   - **Rádio sacado na mão esquerda:** ancorar o `RemoteSpeaker` do Canal 3 (e os bips/chiado do `RadioSquelchPlayer`) ao prop 3D `_radioPropInstance` em `PlayerBones.LeftPalm` (`Assembly-CSharp/PlayerBones.cs:57`), acompanhando a movimentação do braço/mão.
   - **Rádio guardado (ligado no Special Slot / Bolso / Rig):** ancorar na **cintura** do personagem em `PlayerBones.Pelvis.Original` (`Assembly-CSharp/PlayerBones.cs:111`), com fallback para `PlayerBones.Spine1` (`PlayerBones.cs:160`) / `PlayerBones.Ribcage.Original` (`PlayerBones.cs:95`), posicionando a fonte sonora claramente abaixo da cabeça (~75–85 cm abaixo da câmera) para simular o rádio preso no cinto/bolso.
2. **Espacialização 3D real sem atenuação excessiva:**
   - Habilitar `spatialBlend` 3D (ex.: `0.85f–1.0f`) e panning estéreo 3D em `RemoteSpeaker` para o Canal 3 quando o ouvinte estiver vivo.
   - **Desabilitar oclusão por parede** (`Physics.Linecast`) para o speaker ancorado no próprio `MainPlayer`, evitando que o collider do próprio corpo/arma abafe o rádio.
3. **Espectador (Canal 2 / jogador morto):**
   - Manter fallback **2D** quando `MainPlayer` estiver morto (`!isLocalAlive`), pois não há corpo/aparelho ativo.

### Nível 2 — Rádio audível por terceiros próximos (curto alcance)
1. **Projeção 3D para jogadores próximos (mesmo sem rádio):**
   - Quando um jogador próximo (ex.: dentro de `6–8m`) tem um R-12 **ligado** e recebe uma transmissão no Canal 3, outros jogadores humanos ao redor ouvem essa transmissão saindo em **3D** da posição do rádio daquele aliado (mão esquerda se estiver segurando o R-12, ou cintura `Pelvis` se guardado), com curva de atenuação curta (ex.: `minDistance = 0.5m`, `maxDistance = 8m`) e oclusão física por paredes/portas ativa.
2. **Sincronização leve de estado "tem rádio ligado":**
   - Estender `SftRadioStatePacket` (ou flag dedicada) para informar aos peers próximos se um `ObservedPlayer` está com o R-12 equipado e ligado (`PowerOn`).
3. **Proteção anti-eco / anti-phase:**
   - Se o ouvinte local **já está ouvindo** a mesma transmissão no seu **próprio** R-12 ligado, evitar somar múltiplos streams idênticos do mesmo remetente em fase (ou atenuar drasticamente speakers secundários de terceiros quando o próprio rádio do ouvinte já está tocando o mesmo `profileId`).
4. **Configuração opcional no F12:**
   - Toggle `3D Spatial Radio Audio` (default `true`) e `Nearby Radio Audible Distance (m)` (default `7m`) para permitir comparação A/B e ajuste fino.

---

## 3. Critérios de Aceite

- [ ] **Nível 1:** Com o R-12 na mão esquerda, a voz recebida e os bips vêm claramente da direção da mão esquerda e acompanham o movimento do braço.
- [ ] **Nível 1:** Com o R-12 guardado (ligado), o som vem da cintura (`Pelvis`) abaixo da cabeça, sem ser ocluído pelo próprio corpo.
- [ ] **Nível 1:** Jogador morto (Canal 2) continua ouvindo o rádio em 2D limpo.
- [ ] **Nível 2:** Aliado sem rádio parado a 2–5m de um colega com rádio ligado ouve a transmissão saindo do corpo/mão do colega em 3D (com atenuação e oclusão por parede).
- [ ] **Nível 2:** Dois aliados com rádio ligado lado a lado não sofrem eco duplo metálico (comb filtering).
