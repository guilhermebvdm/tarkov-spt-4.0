---
title: "035 — Estado Ligado/Desligado por ItemId, Áudio 3D no Rádio Dropado e Percepção de Bots"
date: 2026-12-09
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 035 — radio-estado-por-item-chao-bots — Spec Funcional

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Status:** ⚪ Backlog
- **Data:** 2026-12-09

---

## 1. Contexto (`✅` provado)

Atualmente `RadioEquipmentManager.IsRadioPoweredOn` é uma flag global do jogador local, não da instância física do aparelho, e o Canal 3 só toca em jogadores vivos (ou espectador) — nunca em um R-12 dropado no chão. Além disso, bots (SAIN/vanilla) só ouvem quem **transmite** (via Canal 0), não quem **recebe** ou um rádio ligado no chão.

Em `Assembly-CSharp/EFT.Interactive/LootItem.cs:42-44`, cada item dropado no mundo expõe `LootItem.ItemId` (idêntico ao `item.Id` no inventário antes de dropar e após ser looteado por outro jogador) e `LootItem.TemplateId`.

---

## 2. Escopo

1. **Estado Ligado/Desligado vinculado ao `ItemId` (sincronizado na raid):**
   - Mapa `Dictionary<string, bool>` (`ItemId -> IsPoweredOn`, default `true` para novos rádios) sincronizado entre peers via pacote FIKA leve `SftRadioItemPowerPacket(string ItemId, bool IsOn)`.
   - `Ctrl + CapsLock` altera o estado do `ItemId` do R-12 ativo do jogador local e propaga para a raid.
   - Ao **dropar** o rádio no chão, o `LootItem` preserva o estado exato (ligado ou desligado) daquele `ItemId`.
   - Ao **outro jogador lootear** o rádio (do chão ou de um cadáver), o jogador herda automaticamente o estado atual (ligado/desligado) daquele `ItemId`.
2. **Áudio 3D espacial direto no R-12 dropado no chão:**
   - Rastrear `LootItem`s ativos no mapa cujo `TemplateId == WalkieTalkieTemplateId` e cujo `ItemId` esteja **ligado**.
   - Quando chega áudio no Canal 3, se existir um R-12 ligado dropado dentro de `NearbyRadioAudibleDistance` (default `7–10m`), ancorar um `RemoteSpeaker` 3D diretamente no `lootItem.transform` (com atenuação curta e **oclusão física por paredes/portas**).
   - Se o rádio foi dropado **desligado**, permanece 100% mudo no chão.
   - Proteção anti-eco: se o jogador local já ouve o mesmo remetente no próprio R-12 ligado, evitar duplicação em fase.
3. **Percepção de Bots (SAIN / vanilla) para rádios tocando:**
   - No Host (`FikaBackendUtils.IsServer`), quando um pacote de rádio com fala ativa chega, notificar `BotVoiceBridge` / `SainHearingBridge` (throttle 500 ms, raio curto `~7–10 m`) a partir da posição 3D dos rádios ligados recebendo (tanto na cintura/mão de jogadores quanto **dropados no chão**, viabilizando isca sonora tática).

---

## 3. Critérios de Aceite

- [ ] Dropar o R-12 **ligado** no chão e receber transmissão de um amigo faz o áudio sair em 3D diretamente do objeto no chão (atenuando ao se afastar e abafando atrás de paredes).
- [ ] Desligar com `Ctrl + CapsLock` e dropar no chão mantém o rádio 100% silencioso.
- [ ] Outro jogador que lootear o rádio do chão (ou cadáver) recebe exatamente o estado (ligado/desligado) em que o aparelho estava.
- [ ] Bots (SAIN / vanilla) próximos a um rádio ligado tocando (na cintura de um jogador ou dropado no chão) reagem/investigam a posição do aparelho.
