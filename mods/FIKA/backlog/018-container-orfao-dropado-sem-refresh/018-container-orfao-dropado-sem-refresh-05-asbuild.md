# 018 — Container dropado/órfão não sincroniza entre host e convidado (item fantasma travado) · As-Built

**Mod:** FIKA
**Spec funcional:** [018-container-orfao-dropado-sem-refresh-01-spec.md](018-container-orfao-dropado-sem-refresh-01-spec.md)
**Spec técnica:** [018-container-orfao-dropado-sem-refresh-02-spec-tech.md](018-container-orfao-dropado-sem-refresh-02-spec-tech.md)
**Última review técnica:** [018-container-orfao-dropado-sem-refresh-03-spec-tech-review-03.md](018-container-orfao-dropado-sem-refresh-03-spec-tech-review-03.md)
**Build inicial:** 2026-09-26

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/InventoryPatchDiagnostics.cs` | `DescribeGhostOwner` refatorado; novo `ResolveOwner(ItemAddress)` programático (`OwnerResolution` record struct) reaproveitado por todo o item 018 |
| CRIADO | `mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/Networking/Packets/World/OrphanedContainerSyncPacket.cs` | Pacote com campo `IsRequest` — pedido (peer→host) ou estado atual completo do container (host→peer(s)) |
| MODIFICADO | `mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/Networking/FikaServer.cs` | `BroadcastOrphanedContainerSync(Item, NetPeer)` — envia o estado atual pra todos os peers; registro do pacote novo |
| MODIFICADO | `mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs` | `OnOrphanedContainerSyncPacketReceived` (lado servidor) — responde a pedidos (`IsRequest=true`) com o estado atual via `gameWorld.FindItemById` |
| MODIFICADO | `mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/Networking/FikaClient.cs` | Registro do pacote; novo `TryRequestOrphanedContainerResync(BaseDescriptorClass)` — gatilho reativo, chamado no branch de falha de `HandleInventoryPacket` |
| MODIFICADO | `mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs` | `OnOrphanedContainerSyncPacketReceived` (lado cliente) — destrói + recria o `LootItem` local (`GameWorld.DestroyLoot` + `PoolManagerClass.CreateLootPrefab` + `CreateLootWithRigidbody`/`CreateStaticLoot`), preservando status conhecido/pesquisado por peer |
| MODIFICADO | `mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/MoveOperationDescriptorPatch.cs` | Dentro do branch de divergência já detectada (reconciliação existente do item 012), se `FikaBackendUtils.IsServer` e o container é órfão, dispara `BroadcastOrphanedContainerSync` |
| MODIFICADO | `mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/SplitOperationDescriptorPatch.cs` | Mesmo tratamento de `MoveOperationDescriptorPatch.cs` |
| MODIFICADO | `mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/FikaPlugin.cs` | Versão 2.4.9 → 2.5.0 (minor — funcionalidade nova) |
| MODIFICADO | `mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/Fika.Core.csproj` | `<Version>` sincronizada com `FikaPlugin.cs` |
| MODIFICADO | `mods/FIKA/mod-backlog.md` | Item 018: ⚪ → 🟢 |

## PA-NN-MM resolvidos durante o build

> Pontos da última review técnica que foram **aplicados como parte da implementação**.

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-03-01 | B — Edge Case · 🟡 | Gatilho proativo restrito ao branch de divergência já detectada (`!fromAddress.Value.Equals(itemResult.Value.Parent)`), não em toda operação bem-sucedida — decidido em conversa com o usuário antes do `/code-mod` |
| PA-03-02 | A — Gap · 🟢 | Guarda `Singleton<PoolManagerClass>.Instantiated` adicionada em `OnOrphanedContainerSyncPacketReceived` (cliente) |
| PA-03-03 | A — Gap · 🟢 | `performPickUpValidation: false` na recriação com física — caminho de segurança, efeito exato da flag não confirmado no Assembly |

## Mudanças posteriores

> Atualizado por `/apply-code-review` a cada rodada.

### Fix 02 (2026-10-19) — ver [018-container-orfao-dropado-sem-refresh-06-fix-02.md](018-container-orfao-dropado-sem-refresh-06-fix-02.md)

Confirmado que o build original (acima) só existiu no `modded-V2-instavel` e nunca foi portado — o fork ativo (`modded-V4`) nunca teve esse mecanismo. Relato real do usuário (bolsa dropada por um jogador, outro move item pra dentro, dono original recupera e vê o item como "desconhecido" permanentemente) confirmou o mesmo bug ainda ocorre hoje. Porte de teste criado num fork ISOLADO (`modded-V4-teste-018`, cópia do `modded-V4`) — escopo deliberadamente menor que o original: só a parte do 018 que não depende do item 012 (nunca portado também), usando Postfix em vez de Prefix pra nunca alterar o comportamento nativo de rejeição estrita do `modded-V4`. `modded-V4` em si permanece 100% intocado até validação in-game confirmar segurança (prioridade: repetir o cenário do bug histórico de corpo "empilhando" que motivou o Fix 01 original, nunca antes testado).

### 2026-09-26 — Code review 01, 3 achados aplicados

| ID | Categoria · Impacto | Resumo |
| --- | --- | --- |
| CR-01-01 | A — Crítico · 🔴 | `BroadcastOrphanedContainerSync` disparava ANTES do Move/Split confirmar sucesso (sincronizava estado pré-operação, ou mesmo quando a operação ia falhar) — movido pra depois de `moveResult.Failed`/`splitResult.Failed` |
| CR-01-02 | D — Arquitetura · 🟡 | `OrphanedContainerSyncPacket.Deserialize` usava `GetBytesWithLength` (lança exceção em payload malformado, não protegido pelo try/catch do callback) — trocado por `TryGetBytesWithLength` |
| CR-01-03 | E — Legibilidade · 🟢 | `excludePeer: null` fazia o autor da operação receber o próprio broadcast — resolvido via `FikaServer.GetPeerById(fikaPlayer.NetId)` |

Arquivos tocados nesta rodada:
- `mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/MoveOperationDescriptorPatch.cs` (modificado)
- `mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/SplitOperationDescriptorPatch.cs` (modificado)
- `mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/Networking/Packets/World/OrphanedContainerSyncPacket.cs` (modificado)
- `mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs` (modificado — guard de `Data == null`)

### 2026-09-26 — Code review 02, 1 achado aplicado

| ID | Categoria · Impacto | Resumo |
| --- | --- | --- |
| CR-02-01 | B — Bug Latente · 🟡 | Gatilhos (proativo e reativo) só checavam o container de ORIGEM (`From`) — inserir item num container órfão (`To`) nunca disparava sync. Adicionada checagem simétrica do destino em ambos os gatilhos. |

Arquivos tocados nesta rodada:
- `mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/MoveOperationDescriptorPatch.cs` (modificado)
- `mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/SplitOperationDescriptorPatch.cs` (modificado)
- `mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/Networking/FikaClient.cs` (modificado — `TryRequestOrphanedContainerResync` refatorado + novo helper `RequestOrphanedContainerResync`)

## Histórico

| Data | Evento |
| --- | --- |
| 2026-09-26 | Build concluído via `/code-mod` — itens do checklist da spec técnica (§8) todos marcados `[x]` |
| 2026-09-26 | Aplicação de 3 achados de code-review 01 via `/apply-code-review` — IDs: CR-01-01, CR-01-02, CR-01-03. Build local validado (0 erros). |
| 2026-09-26 | Aplicação de 1 achado de code-review 02 via `/apply-code-review` — CR-02-01. Build local validado (0 erros). |
| 2026-09-26 | Correção de processo: os builds pós-CR-01 e pós-CR-02 tinham saído com a mesma versão interna (2.5.0), impossibilitando distinguir pelo F12 qual estava instalado — descoberto durante investigação de bug reportado por usuário de teste. Versão bumpada pra 2.5.1 (sem mudança de código) só pra restabelecer rastreabilidade. Build: `Fika.Core-v2.5.1.dll`. |
| 2026-09-26 | [Fix 01](018-container-orfao-dropado-sem-refresh-06-fix-01.md) — corpo de bot/jogador (`Corpse : LootItem`) era destruído/recriado como item genérico ao divergir, quebrando a representação física dele; causa raiz confirmada no Assembly e validada contra o FIKA original (que nunca ressincroniza conteúdo de corpo, só posição de ragdoll). `OwnerResolution` ganhou `IsCorpse`; todos os 4 pontos de gatilho (proativo Move/Split, reativo origem/destino) passaram a exigir `!IsCorpse`; guarda extra no handler de recepção. Versão 2.5.1 → 2.5.2. Build: `Fika.Core-v2.5.2.dll`. Validação in-raid pendente. |
| 2026-10-19 | [Fix 02](018-container-orfao-dropado-sem-refresh-06-fix-02.md) — confirmado que este item nunca foi portado pro `modded-V4` (bug reproduzido de novo em raid real, cenário de bolsa dropada). Porte de teste enxuto criado no fork isolado `modded-V4-teste-018` — `modded-V4` não foi alterado. `Fika.Core.dll` v2.7.1 (só no fork de teste), build local 0 erros. Validação in-game pendente. |
| 2026-10-20 | Validação in-game real (host=usuário, convidado=kavera, fork `modded-V4-teste-018`): cenário original (munição em bolsa dropada) **funcionou** nas duas direções; regressão do bug histórico (saque de corpo em sequência por 2 jogadores) **sem bug neste teste pontual** — mas o próprio usuário classificou o teste como superficial/rápido (raid curta); NÃO é veredito final, precisa de mais rodadas antes de considerar a guarda `IsCorpse` do Fix 01 validada com confiança. **Bug novo encontrado:** modelo 3D da bolsa fica visualmente "fantasma" no chão pro convidado após ele recuperar a bolsa — sem corrupção de dado/conteúdo, só resíduo visual não-interativo. |
| 2026-10-20 | Causa raiz do fantasma visual identificada por leitura de Assembly (sem logs em runtime): faltava `new TraderControllerClass(newItem, ...)` antes de `CreateLootPrefab` em `OnOrphanedContainerSyncPacketReceived` — todo caminho nativo de criação de loot no chão faz essa chamada; sem ela, `LootItem.Init()` não resolve `ItemOwner` e a religação de auto-destruição (`RemoveItemEvent`) nunca acontece. Fix aplicado só no fork `modded-V4-teste-018`, build validado (0 erros), `Fika.Core.dll` v2.7.2. Ver detalhes em [Fix 02](018-container-orfao-dropado-sem-refresh-06-fix-02.md). |
| 2026-10-21 | **Item consolidado no `modded-V4`.** Raid completa (host + kavera + Sivan, build 2.7.4) sem nenhum bug — o fix do `TraderControllerClass` resolveu de vez a duplicação que afetava o kavera. Logs de diagnóstico (`[018-DEBUG]`, `DestroyLootDiagnosticsPatch.cs`) removidos do fork de teste; versão final `2.8.0`. Confirmado (via `diff -rq`) que `modded-V4` não tinha nenhuma mudança própria desde a criação do fork — por isso o `modded-V4` antigo foi deletado e o `modded-V4-teste-018` renomeado para `modded-V4`, em vez de portar o código manualmente. O item 018 (escopo enxuto, sem o 012) agora é parte oficial do `modded-V4`. Checklist de UIFixes, invasão (item 010) e regressão do corpo em raid longa segue pendente — ver [Fix 02](018-container-orfao-dropado-sem-refresh-06-fix-02.md) § "Checklist ainda pendente". |
