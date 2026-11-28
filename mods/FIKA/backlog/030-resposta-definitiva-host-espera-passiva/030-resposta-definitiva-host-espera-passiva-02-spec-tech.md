# 030 — Resposta definitiva do host e espera passiva de operações · Spec Técnica
> **Nota 2026-11-17:** o fork `modded-V4-teste-sync` citado neste documento foi migrado inteiro para `modded-V4/` (Fika.Core 2.10.6) e pode ser apagado. Onde o texto diz `modded-V4-teste-sync`, leia `modded-V4`; frases como "não aplicado no `modded-V4`" descrevem o estado da época.

**Mod:** FIKA
**Fork:** `mods/FIKA/modded-V4-teste-sync/` (já contém o item 029)
**Spec funcional:** [030-resposta-definitiva-host-espera-passiva-01-spec.md](030-resposta-definitiva-host-espera-passiva-01-spec.md)
**Criado:** 2026-10-23

> Sem patch em código do EFT: a mudança é no próprio `Fika.Core` do fork. Refs abaixo relativas a `mods/FIKA/modded-V4-teste-sync/Fika-Plugin/Fika.Core/` e conferidas por leitura nesta sessão. Base de porte: item [022](../022-watchdog-passivo-telemetria-latencia-inventario/022-watchdog-passivo-telemetria-latencia-inventario-02-spec-tech.md), implementado só no `modded-V3-instavel` (`Main/Players/FikaPlayer.cs:85-140` daquele fork).

## 0. Estado atual confirmado no código

| # | Fato | Evidência |
|---|---|---|
| 1 | O watchdog fica em `CleanupExpiredCallbacks`, chamado pelo getter `WaitingForCallback` só para controladores `StrictSync` (cliente convidado) | `Main/Players/FikaPlayer.cs:65-78`, `:85-192` |
| 2 | Aos `CallbackTimeoutSeconds` (5 s), a operação é removida e o callback é chamado com `Failed("Network operation timed out")`; o proceed, com `Fail(...)` | `FikaPlayer.cs:102-133`, `:154-185`, `:254` |
| 3 | Resposta que chega depois é descartada como "tardia" | `FikaPlayer.cs:1938-1941` (operação), `:426-436` (proceed) |
| 4 | O cliente só aplica a operação quando recebe `Started`; `Failed` sintético antes disso = operação nunca aplicada no cliente | `Main/ClientClasses/ClientInventoryOperationHandler.cs:41-76` |
| 5 | Qualquer `Failed` é logado como "Client operation rejected by server", inclusive o sintético | `ClientInventoryOperationHandler.cs:52-53` |
| 6 | Fila de pendências do host (item 016): ao passar de 64 entradas, a entrada nova é **descartada sem resposta** ao peer | `Networking/FikaServer.cs:151`, `:694-716` |
| 7 | A fila só é limpa no fim da raid, nunca na desconexão do peer | `FikaServer.cs:604-616`, `:1012-…` (`OnPeerDisconnected` não toca a fila) |
| 8 | Padrão já existente para responder uma falha ao peer: `SendGenericPacketToPeer(OperationCallback, OperationCallbackPacket.FromValue(netId, callbackId, Failed, msg), peer)` | `FikaServer.cs:682-683`; `Networking/Packets/Generic/SubPackets/OperationCallbackPacket.cs:17` |
| 9 | O transporte das respostas é `ReliableOrdered`; enquanto a conexão existe, resposta não se perde | `FikaServer.cs:754-760` (`SendGenericPacketToPeer` → `SendNetReusableToPeer(..., DeliveryMethod.ReliableOrdered, peer)`) |
| 10 | `CallbackTimeoutSeconds` e `RegisterOperationCallbackTimestamp` são `public`; nenhum outro mod do repo os usa (grep em `mods/`), mas a regra do repo é preservar API pública para qualquer mod externo | `FikaPlayer.cs:80-83`, `:254` |

## 1. Estratégia

