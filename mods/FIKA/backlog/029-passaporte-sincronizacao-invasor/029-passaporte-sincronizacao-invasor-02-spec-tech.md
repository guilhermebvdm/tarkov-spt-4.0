# 029 — Barreira de registro do invasor no handshake de entrada · Spec Técnica
> **Nota 2026-11-17:** o fork `modded-V4-teste-sync` citado neste documento foi migrado inteiro para `modded-V4/` (Fika.Core 2.10.6) e pode ser apagado. Onde o texto diz `modded-V4-teste-sync`, leia `modded-V4`; frases como "não aplicado no `modded-V4`" descrevem o estado da época.

**Mod:** FIKA
**Fork:** `mods/FIKA/modded-V4-teste-sync/` (cópia byte a byte do `modded-V4` em `ee748934`)
**Spec funcional:** [029-passaporte-sincronizacao-invasor-01-spec.md](029-passaporte-sincronizacao-invasor-01-spec.md)
**Criado:** 2026-10-22

> Este item não patcheia código do EFT: toda a mudança é no próprio `Fika.Core` do fork (fonte 🥇 FIKA na hierarquia de evidência). As referências abaixo apontam para `mods/FIKA/modded-V4-teste-sync/Fika-Plugin/Fika.Core/` (abreviado `Fika.Core/`), conferidas por leitura nesta sessão.

## 0. Causa raiz confirmada no código

| # | Fato | Evidência |
|---|---|---|
| 1 | O cliente envia o "existo" (`SendCharacterPacket`) cedo, dentro de `CreateLocalPlayer`, e só quando não é reconexão | `Fika.Core/Main/GameMode/CoopGame.cs:246-269` |
| 2 | O host não registra na hora: `SendCharacterPacket.Execute` → `CoopHandler.QueueProfile` → `_spawnQueue`, consumido um por frame só com `ShouldSync`, e `SpawnPlayer` carrega bundles de forma assíncrona antes de `SpawnObservedPlayer` | `Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs:34-43`; `Main/Components/CoopHandler.cs:199-204`, `:335-348`, `:383-426` |
| 3 | O registro completo no host só termina no fim de `SpawnPlayer`: `Players.Add` + flush da fila do 016 (`:497-519`), `InitObservedPlayer` (`:547`), `SpawnHandsController` (`:552-562`) e `_queuedPlayers.Remove` (fim de `SpawnPlayer`) | `Main/Components/CoopHandler.cs:348-381`, `:428-564` |
| 4 | O handshake do cliente (`WaitForOtherPlayersToLoad`) só conta humanos que **ele** enxerga e o contador de prontos do host; envia o `InformationPacket` final com `RemoteNetId` e **não espera resposta** | `Main/GameMode/ClientGameController.cs:88-130` |
| 5 | O host ignora o `RemoteNetId` se o jogador ainda não estiver em `Players` (o único efeito é `peer.Player`, que não é lido em lugar nenhum) | `Networking/FikaServer.Callbacks.cs:877-880`; `Networking/LiteNetLib/NetPeer.cs:38` |
| 6 | Tudo isso roda dentro de `CoopGame.InitPlayer` → `vmethod_1` → `StartBotSystemsAndCountdown`, antes de `gameWorld.OnGameStarted()` e antes de o jogador ter controle | `Main/GameMode/CoopGame.cs:604-607`; `Main/GameMode/ClientGameController.cs:500-537`; `Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:217-223` |
| 7 | O `Fika.Core.dll` de host e cliente precisa ser **idêntico byte a byte**: `FikaPlugin.Crc32` é o CRC32C do arquivo do plugin `com.fika.core`, e o `RaidJoin` recusa CRC diferente | `Main/Utils/FikaModHandler.cs:39-56`; `Main/Utils/FikaBackendUtils.cs:227-231` |

Conclusão: falta no protocolo uma resposta do host que diga "já te registrei por completo". O ponto natural para esperá-la é o fim do `WaitForOtherPlayersToLoad` do cliente, que ainda está na tela de carregamento.

## 1. Estratégia

Modificação direta do fork (sem Harmony):

