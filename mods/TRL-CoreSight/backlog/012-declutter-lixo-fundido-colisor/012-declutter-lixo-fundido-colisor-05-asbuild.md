# 012 — Declutter: lixo fundido pelo jogo e Collider residual · As-Built

**Mod:** TRL-CoreSight
**Spec funcional:** [012-declutter-lixo-fundido-colisor-01-spec.md](012-declutter-lixo-fundido-colisor-01-spec.md)
**Spec técnica:** [012-declutter-lixo-fundido-colisor-02-spec-tech.md](012-declutter-lixo-fundido-colisor-02-spec-tech.md)
**Última review técnica:** [012-declutter-lixo-fundido-colisor-03-spec-tech-review-01.md](012-declutter-lixo-fundido-colisor-03-spec-tech-review-01.md)
**Build inicial:** 2026-11-23

## Arquivos alterados (build final — ver "Redesenho" abaixo)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/TRL-CoreSight/modded/Core/DeclutterManager.cs` | `TimeSlicedScanRoutine` passa a rastrear o `Collider` residual de peças já fundidas (achadas via `validRenderers.Count == 0`, antes só contabilizadas); `TrackedClutterItem` ganha `Colliders`/`OriginalColliderStates`; `ApplyDeclutterStates`/`RestoreItem` tratam `Collider` igual a `Renderer`; `EvaluateGameObject` pula a checagem de altura/volume pra objetos `"Baked_mesh_..."`; contador de peças descartadas por falta de `Renderer` somado ao log final |
| MODIFICADO | `mods/TRL-CoreSight/modded/Plugin.cs` | Versão `0.4.19` → `0.4.21` (patch removido na versão final; nenhuma linha nova de registro) |
| MODIFICADO | `mods/TRL-CoreSight/modded/TRL-CoreSight.csproj` | Versão `0.4.21` |
| **REMOVIDO** | `mods/TRL-CoreSight/modded/Patches/GarbageBakePatch.cs` | Confirmado em raid real que `GClass1042.Add` nunca dispara em runtime (CR-01-01) — patch nunca executaria |

## Redesenho pós-teste em raid (2026-11-23)

Build intermediário 0.4.21 (só diagnóstico, sem mutação) foi instalado e testado numa raid real pelo usuário (`E:\Tarkov Red Line\BepInEx\LogOutput.log`). Resultado: **zero** disparos de `GClass1042.Add`, confirmando `CR-01-01` — a fusão acontece em tempo de criação do mapa, não durante a raid. A varredura registrou **338.438** objetos avaliados, **6.812** detritos escondidos, **3.356** descartados por falta de `Renderer` (a escala real do problema). Como peça original e objeto fundido já existem na árvore do mapa desde o início da raid, a correção foi simplificada: tudo resolvido dentro da `TimeSlicedScanRoutine` já existente, sem nenhum ponto de patch novo. `GarbageBakePatch.cs`/`OnPieceBaked`/`ApplySingleItemHide` (da primeira versão) foram removidos.

## PA-01-MM / CR-01-MM resolvidos

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | C — Erro de Lógica · 🔴 | `GClass1042.Reset()`/`Dictionary_0`/`Dictionary_1` nunca tocados — mantido no redesenho |
| PA-01-02 | B — Edge Case · 🟡 | Superado pelo redesenho — não há mais busca por nome nem dependência de cache entre raids |
| PA-01-03 | C — Erro de Lógica · 🟢 | N/A — Prefix/Postfix removidos no redesenho |
| CR-01-01 | C — Gap vs. spec · 🟠 | Confirmado em raid real: `GClass1042.Add` nunca dispara; patch removido |
| CR-01-02 | B — Bug latente · 🟠 | `EvaluateGameObject` pula a checagem de altura/volume pra objetos `"Baked_mesh_..."` |
| CR-01-03 | D — Arquitetura · 🟢 | N/A — código que tinha o risco de duplicação foi removido |

## Mudanças posteriores

(vazio — preenchido por `/apply-code-review`, se houver rodada futura)

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-23 | Build concluído via `/code-mod` manual — compilado com 0 erros e 0 avisos |