1. **Espera passiva (porte do 022, com alarme):** `CleanupExpiredCallbacks` deixa de remover callbacks e de chamar `Failed`/`Fail`. Passa a só medir:
   - **> 3 s:** um `LogWarning` único por id;
   - **> 60 s:** um `LogError` e uma notificação ao jogador, repetidos a cada 30 s, **sem** falha local.
   
   Quando a resposta final chega, se o id foi avisado, um `LogInfo` com o tempo total.
2. **Sem descarte de resposta tardia:** saem `_recentlyTimedOutOperationIds`/`_recentlyTimedOutProceedIds` e os ramos que as usam. Resposta para id desconhecido continua logando `Could not find CallbackId` (agora só acontece em bug real).
3. **Host sempre responde:**
   - **Fila estourada (fato 6):** responder `Failed` ao peer com motivo, em vez de descartar em silêncio.
   - **Peer desconectado (fato 7):** em `OnPeerDisconnected`, remover da fila as entradas daquele peer, logando quantas. Não há a quem responder.
4. **Compatibilidade de API:** `CallbackTimeoutSeconds` continua existindo (`public static`, mesmo tipo e valor padrão), mas deixa de causar falha; documentado no XML doc. Sem `[Obsolete]`, para não gerar warning/erro em projeto externo que trate warnings como erro.

**Decisões técnicas sobre os marcadores da spec funcional:**
- **Proceed de jogador ainda não registrado:** continua recebendo erro imediato. Isso **já é** uma resposta definitiva (não é silêncio), e o item 029 tira o invasor da janela em que isso acontecia. Nem fila nova nem retry no cliente. Reavaliar se esse erro aparecer em log depois do 029.
- **Recusa do host depois de o cliente já ter aplicado** (caso da op 4): fora do escopo. Na raid `7ACIPL` aquele `Failed` era **sintético**, criado pelo watchdog (fatos 2 e 5); com a espera passiva, o cliente recebe o status real. Uma recusa real depois de `Started` só ocorre se o estado já tiver divergido por outra causa, que é o caso da ressincronização completa (adiada).
- **Mensagem "rejected by server":** sem mudança de código. Sem `Failed` sintético, todo `Failed` que chega a `ReceiveStatusFromServer` passa a vir do host de fato.

## 2. Pontos de alteração

| Alvo (fork) | Tipo | Motivo |
|---|---|---|
| `Main/Players/FikaPlayer.cs:85-192` (`CleanupExpiredCallbacks`) | Reescrever | Telemetria + alarme, sem falha local |
| `FikaPlayer.cs:247-254` (campos) | Modificar | Trocar `_recentlyTimedOut*` por `_warned*`/alarme; doc de `CallbackTimeoutSeconds` |
| `FikaPlayer.cs:418-454` (`HandleCallbackResponse`) | Modificar | Sem ramo "tardio"; log de conclusão se avisado |
| `FikaPlayer.cs:1926-1946` (`HandleCallbackFromServer`) | Modificar | Idem para operações |
| `FikaPlayer.cs:2128` (`Dispose`) | Modificar | Limpar as coleções de telemetria |
| `Networking/FikaServer.cs:694-716` (`QueuePendingInventoryOperation`) | Modificar | Responder `Failed` ao estourar |
| `Networking/FikaServer.cs:1012` (`OnPeerDisconnected`) | Modificar | Descartar entradas do peer na fila |
| `FikaPlugin.cs`, `Fika.Core.csproj` | Modificar | Versão 2.9.0 → 2.10.0 (minor: muda comportamento de rede visível) |

## 3. Novas propriedades F12 (BepInEx)

Nenhuma. Limiares (3 s, 60 s, 30 s) são constantes.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `Main/Players/FikaPlayer.cs` | MODIFICAR | Espera passiva com telemetria e alarme; sem descarte de resposta tardia; limpeza no `Dispose` |
| `Networking/FikaServer.cs` | MODIFICAR | `Failed` ao estourar a fila; limpeza da fila por peer desconectado |
| `FikaPlugin.cs`, `Fika.Core.csproj` | MODIFICAR | 2.10.0 |

