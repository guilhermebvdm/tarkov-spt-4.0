---
title: "029 — As-Built & Code Review — Otimizações de Rede e HUD (v1.14.2)"
date: 2026-12-08
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 029 — As-Built & Code Review (`v1.14.2`)

## Mudanças aplicadas
- `AUD-04-12.2` (`Network/SftNetwork.cs`): criado `_radioSpeakers` (`Dictionary<string, RemoteSpeaker>`) separado para o Canal 3, eliminando a alocação de `$"{profileId}_radio"` em 50 Hz; atualizado `UpdateRemoteRadioSquelchTimeouts()` e `StopSession()` (destrói e limpa `_radioSpeakers` junto com `remoteSpeakers`).
- `AUD-04-12.4` (`Network/SftNetwork.cs`): substituído `.FirstOrDefault(...)` (LINQ) em `OnReceiveRadioState` por laço `foreach` zero-alloc.
- `AUD-04-13.3` (`UI/InRaidVoipHUD.cs`): substituído `FindObjectsOfType<MonoBehaviour>()` por `FindObjectOfType<EFT.UI.BattleStancePanel>()` com cache de `_battleStanceRect` (`RectTransform`) reutilizado em `Update()` e `OnGUI()`.
- `AUD-04-14.2` (`Core/VoipController.cs`): substituído `GetType().Name.IndexOf("Hideout", ...)` por `!(Singleton<EFT.GameWorld>.Instance is HideoutGameWorld)`.

## Code Review
- ✅ **Build Release:** `0 Erros, 0 Avisos`.
- ⚠️ **Observação:** Em `PlayerVolumeMixerHUD.ApplyToSpeaker(profileId)`, o lookup via `SftNetwork.GetRemoteSpeaker(profileId)` continua aplicando volume imediato no speaker de proximidade (`remoteSpeakers`); no Canal 3 (`_radioSpeakers`), `HandleVoipPacket` já reaplica `GetPlayerEffectiveVolume(profileId) * radioVol` a cada pacote recebido (20 ms).
