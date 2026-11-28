# 010 — Bot Não Ouve Convidado · As-Built

**Mod:** TRL-SpeakFromTarkov
**Spec funcional:** [010-bot-nao-ouve-convidado-01-spec.md](010-bot-nao-ouve-convidado-01-spec.md)
**Spec técnica:** [010-bot-nao-ouve-convidado-02-spec-tech.md](010-bot-nao-ouve-convidado-02-spec-tech.md)
**Última review técnica:** [010-bot-nao-ouve-convidado-03-spec-tech-review-01.md](010-bot-nao-ouve-convidado-03-spec-tech-review-01.md)
**Build inicial:** 2026-10-21

> Documentação pós-implementação. Reflete o estado real do código entregue pelo `/code-mod` em `modded-V4/`.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `mods/TRL-SpeakFromTarkov/modded-V4/Network/SftBotVoicePowerPacket.cs` | Pacote `INetSerializable` novo (envelope `PutBytesWithLength`, mesmo padrão de `SftAudioPacketV2`/`SftChannelAnnouncementPacket`): `ProfileId`, `Power`, `Trigger`. Convidado → host, `broadcast:false`, nunca transporta posição. |
| MODIFICADO | `mods/TRL-SpeakFromTarkov/modded-V4/Audio/BotVoiceBridge.cs` | `AISoundType.gun` → `.step` revertido; `NotifyBotsOfVoice(Player, float, EPhraseTrigger)` extraído como método `internal` (chamável local ou via rede); `TriggerBotVoiceEvent` bifurcado por `FikaBackendUtils.IsClient` (convidado manda `SendVoicePowerToHost`, host/singleplayer chama `NotifyBotsOfVoice` direto, sem regressão no caminho já funcional); `SayPhrase()` removida (AUD-03-10). |
| MODIFICADO | `mods/TRL-SpeakFromTarkov/modded-V4/Network/SftNetwork.cs` | `SftBotVoicePowerPacket` registrado em `EnsurePacketsRegistered()`; novo handler `OnReceiveBotVoicePower` (só tem efeito no host) resolve o `Player` autoritativo via `GameWorld.GetAlivePlayerByProfileID` e chama `BotVoiceBridge.NotifyBotsOfVoice`. |

## PA-NN-MM resolvidos durante o build

> Pontos da última review técnica, já resolvidos na spec técnica antes deste build.

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | C — Erro de Lógica · 🟡 Importante | Evidência do check AP-01 (§9 da spec técnica) corrigida pra não citar `sendQueue` (que pertence ao pacote de áudio, não a este pacote novo) antes do build. |
| PA-01-02 | B — Edge Case · 🟡 Importante | Descarte silencioso de `VoipController.Instance?.botVoiceBridge?` nulo nos primeiros frames da raid documentado como aceitável — implementado literalmente como no stub (`?.` em `OnReceiveBotVoicePower`). |
| PA-01-03 | A — Gap · 🟢 Menor | Nota sobre arquivo compartilhado com o item 014 (`Network/SftNetwork.cs`, métodos diferentes) já estava na spec técnica; implementado em sequência (não em paralelo) com o 014, sem conflito de merge. |

## Decisão de processo: teste em raid substituído por prova de código (2026-10-21)

A spec funcional e a spec técnica exigiam um teste prático em raid (host falando vs. convidado falando perto de um bot) antes do `/code-mod`. Durante a revisão desta sessão, a causa raiz foi confirmada por **evidência estrutural direta** mais forte do que a disponível quando a spec técnica foi escrita: `Fika.Core/Main/GameMode/ClientGameController.cs` **não implementa** `IBotGame` em lugar nenhum — só `HostGameController : BaseGameController, IBotGame` implementa. Isso significa que `Singleton<IBotGame>.Instantiated` (o guard em `Core/VoipController.cs:294`) é **sempre `false`** na máquina de um convidado, então todo o bloco de notificação de bots (`ProcessVoiceFrame` → `TriggerBotVoiceEvent` → `BotEventHandler.PlaySound`/`ForceBotResponsesInRadius`) nunca executa pra ele — sem log, sem erro, 100% silencioso, sem depender de nenhum fator de ambiente/timing que um teste em raid único poderia não cobrir.

O usuário, de posse dessa prova, decidiu prosseguir direto pro `/code-mod` em vez de fazer o teste prático primeiro. O teste em jogo real (host falando, convidado falando, múltiplos convidados, `Bot Speech Debug Volume = 0%`) continua pendente e recomendado — ver checklist da spec técnica — mas como validação pós-build, não como gate pré-build.

## Mudanças posteriores

(vazio inicialmente — preenchido por `/apply-code-review`)

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-21 | Build concluído via `/code-mod` em `modded-V4/`. Teste em raid substituído por prova de código (ver seção acima, decisão do usuário). Build local (`dotnet build`) com 0 erros/0 avisos. Teste em jogo real e compilação/instalação final (`/compile-mod` ou cópia manual) ainda pendentes. |
