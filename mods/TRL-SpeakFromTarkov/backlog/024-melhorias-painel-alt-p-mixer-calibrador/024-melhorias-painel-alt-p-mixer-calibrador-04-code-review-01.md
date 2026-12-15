---
title: "024 — Code Review 01 — Grupo B: UX do Mixer e Calibrador (v1.14.0)"
date: 2026-12-08
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 024 — Code Review 01 — Grupo B (`v1.14.0`)

## Veredito
✅ **Aprovado com observações menores (nenhum bloqueador)** — Build `Release` compilado com **0 erros / 0 avisos** (`TRL-SpeakFromTarkov.dll` em `modded-V4/bin/Release/`).

## Revisão ponto a ponto

### 1. Filtragem condicional do Mixer (`Decisão D2`)
- ✅ **Em raid:** `SftSettingsModalView.PopulateMixerTab()` agora itera `GameWorld.Instance.RegisteredPlayers` (`SftSettingsModalView.cs:555`), excluindo `IsYourPlayer`, `mainId` e `IsAI`, o que inclui aliados **mortos no Canal 2** com badge visual `MORTO (CANAL 2)` em cor `TrlTheme.Warning`.
- ✅ **No menu:** consulta `MenuVoipHUD.Instance.GetConnectedChannelMembers()` (`MenuVoipHUD.cs:94-119`), exibindo apenas os membros do canal conectado com badge `CANAL DO MENU`.
- ✅ **Preservação do histórico:** `PlayerVolumeMixerHUD.GetSavedPlayersSnapshot()` não é mais mesclado na UI, mantendo `TRL-SpeakFromTarkov-PlayersVolume.json` intacto sem poluir a lista.
- ⚠️ **Trade-off / observação 1:** Em `MenuVoipHUD.GetConnectedChannelMembers()`, o DTO do servidor (`/sft/channels/list`) envia apenas `hostNickname` e um array de `members` (ProfileIds). Se um convidado entrar no canal de menu **antes** de jogar qualquer raid com o usuário, `PlayerVolumeMixerHUD.GetSavedNickname(memberId)` retornará `null` e o mixer exibirá o `profileId` até a primeira raid. Comportamento aceitável sem exigir mudança no mod de servidor.
- ⚠️ **Trade-off / observação 2:** O botão `RESETAR TODOS` continua chamando `PlayerVolumeMixerHUD.ResetAllPlayersToDefault()`, que limpa também volumes salvos no JSON. O texto descritivo da linha foi ajustado para deixar isso explícito ("todos os jogadores salvos").

### 2. Botão de avanço sempre visível no Calibrador
- ✅ `BuildCalibrationRecordingStep` (`SftSettingsModalView.cs:903-921`) mantém `PRÓXIMA ETAPA >>` / `VER RESUMO >>` sempre renderizado, alternando entre `Surface3`/`FgFaint` (`interactable = false`) antes da análise e `Success`/`FgOnAccent` (`interactable = true`) após concluir.

### 3. Calibração Manual (Ajuste Fino) + Invariante de ordem
- ✅ `BuildManualThresholdControls` (`SftSettingsModalView.cs:717-820`) disponibiliza 4 sliders (`VAD`, `Sussurro`, `Normal`, `Teto`) na aba `CALIBRADOR DE VOZ`, com clamp/push automático mantendo `VAD < Sussurro < Normal < Teto` (`MinStep = 0.002f`) e botão `RESTAURAR PADRÕES`.
- ⚠️ **Observação:** Cada evento `onValueChanged` dos sliders escreve diretamente nos 4 `ConfigEntry<float>` do BepInEx (que dispara auto-save no `.cfg`). Como `ConfigFile.SaveOnConfigSet` é padrão no BepInEx, arrastar rápido faz múltiplas escritas curtas em `.cfg`; em SSD é imperceptível, mas se houver necessidade futura pode-se aplicar debounce similar ao do Mixer.
