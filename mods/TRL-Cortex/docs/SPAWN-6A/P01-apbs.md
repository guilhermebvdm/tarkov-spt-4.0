---
title: Bloco 6a — P01 — APBS
mod: APBS 2.2.1 (acidphantasm-progressivebotsystem)
date: 2026-11-06
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-06)
executor: Claude (bloco curto)
---

# Bloco 6a — P01 — APBS

> Fonte: `mods/progressivebotsystem-csharp/original` (caminhos relativos a essa pasta). O `modded` é igual ao `original`. Lista: [`P01-lista-arquivos.txt`](P01-lista-arquivos.txt). Inventário: [`P01-inventario-membros.md`](P01-inventario-membros.md).
> Escopo: **só o que afeta os bots.** O mod tem 16131 linhas, e a maior parte é montagem de peças, importação de itens e painel. **Não li** a montagem de peças de arma (`CustomBotEquipmentModGenerator`), o cache de loot nem o painel. `CustomBotWeaponGenerator`, `CustomBotLootGenerator` e `BotConfigHelper` foram lidos só nas partes citadas.
> Liga com: [D01](D01-dynamicspawn.md), [B01](B01-abps.md), perguntas §8 (cinto), §11 (porta).
> Licença CC BY-NC-ND, que não permite obra derivada. Aqui só estudamos a lógica. O Cortex não gera equipamento.

## 1. Resumo em linguagem simples

- **Só servidor.** O APBS não tem parte no cliente. Ele roda antes de o bot existir e entrega o bot vestido. É como a loja que prepara o uniforme antes de o funcionário chegar.
- **Tudo gira em volta do nível do jogador.** O nível do bot fica perto do seu, e cada faixa de nível, o "tier", tem sua lista de armas, munição, equipamento e chance de cada item.
- **Nível não garante equipamento.** 5% dos PMCs nascem "pobres", com tier menor, e 5% nascem vestidos para uma quest.
- **Quest aqui é só roupa.** O bot recebe o equipamento da quest e nada mais. Não existe ação ligada a ela.
- **Arma combina com o mapa.** Mapas fechados puxam armas curtas, e o Woods puxa armas longas.
- **O Cortex não fala com o APBS.** Ele só precisa ler o que o bot realmente carrega, ao nascer. Isso funciona com qualquer gerador.
- **Cinto:** o caminho existe. O slot de braçadeira tem lista própria por tier, e o mod já sabe tratar cintos do Pack n Strap. Falta ver o BeltSlot, no bloco 6b.

## 2. Respostas às perguntas (Q07 §8)

O APBS não spawna. Só duas das seis perguntas se aplicam.

| # | Pergunta | Resposta |
|---|---|---|
| 5 | Geram antes ou durante a raid? | O perfil é gerado quando o jogo pede, e o bot chega pronto ao cliente. |
| — | Saber o tipo do bot | O papel chega ao cliente. O tier não (§3). |
| — | Bot ativo sem perfil pronto | Não acontece: o equipamento faz parte do perfil. |

## 3. Nível e tier

**Nível.** `GenerateBotLevel` (`Patches/GenerateBotLevel.cs:20`) troca o nível do bot. `GetRelativePmcBotLevelRange` (`Patches/GenerateBotLevel.cs:77`) usa o nível do jogador, para mais ou para menos, conforme a faixa. O nível do jogador usado aqui é o de quem pediu o bot (`PlayerLevel`, `Patches/GenerateBotLevel.cs:81`). Com FIKA é o host, ou a média da sala no headless (F02 §6). O valor `CurrentRaidLevel` (`Routers/StaticRouterHooks.cs:94`), gravado ao começar a raid, decide o nível do scav de jogador e alguns filtros de peças. ⚠️ Errata de 2026-11-08: antes este texto dizia que a referência do equipamento vinha dele.

**Tier.** `GetTierByLevel` (`Helpers/TierHelper.cs:26`) converte nível em faixa. O tier do PMC sai do nível do próprio bot (`GetTierByLevel`, `Patches/GenerateBotLevel.cs:60`). O tier mora em `ExtensionData` (`Patches/GenerateBot.cs:23`), um campo extra do servidor. A classe que recebe esses dados no cliente, `InfoClass` (`InfoClass.cs:10`), não tem campo de tier. **O Cortex não deve contar com esse dado.**

**PMC pobre.** Em `GenerateInventoryPatch` (`Patches/GenerateInventory.cs:20`), PMC sem quest tem 5% de chance de cair até 3 tiers (`tierNumber`, `Patches/GenerateInventory.cs:72`). O nível fica alto, e o equipamento fica fraco.

