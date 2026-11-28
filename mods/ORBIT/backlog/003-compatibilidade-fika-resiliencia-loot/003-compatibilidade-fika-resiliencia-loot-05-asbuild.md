# 003 — Compatibilidade com FIKA e Resiliência em Rotinas de Loot · As-Built

**Mod:** ORBIT  
**Target:** modded-V2  
**Fork:** modded-V2  
**Spec funcional:** [003-compatibilidade-fika-resiliencia-loot-01-spec.md](003-compatibilidade-fika-resiliencia-loot-01-spec.md)  
**Spec técnica:** [003-compatibilidade-fika-resiliencia-loot-02-spec-tech.md](003-compatibilidade-fika-resiliencia-loot-02-spec-tech.md)  
**Última review técnica:** [003-compatibilidade-fika-resiliencia-loot-03-spec-tech-review-01.md](003-compatibilidade-fika-resiliencia-loot-03-spec-tech-review-01.md)  
**Build inicial:** 2026-11-02  

> Documentação **pós-implementação**. Reflete o estado real do código entregue no fork `modded-V2` do ORBIT. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/ORBIT/modded-V2/Orbit/Orbit.csproj` | Bump SemVer para `1.2.3`, referências locais de compilação e remoção do PostBuild externo de cópia. |
| MODIFICADO | `mods/ORBIT/modded-V2/Orbit/Plugin.cs` | Bump SemVer da constante `OrbitVersion = "1.2.3"`. |
| MODIFICADO | `mods/ORBIT/modded-V2/Orbit/Looting/ILootHandler.cs` | Adição da propriedade `InvalidTargetEncountered` para comunicação de alvos inválidos/fantasmas. |
| MODIFICADO | `mods/ORBIT/modded-V2/Orbit/Looting/OrbitLootHandler.cs` | Implementação de `IsBotAliveAndValid()`, proteção em freeze/unfreeze/sync de armas, guarda e captura de NRE em transações do FIKA e descarte de item solto nulo. |
| MODIFICADO | `mods/ORBIT/modded-V2/Orbit/Tasks/Actions/LootContainerAction.cs` | Blindagem completa de acessos com `player.IsUnityNull()`, descarte imediato de waypoints fantasmas e proteção no construtor de `BotLootState`. |
| MODIFICADO | `mods/ORBIT/modded-V2/Orbit/Looting/WeaponSwap/RigScorer.cs` | Suporte a plate carriers com `ArmorHolderComponent` na detecção de coletes blindados (`IsArmoredRig`). |
| MODIFICADO | `mods/ORBIT/modded-V2/Orbit/Looting/WeaponSwap/RigSwapper.cs` | Validação de incompatibilidade com armadura corporal (`ArmorVest`), ordenação por área de células e rollback seguro em caso de falha de swap. |
| MODIFICADO | `mods/ORBIT/modded-V2/Orbit/Looting/WeaponSwap/WeaponSwapper.cs` | Guarda de vida e tratamento de exceção síncrona `NullReferenceException` ao despachar `TryRunNetworkTransaction`. |

## PA-NN-MM resolvidos durante o build

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | B — Edge Case · 🔴 | Dupla proteção em transações de inventário: guarda `IsBotAliveAndValid()` prévia + bloco defensivo `try/catch (NullReferenceException)` interceptando cancelamentos do FIKA sem travar. |
| PA-01-02 | A — Gap · 🟡 | Purgado imediato do waypoint com `waypointSystem.RemoveWaypoint(location.Id)` e expiração de timer de objetivo quando item solto nulo/fantasma é encontrado. |
| PA-01-03 | B — Edge Case · 🟡 | Validação prévia de incompatibilidade com `ArmorVest` antes da transferência de itens + ordenação decrescente por área no empacotamento + rotina reversa de rollback em caso de falha de swap. |

## Mudanças posteriores

### Rodada 01 de Code Review (`CR-01`) — 2026-11-02

Aplicação de 4 achados via `/apply-code-review`:
- **CR-01-01 (🟡 Médio):** Validação de bot vivo logo após o delay assíncrono de acomodação de 2,5s em `WeaponSwapper.cs:397`.
- **CR-01-02 (🟡 Médio):** Compactação e limpeza de linhas em branco residuais em `BotLootState.Begin` em `LootContainerAction.cs:792`.
- **CR-01-03 (🟡 Médio):** Adicionado target `StageModBuild` no `Orbit.csproj:80-84` para gerar artefatos em `mods/ORBIT/builds/v1.2.3/` mantendo isolamento de `SPT`.
- **CR-01-04 (🟢 Menor):** Inserido comentário de rastreabilidade `// ref: Assembly-CSharp/EFT/InteractionsHandlerClass.cs:QuickFindAppropriatePlace` em `RigSwapper.cs:240`.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-02 | Fork `modded-V2` criado a partir de `modded`, correções implementadas e compiladas com sucesso (SemVer `1.2.3`). |
| 2026-11-02 | Aplicação de 4 achados de code-review 01 via `/apply-code-review` — IDs: `CR-01-01`, `CR-01-02`, `CR-01-03`, `CR-01-04`. Compilação e staging validados com êxito. |
