# 018 — Fix 02 · Porte de teste pro fork isolado modded-V4-teste-018 (escopo enxuto)

**Mod:** FIKA
**Item raiz:** [018-container-orfao-dropado-sem-refresh-01-spec.md](018-container-orfao-dropado-sem-refresh-01-spec.md)
**Asbuild:** [018-container-orfao-dropado-sem-refresh-05-asbuild.md](018-container-orfao-dropado-sem-refresh-05-asbuild.md)
**Versão:** `2.7.1` (fork `modded-V4-teste-018`, NÃO o `modded-V4` estável)
**Criado:** 2026-10-19
**Disparado por:** relato do usuário — munição movida pro inventário de um amigo (bolsa dropada por ele, kavera) ficou "desconhecida"/travada depois que ele pegou a bolsa de volta. Investigação confirmou, por log (mesma raid dos itens 027/028), que o mecanismo deste item (018) nunca foi portado do fork antigo (`modded-V2-instavel`) pro `modded-V4` atual.

## Contexto

Diferente de um porte 1:1 do código antigo, este fix implementa uma versão **deliberadamente mais enxuta** do item 018, decidida em conversa com o usuário após descobrir que o item 018 original dependia do item 012 (também nunca portado) — e que uma das 4 correções do 012 (`ReloadMagPacket.cs`) foi **revertida** depois por um item 017, que o `modded-V4` já reflete corretamente sem precisar de porte nenhum.

**Decisão de escopo:** em vez de portar 012 + 018 completos, só a parte do 018 que resolve o cenário real relatado foi portada — a checagem **proativa, via Postfix** (não Prefix) depois de uma operação de Move/Split já bem-sucedida, sem alterar o comportamento nativo de rejeição estrita do `modded-V4` pra divergências de inventário pessoal. Isso evita reintroduzir a parte do 012 ligada especificamente ao caso "Manodavis" (recarga/UIFixes), que pode já estar mitigada hoje pelo próprio UIFixes (`SwapIfNoSpacePatch`, achado em investigação separada).

## Por que um fork isolado, não o modded-V4 direto

Histórico do item 018 (via `/update-memory` e leitura de `mods/FIKA/memory/sessions.md`): o mecanismo original já causou um bug real e confirmado (rig/corpo "empilhando" — cada interação criava mais uma cópia fantasma), que só foi corrigido pelo Fix 01 (exclusão de `Corpse`) — fix esse que **nunca foi validado em raid real**. A gestão de containers órfãos foi inclusive citada como "controversa" na decisão histórica de abandonar o fork `modded-V2` e criar o `modded-V3`/`V4` do zero. Por esse histórico, o usuário pediu explicitamente um build separado pra teste, mantendo o `modded-V4` 100% intocado como build estável.

## Mudanças aplicadas (só em `modded-V4-teste-018`, zero mudanças em `modded-V4`)

