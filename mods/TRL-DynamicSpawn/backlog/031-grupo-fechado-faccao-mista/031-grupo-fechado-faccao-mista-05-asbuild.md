# 031 — grupo-fechado-faccao-mista · As-Built

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [031-grupo-fechado-faccao-mista-01-spec.md](031-grupo-fechado-faccao-mista-01-spec.md)
**Spec técnica:** [031-grupo-fechado-faccao-mista-02-spec-tech.md](031-grupo-fechado-faccao-mista-02-spec-tech.md)
**Últimas reviews técnicas:** [01](031-grupo-fechado-faccao-mista-03-spec-tech-review-01.md)
**Build inicial:** 2026-11-10

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

**Versão:** entra no mesmo pacote 3.8.0 (decisão do usuário: a 3.8.0 ainda não foi testada nem distribuída).

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `mods/TRL-DynamicSpawn/modded/Client/Patches/ClosedGroupPatches.cs` | `ModGroupAssignPatch` (Prefix/Postfix/Finalizer em `BotSpawner.GetGroupAndSetEnemies`): bot com ticket entra no grupo do ticket (`method_4` + grupo) ou cria grupo novo com a busca vetada; Scav devolve o grupo anterior ao registro e registra o novo com `AddNoKey`. `ForceNewGroupLookupPatch` (Prefix em `BotZoneGroupsDictionary.TryGetValue`) veta a busca durante a criação |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Plugin.cs` | Habilita os dois patches com checagem de `Target` |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Components/DynamicSpawnManager.cs` | `ModGroupTicket` (grupo, bots já atribuídos, rótulo), `RegisterGroupTicket`, `AddProfileToTicket`, `TryGetModGroup`, `OnModGroupAssigned` (`Lock`), `EnsureNotOwnEnemy`, `CheckOutsiders`, `WatchChief` + `ChiefSuccession` (2 s); `FormingGroup.Ticket`; ticket em todo grupo do mod (sozinho, esquadrão, chefe + guardas); `SpawnGroupData.Roles`; `GenerateAndEnqueueMixedPmcGroups`; `SpawnGroupBotsCoroutine` com perfis de duas facções no mesmo `ShallBeGroupParams`; limpeza em `ResetGroupFormationState` |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Server/Models/TRLConfig.cs` e `mods/TRL-DynamicSpawn/modded/Client/Models/TRLConfig.cs` | `PmcGroupsSingleFaction` na raiz (padrão `false`) |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Server/Web/Pages/Index.razor` | Caixa global "Grupos de PMC sempre da mesma facção" com dica (pt/en), `renderUI`/`collectUI`, marca de alterado, campo na conferência pós-gravação (`VERIFIED_GLOBAL_FIELDS`) |

## Desvios da spec técnica

- **`EnsureNotOwnEnemy` procura o membro na lista de inimigos pelo `ProfileId`** e remove usando a própria chave da lista. Converter `Player` em `IPlayer` direto exigiria a DLL de voz (`DissonanceVoip`) nas referências do projeto (erro CS0012).
- **Troca de líder (PA-01-03 b):** no build inicial valia só para os esquadrões; a CR-01-01 estendeu para chefe + guardas (ver Mudanças posteriores).
- **Papel fora da tabela do jogo:** se `IsBoss/IsFollower` do papel lançar exceção (papel desconhecido), o patch deixa o jogo seguir o fluxo normal para aquele bot (sem grupo fechado), registra o erro e não interrompe o spawn.
- **Log de composição:** sai junto da linha `STAGGERED SQUAD SPAWN START` (`| Group composition: N BEAR, M USEC`), só para grupos com PMC.

## PA-NN-MM resolvidos durante o build

| ID | Resumo da implementação |
| --- | --- |
| PA-01-01 | "Tem bot vivo" lido de `ticket.Bots` (preenchido pelo patch), não de `BotsGroup.Members` |
| PA-01-02 | Scav: grupo anterior volta ao registro e o novo entra por `AddNoKey` |
| PA-01-03 | (b) troca de líder em 2 s nos esquadrões do mod, verificando antes e sem rebaixar |
| PA-01-04 | API interna `TryGetModGroup`/`OnModGroupAssigned`; ticket privado |

## Mudanças posteriores

- **CR-01-01** (code-review 01, regra do usuário): na unidade chefe + guardas, chefe morto → um guarda vira líder; se esse guarda morrer, outro guarda vira líder. `WatchChief` no fim de `SpawnGuardsForBoss` (ou sucessão imediata se o chefe morreu enquanto os guardas nasciam); guardas que chegam tarde ligam ao chefe atual.

## Verificação de compilação

`dotnet build` em pasta temporária: cliente 0 erros e 0 avisos; servidor 0 erros e 5 avisos (os mesmos de antes). JS do painel validado com `node --check`.

## Pendente de validação manual (fora do escopo do `/code-mod`)

- Debug ligado: `Group closed: ...` para cada grupo do mod; esquadrões com `Group composition: N BEAR, M USEC` (alguns mistos).
- Esquadrão com atraso entre membros (e com amigo no FIKA) continua um grupo só: `Group formed ... chief=` com seguidores.
- Grupo misto não briga entre si (BEAR e USEC do mesmo grupo andam juntos, sem tiro).
- Nenhum aviso `Bot de fora no grupo do mod` em raids normais.
- Líder de grupo misto morto: em cerca de 2 s, `Chief succession: ...` e o grupo segue o novo chefe.
- Chave "Grupos de PMC sempre da mesma facção" ligada no painel: só grupos de uma facção (na raid seguinte).
- Scavs continuam amigos entre si; um amigo que entra no meio da raid é atacado pelos Scavs normalmente (sem grupo órfão).

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-10 | Build concluído via `/code-mod` |
| 2026-11-10 | Aplicação de 1 achado de code-review 01 via /apply-code-review — IDs: CR-01-01 (com modificação do usuário) |
