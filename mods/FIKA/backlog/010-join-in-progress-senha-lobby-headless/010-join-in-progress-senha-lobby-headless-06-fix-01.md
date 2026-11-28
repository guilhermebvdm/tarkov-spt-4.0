# 010 — Fix 01 · Voltar à mesma raid pela lista de jogadores online entra como invasão, não como reconexão
> **Nota 2026-11-17:** o fork `modded-V4-teste-sync` citado neste documento foi migrado inteiro para `modded-V4/` (Fika.Core 2.10.6) e pode ser apagado. Onde o texto diz `modded-V4-teste-sync`, leia `modded-V4`; frases como "não aplicado no `modded-V4`" descrevem o estado da época.

**Mod:** FIKA
**Fork:** `modded-V4-teste-sync` (2.10.3). Não aplicado no `modded-V4`.
**Item raiz:** [010-join-in-progress-senha-lobby-headless-01-spec.md](010-join-in-progress-senha-lobby-headless-01-spec.md)
**Criado:** 2026-10-23
**Disparado por:** feedback in-raid — jogador que cai da raid (ou reinicia o jogo) e volta é teleportado de onde caiu para o ponto de spawn inicial. No fork `modded` antigo ele continuava de onde caiu.

## Contexto

Log do convidado Sivan (`LogOutput (25).log`, raid `PSGLRM`, fork 2.10.2):
- L3450: `SpawnPlayer: profile 6a92109dd3d81c06fc588ca7 já existe em AllPlayersEverExisted (NetId 13) — abortando spawn duplicado.` O host mandou ao Sivan o personagem **dele mesmo** que tinha ficado na raid, ou seja, era uma volta à mesma raid.
- Nenhuma linha de reconexão; L4278 `MatchingType: Client`; L4299 `SpawnPosition: ... InfiltrationPoint: Boiler Tanks` (spawn novo).
- O mesmo NetId 13 foi reaproveitado (o servidor do host guarda o NetId por perfil, `FikaServer.Callbacks.cs:293-310`).

## Causa raiz

- O código que aplica a posição de reconexão é idêntico no `modded`, no `modded-V4` e no fork (`CoopGame.cs:274-279`, `:443`; `FikaClient.Callbacks.cs`, `ReconnectPosition`). Ele só roda se `FikaBackendUtils.IsReconnect` for `true`.
- O único ponto que liga essa flag é `MatchMakerUIScript.JoinMatch` (`UI/Custom/MatchMakerUIScript.cs:665`), que recebe `localPlayerInRaid` como `reconnect` (`:762-768`, `:823`): é reconexão quando o servidor diz que o perfil local ainda está na partida.
- O item 010 criou um **segundo caminho de entrada**, a lista de jogadores online do menu principal (`UI/Custom/MainMenuUIScript.cs`). Esse caminho chama `FikaBackendUtils.JoinMatch` direto, passa `reconnect: false` ao pinger e **nunca** liga `IsReconnect`. Quem volta à própria raid clicando no nome do host nessa lista entra como **invasor novo**:
  1. o cliente cria um personagem novo a partir do perfil salvo e escolhe um ponto de spawn;
  2. o host já tem o personagem antigo (mesmo NetId) e descarta o perfil novo (`CoopHandler.SpawnPlayer`, guard de perfil duplicado);
  3. as posições do cliente passam a mover o personagem antigo do host: **teleporte para o ponto de spawn**;
  4. o inventário do host é o de antes da queda e o do cliente é o do perfil salvo: **inventários já começam diferentes**. Provável contribuição para as recusas de carregador do mesmo log (ops 2–17), junto com a manipulação do rig no chão.

Numa reconexão de verdade, o host devolve o personagem existente (perfil, saúde, posição) ao cliente (`FikaServer.Callbacks.cs:500-523`, `OwnCharacter`), e o cliente adota esse estado.

## Mudanças aplicadas

| Arquivo | Mudança |
|---|---|
| `modded-V4-teste-sync/Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs` | Novo `IsLocalProfileInMatch(matchId, location, side)`: consulta `FikaRequestHandler.LocationRaids` (o mesmo dado do MatchMaker: `LobbyEntry.Players`, preenchido em `FikaServer` `LocationController.HandleGetRaids`) e diz se o perfil local já está na partida. No clique de entrar: o resultado vai para o pinger (`AttemptToPingHost(knock, isReconnect)`) e para `FikaBackendUtils.IsReconnect`, este só depois do `RaidJoin` aceito, para não vazar num caminho de falha. Log `[Item010-Fix01]` quando detecta reconexão. Em erro na consulta, cai no comportamento anterior (invasão). |
| `.../Fika.Core/FikaPlugin.cs`, `Fika.Core.csproj` | Versão 2.10.2 → 2.10.3 |

**Build:** `Fika.Core.dll` 2.10.3 e `Fika.Headless.dll` 1.5.0, 0 erros (2026-10-23 21:13), cópia em `mods/FIKA/builds/fork-teste-sync-2.10.3/`.

**Jogador já morto nessa raid:** segue como reconexão e é recusado pelo host com mensagem (item 028, `DeadProfilesThisRaid`), igual ao MatchMaker.

## Checklist de validação (obrigatório antes de marcar o fix como entregue)

- [x] Compila via `/compile-mod` sem erros
- [ ] **In-raid:** convidado sai (alt-F4) no meio da raid e volta pela lista de jogadores online → log mostra `[Item010-Fix01] Perfil local já está na raid ... — entrando como reconexão`; ele volta **onde caiu**, com o mesmo inventário que tinha, sem teleporte e sem o aviso de "spawn duplicado"
- [ ] **In-raid:** a mesma volta pelo MatchMaker continua funcionando igual
- [ ] **In-raid:** invasão de verdade (perfil que nunca esteve na raid) pela lista continua como invasão
- [ ] **Fika/multiplayer:** com host jogador e com headless
- [ ] **raid1 → exit → raid2:** reconexão não "gruda": a próxima entrada normal não é tratada como reconexão
- [ ] **alt-F4 / morte / MIA:** morto tentando voltar recebe a recusa do item 028
- [ ] Memória do mod atualizada (`/update-memory`) com a lição do fix

## Histórico

| Data | Evento |
|---|---|
| 2026-10-23 | Fix criado e aplicado no fork `modded-V4-teste-sync` (2.10.3) |