1. **Pacote novo `PlayerRegistrationPacket`** (`INetSerializable`, 5 bytes fixos): o cliente o envia como pergunta (`NetId` do próprio personagem); o host responde ao mesmo peer com `IsRegistered`.
2. **Host:** `CoopHandler.IsPlayerFullyRegistered(netId)` = `Players.ContainsKey(netId) && !_queuedPlayers.Contains(netId)` (fato 3). O handler responde sempre, mesmo com "não".
3. **Cliente:** no fim de `ClientGameController.WaitForOtherPlayersToLoad`, depois do `InformationPacket` final, `WaitForHostRegistration()` repete a pergunta a cada 1 s (checando a cada 100 ms) até a confirmação, com texto de status na tela de carregamento. Aos 60 s registra erro e mostra uma notificação, repetida a cada 30 s, e **continua esperando**: nenhuma exceção é lançada (PA-01-01 — `method_49` é aguardado sem `try/catch` em `EFT/TarkovApplication.cs:2626-2629`, então uma exceção não tem saída provada; as demais esperas de carga do Fika também não têm timeout, `ClientGameController.cs:74-80`, `:99-103`, `:119-123`, `:157-164`).
4. **Proteção de spawn (026):** o temporizador de segurança `ActivationFallbackSeconds` sobe de 15 s para 90 s, para não disparar durante a barreira (registrado como `026-...-06-fix-03`).

**Alternativas descartadas:**
- *Acrescentar um campo ao `InformationPacket`*: o layout tem campos condicionais (`HostReady` ⇒ 3 campos extras, `InformationPacket.cs:23-55`) e o pacote é usado em 4 fluxos diferentes; um tipo novo e isolado é menos arriscado (AP-11, mecanismo 3).
- *O host atrasar a resposta ao `InformationPacket`*: o host responde em broadcast com um contador global (`FikaServer.Callbacks.cs:850-882`), sem estado por peer; segurar a resposta para um peer afetaria os outros.
- *Bloqueio de ações dentro do jogo* (escopo original do item): ver Histórico da spec funcional.

## 2. Pontos de alteração

Nenhum patch em código do EFT. Contexto de lifecycle do EFT usado como referência: `GameWorld.OnGameStarted()` (`EFT/GameWorld.cs:2584`, segundo a skill `spt-mod-best-practices` §2) é chamado depois que `InitPlayer` retorna (fato 6).

| Alvo (fork) | Tipo | Motivo |
|---|---|---|
| `Fika.Core/Main/GameMode/ClientGameController.cs:88-130` (`WaitForOtherPlayersToLoad`) | MODIFICAR (override existente) | Chamar `WaitForHostRegistration` depois do `InformationPacket` final (`:125-129`) |
| `Fika.Core/Networking/FikaServer.Callbacks.cs` | ADICIONAR handler | Responder à pergunta com o estado de registro |
| `Fika.Core/Networking/FikaClient.Callbacks.cs` | ADICIONAR handler | Guardar a confirmação |
| `Fika.Core/Networking/FikaServer.cs:439` / `FikaClient.cs:260` | ADICIONAR `RegisterPacket` | Ao lado do `InformationPacket` |
| `Fika.Core/Main/Components/CoopHandler.cs:104` (`_queuedPlayers`) | ADICIONAR método público | Consulta "registrado por completo" |
| `Fika.Core/Main/Components/SpawnProtectionController.cs:23` | MODIFICAR constante | 15 s → 90 s (026 Fix 03) |

## 3. Novas propriedades F12 (BepInEx)

Nenhuma. Timeout (60 s) e intervalos são constantes: o valor só faz sentido em lockstep (host e cliente com o mesmo DLL) e não deve ser ajustado pelo jogador.

## 4. Arquivos do mod

| Arquivo (`Fika-Plugin/Fika.Core/…`) | Ação | Resumo |
|---|---|---|
| `Networking/Packets/Backend/PlayerRegistrationPacket.cs` | CRIAR | Pacote pergunta/resposta da barreira |
| `Networking/FikaClient.cs` | MODIFICAR | `RegisterPacket<PlayerRegistrationPacket>`, campo `_confirmedRegistrationNetId` e `IsRegistrationConfirmed(int)` |
| `Networking/FikaClient.Callbacks.cs` | MODIFICAR | `OnPlayerRegistrationPacketReceived` |
| `Networking/FikaServer.cs` | MODIFICAR | `RegisterPacket<PlayerRegistrationPacket, NetPeer>` |
| `Networking/FikaServer.Callbacks.cs` | MODIFICAR | `OnPlayerRegistrationPacketReceived(packet, peer)` responde via `SendDataToPeer` |
| `Main/Components/CoopHandler.cs` | MODIFICAR | `public bool IsPlayerFullyRegistered(int netId)` (API **aditiva**; nada existente muda) |
| `Main/GameMode/ClientGameController.cs` | MODIFICAR | `WaitForHostRegistration()` + chamada no fim de `WaitForOtherPlayersToLoad` |
| `Main/Components/SpawnProtectionController.cs` | MODIFICAR | `ActivationFallbackSeconds` 15 → 90 |
| `FikaPlugin.cs` + `Fika.Core.csproj` | MODIFICAR | Versão `2.8.1` → `2.9.0` (minor: protocolo novo; distingue o fork de teste do V4) |
| `mods/FIKA/backlog/026-godmode-temporario-spawn-invasor/026-…-06-fix-03.md` | CRIAR | Registro do ajuste do fallback (template `fix.md.tmpl`) |

