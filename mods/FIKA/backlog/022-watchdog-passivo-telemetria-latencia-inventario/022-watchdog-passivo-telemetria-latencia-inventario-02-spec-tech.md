# 022 — Watchdog Passivo e Telemetria de Latência de Inventário por Limiar · Spec Técnica

**Mod:** FIKA  
**Target / Fork:** `mods/FIKA/modded-V3-instavel/`  
**Spec funcional:** [022-watchdog-passivo-telemetria-latencia-inventario-01-spec.md](022-watchdog-passivo-telemetria-latencia-inventario-01-spec.md)  
**Versão planejada:** `2.3.24`  
**Data:** 2026-09-28  

> Fonte primária: `mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs`

## 1. Estratégia

1. **Desarme do Auto-Dreno Agressivo:**
   - Modificar a rotina de expiração em `FikaPlayer.cs`. Em vez de remover o callback aos 5.0 segundos e forçar `EOperationStatus.Failed` (o que provocava falsos desyncs com itens piscando), o callback permanece ativo aguardando a resposta legítima do servidor via LiteNetLib (`ReliableOrdered`).
2. **Telemetria Silenciosa por Limiar (`WarningLatencyThresholdSeconds = 3.0f`):**
   - **Operações normais (< 3.0s):** Nenhuma linha de log emitida. Zero overhead de I/O de disco e zero alocação de heap.
   - **Alerta de Fila (> 3.0s):** Se a operação demorar mais de 3 segundos (ex: Host sob carga de spawn de bots), emite um único aviso com `CallbackId` e tempo transcorrido, anotando em um conjunto `_warnedOperationIds`.
   - **Confirmação de Resolução:** No recebimento do pacote em `HandleCallbackFromServer`, se a operação havia disparado o alerta de latência, emite uma única linha de sucesso com o tempo total decorrido.
3. **Saneamento de Memória:**
   - Limpeza de todas as coleções de rastreamento no teardown de raid (`OnDestroy`) prevenindo vazamentos.

## 2. Pontos de patch

