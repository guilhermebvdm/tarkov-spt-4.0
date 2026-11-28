# 020 — pmc-preso-zona-raider-labs · Code Review 01

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [020-pmc-preso-zona-raider-labs-01-spec.md](020-pmc-preso-zona-raider-labs-01-spec.md)
**Spec técnica:** [020-pmc-preso-zona-raider-labs-02-spec-tech.md](020-pmc-preso-zona-raider-labs-02-spec-tech.md)
**Asbuild:** [020-pmc-preso-zona-raider-labs-05-asbuild.md](020-pmc-preso-zona-raider-labs-05-asbuild.md)
**Data:** 2026-10-21

> Análise crítica do código implementado por `/code-mod`. Cada achado recebe um ID `CR-01-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

**Memória consultada:** topo de `mods/TRL-DynamicSpawn/memory/sessions.md` — snapshot de 2026-09-04, desatualizado (não reflete itens 016-020 desta sessão); nenhuma pendência 🔴 bloqueante que afete este item.
**Docs técnicos lidos:** `docs/technical/spt-antipatterns.md` (obrigatório) — nenhuma violação encontrada (nenhum Harmony patch, nenhum estado estático novo, nenhuma reflection introduzida).

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 1 · Total: 1

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-01-01 | F — Melhoria opcional | 🟢 Menor | Filtro de pool aloca `List<BotZone>` em todo mapa, não só na Labs | ✅ Aplicado em 2026-10-21 |

## Categorias

- **A — Crítico** — bug grave, crash garantido, corrupção de estado, security issue.
- **B — Bug latente** — comportamento errado em cenário plausível, não acionado pelo caminho golden.
- **C — Gap vs. spec** — código não implementa critério de aceite, corner case, ou AC da spec.
- **D — Arquitetura** — viola padrões do repo, duplica código, leak de estado, abuso de reflection.
- **E — Legibilidade/manutenção** — nomes ruins, comentário "porquê" ausente, código morto, complexidade desnecessária.
- **F — Melhoria opcional** — refactor de qualidade, micro-otimização, simplificação.

## Impacto

- 🔴 **Bloqueador** — fix obrigatório antes de fechar o item.
- 🟠 **Forte** — fix recomendado; pode ser deferido para `06-fix-NN.md` futuro.
- 🟡 **Médio** — anotar, decidir caso a caso.
- 🟢 **Menor** — opcional.

---

## Verificação de fidelidade à spec técnica

Todos os 9 pontos do checklist (§8 da spec técnica) foram confirmados **implementados exatamente como os stubs 5.1–5.9**, lendo o arquivo real:

- `SpawnPointHelper.cs:66-80` — `IsCommonPmcRole`/`IsRaiderExclusiveZone` idênticos ao stub 5.1.
- `Methods.cs:44-62` — `GetRandomZone` idêntico ao stub 5.2; os 3 chamadores (`DynamicSpawnManager.cs:1175`, `:1214`, `:1963`) todos propagam `mapName`/`role` — nenhum caminho ficou sem o parâmetro novo.
- `DynamicSpawnManager.cs:695` — `GetHotzone(info, mapName, role)` conforme stub 5.3.
- `DynamicSpawnManager.cs:1049-1064` — filtro do pool genérico aplicado **antes** de `roughZones`/`candidateZones`/`poolToPick` serem derivados (linhas 1087-1170), confirmando que o "último recurso" (`poolToPick[startIndex]`, linha 1170) de fato nunca pode conter Gate1/Gate2 para PMC comum — fecha o gap identificado na spec funcional.
- `DynamicSpawnManager.cs:1490-1527` (`IsValidSpawnZone`) e `:1598-1629` (`GetHotzone`) — guards defensivos presentes e corretos; `zone != null` checado antes de acessar `zone.NameZone`, sem risco de NRE.
- `ZoneCache.GetRegularZones()` (`ZoneCache.cs:66-70`) retorna a lista estática `_regularZones` **por referência**; confirmado que o fix nunca a muta — sempre que filtra, reatribui a variável local `regularZones` para uma `List<BotZone>` nova (`:1056-1063`), nunca chamando `.Remove`/`.RemoveAll` na lista compartilhada. Sem risco de corromper o cache entre grupos/ondas.
- `GetZoneFromConfig` (`:1911-1964`) só é chamada com roles de `eliteEntries` (Rogues/Raiders/Bloodhounds/bosses, `:711-729`) — nunca com `pmcUSEC`/`pmcBEAR` — então o guard em `IsValidSpawnZone` e a propagação em `:1963` permanecem defensivos/inalcançáveis hoje, exatamente como a spec técnica documentou em §7.
- `SpawnGroupBotsCoroutine` (`:1209-1216`) tem único chamador (`:1183`), sempre dentro de `if (selectedZone != null)` (`:1181`) — o branch `if (zone == null)` é de fato inalcançável, como a spec reconhece.
- Raiders (`pmcBot`) seguem caminhos totalmente separados (native `base.json`/`AdjustVanillaBossWaves` e `GetZoneFromConfig`/`Raiders.BossZone.Laboratory`) — nenhum deles passa por `IsCommonPmcRole`, confirmando que o fix não altera o comportamento de Raiders em Gate1/Gate2.

Nenhum erro de lógica, gap vs. spec, ou violação de escopo encontrado nessa verificação.

## Pontos

### CR-01-01 · F — Melhoria opcional · 🟢 Menor · ✅ Aplicado em 2026-10-21

**Filtro de pool aloca `List<BotZone>` em todo mapa, não só na Labs**

**Local:** [`mods/TRL-DynamicSpawn/modded/Client/Components/DynamicSpawnManager.cs:1054-1064`](../../modded/Client/Components/DynamicSpawnManager.cs#L1054)

**Problema:** O guard do filtro verifica apenas `SpawnPointHelper.IsCommonPmcRole(gData.Role)`, não o mapa:

```csharp
if (SpawnPointHelper.IsCommonPmcRole(gData.Role))
{
    var filteredRegularZones = new List<BotZone>(regularZones.Count);
    for (int rzIdx = 0; rzIdx < regularZones.Count; rzIdx++)
    {
        var rz = regularZones[rzIdx];
        if (rz != null && SpawnPointHelper.IsRaiderExclusiveZone(mapName, rz.NameZone)) continue;
        filteredRegularZones.Add(rz);
    }
    regularZones = filteredRegularZones;
}
```

`IsRaiderExclusiveZone` já retorna `false` de imediato quando `mapName != "laboratory"` (`SpawnPointHelper.cs:77`), então o resultado é sempre correto — mas isso só é descoberto **depois** de alocar uma `List<BotZone>` nova e copiar todo `regularZones` (pode ter 10-30+ zonas em mapas grandes como Woods/Shoreline/Streets). Esse bloco roda uma vez por grupo de PMC comum (USEC/BEAR) gerado, em **toda** onda, em **todo** mapa do jogo — não só na Labs, que é o único mapa onde o fix tem efeito.

**Por que importa:** É GC churn periódico e permanente (toda onda, todo mapa, pelo resto da sessão) para um fix que só precisa rodar na Labs. Não é um hot path por-frame, então não é bloqueador, mas é alocação evitável e recorrente — exatamente o tipo de custo que `csharp-mod-best-practices` §1 pede para evitar quando o guard mais barato (comparação de string) já está disponível.

**Sugestão:** Inverter a ordem do guard para checar o mapa primeiro (comparação de string, sem alocação) antes do role:

```csharp
if (string.Equals(mapName, "laboratory", StringComparison.OrdinalIgnoreCase) && SpawnPointHelper.IsCommonPmcRole(gData.Role))
{
    // ... resto igual
}
```

Isso elimina a alocação em 100% dos mapas exceto Laboratory, sem mudar nenhum resultado.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `mods/TRL-DynamicSpawn/modded/Client/Components/DynamicSpawnManager.cs:1058` — guard invertido para `string.Equals(mapName, "laboratory", StringComparison.OrdinalIgnoreCase) && SpawnPointHelper.IsCommonPmcRole(gData.Role)`, eliminando a alocação de `List<BotZone>` em todo mapa exceto Laboratory. Comentário `// ref: CR-01-01` adicionado inline.

---

## Status

Item fechado — 0 🔴, 0 🟠, 0 🟡, 0 🟢 pendente. CR-01-01 aplicado.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-21 | Code review 01 criada via `/code-review` |
| 2026-10-21 | Aplicação automática de 1 achado via `/apply-code-review` — IDs aplicados: CR-01-01 |
