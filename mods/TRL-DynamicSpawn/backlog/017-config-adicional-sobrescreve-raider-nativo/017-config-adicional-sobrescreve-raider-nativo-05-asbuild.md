# 017 — config-adicional-sobrescreve-raider-nativo · As-Built

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [017-config-adicional-sobrescreve-raider-nativo-01-spec.md](017-config-adicional-sobrescreve-raider-nativo-01-spec.md)
**Spec técnica:** [017-config-adicional-sobrescreve-raider-nativo-02-spec-tech.md](017-config-adicional-sobrescreve-raider-nativo-02-spec-tech.md)
**Última review técnica:** [017-config-adicional-sobrescreve-raider-nativo-03-spec-tech-review-01.md](017-config-adicional-sobrescreve-raider-nativo-03-spec-tech-review-01.md)
**Build inicial:** 2026-10-21

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod` e atualizado por `/apply-code-review`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Components/DynamicSpawnManager.cs` | Removida a linha que acoplava `"pmcbot"`/Raiders ao ajuste de onda nativa dentro de `AdjustVanillaBossWaves` (deixa a onda 100% intocada, igual `pmcUSEC`/`pmcBEAR`); adicionado logging `[SPY]` gated por `enableDebugLogs` mostrando o estado vanilla original de cada onda e o resultado final (ajustada / intocada) |

## PA-NN-MM resolvidos durante o build

> Pontos da última review técnica que foram **aplicados como parte da implementação** (não como /apply-code-review posterior).

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | B — Edge Case · 🟢 | Resolvido antes do build (na própria spec técnica): critério de teste do checklist §8 reescrito pra ler o log `[SPY]` em vez de depender de observar um Raider nascer numa raid só |

## Mudanças posteriores

> Atualizado por `/apply-code-review` a cada rodada. Cada entrada lista os achados aplicados/rejeitados/pulados naquela rodada e os arquivos tocados.

(vazio inicialmente — preenchido por `/apply-code-review`)

## Pendente de validação manual (fora do escopo do `/code-mod`)

- Compilar (`/compile-mod TRL-DynamicSpawn`).
- Raid em Labs com `DisableVanillaRaiders=false` e `enableDebugLogs=true`: confirmar no log `[SPY]` que as ~16 entradas nativas de `pmcBot` aparecem com `VanillaChance` entre 35% e 60% (não 0%) e `VanillaZone` incluindo `BotZoneGate1`/`BotZoneGate2`, com a mensagem "não reconhecido — intocado".
- Mesmo cenário com `DisableVanillaRaiders=true`: confirmar Raiders continuam bloqueados.
- Mapa sem onda nativa de Raiders (ex: Customs) com a config do painel habilitada: confirmar fila de bots adicionais sem regressão.
- Raid em Lighthouse com `enableDebugLogs=true`: coletar o log `[SPY]` sobre `exUsec` pra decidir, num item futuro, se o mesmo acoplamento precisa sair do mapa de nomes também.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-21 | Build concluído via `/code-mod` |
