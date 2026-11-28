# 002 — Loop de NullReferenceException em LootContainerAction.SumSquadLootedAlive · As-Built

**Mod:** ORBIT
**Spec funcional:** [002-loop-nullreference-squad-loot-01-spec.md](002-loop-nullreference-squad-loot-01-spec.md)
**Spec técnica:** [002-loop-nullreference-squad-loot-02-spec-tech.md](002-loop-nullreference-squad-loot-02-spec-tech.md)
**Última review técnica:** [002-loop-nullreference-squad-loot-03-spec-tech-review-01.md](002-loop-nullreference-squad-loot-03-spec-tech-review-01.md)
**Build inicial:** 2026-10-19

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod`.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/ORBIT/modded/Orbit/Helpers/MiscHelpers.cs` | Novo `static class UnityNullExtensions` com `IsUnityNull(this Object)` — detecta corretamente o "fake null" do Unity (objeto destruído, referência C# ainda não-nula). |
| MODIFICADO | `mods/ORBIT/modded/Orbit/Tasks/Actions/LootContainerAction.cs` | `SumSquadLootedAlive` troca `m.Player?.gameObject` por `IsUnityNull()` nos dois níveis (Player e GameObject) — corrige a causa raiz do `NullReferenceException`. `Update()` envolve `UpdateAgent(agent)` em `try/catch` throttled (`TimePacing`, 10s) — isola falhas por agente sem travar os demais no mesmo tick. |
| MODIFICADO | `mods/ORBIT/modded/Orbit/Patches/Lifecycle.cs` | `OrbitTickPatch.Postfix` envolve `orbit.Update()` em `try/catch` throttled (`TimePacing`, 10s) — rede de segurança geral contra qualquer excepção não prevista no tick principal de IA. |
| MODIFICADO | `mods/ORBIT/modded/Orbit/Plugin.cs` | `OrbitVersion` `1.2.1` → `1.2.2`. |

## PA-NN-MM resolvidos durante o build

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 (review técnica 01) | B — Edge Case · 🟡 Importante | Resolvido antes do build, direto na spec técnica (§5, stub 3): `try/catch` por agente ganhou throttle (`TimePacing`) — sem ele, reproduziria em escala menor o mesmo padrão de spam de log que causou stuttering real no item 023 do FIKA. |

## Notas de build

Build real feito via `dotnet build -c Release -p:SptRoot="E:/Tarkov Red Line"` (não via `/compile-mod` — o script do repo não passa a propriedade MSBuild `SptRoot` que o `Orbit.csproj` usa pra resolver referências e pro próprio `PostBuild`; incompatibilidade de convenção entre o script e este mod especificamente, pré-existente, fora do escopo deste item). O `PostBuild` do `Orbit.csproj` copia o `.dll`/`.pdb` automaticamente pro `BepInEx/plugins/ORBIT/` do `SptRoot` configurado — a instalação no jogo aconteceu como efeito colateral direto de confirmar que o build compilava sem erros.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-19 | Build concluído via `/code-mod` — `ORBIT.dll` v1.2.2. Build + instalação confirmados (`dotnet build -p:SptRoot=...`, 0 erros, 0 warnings). Validação in-game pendente. |