## 5. Stubs de código

```csharp
// Main/Players/FikaPlayer.cs — campos (substituem _recentlyTimedOutOperationIds/_recentlyTimedOutProceedIds)
private const float SlowCallbackWarningSeconds = 3f;
private const float StuckCallbackAlarmSeconds = 60f;
private const float StuckCallbackAlarmRepeatSeconds = 30f;
private readonly HashSet<uint> _warnedOperationIds = [];
private readonly HashSet<uint> _warnedProceedIds = [];
private float _nextStuckAlarmTime;

/// <summary>
/// Mantido por compatibilidade de API. ref: item 030 — desde a 2.10.0 o watchdog é passivo e
/// este valor não faz mais nenhuma operação falhar.
/// </summary>
public static float CallbackTimeoutSeconds { get; set; } = 5.0f;

// ref: item 030 (porte do item 022) — espera passiva: nunca remove callback nem inventa Failed.
private void CleanupExpiredCallbacks()
{
    var currentTime = UnityEngine.Time.time;
    var oldestPending = 0f;

    if (OperationCallbacks.Count > 0)
    {
        foreach (var kvp in OperationCallbacks)
        {
            var id = kvp.Key;
            if (!_operationCallbackTimestamps.TryGetValue(id, out var registeredTime))
            {
                _operationCallbackTimestamps[id] = currentTime;
                continue;
            }

            var elapsed = currentTime - registeredTime;
            oldestPending = Mathf.Max(oldestPending, elapsed);
            if (elapsed > SlowCallbackWarningSeconds && _warnedOperationIds.Add(id))
            {
                FikaGlobals.LogWarning($"[Fika-Inv] Operação #{id} aguardando o host há {elapsed:F1}s...");
            }
        }
    }
    else if (_operationCallbackTimestamps.Count > 0)
    {
        _operationCallbackTimestamps.Clear();
        _warnedOperationIds.Clear();
    }

    // (mesmo bloco para _proceedCallbacks / _proceedCallbackTimestamps / _warnedProceedIds)

    if (oldestPending < StuckCallbackAlarmSeconds)
    {
        _nextStuckAlarmTime = 0f;
        return;
    }

    if (currentTime >= _nextStuckAlarmTime)
    {
        _nextStuckAlarmTime = currentTime + StuckCallbackAlarmRepeatSeconds;
        FikaGlobals.LogError($"[Fika-Inv] Há operação sem resposta do host há {oldestPending:F0}s (conexão ativa). Nada foi marcado como falha.");
        NotificationManagerClass.DisplayWarningNotification("O host não responde a uma ação de inventário há mais de 1 minuto. Se continuar, saia e entre de novo na partida.");
    }
}
```

```csharp
// FikaPlayer.HandleCallbackFromServer — ramo "tardio" removido
public void HandleCallbackFromServer(OperationCallbackPacket operationCallbackPacket)
{
    var id = operationCallbackPacket.CallbackId;
    if (OperationCallbacks.TryGetValue(id, out var callback))
    {
        if (operationCallbackPacket.Status != EOperationStatus.Started)
        {
            OperationCallbacks.Remove(id);
            if (_operationCallbackTimestamps.TryGetValue(id, out var registeredTime))
            {
                _operationCallbackTimestamps.Remove(id);
                if (_warnedOperationIds.Remove(id))
                {
                    FikaGlobals.LogInfo($"[Fika-Inv] Operação #{id} concluída pelo host ({operationCallbackPacket.Status}) após {UnityEngine.Time.time - registeredTime:F1}s.");
                }
            }
        }
        callback(new ServerOperationStatus(operationCallbackPacket.Status, operationCallbackPacket.Error));
    }
    else
    {
        FikaGlobals.LogError($"Could not find CallbackId: {id}!");
    }
}
// HandleCallbackResponse (proceed): mesmo padrão — sai o ramo _recentlyTimedOutProceedIds; log de conclusão se avisado.
```