**Perfil novo.** Em perfil recém-criado o mod sai da frente, e vale a geração normal do SPT (`FreshProfile`, `Patches/GenerateBotLevel.cs:35`).

## 4. Equipamento

**Ordem.** `GenerateAndAddEquipmentToBot` (`Generators/CustomBotInventoryGenerator.cs:120`) monta os slots em ordem fixa, para evitar conflito entre peças. `equipmentPool` (`Generators/CustomBotInventoryGenerator.cs:164`) é a lista daquele papel e tier.

**Armas.** `GetDesiredWeaponsForBot` (`Generators/CustomBotInventoryGenerator.cs:547`) sorteia primária, segunda primária e pistola. `MapRangeWeighting` (`Generators/CustomBotWeaponGenerator.cs:113`) sorteia arma longa ou curta pelo mapa: em Customs, 20% longa e 80% curta. Scav comum sempre recebe curta, e atirador, longa (`PickWeightedWeaponTemplateFromPool`, `Generators/CustomBotWeaponGenerator.cs:109`).

**Duas primárias.** Com duas armas, `PickWeightedWeaponTemplateFromPoolWithBothPrimary` (`Generators/CustomBotWeaponGenerator.cs:138`) dá uma curta e uma longa. No tier 4 isso acontece com 10% dos PMCs. Nesse caso, o bot tem escolha real de arma por distância.

**Munição.** Vem por tier e por papel. `ToploadConfig` (`Models/ApbsServerConfig.cs:343`) põe munição melhor no topo do carregador em 30% dos PMCs. `AddAmmoToSecureContainer` (`Generators/CustomBotWeaponGenerator.cs:682`) guarda munição no container seguro.

**Luz, laser e visão noturna.** `AdjustNvGs` (`Helpers/BotConfigHelper.cs:815`) só sorteia o estado ao nascer: laser ligado em 50% (`LaserIsActiveChancePercent`, `Helpers/BotConfigHelper.cs:826`), lanterna em 25% à noite (`LightIsActiveNightChancePercent`, `Helpers/BotConfigHelper.cs:825`) e visão noturna em 95% à noite (`NvgIsActiveChanceNightPercent`, `Helpers/BotConfigHelper.cs:828`). Depois disso, quem decide é a IA.

**Estado do material.** `SetWeaponDurability` (`Helpers/BotConfigHelper.cs:715`) define o desgaste: PMC com 95 a 100%, e scav com 70 a 90%. Arma gasta falha mais, e o bot precisa lidar com isso.

**Vida.** `NormalizeHealth` (`Helpers/BotConfigHelper.cs:990`) pode igualar a vida de todos os bots. Vem desligado.

**Chaves.** `ScavPushKeyConfig` (`Helpers/BotConfigHelper.cs:241`) pode colocar chaves de verdade na mochila dos scavs. Vem desligado.

## 5. Quests

`ShouldBotHaveQuest` (`Helpers/BotQuestHelper.cs:38`) dá 5% de chance ao PMC. `SelectQuest` (`Helpers/BotQuestHelper.cs:46`) escolhe entre 20 quests pelo nível e pelo mapa. Exemplos: "Fishing Gear" em Shoreline, "Setup" em Customs e a série "Punisher".

`QuestData` (`Models/ApbsQuesting.cs:15`) só lista equipamento e peças exigidas. O dado é usado na geração e descartado. O bot aparece com o equipamento certo, mas não sabe que tem quest, e nenhum dado chega ao cliente.

**Para o Cortex:** a ideia de combinar equipamento com objetivo é boa. O caminho inverso é mais simples: o Cortex olha o que o bot carrega e escolhe o objetivo. Um bot com arma longa pode preferir um ponto alto.

## 6. Braçadeira e cinto (perguntas §8)

**O slot.** A lista `ArmBand` existe por tier e por papel. No tier 4, o PMC tem 50% de chance de usar, e o scav tem 10%.

**Regra do SPT.** Por padrão, o SPT força a braçadeira da facção em todo PMC. `ForceArmband` (`Generators/CustomBotInventoryGenerator.cs:144`) tenta aplicar isso, mas `armbands` (`Generators/CustomBotInventoryGenerator.cs:153`) é a lista do modelo do jogo, e o APBS monta com a própria lista. Só a chance muda para 100% (`EquipmentChances`, `Generators/CustomBotInventoryGenerator.cs:157`). Resultado: todo PMC usa algo no slot, mas sorteado da lista do APBS. **A cor da braçadeira não indica a facção.**

