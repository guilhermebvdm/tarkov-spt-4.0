# 028 — Reconectar numa raid onde já morreu bugra bots e deixa jogador invisível · Spec Técnica

**Mod:** FIKA
**Spec funcional:** [028-reconexao-raid-apos-morte-01-spec.md](028-reconexao-raid-apos-morte-01-spec.md)
**Criado:** 2026-10-19

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT deve citar `arquivo.cs:linha`. Este item é majoritariamente sobre código PRÓPRIO do FIKA (`Fika.Core`), não patches no Assembly — citação ao Assembly aparece só onde o evento nativo `Player.OnPlayerDead` é consultado/assinado.

## 0. Causa raiz completa (cadeia confirmada por leitura de código)

1. **Servidor devolve o MESMO `NetId` pro profile reconectando.** `FikaServer.cs:141` (`_cachedConnections`, `Dictionary<string, int>` ProfileId→NetId) é consultado em `OnNetworkSettingsPacketReceived` ([`FikaServer.Callbacks.cs:292-296`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs)): se o `ProfileId` já foi visto nesta sessão de raid, reusa o `NetId` cacheado em vez de chamar `PopNetId()`. **Nunca é invalidado em morte ou desconexão** — nenhuma chamada a `_cachedConnections.Remove` existe no arquivo.
2. **Esse NetId continua "ocupado" por causa do corpo.** `CoopHandler.Players` ([`CoopHandler.cs:46`](../../modded-V4/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs), `Dictionary<int, FikaPlayer>` keyed por NetId) só é limpo em extração, despawn de bot ou teardown de raid/transit — nunca em morte. Quando `SpawnObservedPlayer` tenta `Players.Add(netId, otherPlayer)` ([`CoopHandler.cs:485-506`](../../modded-V4/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs)), o `ContainsKey` já é verdadeiro (entrada do corpo) — loga `"Trying to add {nickname} to list of players but it was already there!"` e **não adiciona** a entrada nova. Pior: `HumanPlayers.Add(otherPlayer)` ([`:508-511`](../../modded-V4/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs)) roda **incondicionalmente**, mesmo quando `Players.Add` falhou — o novo personagem fica numa lista mas nunca é o que `Players[netId]` resolve, explicando a invisibilidade (qualquer lookup por NetId acha o corpo antigo).
3. **Dois pontos adicionais de "já existe, desisto silenciosamente".** `CoopHandler.SpawnPlayer` ([`:307-313`](../../modded-V4/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs)) e `QueueProfile` ([`:383-389`](../../modded-V4/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs)) escaneiam `GameWorld.AllPlayersEverExisted` por QUALQUER jogador (vivo ou morto) com o mesmo `ProfileId` e fazem `return` sem logar nada — um guard existente, mas que silenciosamente aborta o respawn em vez de ser um gate de conexão com feedback.
4. **Itens "não encontrados" na sincronização de inventário.** Com `Players[netId]` ainda apontando pro corpo, pacotes de inventário da vida nova (`HandleInventoryPacket`, `FikaClient.cs`) tentam resolver itens que fisicamente se moveram pro container do corpo na morte — produz exatamente os erros observados em log real (`Could not find item with id: X`, `item X is not located at grid Y in item <rig antigo>... It's at grid Y in item <rig do corpo>`).
5. **"GameWorld was null!" (~198x) é ruído do carregamento, não parte da causa raiz.** `OnWorldPacketReceived` ([`FikaClient.Callbacks.cs:260-267`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs)) loga isso sempre que um `WorldPacket` do host chega antes do `GameWorld` local existir — acontece em QUALQUER conexão durante a janela de loading (host transmite em `SendRate` constante), não é específico deste bug. Removido da narrativa de causa — mantido só como contexto de log.
6. **Bloqueio client-side já existe, mas incompleto.** `MatchMakerUIScript.cs:762-771` computa `localPlayerDead` a partir de `LobbyEntry.Players[profileId]` (`Dictionary<string, bool>`, populado pelo backend). `MatchMakerUIScript.cs:927-944` desabilita o botão de entrada com tooltip `UI_CANNOT_REJOIN_RAID_DIED` quando `localPlayerDead == true`. **Esse sinal nunca chega em `MainMenuUIScript.cs`** (fluxo de invasão pela lista de jogadores online/presença de amigos, `SetupPlayers`, [`MainMenuUIScript.cs:216-370`](../../modded-V4/Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs)) — zero checagem antes de chamar `FikaBackendUtils.JoinMatch`.
7. **Backend HTTP (`/fika/raid/join`) também não enforce nada.** `references/fika-server/FikaServer/Controllers/RaidController.cs:68-81` (`HandleRaidJoin`) devolve info de conexão (ServerGuid/IPs/CRC32/RaidCode) sem checar `FikaPlayer.IsDead` (rastreado em `references/fika-server/FikaServer/Services/MatchService.cs:353-364`, `SetPlayerDead`). **`references/fika-server` é só referência de leitura** (não existe fork editável deste componente em `mods/`) — não é alvo deste item; mesma limitação que o item 010 já aceitou pro bypass de senha (fixo só na camada de conexão P2P, não na API HTTP).