| Arquivo | Ação | Resumo |
|---|---|---|
| `Main/Patches/InventoryPatches/InventoryPatchDiagnostics.cs` | CRIADO | Porte direto do código final (pós Fix-01/CR-01/CR-02) do fork antigo — `ResolveOwner`/`IsCorpse`/`DescribeGhostOwner`. |
| `Networking/Packets/World/OrphanedContainerSyncPacket.cs` | CRIADO | Porte direto — pacote `IsRequest`/`RootItemId`/`Data`, já com `TryGetBytesWithLength` (CR-01-02). |
| `Main/Patches/InventoryPatches/MoveOperationOrphanSyncPatch.cs` | CRIADO | **Novo, não é porte direto** — Postfix (não Prefix) em `MoveDescriptorClass.ToInventoryOperation`. Nunca reescreve `__result`; só observa operações bem-sucedidas e transmite se origem/destino for container órfão não-corpo. `modded-V4` não tinha NENHUM patch neste alvo antes. |
| `Main/Patches/InventoryPatches/SplitOperationOrphanSyncPatch.cs` | CRIADO | Mesmo padrão pra `SplitDescriptorClass.ToInventoryOperation` — patch **separado** do `SplitOperationDescriptorPatch` já existente (correção de CloneId, Prefix); convivem sem conflito (Harmony aceita múltiplos patches independentes no mesmo alvo). |
| `Networking/FikaServer.cs` | MODIFICADO | `BroadcastOrphanedContainerSync` + registro do pacote (`GetPeerById` já existia, não precisou criar). |
| `Networking/FikaServer.Callbacks.cs` | MODIFICADO | `OnOrphanedContainerSyncPacketReceived` (lado servidor, responde a pedidos). |
| `Networking/FikaClient.cs` | MODIFICADO | `TryRequestOrphanedContainerResync`/`RequestOrphanedContainerResync` (gatilho reativo — chamado em `ProcessInventoryDescriptor`, cobre tanto o caminho ao vivo quanto a drenagem de fila do item 016) + registro do pacote. |
| `Networking/FikaClient.Callbacks.cs` | MODIFICADO | `OnOrphanedContainerSyncPacketReceived` (lado cliente — destrói/recria o `LootItem`, com a dupla proteção contra `Corpse` do Fix-01). |
| `FikaPlugin.cs` / `Fika.Core.csproj` | MODIFICADO | `FikaVersion`/`<Version>` `2.7.1` (só no fork de teste — não sincronizado com `modded-V4`, que continua em `2.7.0`). |

## O que NÃO foi portado (de propósito)

- As 3 outras partes do item 012 (`ClientInventoryOperationHandler.cs` rollback forçado, `FikaPlayer.cs` reconciliação tardia, auto-reconciliação de divergência em Move/Split) — `modded-V4` mantém o comportamento nativo estrito (rejeita operações divergentes em vez de reconciliar). Isso é seguro pro cenário deste item porque o gatilho **proativo** (Postfix) só dispara em operações que JÁ tiveram sucesso — uma operação com divergência real na origem continua sendo rejeitada pelo motor nativo, sem gerar um broadcast incorreto.
- A parte de `ReloadMagPacket.cs` do item 012 — já revertida por item 017, `modded-V4` já reflete o estado correto.

## Checklist de validação (obrigatório antes de considerar portar pro `modded-V4` real)

- [x] Compila via `dotnet build -c Release` sem erros (0 erros, 1 warning pré-existente não relacionado).
- [x] **In-raid — cenário relatado:** jogador A move item pro inventário de um container dropado por B; B pega a bolsa de volta; conteúdo aparece correto e identificado. **Confirmado em 2026-10-20** (ver "Resultado do teste real" abaixo) — funcional, com uma ressalva nova (bug 3D fantasma, ver abaixo).
- [~] **In-raid — regressão do bug histórico:** saquear VÁRIOS corpos de bot/jogador em sequência, repetidamente (host e convidado, mesmo corpo). **Teste inicial em 2026-10-20 — sem bug, mas o próprio usuário classificou o teste como superficial/rápido (raid curta, não uma raid longa).** Não é veredito final — precisa de mais rodadas (raid mais longa, mais corpos, mais tempo de exposição) antes de considerar esta regressão descartada.
- [ ] **In-raid — compatibilidade com UIFixes:** recarga rápida (tecla "R") com o swap atômico do UIFixes continua funcionando normalmente, sem deadlock. **Pendente.**
- [ ] **In-raid — invasão de raid (item 010):** um jogador invadindo uma raid em andamento não trava nem duplica nada ao receber (ou não) um broadcast de container órfão que ele ainda não conhecia. **Pendente.**
- [ ] **Fika/multiplayer:** sem regressão na sincronização de inventário pessoal (que não foi tocada por este fix).
- [ ] Memória do mod atualizada (`/update-memory`) com o resultado da validação, antes de decidir portar (ou não) pro `modded-V4` real.
- [~] **NOVO — bug do 3D fantasma:** causa raiz identificada e fix aplicado no fork de teste (ver seção "Causa raiz confirmada e corrigida" abaixo), build validado. **Falta confirmar em raid real** antes de considerar resolvido.

