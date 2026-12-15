---
title: "035 — As-Built & Code Review — Estado por ItemId, Rádio Dropado em 3D e Bots (v1.16.0)"
date: 2026-12-09
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 035 — As-Built & Code Review (`v1.16.0`)

## Mudanças aplicadas
- **Estado por `ItemId` sincronizado (`Network/SftRadioItemPowerPacket.cs`, `Radio/RadioEquipmentManager.cs`, `Network/SftNetwork.cs`):**
  - Novo pacote FIKA `SftRadioItemPowerPacket(string ItemId, bool IsOn)` registrado em `SftNetwork.EnsurePacketsRegistered()`.
  - `RadioEquipmentManager` mantém `ConcurrentDictionary<string, bool> _itemPowerStates` (`default = true`), rastreia `LocalActiveRadioItemId` via `FindWalkieTalkieItem(mainPlayer)`, propaga `Ctrl + CapsLock` para toda a raid e herda automaticamente o estado do `ItemId` quando outro jogador looteia o rádio do chão ou de um cadáver.
- **Áudio 3D no R-12 dropado no chão (`Network/SftNetwork.cs`):**
  - `FindClosestNearbyPoweredRadioAnchor(gameWorld, localPlayer, senderProfileId)` inspeciona `gameWorld.LootList` (`LootItem` com `TemplateId == WalkieTalkieTplId` e `GetItemPowerState(li.ItemId) == true`) junto com aliados `ObservedPlayer`, ancorando o speaker diretamente no `li.transform` do objeto no chão com oclusão física por paredes/portas (`bypassOcclusion: false`).
  - Rádios dropados desligados permanecem 100% silenciosos.
- **Percepção de Bots (`Audio/BotVoiceBridge.cs`, `Network/SftNetwork.cs`):**
  - Adicionado `BotVoiceBridge.NotifyBotsAtPosition(sourcePlayer, soundPos, power, trigger)` (SAIN `PlayAISound(Conversation)` + fallback `BotEventHandler.PlaySound`).
  - No Host (`IsServer`), `NotifyBotsOfActiveRadioSpeakers` notifica bots próximos (`NearbyRadioAudibleDistance + 2m`, throttle `550ms`) a partir da posição 3D de cada R-12 ligado tocando (dropado no chão ou no corpo de jogadores não-remetentes).

## Build & Trade-off
- ✅ **Build Release:** `0 Erros, 0 Avisos` (`4.94s`).
- ⚠️ **Trade-off:** Caso um jogador entre na raid depois de outro já ter desligado um rádio (join-in-progress), o estado padrão de um `ItemId` desconhecido é `true` até o próximo toggle. Em coop normal (todos entram juntos na raid), o pacote `ReliableOrdered` mantém todos 100% sincronizados.
