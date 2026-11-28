# 022 — pausar-ondas-durante-join-peer · As-Built

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [022-pausar-ondas-durante-join-peer-01-spec.md](022-pausar-ondas-durante-join-peer-01-spec.md)
**Spec técnica:** [022-pausar-ondas-durante-join-peer-02-spec-tech.md](022-pausar-ondas-durante-join-peer-02-spec-tech.md)
**Última review técnica:** [022-pausar-ondas-durante-join-peer-03-spec-tech-review-01.md](022-pausar-ondas-durante-join-peer-03-spec-tech-review-01.md)
**Build inicial:** 2026-10-23

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `mods/TRL-DynamicSpawn/modded/Client/Patches/PeerJoinPausePatches.cs` | `PeerConnectedPausePatch` + `PeerDisconnectedPausePatch` — soft-dependency por nome sobre `Fika.Core.Networking.FikaServer` (`OnPeerConnected`/`OnPeerDisconnected`), chamam `DynamicSpawnManager.OnPeerJoinStarted()`/`OnPeerJoinEnded()` |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Plugin.cs` | Registro dos 2 patches novos, protegidos por `PeerConnectedPausePatch.TargetType != null` (mesmo guard de `CoopGameStopPatch`) |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Components/DynamicSpawnManager.cs` | Estado e métodos da pausa (`IsJoinPauseActive`, `OnPeerJoinStarted/Ended`, `TryStartJoinPauseWatcherIfNeeded`, `JoinPauseWatcherCoroutine`, teto de 90s); chamada de catch-up no fim de `Init()`; reset em `ClearStaticState()`; guarda de pausa em `SpawnHordeLoop` antes do trigger de onda |

**Desvio da spec técnica:** o stub propunha um `ResetJoinPauseState()` público chamado separadamente nos hooks de fim de raid. `DynamicSpawnManager.ClearStaticState()` já existe e já é chamado por `RaidLifecycle.OnRaidEnd` (cobrindo também `OnWorldDestroyed`), então as três linhas de reset entraram direto nele — mesmo efeito, sem método público a mais.

## PA-NN-MM resolvidos durante o build

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | C — Erro de Lógica · 🔴 | `TryStartJoinPauseWatcherIfNeeded()` extraído e chamado também no fim de `Init()`, pegando o peer que conecta antes da injeção do componente (evita pausa presa pra sempre) |
| PA-01-02 | B — Edge Case · 🟢 | Não aplicado (opcional, só nota de risco em §7 da spec técnica; sem mudança de código) |

## Mudanças posteriores

| Ref | Arquivo | Mudança |
| --- | --- | --- |
| CR-01-01 | `modded/Client/Components/DynamicSpawnManager.cs` | fim de `Init()` zera `_pendingPeerJoins` (peers do início da raid) com log, no lugar do catch-up de watcher (substitui o ponto de chamada da PA-01-01) |
| CR-01-04 | `modded/Client/Plugin.cs` | guard dos patches de pausa checa também os métodos alvo |

Aceitos como dívida: CR-01-02 (desconexão de terceiro encerra a pausa), CR-01-03 (detecção por contagem mascarável por morte simultânea).

## Pendente de validação manual (fora do escopo do `/code-mod`)

- Compilar (`/compile-mod TRL-DynamicSpawn`, build local) e confirmar 0 erros/0 avisos novos.
- Raid solo: nenhuma mudança de comportamento (patches nunca habilitam sem `FikaServer`).
- Host FIKA com 1 peer entrando em raid em andamento, host em déficit de bots: nenhum `Triggering ... Warmup Wave` novo entre conectar e aparecer vivo; log de resumo `N onda(s) adiada(s)` ao fim da pausa.
- Peer desconecta no meio do carregamento: pausa encerra sem esperar os 90s.
- 2 peers entrando quase juntos: pausa só libera quando os dois aparecerem vivos (ou no teto).
- raid1 → sair → raid2 com join em ambas: sem estado preso.
- Confirmar no log do FIKA que `took an abnormal amount of time to load` deixa de aparecer para bots nascidos na janela do join.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-23 | Build concluído via `/code-mod` |
| 2026-10-23 | Aplicação de 2 achados de code-review 01 via /apply-code-review — IDs: CR-01-01, CR-01-04 |
