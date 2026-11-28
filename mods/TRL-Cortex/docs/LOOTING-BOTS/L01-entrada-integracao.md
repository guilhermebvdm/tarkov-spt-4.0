---
title: LootingBots — L01 — Entrada, configuração, camada e integração
mod: LootingBots 1.7.0
date: 2026-11-04
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-04)
executor: Claude (formato profundo)
---

# LootingBots — L01 — Entrada, configuração, camada e integração

> Fonte: `mods/SPT-LootingBots/original` (caminhos relativos a essa pasta). Lista: [`L01-lista-arquivos.txt`](L01-lista-arquivos.txt). Inventário: [`L01-inventario-membros.md`](L01-inventario-membros.md) (20 arquivos, 1900 linhas, 23 tipos).
> O `modded` do repositório é igual ao original nos fontes. O mod **não está instalado** no modpack atual. O Cortex não copia código: aqui estudamos a lógica.

## 1. Resumo em linguagem simples

- **O que é.** Um mod que faz os bots saquearem corpos, containers e itens soltos. Tem uma parte no cliente (BepInEx) e uma pequena no servidor.
- **Como entra no cérebro do bot.** Uma única camada, `LootingLayer`, é adicionada aos cérebros com **prioridade baixa** (4, 5, 11 ou 13). Ela só decide "estou saqueando ou procurando loot?". Toda a inteligência fica em dois componentes presos ao bot, vistos no L02.
- **Como cede ao combate.** A camada **não testa combate**. Ela simplesmente perde: qualquer camada de combate tem prioridade maior. Ao perder, o `Stop` encerra a busca e o saque. É uma solução simples e limpa.
- **Desliga o saque do próprio jogo** para todos os bots, inclusive os que o mod não comanda.
- **Muda duas coisas globais:** bots saqueadores trocam de arma com mais frequência, e o mod de servidor **desliga o limite de descarte** de itens para o jogo todo.
- **Configuração.** 34 opções, com bom padrão de desempenho: no máximo 20 bots saqueando e 3 varreduras ao mesmo tempo.
- **Outros mods.** Oferece 5 comandos por reflexão, sem exigir o mod instalado. SAIN e QuestingBots usam. Um deles tem defeito: `GetItemPrice` recebe o tipo errado.
- **FIKA.** Não há nenhum código de FIKA neste bloco. A camada só existe onde o cérebro roda, que é o host. A parte de inventário fica para o L03.

## 2. Respostas às perguntas do bloco

1. **Como entra e quando cede ao combate?** Ver §4. Entra por camada de prioridade baixa e cede por perder a disputa, sem checar combate.
2. **O que outros mods pedem e leem?** Forçar varredura, impedir saque por um tempo, saber se o inventário está cheio, o valor saqueado e o preço de um item (§5).
3. **O que o mod de servidor muda?** Desliga o limite de descarte e, por opção, tira o loot com que os bots nascem (§8).
4. **Funciona em coop?** Sem código específico neste bloco. O ponto crítico são as transferências de inventário, no L03.

## 3. O plugin — `LootingBots`

`LootingBots/LootingBots.cs:14`, com dependência do BigBrain 1.4.0. Identidade em `MOD_GUID`, `MOD_NAME` e `MOD_VERSION`. `_patchManager` liga os patches por descoberta automática.

`Awake` (`LootingBots/LootingBots.cs:446`), na ordem:
1. cria as opções (`LootFinderSettings`, `LootSettings`, `PerformanceSettings`);
2. cria os logs `LootLog`, `InteropLog` e `ItemAppraiserLog`, e o avaliador `ItemAppraiser`;
3. liga os patches;
4. tira do jogo a camada "Utility peace" de vários cérebros (`LootingBots/LootingBots.cs:461`);
5. tira a camada de saque da BSG, "LootPatrol", de `Assault`, `PmcUsec` e `PmcBear` (`LootingBots/LootingBots.cs:467`);
6. adiciona a camada de saque, com prioridades por grupo de cérebros:

| Cérebros | Prioridade | Linha |
|---|---|---|
| Scavs, cultista comum, chefes e seguidores | 4 | `LootingBots/LootingBots.cs:469` |
| `PMC`, `PmcUsec`, `PmcBear`, `ExUsec`, `ArenaFighter` | 5 | `LootingBots/LootingBots.cs:500` |
| `SectantWarrior` | 13 | `LootingBots/LootingBots.cs:502` |
| `SectantPriest` | 13 | `LootingBots/LootingBots.cs:504` |
| `Obdolbs` | 11 | `LootingBots/LootingBots.cs:506` |

