# 029 — Barreira de registro do invasor no handshake de entrada · As-Built
> **Nota 2026-11-17:** o fork `modded-V4-teste-sync` citado neste documento foi migrado inteiro para `modded-V4/` (Fika.Core 2.10.6) e pode ser apagado. Onde o texto diz `modded-V4-teste-sync`, leia `modded-V4`; frases como "não aplicado no `modded-V4`" descrevem o estado da época.

**Mod:** FIKA
**Fork:** `mods/FIKA/modded-V4-teste-sync/`
**Spec funcional:** [029-passaporte-sincronizacao-invasor-01-spec.md](029-passaporte-sincronizacao-invasor-01-spec.md)
**Spec técnica:** [029-passaporte-sincronizacao-invasor-02-spec-tech.md](029-passaporte-sincronizacao-invasor-02-spec-tech.md)
**Última review técnica:** [029-passaporte-sincronizacao-invasor-03-spec-tech-review-01.md](029-passaporte-sincronizacao-invasor-03-spec-tech-review-01.md)
**Build inicial:** 2026-10-22

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod` e atualizado por `/apply-code-review`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados (build inicial)

Paths relativos a `mods/FIKA/modded-V4-teste-sync/Fika-Plugin/Fika.Core/`.

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `Networking/Packets/Backend/PlayerRegistrationPacket.cs` | Pacote pergunta/resposta (5 bytes, `TryGet*` + `Valid`) |
| MODIFICADO | `Networking/FikaClient.cs` | `RegisterPacket<PlayerRegistrationPacket>` e campo `_confirmedRegistrationNetId` |
| MODIFICADO | `Networking/FikaClient.Callbacks.cs` | `OnPlayerRegistrationPacketReceived` (com `try/catch`) e `IsRegistrationConfirmed(int)` |
| MODIFICADO | `Networking/FikaServer.cs` | `RegisterPacket<PlayerRegistrationPacket, NetPeer>` |
| MODIFICADO | `Networking/FikaServer.Callbacks.cs` | `OnPlayerRegistrationPacketReceived`: responde sempre via `SendDataToPeer` |
| MODIFICADO | `Main/Components/CoopHandler.cs` | `public bool IsPlayerFullyRegistered(int netId)` (API aditiva) |
| MODIFICADO | `Main/GameMode/ClientGameController.cs` | `WaitForHostRegistration` + chamada no fim de `WaitForOtherPlayersToLoad` |
| MODIFICADO | `Main/Components/SpawnProtectionController.cs` | `ActivationFallbackSeconds` 15 → 90 (item 026, [Fix 03](../026-godmode-temporario-spawn-invasor/026-godmode-temporario-spawn-invasor-06-fix-03.md)) |
| MODIFICADO | `FikaPlugin.cs`, `Fika.Core.csproj` | Versão 2.8.1 → 2.9.0 |

Fora do código: `mods/FIKA/backlog/026-godmode-temporario-spawn-invasor/026-godmode-temporario-spawn-invasor-06-fix-03.md` (CRIADO).

**Build (2026-10-22 23:44):** `Fika.Core.dll` 2.9.0.0, 2.024.960 bytes, 0 erros (cópia arquivada `Fika.Core-261022-2344.dll`); `FikaServer.dll` sem mudança de código, recompilado. O projeto `Fika.Headless` continua sem compilar por referências ausentes (`spt-reflection`, `spt-core` etc.), falha pré-existente sem relação com este item; o `Fika.Headless.dll` em `builds/client/` é o de 2026-10-12. Cópia dos DLLs 2.8.1 do V4 em `mods/FIKA/builds/backup-V4-2.8.1/`. `node scripts/check-packet-hashes.js`: `PlayerRegistrationPacket` = 47853, sem colisão.

## PA-NN-MM resolvidos durante o build

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | C — Erro de lógica · 🔴 | `WaitForHostRegistration` não lança: aos 60 s registra erro e mostra notificação, repetida a cada 30 s, e continua esperando |
| PA-01-02 | B — Edge case · 🟢 | Risco residual do fallback acima de 90 s documentado na spec técnica §7 e no Fix 03 do 026 |
| PA-01-03 | A — Gap · 🟢 | Sem código: evidência de log registrada na spec funcional |
| PA-01-04 | A — Gap · 🟢 | Sem código: T5 descrito na spec técnica §8 |

## Mudanças posteriores

### Code review 01 (2026-10-23)

- Aplicado: CR-01-01 — `Main/GameMode/ClientGameController.cs` loga erro se `_localPlayer` for nulo em vez de pular a barreira em silêncio.
- Pendente: CR-01-02 (texto de aviso fora do sistema de locale — dívida).

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-22 | Build concluído via `/code-mod` e compilado via `/compile-mod FIKA --src modded-V4-teste-sync` (sem instalar no jogo). Testes em raid T1–T7 pendentes. |
| 2026-10-23 | DLL 2.9.0 substituído pelo 2.10.0, que soma o item 030 no mesmo fork; o código do 029 não mudou. Testar 029 e 030 juntos com o 2.10.0. |
| 2026-10-23 | `/apply-code-review` rodada 01: CR-01-01 aplicado. `Fika.Core.dll` 2.10.1 (inclui 029 + 030), 0 erros. |