## 5. Stubs de código

```csharp
// Fika-Plugin/Fika.Core/Networking/Packets/Backend/PlayerRegistrationPacket.cs
// (LiteNetLib vem dos global usings: Fika.Core/GlobalUsings.cs:1-3)
namespace Fika.Core.Networking.Packets.Backend;

/// <summary>
/// ref: item 029 — barreira de registro do handshake de entrada. Cliente → host: pergunta
/// (só <see cref="NetId"/>). Host → cliente: resposta com <see cref="IsRegistered"/>.
/// </summary>
public struct PlayerRegistrationPacket : INetSerializable
{
    public int NetId;
    public bool IsRegistered;

    /// <summary>Não serializado. False se o corpo veio truncado (AP-11).</summary>
    public bool Valid;

    public readonly void Serialize(NetDataWriter writer)
    {
        writer.Put(NetId);
        writer.Put(IsRegistered);
    }

    public void Deserialize(NetDataReader reader)
    {
        // ref: Networking/LiteNetLib/Utils/NetDataReader.cs:868,888 (TryGetBool/TryGetInt)
        Valid = reader.TryGetInt(out NetId) & reader.TryGetBool(out IsRegistered);
    }
}
```

```csharp
// Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs (método novo)
/// <summary>
/// ref: item 029 — true só quando SpawnPlayer terminou por completo pra este netId: está em
/// Players (Players.Add + flush da fila do 016, :497-519) e saiu de _queuedPlayers (fim de
/// SpawnPlayer, depois de InitObservedPlayer e SpawnHandsController, :547-562).
/// </summary>
public bool IsPlayerFullyRegistered(int netId)
{
    return Players.ContainsKey(netId) && !_queuedPlayers.Contains(netId);
}
```

```csharp
// Fika-Plugin/Fika.Core/Networking/FikaServer.cs, junto de :439
RegisterPacket<PlayerRegistrationPacket, NetPeer>(OnPlayerRegistrationPacketReceived);

// Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs
private void OnPlayerRegistrationPacketReceived(PlayerRegistrationPacket packet, NetPeer peer)
{
    try
    {
        if (!packet.Valid)
        {
            return;
        }

        // ref: item 029 — sempre responde, inclusive "ainda não" (nunca silêncio).
        var response = new PlayerRegistrationPacket
        {
            NetId = packet.NetId,
            IsRegistered = _coopHandler != null && _coopHandler.IsPlayerFullyRegistered(packet.NetId)
        };
        // ref: Networking/FikaServer.cs:825 (SendDataToPeer)
        SendDataToPeer(ref response, DeliveryMethod.ReliableOrdered, peer);
    }
    catch (Exception ex)
    {
        _logger.LogError($"OnPlayerRegistrationPacketReceived: {ex}");
    }
}
```

```csharp
// Fika-Plugin/Fika.Core/Networking/FikaClient.cs, junto de :260
RegisterPacket<PlayerRegistrationPacket>(OnPlayerRegistrationPacketReceived);

// campo de instância — FikaClient é criado por raid (Networking/NetManagerUtils.cs:55) e
// destruído no teardown do GameWorld (Main/ClientClasses/FikaClientGameWorld.cs:126).
private int _confirmedRegistrationNetId = -1;

internal bool IsRegistrationConfirmed(int netId)
{
    return _confirmedRegistrationNetId == netId;
}

// Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs
private void OnPlayerRegistrationPacketReceived(PlayerRegistrationPacket packet)
{
    try
    {
        if (packet.Valid && packet.IsRegistered)
        {
            _confirmedRegistrationNetId = packet.NetId;
        }
    }
    catch (Exception ex)
    {
        _logger.LogError($"OnPlayerRegistrationPacketReceived: {ex}");
    }
}
```

