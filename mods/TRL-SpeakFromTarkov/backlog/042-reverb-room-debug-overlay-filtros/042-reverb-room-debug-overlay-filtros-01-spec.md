---
title: "042 — Overlay de Debug de Salas de Reverb + Filtros por Nome de Área"
date: 2026-12-09
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 042 — reverb-room-debug-overlay-filtros — Spec Funcional & Técnica

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Versão alvo:** `1.20.0` (bump minor a partir de `1.19.0`)

---

## 1. Objetivo

Permitir que o jogador identifique em tempo real, durante a raid, qual sala do `SpatialAudioSystem` está ativa (`room.Name`, `room.Type`, `room.RoomSize`, `IsOutdoor`, `ReverbSendVolume`, sala vizinha em blend e `Wet/Decay` final) e controle manualmente pelo F12 quais áreas devem ser **excluídas** (ficar secas) ou **forçadas** (ativar reverb mesmo fora das flags padrão).

---

## 2. Design Técnico (`✅` baseado em `ISpatialAudioRoom.cs` e `RemoteSpeaker.cs`)

### 2.1 Configurações F12 (`VOIPPlugin.cs`, seção `"Network & 3D Audio"`)
- `ShowReverbRoomDebugOverlay` (`"Show Reverb Room Debug Overlay"`, `bool`, default `false`): exibe o card compacto em raid com os dados da sala atual.
- `ReverbExcludedRoomNames` (`"Reverb Excluded Room Names"`, `string`, default `""`): lista separada por vírgula (match *case-insensitive* por substring em `room.Name`). **Vence sempre** (força `wet = 0` tanto para a sala atual quanto para vizinhas no blend `5.5m`).
- `ReverbForcedRoomNames` (`"Reverb Forced Room Names"`, `string`, default `""`): lista separada por vírgula (match *case-insensitive* por substring em `room.Name`). Força reverb ativo mesmo em tipos não mapeados ou `RoomSize < 120` (usa piso mínimo de concreto `baseWet = 0.28f, baseDecay = 0.62f, baseDamp = 0.30f` se o tipo nativo der menos), exceto se também estiver em `Excluded`.

### 2.2 Cache Zero-GC dos Filtros e Snapshot (`RemoteSpeaker.cs`)
- Parse de `ReverbExcludedRoomNames` e `ReverbForcedRoomNames` só roda quando a string do `ConfigEntry` muda (comparação `string.Equals` por referência/valor com cache `string[]`), evitando `Split()` a cada consulta.
- Struct leve `ReverbRoomDebugInfo` populada em `QueryCurrentRoomReverb` (já throttled a cada `0.10s`):
  - `RoomName`, `RoomType`, `RoomSize`, `IsOutdoor`, `BsgReverbSend`, `FinalWet`, `FinalDecay`, `Status` (`ACTIVE`, `FORCED`, `EXCLUDED`, `BLEND`, `DRY (OUTDOOR)`, `DRY (SMALL/TYPE)`, `NO ROOM`), e `BlendNeighborName` (quando o blend de `5.5m` venceu a sala atual).

### 2.3 Overlay de Debug Zero-GC (`UI/VoipHUD.cs`)
- Desenhado apenas quando `ShowReverbRoomDebugOverlay.Value == true` e `Event.current.type == EventType.Repaint`.
- `GUIStyle` e `Texture2D` cacheados (reaproveita `bgTexture` já destruído em `OnDestroy`).
- Texto do overlay reconstruído no máximo a cada `0.20s` (fora do `Repaint` por frame, evitando GC em `OnGUI`).
- Funciona independente de `EnableDebugVoipHUD` (se ambos estiverem ligados, posiciona abaixo do card do VoipHUD em `y = 98`; senão em `y = 8`).

---

## 3. Revisão Técnica Crítica (inline)

- **Risco 1 (🔴→✅):** Se o jogador não estiver falando ou tiver `EnableDynamicIndoorReverb = false`, `QueryCurrentRoomReverb` poderia não ser chamado quando só o overlay está ligado. **Mitigação:** `VoipHUD` chama `RemoteSpeaker.RefreshRoomDebugSnapshot()` a cada `0.20s` quando o overlay está ativo, garantindo leitura atualizada mesmo com o reverb desligado ou em silêncio.
- **Risco 2 (🟡→✅):** `ReverbForcedRoomNames` em sala `IsOutdoor == true` — o jogador pode querer testar forçar uma área que a BSG marcou erroneamente como `Outdoor`. **Mitigação:** checar `IsExcluded` primeiro (se sim → `EXCLUDED`, wet 0); depois checar `IsForced` **antes** de rejeitar `room.IsOutdoor` (se forçada pelo nome, permite ativar!).
- **Risco 3 (🟢→✅):** Espaços extras ao digitar no F12 (ex.: `"dorm, office, "`). **Mitigação:** `Trim()` e descarte de entradas vazias ao atualizar o cache de filtros.