As listas têm nomes repetidos (`BossSanitar`, `ExUsec`), sem efeito prático aparente.

`Update` (`LootingBots/LootingBots.cs:509`) roda todo frame e só atualiza preços **fora de raid**. Ele usa `GClass2340.InRaid` (`LootingBots/LootingBots.cs:517`), o `InGameStatus`, marcado como obsoleto pela BSG. Com preços do mercado, renova a cada 30 minutos; com o manual do jogo, uma vez.

### 3.1 Opções

Padrões: `SettingsDefaults` = Scav, PMC, Scav de jogador e Raider. `CanPickupEquipmentDefaults` = colete blindado, armadura, mochila, granada, capacete, colete, arma, dogtag, fone, cobertura de rosto, óculos e **braçadeira**.

| Opção | Padrão | Efeito |
|---|---|---|
| `CorpseLootingEnabled`, `ContainerLootingEnabled`, `LooseItemLootingEnabled` | tipos padrão | Quem saqueia corpo, container e item solto |
| `DetectCorpseDistance`, `DetectContainerDistance`, `DetectItemDistance` | 80 m | Alcance de detecção |
| `DetectCorpseNeedsSight`, `DetectContainerNeedsSight`, `DetectItemNeedsSight` | nenhum | Exigir linha de visão |
| `InitialStartTimer` | 6 s | Espera após nascer |
| `LootScanInterval` | 15 s | Intervalo entre varreduras |
| `TransactionDelay` | 3000 ms | Pausa depois de pegar um item |
| `UseExamineTime` | ligado | Simula o tempo de examinar |
| `BotsAlwaysCloseContainers` | ligado | Fecha o container ao terminar |
| `UseMarketPrices` | desligado | Preço do mercado em vez do manual |
| `ValueFromMods` | ligado | Soma os acessórios no valor da arma |
| `CanStripAttachments` | ligado | Tira acessórios da arma |
| `LootTimeout` | 180 s | Desiste de saquear |
| `PMCMinLootThreshold`, `PMCMaxLootThreshold` | 12000, 0 | Faixa de valor para PMC (0 = sem limite) |
| `ScavMinLootThreshold`, `ScavMaxLootThreshold` | 5000, 0 | Faixa de valor para os demais |
| `PMCGearToEquip`, `ScavGearToEquip` | tudo | O que pode equipar |
| `PMCGearToPickup`, `ScavGearToPickup` | padrão acima | O que pode guardar |
| `MaxActiveLootingBots` | 20 | Bots saqueando ao mesmo tempo |
| `LimitDistanceFromPlayer` | 0 | Sem saque além dessa distância (0 = sem limite) |
| `MaxConcurrentScans` | 3 | Varreduras ao mesmo tempo |
| `DebugLootNavigation`, `LootingLogLevels`, `InteropLogLevels`, `ItemAppraiserLogLevels`, `FilterLogsOnBot` | desligados | Depuração |

No código, as camadas: `BrainManager.RemoveLayer(`, `BrainManager.RemoveLayer("LootPatrol", ["Assault", "PmcUsec", "PmcBear"]);`, `BrainManager.AddCustomLayer(`, `BrainManager.AddCustomLayer(typeof(LootingLayer), ["PMC", "PmcUsec", "PmcBear", "ExUsec", "ArenaFighter"], 5);`, `BrainManager.AddCustomLayer(typeof(LootingLayer), ["SectantWarrior"], 13);`, `BrainManager.AddCustomLayer(typeof(LootingLayer), ["SectantPriest"], 13);`, `BrainManager.AddCustomLayer(typeof(LootingLayer), ["Obdolbs"], 11);`.

As opções: `CorpseLootingEnabled = Config.Bind(`, `DetectCorpseNeedsSight = Config.Bind(`, `DetectCorpseDistance = Config.Bind(`, `ContainerLootingEnabled = Config.Bind(`, `DetectContainerNeedsSight = Config.Bind(`, `DetectContainerDistance = Config.Bind(`, `LooseItemLootingEnabled = Config.Bind(`, `DetectItemNeedsSight = Config.Bind(`, `DetectItemDistance = Config.Bind(`, `LootingLogLevels = Config.Bind(`, `InteropLogLevels = Config.Bind(`, `FilterLogsOnBot = Config.Bind(`, `DebugLootNavigation = Config.Bind(`, `InitialStartTimer = Config.Bind(`, `LootScanInterval = Config.Bind(`, `TransactionDelay = Config.Bind(`, `UseExamineTime = Config.Bind(`, `BotsAlwaysCloseContainers = Config.Bind(`, `UseMarketPrices = Config.Bind(`, `ValueFromMods = Config.Bind(`, `CanStripAttachments = Config.Bind(`, `LootTimeout = Config.Bind(`, `PMCMinLootThreshold = Config.Bind(`, `PMCMaxLootThreshold = Config.Bind(`, `PMCGearToEquip = Config.Bind(`, `PMCGearToPickup = Config.Bind(`, `ScavMinLootThreshold = Config.Bind(`, `ScavMaxLootThreshold = Config.Bind(`, `ScavGearToEquip = Config.Bind(`, `ScavGearToPickup = Config.Bind(`, `ItemAppraiserLogLevels = Config.Bind(`, `MaxActiveLootingBots = Config.Bind(`, `LimitDistanceFromPlayer = Config.Bind(`, `MaxConcurrentScans = Config.Bind(`.

