# 022 — auditoria-bot-nao-ouve-voz-jogador — Revisão Técnica 01

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Spec técnica:** [022-auditoria-bot-nao-ouve-voz-jogador-02-spec-tech.md](./022-auditoria-bot-nao-ouve-voz-jogador-02-spec-tech.md)
- **Data:** 2026-12-08

---

## Achados e Riscos Críticos

### [PA-22-01] Risco Médio — `AISoundPlayer.ShallPlayAISound()` no SAIN pode throttlar sons consecutivos
- **Evidência:** `SAIN/Classes/BotManager/BotHearingClass.cs:84`: `if (!playerComponent.AIData.AISoundPlayer.ShallPlayAISound()) return;`
- **Análise:** Se o jogador estiver andando (emitindo passos no SAIN) no exato frame em que fala, `ShallPlayAISound()` pode ter um rate-limit curto. Como `BotVoiceBridge` emite a cada `1.5s`, o impacto é baixo, mas vale logar em `EnableDebugLogs` quando o `PlayAISound` for invocado para confirmar em teste real.

### [PA-22-02] Risco Médio — Hideout em cliente FIKA (`IsClient == true`)
- **Problema:** Se `FikaBackendUtils.IsClient` retornar `true` fora de raid ou no Hideout, o guard `GameWorld.Instantiated && MainPlayer != null && (IBotGame.Instantiated || IsClient)` poderia rodar no Hideout.
- **Mitigação obrigatória:** Checar também `CurrentChannel == 0` (ou `!(GameWorld.Instance is HideoutGameWorld)`) antes de chamar `ProcessVoiceFrame`, garantindo que o Hideout nunca tente enviar `SftBotVoicePowerPacket`.

### [PA-22-03] Risco Baixo — Duplicação de `BotEventHandler.PlaySound` com SAIN ativo
- **Evidência:** `BotHearingClass.cs:101-124` já agenda `BotEventHandler.PlaySound(player, position, range * volume, AISoundType.step)` `0.1s` depois de `PlayAISound`.
- **Mitigação:** Quando `SainHearingBridge.TryPlayAISound(...)` retornar `true`, **não** chamar `BotEventHandler.PlaySound` manualmente na mesma notificação (evita disparo duplo).

---

## Veredito
**Aprovado para implementação** assim que o usuário autorizar avançar para `/code-mod`, incorporando `[PA-22-01]` a `[PA-22-03]`.
