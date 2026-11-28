# 024 — raiders-fora-limite-despawn · As-Built

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [024-raiders-fora-limite-despawn-01-spec.md](024-raiders-fora-limite-despawn-01-spec.md)
**Spec técnica:** [024-raiders-fora-limite-despawn-02-spec-tech.md](024-raiders-fora-limite-despawn-02-spec-tech.md)
**Últimas reviews técnicas:** [01](024-raiders-fora-limite-despawn-03-spec-tech-review-01.md) · [02](024-raiders-fora-limite-despawn-03-spec-tech-review-02.md)
**Build inicial:** 2026-11-09

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `mods/TRL-DynamicSpawn/modded/Client/Patches/SpecialBotCapExemptionPatches.cs` | `SpecialWaveCapExemptPatch` (prefix em `BossSpawnerClass.Spawn`: `IgnoreMaxBots = true` para ondas de papel especial, exceto seita; log por chamada com valor antes/depois) e `SniperCapExemptPatch` (prefix em `BotSpawner.TryToSpawnInZoneInner`: `withCheckMinMax = false` para `marksman` com zona vazia). Cada patch expõe `Target` (`MethodBase`) para o `Plugin.cs` checar a existência |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Plugin.cs` | Habilita os dois patches só se o método alvo existir; `LogWarning` caso contrário (PA-01-06) |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Helpers/SpawnPointHelper.cs` | `IsNormalBotRole` / `IsSpecialRole` (fonte única da classificação) |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Components/BotDespawnManager.cs` | `IsSpecialBot` por papel; `CollectAliveHumans` + `_humansBuffer`; `_lastBubbleDist`; `IsGroupEligibleForTeleport` como ponto único de decisão (varredura e reconferência); varredura por grupo (avaliado uma vez); reconferência em `AttemptToTeleportGroup` (sem cooldown ao cancelar); desvio dos seguidores em disco de 1,5 m e queda para o ponto do jogo quando não há NavMesh a 1 m |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Components/DynamicSpawnManager.cs` | `Native wave found` com `IgnoreMaxBots(snapshot)`/`Trigger`/`Time`; log de nascimento especial e `RefreshDynamicCapNextFrame` (teto recalculado no frame seguinte, `_capRefreshPending`); `GetSpecialBotsCount` passa a usar `SpawnPointHelper.IsSpecialRole` e o `_normalBotRoles` foi removido |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Patches/Patches.cs` | CR-01-04: `DisableVanillaWavesPatch` usa `SpawnPointHelper.IsNormalBotRole` |

## Desvios da spec técnica

- **Seita:** o prefix usa `SpawnPointHelper.IsCultistRole(role)` (já existente no mod, mesmos cinco papéis) em vez de `BotSettingsRepoClass.IsSectant`; mesmo conjunto, sem acoplamento à classe do jogo.
- **`Target` estático:** os patches resolvem o `MethodBase` em um campo `static readonly Target` para o `Plugin.cs` testar `!= null` sem repetir a assinatura (PA-01-06), em vez de repetir `AccessTools.Method` no `Plugin.cs`.
- **Varredura:** a coleta de humanos da varredura passou a usar o mesmo `CollectAliveHumans` com `_humansBuffer` (PA-02-03); o buffer é reutilizado pela reconferência porque a varredura termina antes do esvaziamento da fila.
- **`_normalBotRoles` removido** de `DynamicSpawnManager` (a spec marcava a troca como opcional); `GetSpecialBotsCount` não muda de semântica.

## PA-NN-MM resolvidos durante o build

Reviews 01 e 02 já estavam com todos os pontos resolvidos na spec técnica antes do código; o build as implementa:

| ID | Resumo da implementação |
| --- | --- |
| PA-01-01 | Seita fora da isenção do teto |
| PA-01-02 | Log por `Spawn` com `IgnoreMaxBots(antes)`; `Native wave found` rotulado como snapshot |
| PA-01-03 | `RefreshDynamicCapNextFrame` no nascimento de especial |
| PA-01-04 | Tamanho da onda documentado (sem código) |
| PA-01-05 | Prefix de sniper sem guard de `IsGeneratingDynamicWave` |
| PA-01-06 | `Plugin.cs` checa a existência dos alvos |
| PA-02-01 | Desvio em disco e teto de 2,5 m |
| PA-02-02 | `_lastBubbleDist` escrita na varredura e lida na reconferência |
| PA-02-03 | `CollectAliveHumans` e `_humansBuffer` |
| PA-02-04 | Sem humano vivo: não elegível |
| PA-02-05 | `IsGroupEligibleForTeleport` único; `UnityEngine.AI.*` qualificado |

## Mudanças posteriores

- **CR-01-01** (code-review 01): `BotDespawnManager` limpa `_humansBuffer` em `StopLoop`, `ClearStaticState` e no `finally` de `AttemptToTeleportGroup`.
- **CR-01-02**: bloco de refresh do teto dentro do `try` de `OnBotCreatedSafetySnap`; flag só sobe se a corrotina foi criada.
- **CR-01-03**: `IsGroupEligibleForTeleport` em duas passadas (especial primeiro, depois bolha e visão).
- **CR-01-04**: `Patches.cs` e comentário de `SpawnPointHelper.cs` (fonte única de papéis comuns).

## Verificação de compilação

`dotnet build` do client em pasta temporária (sem bump de versão e sem instalar): 0 erros, 0 avisos. A compilação oficial (bump nos 4 lugares, build em `builds/`) fica para o `/compile-mod`, junto dos ajustes dos itens 021 e 022. A compilação 3.7.32 (2026-11-09) já inclui o 024 sem os ajustes da code-review 01; depois dos ajustes, verificação de build em pasta temporária: 0 erros e 0 avisos (recompilar oficialmente com bump 3.7.33).

## Pendente de validação manual (fora do escopo do `/code-mod`)

- Labs, mapa cheio de PMCs: disparar onda de Raider por tempo ou alavanca → log `Special wave Spawn ... IgnoreMaxBots(antes)=False -> true` e `Special bot created: pmcBot`; Raider em jogo.
- Cultista (raid noturna) segue o fluxo do jogo (sem isenção).
- Customs/Streets/Shoreline: snipers do início da raid nascem com o mapa no teto; zona bloqueada por sorteio de chance continua sem sniper; sem sniper duplicado na mesma zona.
- Despawn ligado: Raider, boss, guardas do Kaban e Bloodhound nunca entram na fila; grupo com um membro à vista ou dentro da bolha não é teleportado (log `Group teleport skipped`); grupo elegível vai junto para um único ponto (log `Teleporting GROUP`), nenhum membro a mais de 2,5 m; Scav/PMC comum continua elegível.
- Teto: log `Bot cap refreshed after special spawn` com `specialBots` ≥ Raiders vivos; sem laço de ondas de PMC depois de especiais nascerem e morrerem (P-6.2).
- Opção "desligar Raiders nativos" continua barrando; raid1 → sair → raid2 com a linha `Special wave Spawn` nas duas.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-09 | Build concluído via `/code-mod` |
| 2026-11-09 | Aplicação de 4 achados de code-review 01 via /apply-code-review — IDs: CR-01-01, CR-01-02, CR-01-03, CR-01-04 |
