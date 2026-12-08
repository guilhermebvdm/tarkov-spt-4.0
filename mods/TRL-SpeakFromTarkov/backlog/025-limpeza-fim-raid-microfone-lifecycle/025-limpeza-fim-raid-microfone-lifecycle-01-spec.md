# 025 — limpeza-fim-raid-microfone-lifecycle — Spec Funcional

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Achados de origem:** `AUD-04-03`, `AUD-04-04` e `AUD-04-05` ([relatorio-auditoria-codigo-04.md](../../docs/relatorio-auditoria-codigo-04.md))
- **Status:** ⚪ Backlog
- **Data:** 2026-12-08

---

## 1. Escopo

1. **Parar microfone e thread de captura ao sair da raid (`AUD-04-04`):**
   - Em `VoipController.SetGameStateChannel(false)`, chamar `capturer.StopCapture()` quando o jogador não estiver conectado a nenhum canal de voz de menu (`MenuVoipHUD.ConnectedChannelId == null`), encerrando a `captureThread` e liberando `micClip = null`.
   - Reabrir automaticamente ao entrar em um canal de menu ou na próxima raid.
2. **Fechamento seguro de modal aberto + contadores de fim de raid (`AUD-04-05`):**
   - Se o usuário fechar o `Alt + P` manualmente na raid, ele já é destruído na hora (`Destroy(inst.gameObject)`). Como proteção adicional, chamar `SftSettingsModalView.ForceCloseImmediate()` em `SetGameStateChannel(false)` para o caso de extração/morte/disconnect com o painel ainda aberto na tela.
   - Em `ObservedRadioHandController.Cleanup()`, mover `UpdateActiveCounter()` para antes de `ReleaseProp()` (ou em `try/finally`) para que `_activeObservedCount` nunca fique preso `> 0` se o pool lançar exceção no unload da cena.
   - Adicionar `BotVoiceBridge.Reset()` no fim da raid para zerar `isSampling`/`samplingTimer`/`accumulatedPeakLevel`.
3. **Limpeza pontual de RAM e Sockets (`AUD-04-03`):**
   - Zerar `micClip = null` em `MicrophoneCapturer.StopCapture()` para liberar a referência ao `AudioClip` imediatamente.
   - Adicionar `OnDestroy()` em `MenuVoipHUD.cs` destruindo as 7 `Texture2D(1x1)` e destruindo `tex` temporário se `LoadImage` falhar em `InRaidVoipHUD.LoadPNG()`.
   - Reutilizar um único `static readonly HttpClient` compartilhado + `await` assíncrono em `SftNetwork.BroadcastChannelAnnouncement()` (em vez de `new HttpClient()` + `.Result` a cada 10s no menu).

---

## 2. Critérios de Aceite

- [ ] Ao sair da raid para o menu sem canal de menu ativo, `MicrophoneCapturer.IsRecording` passa para `false` e a thread de captura encerra.
- [ ] Ao entrar na próxima raid (ou em um canal de menu), o microfone reabre normalmente.
- [ ] Sair da raid com `Alt + P` aberto fecha o modal automaticamente sem sobrepor a tela pós-raid.
- [ ] `ObservedRadioHandController.HasAnyActiveObservedRadio` volta para `false` entre raids mesmo em teardown abrupto.
