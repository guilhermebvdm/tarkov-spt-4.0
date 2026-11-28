---
title: LootingBots — L03 — Mexer no inventário
mod: LootingBots 1.7.0
date: 2026-11-04
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-04)
executor: Claude (formato profundo)
---

# LootingBots — L03 — Mexer no inventário

> Fonte: `mods/SPT-LootingBots/original` (caminhos relativos a essa pasta). Lista: [`L03-lista-arquivos.txt`](L03-lista-arquivos.txt). Inventário: [`L03-inventario-membros.md`](L03-inventario-membros.md) (10 arquivos, 2893 linhas, 15 tipos).
> O Cortex não copia código: aqui estudamos a lógica. Este bloco também serve para qualquer mod que mexa em inventário de bot.

## 1. Resumo em linguagem simples

- **O caminho de cada item.** O bot examina, avalia o preço e decide nesta ordem: trocar pelo que usa, equipar em slot vazio, ou guardar. Tudo passa pelo caminho oficial de transação do jogo, que é o que o FIKA replica.
- **Ordem que protege os itens.** Na troca de colete ou mochila, o bot **troca primeiro** e só depois pega o conteúdo do item antigo, que ficou no chão ou no corpo. Se a troca falhar, nada se perdeu. O ORBIT faz o contrário: move o conteúdo primeiro, e foi isso que deixou itens presos.
- **Reconhece plate carrier.** Identifica colete blindado pelos slots de placa, não por um componente na raiz. O ORBIT 1.2.2 errava exatamente nesse ponto.
- **Reconhece bloqueio de slot.** Testa antes se o item novo bloqueia outro slot. Para armadura contra colete blindado, tira a armadura primeiro, se valer a pena.
- **Tempo de jogador.** Simula 3 s por item, mais o tempo de examinar. É lento de propósito.
- **Falha no meio.** Uma transferência tem limite de 5 s e depois força o fim da ação das mãos. Mas há pontos sem saída: se a operação nunca terminar, a tarefa fica presa, e o bot junto.
- **Pergunta aberta do L02, respondida.** Falha sem cancelamento é rara: a rotina principal quase só devolve sucesso. O laço de nova tentativa só acontece depois de exceção (§4.5).
- **Preço.** Vem do manual do jogo, por padrão. Num servidor headless esse manual pode não existir, e tudo valeria zero.
- **Braçadeira e cinto.** O bot troca e equipa braçadeira. O autor deixou um comentário "Pack n' strap?" nesse ponto, sem tratamento próprio.

## 2. Respostas às perguntas do bloco

1. **Como avalia o preço?** §6. Manual do jogo ou mercado, multiplicado pela pilha. Arma: soma dos acessórios.
2. **Como decide equipar, trocar ou largar? Comparado ao ORBIT?** §4. A diferença está na ordem (§4.3).
3. **A transferência pode falhar no meio?** Sim. O §5.2 e a `LootingSwapAction`, no §7, mostram o que acontece.
4. **Cuidados que valem para qualquer mod?** §8.

## 3. Estado — `GearValue`, `ValuePair`, `BotStats` e `LootingInventoryController`

- `ValuePair` (`LootingBots/Components/LootingInventoryController.cs:20`): `Id`, `Value` e `UpdatePair`.
- `GearValue` (`LootingBots/Components/LootingInventoryController.cs:13`): valor das armas em `Primary`, `Secondary` e `Holster`.
- `BotStats` (`LootingBots/Components/LootingInventoryController.cs:38`): `WeaponValues`, `NetWorth`, `InitialNetWorth`, `AvailableGridSpaces`, `TotalGridSpaces` e `Looted`, com `AddNetValue`, `SubtractNetValue`, `ApplyNetValueDelta` e `StatsDebugPanel`.

