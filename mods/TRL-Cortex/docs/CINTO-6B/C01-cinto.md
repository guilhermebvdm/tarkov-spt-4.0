---
title: Bloco 6b — C01 — Cinto nos bots
mod: BeltSlot 2.0.4, WTT-PackNStrap 2.0.4 e UseItemsFromAnywhere 1.3.2
date: 2026-11-06
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-06)
executor: Claude (bloco curto)
---

# Bloco 6b — C01 — Cinto nos bots

> Fonte: fonte descompilada em `D:\Projetos\GITHUB TARKOV\gemini-investigacao`, fora do repositório (caminhos relativos a essa pasta). `useitems-src` foi descompilado neste bloco, da DLL do SERVER TEST. `mods/BeltSlot/original` é a versão 1.0.1, antiga, e não foi usada.
> Lista: [`C01-lista-arquivos.txt`](C01-lista-arquivos.txt). Inventário: [`C01-inventario-membros.md`](C01-inventario-membros.md).
> Escopo: **só o que afeta os bots.** A tela do BeltSlot ficou de fora.
> Liga com: perguntas §8, [P01 §6](../SPAWN-6A/P01-apbs.md), L03 do LootingBots.

## 1. Resumo em linguagem simples

- **São três mods.** O cinto de verdade vem do **Pack n Strap**, com 24 modelos. O **BeltSlot** é só a tela para o jogador ver o slot. O **UseItemsFromAnywhere** deixa usar itens de qualquer lugar do corpo.
- **O cinto mora no slot de braçadeira.** É como trocar o crachá do braço por uma pochete: o lugar é o mesmo, mas agora tem bolsos.
- **Hoje nenhum bot nasce com cinto.** O Pack n Strap não entrega cinto a bots, e a importação do APBS está desligada no SERVER TEST.
- **Nascer com cinto não precisa de mod novo nem do Cortex.** O APBS já sabe fazer tudo, e basta colocar os cintos na lista dele.
- **Lootar cinto é trabalho do Cortex.** O LootingBots e o ORBIT não sabem vestir cinto.
- **Surpresa boa:** com o UseItemsFromAnywhere, o bot já alcança carregadores e granadas no cinto.
- **Surpresa ruim:** remédio no cinto o bot do jogo não enxerga.

## 2. Respostas à dúvida do usuário (perguntas §8)

| Pergunta | Resposta |
|---|---|
| Bots podem nascer com cinto? | **Sim.** Pela lista do APBS (§4). |
| Bots podem lootar cinto? | **Sim, com código do Cortex.** Hoje ninguém faz isso (§6). |
| É assunto do Cortex ou mod novo? | Nascer é configuração do APBS. Lootar e usar é do Cortex. Mod novo não precisa. |
| Fica compatível com o mod de cinto? | Sim. O APBS e o jogo já tratam o item, e o Cortex usa só as regras gerais do jogo. |

## 3. O que cada mod faz

**Pack n Strap.** `PackNStrap` (`packnstrap-src/PackNStrap/PackNStrap.cs:17`) cria o tipo de item `CustomBeltItemClass` (`packnstrap-src/PackNStrap.Core.Items/CustomBeltItemClass.cs:11`), com grades internas. `RegisterCustomItemTypesPatch` (`packnstrap-src/PackNStrap.Patches/RegisterCustomItemTypesPatch.cs:8`) registra o tipo no jogo. Nos dados, os 24 cintos vão no slot `ArmBand`, com 4 a 20 células, e têm `addtoBots` falso. Ou seja: o mod nunca entrega cinto a bot.

**Vestir ao pegar.** `FindSlotForPickupPatch` (`packnstrap-src/PackNStrap.Patches/FindSlotForPickupPatch.cs:11`) ensina o jogo a achar o slot do cinto. `FindSlotToPickUp` (`packnstrap-src/PackNStrap.Patches/FindSlotForPickupPatch.cs:15`) devolve o slot certo para qualquer personagem, inclusive bot.

**Carregador vazio.** `GetPrioritizedGridsForUnloadedObjectPatch` (`packnstrap-src/PackNStrap.Patches/GetPrioritizedGridsForUnloadedObjectPatch.cs:13`) inclui o cinto como destino do carregador vazio. O bot também passa por aqui (`GetPrioritizedGridsForUnloadedObject`, `BotReload.cs:430`). Se ele tiver a bolsa de descarte, `CanAcceptItems` (`packnstrap-src/PackNStrap.Helpers/Common.cs:48`) olha a arma do jogador local, não a do bot. É um erro pequeno e raro.

