# 024 — melhorias-painel-alt-p-mixer-calibrador — Spec Funcional

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Achados de origem:** `AUD-04-02` ([relatorio-auditoria-codigo-04.md](../../docs/relatorio-auditoria-codigo-04.md)) + refinamentos de UX do painel `Alt + P`
- **Status:** ⚪ Backlog
- **Data:** 2026-12-08

---

## 1. Escopo

1. **Salvamento automático do Mixer (`AUD-04-02`):**
   - Garantir que `FlushPendingSave()` (debounce ~1s) rode sempre que `_saveDirty == true` e também imediatamente ao fechar o painel `Alt + P`, sem depender de `PlayerVolumeMixerHUD.IsOpen`.
2. **Exibição condicional na aba `MIXER DE JOGADORES`:**
   - Exibir no painel **apenas os jogadores remotos que estão na raid atual** com o jogador.
   - O histórico salvo em `TRL-SpeakFromTarkov-PlayersVolume.json` **continua sendo preservado integralmente**: quando um amigo ausente voltar em uma raid futura, seu volume/mute salvo é restaurado automaticamente.
3. **Botão de avanço sempre visível na aba `CALIBRADOR DE VOZ`:**
   - Manter o botão `PRÓXIMA ETAPA >>` / `VER RESUMO >>` **sempre visível** na linha de botões durante as 3 fases de gravação.
   - Antes de concluir a gravação/análise da etapa atual: botão **cinza (`Surface3`) e desabilitado (`interactable = false`)**.
   - Após concluir a gravação/análise: botão **verde (`Success`) e habilitado (`interactable = true`)**, dando continuidade visual clara à etapa.
4. **Calibração Manual (Ajuste Fino) na mesma tela do Calibrador (`Alt + P`):**
   - Além da calibração automática em 3 etapas, incluir na tela de `CALIBRADOR DE VOZ` uma seção de **Ajuste Manual (Fino)** com sliders diretos para:
     - Limiar `VAD` (`VADThreshold`);
     - Limiar `Sussurro → Normal` (`WhisperThreshold`);
     - Limiar `Normal → Alto` (`NormalThreshold`);
     - Limiar `Teto / Grito 100%` (`LoudThreshold`).
   - Permite ao jogador calibrar automaticamente primeiro e depois refinar manualmente sem precisar sair do painel.

---

## 2. Critérios de Aceite

- [ ] Mover sliders na aba `MIXER DE JOGADORES` persiste o JSON em disco em até ~1s e ao fechar o painel.
- [ ] Aba `MIXER DE JOGADORES` lista exclusivamente aliados presentes na raid atual (jogadores antigos não aparecem na UI, mas seus volumes continuam salvos no JSON).
- [ ] Nas 3 fases do `CALIBRADOR DE VOZ`, o botão de avançar aparece desde o início em estado cinza/desabilitado e fica verde/clicável após `PARAR & ANALISAR`.
- [ ] Aba `CALIBRADOR DE VOZ` oferece tanto a calibração automática (3 etapas) quanto os sliders de ajuste fino manual (`VAD`, `Sussurro`, `Normal`, `Grito`) salvando direto no `.cfg`.
