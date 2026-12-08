# 022 — auditoria-bot-nao-ouve-voz-jogador — As-Built (v1.12.3)

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Versão compilada:** `1.12.3` (`modded-V4/bin/Release/TRL-SpeakFromTarkov.dll`, 0 erros / 0 avisos)
- **Spec técnica:** [022-auditoria-bot-nao-ouve-voz-jogador-02-spec-tech.md](./022-auditoria-bot-nao-ouve-voz-jogador-02-spec-tech.md)
- **Code review:** [022-auditoria-bot-nao-ouve-voz-jogador-04-code-review-01.md](./022-auditoria-bot-nao-ouve-voz-jogador-04-code-review-01.md)
- **Data:** 2026-12-08

---

## Mudanças Aplicadas

| Arquivo | Resumo |
|---|---|
| `modded-V4/Audio/SainHearingBridge.cs`, `modded-V4/Audio/BotVoiceBridge.cs` | Integração direta tipada opcional (`[BepInDependency("me.sol.sain", SoftDependency)]` + `<Reference Include="SAIN">`). Chama `botHearing.PlayerTalked(trigger, mask, player)` + `botHearing.PlayAISound(profileId, Conversation, soundPos, range, 1f)` diretamente sem chamar `player.Say` — o áudio do PMC fica 100% mudo (`0%`) para jogadores enquanto os bots do SAIN ouvem, respondem e investigam normalmente. Sem SAIN instalado, usa fallback vanilla. |
| `modded-V4/Audio/RemoteSpeaker.cs`, `modded-V4/Network/SftNetwork.cs` | Auditoria de canais Vivo/Morto: re-ancoragem 3D em `RemoteSpeaker.Update` bloqueada quando `isEmergency2DMode == true` (Canal 2 de mortos e Canal 3 de rádio nunca ancoram a bonecos/cadáveres; vivos no Canal 0 continuam 3D normalmente); spatial culling do Canal 0 restrito a ouvintes vivos (`isLocalAlive`) para que espectadores mortos ouçam vivos longe do próprio cadáver. |
| `modded-V4/Core/VoipController.cs` | Corrigido guard em `Update()` (`AUD-22-02` + `PA-22-02`): libera `botVoiceBridge.ProcessVoiceFrame` para convidados FIKA (`IBotGame.Instantiated \|\| FikaBackendUtils.IsClient`) quando `CurrentChannel == 0` e fora do Hideout, permitindo que o host receba `SftBotVoicePowerPacket` de convidados e alimente o SAIN com o `ProfileId` e posição autoritativa deles. |
| `modded-V4/VOIPPlugin.cs`, `TRL-SpeakFromTarkov.csproj`, `Properties/AssemblyInfo.cs`, `UI/SftSettingsModalView.cs` | Adicionada SoftDependency `me.sol.sain`, referência direta a `../../SAIN/builds/SAIN.dll` e bump SemVer sincronizado para `1.12.2` (`1.12.2.0`). |

## Checklist de Validação In-Game (`AP-06`)

- [x] Compila em Release com 0 erros e 0 avisos (`modded-V4/bin/Release/TRL-SpeakFromTarkov.dll`).
- [ ] Log de boot/raid no host exibe `[SFT-BOT] Ponte SAIN.BotHearing.PlayAISound(Conversation) inicializada com sucesso.`.
- [ ] Ao falar atrás de uma parede perto de um bot (Host e Convidado), o bot ouve, entra em alerta e investiga a posição aproximada de onde veio a voz sem visão mágica.
