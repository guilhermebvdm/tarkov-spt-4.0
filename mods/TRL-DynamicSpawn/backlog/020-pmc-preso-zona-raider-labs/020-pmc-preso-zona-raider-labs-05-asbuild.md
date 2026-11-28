# 020 — pmc-preso-zona-raider-labs · As-Built

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [020-pmc-preso-zona-raider-labs-01-spec.md](020-pmc-preso-zona-raider-labs-01-spec.md)
**Spec técnica:** [020-pmc-preso-zona-raider-labs-02-spec-tech.md](020-pmc-preso-zona-raider-labs-02-spec-tech.md)
**Última review técnica:** [020-pmc-preso-zona-raider-labs-03-spec-tech-review-01.md](020-pmc-preso-zona-raider-labs-03-spec-tech-review-01.md)
**Build inicial:** 2026-10-21

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod` e atualizado por `/apply-code-review`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Helpers/SpawnPointHelper.cs` | Adicionados `IsCommonPmcRole(WildSpawnType)` e `IsRaiderExclusiveZone(string mapName, string zoneName)` (BotZoneGate1/BotZoneGate2 na Labs) |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Helpers/Methods.cs` | `GetRandomZone` ganhou 2 parâmetros opcionais (`mapNameForExclusion`, `roleForExclusion`) pra excluir zonas exclusivas de Raiders quando o role for PMC comum |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Components/DynamicSpawnManager.cs` | `GetHotzone` ganhou parâmetro `role` e recusa Gate1/Gate2 mesmo configurado manualmente; pool `regularZones` do fallback genérico filtra Gate1/Gate2 pra PMC comum na Labs (correção principal); `IsValidSpawnZone` ganhou guard defensivo; as 3 chamadas de `GetRandomZone` (linhas ~1160, ~1199, ~1928 da spec técnica) passam a propagar `mapName`/`role` |

## PA-NN-MM resolvidos durante o build

> Pontos da última review técnica que foram **aplicados como parte da implementação** (não como /apply-code-review posterior).

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | C — Erro de Lógica · 🟢 | Resolvido antes do build (na própria spec técnica): comentário do stub de `GetHotzone` corrigido pra descrever o destino real após a rejeição (descarte do slot vs. pool genérico, dependendo de `BossZone.Laboratory` estar configurado) |
| PA-01-02 | A — Gap · 🟡 | Resolvido antes do build (na própria spec técnica): corner case "pool vazio após excluir Gate1/Gate2" fechado em §7 com o censo de zonas da Labs (5 `BotZone` no total; excluir as 2 do Raider deixa as mesmas 3 que os Raiders já usam por padrão) |

## Mudanças posteriores

> Atualizado por `/apply-code-review` a cada rodada. Cada entrada lista os achados aplicados/rejeitados/pulados naquela rodada e os arquivos tocados.

### Rodada 01 (2026-10-21)

- **CR-01-01** (✅ Aplicado) — `DynamicSpawnManager.cs:1058`: guard do filtro de pool invertido pra checar `mapName == "laboratory"` antes de `IsCommonPmcRole`, eliminando alocação de `List<BotZone>` em todo mapa exceto Laboratory.

## Pendente de validação manual (fora do escopo do `/code-mod`)

- Compilar (`/compile-mod TRL-DynamicSpawn`, build local) e confirmar 0 erros/0 avisos novos.
- Raid na Labs com várias ondas: confirmar que nenhum PMC comum (USEC/BEAR) nasce em `BotZoneGate1`/`BotZoneGate2`, e que Raiders continuam nascendo lá normalmente.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-21 | Build concluído via `/code-mod` |
| 2026-10-21 | Aplicação de 1 achado de code-review 01 via `/apply-code-review` — ID: CR-01-01 |
