# 022 — Watchdog Passivo e Telemetria de Latência de Inventário por Limiar

**Mod:** FIKA  
**Target / Fork:** `mods/FIKA/modded-V3-instavel/`  
**Status:** Backlog  
**Criado:** 2026-09-28  

## Visão geral

O Watchdog de inventário (introduzido no item 002) possui um timer rígido de 5.0 segundos (`CallbackTimeoutSeconds = 5.0f`). Sob rajadas de spawn de bots ou flutuações normais de rede, o processamento e retorno autoritativo do Host podem levar entre 5 e 8 segundos.

Aos 5.0 segundos cravados, o Watchdog expirava o callback do cliente prematuramente, forçava `EOperationStatus.Failed` localmente e registrava a operação em `_recentlyTimedOutOperationIds`. Quando a confirmação legítima do Host (`EOperationStatus.Succeeded`) finalmente chegava milissegundos depois, o cliente a descartava no lixo como "pacote tardio ignorado". Esse curto-circuito artificial deixava itens piscando indefinidamente na interface ou presos num falso desync, gerando a necessidade indevida de toda uma cadeia de patches secundários (007, 012, 018).

Este item substitui o comportamento agressivo de auto-dreno por um **Watchdog Passivo com Telemetria Silenciosa por Limiar**: as operações não são mais canceladas na marra nem forçadas a falhar; o cliente aguarda pacientemente a entrega confiável do transporte (`ReliableOrdered`), permitindo que a animação e o inventário se assentem naturalmente. O sistema opera 100% silencioso no caminho normal (< 3.0s), e emite avisos pontuais e limpos apenas quando detectar latência anômala.

## Comportamento atual

- `CleanupExpiredCallbacks()` roda periodicamente em `WaitingForCallback`.
- Se `currentTime - registeredTime > 5.0s`, o callback é removido de `OperationCallbacks` e invocado com `Failed ("Network operation timed out")`.
- Ao receber o pacote tardio (`HandleCallbackFromServer:1938-1941`), o FIKA loga aviso e joga o pacote do servidor fora, consolidando o desync.
- Itens ficam piscando na interface porque a UI do EFT aguarda a conclusão da operação que foi abortada localmente.

## Comportamento desejado

- Operações de inventário e proceed callbacks **não são abortadas nem forçadas a falhar por tempo**.
- O cliente aguarda a entrega natural e ordenada do LiteNetLib. Assim que o servidor responde, a operação conclui com o status real emitido pelo Host (`Succeeded`), e o item para de piscar sozinho na tela.
- **Telemetria por Limiar (Zero Overhead / Sem Poluição):**
  - **Caminho normal (< 3.0s):** Silêncio absoluto (nenhum log emitido, zero alocação de memória no Heap).
  - **Aviso de Fila (> 3.0s):** Se uma operação ultrapassar 3.0s, o sistema emite um único log informativo: `[Fika-Inv] AVISO: Operação #{id} aguardando confirmação do Host há {tempo:F1}s (fila ocupada)...`
  - **Confirmação Recuperada:** Quando a operação atrasada (> 3.0s) finalmente for respondida com sucesso pelo Host, emite: `[Fika-Inv] SUCESSO: Operação #{id} sincronizada e concluída após {tempo:F1}s!`
- No encerramento da raid (`OnDestroy`), todas as filas e timestamps pendentes são descartados normalmente para evitar leaks de memória.

## Critérios de aceite

- [ ] Operações de inventário que demoram entre 5 e 10 segundos para responder (sob carga pesada de bots) não sofrem mais auto-dreno falso de timeout.
- [ ] O item para de piscar sozinho na UI assim que o pacote do Host é processado.
- [ ] Não há emissão de logs informativos para operações rápidas normais (< 3.0s).
- [ ] Operações com latência superior a 3.0s emitem exatamente uma linha de aviso e uma de confirmação na conclusão.
- [ ] **Fika/multiplayer:** Funciona identicamente tanto no Host quanto nos clientes convidados.
- [ ] **Estado entre raids:** Teardown no fim da raid limpa as coleções de timestamps sem vazamento entre raids.

## Corner cases

- [ ] A operação recebe `Started` antes de `Succeeded` — o timestamp é preservado até o status final (`Finished`).
- [ ] A conexão cai por completo (queda de rede total) — o teardown do fim da raid limpa a fila ao invés de deixá-la órfã.
- [ ] Múltiplas operações pendentes simultâneas — cada operação é rastreada individualmente por seu `CallbackId`.

## Fora de escopo

- Invasão de raid em andamento (Item 010).
- Alterações no transporte LiteNetLib (já mantido em canais estáveis pelo Item 013).

## Referências

- [`mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:85-192`](../../modded-V3-instavel/Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs#L85-L192) (`CleanupExpiredCallbacks`)
- [`mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1926-1946`](../../modded-V3-instavel/Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs#L1926-L1946) (`HandleCallbackFromServer`)
- Histórico dos Itens 002, 007 e 013.

## Histórico

| Data | Evento |
|---|---|
| 2026-09-28 | Item criado via `/add-backlog-item` — formaliza a transição do Watchdog agressivo (5s) para Watchdog Passivo com telemetria por limiar |