**UseItemsFromAnywhere.** O Pack n Strap depende dele (`PackNStrap`, `packnstrap-src/PackNStrap/PackNStrap.cs:17`). `ExtendedFastAccessSlots` (`useitems-src/UseItemsAnywhere/Plugin.cs`) troca a lista global de alcance do jogo. O jogo só tem bolsos e colete em `FastAccessSlots` (`EFT.InventoryLogic/Inventory.cs:191`). O mod soma mochila, container seguro e cinto. A troca vale para todo mundo, bots inclusive. `IsAtReachablePlace` (`useitems-src/UseItemsAnywhere.Patches/IsAtReachablePlace.cs:9`) e `ContainerSlotsPatch` (`useitems-src/UseItemsAnywhere.Patches/ContainerSlotsPatch.cs:9`) seguem a mesma ideia. `GetThrowablePriorityGrenadesListPatch` (`useitems-src/UseItemsAnywhere.Patches/GetThrowablePriorityGrenadesListPatch.cs:11`) faz o mesmo para a lista de granadas da tela do jogador.

**BeltSlot.** Quase tudo é tela. Afetam o inventário só `GetPrioritizedContainersPatch` (`beltslot-src/BeltSlot.Patches/GetPrioritizedContainersPatch.cs:10`) e `GetPrioritizedContainersPackNStrapPatch` (`beltslot-src/BeltSlot.Patches/GetPrioritizedContainersPackNStrapPatch.cs:11`), que incluem o cinto na ordem de destino do loot rápido. `InventoryControllerPatch` (`beltslot-src/BeltSlot.Patches/InventoryControllerPatch.cs:8`) existe, mas nunca é ligado. `ItemViewPatch` (`beltslot-src/BeltSlot.Patches/ItemViewPatch.cs:8`) roda a cada item na tela e a cada frame, o que já é o assunto do item 001 do BeltSlot.

## 4. Nascer com cinto

**O APBS já tem tudo:**

- O slot tem lista por tier (P01 §6).
- `CheckIfPackNStrap` (`Generators/CustomBotInventoryGenerator.cs:538`) trata o cinto como recipiente.
- `WttPackNStrap` (`Generators/WeaponGen/Implementations/ExternalInventoryMagGen.cs:116`) coloca os carregadores **primeiro no cinto**, se ele existir.
- Com a regra de braçadeira do SPT, todo PMC usa algo no slot (P01 §6). Cinto e braçadeira disputam a mesma lista, pelo peso.

**Caminhos para ligar:**

| Caminho | Como | Efeito colateral |
|---|---|---|
| Importação | `EnableModdedEquipment` (`Helpers/ItemImportHelper.cs:776`) ligado | Importa **todo** equipamento de mod, não só cintos. Marca o cinto como impossível de saquear do slot, salvo se desligar `PackNStrap_UnlootablePMCArmbandBelts`. |
| Editar `Data` | Somar os cintos à lista `ArmBand` | O mod confere os arquivos e acusa adulteração (`InternalFileValidation`, `Helpers/DataLoader.cs:71`). |
| **Preset do APBS** | Cópia dos dados em `Presets`, com os cintos nas listas (`UsePreset`, `Helpers/DataLoader.cs:50`) | Nenhum sobre os outros itens. Precisa refazer quando o APBS atualizar. |

**Recomendação:** preset. Só os cintos entram, o resto do equipamento fica igual, e o cinto continua saqueável, porque a marca só vem da importação. Nada disso foi testado em jogo.

**Scav.** O APBS dá 10% de chance no slot. Mas o jogo apaga esse slot de quem é scav em `Deleted` (`EFT.InventoryLogic/InventoryController.cs:306`), ao trocar o inventário. Só achei essa troca na morte do jogador observado (`ReplaceInventory`, `GClass3386.cs:114`). Falta ver em jogo se scav com cinto funciona. Começar pelos PMCs é mais seguro.

## 5. Usar o que está no cinto

O que muda com o UseItemsFromAnywhere instalado, que é o caso do SERVER TEST:

| Item no cinto | O bot do jogo alcança? | Por quê |
|---|---|---|
| Carregador | **Sim** | `GetMagazineForReload` (`BotReload.cs:550`) usa a lista de alcance. |
| Granada | A conferir | A lista de alcance vale para `GetReachableItemsOfTypeNonAlloc` (`Class1725.cs:501`), mas não confirmei que o bot usa esse caminho. |
| Munição solta | **Não** | `AvailableEquipmentSlots` (`BotReload.cs:131`) é uma lista própria, sem cinto. |
| Remédio | **Não** | `anySlots` (`BotMedecine.cs:10`) é uma lista própria, sem cinto. |

**Sem o UseItemsFromAnywhere, seria pior:** o APBS põe os carregadores no cinto primeiro, e o bot não os alcançaria. Como o Pack n Strap exige esse mod, esse caso não deve acontecer.

**Efeito fora do cinto:** o mod vale para todos os bots, que podem recarregar direto da mochila ou do container seguro. É menos realista, e o Cortex pode ter regra própria.

## 6. Lootar cinto

**Hoje ninguém faz.** O LootingBots reconhece braçadeira pelo tipo do jogo (`IsArmband`, `LootingBots/Utilities/EquipmentTypes.cs:260`), e cinto é de outro tipo. A busca por esse slot no ORBIT não achou nada.

