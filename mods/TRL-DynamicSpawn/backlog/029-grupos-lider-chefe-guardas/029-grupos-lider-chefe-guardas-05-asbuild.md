# 029 — grupos-lider-chefe-guardas · As-Built

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [029-grupos-lider-chefe-guardas-01-spec.md](029-grupos-lider-chefe-guardas-01-spec.md)
**Spec técnica:** [029-grupos-lider-chefe-guardas-02-spec-tech.md](029-grupos-lider-chefe-guardas-02-spec-tech.md)
**Últimas reviews técnicas:** [01](029-grupos-lider-chefe-guardas-03-spec-tech-review-01.md) · [02](029-grupos-lider-chefe-guardas-03-spec-tech-review-02.md)
**Build inicial:** 2026-11-09

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Components/DynamicSpawnManager.cs` | `SpawnGroupBotsCoroutine` reescrito (pedidos sem esperar o líder, formação, ligação sem promoção); novos `RequestModSpawn`, `OpenMaterializationIfInstrumented`, `CreateBotDataCoroutine`, `MakeMemberCreationData`, `NearestRegularPoint`; estado `FormingGroup` (`BeginForming`, `FormationWatchdog`, `EndForming`, `CancelForming`, `IsGroupForming`), `EnsureSingleLeader`, `DetectTwoChiefs`, `LinkMemberNextFrame`/`LinkToChief`, `_bossUnitHandlers` + `ResetGroupFormationState`; `SpawnBossWithGuardsCoroutine` + `SpawnGuardsForBoss`; `SpawnGroupData.Guards`; ramo não nativo do `ProcessWave` enfileira uma unidade; laço da onda dispara a unidade em corrotina solta; `_hadPeerThisRaid` em `OnPeerJoinStarted`/`ClearStaticState`; limpeza em `StopSpawnLoops` |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Components/BotDespawnManager.cs` | `IsGroupEligibleForTeleport`: grupo em formação não é elegível |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Patches/Patches.cs` | `TryToSpawnInZoneAndDelayPatch.LastChosenPoint`: o prefix guarda o ponto que escolheu, lido por `RequestModSpawn` logo após a chamada |

## Desvios da spec técnica

- **Ponto do grupo sem "lista vazia" (corrige a §0.6/§1.B da spec):** a spec mandava passar uma lista vazia como `pointsToSpawn` para o prefix preenchê-la. Isso quebraria o spawn. Com lista não-nula, o jogo usa só os pontos da lista (`BotSpawner.cs:524-526`), e o prefix sai **sem preencher** para papéis `boss*`/`follower*` (`Patches.cs:663-666`), sem pontos na zona ou sem ponto aceitável. Chefe e guardas nunca nasceriam. Implementado assim: o prefix grava o ponto escolhido em `TryToSpawnInZoneAndDelayPatch.LastChosenPoint`; `RequestModSpawn` zera o campo, faz a chamada síncrona com `null` (como antes) e devolve o ponto. Uma lista vazia recebida é convertida em `null`. Toca `Patches.cs`, que a spec listava só como leitura.

- **Ligação dos membros pelo handler**, um quadro depois de cada nascimento (`LinkMemberNextFrame`), em vez de ligar no laço depois do `staggerDelay`. Liga também quem nasce tarde, dentro do prazo de formação. Depois do prazo, a ligação fica com o jogo: o membro entra no `BotsGroup` da zona (`BotSpawner.cs:325-331`) e o chefe o convida a cada 15 s (`GClass456.cs:80-104`).
- **Fim da formação:** só por "completo", "prazo" ou "cancelado". O caso "todos os criados morreram" termina pelo prazo, sem efeito prático, porque bots mortos não são teleportados nem contados.
- **Chefe sem guardas** (seguidores desativados ou mapa sem guardas) continua pelo caminho de bot único, sem as duas tentativas. As tentativas valem para a unidade chefe + guardas, que é o caso da regra do usuário.
- **Bot único (grupo de 1)** não abre formação: nasce e já é elegível.
- **Logs de debug renomeados:** `SQUAD LEADER READY` e `SQUAD FOLLOWER SPAWNED` deram lugar a `Group member created` (ordem e tempo de cada membro) e `Group formed` (motivo, faltantes, chefe e seguidores). Para a unidade de chefe: `Boss unit: ... born` e `Boss unit formed`.
- **`CreateBotDataCoroutine` também registra os perfis "a caminho" do item 026**, antes do pré-carregamento, como o código fazia antes. Para chefe e guardas não muda nada, porque o registro só vale para papéis comuns.
- **`CancelForming` existe mas ainda não tem chamador:** o item 030 é quem vai usá-la.

## PA-NN-MM resolvidos durante o build

| ID | Resumo da implementação |
| --- | --- |
| PA-02-01 | `CreateBotDataCoroutine` usada pelo grupo comum, pelo chefe e por cada guarda |
| PA-02-02 | `_bossUnitHandlers` + `ResetGroupFormationState` em `StopSpawnLoops` (handlers de formação e de chefe/guarda) |
| PA-02-03 | Guardas na `boss.BotsGroup.BotZone`; handler dos guardas até o prazo da unidade |
| PA-02-04 | 2ª tentativa com `GetZoneFromConfig(unit.Info, mapa, papel)` e zona no log |
| PA-02-05 | `RequestModSpawn` em todos os pedidos; janela do 021 no chefe e nos guardas |
| PA-02-06 | Sem código; obrigação registrada para a spec técnica do 030 |

## Mudanças posteriores

- **CR-01-01** (code-review 01): `EnsureSingleLeader` solta da referência ao chefe morto os membros vivos do grupo antes de nomear o novo chefe.
- **CR-01-02**: `TryToSpawnInZoneAndDelayPatch.LastChosenPoint` zerado em `ClearStaticState` e `StopSpawnLoops`.
- **CR-01-03**: spec técnica corrigida para o mecanismo implementado (`RequestModSpawn` + `LastChosenPoint`).

## Verificação de compilação

`dotnet build` do cliente em pasta temporária (sem bump de versão e sem instalar): 0 erros, 0 avisos.

## Pendente de validação manual (fora do escopo do `/code-mod`)

- Grupo comum com convidado FIKA: log `Group member created` mostra a ordem; o primeiro nascido é o chefe (`Group formed ... chief=...`); nenhum aviso `Grupo com N chefes`.
- Chefe não nativo pelo painel (ex.: Sanitar na Labs): `Boss unit: ... born` antes de qualquer guarda; `Boss unit formed ... bossFollowers` igual a `guardsBorn`; guardas seguem o chefe.
- Chefe que não nasce: aviso `tentativa 1/2` e, se falhar de novo, erro `tentativa 2/2`; nunca dois chefes iguais.
- Grupo em formação não é teleportado; depois de formado, vai inteiro ou não vai.
- Raid1 → sair → raid2 sem erro e sem handler preso (sem logs de grupo da raid anterior).

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-09 | Build concluído via `/code-mod` |
| 2026-11-09 | Aplicação de 3 achados de code-review 01 via /apply-code-review — IDs: CR-01-01, CR-01-02, CR-01-03 |