`LootingInventoryController` (`LootingBots/Components/LootingInventoryController.cs:80`) guarda `_log`, `_transactionController`, `_botOwner`, `_botInventoryController`, `_lootingBrain`, `_itemAppraiser`, `Stats`, `CurrentItemPrice` e `ShouldSort`, este último só usado em código comentado. O construtor `LootingInventoryController` calcula o estado inicial com `CalculateGearValue` (`LootingBots/Components/LootingInventoryController.cs:166`), `CalculateInitialNetWorth` (`LootingBots/Components/LootingInventoryController.cs:226`) e `UpdateGridStats` (`LootingBots/Components/LootingInventoryController.cs:255`).

⚠️ `TotalGridSpaces` soma **quantas grades** existem, não células (`LootingBots/Components/LootingInventoryController.cs:267`). Só afeta a cor do painel de depuração.

## 4. Decidir — `LootingInventoryController`

### 4.1 Caminho principal — `TryAddItemsToBotAsync`

`LootingBots/Components/LootingInventoryController.cs:310`. Para cada item:

1. espera o tempo de examinar, `SimulateExamineTimeAsync`;
2. calcula o preço;
3. pula carregador que o bot não usa, `IsUsableMag`;
4. procura troca com `GetEquipAction` e executa as ações, parando na primeira falha;
5. senão, tenta equipar;
6. senão, pega o conteúdo se for container;
7. senão, guarda, se permitido;
8. arma que não coube: tira os acessórios, `StripWeaponAsync` (`LootingBots/Components/LootingInventoryController.cs:1180`).

### 4.2 Trocar equipamento — `GetEquipAction`, `ShouldSwapGear` e `GetArmorDifference`

- `GetEquipAction` (`LootingBots/Components/LootingInventoryController.cs:541`) testa os tipos numa ordem que começa pelos containers, para o bot não guardar loot num item que vai largar.
- `ShouldSwapGear` (`LootingBots/Components/LootingInventoryController.cs:896`): chefe nunca troca; item que bloqueia outro slot, não; troca por armadura maior; com a mesma armadura, por container maior ou mais valioso.
- `GetArmorDifference` (`LootingBots/Components/LootingInventoryController.cs:988`) compara a classe, olhando também as placas nos slots.
- `IsBetterArmorThanEquipped` (`LootingBots/Components/LootingInventoryController.cs:970`) é o teste da varredura do L02. `LootIsMoreValuable` compara valor.
- `GetSwapAction` (`LootingBots/Components/LootingInventoryController.cs:1292`) monta a troca.

⚠️ As propriedades de armadura atual leem `ArmorComponent` da raiz, e colete modular não tem esse componente. Na varredura, o bot com plate carrier conta como sem armadura, e qualquer armadura solta vira alvo. A decisão final, que olha as placas, corrige depois, então é uma viagem à toa. Não é perda de item.

**Armas.** `GetWeaponEquipAction` (`LootingBots/Components/LootingInventoryController.cs:760`) compara por valor. Pistola vai ao coldre. Fuzil substitui a principal ou a secundária, com a arma nova passando pela secundária quando preciso.

### 4.3 A ordem que evita perda

Na troca, o conteúdo fica no item antigo. Só depois da troca o bot pega o que quer dele, com `LootNestedItemsAsync` (`LootingBots/Components/LootingInventoryController.cs:1043`), e larga o que não presta do item novo com `ThrowUndervaluedItemsAsync` (`LootingBots/Components/LootingInventoryController.cs:1096`).

Comparação com o ORBIT (`RigSwapper`, visto na auditoria do item 003): ele move o conteúdo para o colete do corpo **antes** da troca e, se a troca falha, precisa desfazer. O rollback falhou em raid real. Aqui não existe nada a desfazer.

**Colete blindado sobre armadura.** Em `GetEquipAction`, se o bot veste armadura e acha colete blindado melhor, ele a joga fora antes da troca (`LootingBots/Components/LootingInventoryController.cs:600`). `IsArmoredRig` (`LootingBots/Utilities/EquipmentTypes.cs:203`) procura slot de placa (`GClass3125`, `ArmorSlot`), que é o jeito certo. O ORBIT 1.2.2 usava `ArmorComponent` e não reconhecia plate carrier.