**Conclusão de design:** o único ponto **editável neste repo** onde dá pra interceptar a reconexão ANTES do estado quebrar é o handshake do host em `Fika.Core` (`FikaServer.OnConnectionRequest`/`OnNetworkSettingsPacketReceived`) — mesma camada que o item 010 usou pro fix real do bypass de senha. UI (ambos os caminhos) ganha feedback claro; o host ganha a rejeição de fato.

**Correção pós-review (PA-01-01, 🔴 bloqueador):** a primeira versão desta spec usava `ActiveHealthController.IsAlive == false` como sinal de "já morreu nesta raid". **Isso está errado** — `IsAlive` também vai a `false` no estado **Downed** (caído, revivível), que é revertido por um aliado reanimando o jogador. Evidência direta no próprio repositório: `ObservedPlayer.cs:1289` (`NetworkHealthController.IsAlive = !Downed;`), comentário em `VisceralCombat/.../RagdollHelperClass.cs:41` ("FIKA temporarily sets IsAlive = false, but the player can be revived"), `PlayerLives/.../Revival.Revive.cs:60` (restaura `IsAlive = true` ao reviver), e um comentário já existente em `TRL-ImmersiveCombatMedicine/.../TraumaLegsConsumer.cs:202` alertando exatamente sobre essa confusão em outro mod deste repo. Usar `IsAlive` bloquearia reconexão de um jogador que só caiu e desconectou — regressão pior que o bug original.

**Sinal correto: `Player.OnPlayerDead`.** `Player.cs:25506` declara `public event GDelegate70 OnPlayerDead;`, invocado em `Player.cs:30551-30552` (`this.OnPlayerDead?.Invoke(this, LastAggressor, LastDamageInfo, LastBodyPart);`) dentro do método nativo `OnDead` — que só roda na morte DE VEZ (nunca no Downed). Confirmado como o sinal certo porque é exatamente o que já aciona o fluxo real de "morreu" no próprio FIKA: `FikaPlayer.OnDead` (override, [`FikaPlayer.cs:~1708-1716`](../../modded-V4/Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs)) → se `IsYourPlayer`, `LocalPlayerDied()` ([`FikaPlayer.cs:1790-1797`](../../modded-V4/Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs)) → `FikaRequestHandler.PlayerDied(request)` → HTTP `/fika/update/playerdied` → `MatchService.SetPlayerDead` no backend — a MESMA fonte de verdade que já alimenta `LobbyEntry.Players`/`localPlayerDead`, usada com sucesso pelo MatchMaker. O padrão de assinar `OnPlayerDead` já existe neste mod como exemplo (`DebugUI.cs:219`, `player.OnPlayerDead += PlayerDied;`, fins de debug).

## 1. Estratégia

Sem patch no Assembly do EFT — este item modifica exclusivamente código próprio do `Fika.Core`. Três frentes, em ordem de prioridade (a 1ª é obrigatória; 2ª e 3ª são defesa em profundidade):