## Resultado do teste real (2026-10-20, raid host=usuário/sem headless + convidado=kavera)

**Etapa 1** — kavera dropa a mochila dele; usuário (host) insere munição dentro; kavera pega a mochila de volta.
- Conteúdo: **funcionou.** Munição apareceu no inventário do kavera como não-explorada, com botão "procurar" disponível — kavera não entendeu que precisava apertar, mas o mecanismo em si funcionou (não é o bug original de item preso como "desconhecido" permanentemente).
- **Bug novo:** o kavera reportou que a mochila "ficou no chão" visualmente (só o modelo 3D, sem poder interagir) ao mesmo tempo que também foi pra seu inventário (funcional). Não é duplicação de item/conteúdo — é um resíduo visual.

**Etapa 2** — usuário (host) dropa a mochila dele; kavera insere munição; usuário pega a mochila de volta.
- Conteúdo: **funcionou.** Usuário apertou "procurar" e viu a munição inserida pelo kavera normalmente.
- **Mesmo bug novo, mais evidente:** kavera via DOIS modelos 3D fantasmas no chão (o dele, residual da etapa 1, e o do usuário, novo desta etapa) — ambos não-interativos. O usuário (host) não via nenhum dos dois fantasmas.

**Conclusão do usuário (mensagem literal):** "aparentemente o único bug que notei foi o 3D da mochila não desaparecer para convidado quando o convidado pegava de volta" — ou seja: o bug é puramente visual, afeta o **convidado** (quem recebe o pacote `OrphanedContainerSyncPacket` via `FikaClient`, já que o host nunca passa por esse caminho — host já tem o estado correto nativamente), e nunca corrompe dado real.

**Teste bônus — corpo em sequência:** usuário matou um bot e ficou mexendo no rig dele; kavera mexeu também (saque simultâneo/sequencial do mesmo corpo). **Sem bug neste teste específico.** ⚠️ **Ressalva do próprio usuário:** o teste foi superficial e rápido, numa raid curta — não equivale a uma validação completa da regressão histórica. Veredito final pendente de mais rodadas (idealmente raid longa, múltiplos corpos, mais tempo de exposição).

