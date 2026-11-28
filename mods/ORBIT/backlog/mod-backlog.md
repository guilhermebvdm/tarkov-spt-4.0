# Backlog — ORBIT

> Índice de itens de backlog. Cada linha aponta para uma pasta `NNN-<slug>/` com a spec funcional, técnica e revisões.

| # | Título | Resumo | Pasta | Status |
|---|---|---|---|---|
| 001 | lista-jogadores-invasao-raid | Lista de jogadores humanos usada pela IA tática é montada uma única vez no início da raid e nunca atualizada; jogador que invade depois fica invisível pra sistemas como o teleporte de resgate de bots presos. | [001-lista-jogadores-invasao-raid/](./001-lista-jogadores-invasao-raid/) | ⚪ |
| 002 | loop-nullreference-squad-loot | `LootContainerAction.SumSquadLootedAlive` lançava `NullReferenceException` repetidamente (confirmado: 39.720x numa raid, sem nunca se recuperar) dentro do tick principal de IA de bots — causa provável de bots "congelados". Timing correlacionado (não confirmado como causal) com um jogador reconectando numa raid onde já morreu (ver item 028 do FIKA). Corrigido em 3 camadas: checagem "fake null" do Unity em `SumSquadLootedAlive`; isolamento por agente (`try/catch` throttled) em `LootContainerAction.Update()`; rede de segurança (`try/catch` throttled) em `OrbitTickPatch.Postfix`, pra nenhuma excepção futura travar a IA de bots pra sempre de novo. `ORBIT.dll` v1.2.2 (build e instalação confirmados, validação in-game pendente). | [002-loop-nullreference-squad-loot/](./002-loop-nullreference-squad-loot/) | 🟡 |
| 003 | compatibilidade-fika-resiliencia-loot | Correções de compatibilidade com FIKA e resiliência em rotinas de loot: proteção contra NRE em bot morto/descartado (`BotInventoryController.vmethod_1`), fake-null Unity em `LootContainerAction`, eliminação de loop de item solto nulo, suporte a plate carriers modulares no `RigScorer` (`ArmorHolderComponent`) e swap atômico seguro no `RigSwapper`. Target: `modded-V2`. | [003-compatibilidade-fika-resiliencia-loot/](./003-compatibilidade-fika-resiliencia-loot/) | 🟢 |
| 004 | defeitos-coop-airdrop-reserve | Achados do O03: host não vê corpo nem item pego por convidado, airdrop nunca vira ponto, Reserve sem extração de bot, repescagem sem filtros. Só anotação. | [004-defeitos-coop-airdrop-reserve/](./004-defeitos-coop-airdrop-reserve/) | ⚪ |
| 005 | limpeza-codigo-morto | Remover no `modded-V2` o código que nada usa, achado nos blocos O03 e O04 (`FramePacing`, `MoveToDirect` e outros). Só anotação. | [005-limpeza-codigo-morto/](./005-limpeza-codigo-morto/) | ⚪ |

## Legenda

- ⚪ Backlog · 🟡 Em progresso · 🟢 Entregue · 🔴 Cancelado

## Fluxo

1. `/add-backlog-item <mod> <descrição>` → cria entrada + invoca `/create-spec`
2. `/create-spec <ref>` → spec funcional (critérios de aceite + corner cases)
3. `/review-spec <ref>` → editor crítico da spec funcional
4. `/create-technical-spec <ref>` → pré-código com refs ao Assembly
5. `/review-technical-spec <ref>` → cria review-NN.md (incremental); resolver até zerar
6. `/code-mod <ref>` → implementa em `modded/`
