# 030 — nascer-fora-bolha-nunca-a-vista · As-Built

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [030-nascer-fora-bolha-nunca-a-vista-01-spec.md](030-nascer-fora-bolha-nunca-a-vista-01-spec.md)
**Spec técnica:** [030-nascer-fora-bolha-nunca-a-vista-02-spec-tech.md](030-nascer-fora-bolha-nunca-a-vista-02-spec-tech.md)
**Últimas reviews técnicas:** [01](030-nascer-fora-bolha-nunca-a-vista-03-spec-tech-review-01.md)
**Build inicial:** 2026-11-10

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `mods/TRL-DynamicSpawn/modded/Client/Helpers/SpawnPointSelector.cs` | `Choose(zone, role, modOwned, preferNear, out stage, out nearest)` com a lógica movida do prefix: bolha, distância segura e visão. Para o mod: etapa 1 (dentro da bolha e fora de vista), etapa 2 (fora da bolha e fora de vista, 1º quartil de distância), senão `null`. Para o jogo: ordem antiga intacta. `preferNear` escolhe o aprovado mais perto (seguidor/guarda). Inclui `CollectHumans` e `CurrentMapName` |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Patches/Patches.cs` | `TryToSpawnInZoneAndDelayPatch` delega ao seletor. O atalho de boss/seguidor vale só para chamadas do jogo. Pedido do mod sem ponto devolve `false` + `NotifySpawnDeferred` e nunca é devolvido ao jogo. Buffer `_candidateBuffer` removido |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Components/DynamicSpawnManager.cs` | `TryRequestModSpawn` (escolhe e pede com lista de 1 ponto); `LogSpawnPoint`, `NotifySpawnDeferred`, `WarnSpawnDeferredThrottled` (1 aviso a cada 30 s com contagem); `_lastGroupDeferred` + pré-checagem antes de criar perfis; segunda escolha antes do pedido (bot único e líder); seguidores pelo seletor com preferência pela referência do grupo e `DropExpectedMember`; chefe pelo seletor (sem ponto = tentativa falha do 029); guardas pelo seletor perto do chefe; uma zona alternativa no `ProcessWave`; `NearestRegularPoint` removido |

## Desvios da spec técnica

- **Integração com o 029** (registrada na §10 da spec antes do código): pedidos via `RequestModSpawn` com lista de 1 ponto (nunca lista vazia); seguidores e guardas pelo seletor com `preferNear`; chefe sem ponto conta como tentativa falha, e a 2ª tentativa re-escolhe a zona.
- **Seguidor sem ponto:** não é pedido, sai de "a caminho" (`CancelPending`) e dos esperados da formação (`DropExpectedMember`, que encerra a formação se os demais já nasceram). Não há nova tentativa para esse membro; o grupo segue menor.
- **Ordem para chamadas do jogo:** igual à antiga (dentro da bolha mesmo à vista → fora da bolha com o aviso "MASTER FALLBACK" → devolve ao jogo). A spec previa a etapa à vista só no fim; mantive a ordem exata de antes para não mudar o comportamento do jogo.
- **Quartil (PA-01-03)** vale só para o mod na etapa 2 sem `preferNear`.
- **Log:** `Spawn point: stage=... nearestHuman=... inView=false source=mod|member|prefix` só com debug ligado. O aviso de adiamento é sempre emitido, com limite de 1 a cada 30 s.

## PA-NN-MM resolvidos durante o build

| ID | Resumo da implementação |
| --- | --- |
| PA-01-01 | Duas escolhas: pré-checagem antes de criar perfis (sem consumir o pool) e outra imediatamente antes do pedido |
| PA-01-02 | Uma zona alternativa do mesmo sorteio (`altZonePool`) antes de deixar o grupo adiado |
| PA-01-03 | Etapa 2 sorteia entre o 1º quartil de distância ao jogador mais próximo |

## Mudanças posteriores

- **CR-01-01** (code-review 01): o resultado "grupo adiado" volta por callback (`onDeferred`) de cada `SpawnGroupBotsCoroutine`, em vez do campo compartilhado `_lastGroupDeferred` (onda normal e reposição do mínimo rodam ao mesmo tempo).

## Verificação de compilação

`dotnet build` do cliente em pasta temporária (sem bump de versão e sem instalar): 0 erros, 0 avisos.

## Pendente de validação manual (fora do escopo do `/code-mod`)

- Factory/Labs (mapas pequenos): nenhum bot do mod nasce à vista (logs `Spawn point: ... inView=false`); quando não há ponto, aparece o aviso `Spawn adiado` e o grupo nasce numa onda seguinte.
- A primeira onda pode atrasar em mapas pequenos (aceito pelo usuário); medir pelos avisos.
- Bot nascido fora da bolha é teleportado depois (despawn ligado), inteiro com o grupo.
- Seguidores nascem perto do líder e fora de vista; chefe não nativo e guardas também.
- Snipers e bosses nativos do jogo: sem mudança.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-10 | Build concluído via `/code-mod` |
| 2026-11-10 | Aplicação de 1 achado de code-review 01 via /apply-code-review — IDs: CR-01-01 |