```csharp
// Networking/FikaServer.cs — QueuePendingInventoryOperation, bloco do limite
if (queue.Count >= MaxPendingInventoryOperationsPerPlayer)
{
    _droppedPendingInventoryOperationsCount++;
    // ... log existente com throttle ...
    // ref: item 030 — responder em vez de silêncio: o cliente espera passivamente e
    // sem isto ficaria aguardando para sempre (padrão de :682-683).
    SendGenericPacketToPeer(EGenericSubPacketType.OperationCallback,
        OperationCallbackPacket.FromValue(packet.NetId, packet.CallbackId, EOperationStatus.Failed,
            "Host: fila de operações pendentes cheia para este jogador"), peer);
    return;
}

// Networking/FikaServer.cs — OnPeerDisconnected, no início
DropPendingInventoryOperationsOf(peer);

// ref: item 030 — entradas de um peer que saiu nunca devem ser reaplicadas (não há quem responda).
private void DropPendingInventoryOperationsOf(NetPeer peer)
{
    if (_pendingInventoryOperations.Count == 0)
    {
        return;
    }

    var dropped = 0;
    List<int> emptyNetIds = null;
    // kvp em vez de desconstrução de KeyValuePair (PA-01-02 — compatível com qualquer alvo).
    foreach (var kvp in _pendingInventoryOperations)
    {
        dropped += kvp.Value.RemoveAll(entry => entry.Peer == peer);
        if (kvp.Value.Count == 0)
        {
            (emptyNetIds ??= []).Add(kvp.Key);
        }
    }

    if (emptyNetIds != null)
    {
        foreach (var netId in emptyNetIds)
        {
            _pendingInventoryOperations.Remove(netId);
        }
    }

    if (dropped > 0)
    {
        _logger.LogWarning($"[SERVER] Descartadas {dropped} operação(ões) pendente(s) do peer desconectado {peer.Port}.");
    }
}
```

## 6. Fluxo de dados

```
cliente: operação → callback + timestamp → InventoryPacket ──▶ host
  host lento:  [3 s] LogWarning único  →  ... →  [60 s] LogError + notificação (repete a cada 30 s)
  host responde Started ──▶ cliente aplica  →  Succeeded/Failed ──▶ cliente conclui (+ LogInfo se avisado)
host, jogador ainda não registrado: fila 016
  fila cheia → Failed("fila cheia") ──▶ cliente conclui a operação como recusada (item volta)
  peer desconecta → entradas daquele peer descartadas
```

## 7. Riscos e dependências

- **Controles presos enquanto o host não responde.** É o risco original do item 002 (gatilho e granada dependem de `WaitingForCallback`). Mitigado por: transporte confiável (fato 9); host respondendo nos casos de silêncio conhecidos (§1 item 3); alarme de 60 s visível ao jogador. Um silêncio do host por bug ainda não mapeado deixa o jogador esperando com o alarme, em vez de divergir sem aviso.
- **Mods que esperam o callback** (UIFixes, HANB, auto-cura TRL): passam a receber o resultado real, às vezes mais tarde; nenhum recebe falha falsa.
- **`CallbackTimeoutSeconds`:** um mod externo que *escreve* nesse valor esperando mudar o timeout perde o efeito, mas não quebra (mesma assinatura).
- **Lockstep:** mudança só de comportamento, nenhum pacote novo; host, convidados e headless precisam do mesmo `Fika.Core.dll` (CRC no join, ver 029 §0).
- **Alarme best-effort (PA-01-03):** `CleanupExpiredCallbacks` só roda quando alguém consulta `WaitingForCallback` (`FikaPlayer.cs:65-78`, ex.: checagens de gatilho/arremesso). Se nada consultar, o aviso de 3 s e o alarme de 60 s atrasam; a operação continua esperando corretamente, só o log/aviso é que pode sair mais tarde.
- **Item 029:** complementar. Com a barreira, o invasor não deveria mais encher a fila do 016; os ramos de fila cheia e de desconexão ficam como rede de segurança.