## 4. A camada — `LootingLayer`

`LootingBots/LootingLayer.cs:11`. Guarda `_lootingBrain` e `_lootFinder`.

- O construtor `LootingLayer` (`LootingBots/LootingLayer.cs:16`) adiciona `LootingBrain` e `LootFinder` ao objeto do jogador e os inicia. Todo bot com a camada ganha os dois, mesmo que seu tipo esteja desligado.
- `GetName` devolve "Looting".
- `IsActive` (`LootingBots/LootingLayer.cs:37`): bot ativo, sem cura pendente, cérebro ligado e com varredura marcada ou saque em andamento. **Não olha inimigo nem combate.** Custo baixo, só leituras.
- `Start` atualiza a contagem de espaço e pausa a patrulha.
- `Stop` encerra busca e saque, atualiza o espaço e retoma a patrulha.
- `GetNextAction` escolhe saquear (`LootingLogic`), procurar (`FindLootLogic`) ou esperar (`PeacefulLogic`).
- `IsCurrentActionEnding` também reinicia o tempo de varredura ao terminar um saque, um efeito colateral dentro de um teste.
- `BuildDebugText` monta o painel de depuração.
- `EndLooting` (`LootingBots/LootingLayer.cs:118`) não tem chamador. Código morto.

**Lógica a aproveitar:** a camada é fina e a saída do combate não exige nenhum teste. Mesma ideia da camada hospedeira do BigBrain.

## 5. Integração com outros mods — `External` e `LootingBotsInterop`

`External` (`LootingBots/External.cs:9`) é o lado do mod. `_interopLogs` guarda um log por bot sem segurar o bot na memória (`ConditionalWeakTable`).

- `ForceBotToScanLoot`: varre na próxima chance, mesmo sem espaço (só avisa).
- `PreventBotFromLooting`: empurra a próxima varredura e para o saque.
- `CheckIfInventoryFull`: consulta o espaço.
- `GetNetLootValue`: valor saqueado na raid.
- `GetItemPrice` (`LootingBots/External.cs:109`): preço pelo avaliador.
- Apoios: `GetAllComponents`, `GetLootingBrain`, `GetLootFinder` e `GetOrCreateInteropLog`.

`LootingBotsInterop` (`LootingBots/LootingBotsInterop.cs:9`) é o arquivo que outros mods copiam para o projeto deles. Ele acha o mod sem depender dele:

- `IsLootingBotsLoaded` consulta os plugins uma vez (`_LootingBotsLoadedChecked`, `_IsLootingBotsLoaded`);
- `Init` acha `_LootingBotsExternalType` (`_LootingBotsInteropInited`) e guarda os métodos: `AccessTools.Method(_LootingBotsExternalType, "ForceBotToScanLoot")`, `AccessTools.Method(_LootingBotsExternalType, "PreventBotFromLooting")`, `AccessTools.Method(_LootingBotsExternalType, "CheckIfInventoryFull")`, `AccessTools.Method(_LootingBotsExternalType, "GetNetLootValue")` e `AccessTools.Method(_LootingBotsExternalType, "GetItemPrice")`, em `_ForceBotToScanLootMethod`, `_PreventBotFromLootingMethod`, `_CheckIfInventoryFullMethod`, `_GetNetLootValueMethod` e `_GetItemPriceMethod`;
- `TryForceBotToScanLoot`, `TryPreventBotFromLooting`, `CheckIfInventoryFull`, `GetNetLootValue` e `GetItemPrice` chamam por reflexão e devolvem falso ou zero se o mod faltar.

⚠️ **Defeito:** o `GetItemPrice` do interop recebe `LootItem` (`LootingBots/LootingBotsInterop.cs:145`), e o do `External` espera `Item`. Um `LootItem` não é um `Item`, então a chamada por reflexão falha com exceção. O SAIN tem a mesma cópia. Não foi testado em jogo.

