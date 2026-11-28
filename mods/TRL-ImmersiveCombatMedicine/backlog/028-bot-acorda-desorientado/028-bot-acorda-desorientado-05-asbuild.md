# 028 — Bot acorda do desmaio desorientado · As-Built

**Mod:** TRL-ImmersiveCombatMedicine
**Spec funcional:** [028-bot-acorda-desorientado-01-spec.md](028-bot-acorda-desorientado-01-spec.md)
**Spec técnica:** [028-bot-acorda-desorientado-02-spec-tech.md](028-bot-acorda-desorientado-02-spec-tech.md)
**Última review técnica:** [028-bot-acorda-desorientado-03-spec-tech-review-01.md](028-bot-acorda-desorientado-03-spec-tech-review-01.md)
**Build inicial:** 2026-11-10

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod` e atualizado por `/apply-code-review`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

**Versão:** ICM **1.16.1** (build inicial 1.16.0) (`modded-V5`, `dotnet build -c Release`: 0 erros, 0 avisos). DLL em `mods/TRL-ImmersiveCombatMedicine/builds/V5-1.16.0/TRLImmersiveCombatMedicine.dll`. Não instalada no jogo (deploy manual do usuário).

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/TraumaBotDaze.cs` | Máquina de estados por bot: `Begin`/`Tick`/`End`/`ResetAll`, supressão da fase 1 (`BlockFor`, `SprintPause`, `LoseTarget`, `MovementPause`, cap 1002) e recuperação por `Settings.Current.Apply/Dismiss` em passos de 0,5 s |
| CRIADO | `mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/BotDazeGrenadePatch.cs` | Prefix em `BotGrenadeController.DoThrow`: bot desorientado não arremessa granada |
| MODIFICADO | `mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/MovementPatches.cs` | `Begin` no despertar do bot (ramo `IsAI`) e `Tick` no topo do Postfix (gated por `ActiveCount`) |
| MODIFICADO | `mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/SpeedLimitPatches.cs` | (CR-01-01) `CanSprintPatch` bloqueia sprint na fase 1 do bot desorientado |
| MODIFICADO | `mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/TraumaState.cs` | `ResetAll()` chama `TraumaBotDaze.ResetAll()` (início e fim de raid) |
| MODIFICADO | `mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/TraumaPurge.cs` | Audit de resíduo inclui `botDaze` |
| MODIFICADO | `mods/TRL-ImmersiveCombatMedicine/modded-V5/TRLImmersiveCombatMedicinePlugin.cs` | 7 `ConfigEntry` da seção `13. Bots (Desmaio)` + bump 1.16.0 |
| MODIFICADO | `mods/TRL-ImmersiveCombatMedicine/modded-V5/TRL-ImmersiveCombatMedicine.csproj` | `<Version>` 1.16.0 |
| MODIFICADO | `mods/TRL-ImmersiveCombatMedicine/PROPRIEDADES.md` | Seção 13 documentada |

## PA-NN-MM resolvidos durante o build

> Todos os 9 pontos da review 01 (aceitos antes do build) foram aplicados já na spec técnica e implementados assim.

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | C — Erro · 🟡 | Sem tipo ofuscado no código: `var settings = bo.Settings?.Current` |
| PA-01-02 | A — Gap · 🟡 | `Begin` chama `SuppressIdle` (bloqueio de tiro já no frame do despertar) |
| PA-01-03 | B — Edge · 🟡 | `LoseTarget` em todo tick da fase 1 |
| PA-01-04 | A — Gap · 🟡 | Log `[Daze] fim da fase 1 deslocamento=…m` para o teste ≤ 3 m; plano B documentado na spec |
| PA-01-05 | B — Edge · 🟡 | **Não implementado no código** — é teste de jogo (pé/agachado em ≤1 s); fallback `SetPose(1f)` + `BotLay.IsLay=false` só entra se o teste falhar |
| PA-01-06 | A — Gap · 🟢 | TODO fechado (SAIN usa `Apply/Dismiss`); resta calibração |
| PA-01-07 | A — Gap · 🟢 | Contrato com o Cortex registrado na spec técnica §7 |
| PA-01-08 | C — Erro · 🟢 | `__instance.BotOwner_0` direto (campo público de `GClass429`) |
| PA-01-09 | A — Gap · 🟢 | `End` idempotente (não remove entrada nova do mesmo id); `ResetAll` sobre cópia das chaves |

## Pendente em jogo (testes da spec técnica §8)

- Teste 1 (cenário do relato, ≥2 s sem disparo) · Teste 2 (fase 1: sem sprint, cambaleio, sem granada, mira baixada, em pé em ≤1 s, ≤3 m) · Teste 3 (**calibração** dos coeficientes "pior nível": ≤10% de acerto a 10 m no início da fase 2) · Teste 4 (morte/despawn por fase, re-desmaio, raid1→raid2 com audit `botDaze=0`) · Teste 5 (Fika: host e headless; client com versão antiga).
- Constantes de calibração em `TraumaBotDaze.cs` (`WorstPrecicing`, `WorstAccuraty`, `WorstScatter`, `WorstPriorityScatter`, `WorstTriggerDelay`).

## Mudanças posteriores

> Atualizado por `/apply-code-review` a cada rodada.

### Rodada 01 de code-review (2026-11-10) — v1.16.1

| ID | Resumo | Arquivos |
| --- | --- | --- |
| CR-01-01 | Bot desorientado também bloqueia sprint pelo getter `CanSprint` (cobre SAIN) | `SpeedLimitPatches.cs` |
| CR-01-02 | `Tick` roda antes do master do ICM: desligar o mod não deixa efeito preso | `MovementPatches.cs` |
| CR-01-03 | Erro no `Tick` encerra a entrada do bot (1 linha de erro, valores restaurados) | `TraumaBotDaze.cs` |

CR-01-04 (opção avançada para calibrar) ficou pendente/opcional. DLL: `builds/V5-1.16.1/TRLImmersiveCombatMedicine.dll` (1.16.1, 0 erros/0 avisos).

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-10 | Build concluído via `/code-mod` (1.16.0, 0 erros/0 avisos) |
| 2026-11-10 | Aplicação de 3 achados de code-review 01 via /apply-code-review — IDs: CR-01-01, CR-01-02, CR-01-03 (v1.16.1) |