| Alvo (fork `modded-V3-instavel`) | Tipo | Motivo |
|---|---|---|
| [`FikaPlayer.cs:80-140`](../../modded-V3-instavel/Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs#L80-L140) | Modificação | Substituir remoção forçada e `callback.Fail()` por checagem de limiar de telemetria sem abortar operação |
| [`FikaPlayer.cs:1926-1946`](../../modded-V3-instavel/Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs#L1926-L1946) | Modificação | `HandleCallbackFromServer`: log de confirmação para operações que sofreram atraso (>3s) e limpeza de timestamps |
| `FikaPlugin.cs` e `.csproj` | Modificação | Bump SemVer patch `2.3.23` → `2.3.24` |

## 3. Novas propriedades F12 (BepInEx)

N/A — comportamento interno da camada de rede.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded-V3-instavel/Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs` | MODIFICAR | Transição do Watchdog agressivo para passivo com telemetria por limiar |
| `modded-V3-instavel/Fika-Plugin/Fika.Core/FikaPlugin.cs` | MODIFICAR | Bump de versão para `2.3.24` |
| `modded-V3-instavel/Fika-Plugin/Fika.Core/Fika.Core.csproj` | MODIFICAR | `<Version>` acompanha bump (`2.3.24`) |

## 5. Stubs de código

```csharp
// mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs
// ref: backlog/022-watchdog-passivo-telemetria-latencia-inventario

private const float WarningLatencyThresholdSeconds = 3.0f;
private readonly HashSet<uint> _warnedOperationIds = [];
private readonly HashSet<uint> _warnedProceedIds = [];

private void CleanupExpiredCallbacks()
{
    float currentTime = UnityEngine.Time.time;

    if (OperationCallbacks.Count > 0)
    {
        foreach (var kvp in OperationCallbacks)
        {
            uint id = kvp.Key;
            if (!_operationCallbackTimestamps.TryGetValue(id, out float registeredTime))
            {
                _operationCallbackTimestamps[id] = currentTime;
                continue;
            }

            float elapsed = currentTime - registeredTime;
            if (elapsed > WarningLatencyThresholdSeconds && _warnedOperationIds.Add(id))
            {
                FikaGlobals.LogWarning($"[Fika-Inv] AVISO: Operação #{id} aguardando confirmação do Host há {elapsed:F1}s (fila do servidor ocupada)...");
            }
        }
    }
    else if (_operationCallbackTimestamps.Count > 0)
    {
        _operationCallbackTimestamps.Clear();
        _warnedOperationIds.Clear();
    }

    if (_proceedCallbacks.Count > 0)
    {
        foreach (var kvp in _proceedCallbacks)
        {
            uint id = kvp.Key;
            if (!_proceedCallbackTimestamps.TryGetValue(id, out float registeredTime))
            {
                _proceedCallbackTimestamps[id] = currentTime;
                continue;
            }

            float elapsed = currentTime - registeredTime;
            if (elapsed > WarningLatencyThresholdSeconds && _warnedProceedIds.Add(id))
            {
                FikaGlobals.LogWarning($"[Fika-Inv] AVISO: Proceed callback #{id} aguardando confirmação do Host há {elapsed:F1}s...");
            }
        }
    }
    else if (_proceedCallbackTimestamps.Count > 0)
    {
        _proceedCallbackTimestamps.Clear();
        _warnedProceedIds.Clear();
    }
}

public void HandleCallbackFromServer(OperationCallbackPacket operationCallbackPacket)
{
    if (OperationCallbacks.TryGetValue(operationCallbackPacket.CallbackId, out var callback))
    {
        float elapsed = 0f;
        if (_operationCallbackTimestamps.TryGetValue(operationCallbackPacket.CallbackId, out float regTime))
        {
            elapsed = UnityEngine.Time.time - regTime;
        }

        if (operationCallbackPacket.Status != EOperationStatus.Started)
        {
            OperationCallbacks.Remove(operationCallbackPacket.CallbackId);
            _operationCallbackTimestamps.Remove(operationCallbackPacket.CallbackId);
            if (_warnedOperationIds.Remove(operationCallbackPacket.CallbackId))
            {
                FikaGlobals.LogInfo($"[Fika-Inv] SUCESSO: Operação #{operationCallbackPacket.CallbackId} ({operationCallbackPacket.Status}) confirmada pelo Host após {elapsed:F1}s!");
            }
        }

        ServerOperationStatus status = new(operationCallbackPacket.Status, operationCallbackPacket.Error);
        callback(status);
    }
    else
    {
        FikaGlobals.LogError($"Could not find CallbackId: {operationCallbackPacket.CallbackId}!");
    }
}
```

## 6. Fluxo de dados

```
[A] Jogador executa ação (Move, Split, Reload)
  → [B] Callback registrado com timestamp local
  → [C] Se responder em < 3.0s: callback processado, zero logs gerados (caminho normal)
  → [D] Se demorar > 3.0s: CleanupExpiredCallbacks emite aviso de fila única vez
  → [E] Host processa e responde (ex: aos 4.5s):
       → HandleCallbackFromServer processa Succeeded
       → Emite log de sucesso com tempo total
       → Item encerra animação de piscar e fixa no slot sem falso erro!
```

## 7. Riscos e dependências

- **Risco de acúmulo de callbacks em desconexão:** Mitigado pelo teardown em `OnDestroy`, que limpa os dicionários se a raid for abortada antes da resposta.
- **Performance:** Iteração rápida sobre poucos itens em `OperationCallbacks` (normalmente 0 ou 1 item ativo).

## 8. Checklist de implementação

- [ ] Adicionar `_warnedOperationIds` e `_warnedProceedIds` em `FikaPlayer.cs`.
- [ ] Atualizar `CleanupExpiredCallbacks()` para registrar avisos por limiar sem matar callbacks.
- [ ] Atualizar `HandleCallbackFromServer()` para processar callbacks normalmente e logar desfecho de operações atrasadas.
- [ ] Garantir limpeza de coleções em `OnDestroy()`.
- [ ] Bump de versão para `2.3.24` (`FikaPlugin.cs` e `.csproj`).
- [ ] Compilar Release (`dotnet build -c Release`) e validar 0 erros.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid — AP-01 | ✅ | Coleções limpas no teardown `OnDestroy()` |
| 2 | Filtro MainPlayer/Fika — AP-02 | ✅ | Aplica-se ao `FikaPlayer` do cliente que executa as operações |
| 3 | Alvos ofuscados/virtuais — AP-03 | N/A | Não toca Assembly do EFT |
| 4 | Mudança de estado via API canônica — AP-04 | ✅ | Preserva `callback(ServerOperationStatus)` nativo |
| 5 | Estado entre raids | ✅ | Teardown limpa coleções |
| 6 | ConfigEntry — AP-05 | N/A | Nenhuma ConfigEntry introduzida |
| 7 | Reentry-guard — AP-07 | ✅ | Callback invocado apenas uma vez ao receber confirmação do servidor |
| 8 | Flags/caches revalidados — AP-08 | N/A | |
| 9 | Patch-point reconfirmado no dump — AP-09 | N/A | Código interno do FIKA |
| 10 | Skill EFT como lever — AP-10 | N/A | |
| 11 | Pacote FIKA próprio — AP-11 | N/A | |

## Histórico

| Data | Evento |
|---|---|
| 2026-09-28 | Spec técnica criada via `/create-technical-spec` — Watchdog passivo com telemetria por limiar |