## 8. Checklist de implementação

- [x] 1. Campos e doc de `CallbackTimeoutSeconds` em `FikaPlayer.cs`.
- [x] 2. Reescrever `CleanupExpiredCallbacks` (operações + proceed + alarme).
- [x] 3. `HandleCallbackFromServer` e `HandleCallbackResponse` sem ramo tardio.
- [x] 4. Limpar as coleções novas no `Dispose`.
- [x] 5. `FikaServer.QueuePendingInventoryOperation`: `Failed` ao estourar.
- [x] 6. `FikaServer.OnPeerDisconnected` + `DropPendingInventoryOperationsOf`.
- [x] 7. Grep: nenhuma referência restante a `_recentlyTimedOut*`.
- [x] 8. Versão 2.9.0 → 2.10.0.
- [x] 9. `/compile-mod FIKA --src modded-V4-teste-sync`.
- [ ] 10. Testes em raid (mesmo DLL em host e convidado):
  - **S1** host sob carga (bots spawnando): nenhuma linha `timed out após` nem `Pacote tardio`; operações lentas mostram o aviso de 3 s e o `concluída pelo host ... após X s`.
  - **S2** cenário 7ACIPL (convidado mexendo no inventário com o host travando): inventário igual nos dois logs; nenhum `status mismatch`.
  - **S3** host normal: nenhum log novo (silêncio abaixo de 3 s).
  - **S4** convidado sai (alt-F4) durante uma operação pendente: log do host sem exceção; raid segue.
  - **S5** raid1 → sair → raid2: sem aviso/alarme herdado.
  - **S6** (opcional, build local temporário com `MaxPendingInventoryOperationsPerPlayer = 0` e a barreira 029 desligada) fila cheia → cliente recebe a recusa com motivo, item volta, nada fica piscando.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid — AP-01 | ✅ | Estado novo é de instância do `FikaPlayer` (destruído com o jogador) e da fila do `FikaServer` (recriado por raid, `NetManagerUtils.cs:48`; já limpa no fim da raid em `FikaServer.cs:604-616`). Limpeza extra no `Dispose` (`FikaPlayer.cs:2128`). |
| 2 | Filtro MainPlayer/Fika — AP-02 | ✅ | `CleanupExpiredCallbacks` só roda para controlador `StrictSync` (`FikaPlayer.cs:69-72`), o jogador local do convidado; a notificação só sai dali. A limpeza no host é por `peer`, sem tocar o jogador local. |
| 3 | Alvos virtuais/ofuscados — AP-03 | N/A | Nenhum patch Harmony; métodos alterados não são virtuais. |
| 4 | API canônica — AP-04 | ✅ | Resposta de falha pelo mesmo caminho que o host já usa (`FikaServer.cs:682-683`); o cliente trata pelo fluxo existente (`ClientInventoryOperationHandler.cs:52-70`). |
| 5 | Estado entre raids | ✅ | Ver check 1; teste S5. |
| 6 | ConfigEntry — AP-05 | N/A | Nenhuma `ConfigEntry`. `CallbackTimeoutSeconds` não é config, é propriedade estática mantida por compatibilidade. |
| 7 | Reentry — AP-07 | N/A | Nada reinvoca método patcheado. |
| 8 | Estado stale — AP-08 | ✅ | Telemetria indexada por id de callback e limpa quando o id conclui ou as coleções esvaziam. |
| 9 | Patch-points reconfirmados — AP-09 | ✅ | Nenhum ponto no Assembly do EFT; linhas do fork lidas nesta sessão (§0). |
| 10 | Skill EFT — AP-10 | N/A | Não usa skill do EFT. |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Nenhum pacote novo nem mudança de layout; só reuso de `OperationCallbackPacket` existente. |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-23 | Spec técnica criada via `/create-technical-spec`. |
| 2026-10-23 | Review 01 aplicada: PA-01-01 (ref do fato 9 corrigida), PA-01-02 (iteração por `kvp`), PA-01-03 (alarme é best-effort, documentado em §7). |