**Cintos.** `IsPackNStrapBelt` (`Services/ItemImportService.cs:389`) coloca cintos do Pack n Strap na lista desse slot, quando a importação está ligada (`EnableModdedEquipment`, `Helpers/ItemImportHelper.cs:776`). Ela vem desligada. `MarkPackNStrapUnlootable` (`Helpers/ItemImportHelper.cs:1029`) marca o cinto como impossível de saquear naquele slot. `CheckIfPackNStrap` (`Generators/CustomBotInventoryGenerator.cs:538`) trata o cinto como recipiente, para receber itens. `IsArmband` (`Helpers/ItemImportHelper.cs:980`) importa qualquer item da classe de braçadeira, e o peso vem de `ArmBandWeight` (`Models/ApbsServerConfig.cs:910`).

**Resposta parcial à dúvida do §8:** bot nascer com cinto parece possível sem mod novo, se o item do BeltSlot for aceito por essa importação. O bloco 6b confere isso.

## 7. O que o Cortex precisa saber

**A ficha do bot.** Tudo o que o APBS decide chega como inventário. Nada chega como explicação. O Cortex deve montar uma ficha ao nascer, lendo o que existe de verdade: arma, tipo de arma, munição, colete, capacete, visão noturna, granadas, remédios e chaves. A ficha é atualizada quando o inventário muda. Isso vale com qualquer gerador, e sem depender do APBS.

| Tentação | Por que não | O Cortex faz |
|---|---|---|
| Deduzir força pelo nível | PMC pobre tem nível alto e equipamento fraco. | Lê o equipamento. |
| Ler o tier | Não chega ao cliente. | Lê o equipamento. |
| Saber a facção pela braçadeira | A cor é sorteada. | Usa o lado do perfil. |
| Assumir vida padrão | Pode ser normalizada. | Lê a vida real. |
| Sortear chave sem olhar a mochila | Bot pode ter chave de verdade. | Confere o inventário antes do sorteio (perguntas §11). |
| Assumir arma confiável | Arma de scav é gasta. | Trata falha de arma. |

**Decisões que ficam com a IA:**

- **Trocar de arma pela distância**, quando o bot tem duas primárias.
- **Ligar e desligar** lanterna, laser e visão noturna. O APBS só define o estado inicial.

**Sem conflito técnico.** O APBS roda no servidor e o Cortex no cliente, e nenhum mexe no outro.

## 8. FIKA

**Para o bloco do FIKA:** `CurrentRaidLevel` é um valor único, gravado por quem chama o início da raid. Com vários jogadores ou com o headless, falta conferir de quem é o nível que vale. Pelo código, o último a chamar sobrescreve. O nível do perfil do headless pode acabar decidindo o equipamento dos bots.

## 9. Defeitos do APBS

O mod é de terceiro, e o nosso `modded` é igual ao original. Não abri item de backlog.

| # | Defeito | Efeito | Prova |
|---|---|---|---|
| 1 | Braçadeira da facção aplicada numa lista que não é usada. | PMC usa braçadeira sorteada. | §6 |
| 2 | Nível da raid em valor único. | Em coop, o último perfil decide. Sem prova em jogo. | §8 |

## 10. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| P1-C1 | Equipamento chega pronto, sem explicação. | **Regra do Cortex:** ficha do bot lida do inventário real, ao nascer e quando mudar. |
| P1-C2 | Nível não mede força. | **Regra do Cortex:** decidir pelo equipamento, nunca pelo nível ou tier. |
| P1-C3 | Braçadeira não indica facção. | **Regra do Cortex:** usar o lado do perfil. |
| P1-C4 | Bot com arma curta e arma longa. | Decidir na construção: trocar de arma pela distância. |
| P1-C5 | Luz, laser e visão noturna com estado só inicial. | Decidir na construção: quando ligar e desligar. |
| P1-C6 | Chave real pode existir na mochila. | **Regra do Cortex:** conferir o inventário antes do sorteio de porta. |
| P1-C7 | Arma gasta falha mais. | **Regra do Cortex:** tratar falha de arma no combate. |
| P1-C8 | Quest só como equipamento. | Avaliar o caminho inverso: equipamento influencia o objetivo. |
| P1-C9 | Cinto pelo slot de braçadeira. | Levar ao bloco 6b. |
| P1-C10 | Nível da raid em coop e headless. | Respondido no F02 §6 (errata de 2026-11-08): PMC pelo nível de quem pede o bot, o host ou a média da sala no headless; o valor único só pesa no scav de jogador e em filtros de peças. |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `class`