**Quem usa:** SAIN, na extração e na camada de paz; QuestingBots, nos monitores de saque e audição.

**Lógica a aproveitar:** integração sem dependência, com poucos comandos claros. O Cortex deve oferecer o equivalente, com teste do tipo dos parâmetros.

## 6. Patches

Os sete entram por descoberta automática, sem opção de desligar.

### 6.1 Saque do jogo desligado — `LootDataHaveActionsPatch` e `LootDataSetTargetLootClusterPatch`

- `LootDataHaveActionsPatch` troca o corpo de `HaveActions` por "devolve falso" com `Transpile` (`LootingBots/Patches/LootDataHaveActionsPatch.cs:20`). Alvo: `typeof(PatrolLootPointsData).GetMethod(nameof(PatrolLootPointsData.HaveActions)`, a versão de `PatrolLootPointsData.cs:156`.
- `LootDataSetTargetLootClusterPatch` troca o corpo de `SetTargetLootCluster` por retorno vazio (`LootingBots/Patches/LootDataSetTargetLootClusterPatch.cs:16`). Alvo: `typeof(PatrolLootPointsData).GetMethod(nameof(PatrolLootPointsData.SetTargetLootCluster))`, em `PatrolLootPointsData.cs:300`.

Valem para **todos** os bots. Os dois `GetTargetMethod` só apontam o alvo. Quem usa esses métodos é a camada de saque da BSG, `LootPatrol` (`GClass117.cs:610`).

### 6.2 Vida útil — `CleanCacheOnRaidEndPatch` e `RemoveLootingBrainPatch`

- `CleanCacheOnRaidEndPatch`: `PatchPrefix` (`LootingBots/Patches/CleanCacheOnRaidEndPatch.cs:16`) em `typeof(GameWorld).GetMethod(nameof(GameWorld.Dispose), BindingFlags.Public \| BindingFlags.Instance)` zera `ActiveLootCache`, `ActiveBotCache` e `ScanScheduler`.
- `RemoveLootingBrainPatch`: `PatchPrefix` (`LootingBots/Patches/RemoveLootingBrainPatch.cs:17`) em `typeof(BotOwner).GetMethod(nameof(BotOwner.Dispose), BindingFlags.Public \| BindingFlags.Instance)` destrói os dois componentes e limpa os caches do bot.

Boa disciplina: limpa por bot e por raid. O `GetTargetMethod` de cada um só aponta o alvo.

### 6.3 Comportamento — `EnableWeaponSwitchingPatch`, `InvokeOnKillPatch` e `OnAirdropLandedPatch`

- `EnableWeaponSwitchingPatch`: `PatchPostfix` (`LootingBots/Patches/EnableWeaponSwitchingPatch.cs:16`) em `typeof(BotDifficultySettingsClass).GetMethod(nameof(BotDifficultySettingsClass.ApplyPresetLocation))`. Para tipos que saqueiam, põe `CHANCE_TO_CHANGE_WEAPON` em 80 e `CHANCE_TO_CHANGE_WEAPON_WITH_HELMET` em 40, para o bot usar a arma que pegou. Muda o combate de todos esses bots.
- `InvokeOnKillPatch`: `Postfix` (`LootingBots/Patches/InvokeOnKillPatch.cs:18`) em `typeof(LocalPlayer).GetMethod(nameof(LocalPlayer.OnBeenKilledByAggressor))`. Quando um bot mata, chama `KillTarget` (`BotPersonalStats.cs:228`), que dispara o evento usado para priorizar o corpo da vítima (L02). Não achei outro chamador no jogo. No FIKA, `OnBeenKilledByAggressor` chama a base (`FikaBot.cs:174`).
- `OnAirdropLandedPatch`: `Postfix` (`LootingBots/Patches/OnAirdropLandedPatch.cs:18`) em `typeof(AirdropLogicClass).GetMethod(nameof(AirdropLogicClass.method_0))` avisa pelo evento `OnAirdropLanded` (`LootingBots/Patches/OnAirdropLandedPatch.cs:9`) que um container chegou.

Os três `GetTargetMethod` só apontam o alvo.

## 7. Apoios — `ActiveBotCache`, `BotType`, `BotTypeUtils`, `LootingBotsExtensions`, `GameObjectHelper`, `LogLevel`, `BotLog`, `Log`, `LogUtils` e `ConfigurationManagerAttributes`

