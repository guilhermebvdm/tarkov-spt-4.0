# 015 — Crash em cadeia ao invadir raid em andamento (janela sem handler de sala pronto) · Spec Técnica

**Mod:** FIKA
**Spec funcional:** [015-crash-coophandler-nulo-invasao-01-spec.md](015-crash-coophandler-nulo-invasao-01-spec.md)
**Criado:** 2026-09-26

> Fonte primária: código-fonte do fork `mods/FIKA/modded-V2-instavel/` (não é patch sobre Assembly-CSharp — é modificação direta do nosso próprio código C#). Toda referência de linha foi conferida contra o arquivo atual do fork.

## 0. Nota de investigação — por que esta spec não afirma a causa exata do `NullReferenceException`

Investigação extensa (2 logs reais de raids distintas, ambas com invasão) confirmou **com certeza absoluta** que o crash existe, é sistemático, e fica inteiramente contido numa janela de inicialização do cliente:

- Log da raid 1 (cliente do usuário, `E:/Tarkov Red Line/BepInEx/LogOutput.log`): 479 ocorrências idênticas de `NullReferenceException` em `Fika.Core.Networking.FikaClient.OnNetworkReceive`, todas entre a linha que loga `[NetManagerUtils] Creating CoopHandler...` e a linha que loga `[CoopGame] Creating CoopHandler` — depois disso, zero ocorrências pelo resto da raid.
- Log da raid 2 (headless, mesma investigação de invasão): confirma que `CoopHandler.AddClientToBotEnemies` (item 014) executa sem timeout nem erro — ou seja, o registro do jogador nos bots funciona; o problema é isolado ao processamento de pacotes de rede recebidos durante a janela de carregamento do **cliente que está invadindo**.

Tentei confirmar a causa raiz exata lendo o código (`FikaClient.cs:532-568`, `NetManagerUtils.cs:257-286`, `CoopHandler.cs:173-184` `Awake()`, `BaseGameController.cs:219-236` `SetupCoopHandler`) e **descartei duas hipóteses**:

1. **`_coopHandler` nulo por `NetManagerUtils.CreateCoopHandler()` ainda não ter rodado** — descartada: `CoopHandler.Awake()` (linha 178: `Players = [];`) roda **sincronamente** no mesmo instante em que `FikaGameObject.AddComponent<CoopHandler>()` é chamado (`NetManagerUtils.cs:270`), e o log do usuário não mostra nenhum `[Error] No ServerId found` nem `MissingReferenceException` (os únicos jeitos de `CreateCoopHandler()` falhar sem popular `Players`). Ou seja, `_coopHandler.Players` muito provavelmente já existe como dicionário vazio bem cedo.
2. **`BTRControllerClass.Instance` nulo no case `EPacketType.BTR`** — descartada como causa principal: a raid é em Woods (mapa sem BTR); o host só envia `EPacketType.BTR` via `BTRViewSynchronizer.cs:33`, que depende de `BTRControllerClass.Instance` já existir **no lado do host** — não há evidência de que esse pacote seria sequer enviado num mapa sem BTR.

O binário Release não embute mapeamento de linha no stack trace (`(at <492885e33f85400eae07e0ae14cec03a>:0)` — offset `:0` sem símbolo), então não dá pra confirmar por leitura estática pura **qual sub-expressão exata**, dentre as ainda não descartadas, está lançando. **Isso não bloqueia a correção**: o mesmo arquivo já tem um precedente estabelecido e revisado (`TryReadAllPackets`, `FikaClient.cs:516-530`, achado AUD-01-02) para exatamente este cenário — packet handling que pode falhar por motivo não totalmente previsível, sem log, sem derrubar o resto da fila de eventos de rede. A correção generaliza esse mesmo padrão para os outros `case` do switch que hoje não têm proteção nenhuma, em vez de apostar num único palpite de causa.

## 1. Estratégia

Não é um patch Harmony sobre Assembly-CSharp — é edição direta do nosso próprio fork (`Fika.Core`). Envolve cada corpo de `case` de `FikaClient.OnNetworkReceive` (exceto `Serializable`, que já está protegido) num `try/catch` com log throttled, seguindo **exatamente** o padrão já revisado de `TryReadAllPackets` (`FikaClient.cs:516-530`, comentário `// ref: AUD-01-02`). Descartada a alternativa de um guard pontual tipo `if (_coopHandler == null) return;` só no case `PlayerState`, porque (a) não temos certeza de que esse é o único case afetado (ver §0), e (b) mesmo que fosse, um guard silencioso sem log reproduziria o mesmo erro de design que o próprio item 014 corrigiu (falha sem rastro nenhum).

## 2. Pontos de patch

| Alvo (fork FIKA) | Tipo | Motivo |
|---|---|---|
| [`FikaClient.cs:539-560`](../../modded-V2-instavel/Fika-Plugin/Fika.Core/Networking/FikaClient.cs#L539-L560) (case `PlayerState`) | Envolver em try/catch | Acessa `_coopHandler.Players` e `player.Snapshotter` sem proteção — candidato principal por eliminação (§0) |
| [`FikaClient.cs:554-560`](../../modded-V2-instavel/Fika-Plugin/Fika.Core/Networking/FikaClient.cs#L554-L560) (case `BTR`) | Envolver em try/catch | Acessa `BTRControllerClass.Instance.BtrView` sem checar se `Instance` é nulo — candidato secundário (§0) |

## 3. Novas propriedades F12 (BepInEx)

N/A — não introduz nenhuma `ConfigEntry`.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded-V2-instavel/Fika-Plugin/Fika.Core/Networking/FikaClient.cs` | MODIFICAR | Envolve os cases `PlayerState` e `BTR` de `OnNetworkReceive` em try/catch com log throttled, extraídos como métodos privados nomeados (mesmo estilo de `TryReadAllPackets`) |

## 5. Stubs de código

```csharp
// modded-V2-instavel/Fika-Plugin/Fika.Core/Networking/FikaClient.cs
// ref: item 015 do backlog — mesmo padrão de TryReadAllPackets (AUD-01-02, linha 516) generalizado
// pros demais cases de OnNetworkReceive, que não tinham proteção nenhuma contra exceção.
private int _playerStateFailureCount;
private int _btrFailureCount;

private void TryHandlePlayerState(NetPacketReader reader)
{
    // ref: PA-01-01 -- try/catch por iteração (não em volta do laço inteiro), pra uma falha
    // isolada num jogador não descartar as snapshots válidas de outros jogadores no mesmo pacote.
    var remoteTime = reader.GetDouble();
    var localTime = NetworkTimeSync.NetworkTime;
    var remaining = reader.GetRemainingBytesSpan();
    var snapshots = MemoryMarshal.Cast<byte, PlayerStateData>(remaining);
    for (var i = 0; i < snapshots.Length; i++)
    {
        try
        {
            ref readonly var snapshot = ref snapshots[i];
            if (_coopHandler.Players.TryGetValue(snapshot.NetId, out var player))
            {
                var header = new PlayerStateSnapshot(in snapshot, remoteTime, localTime);
                player.Snapshotter.AddSnapshot(in header);
            }
        }
        catch (Exception ex)
        {
            _playerStateFailureCount++;
            if (_playerStateFailureCount == 1 || _playerStateFailureCount % 50 == 0)
            {
                _logger.LogWarning($"[CLIENT] Dropping PlayerState snapshot, provavelmente recebido antes da sala local estar pronta (#{_playerStateFailureCount} so far): {ex.Message}");
            }
        }
    }
}

private void TryHandleBTR(NetPacketReader reader)
{
    try
    {
        var data = reader.GetUnmanaged<BTRDataPacketStruct>();
        if (BTRControllerClass.Instance.BtrView != null)
        {
            BTRControllerClass.Instance.BtrView.SyncViewFromServer(ref data);
        }
    }
    catch (Exception ex)
    {
        _btrFailureCount++;
        if (_btrFailureCount == 1 || _btrFailureCount % 50 == 0)
        {
            _logger.LogWarning($"[CLIENT] Dropping BTR sync packet, provavelmente recebido antes do BtrController local estar pronto (#{_btrFailureCount} so far): {ex.Message}");
        }
    }
}

public void OnNetworkReceive(NetPeer peer, NetPacketReader reader, byte channelNumber, DeliveryMethod deliveryMethod)
{
    switch (reader.GetEnum<EPacketType>())
    {
        case EPacketType.Serializable:
            TryReadAllPackets(reader, peer);
            break;
        case EPacketType.PlayerState:
            TryHandlePlayerState(reader);
            break;
        case EPacketType.BTR:
            TryHandleBTR(reader);
            break;
        case EPacketType.VOIP:
            if (VOIPClient != null)
            {
                VOIPClient.NetworkReceivedPacket(reader.GetRemainingBytesSegment());
            }
            break;
    }
}
```

## 6. Fluxo de dados

```
[A] Host envia PlayerState/BTR a cada tick (posição de todos os jogadores/estado do BTR)
  → [B] Cliente invadindo: LiteNetLib.PollEvents() → FikaClient.OnNetworkReceive (a cada pacote)
    → [C] ANTES: acesso direto a _coopHandler.Players / BTRControllerClass.Instance.BtrView,
           sem proteção — se algo nessa cadeia não estiver pronto (motivo exato não confirmado,
           ver §0), lança NullReferenceException não tratada, pacote perdido, log de erro cru.
    → [C] DEPOIS: try/catch por case, mesmo padrão de TryReadAllPackets — pacote perdido do
           mesmo jeito (não há como reconstruir uma posição que não chegou), mas sem crash cru
           no console e com contador throttled pra diagnóstico.
  → [D] Uma vez que o cliente termina de carregar (mesmo ponto onde os 479 crashes pararam nos
         logs reais), os PRÓXIMOS pacotes (que continuam chegando em alta frequência) processam
         normalmente — não é necessário nenhum mecanismo de retry/backfill.
```

## 7. Riscos e dependências

- **Não mascarar um bug real e diferente:** o try/catch generalizado não deve virar desculpa pra nunca investigar a causa raiz se o contador subir de forma anormal (ex.: milhares de falhas numa raid sem invasão, ou falhas que nunca param). O log throttled (padrão AUD-01-02) garante que isso continua visível.
- **Não interferir no case `Serializable` já protegido** (`TryReadAllPackets`, linha 516-530) nem no case `VOIP` (já guardado por `VOIPClient != null`) — ambos ficam inalterados.
- **Item 010 (Join In Progress)** é a causa da janela ficar mais exposta (mais pacotes chegando desde o frame zero da conexão, para um cliente que entra bem depois do início real da raid) — este item não muda nada do item 010, só endurece o consumidor de pacotes.
- **Item 014 (bot enemy registration)** já resolveu a falha equivalente do lado do vanilla `BotsGroup.AddEnemy`; este item resolve o equivalente do lado do próprio `FikaClient`.

## 8. Checklist de implementação

- [ ] Extrair o corpo do case `PlayerState` para `TryHandlePlayerState(NetPacketReader reader)`, com try/catch e contador `_playerStateFailureCount` (throttle 1ª + a cada 50, mesmo padrão de `TryReadAllPackets`).
- [ ] Extrair o corpo do case `BTR` para `TryHandleBTR(NetPacketReader reader)`, com try/catch e contador `_btrFailureCount` (mesmo padrão).
- [ ] Atualizar `OnNetworkReceive` para chamar os dois métodos novos nos respectivos cases.
- [ ] Não tocar nos cases `Serializable` e `VOIP`.
- [ ] Bump de versão do `Fika.Core` (patch — fix de bug).

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | N/A | Não introduz hook de lifecycle novo; contadores são campos de instância de `FikaClient`, que já é recriado por raid |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | N/A | Código já roda exclusivamente dentro do próprio `FikaClient` (contexto Fika por definição) |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; overrides auditados — AP-03 | N/A | Não é patch sobre Assembly-CSharp; é edição direta do fork |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | N/A | Não introduz nenhuma chamada nova a API do EFT — só envolve chamadas já existentes em try/catch |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | `_playerStateFailureCount`/`_btrFailureCount` são campos de instância de `FikaClient`. Confirmado em [`NetManagerUtils.cs:55-56`](../../modded-V2-instavel/Fika-Plugin/Fika.Core/Networking/NetManagerUtils.cs#L55-L56) que um `FikaClient` novo é criado por raid (`AddComponent<FikaClient>()` + `Singleton<FikaClient>.Create`), e em `:181/183` que a instância anterior é liberada/destruída no fim (`TryRelease` + log "Destroyed FikaClient", confirmado também no log real do headless) — contadores nunca vazam entre raids |
| 6 | Semântica/defaults/faixas de cada ConfigEntry — AP-05 | N/A | Nenhuma `ConfigEntry` nova |
| 7 | Reentry-guard em método re-invocado — AP-07 | N/A | `OnNetworkReceive` não se re-invoca |
| 8 | Flags/caches revalidados após troca de contexto — AP-08 | N/A | Não há cache de contexto envolvido |
| 9 | Patch-point reconfirmado no `.cs` do dump — AP-09 | N/A | Não é patch sobre Assembly-CSharp |
| 10 | Skill EFT como lever confirmada não-inerte — AP-10 | N/A | Não usa skill do EFT |
| 11 | Pacote FIKA próprio: envelope/TryGet*/Valid/etc. — AP-11 | N/A | Não introduz nenhum pacote `INetSerializable` novo — só endurece o consumo de pacotes `PlayerState`/`BTR` que já existem no protocolo FIKA nativo |

## Histórico

| Data | Evento |
|---|---|
| 2026-09-26 | Spec técnica criada via `/create-technical-spec` — abordagem definida após descartar 2 hipóteses de causa raiz exata (ver §0); correção generaliza o padrão já revisado `TryReadAllPackets`/AUD-01-02 em vez de um guard pontual não confirmado |
| 2026-09-26 | Review técnica 01 — achado PA-01-01 (🟡) resolvido: try/catch do case `PlayerState` movido pra dentro do laço (por jogador), não mais em volta do laço inteiro |