1. **Rastreio de morte real por profile** (`CoopHandler`): novo `HashSet<string> DeadProfilesThisRaid`, preenchido assinando `OnPlayerDead` de cada `FikaPlayer`/`ObservedPlayer` no momento em que `SpawnObservedPlayer` os cria. Vive e morre com o `CoopHandler` (recriado por raid, ver AP-01 em §9) — sem leak entre raids.
2. **Gate no handshake do host** (`FikaServer.Callbacks.cs:OnNetworkSettingsPacketReceived`): antes de reusar um `NetId` cacheado, checar `_coopHandler.DeadProfilesThisRaid.Contains(packet.ProfileId)`. Se verdadeiro: rejeitar a conexão (desconectar o peer com um motivo customizado) em vez de devolver o `NetId` reaproveitado.
3. **Feedback de UI em `FikaClient.cs`:** `OnPeerDisconnected` ([`FikaClient.cs:648-672`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaClient.cs#L648-L672)) já trata `DisconnectReason.ConnectionRejected`/`Timeout` com mensagens customizadas — estender com um branch pra `RemoteConnectionClose` com `AdditionalData` não vazio (correção pós-review PA-01-02; o caminho antigo citava `MainMenuUIScript.cs`, que não é onde o disconnect assíncrono chega).
4. **Logging defensivo em `CoopHandler`** (`SpawnPlayer`/`QueueProfile`/`SpawnObservedPlayer`): hoje dois dos três pontos abortam SEM logar nada. Adicionar um log de nível `Warning` nesses dois pontos — não muda comportamento, só torna o cenário (se escapar das frentes 1/2 por qualquer corrida) diagnosticável em vez de silencioso.

## 2. Pontos de patch

| Alvo | Tipo | Motivo |
|---|---|---|
| `CoopHandler.cs:468-512` (`SpawnObservedPlayer`) | Modificação direta | Assinar `otherPlayer.OnPlayerDead` e popular `DeadProfilesThisRaid` no momento da criação do jogador. |
| `FikaServer.Callbacks.cs:287-306` (`OnNetworkSettingsPacketReceived`) | Modificação direta (não é patch Harmony — método próprio do `Fika.Core`) | Rejeitar reconexão de profile já morto nesta raid (`DeadProfilesThisRaid.Contains`), antes de devolver o `NetId` reaproveitado. |
| `CoopHandler.cs:298-371` (`SpawnPlayer`) | Modificação direta | Logar `Warning` no guard silencioso de `AllPlayersEverExisted` (linha 307-313). |
| `CoopHandler.cs:373-...` (`QueueProfile`) | Modificação direta | Logar `Warning` no guard silencioso equivalente (linha 383-389). |
| `FikaClient.cs:648-672` (`OnPeerDisconnected`) | Modificação direta | Tratar `DisconnectReason.RemoteConnectionClose` com `AdditionalData` não vazio como mensagem clara (mesmo padrão do branch `ConnectionRejected` já existente). |
| [`Player.cs:25506/30551-30552`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs) (`OnPlayerDead`, evento nativo) | Leitura/assinatura apenas | Sinal nativo de morte real (não Downed) consultado por `SpawnObservedPlayer`. |

## 3. Novas propriedades F12 (BepInEx)

N/A — nenhuma `ConfigEntry` nova. O bloqueio é comportamento correto por padrão, sem opção de desligar (mesma filosofia do fix de senha do item 010).

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs` | MODIFICAR | `OnNetworkSettingsPacketReceived` ganha a checagem de "já morto" (`DeadProfilesThisRaid`) antes de reusar `NetId` cacheado; rejeita via disconnect customizado. |
| `modded-V4/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs` | MODIFICAR | Novo `HashSet<string> DeadProfilesThisRaid` + assinatura de `OnPlayerDead` em `SpawnObservedPlayer`; `SpawnPlayer`/`QueueProfile` ganham log `Warning` nos guards silenciosos existentes (sem mudança de comportamento). |
| `modded-V4/Fika-Plugin/Fika.Core/Networking/FikaClient.cs` | MODIFICAR | `OnPeerDisconnected` ganha branch pra `RemoteConnectionClose` com mensagem customizada. |
| `modded-V4/Fika-Plugin/Fika.Core/FikaPlugin.cs` | MODIFICAR | Bump de versão (patch ou minor, a decidir no `/compile-mod`). |
| `modded-V4/Fika-Plugin/Fika.Core/Fika.Core.csproj` | MODIFICAR | `<Version>` acompanha o bump acima. |

## 5. Stubs de código

```csharp
// modded-V4/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs
// Novo campo (junto de Players/HumanPlayers, linha ~46-50) + assinatura em SpawnObservedPlayer.

/// <summary>ProfileIds cujo OnPlayerDead nativo já disparou nesta raid (morte real, nunca Downed).</summary>
public HashSet<string> DeadProfilesThisRaid { get; } = new();

private void OnTrackedPlayerDead(Player player, IPlayer lastAggressor, DamageInfoStruct damageInfo, EBodyPart part)
{
    // ref: item 028 — Player.OnDead (Assembly-CSharp/EFT/Player.cs:30551-30552) só roda na
    // morte real; Downed (caído, revivível) não passa por aqui. Ver 02-spec-tech.md §0
    // (correção pós-review PA-01-01 — IsAlive teria dado falso positivo no Downed).
    DeadProfilesThisRaid.Add(player.ProfileId);
}

// Dentro de SpawnObservedPlayer, logo após "Players.Add(netId, otherPlayer);" (linha ~487):
otherPlayer.OnPlayerDead += OnTrackedPlayerDead;
```

```csharp
// modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs
// Dentro do método parcial existente OnNetworkSettingsPacketReceived (linha ~287).
// TODO confirmar: assinatura exata de NetPeer.Disconnect(byte[]) na versão do LiteNetLib
// usada por este fork (conferir antes de codar) — API padrão aceita um array de bytes
// opcional entregue ao outro lado como AdditionalData no DisconnectInfo.

private void OnNetworkSettingsPacketReceived(NetworkSettingsPacket packet, NetPeer peer)
{
#if DEBUG
    _logger.LogInfo($"Received connection from {packet.ProfileId}");
#endif
    int netId;
    if (_cachedConnections.TryGetValue(packet.ProfileId, out var cachedNetId))
    {
        // ref: item 028 — profile já conectou nesta sessão de raid. Antes de reusar o
        // NetId cacheado, confirmar que o personagem associado não morreu DE VEZ (Downed
        // não conta — ver DeadProfilesThisRaid em CoopHandler.cs).
        if (_coopHandler != null && _coopHandler.DeadProfilesThisRaid.Contains(packet.ProfileId))
        {
            _logger.LogWarning($"OnNetworkSettingsPacketReceived: profile {packet.ProfileId} já morreu nesta raid (NetId {cachedNetId}) — rejeitando reconexão.");
            var rejectionWriter = new NetDataWriter();
            rejectionWriter.Put("Você já morreu nesta raid — não é possível reconectar.");
            peer.Disconnect(rejectionWriter.Data); // TODO confirmar overload exato
            return;
        }

        netId = cachedNetId;
    }
    else
    {
        netId = PopNetId();
        _cachedConnections.Add(packet.ProfileId, netId);
    }

    NetworkSettingsPacket response = new()
    {
        SendRate = _sendRate,
        NetId = netId,
        AllowVOIP = AllowVOIP,
        StrictSync = StrictInventorySync
    };
    SendDataToPeer(ref response, DeliveryMethod.ReliableOrdered, peer);
}
```

```csharp
// modded-V4/Fika-Plugin/Fika.Core/Networking/FikaClient.cs — OnPeerDisconnected (linha ~648)
public void OnPeerDisconnected(NetPeer peer, DisconnectInfo disconnectInfo)
{
    _logger.LogInfo("[CLIENT] We disconnected because " + disconnectInfo.Reason);
    if (disconnectInfo.Reason is DisconnectReason.Timeout)
    {
        NotificationManagerClass.DisplayWarningNotification(LocaleUtils.LOST_CONNECTION.Localized());
        MyPlayer.PacketSender.DestroyThis();
        Destroy(this);
        Singleton<FikaClient>.Release(this);
    }

    if (disconnectInfo.Reason is DisconnectReason.ConnectionRejected)
    {
        var reason = disconnectInfo.AdditionalData.GetString();
        if (!string.IsNullOrEmpty(reason))
        {
            NotificationManagerClass.DisplayWarningNotification(reason);
            return;
        }

        _logger.LogError("OnPeerDisconnected: Rejected connection but no reason");
    }

    // ref: item 028 (PA-01-02) — peer.Disconnect(data) chamado DEPOIS do accept (ex.: rejeição
    // de reconexão pós-morte em OnNetworkSettingsPacketReceived) chega aqui como
    // RemoteConnectionClose, não ConnectionRejected. Só mostra mensagem quando há dados —
    // extração normal/fim de raid chamam Disconnect() sem payload, sem regressão.
    if (disconnectInfo.Reason is DisconnectReason.RemoteConnectionClose
        && disconnectInfo.AdditionalData.AvailableBytes > 0)
    {
        var reason = disconnectInfo.AdditionalData.GetString();
        if (!string.IsNullOrEmpty(reason))
        {
            NotificationManagerClass.DisplayWarningNotification(reason);
            return;
        }
    }

    FikaEventDispatcher.DispatchEvent(new PeerDisconnectedEvent(peer, this));
}
```

```csharp
// modded-V4/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs
// SpawnPlayer, dentro do foreach existente (linha ~307-313). Só adiciona o log — a lógica
// de guard (return silencioso) já existe e não muda.
foreach (IPlayer player in Singleton<GameWorld>.Instance.AllPlayersEverExisted)
{
    if (player.ProfileId == spawnObject.Profile.ProfileId)
    {
        // ref: item 028 — guard existente ficava mudo; agora é diagnosticável em log real.
        _logger.LogWarning($"SpawnPlayer: profile {spawnObject.Profile.ProfileId} já existe em AllPlayersEverExisted (NetId {spawnObject.NetId}) — abortando spawn duplicado.");
        return;
    }
}
```

```csharp
// modded-V4/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs
// QueueProfile, dentro do foreach existente (linha ~383-389). Mesmo padrão do stub acima
// (PA-01-03 da review técnica 01 — stub que faltava).
foreach (IPlayer player in gameWorld.AllPlayersEverExisted)
{
    if (player.ProfileId == profile.ProfileId)
    {
        _logger.LogWarning($"QueueProfile: profile {profile.ProfileId} já existe em AllPlayersEverExisted (NetId {netId}) — abortando fila duplicada.");
        return;
    }
}
```

## 6. Fluxo de dados

```
[0] Vida 1: Player.OnDead (Assembly, morte real) → FikaPlayer.OnDead → CoopHandler.OnTrackedPlayerDead
    (NOVO, assinado em SpawnObservedPlayer) → DeadProfilesThisRaid.Add(profileId)
[A] Cliente reconecta (mesmo profile)
  → [B] FikaServer.OnConnectionRequest (FikaServer.cs:966-989) — aceita (não tem ProfileId ainda)
  → [C] OnNetworkSettingsPacketReceived (FikaServer.Callbacks.cs:287) — NOVO: checa
       _coopHandler.DeadProfilesThisRaid.Contains(packet.ProfileId)
  → [D] Morto de vez? → peer.Disconnect(dadosCustomizados) — conexão termina ANTES de qualquer
       troca de inventário/world packet
  → [E] Cliente recebe disconnect → FikaClient.OnPeerDisconnected (NOVO branch RemoteConnectionClose
       com AdditionalData) → mensagem clara em vez de falha genérica
```

Sem a correção, o fluxo hoje pula [0]/[C]/[D] direto pra reuso do NetId, chegando no estado quebrado descrito em §0.2-0.4. Jogador apenas Downed (não morto) nunca entra em `DeadProfilesThisRaid` — [C] deixa passar normalmente, preservando o caminho do item 009.

## 7. Riscos e dependências

- **Item 009** (`009-reconnect-ressincronizacao-corpo-inplace`): cobre reconexão de jogador VIVO que caiu (incluindo Downed). A nova checagem em `OnNetworkSettingsPacketReceived` só bloqueia quando `DeadProfilesThisRaid.Contains(profileId)` — `OnPlayerDead` nunca dispara pra Downed, então esse caminho continua intocado. Testar os dois cenários lado a lado é obrigatório (ver corner case da spec funcional), incluindo o caso "caiu a conexão enquanto Downed" especificamente, já que foi o cenário que a versão anterior desta spec (com `IsAlive`) teria quebrado.
- **Item 010**: precedente direto de design (bloqueio na camada de conexão, não só UI) e também compartilha `FikaServer.OnConnectionRequest`/`_cachedConnections` — qualquer regressão ali afeta ambos os itens.
- **`references/fika-server` (HTTP)**: limitação conhecida e aceita — não há fork editável neste repo; um bypass via chamada HTTP direta (pulando ambas as UIs) ainda obteria info de conexão, mas falharia no handshake P2P (frente 1 deste item), que é o ponto que realmente importa pro impacto observado (corrupção de estado em `CoopHandler`).
- **Ordem de inicialização:** `_coopHandler` pode ser `null` no momento de `OnNetworkSettingsPacketReceived` em teoria (ex.: pacote chegando antes do `CoopHandler` existir) — o stub já guarda com `_coopHandler != null`, mantendo o comportamento atual (reusa o NetId) nesse caso raro em vez de travar a conexão por engano.

## 8. Checklist de implementação

- [x] Adicionar `DeadProfilesThisRaid` + assinatura de `OnPlayerDead` em `CoopHandler.SpawnObservedPlayer` (§5, stub 1).
- [x] Implementar a checagem em `OnNetworkSettingsPacketReceived` (§5, stub 2) — API real de `NetPeer.Disconnect(byte[])` confirmada (`LiteNetPeer.cs:731`).
- [x] Estender `FikaClient.OnPeerDisconnected` com o branch `RemoteConnectionClose` (§5, stub 3).
- [x] Adicionar os dois logs de `Warning` em `CoopHandler.SpawnPlayer`/`QueueProfile` (§5, stubs 4 e 5).
- [ ] Testar cenário item 009 (reconectar vivo, incluindo caiu enquanto Downed) não é afetado. **Pendente validação in-game.**
- [ ] Testar cenário deste item (reconectar morto de vez) é bloqueado nos dois caminhos de UI (lista de presença E MatchMaker, já que agora a rejeição é no host, não só na UI de cada tela). **Pendente validação in-game.**
- [ ] Testar mensagem de rejeição aparece corretamente pro jogador (via `FikaClient.OnPeerDisconnected`). **Pendente validação in-game.**
- [x] Bump de versão (`Fika.Core` v2.7.0) + build local confirmado (0 erros). `/compile-mod` real (instalação no SPT) ainda não rodado.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | N/A | Este item não cria estado novo nem hooks de lifecycle — só adiciona uma checagem de leitura num handshake já existente. |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | O código é inteiramente dentro do `Fika.Core` (coop); não há cenário singleplayer a filtrar — `OnNetworkSettingsPacketReceived` só existe no host multiplayer. |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; overrides auditados — AP-03 | N/A | Nenhum alvo ofuscado/virtual do Assembly é patcheado — `Player.OnPlayerDead` é um evento público não-ofuscado, só assinado (`+=`), não interceptado via Harmony. |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | Nenhuma mutação de estado nativo — só leitura/assinatura de evento (`OnPlayerDead`) e uma chamada de rede já suportada (`peer.Disconnect`). |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | Ver spec funcional §"Estado entre raids" — o cenário É intra-raid (duas conexões do mesmo profile); `_cachedConnections` é reiniciado a cada `Init()` do `FikaServer` (linha 180), então não atravessa raids reais. |
| 6 | Semântica/defaults/faixas de ConfigEntry sem ambiguidade — AP-05 | N/A | Nenhuma `ConfigEntry` nova (§3). |
| 7 | Re-invocação de método patcheado tem reentry-guard — AP-07 | N/A | Não há patch Harmony nem recursão envolvida. |
| 8 | Flags/caches de intercept validados contra o contexto atual após troca — AP-08 | ✅ | Este item é exatamente sobre um cache (`_cachedConnections`) que NÃO é revalidado contra o contexto atual (profile morto) — a correção adiciona a revalidação que faltava antes de reusar o valor cacheado. |
| 9 | Todo patch-point reconfirmado no `.cs` do dump — AP-09 | ✅ | `Player.OnPlayerDead`/`OnDead` confirmados por leitura direta do `.cs` (`Player.cs:25506`/`30551-30552`, citados em §0); demais citações são código próprio do mod, já lido integralmente nesta investigação (ver §0), incluindo a correção da PA-01-01 que descartou `ActiveHealthController.IsAlive` após achar evidência de que ele oscila no estado Downed. |
| 10 | Skill EFT usada como lever confirmada não-inerte — AP-10 | N/A | Não aplicável — nenhuma skill EFT envolvida. |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Nenhum pacote novo criado; reusa `NetworkSettingsPacket` existente e a API nativa de disconnect do LiteNetLib. |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-19 | Spec técnica criada via `/create-technical-spec`, a partir de investigação de código por subagente + verificação própria linha a linha de cada citação (`FikaServer.cs`/`.Callbacks.cs`, `CoopHandler.cs`, `MainMenuUIScript.cs`, `MatchMakerUIScript.cs`, `FikaBackendUtils.cs`, e leitura de `references/fika-server` pra confirmar o limite de alcance deste repo). |
| 2026-10-19 | `/review-technical-spec` 01 encontrou 1 bloqueador real (`ActiveHealthController.IsAlive` também oscila no estado Downed — bloquearia reconexões legítimas) + 2 pontos menores. Todos resolvidos nesta mesma spec: sinal trocado pra `Player.OnPlayerDead` via novo `CoopHandler.DeadProfilesThisRaid`; mecanismo/arquivo de mensagem ao usuário corrigido pra `FikaClient.OnPeerDisconnected`; stub faltante de `QueueProfile` adicionado. |