- `ActiveBotCache` (`LootingBots/Utilities/ActiveBotCache.cs:8`): a lista `ActiveBots` dos bots com saque ligado, com `Reset`, `Add`, `Has`, `Remove` e `GetSize`. Aplica o limite de `MaxActiveLootingBots`.
- `BotType` (`LootingBots/Utilities/BotTypes.cs:7`): grupos de bots em bandeiras.
- `BotTypeUtils` (`LootingBots/Utilities/BotTypes.cs:22`): testes `HasScav`, `HasPmc`, `HasPlayerScav`, `HasRaider`, `HasCultist`, `HasBoss`, `HasFollower` e `HasBloodhound`; `IsBotEnabled` traduz a função do bot para o grupo; `IsPMC`, `IsScav` e `WillBeAPlayerScav`. `IsBoss` cria uma lista nova a cada chamada (`LootingBots/Utilities/BotTypes.cs:146`). Função fora da lista devolve falso, então funções de mods ficam sem saque.
- `LootingBotsExtensions`: `GetClosestPlayer` (`LootingBots/LootingBotsExtensions.cs:8`) acha o jogador vivo mais perto; `GetFirstItem` pega o primeiro de uma lista.
- `GameObjectHelper`: `DrawSphere` desenha esferas de depuração.
- `LogLevel`, `Log` e `BotLog`: níveis e logs por bot. `Log` tem `LogDebug`, `LogInfo`, `LogWarning` e `LogError`; `BotLog` tem os mesmos, mais `_log`, `_botOwner`, `_botString`, o construtor `BotLog` e `FormatMessage`, que prefixa o bot e filtra por `FilterLogsOnBot`.
- `LogUtils`: `HasError`, `HasWarning`, `HasInfo`, `HasDebug` e `Name`.
- `ConfigurationManagerAttributes`: arquivo padrão da comunidade para o menu F12, com `ShowRangeAsPercent`, `CustomDrawer`, `Browsable`, `Category`, `DefaultValue`, `HideDefaultButton`, `HideSettingName`, `Description`, `DispName`, `Order`, `ReadOnly`, `IsAdvanced`, `ObjToStr` e `StrToObj`.

## 8. Mod de servidor — `PostDBLoad`, `ConfigModel` e `ModMetadata`

- `ModMetadata`: `ModGuid`, `Name`, `Author`, `Contributors`, `Version`, `SptVersion`, `Incompatibilities`, `ModDependencies`, `Url`, `IsBundleMod` e `License`.
- `ConfigModel`: `PmcSpawnWithLoot` e `ScavSpawnWithLoot`, ambos ligados por padrão.
- `PostDBLoad` (`LootingBotsServerMod/PostDBLoad.cs:14`), com `_config`, `_pmcConfig` e `_botConfig`. `OnLoad` (`LootingBotsServerMod/PostDBLoad.cs:29`):
  1. se a opção estiver desligada, `EmptyInventory` (`LootingBotsServerMod/PostDBLoad.cs:81`) zera os pesos de loot de mochila, colete e bolsos com `ClearWeights`, para PMC ou Scav nascerem vazios;
  2. marca sem seguro os itens com limite de descarte;
  3. põe `DiscardLimitsEnabled` em falso para o jogo todo (`LootingBotsServerMod/PostDBLoad.cs:75`).

Sem esse limite, nenhum item recebe `DiscardLimit` ao ser criado (`Item.cs:593`), e o controle de `HasDiscardLimits` (`Player.cs:889`) deixa de pesar. Esse controle vale para quem não é Scav, ou seja, também para PMCs bots. É uma mudança global para permitir que bots movam esses itens.

## 9. Diferenças do fork

Não há fork de lógica: o `modded` só difere em arquivos gerados de build.

## 10. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| L1-C1 | Camada fina, de prioridade baixa, que cede ao combate sem testar nada. | **Aproveitar a lógica** com código próprio: o saque é uma tarefa de baixa prioridade do gestor do Cortex. |
| L1-C2 | Limites simples de custo: bots saqueando e varreduras simultâneas. | **Aproveitar a lógica**, ligada ao orçamento do agendador. |
| L1-C3 | Desliga o saque do jogo para todos os bots. | Decidir se o Cortex faz o mesmo, e só nos bots dele. |
| L1-C4 | Mudanças globais: troca de arma e limite de descarte. | Só nos bots do Cortex quando possível. O limite de descarte precisa de estudo próprio (S13-C1). |
| L1-C5 | Interop sem dependência, com defeito de tipo. | Oferecer o equivalente, com teste de assinatura. |
| L1-C6 | Limpeza por bot e por raid bem feita. | **Aproveitar a lógica** (SO9). |
| L1-C7 | Funções de mods ficam sem saque, porque a lista de tipos é fixa. | Decidir por capacidade do bot, não por lista de funções. |
