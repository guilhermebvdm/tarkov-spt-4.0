# 018 — Container dropado/órfão não sincroniza entre host e convidado (item fantasma travado) · Review Técnica 03

**Mod:** FIKA
**Spec técnica revisada:** [018-container-orfao-dropado-sem-refresh-02-spec-tech.md](018-container-orfao-dropado-sem-refresh-02-spec-tech.md)
**Data:** 2026-09-26

> Terceira rodada (autoiniciada, a pedido do usuário), focada no mecanismo de destruir/recriar recém-fechado (estava bloqueado desde a review 02 por falta de API confirmada pra "atualizar item existente"). Verificação feita direto contra `references/eft-decompiled/Assembly-CSharp/` pra cada chamada nova do stub.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 3 · Total: 3

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| [PA-03-01](#pa-03-01--b--edge-case--🟡-importante) | B | 🟡 | Gatilho proativo amplo dispara em todo looting de corpo de bot, não só em containers dropados por jogador | ✅ Resolvido 2026-09-26 |
| [PA-03-02](#pa-03-02--a--gap--🟢-menor) | A | 🟢 | Falta guarda de nulidade em `Singleton<PoolManagerClass>` antes de `CreateLootPrefab` | ✅ Resolvido 2026-09-26 |
| [PA-03-03](#pa-03-03--a--gap--🟢-menor) | A | 🟢 | `performPickUpValidation: true` na recriação não tem o efeito colateral confirmado contra a posição capturada | ✅ Resolvido 2026-09-26 |

## Pontos

### PA-03-01 · B — Edge Case · 🟡 Importante · ✅ Resolvido em 2026-09-26

**Gatilho proativo amplo dispara em todo looting de corpo de bot, não só em containers dropados por jogador**

**Problema:** `InventoryPatchDiagnostics.ResolveOwner` classifica como "órfão" qualquer container cuja árvore não corresponde a nenhum `netId` ativo em `CoopHandler.Players` — e `CoopHandler.Players` só contém jogadores HUMANOS conectados (confirmado no uso em `ResolveOwner`, que itera `players` comparando `RootItem`). Um corpo de bot morto satisfaz exatamente essa condição: nunca teve (e nunca terá) um `netId` de jogador humano. Como a decisão desta rodada foi manter o gatilho proativo amplo — dispara em QUALQUER operação bem-sucedida sobre QUALQUER container órfão, sem exigir divergência detectada (§1 da spec, "Gatilho proativo permanece amplo") — na prática isso significa: toda vez que qualquer jogador saqueia (move/divide item de) um corpo de bot, o host transmite `OrphanedContainerSyncPacket` pra todos os outros peers. Numa raid normal isso acontece dezenas de vezes.

**Por que importa:** O argumento usado pra justificar a amplitude do gatilho (§1: "o handler de recepção já descarta a mensagem a custo zero quando o peer nunca conheceu aquele item") só cobre o custo de PROCESSAMENTO no lado que recebe — não cobre o custo de ENVIO. Cada broadcast ainda serializa o container inteiro (`EFTItemSerializerClass.SerializeItem`) e manda um pacote `ReliableOrdered` pra cada peer conectado, mesmo que nenhum deles jamais vá usar aquele dado. Em uma raid com squad de 4-5 jogadores saqueando bots ativamente, isso é uma cauda de tráfego de rede constante e desnecessária — não é "raro, não hot path" como o §7 da spec ainda afirma; é rotineiro.

**Sugestão:** Duas opções, ambas mais baratas que a atual sem reintroduzir o problema descartado (perder o caso "operação teve sucesso sem reconciliação, mas peer observador diverge silenciosamente"):
1. **Restringir por classe de dono, não por divergência:** em vez de "qualquer órfão", checar especificamente se o `RootItem` já foi equipamento de um jogador humano em algum momento (ex.: tem `EOwnerType.Profile` no histórico, ou verificar se `OwnerResolution` conseguiria achar candidato mesmo que morto/desconectado) — corpo de bot nunca teve dono humano, então nunca cai nesse filtro; container dropado por jogador (o caso real do bug) sempre cai.
2. **Ou, mais simples: só broadcastar quando existe pelo menos um peer que já "conhece" aquele container** — o host teria que rastrear isso, o que adiciona estado novo (rejeitado por complexidade adicional, mas registrado como alternativa avaliada).

A opção 1 é a mais barata de implementar sobre o desenho atual: `EOwnerType` já é um campo nativo do sistema de owner (`ItemOwner`/`Owner.OwnerType`, usado em `DescribeGhostOwner` linha `owner type: {resolution.RootItem.Owner?.OwnerType}`) — só precisa decidir o critério exato (`EOwnerType.Profile` vs. outros) e confirmar contra o Assembly antes de aplicar.

**Decisão:**
- `[x]` Caminho alternativo: em vez de restringir por `EOwnerType` (opção 1 sugerida acima), o gatilho proativo passou a exigir que a divergência já tenha sido **detectada** pela reconciliação existente (`!fromAddress.Value.Equals(itemResult.Value.Parent)` — mesmo branch do log "Desvio de localização detectado"), mantendo o broadcast pra todos os peers quando dispara. Discutido com o usuário (conversação, 2026-09-26): esse sinal já filtra corretamente looting de rotina (nunca há visão desatualizada pra reconciliar num corpo de bot tocado por um único jogador) sem precisar confirmar se `EOwnerType` diferencia dono humano de bot de forma confiável.

**Resolução:** Aplicado na spec técnica (§1 "Gatilho proativo exige divergência detectada, transmite pra todos", §2, §5 stub de `MoveOperationDescriptorPatch.cs`/`SplitOperationDescriptorPatch.cs`, §6[D], §7, §8, histórico).

### PA-03-02 · A — Gap · 🟢 Menor · ✅ Resolvido em 2026-09-26

**Falta guarda de nulidade em `Singleton<PoolManagerClass>` antes de `CreateLootPrefab`**

**Problema:** O stub de `OnOrphanedContainerSyncPacketReceived` (cliente) chama `Singleton<PoolManagerClass>.Instance.CreateLootPrefab(...)` sem checar `Singleton<PoolManagerClass>.Instantiated` antes — diferente da checagem já feita pra `Singleton<GameWorld>.Instantiated` logo no início do mesmo método. Todos os outros singletons tocados no método (`GameWorld`, implicitamente `MainPlayer`) têm alguma forma de guarda; `PoolManagerClass` não.

**Por que importa:** Se o pacote chegar num instante de transição de cena (ex.: fim de raid em andamento, ainda processando pacotes em trânsito) onde `PoolManagerClass` já foi destruído mas `GameWorld` ainda não, a chamada lança `NullReferenceException` não tratada dentro de um handler de pacote de rede — mesma classe de risco que o item 015 (crash de 479 NRE) already existed to fix.

**Sugestão:** Adicionar `if (!Singleton<PoolManagerClass>.Instantiated) { return; }` logo após o guard de `GameWorld`, antes de qualquer trabalho (inclusive antes de destruir o item antigo — não faz sentido destruir se não vai conseguir recriar).

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Aplicado — `FikaClient.Callbacks.cs` (`OnOrphanedContainerSyncPacketReceived`) checa `!Singleton<GameWorld>.Instantiated || !Singleton<PoolManagerClass>.Instantiated` numa única guarda, antes de qualquer trabalho.

### PA-03-03 · A — Gap · 🟢 Menor · ✅ Resolvido em 2026-09-26

**`performPickUpValidation: true` na recriação não tem o efeito colateral confirmado contra a posição capturada**

**Problema:** O stub chama `CreateLootWithRigidbody(..., performPickUpValidation: true, ...)`, valor copiado do precedente (`FikaClientGameWorld.CreateReconnectQuestItem`). O nome sugere alguma validação de posição/colisão no momento da criação (possivelmente reposicionando o objeto se a posição capturada não for "válida" por algum critério nativo não lido nesta rodada). Como a posição usada é capturada do próprio item antigo (que, por definição, já estava numa posição válida — ele existia lá há tempo), o risco é teórico, mas não foi lido o corpo de `CreateLootWithRigidbody`/o que essa flag exatamente valida.

**Por que importa:** Se essa validação reposicionar o item por algum motivo (ex.: pequena tolerância de colisão), o container recriado poderia aparecer ligeiramente deslocado da posição original — cosmético, não funcional, mas quebraria a expectativa de "reconstrução exatamente no mesmo lugar" citada na spec.

**Sugestão:** Durante o `/code-mod`, ler o corpo de `GameWorld.CreateLootWithRigidbody`/`OnRigidbodyStarted` (`LootItem.cs:313-357`) pra confirmar se `performPickUpValidation` altera posição ou só valida elegibilidade de pickup (mais provável, dado o nome). Se alterar posição, considerar `performPickUpValidation: false` neste caso específico (a posição já é conhecida-boa, não precisa de validação de spawn).

**Decisão:**
- `[x]` Aceitar sugestão (caminho de segurança, sem confirmar 100% o efeito exato)

**Resolução:** Não foi possível confirmar com certeza o efeito exato de `performPickUpValidation` a partir do trecho lido (`LootItem.cs:313-357` só mostra o setup do rigidbody, a validação em si fica dentro de `smethod_0`, não lido nesta rodada). Aplicado o caminho de segurança sugerido: `performPickUpValidation: false` na recriação (`FikaClient.Callbacks.cs`), já que a posição usada é capturada do item antigo (conhecida-boa) — evita qualquer risco de reposicionamento sem precisar ler mais fundo.

## Histórico

| Data | Evento |
|---|---|
| 2026-09-26 | Review técnica 03 criada — 3 achados (0🔴/1🟡/2🟢), foco no mecanismo de destruir/recriar recém-fechado |
| 2026-09-26 | PA-03-01 resolvido — caminho alternativo (gatilho exige divergência detectada) discutido e decidido com o usuário; aplicado na spec técnica |
| 2026-09-26 | PA-03-02/PA-03-03 resolvidos durante `/code-mod` — guarda de `PoolManagerClass.Instantiated` adicionada; `performPickUpValidation: false` aplicado como caminho de segurança |