⚠️ Se a armadura for jogada fora e a troca seguinte falhar, ela fica no chão, sem volta. A cadeia só para. O mesmo vale para a alternativa da `LootingSwapAction` (§7).

### 4.4 Limpeza e regras

- `ThrowUselessMagsAsync` (`LootingBots/Components/LootingInventoryController.cs:687`) larga carregadores sem arma, guardando até 2 compartilhados. Usa `_throwUselessMagsScratch`.
- `IsUsableAmmo`, `HasAcceptableMagazineSlot` (`LootingBots/Components/LootingInventoryController.cs:639`) e `HasAcceptableAmmoSlot` usam `_weaponSlots`.
- `IsValuableEnough`, `AllowedToEquip` e `AllowedToPickup` (`LootingBots/Components/LootingInventoryController.cs:1268`) aplicam as opções. Carregador útil, munição e dinheiro passam sempre.
- `UpdateActiveWeapon` (`LootingBots/Components/LootingInventoryController.cs:503`) força o fim da troca de arma e manda o seletor pegar a melhor. `OnWeaponTaken` (`LootingBots/Components/LootingInventoryController.cs:1310`) recarrega com `RefillAndReload`, e tenta de novo até 20 vezes.

### 4.5 Quando devolve falha

`TryAddItemsToBotAsync` só devolve falso se `LootNestedItemsAsync` ou `StripWeaponAsync` devolverem falso, e esses dois só repassam o resultado dela. Na prática, **sempre devolve verdadeiro**, mesmo sem pegar nada. O alvo vai para a lista de ignorados e o bot segue.

Isso responde o L02: nova tentativa no mesmo alvo só depois de uma exceção. Os retornos antecipados do `LootingBrain` têm alvo vazio, que o `Update` já limpa. É um caso raro, e não há limite de tentativas.

## 5. Transferir — `LootingTransactionController`

`LootingBots/Components/LootingTransactionController.cs:9`. `NetworkTransactionTimeout` = 5 s.

### 5.1 Operações

- `TryEquipItemAsync` (`LootingBots/Components/LootingTransactionController.cs:104`) acha um slot.
- `TryPickupItemAsync` (`LootingBots/Components/LootingTransactionController.cs:131`) junta com pilha existente ou acha uma grade, **fora do contêiner seguro**.
- `MoveItemAsync` (`LootingBots/Components/LootingTransactionController.cs:176`): espera, simula e só então roda.
- `SwapItemsAsync` (`LootingBots/Components/LootingTransactionController.cs:234`): igual, para troca.
- `MergeItemAsync` (`LootingBots/Components/LootingTransactionController.cs:278`): simula **antes** da espera de 3 s, então pode rodar sobre estado velho. O jogo confere de novo ao executar.
- `ThrowItemAsync` (`LootingBots/Components/LootingTransactionController.cs:333`): usa `ThrowItem`, com promessa.
- `SimulatePlayerDelayAsync` (`LootingBots/Components/LootingTransactionController.cs:404`): o tempo de jogador.

Move, troca e junção passam por `TryRunNetworkTransaction`, o caminho que o FIKA replica. É o mesmo do ORBIT.

### 5.2 Limite — `TryRunNetworkTransactionWithTimeoutAsync`

`LootingBots/Components/LootingTransactionController.cs:372`. Espera a transação, o tempo-limite ou o cancelamento.

- No tempo-limite, chama `FastForwardCurrentOperations` (`Player.cs:31662`), que força o fim do que as mãos fazem.
- No cancelamento, sai, mas a transação segue. Ela já foi pedida.

