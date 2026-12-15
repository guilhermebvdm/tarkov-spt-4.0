---
title: "037 — Áudio do Rádio Desacoplado do Remetente (Pool de Speakers por ItemId)"
date: 2026-12-09
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 037 — radio-audio-por-item-independente — Spec Funcional

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Status:** ⚪ Backlog
- **Data:** 2026-12-09

---

## 1. Contexto (`✅` provado)

Atualmente os speakers do Canal 3 (`SftNetwork._radioSpeakers`) são indexados por `profileId` (jogador remetente), e pacotes do próprio remetente são descartados (`SftNetwork.cs:663`). Além disso, quando o jogador local carrega um rádio ligado (`ownRadio == true`), o áudio toca apenas no rádio do próprio corpo e não nos outros rádios ligados próximos (como um 2º rádio dropado ligado no chão).

---

## 2. Escopo

1. **Regra física por aparelho (`ItemId`):**
   - **O aparelho que está em transmissão (TX)** nunca reproduz áudio (silencioso enquanto transmite).
   - **Todos os demais aparelhos R-12 ligados** dentro do alcance (ex.: dropados no chão ou com aliados próximos) reproduzem o áudio em 3D espacial **independentemente de quem falou** — seja voz de terceiros ou a **própria voz** do jogador falando em outro rádio.
2. **Pool de speakers de chão indexado por `ItemId`:**
   - Criar `Dictionary<string, RemoteSpeaker> _groundRadioSpeakers` indexado pelo `LootItem.ItemId`, ancorado diretamente em `lootItem.transform`, com atenuação curta (`NearbyRadioAudibleDistance`) e oclusão física por paredes/portas.
   - Em `VoipController`, quando `isRadioTx == true`, além de transmitir na rede, alimentar os `_groundRadioSpeakers` ligados dentro do alcance e notificar bots (SAIN/vanilla) na posição de cada rádio no chão (viabilizando teste solo e isca sonora com 2 rádios).
3. **Limpeza no fim da raid:**
   - Destruir e limpar `_groundRadioSpeakers` em `SftNetwork.StopSession()` e quando um `LootItem` for looteado/removido do chão.

---

## 3. Critérios de Aceite

- [ ] Com 2 rádios (um na mão e outro dropado **ligado** no chão), falar no rádio da mão faz sua voz sair em 3D diretamente pelo rádio no chão (e nunca pelo rádio que você está usando para falar).
- [ ] Se o rádio no chão foi dropado **desligado**, permanece mudo.
- [ ] Afastar-se ou fechar uma porta entre você e o rádio no chão atenua e abafa o áudio corretamente, e bots próximos ao rádio no chão investigam a posição dele.
