# 002 — Freeze ao mexer em mag de caixa do mapa · Review Técnica 01

**Mod:** SPT-ContinuousLoadAmmo
**Spec técnica revisada:** [002-freeze-mag-caixa-mapa-02-spec-tech.md](002-freeze-mag-caixa-mapa-02-spec-tech.md)
**Data:** 2026-11-13

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

**Memória consultada:** snapshot de 2026-10-28 (Sessão 6) · pendências que afetam: 🟡 item 001 sem validação in-raid (já registrada na spec; sem 🔴).
**Contexto técnico lido:** `spt-antipatterns.md` (sempre); `spt4-items-inventory-hideout.md` (gatilho contêiner/grade — só servidor, nada aplicável ao cliente).
**Conferido contra o dump:** todas as linhas do §2 da spec (Item.cs:479-481, ItemAddress.cs:5, GClass3390.cs:5-16, TraderControllerClass.cs:20/410/412-418/1029-1031/2050-2053, GClass3380.cs:414-445, IContainer.cs:12, InventoryController.cs:443-458) batem com o que a spec afirma. Rótulos da tabela de deofuscação conferem: `GClass3390 → OwnerItself`, `GClass3380 → ItemExtensions`, `GClass3113 → ContainerExtensions`. Grafo: `graphify affected` só cobre o V1; callers do V2 reconferidos por Grep. Alvo virtual: N/A (sem patch).

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 5 · Total: 5

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Erro de Lógica | 🟡 Importante | Caixa "não pesquisada" não é tratada como a spec afirma | ✅ Resolvido |
| PA-01-02 | A — Gap | 🟡 Importante | Origem do dono de caixa/item solto e do dono no FIKA sem citação | ✅ Resolvido |
| PA-01-03 | B — Edge Case | 🟡 Importante | Nenhum sinal no log prova que o ramo novo foi o que evitou o travamento | ✅ Resolvido |
| PA-01-04 | A — Gap | 🟡 Importante | Build de teste do teto colide com o portão de versão e com o arquivamento em `builds/` | ✅ Resolvido |
| PA-01-05 | A — Gap | 🟢 Menor | `mod.json` diverge da versão do plugin e a spec manda "conferir" sem critério | ✅ Resolvido |

## Categorias

- **A — Gaps de Especificação:** informações ausentes que ambiguam a implementação
- **B — Edge Cases:** cenários válidos não cobertos
- **C — Erros de Lógica:** pressupostos errados, contradições, código incompatível com SPT 4.0+

## Impacto

- 🔴 **Bloqueador** — impede implementar ou causa bug/crash garantido
- 🟡 **Importante** — pode causar comportamento errado em cenário relevante
- 🟢 **Menor** — qualidade/clareza, não bloqueia

---

## Pontos

### PA-01-01 · C — Erro de Lógica · 🟡 Importante — ✅ Resolvido em 2026-11-13

**Caixa "não pesquisada" não é tratada como a spec afirma**

