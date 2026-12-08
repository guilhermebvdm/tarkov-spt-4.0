# 022 — auditoria-bot-nao-ouve-voz-jogador — Code Review 01

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Build avaliada:** `v1.12.1` (`modded-V4/bin/Release/TRL-SpeakFromTarkov.dll`, 0 erros / 0 avisos)
- **Data:** 2026-12-08

---

## Verificações

- ✅ **`AUD-22-01` (Ponte SAIN opcional):** `BotVoiceBridge.EnsureSainBridgeInitialized()` resolve `SAIN.Components.BotManagerComponent.Instance.BotHearing.PlayAISound(string, SAINSoundType, Vector3, float, float)` 1 única vez via Reflection e reutiliza `_sainInvokeArgs` (zero alocação por chamada, zero hard dependency).
- ✅ **`PA-22-03` (Sem duplicação):** quando `TryNotifySainHearing` retorna `true`, `BotEventHandler.PlaySound` e `ForceBotResponsesInRadius` são pulados — evitando disparo duplo (o próprio SAIN dispara `BotEventHandler.PlaySound(..., AISoundType.step)` `0.1s` depois e gerencia a investigação/fala tática dos bots).
- ✅ **`AUD-22-02` + `PA-22-02` (Convidados FIKA + Hideout guard):** `VoipController.Update()` agora exige `CurrentChannel == 0`, `GameWorld.Instantiated`, `MainPlayer != null`, tipo de `GameWorld` não contendo `"Hideout"` e `(IBotGame.Instantiated || FikaBackendUtils.IsClient)`. Convidados agora enviam `SftBotVoicePowerPacket` ao Host; Hideout continua bloqueado.

## Trade-offs & Pontos a Validar In-Raid

- **[CR-22-01] `ShallPlayAISound()` no SAIN:** se o jogador estiver correndo/pisando pesado no mesmo instante em que fala, o rate-limit interno do SAIN pode descartar um evento isolado (próximo evento dispara `1.5s` depois).
- **[CR-22-02] Bots sem SAIN:** fallback vanilla continua chamando `BotEventHandler.PlaySound(..., AISoundType.step)` + `ForceBotResponsesInRadius`.

## Veredito
**Aprovado** para validação em raid real (`v1.12.1`).