`GenerateBotPatch` · `GeneratePlayerScavPatch` · `PlayerScavGeneratorGeneratePatch` · `GetRandomizedMaxArmorDurabilityPatch` · `BotActivityHelper` · `QuestBotGenerationDetails` · `QuestDataJson` · `RaidInformation`

### `record`

`ApbsBotData`

### `GenerateBotPatch`

`GetTargetMethod` · `Postfix`

### `GenerateBotLevel`

`GetTargetMethod` · `Prefix` · `ChooseBotLevel` · `SetBotPrestigeInfo`

### `GenerateInventoryPatch`

`GetTargetMethod` · `Prefix`

### `GeneratePlayerScavPatch`

`RandomUtil` · `DatabaseService` · `GetTargetMethod` · `Prefix` · `Postfix`

### `PlayerScavGeneratorGeneratePatch`

`Cloner` · `SaveServer` · `CustomBotLootCacheService` · `GetTargetMethod` · `Postfix`

### `GetRandomizedMaxArmorDurabilityPatch`

`ScavRoles` · `BossRoles` · `FollowerRoles` · `SpecialRoles` · `PmcRoles` · `GetTargetMethod` · `Prefix` · `message` · `GenerateMaxArmorDurability`

### `BotQuestHelper`

`QuestDataJson` · `_apbsLogger` · `_randomUtil` · `_modHelper` · `OnLoad` · `GetAvailableQuests`

### `None`

`GetTierInfo` · `GetTierUpperLevelDeviation` · `GetTierLowerLevelDeviation` · `GetScavTierUpperLevelDeviation` · `GetScavTierLowerLevelDeviation` · `BotEquipmentHelper` · `OnLoad` · `CheckChadOrChill` · `GetTierMods` · `GetTierChances` · `GetTierAmmo` · `GetTierEquipment` · `GetTierAppearance` · `GetModsByBotRole` · `GetEquipmentByBotRole` · `GetEquipmentByBotRoleAndSlot` · `GetChancesByBotRole` · `GetAmmoByBotRole` · `GetAppearanceByBotRole` · `NewTierCalc`

### `BotActivityHelper`

`_alwaysDisabled` · `_bosses` · `_followers` · `_pmcs` · `_scavs` · `_specials` · `_events` · `OnLoad` · `IsBotEnabled` · `DoesBotExist` · `IsBotDisabled`

### `QuestBotGenerationDetails`

`IsQuesting` · `QuestBotGear`

### `QuestDataJson`

`AvailableQuests`

### `QuestData`

`IsQuestEnabled` · `QuestName` · `RequiredMap` · `RequiredWeaponMods` · `RequiredWeaponModSlots` · `RequiredWeaponModBaseClasses` · `RequiredEquipmentSlots` · `Headwear` · `Earpiece` · `FaceCover` · `ArmorVest` · `Eyewear` · `TacticalVest` · `Backpack` · `PrimaryWeapon` · `Holster` · `Scabbard` · `MinLevel` · `MaxLevel`

### `ApbsBotData`

`Role` · `EquipmentRole`

### `RaidInformation`

`CurrentSessionId` · `HighestPrestigeLevel` · `RaidLocation` · `NightTime` · `IsInRaid`

### `CustomBotInventoryGenerator`

`_logger` · `_randomUtil` · `_profileActivityService` · `_botLootGenerator` · `_botGeneratorHelper` · `_profileHelper` · `_botHelper` · `_weightedRandomHelper` · `_itemHelper` · `_weatherHelper` · `_serverLocalisationService` · `_botEquipmentFilterService` · `_botEquipmentModPoolService` · `_botInventoryContainerService` · `_botInventoryGenerator` · `_botEquipmentHelper` · `_customBotWeaponGenerator` · `_customBotEquipmentModGenerator` · `_botConfig` · `_pmcConfig` · `_equipmentSlotsWithInventory` · `_excludedEquipmentSlots` · `_slotsToCheck` · `GenerateAndAddWeaponsToBot` · `GetPocketPoolByGameEdition` · `GenerateEquipment` · `AddWeaponAndMagazinesToInventory`

## Apêndice — complemento

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `GenerateBotLevel`

`GetRelativePmcBotLevelRange`

### `BotQuestHelper`

`ShouldBotHaveQuest` · `SelectQuest`

### `None`

`TierHelper` · `GetTierByLevel`

### `ApbsBotData`

`Level` · `Tier`

### `RaidInformation`

`FreshProfile` · `CurrentRaidLevel`

### `CustomBotInventoryGenerator`

`GenerateAndAddEquipmentToBot` · `CheckIfPackNStrap` · `GetDesiredWeaponsForBot`
