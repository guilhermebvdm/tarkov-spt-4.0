# 021 — painel-configuracoes-trl-theme — Code Review 01

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Build avaliada:** `v1.11.0` (`modded-V4/bin/Release/TRL-SpeakFromTarkov.dll`, 0 erros / 0 avisos)
- **Data:** 2026-12-08

---

## Verificações

- ✅ **TRL Design System (`UI/TrlTheme.cs`):** paleta 1:1 com `TRL-Academy/client/UI/TrlTheme.cs` e `Launcher4.0-v2/Assets/Theme/Tokens.axaml` (grafite neutro, accent Tan, cantos retos R2, 1 `TrlLaserDivider` abaixo do cabeçalho).
- ✅ **Mitigação `[PA-01-01]`:** aba `CALIBRAÇÃO MÃO` desloca a janela para a borda direita (`600×780`, backdrop `alpha = 0.08f`, `raycastTarget = false`), mantendo o Walkie-Talkie na mão esquerda 100% visível ao vivo.
- ✅ **Zero overhead quando fechado (`AP-01`):** `SftSettingsModalView` só existe enquanto aberto; `Destroy(inst.gameObject)` libera Canvas, listeners e restaura `Cursor.lockState` / `Cursor.visible`.
- ✅ **Headless safe:** `Show()` sai imediatamente quando `FikaBackendUtils.IsHeadless == true`.
- ✅ **Paridade de Eco Local de Rádio (`VoipController.cs`):** `DelayEcho` agora dispara `PlayOpen()` na abertura e `PlayClose()` no encerramento (0,35s após o último pacote), replicando no eco solo exatamente os estalos + bips duplos + chiado Bandpass que o outro jogador ouve em coop.

## Trade-offs & Pontos Conhecidos (não bloqueantes)

- **[CR-01-01] Rebind de atalhos na aba `HUD & ATALHOS`:** exibe os atalhos configurados em badges somente leitura; a remapeação de teclas continua via F12 nesta primeira entrega.
- **[CR-01-02] `ESC` em raid:** pressionar `ESC` fecha o modal, mas pode abrir o menu de pausa do EFT no mesmo frame; recomenda-se usar `F8` para alternar em raid sem acionar o menu de pausa.
- **[CR-01-03] Aba `MIXER` fora de raid:** exibe jogadores vivos na raid atual (`GameWorld.AllAlivePlayersList`); no Menu Principal, oferece botão direto para abrir o Mixer Clássico com histórico salvo.

## Veredito
**Aprovado** para teste in-game (`v1.11.0`).
