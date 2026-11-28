# 028 — pontos-proprios-spawn · As-Built

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [028-pontos-proprios-spawn-01-spec.md](028-pontos-proprios-spawn-01-spec.md)
**Spec técnica:** [028-pontos-proprios-spawn-02-spec-tech.md](028-pontos-proprios-spawn-02-spec-tech.md)
**Últimas reviews técnicas:** [01](028-pontos-proprios-spawn-03-spec-tech-review-01.md)
**Build inicial:** 2026-11-09

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

**Rollout (PA-01-02):** as chaves `enableCustomPmcSpawns/Scav/Sniper/Player` já estavam `true` no `config.json` antes deste item. Os pontos próprios passam a valer na primeira raid depois da atualização, sem ação do usuário. A linha `Pontos próprios ativos em '<mapa>': X de PMC, Y de Scav, Z de Sniper` sai uma vez por raid.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `mods/TRL-DynamicSpawn/modded/Client/Helpers/CustomSpawnRegistry.cs` | Registro por raid: `Build` (NavMesh 1 m, ponto de spawn do jogo compatível mais próximo ≤ 60 m, herda zona e `CorePointId`), `Append`, `Clear`, avisos únicos (lista vazia, descartados) e o `LogInfo` de rollout |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Helpers/SpawnPointHelper.cs` | `TryGetCustomKind(role)` e `AppendCandidates(zone, role, into)` |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Patches/Patches.cs` | `TryToSpawnInZoneAndDelayPatch`: candidatos de `AppendCandidates` em um buffer estático reaproveitado, no lugar de `botZone.SpawnPoints` |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Components/DynamicSpawnManager.cs` | Constrói o registro logo após baixar as listas; `NearestRegularPoint(zone, pos, role)` (seguidores e guardas do 029) usa `AppendCandidates`; `CustomSpawnRegistry.Clear()` em `ClearStaticState` |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Components/BotDespawnManager.cs` | `GetValidTeleportPoint` varre os candidatos (`_teleportCandidates`) do papel do representante |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Server/Web/Pages/Index.razor` | Rótulos pt/en das três chaves: "Usar meus pontos de spawn de PMC/Scav/Sniper (somados aos do jogo)" |

## Desvios da spec técnica

- **Sniper:** `TryGetCustomKind` usa só `marksman`, não `IsSniperRole`. `IsSniperRole` inclui `bossBoarSniper`, que é especial (item 024) e não deve usar pontos próprios. As listas de sniper estão vazias hoje, então a diferença não tem efeito agora.
- **Seguidores e guardas:** o laço de seguidores que a spec citava (`:1570-1593`) virou `NearestRegularPoint` no item 029. A soma de candidatos entrou ali, com o papel do membro. Guardas são especiais e não recebem pontos próprios.
- **Chave do jogador** (`enableCustomPlayerSpawns`): fora do escopo, sem mudança. O rótulo dela continua com "(MOAR)".
- **Construção do registro:** dentro do mesmo bloco que baixa as listas (só quando há `CustomSpawnsConfig`). Com as três chaves desligadas, nada é construído e o comportamento é o de antes.

## PA-NN-MM resolvidos durante o build

| ID | Resumo da implementação |
| --- | --- |
| PA-01-01 | Zona e `CorePointId` do ponto de **spawn** do jogo mais próximo e compatível (não `GetClosestZone`, que mede pontos de patrulha), com limite de 60 m |
| PA-01-02 | `LogInfo` único de rollout por raid; registro neste asbuild de que as chaves já vinham ligadas |

## Mudanças posteriores

(vazio inicialmente — preenchido por `/apply-code-review`)

## Verificação de compilação

`dotnet build` em pasta temporária (sem bump de versão e sem instalar): cliente 0 erros e 0 avisos; servidor 0 erros e 5 avisos (os mesmos de antes). O JS do painel foi validado com `node --check`.

## Pendente de validação manual (fora do escopo do `/code-mod`)

- Customs/Woods/Interchange: log de rollout com as contagens e, em 20 nascimentos, pelo menos um num ponto próprio. Ligue o debug e veja o ponto escolhido no revisor de pontos (item 015).
- Labs/Streets: listas vazias, um aviso "lista vazia" por tipo e nada muda.
- Bots nascidos em ponto próprio andam normalmente (sem ficar parados): confere o `CorePointId` herdado.
- Teleporte (despawn ligado) às vezes usa um ponto próprio.
- Raid1 → raid2 em mapas diferentes sem pontos do mapa anterior.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-09 | Build concluído via `/code-mod` |