**Regra geral do jogo.** `IsUnlootableFrom` (`EFT.InventoryLogic/UnlootableComponent.cs:13`) define o que não sai de um slot do corpo. O LootingBots respeita isso. A mesma busca no ORBIT não achou nada.

**Para o Cortex**, sem depender do Pack n Strap:

1. Perguntar ao jogo se o item cabe no slot, com as regras gerais. O patch do Pack n Strap resolve o resto.
2. Conferir se o slot existe, porque ele pode estar apagado (§4).
3. Conferir se o item pode sair do corpo.
4. Comparar pela capacidade: cinto com grades vale mais do que braçadeira.
5. Ao trocar de cinto, levar o conteúdo.

## 7. O que o Cortex precisa saber

- **A ficha do bot (OS7) inclui o slot de braçadeira**, com o conteúdo das grades.
- **Remédio e munição solta no cinto:** a rotina do jogo não acha. A rotina própria do Cortex deve procurar pela ficha.
- **Alcance é decisão do Cortex.** Ele lê a lista do jogo em tempo real, sem assumir quantos slots existem, e decide se o bot pode pegar item da mochila em combate.
- **Sem dependência.** O Cortex funciona igual com ou sem esses mods.

## 8. FIKA

Cinto é um recipiente comum para o inventário do jogo, e todos precisam ter os mesmos mods.

**Para o bloco do FIKA:** se o conteúdo do cinto de um bot aparece certo para o convidado, ao lootar o corpo.

## 9. Defeitos

Nada foi alterado. Os mods são de terceiros, e nosso fork do BeltSlot é da versão antiga.

| # | Defeito | Efeito | Prova |
|---|---|---|---|
| 1 | Bolsa de descarte olha a arma do jogador local. | Bot com essa bolsa decide pela arma errada. Raro. | §3 |
| 2 | `InventoryControllerPatch` nunca é ligado. | Código morto. | §3 |

## 10. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| T1-C1 | Bot nascer com cinto é configuração, não IA. | Decidir fora do Cortex: preset do APBS (§4). |
| T1-C2 | Cinto entra na ficha do bot. | **Regra do Cortex:** ler o slot de braçadeira e suas grades. |
| T1-C3 | Remédio e munição solta no cinto ficam fora das rotinas do jogo. | **Regra do Cortex:** procurar pela ficha, não pelas listas do jogo. |
| T1-C4 | Lista de alcance muda com mod instalado. | **Regra do Cortex:** ler a lista em tempo real, sem assumir tamanho. |
| T1-C5 | Bot pode recarregar da mochila com o UseItemsFromAnywhere. | Decidir na construção: de onde o bot pode pegar item em combate. |
| T1-C6 | Vestir cinto no saque, por regras gerais do jogo. | **Aproveitar a lógica** no saque do Cortex (§6). |
| T1-C7 | Slot pode estar apagado, e item pode ser impossível de tirar. | **Regra do Cortex:** conferir os dois antes de lootar. |
| T1-C8 | Conteúdo do cinto no convidado. | Levar ao bloco do FIKA. |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `class`

`_003Cget_ItemInteractionButtons_003Ed__2`

### `PackNStrap`

`Instance` · `_gameWorld` · `Player` · `PlayerNickname` · `_gameUI` · `_playerProfile` · `BackEndSession` · `PluginPath` · `Awake` · `Update`

### `_003Cget_ItemInteractionButtons_003Ed__2`

`_003C_003E1__state` · `_003C_003E2__current` · `_003C_003El__initialThreadId` · `_003C_003E4__this` · `_003C_003E7__wrap1` · `_003Cget_ItemInteractionButtons_003Ed__2` · `MoveNext` · `_003C_003Em__Finally1`

### `CustomBeltItemClass`

`Tag`

### `Common`

`GetMagDumpPouches`

### `FindSlotForPickupPatch`

`GetTargetMethod` · `Postfix`

### `GetPrioritizedGridsForUnloadedObjectPatch`

`GetTargetMethod` · `PatchPrefix`

### `RegisterCustomItemTypesPatch`

`GetTargetMethod` · `PatchPostfix` · `RegisterCustomTypes`

### `GetPrioritizedContainersPatch`

`GetTargetMethod` · `Prefix`

### `GetPrioritizedContainersPackNStrapPatch`

`GetTargetMethod` · `Prefix`

### `InventoryControllerPatch`

`GetTargetMethod` · `Prefix`

### `ItemViewPatch`

`GetTargetMethod` · `Postfix`

### `Plugin`

`TarkovVersion` · `Awake`

### `ContainerSlotsPatch`

`GetTargetMethod` · `PatchPrefix`

### `IsAtReachablePlace`

`GetTargetMethod` · `Postfix`

### `GetThrowablePriorityGrenadesListPatch`

`GetTargetMethod` · `PatchPrefix`

## Apêndice — complemento

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `Common`

`CanAcceptItems`

### `Plugin`

`ExtendedFastAccessSlots`