```csharp
// Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs
// (usings novos: System.Diagnostics, Fika.Core.Networking.Packets.Backend já usado)
private const float HostRegistrationAlarmSeconds = 60f;
private const float HostRegistrationAlarmRepeatSeconds = 30f;
private const float HostRegistrationQueryIntervalSeconds = 1f;
private const int HostRegistrationCheckDelayMs = 100;

public override async Task WaitForOtherPlayersToLoad()
{
    // ... corpo atual inalterado até o envio do finalPacket (:125-129) ...
    client.SendData(ref finalPacket, DeliveryMethod.ReliableOrdered);

    // ref: item 029 — só sai do carregamento quando o host confirmar o registro completo.
    await WaitForHostRegistration(client);
}

private async Task WaitForHostRegistration(FikaClient client)
{
    if (FikaBackendUtils.IsSpectator || _localPlayer == null)
    {
        return;
    }

    var netId = _localPlayer.NetId;
    var query = new PlayerRegistrationPacket { NetId = netId };
    var stopwatch = Stopwatch.StartNew();
    var nextQueryAt = 0f;
    var nextLogAt = 5f;
    var nextAlarmAt = HostRegistrationAlarmSeconds;

    while (!client.IsRegistrationConfirmed(netId))
    {
        var elapsed = (float)stopwatch.Elapsed.TotalSeconds;

        // ref: PA-01-01 — sem exceção e sem liberar: avisa e continua esperando.
        if (elapsed >= nextAlarmAt)
        {
            Logger.LogError($"[Item029] Host ainda não confirmou o registro do netId {netId} após {elapsed:F0}s — continuando a esperar.");
            NotificationManagerClass.DisplayWarningNotification("O host ainda não confirmou a sua entrada na partida. Aguardando... (se não resolver, saia e entre de novo)");
            nextAlarmAt += HostRegistrationAlarmRepeatSeconds;
        }

        if (elapsed >= nextQueryAt)
        {
            client.SendData(ref query, DeliveryMethod.ReliableOrdered);
            nextQueryAt = elapsed + HostRegistrationQueryIntervalSeconds;
        }

        if (elapsed >= nextLogAt)
        {
            Logger.LogWarning($"[Item029] Aguardando o host registrar o netId {netId} há {elapsed:F0}s...");
            nextLogAt += 5f;
        }

        _abstractGame.SetMatchmakerStatus(LocaleUtils.UI_FINISHING_RAID_INIT.Localized(), Math.Min(elapsed / HostRegistrationAlarmSeconds, 1f));
        await Task.Delay(HostRegistrationCheckDelayMs);
    }

    Logger.LogInfo($"[Item029] Host confirmou o registro do netId {netId} após {stopwatch.Elapsed.TotalSeconds:F1}s.");
}
```

```csharp
// Fika-Plugin/Fika.Core/Main/Components/SpawnProtectionController.cs:23
// ref: item 026 Fix 03 / item 029 — a barreira de registro (até 60 s) fica entre o Init e o
// OnGameStarted; 15 s disparava o fallback no meio do carregamento (log da raid 7ACIPL:
// "17.4s após o Init").
private const float ActivationFallbackSeconds = 90f;
```

## 6. Fluxo de dados

```
CLIENTE (invasor)                                   HOST
CoopGame.CreateLocalPlayer
  └─ SendCharacterPacket  (CoopGame.cs:246-269) ──▶ SendCharacterPacket.Execute → QueueProfile (_queuedPlayers += netId)
                                                      └─ Update: SpawnPlayer (bundles assíncronos)
CoopGame.vmethod_1 → StartBotSystemsAndCountdown       └─ SpawnObservedPlayer: Players.Add + flush 016
  └─ WaitForOtherPlayersToLoad                            + InitObservedPlayer + SpawnHandsController
       ├─ InformationPacket(ReadyPlayers=1)            └─ fim de SpawnPlayer: _queuedPlayers -= netId
       ├─ espera ReadyClients
       ├─ InformationPacket(RemoteNetId)
       └─ [NOVO] WaitForHostRegistration
            loop: PlayerRegistrationPacket(netId) ──▶ OnPlayerRegistrationPacketReceived
                                                       IsPlayerFullyRegistered(netId)?
                  ◀── PlayerRegistrationPacket(netId, IsRegistered) (SendDataToPeer)
            IsRegistered=true → sai do loop
TarkovApplication_LocalGameCreator_Patch: InitPlayer retorna → gameWorld.OnGameStarted() → SpawnProtection.Activate()
→ jogador ganha controle (proceed/inventário já encontram o jogador no host)
```

