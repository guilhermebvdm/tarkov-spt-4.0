# 027 — teleporte-combate-limpeza · As-Built

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [027-teleporte-combate-limpeza-01-spec.md](027-teleporte-combate-limpeza-01-spec.md)
**Spec técnica:** [027-teleporte-combate-limpeza-02-spec-tech.md](027-teleporte-combate-limpeza-02-spec-tech.md)
**Últimas reviews técnicas:** [01](027-teleporte-combate-limpeza-03-spec-tech-review-01.md)
**Build inicial:** 2026-11-09

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Components/BotDespawnManager.cs` | `IsGroupEligibleForTeleport(..., bool count)` com grupo em formação (029), saída do mapa (`LeaveData.WannaLeave`) e combate (`IsBotInCombat`) na primeira passada; contadores `_skippedCombat/_skippedForming/_skippedLeaving` zerados por varredura e um resumo em debug; `IsSainEnemyActive` (`GoalEnemy` do SAIN por reflection cacheada); `WipeMemoryResidue` pela propriedade `LastEnemy`; `ForceBackToPatrol` com `Unpause` + `RefreshStatus`, sem mexer em bot em saída, log de `Status` antes/depois; remoção do `ComeToPatrol` por reflection; `StartCorePoint` atualizado logo após o teleporte e antes do reset; avisos únicos `_warnedWipeFailed/_warnedPatrolFailed` limpos em `StartLoop` e `ClearStaticState` |

## Desvios da spec técnica

- **SAIN:** a spec indicava `EnemyController.ActiveEnemy` como candidato a confirmar. No SAIN do repositório essa propriedade não existe. O alvo atual é `GoalEnemy`, propriedade pública do próprio `BotComponent` (`mods/SAIN/modded/SAIN/Components/BotComponent.cs:111`, também em `SAINEnemyController.cs:224`). A leitura usa o `BotComponent`, sem passar pelo `EnemyController`.
- **Log de patrulha:** a linha `Patrol after teleport: status A -> B` (debug) sai uma vez por bot teleportado, em vez de antes/depois por varredura. É o dado que a spec pede para confirmar o efeito de `RefreshStatus`.
- **Mensagens de log em inglês** (`Teleport scan: skipped combat=... forming=... leaving=...`), no padrão das demais linhas `[TRL]` do arquivo.
- **Avisos únicos** zerados também em `StartLoop` (início de raid), além de `ClearStaticState`.

## PA-NN-MM resolvidos durante o build

| ID | Resumo da implementação |
| --- | --- |
| PA-01-01 | Combate também pelo SAIN (`GoalEnemy` do `BotComponent`, ver desvio) |
| PA-01-02 | Tiro ouvido pela janela do jogo (`IsUnderFire`); dano e avistamento com 15 s |
| PA-01-03 | `count:false` na reconferência; contadores só na varredura |
| PA-01-04 | `StartCorePoint` gravado depois do teleporte e antes de `SafeResetBotForTeleport` |

## Mudanças posteriores

(vazio inicialmente — preenchido por `/apply-code-review`)

## Verificação de compilação

`dotnet build` do cliente em pasta temporária (sem bump de versão e sem instalar): 0 erros, 0 avisos.

## Pendente de validação manual (fora do escopo do `/code-mod`)

- Despawn ligado: grupo em tiroteio longe do jogador não é teleportado (resumo `skipped combat=N`); depois de cerca de 15 s sem combate, ele volta a ser elegível.
- `LastEnemyTimeSeen`: se o resumo mostrar quase todos os bots "em combate" o tempo todo, a semântica inferida está errada (ver §7 da spec).
- Bot teleportado volta a patrulhar: a linha `Patrol after teleport` mostra o `Status` antes e depois.
- `StartCorePoint updated ... connectionGroup A -> B` aparece; os bots teleportados andam normalmente pelo novo local.
- Bot com ordem de saída do mapa não é teleportado nem tem a saída cancelada (`skipped leaving`).

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-09 | Build concluído via `/code-mod` |
