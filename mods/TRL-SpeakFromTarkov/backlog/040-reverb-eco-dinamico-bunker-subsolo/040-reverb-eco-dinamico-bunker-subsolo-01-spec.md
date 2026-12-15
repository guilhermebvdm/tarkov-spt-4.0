---
title: "040 — Reverb / Eco Dinâmico em Bunkers, Subsolos e Corredores Fechados"
date: 2026-12-09
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 040 — reverb-eco-dinamico-bunker-subsolo — Spec Funcional e Técnica

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Relacionado a:** [Item 015 — ambiente-acustico-reverb-distancia](../015-ambiente-acustico-reverb-distancia/) *(roteamento para `BetterAudio.ObservedPlayerSpeechMixer`, sutil demais em bunkers/subsolos)*
- **Status:** 🟡 Em Teste (`v1.17.1`)
- **Data:** 2026-12-09

---

## 1. Contexto (`✅` provado)

- Hoje `RemoteSpeaker.cs:196` roteia o áudio para `BetterAudio.Instance.ObservedPlayerSpeechMixer` com `bypassEffects = true` e `bypassReverbZones = true` (`RemoteSpeaker.cs:180-185`).
- No EFT 0.16.9, o reverb forte de salas não é aplicado nesse mixer — o jogo aplica reverb via `ReverbSimpleSource`/`ReverbSuperSource` (`BetterAudio.cs:1033-1051`, `ReverbSimpleSource.cs:52-57`) e inicializa `WorldMixerReverbLevel` em `-10000f` (`BetterAudio.cs:920`).
- O EFT 0.16.9 já mapeia **todas as salas e ambientes** dos mapas via `SpatialAudioSystem.Instance.ListenerCurrentRoom` (`SpatialAudioSystem.cs:119`, `GClass1122.cs:61-75`), atualizado por eventos de `AudioTriggerArea` em **O(1)** (zero raycasts).
- Cada `ISpatialAudioRoom` (`ISpatialAudioRoom.cs:6-24`) expõe:
  - `Type` (`EAudioRoomTypeMask`: `IndoorBasement`, `IndoorStairs`, `IndoorConcrete`, `IndoorMetalThick`/`Thin`, `IndoorIsolated`, `IndoorBrick`, `IndoorPlasterBoard`, `IndoorWoodThin`/`Thick`, `IndoorFabric`, `Outdoor`);
  - `RoomSize` (`float`, pré-calculado em `SpatialAudioRoom.cs:112, 167-170`);
  - `IsOutdoor` (`bool`);
  - `RoomAmbientData.ReverbSendVolume` (`RoomAmbientData.cs:43`).

---

## 2. Arquitetura (Zero Raycast / Zero-GC Audio Thread)

1. **Detecção 100% Nativa (O(1) em `RemoteSpeaker.Update()`):**
   - Lê `MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ListenerCurrentRoom` dentro do throttle de oclusão (`~6.6 Hz`).
   - Área aberta (`IsOutdoor`) ou fora de raid (`!SpatialAudioSystem.Initialized`) → `wet = 0f` (bypass total, 0% CPU).
   - Quartos/escritórios comuns (`IndoorPlasterBoard`, `IndoorWoodThin`/`Thick`, `IndoorFabric`, `IndoorGeneric`, `IndoorVehicle`): `wet = 0f` quando `RoomSize < 120f`; apenas reverb muito sutil se for um salão grande (`RoomSize >= 120f`).
   - Ambientes reverberantes (`IndoorBasement`, `IndoorStairs`, `IndoorConcrete`, `IndoorIsolated`, `IndoorMetalThick`/`Thin`, `IndoorBrick`): aplica perfil dedicado (`wet`, `decay`, `damping`) escalado por `RoomSize` e pelo multiplicador do F12.
2. **Reverb Schroeder/Freeverb Compacto em `RemoteSpeaker.OnAudioFilterRead()`:**
   - 4 filtros Comb paralelos com damping low-pass + 2 filtros Allpass em série (buffers pré-alocados em `Initialize()`, ~34 KB por speaker, 0 bytes de GC em runtime).
   - Aplicado à **voz normal 3D (Canal 0)**, ao **rádio R-12 em 3D (Canal 3)** (com fator `0.65x` para preservar inteligibilidade), ao **Eco Local (`echoSpeaker`) em raid** (`AllowIndoorReverbIn2D = true`) e à **própria voz local em modo `WetOnlyReverb`** (`selfReverbSpeaker`, `v1.17.1`: apenas a cauda reverberada com ~25ms de pre-delay natural, sem reproduzir a voz seca e **0% transmitido pela rede**).
   - Desligado automaticamente em Canal 2 (Espectador/Mortos) e Menu (`isEmergency2DMode` / `!SpatialAudioSystem.Initialized`).
3. **Controles no F12 (`Network & 3D Audio`):**
   - `Dynamic Indoor Reverb (Bunkers)` (`bool`, default `true`)
   - `Dynamic Reverb Intensity` (`float`, `0.0`–`2.0`, default `1.0`)
   - `Self-Voice Bunker Reverb (Wet Only)` (`bool`, default `true`)

---

## 3. Critérios de Aceite

- [ ] Em área aberta (Woods, Shoreline, exterior), reverb extra = `0%` (bypass total).
- [ ] Em quartos/escritórios pequenos (`IndoorPlasterBoard`/`IndoorWood*` com `RoomSize < 120`), sem eco artificial.
- [ ] Em bunkers, subsolos, escadarias, túneis e garagens (`IndoorBasement`, `IndoorStairs`, `IndoorConcrete`, `IndoorMetal*`), eco/reverb perceptível e natural na voz 3D, no R-12 em 3D e no Eco Local (`echoSpeaker`) ao testar solo.
- [ ] Zero raycasts, zero alocações na audio thread, compilação limpa (0 erros, 0 avisos).