Tudo roda na main thread: callbacks de pacote saem do `PollEvents` do LiteNetLib e as continuações de `await Task.Delay` do controller usam o contexto de sincronização da Unity, mesmo padrão dos loops já existentes em `ClientGameController.cs:99-123`.

## 7. Riscos e dependências

- **Reconexão (009/028):** `CoopGame.cs:246` não reenvia `SendCharacterPacket` quando `IsReconnect`. A barreira assume que o host ainda tem o personagem em `Players` com o mesmo `NetId` (o item 028 diz que o servidor devolve o `NetId` cacheado). **Se o host não tiver, a reconexão passa a falhar por timeout em vez de entrar quebrada.** Teste T4 obrigatório.
- **Espera sem teto (PA-01-01):** se o host nunca registrar o jogador, o cliente fica na carga com o aviso repetido, e a saída é o alt-F4, como nas outras esperas de carga do Fika. Escolhido em vez de lançar exceção porque o caminho de exceção de `method_49` não tem tratamento provado (`EFT/TarkovApplication.cs:2626-2629`).
- **Item 026:** sem o ajuste de 15 → 90 s, a barreira faria o fallback disparar durante o carregamento com mais frequência e o MegaMod capturaria o `DamageCoeff = 0` da proteção (cenário do Fix 02). **Risco residual aceito (PA-01-02):** uma barreira acima de 90 s (caso já anormal, com aviso de erro na tela) ainda dispara o fallback.
- **`_queuedPlayers` sem limpeza no retorno de perfil duplicado** (`CoopHandler.cs:313-321` retorna sem `Remove`): para esse `netId` a barreira responde "não" para sempre e o cliente sai por timeout. É o comportamento desejado (spec: registro que falha ⇒ erro de 60 s), mas fica documentado.
- **Fila do 016 não limpa por desconexão** (`FikaServer.cs:606-615` só limpa no fim da raid): fora do escopo, item 030.
- **Normal start:** o host só libera os clientes quando `AmountOfHumans` atinge o esperado (`HostGameController.cs:476-525`); nesse ponto os personagens já passaram por `SpawnObservedPlayer`. A barreira deve passar na primeira resposta (≈ 1 RTT + até 100 ms). Medir no teste T3.
- **Mods externos:** nenhum mod do repo faz `RegisterPacket` com o mesmo tipo; colisão de hash checada por `node scripts/check-packet-hashes.js` (checklist). A API pública só ganha membros (`IsPlayerFullyRegistered`, `IsRegistrationConfirmed` é `internal`); nada é renomeado nem removido.
- **Lockstep:** host, convidados e headless precisam do mesmo `Fika.Core.dll`; o `FikaServer.dll` (servidor SPT) não muda neste item.

## 8. Checklist de implementação

- [x] 1. Criar `PlayerRegistrationPacket.cs` (§5).
- [x] 2. Registrar o pacote em `FikaServer.cs` e `FikaClient.cs` ao lado do `InformationPacket`.
- [x] 3. Adicionar `CoopHandler.IsPlayerFullyRegistered`.
- [x] 4. Handler do host em `FikaServer.Callbacks.cs`.
- [x] 5. Campo, `IsRegistrationConfirmed` e handler do cliente.
- [x] 6. `WaitForHostRegistration` + chamada no fim de `ClientGameController.WaitForOtherPlayersToLoad`.
- [x] 7. `SpawnProtectionController.ActivationFallbackSeconds` 15 → 90 e criar `026-…-06-fix-03.md`.
- [x] 8. Versão 2.8.1 → 2.9.0 em `FikaPlugin.cs` e `Fika.Core.csproj`.
- [x] 9. `node scripts/check-packet-hashes.js` sem colisão.
- [x] 10. `/compile-mod FIKA --src modded-V4-teste-sync` (0 erros; guardar antes uma cópia do `Fika.Core.dll` 2.8.1 de `mods/FIKA/builds/client/`).
- [ ] 11. Testes em raid (todos com o mesmo DLL 2.9.0 em host e convidado):
  - **T1** invasão com host sob carga de bots: log do cliente com `[Item029] Host confirmou o registro ... após X s` antes do início do jogo; zero `Could not find player with id` / reset-não-encontrou / `Operation conversion failed` no host.
  - **T2** depois de entrar: arma na mão sem ação; mover arma ↔ mochila e lootar 5 itens; inventário igual nos dois logs.
  - **T3** início normal de raid com convidado: confirmação na primeira resposta; tempo de entrada sem diferença perceptível.
  - **T4** reconexão (009/028): entra normalmente, confirmação imediata.
  - **T5** alarme (PA-01-04): build local temporário do host com `IsRegistered = false` fixo no handler (não versionado, revertido logo depois) → aos 60 s `[Item029] Host ainda não confirmou` + notificação, repetidos a cada 30 s; cliente continua na carga; nenhuma exceção nos dois logs; alt-F4 encerra limpo.
  - **T6** raid1 → sair → raid2 invadindo de novo: barreira recomeça (novo log de confirmação), sem estado herdado.
  - **T7** proteção de spawn: `Proteção ativada` só depois do início do jogo, sem `Activate() não foi chamado a tempo`.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid — AP-01 | ✅ | Sem estado estático novo. O estado do cliente é campo de instância do `FikaClient`, criado por raid (`NetManagerUtils.cs:55`) e destruído no teardown do `GameWorld` (`FikaClientGameWorld.cs:126`); o host consulta `CoopHandler` da raid. Nenhuma assinatura de evento nova. |
