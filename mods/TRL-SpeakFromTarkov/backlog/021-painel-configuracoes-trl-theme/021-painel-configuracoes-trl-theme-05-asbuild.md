# 021 — painel-configuracoes-trl-theme — As-Built (v1.12.0)

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Versão compilada:** `1.12.0` (`modded-V4/bin/Release/TRL-SpeakFromTarkov.dll`, 0 erros / 0 avisos)
- **Spec técnica:** [021-painel-configuracoes-trl-theme-02-spec-tech.md](./021-painel-configuracoes-trl-theme-02-spec-tech.md)
- **Code review:** [021-painel-configuracoes-trl-theme-04-code-review-01.md](./021-painel-configuracoes-trl-theme-04-code-review-01.md)
- **Data:** 2026-12-08

---

## Mudanças Aplicadas

| Arquivo | Resumo |
|---|---|
| `modded-V4/UI/TrlTheme.cs` | Novo arquivo com paleta oficial do TRL Design System (`TRL-Academy` / `Launcher4.0-v2`) e `CreateLaserDivider`. |
| `modded-V4/UI/SftSettingsModalView.cs` | Painel TRL unificado (`Alt + P`) em uGUI (`ScreenSpaceOverlay`, `1920×1080 ScaleWithScreenSize`, `860×620`), focado exclusivamente em **2 abas**: (1) **`MIXER DE JOGADORES`** (jogadores da raid + histórico salvo, volume `0%–200%`, mute individual e `Resetar Todos`) e (2) **`CALIBRADOR DE VOZ`** (assistente P10/P95 de 3 etapas — Sussurro / Normal / Alto — com barra VU ao vivo, leitura RMS e salvamento direto no `.cfg`). Mantém altura fixa (`40px`) nas abas, Scrollbar vertical TRL (`AutoHide`), bloqueio de input do jogo em raid (`IgnoreInputWithKeepResetLook`) e ajustes avançados preservados no F12. |
| `modded-V4/UI/PlayerVolumeMixerHUD.cs` | Expostos helpers estáticos `IsPlayerMuted`, `GetSavedRawVolume`, `GetSavedPlayersSnapshot`, `RegisterNickname` e `ResetAllPlayersToDefault` para integração nativa com a aba `MIXER DE JOGADORES`. |
| `modded-V4/Core/VoipController.cs` | Atalho `OpenSettingsKey` (`F8`) abrindo/fechando `SftSettingsModalView`; e paridade completa no retorno de eco de rádio (`DelayEcho` disparando `PlayOpen()` na abertura e `PlayClose()` no encerramento + chiado Bandpass constante). |
| `modded-V4/VOIPPlugin.cs`, `TRL-SpeakFromTarkov.csproj`, `Properties/AssemblyInfo.cs` | `OpenSettingsKey` em `Alt + P` (atalho separado `PlayerMixerKey` removido, consolidando o Mixer na aba do painel), referência a `UnityEngine.UI` e bump SemVer para `1.11.2` (`1.11.2.0`). |

## Checklist de Validação In-Game (`AP-06`)

- [x] Compila em Release com 0 erros e 0 avisos (`modded-V4/bin/Release/TRL-SpeakFromTarkov.dll`).
- [ ] `F8` abre/fecha o painel TRL no Menu Principal e em Raid com cursor funcionando corretamente.
- [ ] Aba `CALIBRAÇÃO MÃO` encosta à direita deixando o R-12 visível ao vivo durante ajustes.
- [ ] Retorno de Eco Local com `Echo Delay` reproduz estalo + bip duplo de abertura, chiado Bandpass constante, voz com DSP e bip duplo + squelch tail de fechamento.
