# 022 — auditoria-bot-nao-ouve-voz-jogador — Spec Técnica

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Spec funcional:** [022-auditoria-bot-nao-ouve-voz-jogador-01-spec.md](./022-auditoria-bot-nao-ouve-voz-jogador-01-spec.md)
- **Data:** 2026-12-08

---

## 1. Correção de `AUD-22-02` — Liberar `ProcessVoiceFrame` em Convidados FIKA

- **Arquivo:** `modded-V4/Core/VoipController.cs:331-340`
- **Antes:**
  ```csharp
  if (Singleton<EFT.GameWorld>.Instantiated &&
      Singleton<EFT.GameWorld>.Instance.MainPlayer != null &&
      Singleton<IBotGame>.Instantiated)
  ```
- **Depois:**
  - Permitir execução quando em raid (`GameWorld.Instantiated && MainPlayer != null`) **e** `(Singleton<IBotGame>.Instantiated || FikaBackendUtils.IsClient)`.
  - No convidado (`IsClient == true`), `BotVoiceBridge.TriggerBotVoiceEvent` já roteia corretamente para `SendVoicePowerToHost(player.ProfileId, power, trigger)` (`BotVoiceBridge.cs:96-99`), sem tocar em `BotsController` local.
  - Em menu/hideout (`!IsClient && !IBotGame.Instantiated`), continua bloqueado, sem spam de log.

## 2. Correção de `AUD-22-01` — Ponte Opcional para o SAIN (`SainHearingBridge`)

- **Novo helper interno** (ou seção isolada em `BotVoiceBridge.cs`): resolução via Reflection 1x (cache estático em `InitializeSainBridge()`, zero alocação por chamada):
  - Tipo `SAIN.Components.BotManagerComponent` → propriedade estática `Instance` → propriedade `BotHearing` (`SAIN.Components.BotControllerSpace.Classes.BotHearingClass`).
  - Método público alvo (`SAIN/Classes/BotManager/BotHearingClass.cs:52`):
    ```csharp
    public void PlayAISound(string profileId, SAINSoundType soundType, Vector3 position, float range, float volume)
    ```
  - Enum `SAIN.SAINSoundType`: resolver valor `Conversation` (`Enum.Parse(sainSoundTypeEnum, "Conversation")`).
  - Opcionalmente, para gritos (`trigger == EPhraseTrigger.OnFight`), também invocar `BotHearing.PlayerTalked(trigger, ETagStatus.Combat, player)` (`BotHearingClass.cs:27`) para acionar resposta verbal/busca do SAIN sem duplicar o `PlayAISound` (nota: `PlayerTalked` já chama `playerComponent.PlayAISound(Conversation, ...)` com range fixo 40–70m; portanto usar **`PlayAISound`** quando queremos respeitar o **raio exato calculado pelo volume da voz** `power = 3..60m`!).
- **O que acontece dentro do SAIN ao chamar `BotHearing.PlayAISound(player.ProfileId, SAINSoundType.Conversation, soundPos, power, 1f)`:**
  1. `SAINGameWorld.PlayerTracker.GetPlayerComponent(profileId)` resolve tanto o **Host** quanto qualquer **Convidado** (`ObservedPlayer` registrado no `PlayerTracker` do SAIN).
  2. `HearingInputClass.CheckAddSoundToCache` adiciona o `SoundEvent` aos bots próximos, registra o jogador como inimigo (`CheckAddEnemy`), avalia audição + oclusão + equipamento (`Analysis.CheckIfSoundHeard`), calcula `EstimatedPosition` com dispersão (`Dispersion.CalcRandomizedPosition`) e chama `Bot.Squad.SquadInfo.AddPointToSearch(sound.Enemy, EstimatedPosition, sound, Bot)`.
  3. O bot passa a **investigar/mirar/avançar cautelosamente** em direção à posição aproximada do som — sem visão mágica através de paredes!
  4. Após `0.1s`, o próprio `BotHearingClass.WaitDelayThenPlayDefaultBotEvent` (`BotHearingClass.cs:104-124`) dispara `BotEventHandler.PlaySound(..., AISoundType.step)` automaticamente, evitando chamadas redundantes.

## 3. Fallback Vanilla (quando SAIN não está instalado)

- Se `SainHearingBridge.IsAvailable == false`: mantém `Singleton<BotEventHandler>.Instance.PlaySound(player, soundPos, power, AISoundType.step)` (`BotVoiceBridge.cs:206`).
- Em `ForceBotResponsesInRadius`: manter a resposta verbal do bot apenas quando SAIN não está controlando (ou opcionalmente via config), pois o SAIN já gerencia a reação tática e fala dos bots de forma muito mais natural.
