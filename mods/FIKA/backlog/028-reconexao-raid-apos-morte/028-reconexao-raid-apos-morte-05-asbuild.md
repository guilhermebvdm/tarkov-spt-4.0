# 028 — Reconectar numa raid onde já morreu bugra bots e deixa jogador invisível · As-Built

**Mod:** FIKA
**Spec funcional:** [028-reconexao-raid-apos-morte-01-spec.md](028-reconexao-raid-apos-morte-01-spec.md)
**Spec técnica:** [028-reconexao-raid-apos-morte-02-spec-tech.md](028-reconexao-raid-apos-morte-02-spec-tech.md)
**Última review técnica:** [028-reconexao-raid-apos-morte-03-spec-tech-review-01.md](028-reconexao-raid-apos-morte-03-spec-tech-review-01.md)
**Build inicial:** 2026-10-19

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod`.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs` | Novo `HashSet<string> DeadProfilesThisRaid`; novo handler `OnTrackedPlayerDead` assinado em `SpawnObservedPlayer` (via `otherPlayer.OnPlayerDead +=`); `SpawnPlayer`/`QueueProfile` ganham log `Warning` nos guards silenciosos de `AllPlayersEverExisted`. |
| MODIFICADO | `mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs` | `OnNetworkSettingsPacketReceived` rejeita a reconexão (via `peer.Disconnect(byte[])` com mensagem) quando `_coopHandler.DeadProfilesThisRaid.Contains(packet.ProfileId)`, antes de reusar o `NetId` cacheado. |
| MODIFICADO | `mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Networking/FikaClient.cs` | `OnPeerDisconnected` ganha branch pra `DisconnectReason.RemoteConnectionClose` com `AdditionalData` não vazio — mostra a mensagem de rejeição como aviso ao jogador. |
| MODIFICADO | `mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/FikaPlugin.cs` | `FikaVersion` `2.6.0` → `2.7.0` (minor — bloqueio de reconexão é comportamento novo visível). |
| MODIFICADO | `mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Fika.Core.csproj` | `<Version>` acompanha o bump acima. |

## PA-NN-MM resolvidos durante o build

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 (review técnica 01) | C — Erro de Lógica · 🔴 Bloqueador | Resolvido ANTES do build, direto na spec técnica (§0): sinal trocado de `ActiveHealthController.IsAlive` (falso positivo no Downed) pra `Player.OnPlayerDead` (só dispara na morte real). Código já nasceu refletindo essa correção. |
| PA-01-02 (review técnica 01) | A — Gap · 🟡 Importante | Resolvido antes do build: mecanismo de mensagem movido pra `FikaClient.OnPeerDisconnected` (não `MainMenuUIScript.cs`), com `peer.Disconnect(byte[])` carregando a mensagem. |
| PA-01-03 (review técnica 01) | A — Gap · 🟢 Menor | Resolvido antes do build: stub de `QueueProfile` adicionado à spec e implementado. |

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-19 | Build concluído via `/code-mod` — `Fika.Core` v2.7.0 (fork `modded-V4`). Build local `dotnet build -c Release`: 0 erros. Validação in-game (bloqueio de reconexão pós-morte, não-regressão do item 009, mensagem de rejeição exibida corretamente) pendente. |
