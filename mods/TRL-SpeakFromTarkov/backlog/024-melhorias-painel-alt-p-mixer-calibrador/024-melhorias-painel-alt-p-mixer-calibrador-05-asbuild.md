---
title: "024 — As-Built — Grupo B: UX do Mixer e Calibrador (v1.14.0)"
date: 2026-12-08
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 024 — As-Built — Grupo B (`v1.14.0`)

## Resumo das Entregas
Implementado o **Grupo B (UX do Mixer e Calibrador no painel `Alt+P`)** na versão **v1.14.0** (`TRL-SpeakFromTarkov/modded-V4`):

| Entrega | Arquivo(s) | Mudança aplicada |
| :--- | :--- | :--- |
| Filtragem do Mixer (D2) | `UI/SftSettingsModalView.cs`, `UI/MenuVoipHUD.cs`, `UI/PlayerVolumeMixerHUD.cs` | Em raid lista `GameWorld.RegisteredPlayers` humanos (incluindo mortos no Canal 2 com badge `MORTO (CANAL 2)`); no menu lista `MenuVoipHUD.GetConnectedChannelMembers()`; histórico do JSON preservado em disco sem poluir a UI. |
| Botão de avanço sempre visível | `UI/SftSettingsModalView.cs` | Botão `PRÓXIMA ETAPA >>` / `VER RESUMO >>` renderizado em todas as fases (cinza/`interactable = false` antes da análise → verde/`interactable = true` após `PARAR & ANALISAR`). |
| Calibração Manual Fina | `UI/SftSettingsModalView.cs` | Adicionada seção `AJUSTE MANUAL FINO (LIMIARES RMS)` na aba `CALIBRADOR DE VOZ` com 4 sliders (`VAD`, `Sussurro`, `Normal`, `Teto`), invariante estrita `VAD < Sussurro < Normal < Teto` (`MinStep = 0.002f`) e botão `RESTAURAR PADRÕES`. |
| Bump SemVer | `VOIPPlugin.cs`, `TRL-SpeakFromTarkov.csproj`, `Properties/AssemblyInfo.cs`, `UI/SftSettingsModalView.cs` | Versão sincronizada para `1.14.0` (`1.14.0.0`). |

## Validação de Build
- Comando: `dotnet build "mods/TRL-SpeakFromTarkov/modded-V4/TRL-SpeakFromTarkov.csproj" -c Release`
- Resultado: **0 Erros, 0 Avisos** (`2.32s`)
- Artefato: `mods/TRL-SpeakFromTarkov/modded-V4/bin/Release/TRL-SpeakFromTarkov.dll` (mantido isolado no workspace do mod).