**Investigação de causa raiz (código, sem logs em runtime ainda):**
- `OnOrphanedContainerSyncPacketReceived` (`FikaClient.Callbacks.cs:761`) chama `gameWorld.DestroyLoot(oldLootItem)` e depois recria via `PoolManagerClass.CreateLootPrefab` + `CreateLootWithRigidbody`/`CreateStaticLoot`.
- No Assembly, `LootItem.Kill()` ([LootItem.cs:536](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Interactive/LootItem.cs#L536)) **não destrói o GameObject** — devolve pra um pool (`AssetPoolObject.ReturnToPool(base.gameObject)`, linha 547). Reaproveitamento de pool é comportamento normal do jogo (não é por si só o bug).
- `LootItem.Init()` ([LootItem.cs:194-227](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Interactive/LootItem.cs#L194)) — chamado internamente por `CreateStaticLoot`/`CreateLootWithRigidbody` — resubscreve `ItemOwner.RemoveItemEvent += RemoveLootItem` (linha 218) para o item NOVO, o que em tese garante que o pickup nativo (`RemoveLootItem`, linha 429) dispare `DestroyLoot` de novo quando o novo item for pego. Na teoria essa religação deveria funcionar; a causa exata do fantasma visual **não foi confirmada** — precisa de log em runtime (ex.: logar quando `RemoveLootItem` dispara pro item recriado) pra fechar.
- Hipótese mais provável: alguma condição de ordem/timing entre o destroy+recreate (que roda fora do fluxo nativo de spawn de loot) e o ciclo de pool do Unity deixa o GameObject antigo "preso" visualmente num frame, ou o pickup subsequente não está encontrando a instância recriada pelo caminho esperado. Precisa de instrumentação, não é conclusivo só pela leitura do código.

**Severidade:** mais branda que o bug histórico original (nenhuma corrupção de dado, item sempre acaba funcional) — mas é uma regressão real introduzida por este mecanismo (sem o patch, esse cenário nem geraria um destroy+recreate). Decisão de portar pro `modded-V4` real segue bloqueada até isso ser resolvido ou descartado como aceitável.

## Causa raiz confirmada e corrigida (2026-10-20, ainda no fork de teste)

Investigação no Assembly (sem logs em runtime — só leitura de código) encontrou uma diferença concreta entre o nosso recreate e **todo** caminho nativo de criação de loot no chão:

- `GameWorld.method_9` ([GameWorld.cs:1820](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L1820)), `GameWorld.ThrowItem` ([:1879](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L1879)) e `GameWorld.SetupItem` ([:1916](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L1916)) — os **três** chamam `new TraderControllerClass(item, item.Id, item.ShortName)` **imediatamente antes** de `PoolManagerClass.CreateLootPrefab`.
- `LootItem.Init()` ([LootItem.cs:198](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Interactive/LootItem.cs#L198)) resolve `ItemOwner` via `GClass3113.GetOwner(item.Parent)`. Esse método ([GClass3113.cs:29-45](../../../../references/eft-decompiled/Assembly-CSharp/GClass3113.cs#L29)) sobe a árvore de `Parent` procurando um `IItemOwner` — e **lança excecão** se chegar numa árvore sem dono resolvível (`"Trying to get owner of discarded item"`).
- `TraderControllerClass`'s construtor ([TraderControllerClass.cs:1022-1035](../../../../references/eft-decompiled/Assembly-CSharp/TraderControllerClass.cs#L1022)) é quem estabelece essa árvore (`RootItem.CurrentAddress = CreateItemAddress()`), fazendo o item passado se tornar seu próprio "root" resolvível.
- **Nosso código (porte de teste) nunca fazia essa chamada** — só desserializava o item e chamava `CreateLootPrefab` direto. Resultado provável: `GetOwner` lança excessão dentro de `Init()`, interrompendo a execução ANTES da linha que religa a auto-destruição (`ItemOwner.RemoveItemEvent += RemoveLootItem`, [LootItem.cs:218](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Interactive/LootItem.cs#L218)) — o novo objeto fica visível e posicionado corretamente (passos anteriores já tinham rodado), mas nunca mais ouve o evento de "fui pego", então nunca se autodestrói/devolve pro pool quando o jogador pega o container de volta. Bate exatamente com o relato: conteúdo/dado sempre correto (a operação de inventário real passa pela sincronização autoritativa do FIKA, não por este código visual), só o residuo 3D não desaparece.
- Também explica por que o **host nunca viu o fantasma**: o host nunca executa este handler (`FikaClient.Callbacks.cs`, só roda em peers/clientes), então nunca passou por esse caminho frágil.

**Fix aplicado:** `FikaClient.Callbacks.cs`, dentro de `OnOrphanedContainerSyncPacketReceived` — adicionada a linha `new TraderControllerClass(newItem, newItem.Id, newItem.ShortName);` logo após `descriptor.Deserialize()` e antes de `gameWorld.DestroyLoot(oldLootItem)`/`CreateLootPrefab`, espelhando exatamente o padrão dos 3 call sites nativos. Build validado (0 erros) — `Fika.Core.dll` v2.7.2.

**Ainda não validado em raid.** Esta correção precisa do mesmo teste (bolsa dropada + convidado recupera) na próxima sessão antes de marcar este item do checklist como resolvido.

## Correção de gravidade (2026-10-20, teste com o fix do TraderControllerClass já aplicado)

O usuário testou de novo (com a `Fika.Core.dll` v2.7.2, já incluindo o fix acima) e corrigiu o relato anterior: **não é um resíduo visual morto.** É duplicação funcional real, só do lado do convidado:

- **Mochila:** o convidado consegue interagir com o grid da mochila que "ficou" no chão, e isso **afeta** a mochila equipada nas costas dele. O mesmo item existe e reage em dois lugares ao mesmo tempo.
- **Arma:** host dropou a arma pra o convidado usar; convidado pegou, mas ficou duplicada — uma no inventário dele, outra no chão (só ele vê). Atirar com a "arma duplicada" consome munição da cópia no chão também — ou seja, as duas cópias **compartilham estado** (mesma munição sendo debitada), não são cópias independentes.

**Isso é mais grave do que a hipótese anterior.** Não é um GameObject morto que não some — é uma segunda representação **viva e interativa** do mesmo item, sincronizada em dados com a original. A hipótese do `TraderControllerClass` (ausência da religação de autodestruição) pode ainda ser parte do problema, mas não explica por si só esse compartilhamento de estado — sugere que `descriptor.Deserialize()` pode estar retornando/vinculando à **mesma instância de `Item`** já rastreada pelo jogo (em vez de uma cópia desconectada), e nada nunca remove a representação extra no chão.

**Decisão:** análise estática do Assembly não é suficiente pra fechar isso com confiança (já errei a causa raiz uma vez). Em vez de seguir só lendo código, foram adicionados logs de diagnóstico temporários (`[018-DEBUG]`, tag pra remover depois) em:
- `MoveOperationOrphanSyncPatch.cs` / `SplitOperationOrphanSyncPatch.cs` — toda decisão de broadcast (quem, exclude peer, from/to órfão/corpo/root id).
- `FikaClient.Callbacks.cs` (`OnOrphanedContainerSyncPacketReceived`) — hash code do `Item` antigo vs. do `Item` desserializado (pra confirmar/refutar a teoria de instância compartilhada), estado do `ItemOwner` do item recriado, e se o `GameObject` recriado é ou não a mesma instância do antigo.

Build: `Fika.Core.dll` v2.7.3 (fork de teste), 0 erros. **Próximo teste precisa capturar o `LogOutput.log` do host E do convidado** (BepInEx, pasta padrão do SPT) cobrindo o momento da reprodução — isso substitui a tentativa de adivinhar pela leitura do Assembly.

## Teste comparativo — mesma versão, convidado diferente, resultado diferente (2026-10-20)

Repetido o MESMO cenário (convidado dropa bolsa → host insere munição → convidado recupera), mesma versão (`2.7.2`/`2.7.3`, código idêntico), mesmos papéis (host=usuário, convidado faz o drop/recover) — só trocando o convidado:

- **Com kavera** (Ground Zero): bug reproduzido 2x (fantasma visual na v2.7.1, duplicação funcional viva na v2.7.2).
- **Com Sivan** (Woods): **funcionou perfeitamente** — bolsa desapareceu do chão corretamente, sem duplicação, "procurar" funcionou normal.

Hipótese descartada: diferença de quem executa a ação (host vs. convidado) — descartada, sequência de papéis foi idêntica nos dois testes. Mapa é considerado improvável (sem mecanismo plausível identificado que ligue terreno a esse bug).

**Hipótese atual:** condição de corrida (timing) ligada a alguma característica específica da conexão/cliente do kavera (ex.: latência mais alta entre o pacote de sync chegar e a confirmação do pickup) — o mecanismo de destroy+recreate parece ser sensível à ORDEM em que esses dois eventos chegam no cliente do convidado, e isso pode variar por jogador/conexão sem ser visível por leitura estática do código. Não confirmado — depende dos logs do próximo teste, especificamente reproduzindo com o kavera.

**Instrumentação adicional (2026-10-20, v2.7.4):** o `LogOutput.log` padrão do BepInEx **não tem timestamp por linha** (só um horário único no topo do arquivo, ao abrir o jogo) — confirmado lendo os logs da investigação anterior. Sem isso, os logs `[018-DEBUG]` só mostrariam a ORDEM dos eventos em cada máquina, não o tempo real nem como cruzar host com convidado. Adicionado `{DateTime.Now:HH:mm:ss.fff}` (horário com milissegundos) em toda linha `[018-DEBUG]`, e criado um novo patch só de diagnóstico (`DestroyLootDiagnosticsPatch.cs`, Postfix em `GameWorld.DestroyLoot`) que loga toda vez que QUALQUER item é destruído no mundo, em qualquer cliente — isso confirma diretamente se a cópia do chão em algum momento é destruída (e quando) ou se nunca é. Build: `Fika.Core.dll` v2.7.4, 0 erros.

**Teste necessário agora:** reproduzir especificamente com o kavera na build v2.7.4, capturar `LogOutput.log` de host e kavera no momento da reprodução. Com os timestamps, dá pra comparar quando o host decidiu transmitir vs. quando o kavera recebeu/processou vs. quando (se nunca) o item duplicado foi destruído — assumindo que os relógios dos dois PCs estão razoavelmente sincronizados (padrão do Windows via internet).

## Como instalar pra teste

Build local em `mods/FIKA/modded-V4-teste-018/Fika-Plugin/Build/BepInEx/plugins/Fika.Core.dll` (staging local do repo, não instalado automaticamente no jogo). Pra testar: copiar esse `.dll` manualmente por cima do `Fika.Core.dll` ativo (com backup do atual primeiro), testar, e restaurar o backup pra voltar ao `modded-V4` estável a qualquer momento.

## Validação final e consolidação no `modded-V4` (2026-10-21)

**Teste decisivo (2026-10-20):** raid completa com host (usuário) + kavera + Sivan juntos, build v2.7.4 (já com o fix do `TraderControllerClass`). Kavera confirmou que a mochila **não duplicou mais** no chão — funcionou normal. Raid inteira jogada sem nenhum bug relacionado. Isso fecha a dúvida da "corrida de timing ligada ao kavera" levantada na sessão anterior: o fix resolveu, não era uma condição de corrida não-determinística.

**Antes de consolidar, limpeza do fork de teste:**
- Removidos todos os logs `[018-DEBUG]` (eram só instrumentação temporária).
- Removido `DestroyLootDiagnosticsPatch.cs` (patch só de diagnóstico, nunca fez parte do mecanismo real).
- Versão `2.7.4` → `2.8.0` (minor, mecanismo novo — mesmo critério usado pelo build original do item 018 no fork antigo, 2.4.9 → 2.5.0).
- Build revalidado após a limpeza: 0 erros.

**Consolidação:** confirmado via `diff -rq` que `modded-V4` não recebeu NENHUMA alteração própria desde a criação do fork de teste (as únicas diferenças entre as duas pastas eram exatamente as mudanças deste item). Por isso, em vez de copiar o código de volta, o usuário **deletou o `modded-V4` antigo e renomeou `modded-V4-teste-018` para `modded-V4`** — o fork de teste passou a ser o `modded-V4` oficial, sem porte manual, sem risco de divergência. Confirmado após a troca: `modded-V4/Fika-Plugin/Fika.Core/FikaPlugin.cs` com `FikaVersion = "2.8.0"`, arquivos do item 018 presentes, nenhum resto de `[018-DEBUG]`.

**Checklist ainda pendente (não bloqueia o fechamento, mas segue aberto):**
- UIFixes (recarga rápida) — nunca testado diretamente nesta leva de testes.
- Invasão de raid em andamento (item 010) — nunca testado diretamente nesta leva de testes.
- Regressão do bug histórico do corpo — testado uma vez (sem bug), mas o próprio usuário pediu mais rodadas (raid longa) antes de dar veredito definitivo; nenhuma rodada adicional aconteceu ainda.

## Histórico

| Data | Evento |
|---|---|
| 2026-10-19 | Porte de teste criado no fork isolado `modded-V4-teste-018` (cópia completa do `modded-V4`, `modded-V4` em si 100% intocado). Build local confirmado (0 erros). Validação in-game pendente — ver checklist acima. |
| 2026-10-21 | Validado em raid completa (host + kavera + Sivan, build 2.7.4) — sem bugs. Fork de teste limpo (logs de diagnóstico removidos) e versionado como `2.8.0`. `modded-V4` antigo deletado; `modded-V4-teste-018` renomeado para `modded-V4` (confirmado zero divergência entre os dois antes da troca). Item 018 agora vive oficialmente no `modded-V4`. Checklist de UIFixes/invasão/corpo-longa-duração permanece pendente — ver seção acima. |