**Problema:** o corner case 1 da spec funcional diz que um carregador numa caixa do mapa "ainda não pesquisada (não examinada)" é "tratado como hoje (fora de alcance), sem travar". Isso mistura dois conceitos. `PlayerInventoryController.Examined(item)` ([LoadAmmoController.cs:640](../../modded-V2/Controllers/LoadAmmoController.cs#L640)) é `Profile.Examined`: o **template** do item está na enciclopédia do jogador ([Profile.cs:977-988](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Profile.cs#L977-L988)) — nada a ver com a caixa ter sido pesquisada. O teste "só contêiner pesquisado" está no ramo `container is SearchableItemItemClass`, que a própria spec técnica (§7) já classifica como código morto (`ItemAddress.Container` é `IContainer`, e item não é `IContainer`, [Item.cs:12](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/Item.cs#L12)). Logo, hoje uma caixa pesquisada **e** uma não pesquisada entram no laço do mesmo jeito: o "como hoje" não é "fora de alcance", é o travamento.

**Por que importa:** o critério vira inverificável/falso ("como hoje") e esconde que o resultado novo (`false`) vem do ramo da raiz do dono, não de uma checagem de pesquisa. Quem testar "caixa não pesquisada" esperando uma regra à parte vai achar que o código tem uma.

**Sugestão:** reescrever o corner case 1 da spec funcional para "o resultado é 'fora de alcance' e não trava, pesquisada ou não — a verificação não depende de a caixa ter sido pesquisada", e acrescentar no §7 da spec técnica a distinção `Examined` (template conhecido) × "pesquisado" (ramo morto), com a ref a `Profile.cs:977-988`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** aplicada na spec funcional (corner case 1) e na spec técnica (§7). Aplicada por delegação do usuário ("seguir o fluxo normal"); reverter se discordar.

---

### PA-01-02 · A — Gap · 🟡 Importante — ✅ Resolvido em 2026-11-13

**Origem do dono de caixa/item solto e do dono no FIKA sem citação**

**Problema:** o elo 2 da causa raiz (§1) prova que **todo** `TraderControllerClass` põe um `OwnerItself` na raiz ([TraderControllerClass.cs:1029-1031](../../../../references/eft-decompiled/Assembly-CSharp/TraderControllerClass.cs#L1029-L1031)), mas não mostra que uma caixa do mapa e um item solto **têm** um `TraderControllerClass` próprio. Esse é o elo que liga a prova ao sintoma. Também não mostra que o dono criado no FIKA é do mesmo tipo (o critério Fika da spec funcional exige a prova na spec técnica — AP-02).

**Por que importa:** sem o elo, a causa continua "provável" para quem lê só a spec; e o check 2 do §9 fica sustentado só por "controlador só do jogador local", sem cobrir o convidado (donos criados pelo FIKA).

**Sugestão:** acrescentar ao §1 (elo 4): caixa fixa — `lc.Init(new TraderControllerClass(item, item.Id, name))` ([LootItem.cs:284](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Interactive/LootItem.cs#L284), `LootableContainer.Init` guarda em `ItemOwner`, [LootableContainer.cs:246-250](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Interactive/LootableContainer.cs#L246-L250)); loot estático/solto — [GameWorld.cs:1682](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L1682) e `LootItem.ItemOwner = (TraderControllerClass)GetOwner(item.Parent)` ([LootItem.cs:198](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Interactive/LootItem.cs#L198)); FIKA — cliente cria o mesmo tipo ([FikaClientGameWorld.cs:154](../../../../references/fika-plugin/Fika.Core/Main/ClientClasses/FikaClientGameWorld.cs#L154)) e o inventário do jogador herda `PlayerOwnerInventoryController` ([BaseInventoryController.cs:16](../../../../references/fika-plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs#L16)). Citar essas linhas também na evidência do check 2.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** citações adicionadas ao §1 (elo 4) e ao check 2 do §9. Linhas conferidas no dump e no `fika-plugin` nesta review.

---

### PA-01-03 · B — Edge Case · 🟡 Importante — ✅ Resolvido em 2026-11-13

**Nenhum sinal no log prova que o ramo novo foi o que evitou o travamento**

**Problema:** a causa foi confirmada **só por leitura**; o relato do usuário não tem instrumentação. Depois do fix, "o jogo não travou na caixa" é o único sinal — e não distingue "o ramo novo cortou o laço" de "não passou por aqui". O único aviso previsto no log é o do teto (que **não** deve disparar).

**Por que importa:** AP-06 — fix "entregue" sem prova de mecanismo. Se o teste da caixa passar por outro motivo, a hipótese fica sem confirmação e a dívida de entendimento volta no próximo defeito parecido.

**Sugestão:** no ramo `container is IItemOwner` do §5, quando `depth > 0` (subiu pelo menos um contêiner antes de chegar ao dono), emitir **uma vez por sessão** um `LogInfo` com o `TemplateId` do item e a profundidade ("raiz do dono fora do equipamento — fora de alcance"). Um por sessão (flag estática, como a do teto), nunca por evento. Esse é o sinal que o teste do usuário procura no `LogOutput.log` (§8).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** stub do §5 ganhou `_ownerRootLogged` e o `LogInfo` único; §8 pede conferir a linha no log do teste. Sem custo por frame (1 chamada por evento de carga/descarga).

---

### PA-01-04 · A — Gap · 🟡 Importante — ✅ Resolvido em 2026-11-13

**Build de teste do teto colide com o portão de versão e com o arquivamento em `builds/`**

**Problema:** o §8 manda um build "de verificação não entregue" com `MaxAscentDepth = 1` e depois "reverter para 32 antes do build final". Mas o `/compile-mod` **falha antes do build** se a versão não evoluiu desde o último compile e **arquiva cada DLL gerada** em `builds/` com carimbo de data/hora (visto nesta sessão: `...-261031-2312.dll`). Dois builds seguidos em 1.2.2 são recusados; e o DLL de teste ficaria arquivado ao lado do final, com o mesmo nome base.

**Por que importa:** ou o fluxo bloqueia, ou se contorna com `--allow-same-version` (que o próprio command proíbe como atalho), ou o DLL de teste é copiado para o jogo por engano.

**Sugestão:** usar duas versões. Build de verificação do teto = **1.2.2** (uso interno, não entregue, `MaxAscentDepth = 1`); build final = **1.2.3** (`MaxAscentDepth = 32`). Entregar ao usuário só o 1.2.3 e dizer qual arquivo é qual. Se o usuário preferir não gastar uma versão, a alternativa é dispensar o build de teste e validar o teto só por leitura (menos prova, aceitável pois o teto nunca deve disparar).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** §4 e §8 reescritos para 1.2.2 (teste) → 1.2.3 (final). Decisão tomada por delegação; o usuário pode pedir para dispensar o build de teste.

---

### PA-01-05 · A — Gap · 🟢 Menor — ✅ Resolvido em 2026-11-13

**`mod.json` diverge da versão do plugin e a spec manda "conferir" sem critério**

**Problema:** `mods/SPT-ContinuousLoadAmmo/mod.json` declara `version: 1.1.16` ([mod.json:9](../../mod.json#L9)) enquanto o plugin V2 está em 1.2.1; as fontes obrigatórias de versão do `/compile-mod` são `[BepInPlugin]` e `.csproj`, não `mod.json`. A tarefa do §4 ("conferir no `/code-mod`") não diz o que fazer se divergir.

**Por que importa:** quem implementar pode "corrigir" `mod.json` sem decisão, ou não saber se deve.

**Sugestão:** não tocar em `mod.json` neste item (fora de escopo, não faz parte do portão de versão); registrar a divergência como observação na memória do mod.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** §4 atualizado ("não tocar"); observação vai para o `/update-memory`.

---

## Histórico

| Data | Evento |
|---|---|
| 2026-11-13 | Review 01 criada via `/review-technical-spec` — 0 🔴 · 4 🟡 · 1 🟢; os 5 pontos resolvidos na própria rodada por delegação do usuário |