⚠️ **Pontos sem saída.** Depois do tempo-limite, a rotina fica esperando a transação **sem novo limite**. Em `ThrowItemAsync`, a espera nem tem limite nem token. Se a operação nunca terminar, a tarefa nunca acaba, `LootTaskRunning` fica ligado e o bot não saqueia mais. O cancelamento não ajuda, porque a rotina não está olhando o token nesse ponto.

### 5.3 Código sem uso

`AddExtraAmmo` (`LootingBots/Components/LootingTransactionController.cs:19`) cria munição no contêiner seguro. Não tem chamador, e o próprio comentário diz que é incompatível com o FIKA.

## 6. Avaliar — `ItemAppraiser`

`LootingBots/Components/ItemAppraiser.cs:11`. Guarda `LastPriceUpdate`, `HandbookData`, `MarketData` e `IsUpdatingPrices`.

- `UpdatePricesAsync` (`LootingBots/Components/ItemAppraiser.cs:20`) carrega do mercado ou do manual do jogo.
- `GetItemPrice` (`LootingBots/Components/ItemAppraiser.cs:65`) usa a munição para caixa de munição, e a soma dos acessórios para arma.
- `GetWeaponHandbookPrice`, `GetItemHandbookPrice`, `GetWeaponMarketPrice` e `GetItemMarketPrice` (`LootingBots/Components/ItemAppraiser.cs:209`) fazem a conta. Sem preço no mercado, cai no manual.

⚠️ **Headless.** O plugin exige `Singleton<HandbookClass>` para carregar preços. O ORBIT registra que esse objeto não existe num cliente headless do FIKA, e por isso busca os preços no servidor. Aqui não há esse cuidado: pela leitura, sem preços tudo vale 0, e o bot só pegaria o que não depende de valor. Não testado.

Item sem preço no manual, como item de mod sem cadastro, vale 0.

## 7. Ações e apoios — `LootingAction`, `LootingMoveAction`, `LootingSwapAction`, `LootingThrowAction`, `ListActionPool`, `LootUtils`, `EquipmentType`, `CanEquipEquipmentType` e `EquipmentTypeUtils`

**`LootingAction`** (`LootingBots/Actions/LootingAction.cs:9`): base, com `Item`, `NetWorthDelta`, `ExecuteAsync`, `Return` e `Reset`.

**`LootingMoveAction`**: mover, com `Place`. Vem de um pool (`_pool`, `Create`, `Rent`), e `ExecuteAsync`, `Return` e `Reset` seguem a base.

**`LootingThrowAction`**: jogar fora, com `TransferItems`, e os mesmos `_pool`, `Create`, `Rent`, `ExecuteAsync`, `Return` e `Reset`.

**`LootingSwapAction`** (`LootingBots/Actions/LootingSwapAction.cs:12`): trocar, com `ToSwap`, `TransferItems`, e os mesmos `_pool`, `Create`, `Rent`, `Return` e `Reset`. Em `ExecuteAsync` (`LootingBots/Actions/LootingSwapAction.cs:50`), se a troca falha, testa a alternativa de jogar fora e equipar. O teste é de verdade: remove, move e desfaz com `RollBack`, sem simular. Depois joga fora e equipa. Se equipar falhar, o item antigo ficou no chão.

**`ListActionPool`** (`LootingBots/Utilities/ListActionPool.cs:6`): pool das listas, com `_pool`, `Create`, `Rent`, `Return`, `Reset`, `OnRelease` e `LogOnDestroyInstance`.

