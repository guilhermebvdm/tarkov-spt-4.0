# 021 — painel-configuracoes-trl-theme — Spec Funcional

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Status:** 🟡 Em progresso
- **Data:** 2026-12-08

---

## 1. Objetivo

Criar um **painel próprio de configurações in-game** para o `TRL-SpeakFromTarkov`, construído em **uGUI (`UnityEngine.UI`)** seguindo fielmente o **TRL Design System** usado no `TRL-Academy` (`TrlTheme.cs` / `AcademyModalView.cs`) e no `Launcher4.0-v2`:
- Paleta grafite neutro (`#0D0D0E`, `#131314`, `#1B1B1D`, `#222225`, `#29292C`);
- Accent tático Tan (`#C7B48A`, `#D8C9A4`, `#8F8560`);
- Hairlines neutros, cantos retos (R2) e assinatura **linha laser vermelha** (`TrlLaserDivider`, R1 — máximo 1 por janela).

O painel reúne em **5 abas organizadas** as configurações hoje espalhadas no F12 (BepInEx ConfigurationManager), mantendo sincronização bidirecional instantânea com os `ConfigEntry<T>` do mod.

---

## 2. Abas e Controles

| Aba | Conteúdo |
|---|---|
| **1. ÁUDIO & MIC** | Habilitar Mod, Silenciar Mic, Seletor de Microfone, Modo (`VAD`/`PTT`/`Open`), Ganho Mic, Limiar VAD, RNNoise, Limiter, Distância Máxima, Volume Saída, Oclusão, Reverb Nativo, Eco Local (toggle/volume/delay) e atalho para o Assistente de Calibração. |
| **2. WALKIE-TALKIE** | Habilitar R-12, Permitir Bolsos/Rig, Bloquear ADS & Disparo na Mão, Volume Rádio, Distorção de Voz, Volume Squelch, Volume Chiado de Portadora, Low Cut (Hz), High Cut (Hz), Open/Close Blip Delay (s) e indicador ao vivo de status do R-12. |
| **3. CALIBRAÇÃO MÃO** | `Manter Rádio Levantado (Calibrar)`, Pos/Rot/Escala na Mão, Arm Offset X/Y/Z, Wrist Rot X/Y/Z, TX Talk Offsets (Braço X/Y/Z, Pulso X/Y/Z, Index Press, Smoothness), Flexão Geral/Polegar/Indicador e botão `Restaurar Padrões`. |
| **4. MIXER** | Lista de jogadores remotos (em raid ou salvos) com slider individual (`0%`–`200%`), botão `MUTE` e botão `Resetar Todos`. |
| **5. HUD & ATALHOS** | Visibilidade do HUD em Raid, Offsets X/Y, Interação com Bots, Debug HUD e cartões de referência dos atalhos atuais. |

---

## 3. Fluxo de Uso & Corner Cases

- **Abertura:** tecla configurável `Open Settings Panel Key` (default **`F8`**). Funciona no Menu Principal e em Raid.
- **Fechamento:** pressionar novamente `F8`, clicar no botão `FECHAR` / `×`, ou pressionar **`ESC`**.
- **Cursor em Raid:** ao abrir em raid, destrava e exibe o cursor (`Cursor.lockState = None`, `Cursor.visible = true`); ao fechar, restaura o estado anterior do cursor.
- **Headless:** nunca cria Canvas nem componentes visuais quando `FikaBackendUtils.IsHeadless == true`.
- **F12 coexistente:** o painel não remove o F12; ambos leem e gravam os mesmos `ConfigEntry<T>` sem conflito.

---

## 4. Critérios de Aceite

- [ ] `F8` abre/fecha o painel tanto no Menu quanto em Raid sem erros no console.
- [ ] Identidade visual fiel ao `TrlTheme` do `TRL-Academy` (grafite neutro, accent Tan, cantos retos, 1 `TrlLaserDivider` abaixo do cabeçalho).
- [ ] Todas as 5 abas navegam suavemente com scroll funcional em 1080p, 1440p e 4K (`ScaleWithScreenSize`).
- [ ] Sliders, toggles e botões atualizam o mod ao vivo e persistem no `trl.speakfromtarkov.cfg`.
- [ ] Ao fechar em raid, o cursor volta ao lock normal do jogo e não deixa input travado.