| 2 | Filtro MainPlayer/Fika — AP-02 | ✅ | A barreira usa `_localPlayer` do `ClientGameController` (`BaseGameController.cs:134-143`) e só roda no cliente (o override do host é `HostGameController.WaitForOtherPlayersToLoad`, intocado). O host responde por `NetId` explícito, nunca pelo jogador local. Espectador sai antes (`FikaBackendUtils.IsSpectator`, `FikaBackendUtils.cs:79`). |
| 3 | Alvos virtuais/ofuscados — AP-03 | ✅ | Nenhum patch Harmony. `WaitForOtherPlayersToLoad` é abstrato em `BaseGameController.cs:301` com só dois overrides (`ClientGameController.cs:88`, `HostGameController.cs:476`); só o do cliente muda. |
| 4 | API canônica — AP-04 | N/A | Não altera estado do EFT; usa os caminhos do próprio Fika (`SetMatchmakerStatus`, `CoopGame.cs:190`; `SendData`/`SendDataToPeer`). |
| 5 | Estado entre raids | ✅ | Ver check 1; teste T6. Timeout e saída da raid no teste T5. |
| 6 | ConfigEntry — AP-05 | N/A | Nenhuma `ConfigEntry` nova (§3). |
| 7 | Reentry — AP-07 | N/A | Nada reinvoca método patcheado. |
| 8 | Estado stale — AP-08 | ✅ | A confirmação é por `NetId` (`IsRegistrationConfirmed(netId)`), então a resposta de outro jogador ou de outra conexão não libera a barreira; o `FikaClient` é novo a cada raid. |
| 9 | Patch-points reconfirmados — AP-09 | ✅ | Nenhum ponto no Assembly do EFT. Todas as linhas do fork da §0/§2 foram lidas nesta sessão no `modded-V4-teste-sync` (cópia verificada com `diff -rq`). |
| 10 | Skill EFT — AP-10 | N/A | Não usa skill do EFT. |
| 11 | Pacote FIKA próprio — AP-11 | ✅ com exceção justificada | `TryGet*` + flag `Valid` (§5), checada antes de processar nos dois handlers. Airbag `try/catch` nos dois callbacks (sem throttle: no máximo 1 pacote/s por convidado durante ≤ 60 s). Envio só na main thread (§6). Registro junto dos pacotes do core, refeito a cada `FikaClient`/`FikaServer` novo; zero `UnregisterPacket`. Tipo novo, então não há mudança de layout de tipo existente. **Exceção:** sem envelope de comprimento — é pacote do próprio `Fika.Core` (nenhum pacote do core usa envelope, ex.: `ProceedResponsePacket.cs`, `InformationPacket.cs`), tem 5 bytes fixos e lê com `TryGet*`, e o lockstep é garantido pelo CRC32C do DLL no join (`FikaBackendUtils.cs:227-231`). Colisão de hash: checklist item 9. |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-22 | Spec técnica criada via `/create-technical-spec` (escopo pós-reescopo: barreira de registro no handshake). |
| 2026-10-22 | Review 01 aplicada: PA-01-01 (sem exceção; alarme aos 60 s e espera contínua), PA-01-02 (risco residual do fallback registrado), PA-01-04 (T5 concreto). |