**`LootUtils`** (`LootingBots/Utilities/LootUtils.cs:9`):
- constantes `RESERVED_SLOT_COUNT` (2 células sempre livres), `LowPolyMask`, `LootMask`, `_playerCorpseField`, `WeaponSlots`, `StorageSlots` e `OtherSlots`;
- medidas: `GetContainerSize`, `GetAvailableGridSlots`, `GetSizeOfContainedItems` e `GetItemSize`;
- `InteractContainer` (`LootingBots/Utilities/LootUtils.cs:73`) abre e fecha pelo caminho que o FIKA replica, como o comentário avisa;
- `FindItemToMerge` (`LootingBots/Utilities/LootUtils.cs:157`) acha pilha compatível, fora do contêiner seguro;
- `GetPriorityItems` (`LootingBots/Utilities/LootUtils.cs:200`): quem já tem mochila ou colete pega armas primeiro; quem não tem, pega onde guardar. `GetItemInSlotsNonAlloc` respeita item não saqueável;
- `GetRootItem`, `GetRootItemId` e `GetLootName` servem ao alvo;
- `HasBlockingItem` (`LootingBots/Utilities/LootUtils.cs:303`) testa bloqueio de slot, menos armadura e colete, tratados à parte;
- `IsSingleUseKey` não tem chamador.

**`EquipmentType`, `CanEquipEquipmentType` e `EquipmentTypeUtils`** (`LootingBots/Utilities/EquipmentTypes.cs:56`): testes `HasBackpack`, `HasTacticalRig`, `HasArmoredRig`, `HasChestArmor`, `HasGrenade`, `HasWeapon`, `HasHelmet`, `HasArmorPlate`, `HasDogtag`, `HasEarpiece`, `HasFaceCover`, `HasEyewear` e `HasArmband`; `IsItemEligible` (`LootingBots/Utilities/EquipmentTypes.cs:126`); e os tipos `IsTacticalRig`, `IsArmoredRig`, `IsBackpack`, `IsHelmet`, `IsChestArmor`, `IsFaceCover`, `IsEyewear`, `IsArmorPlate`, `IsDogtag`, `IsEarpiece` e `IsArmband` (`LootingBots/Utilities/EquipmentTypes.cs:260`).

`HasAnyHandsActionNonLinq`, de `NonLinqUtils` (L02), não tem chamador.

**Braçadeira e cinto.** `IsArmband` testa `ArmBandItemClass`. `GetEquipAction` tem o comentário "Pack n' strap?" (`LootingBots/Components/LootingInventoryController.cs:585`), e o bot troca e carrega o conteúdo como num container. Ligado às [perguntas §8](../perguntas-para-depois.md).

## 8. Cuidados que valem para qualquer mod

1. Mexer em inventário pelo caminho oficial de transação, para o FIKA replicar.
2. Simular logo antes de executar, não antes de uma espera.
3. **Trocar primeiro, transferir depois.** Assim não existe nada a desfazer.
4. Colete blindado se reconhece por slot de placa, não por componente na raiz.
5. Testar bloqueio de slot antes de tentar.
6. Nunca esperar uma operação sem limite e sem token.
7. Nunca largar um item antes de ter certeza de que o próximo passo funciona.
8. Respeitar item não saqueável, slot travado, item de quest e contêiner seguro.
9. Não depender do manual do jogo em headless.

## 9. Diferenças do fork

Não há fork de lógica neste bloco.

## 10. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| L3-C1 | Trocar antes de transferir evita perda de item. | **Aproveitar a lógica** com código próprio. Vale também como correção do ORBIT. |
| L3-C2 | Reconhecer plate carrier por slot de placa e testar bloqueio de slot. | **Aproveitar a lógica**. |
| L3-C3 | Esperas sem saída prendem a tarefa do bot. | Toda espera tem limite e token, com vigia que libera o bot. |
| L3-C4 | Sucesso mesmo sem pegar nada. | Devolver o resultado real, para a decisão seguinte saber o que aconteceu. |
| L3-C5 | Preço depende do manual do jogo. | Fonte de preço que funcione em headless (ver ORBIT). |
| L3-C6 | Decisão de equipamento por armadura, tamanho e valor. | **Aproveitar a lógica**, somando o papel por arma (perguntas §5). |
| L3-C7 | Tempo de jogador simulado. | **Aproveitar a lógica**, ajustável por personalidade. |
| L3-C8 | Saque embutido ou por mod separado segue em aberto. | Decidir depois do ORBIT, com esta comparação. |
