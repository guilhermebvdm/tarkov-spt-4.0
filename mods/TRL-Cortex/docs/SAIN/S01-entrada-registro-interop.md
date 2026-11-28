---
title: SAIN — S01 — Entrada, registro e interop
mod: SAIN 4.4.3 (original)
date: 2026-11-01
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-01)
executor: Claude
---

# SAIN — S01 — Entrada, registro e interop

> Fonte: `mods/SAIN/original` (caminhos abaixo relativos a essa pasta). Lista de arquivos: [`S01-lista-arquivos.txt`](S01-lista-arquivos.txt). Inventário: [`S01-inventario-membros.md`](S01-inventario-membros.md) (20 arquivos, 3147 linhas, 25 tipos). Tabela gerada: [`S01a-tabela-camadas-sain.md`](S01a-tabela-camadas-sain.md) (camadas do SAIN cruzadas com os 50 cérebros do EFT).

## 1. Resumo em linguagem simples

- **Na inicialização** o SAIN carrega o preset, liga **todos** os seus patches de uma vez (descoberta automática) e registra as camadas no BigBrain. Isso acontece uma vez, na abertura do jogo.
- **As camadas** são as mesmas para quase todo bot:
  - **Debug** (99);
  - **Evitar ameaça** (80);
  - **Extração** (24);
  - **Combate em grupo** (22);
  - **Combate solo** (20).

  Bosses e seguidores recebem o combate em 70/69; os Goons, em 64/62. O SAIN tira do cérebro vanilla as camadas de combate por **nome**.
- **O cruzamento com os cérebros do jogo** ([S01a](S01a-tabela-camadas-sain.md)) mostra três coisas:
  - **16 dos 50 cérebros não ganham camada nenhuma**: os seguidores do Kolontay, o atirador do Boar, o ajudante do Tagilla, quatro seitas, Zryachiy e eventos, Marksman, BTR e infectados. 7 nomes de cérebro do SAIN não existem no jogo, e por isso esses bots ficam 100% vanilla.
  - **A maioria dos nomes da lista de remoção não existe** no cérebro em que é aplicada. Os cérebros têm nomes de camada diferentes, e a lista é genérica.
  - **Ficam camadas vanilla acima do combate do SAIN** em todos os cérebros. Exemplos: `Malfunction`, o pedido de luta (`FightReqNull`, 65–74), o aviso (`Warn`) e, nos PMCs, a extração vanilla (`Exfiltration`, 79).
- **A API para outros mods** (`SAINExternal`) tem 9 funções. O QuestingBots usa 3 (extrair, escolher saída, ignorar audição). O ORBIT lê por reflexão `BotManagerComponent` e a personalidade. O LootingBots não chama o SAIN.
  - **Defeito:** o teste "está em combate" da função `CanBotQuest` tem a comparação de tempo invertida. Qualquer bot com inimigo alvo conta como "sob fogo recente". Nenhum mod do repositório usa essa função.
  - **Defeito:** o modelo de interop que o próprio SAIN distribui (`SAINInterop`) procura uma classe com nome antigo, que não existe. O QuestingBots usa o nome certo.
- **O mod de servidor** só entrega uma tabela "apelido → personalidade" por uma rota HTTP.

## 2. Ponto de entrada — `SAINPlugin`

- Atributos logo acima da classe (`SAIN/SAINPlugin.cs:21`):
  - `[BepInPlugin(SAINGUID, SAINName, SAINVersion)]`;
  - `[BepInDependency(BigBrainGUID, BigBrainVersion)]` (exige BigBrain 1.4.0);
  - `[BepInProcess(EscapeFromTarkov)]`;
  - `[BepInIncompatibility("com.dvize.BushNoESP")]` e `[BepInIncompatibility("com.dvize.NoGrenadeESP")]`.
  
  A dependência do SPT está comentada (`:17`). O Waypoints **não** é declarado.
- `Awake` (`SAIN/SAINPlugin.cs:56-64`), em ordem:
  1. cria o `_patchManager` com `new(this, true)` (descoberta automática);
  2. `PresetHandler.Init()` (§6);
  3. `BindConfigs()`;
  4. `_patchManager.EnablePatches()`;
  5. `BigBrainHandler.Init()` (§3).
  
  O preset é carregado **antes** do registro das camadas porque as prioridades vêm dele.
- **Descoberta automática de patches:** o `PatchManager` do SPT (cliente, `spt-reflection.dll`) liga **todo** tipo `ModulePatch` não abstrato do assembly. Só pula os marcados com `IgnoreAutoPatch`, e os de depuração em build de release. A lógica é a mesma do servidor (`references/spt-source/Libraries/SPTarkov.Reflection/Patching/PatchManager.cs:69-98`; il-index confirma as mesmas chamadas em `PatchManager::GetPatches` do DLL cliente). O SAIN não marca nenhum patch, então **todos os patches do assembly ficam ativos sempre**. Desligar um patch exige mudar o código.
- `BindConfigs` (`SAIN/SAINPlugin.cs:66-76`): as duas únicas configurações BepInEx, do editor. `OpenEditorButton = Config.Bind(category, "Open Editor", false, "Opens the Editor on press");` e `OpenEditorConfigEntry = Config.Bind(` com atalho F6. Toda a configuração de comportamento fica nos presets (§6).
- `OpenEditorButton` e `OpenEditorConfigEntry` (`:78`, `:80`): propriedades das duas entradas.
- `_patchManager` (`:23`): campo do gerente de patches.
- `ForceSoloDecision`, `ForceSquadDecision`, `ForceSelfDecision` (`:50-54`): decisões forçadas pelo editor (`Preset/Editor/GUITabs.cs:122-142`). Lidas em `Classes/Bot/Decision/BotDecisionManager.cs:186-196` (S09).
- Laço do plugin, todo frame:
  - `Update` (`:87-92`) chama `ModDetection.ManualUpdate`, `SAINEditor.ManualUpdate` e `DebugGizmos.ManualUpdate`;
  - `Start` (`:94-97`) inicia o editor;
  - `LateUpdate` (`:99-102`) e `OnGUI` (`:104-107`) chamam só o editor (S15).
- Atalhos estáticos `DebugSettings`, `DebugMode`, `ProfilingMode`, `DrawDebugGizmos`, `EditorDefaults` e `LoadedPreset` (`:25-48`, `:82-85`) leem o preset carregado.
- `SAIN/GlobalSuppressions.cs` só silencia três avisos de análise de código. Sem efeito em jogo.

### 2.1 Versões e identificadores — `AssemblyInfoClass`

`SAIN/Plugin/AssemblyInfoClass.cs:10-42`, tudo constante:
- metadados do assembly: `Title`, `Description`, `Configuration`, `Company`, `Product`, `Copyright`, `Trademark` e `Culture`;
- versões: `TarkovVersion` = 40087, `SAINVersion` = "4.4.3", `SAINPresetVersion` = "4.4.0" e `SPTVersion` = "4.0.0";
- `EscapeFromTarkov` = "EscapeFromTarkov.exe";
- `SAINGUID` = "me.sol.sain" e `SAINName`;
- GUIDs dos outros mods: `RealismModKey`, `SPTGUID`, `QuestingBotsGUID`, `FikaGUID`, `FikaHeadlessGUID`, `LootingBotsGUID`, `BigBrainGUID` e `BigBrainVersion` = "1.4.0".

### 2.2 Contratos internos — `ESAINTickState`, `IBotClass`, `IBotDecisionClass`

- `ESAINTickState` (`SAIN/Interfaces.cs:7-14`): quando uma peça do bot atualiza. As opções são `NeverUpdate`, `AlwaysUpdate`, `OnlyBotActive`, `OnlyNoSleep` e `OnlyBotInCombat`.
- `IBotClass` (`:19-32`): contrato de toda peça de um bot. Tem `Init`, `ManualUpdate`, `ShallTick`, `TickRequirement`, `TickInterval` e `LastTickTime`, e herda de `IDisposable`. O agendamento por peça é analisado no S02.
- `IBotDecisionClass` (`:34-37`): `GetDecision(Enemy, out string reason)` (S09).
- São 33 usos fora do arquivo.

## 3. Registro das camadas — `BigBrainHandler`

- `Init` (`SAIN/Plugin/BigBrainHandler.cs:63-66`) só chama `BrainAssignment.Init`.
- `INCLUDE_RAIDER_BRAIN_FOR_PMCS` = `true` (`:17`): também põe camadas no cérebro `PMC` para os papéis `pmcBEAR`/`pmcUSEC`. No SPT 4.0 padrão os PMCs usam os cérebros `PmcBear`/`PmcUsec` (`references/spt-source/Libraries/SPTarkov.Server.Assets/SPT_Data/configs/pmc.json`, `pmcType`). O caso só acontece se outro mod do servidor mudar isso.
- `_commonVanillaLayersToRemove` (`:19-32`): 11 nomes de camada vanilla removidos de todos os grupos. São eles: `Help`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Hit`, `Simple Target`, `Pmc`, `AssaultHaveEnemy`, `Assault Building`, `Enemy Building`, `PushAndSup` e `Pursuit`.
- `SAINLayers` (`:42-61`): na primeira chamada, varre os tipos do assembly e guarda os que herdam de `SAINLayer` em `_SAINLayers`.
- `SAINLayerNames` e `FindAllSAINLayers` (`:37-40`, `:68-90`): leem o campo estático `Name` de cada camada e guardam em `_SAINLayerNames`. Os nomes têm o formato `SAIN : <nome>` (`Layers/SAINLayer.cs:14-17`).
- `BigBrainInitialized` (`:92`): declarado e nunca usado.

### 3.1 Quem recebe o quê — `BrainAssignment`

- `Init` (`:96-111`):
  1. adiciona camadas por grupo (`AddCustomLayersToPMCs`, `AddCustomLayersToScavs`, `AddCustomLayersToRaiders` para `pmcBot`, `AddCustomLayersToRogues`, `AddCustomLayersToBloodHounds`, `AddCustomLayersToBosses`, `AddCustomLayersToFollowers`, `AddCustomLayersToGoons` e `AddCustomLayersToOthers`);
  2. remove as camadas vanilla com `ToggleVanillaLayersForPMCs(false)`, `ToggleVanillaLayersForOthers(false)` e `ToggleVanillaLayersForAllBots()`.
- `ToggleVanillaLayersForAllBots` (`:113-122`) aplica, por grupo, as opções "usar vanilla" do preset (`VanillaBotSettings`, `:506-509`; todas `false` por padrão, `Preset/GlobalSettings/Categories/General/VanillaBotSettings.cs:11-37`). Os Raiders (`pmcBot`) ficam fixos em SAIN (`:117`, com a opção comentada).
- Uma função por grupo, cada uma com a sua lista de nomes a remover:
  - `ToggleVanillaLayersForPMCs` (`:124-146`), `ToggleVanillaLayersForScavs` (`:148-164`) e `ToggleVanillaLayersForRaiders` (`:166-183`);
  - `ToggleVanillaLayersForOthers` (`:185-192`), `ToggleVanillaLayersForRogues` (`:194-211`) e `ToggleVanillaLayersForBloodHounds` (`:213-230`);
  - `ToggleVanillaLayersForBosses` (`:232-252`), `ToggleVanillaLayersForFollowers` (`:254-275`) e `ToggleVanillaLayersForGoons` (`:277-292`).
  
  Listas por grupo:
  - PMCs, Raiders, Others, Rogues e BloodHounds: `Request`, `KnightFight`, `PmcBear`, `PmcUsec` + as 11 comuns;
  - Scavs: `PmcBear`, `PmcUsec` + comuns;
  - Bosses e seguidores: 11 nomes de luta de boss + comuns;
  - Goons: `KnightFight`, `BirdEyeFight`, `Kill logic` + comuns.
- `ToggleVanillaLayersForBrains` e `ToggleVanillaLayersForBrainsAndRoles` (`:294-302`): entradas públicas genéricas. Nada no repositório as chama.
- `ToggleVanillaLayers` (duas sobrecargas, `:334-369`):
  - com "usar vanilla": remove as camadas do SAIN e restaura as vanilla;
  - sem: chama `CheckExtractEnabled`, restaura as do SAIN e remove as vanilla.
- `AddCustomLayersToBrains` e `AddCustomLayersToBrainsAndRoles` (`:304-332`): versões públicas genéricas do registro. Também não têm uso no repositório.
- Registro por grupo:
  - `AddCustomLayersToPMCs` (`:371-386`), `AddCustomLayersToScavs` (`:388-401`), `AddCustomLayersToRaiders` (`:403-413`), `AddCustomLayersToOthers` (`:415-426`), `AddCustomLayersToRogues` (`:428-439`) e `AddCustomLayersToBloodHounds` (`:441-452`): as cinco camadas com as prioridades do preset (`LayerSettings.cs:10-20`: grupo 22, extração 24, solo 20; "exige reinício");
  - `AddCustomLayersToBosses` (`:454-464`) e `AddCustomLayersToFollowers` (`:466-476`): sem extração, combate em 70/69, fixo no código;
  - `AddCustomLayersToGoons` (`:478-486`): combate em 64/62.
- `CheckExtractEnabled` (`:488-494`): só remove a extração vanilla (`Exfiltration`) se `SAIN_EXTRACT_TOGGLE` estiver ligado. O padrão é `false` (`ExtractSettings.cs:9`). **Por padrão o PMC sai do mapa pela camada vanilla (79), não pela do SAIN.**
- `GetBrainList` (`:496-504`): converte a lista de `EBrain` em nomes (`ToString`). Os grupos estão em `Preset/GlobalSettings/Categories/BigBrain/EBrain.cs:128-174`.

#### Texto das chamadas BigBrain (`BrainAssignment`)

| Linha | Chamada |
|---|---|
| `:308` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99);` |
| `:309` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80);` |
| `:310` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, settings.SAINCombatSquadLayerPriority);` |
| `:311` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, settings.SAINCombatSoloLayerPriority);` |
| `:315` | `BrainManager.AddCustomLayer(typeof(ExtractLayer), brainList, settings.SAINExtractLayerPriority);` |
| `:323` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99, roles);` |
| `:324` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80, roles);` |
| `:325` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, settings.SAINCombatSquadLayerPriority, roles);` |
| `:326` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, settings.SAINCombatSoloLayerPriority, roles);` |
| `:330` | `BrainManager.AddCustomLayer(typeof(ExtractLayer), brainList, settings.SAINExtractLayerPriority, roles);` |
| `:338` | `BrainManager.RemoveLayers(SAINLayerNames, brainNames);` |
| `:339` | `BrainManager.RestoreLayers(layerNames, brainNames);` |
| `:345` | `BrainManager.RestoreLayers(SAINLayerNames, brainNames);` |
| `:346` | `BrainManager.RemoveLayers(layerNames, brainNames);` |
| `:359` | `BrainManager.RemoveLayers(SAINLayerNames, brainNames, roles);` |
| `:360` | `BrainManager.RestoreLayers(layerNames, brainNames, roles);` |
| `:366` | `BrainManager.RestoreLayers(SAINLayerNames, brainNames, roles);` |
| `:367` | `BrainManager.RemoveLayers(layerNames, brainNames, roles);` |
| `:376` | `BrainManager.AddCustomLayer(typeof(DebugLayer), pmcBrain, 99);` |
| `:377` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), pmcBrain, 80);` |
| `:378` | `BrainManager.AddCustomLayer(typeof(ExtractLayer), pmcBrain, settings.SAINExtractLayerPriority);` |
| `:379` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), pmcBrain, settings.SAINCombatSquadLayerPriority);` |
| `:380` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), pmcBrain, settings.SAINCombatSoloLayerPriority);` |
| `:394` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99);` |
| `:395` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80);` |
| `:396` | `BrainManager.AddCustomLayer(typeof(ExtractLayer), brainList, settings.SAINExtractLayerPriority);` |
| `:397` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, settings.SAINCombatSquadLayerPriority);` |
| `:398` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, settings.SAINCombatSoloLayerPriority);` |
| `:408` | `BrainManager.AddCustomLayer(typeof(DebugLayer), raiderBrain, 99, roles);` |
| `:409` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), raiderBrain, 80, roles);` |
| `:410` | `BrainManager.AddCustomLayer(typeof(ExtractLayer), raiderBrain, settings.SAINExtractLayerPriority, roles);` |
| `:411` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), raiderBrain, settings.SAINCombatSquadLayerPriority, roles);` |
| `:412` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), raiderBrain, settings.SAINCombatSoloLayerPriority, roles);` |
| `:421` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99);` |
| `:422` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80);` |
| `:423` | `BrainManager.AddCustomLayer(typeof(ExtractLayer), brainList, settings.SAINExtractLayerPriority);` |
| `:424` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, settings.SAINCombatSquadLayerPriority);` |
| `:425` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, settings.SAINCombatSoloLayerPriority);` |
| `:434` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99);` |
| `:435` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80);` |
| `:436` | `BrainManager.AddCustomLayer(typeof(ExtractLayer), brainList, settings.SAINExtractLayerPriority);` |
| `:437` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, settings.SAINCombatSquadLayerPriority);` |
| `:438` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, settings.SAINCombatSoloLayerPriority);` |
| `:447` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99);` |
| `:448` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80);` |
| `:449` | `BrainManager.AddCustomLayer(typeof(ExtractLayer), brainList, settings.SAINExtractLayerPriority);` |
| `:450` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, settings.SAINCombatSquadLayerPriority);` |
| `:451` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, settings.SAINCombatSoloLayerPriority);` |
| `:460` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99);` |
| `:461` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80);` |
| `:462` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, 70);` |
| `:463` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, 69);` |
| `:472` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99);` |
| `:473` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80);` |
| `:474` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, 70);` |
| `:475` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, 69);` |
| `:482` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99);` |
| `:483` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80);` |
| `:484` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, 64);` |
| `:485` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, 62);` |

### 3.2 O resultado por cérebro (tabela [S01a](S01a-tabela-camadas-sain.md))

O BigBrain compara o **nome** da camada (`Name()`) logo depois de criar o cérebro (`references/spt-bigbrain/Internal/BrainHelpers.cs:62-87`). Ele também compara o **nome curto** do cérebro (`ShortName()`, `Internal/ExcludeLayerHelpers.cs:20-33`). O script cruza as listas acima com a tabela [`00a`](../EFT-NUCLEO/00a-tabela-cerebros-camadas.md) do EFT núcleo.

1. **16 cérebros sem SAIN.** São eles: `BoarSniper`, `BossZryachiy`, `Fl_Zraychiy`, `FlKlnAslt`, `KolonSec`, `HelperAgro`, `Marksman`, `PeaceZryachiy`, `RavangeZryachiy`, `Prst event`, `Oni`, `SctPredvst`, `PrizrakSt`, `SectantWarrior`, `BTR` e os infectados.
   - Uma parte é de propósito: a `StrictExclusionList` (`Classes/BotManager/BotSpawnController.cs:34-48`) exclui Zryachiy, BTR, Marksman e infectados.
   - O resto é **nome errado**. O SAIN usa `BossBoarSniper`, `FollowerKolontayAssault`, `FollowerKolontaySecurity` e `TagillaHelperAgro`, mas o jogo usa `BoarSniper`, `FlKlnAslt`, `KolonSec` e `HelperAgro` (`GClass313`, `GClass344`, `GClass345`, `GClass364`). `FlKlnAslt` e `KolonSec` até existem no `EBrain` do SAIN (`EBrain.cs:54-55`), mas não entram em nenhum grupo. As seitas menores não estão em nenhuma lista. `FollowerBoar`, `FollowerBoarClose1` e `FollowerBoarClose2` também não batem, mas aí o jogo usa `FlBoarCl`/`FlBoarSt` (`EFT: GClass331.cs:57`, `:62`), que estão na lista: esses bots são cobertos.
   - ⚠️ HIPÓTESE (conferir no S02): esses bots **não** estão excluídos pelo `SAINEnableClass` (§4). Então o SAIN pode criar o componente deles e pagar percepção e atualização para um bot que nunca usa camada do SAIN.
2. **Nomes da lista que não existem.** A lista é genérica. Num cérebro de Scav (`Assault`), por exemplo, 7 dos 13 nomes não existem.
   - `Request` não bate com nada em nenhum cérebro: a camada de pedido se chama `FightReqNull` sem pedido e `FiReq:<tipo>` com pedido (`EFT: GClass84.cs:47-54`). Os nomes `FightReqNull`/`PeacecReqNull` estão **comentados** na lista (`:131-132`).
   - Resultado: **a camada vanilla de pedido de luta fica** em todos os cérebros, com prioridade de 65 a 74.
3. **O que sobra acima do combate do SAIN.** Em todo cérebro com SAIN ficam camadas vanilla de prioridade maior que a `Combat Layer`:
   - `AvoidDanger` (80): empata com `SAIN : Avoid Threat` (80). No empate, a camada de mod vence (BIGBRAIN 02 §3.3);
   - `Malfunction` (78);
   - `FightReqNull` (65–74);
   - `Warn` (73–75), em vários bosses e seguidores;
   - nos PMCs, `Exfiltration` (79);
   - nos bosses, várias camadas de luta próprias que o SAIN não remove. Exemplos: Partisan com 6 camadas entre 70 e 110; `SectantPriest` com `GrenSuicide` (150); `Gifter` (70).
   
   Quando uma delas está ativa, o SAIN não roda. O efeito de cada uma (quando ativa, quanto tempo segura o bot) é do S03, com as condições do EFT núcleo (N07a, N07b, N08).
4. **Sobreposição de regras entre mods (BIGBRAIN 01 C8).** O SAIN sozinho não causa perda de regra. Entre os grupos, ou os cérebros são disjuntos (todos os papéis), ou o cérebro é o mesmo (`PMC`) com papéis disjuntos (`pmcBot`, `assaultGroup`, `pmcBEAR`/`pmcUSEC`). Nos dois casos o divisor do BigBrain funciona. O risco fica para o encontro com o QuestingBots (análise de interop).

## 4. Quem usa SAIN — `SAINEnableClass`

- `IsSAINDisabledForBot` (duas sobrecargas, `SAIN/Plugin/SAINEnableClass.cs:23-68` para `BotOwner` e `:73-112` para `IPlayer`):
  - devolve `true` (vanilla) para nulo, não IA ou perfil sem configurações;
  - senão consulta os conjuntos `ExcludedBots`/`EnabledBots` (por `ProfileId`);
  - na primeira consulta decide por `IsBotExcluded`, guarda o resultado e assina `OnIPlayerDeadOrUnspawn += ClearBot`.
- `IsBotExcluded(BotOwner)` (`:142-163`), em ordem:
  1. `StrictExclusionList` → excluído;
  2. `IsAlwaysEnabled` (`:174-177`: PMC pelo `IsPmcBot` do EFT, `BotSettingsRepoClass.cs:532-539`, ou já registrado no gerente) → SAIN;
  3. senão, `ShallExludeByWildSpawnType` (`:165-172`) aplica as opções "usar vanilla" por grupo: `ExcludeOthers` (seitas, Rogues, BloodHounds, `:199-223`), `ExcludeScav` (`:194-197`, nunca para Scav de jogador), `ExcludeBoss` (`:179-182`), `ExcludeFollower` (`:189-192`) e `ExcludeGoons` (`:184-187`).
  
  Com o preset padrão, **todo bot fora da lista estrita usa SAIN**.
- `IsBotExcluded(string profileId)` (`:134-137`): só "não está em `EnabledBots`".
- `IsPlayerScav` (`:225-234`): apelido com " (" (forma antiga) ou papel `assault` com `MainProfileNickname` preenchido.
- `IsBotInCombat` (`:241-245`): bot do SAIN com camada SAIN ativa (`SAINLayersActive`).
- `GetSAIN` (`:247-262`): busca o `BotComponent` no dicionário do gerente (S02).
- `Clear` (`:114-118`): limpa os dois conjuntos no `GameWorld.OnDispose`, assinado uma vez no construtor estático (`:12-15`).
- `ClearBot` (`:120-129`): tira o bot dos conjuntos e cancela a assinatura quando ele morre ou some.
- **Memória:** as assinaturas apontam para um método estático. Elas não prendem objetos do SAIN, e as cancela no `ClearBot`. ⚠️ Uma consulta feita **depois** da morte (o `ClearBot` já tirou o id) assina de novo o evento de um jogador morto e põe o id de volta no conjunto, até o fim da raid. Isso não acumula entre raids, porque o `Clear` limpa tudo no `OnDispose`.

## 5. Detecção de mods — `ModDetection` e `FikaInterop`

- `ModDetection` (construtor estático, `SAIN/Plugin/ModDetection.cs:13-16`) marca o tempo de checagem como "agora + 5 s". Até lá todas as flags ficam `false`.
- `ManualUpdate` (`:18-25`), chamado todo frame pelo plugin, roda `CheckPlugins` uma vez depois desse prazo. Controle por `ModsCheckTimer` e `ModsChecked` (`:148-149`).
- `CheckPlugins` (`:82-114`) consulta o `Chainloader` do BepInEx e liga `ProjectFikaLoaded` (e inicializa o `FikaInterop`), `ProjectFikaHeadlessLoaded`, `QuestingBotsLoaded`, `LootingBotsLoaded` e `RealismLoaded` (`:27-31`). Uso real:
  - `ProjectFikaHeadlessLoaded`: ninguém lê;
  - `QuestingBotsLoaded`: lido na extração (`Layers/Extract/ExtractLayer.cs:84`) e na camada de paz, que não é registrada (§10.2);
  - `LootingBotsLoaded`: não é lido; o SAIN usa um teste próprio (`Layers/Extract/LootingBotsInterop.cs:27-36`);
  - `RealismLoaded`: lido no recuo (`Classes/Bot/WeaponFunction/Recoil.cs:172`) e no cálculo de poder (`PowerCalcSettings.cs:328`).
- `UpdateArmorClassCoef` (`:116-127`): coeficiente de classe de blindagem 3,5 com Realism ou 6 sem ele, via `EFTCoreSettings` (`Helpers/HelpersGClass.cs:116-124`, S13).
- `ModDetectionGUI` e `IsDetected` (`:129-146`): quadro do editor.
- `FikaInterop` (`:33-80`):
  - `InitializeInterop` acha o assembly `Fika.Core` e as propriedades `IsServer`/`IsClient` de `FikaBackendUtils` (`FikaAssembly`, `FikaBackendUtils`, `IsServerProperty`, `IsClientProperty`, `:35-38`);
  - `IsServer`/`IsClient` leem por `PropertyInfo.GetValue`, que aloca uma caixa de `bool` por chamada.
  
  Uso no FIKA: no **cliente** o SAIN não cria o componente do mundo (`Patches/GameWorld/AddGameWorldPatch.cs:29`) e não roda o tick do mundo (`Patches/GameWorld/WorldTickPatch.cs:21`). **A IA do SAIN roda só no host.** O teste do tick passa pela reflexão **todo frame** (S02; o fork troca por delegado, §10).

## 6. Presets — `PresetHandler`, `SAINDifficultyClass` e `SAINDifficulty`

### 6.1 `PresetHandler`

- Constantes: `DefaultPreset` = "3. Default", `DefaultPresetDescription` e `Settings` = "ConfigSettings" (nome do arquivo de opções do editor), em `SAIN/Plugin/PresetHandler.cs:11-14`.
- Estado:
  - `LoadedPreset`: o preset em uso, lido por todo o mod;
  - `EditorDefaults`: as opções do editor, inclusive qual preset está escolhido;
  - `CustomPresetOptions`: os presets personalizados encontrados;
  - os eventos `OnPresetUpdated` e `OnEditorSettingsChanged` (`:16-23`).
- `Init` (`:30-40`):
  1. `ImportEditorDefaults` (`:139-149`) lê `ConfigSettings` ou cria o padrão;
  2. `LoadCustomPresetOptions` (`:25-28`) lista os presets personalizados;
  3. se há um preset personalizado escolhido, `CheckIfPresetLoaded` (`:159-176`) o procura pelo nome. ⚠️ A busca aceita **`Contains`**, então um nome contido em outro pode escolher o preset errado;
  4. `InitPresetFromDefinition`.
- `InitPresetFromDefinition` (`:93-123`):
  - sem definição ou definição não personalizada → `loadDefault` (`:84-91`): preset padrão escolhido no editor, ou o `hard` se não houver;
  - personalizada → `new SAINPresetClass(def)` e `UpdateDefaults(defaultPreset)` com o preset padrão em que ela se baseia (S14). Um erro aqui toca um som de erro e cai no padrão.
  
  Depois chama `UpdateExistingBots` (`:151-157`: evento + `Update` das configurações globais, personalidades e por bot) e `ExportEditorDefaults` (`:125-137`).
- `LoadPresetDefinition` (`:42-62`) e `SavePresetDefinition` (`:64-82`, cria "Copy(n)" se o nome existe): ambos usados pelo editor.
- **Para a passividade da config personalizada (protocolo de teste §12):**
  - um preset personalizado é um arquivo JSON completo, mesclado com o preset padrão em que se baseia (`BaseSAINDifficulty`);
  - os padrões "de fábrica" **não estão em JSON**: são montados em código pelo `SAINDifficultyClass` (§6.2) a cada carga.
  
  O mapa dos valores fica para o S14.

### 6.2 `SAINDifficultyClass` e `SAINDifficulty`

- `SAINDifficulty` (`SAIN/Plugin/SAINDifficulty.cs:3-13`): `none`, `easy`, `lesshard`, `hard`, `harderpmcs`, `veryhard`, `deathwish` e `custom`.
- Nomes dos presets padrão (`SAIN/Plugin/SAINDifficultyClass.cs:11-17`):
  - `PresetNameEasy` "Baby Bots";
  - `PresetNameNormal` "Less Difficult";
  - `PresetNameHard` "Default";
  - `PresetNameHarderPMCs`;
  - `PresetNameVeryHard` "I Like Pain";
  - `PresetNameImpossible` "Death Wish".
  
  `DefaultPresetDescription` traz a descrição, e `DefaultPresetDefinitions` (`:19`) é preenchido no construtor estático (`:21-72`).
- `GetDefaultPreset` (`:74-107`) monta um preset **novo** a cada chamada.
- `CreateBasePreset` (`:295-621`): a base de todos. São coeficientes globais (dispersão 0,75, velocidade de acerto 0,8) e, por papel e por dificuldade do bot, inclinação, velocidade lateral, ângulo e distância de visão, mira no tronco, reação rápida a curta distância e chance de mirar na cabeça. Exemplos lidos no código:
  - Scav no `hard`: visão de 150 m e 140°, sem inclinação e sem reação rápida (`:393-439`);
  - PMC no `hard`: 250 m e 170° (`:363-391`);
  - Goons: agressividade ×2 e mira na cabeça (`:556-594`);
  - Zryachiy, BTR, espíritos, seitas menores e infectados ficam sem ajuste (`:596-614`).
- `CreateEasyPreset` (`:109-199`) e `CreateNormalPreset` (`:201-293`): a base com recuo maior, mais dispersão, ouvido e visão menores e `DifficultyModifier` ×0,5 ou ×0,85.
- `CreateHarderPMCsPreset` (`:623-628`) e `ApplyHarderPMCs` (`:630-691`): PMCs com proficiência 0,75 e agressividade ×1,2, mira mais rápida e reação rápida até 50 m no `hard`.
- `CreateVeryHardPreset` (`:693-777`) e `CreateImpossiblePreset` (`:779-868`): menos recuo e dispersão, mais visão e cadência. No impossível o "não olhar" fica desligado (`:793`).
- Custo: só na carga e na troca de preset. No caso personalizado são **dois** presets completos montados na inicialização (`PresetHandler.cs:105`, `:107`).

### 6.3 Alterações não salvas — `ConfigEditingTracker`

Só o editor usa (`SAIN/Plugin/ConfigEditingTracker.cs:8-96`):
- `EditedConfigValues` guarda os valores alterados; `Add`, `AddConfigValue`, `Remove`, `WasEdited` e `Clear` mexem nele;
- `Update` zera `SettingChangedThisFrame` a cada frame;
- `GetUnsavedValuesString`, `AddToStringBuilder` e `ClearAndCreateStringBuilder` montam o texto com `_stringBuilder` e `_unsavedValues`, comparando o tipo com `_float` e `_bool`;
- `UnsavedChanges` (`:90-93`, fora do inventário por ter o corpo em várias linhas) diz se há algo pendente.

`AddToStringBuilder` chama `value.GetType()` sem testar nulo (o fork corrige, §10). Sem custo em raid.

## 7. API para outros mods — `SAINExternal`, `SAINInterop` e `ExtractionInfo`

### 7.1 `SAINExternal` (o lado do SAIN)

Métodos estáticos chamados por reflexão (`SAIN/Interop/SAINExternal.cs:14-277`). `GetBotComponent` (`:38-45`) acha o componente pelo gerente ou, se falhar, por `GetComponent`.

| Método | O que faz | Linhas |
|---|---|---|
| `IgnoreHearing` | Liga ou desliga "ignorar audição" por um tempo (S05) | `:16-26` |
| `GetPersonality` | Nome da personalidade (S14) | `:28-36` |
| `ExtractBot` | `Info.ForceExtract = true` | `:47-58` |
| `GetExtractedBots` | Copia os ids dos bots que saíram | `:60-80` |
| `GetExtractionInfos` | Copia os registros de saída (`ExtractionInfo`) | `:82-102` |
| `TrySetExfilForBot` | Escolhe uma saída para o bot (S12) | `:104-125` |
| `TimeSinceSenseEnemy` | Tempo desde a última informação do inimigo alvo | `:132-147` |
| `IsPathTowardEnemy` | Compara um caminho com o caminho até o inimigo alvo | `:149-170` |
| `CanBotQuest` | "Pode seguir a missão?": não em combate e não procurando | `:172-198` |

- Auxiliares:
  - `IsQuestTowardTarget` (`:200-213`): produto escalar entre a direção da missão e a do inimigo. Nada o chama;
  - `IsBotSearching` (`:215-225`);
  - `IsBotInCombat` (`:227-266`), com as constantes `TimeSinceSeenThreshold` 10 s, `TimeSinceHeardThreshold` 5 s e `TimeSinceUnderFireThreshold` 10 s;
  - `DebugExternal` (`:127-130`).
- `ECombatReason` (`:268-276`) dá o motivo: `None`, `EnemyVisible`, `EnemyHeardRecently`, `EnemySeenRecently`, `UnderFireNow` e `UnderFireRecently`.
- ⚠️ **Defeito em `IsBotInCombat`:** `memory.UnderFireTime + TimeSinceUnderFireThreshold < Time.time` (`:260`) é verdadeiro quando o último tiro recebido foi há **mais** de 10 s. `UnderFireTime` começa em 0 e só muda em `SetUnderFire` (`EFT: BotMemoryClass.cs:414-420`, `:937`). Resultado: todo bot com inimigo alvo "está em combate". `CanBotQuest` responde "não" sempre que há inimigo alvo, mesmo antigo. Nenhum mod do repositório chama `CanBotQuest`, então o efeito hoje é nulo. O fork não corrigiu.

### 7.2 `SAINInterop` (o modelo para outros mods)

Classe `internal static` (`SAIN/Interop/SAINInterop.cs:16-288`) que o SAIN distribui para ser copiada por outros mods.
- Estado: `_SAINLoadedChecked`, `_SAINInteropInited`, `_IsSAINLoaded`, `_SAINExternalType` e um `MethodInfo` por função: `_ExtractBotMethod`, `_SetExfilForBotMethod`, `_IsPathTowardEnemyMethod`, `_TimeSinceSenseEnemyMethod`, `_CanBotQuestMethod`, `_GetExtractedBotsMethod`, `_GetExtractionInfosMethod`, `_IgnoreHearingMethod` e `_GetPersonalityMethod` (`:18-32`).
- `IsSAINLoaded` (`:37-47`) consulta o `Chainloader` uma vez.
- `Init` (`:52-84`) resolve os métodos uma vez:
  - `AccessTools.Method(_SAINExternalType, "ExtractBot")`, `AccessTools.Method(_SAINExternalType, "TrySetExfilForBot")` e `AccessTools.Method(_SAINExternalType, "IsPathTowardEnemy")`;
  - `AccessTools.Method(_SAINExternalType, "TimeSinceSenseEnemy")`, `AccessTools.Method(_SAINExternalType, "CanBotQuest")` e `AccessTools.Method(_SAINExternalType, "GetExtractedBots")`;
  - `AccessTools.Method(_SAINExternalType, "GetExtractionInfos")`, `AccessTools.Method(_SAINExternalType, "IgnoreHearing")` e `AccessTools.Method(_SAINExternalType, "GetPersonality")`.
- ⚠️ **Defeito:** o tipo procurado é `"SAIN.Plugin.External, SAIN"` (`:64`), que não existe. O tipo real é `SAIN.Interop.SAINExternal`. Quem copiar esse modelo sem corrigir recebe `false` em tudo. O QuestingBots copiou e corrigiu (`mods/SPTQuestingBots/original/Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:62`). Dentro do SAIN a classe não é usada.
- Embrulhos que chamam por `MethodInfo.Invoke`, com um `object[]` alocado por chamada:
  - `IgnoreHearing` (`:93-111`), `GetPersonality` (`:118-138`) e `GetExtractedBots` (duas sobrecargas: ids `:145-164`, registros `:171-190`);
  - `TryExtractBot` (`:195-208`), `TrySetExfilForBot` (`:213-226`) e `IsPathTowardEnemy` (`:236-249`);
  - `CanBotQuest` (`:259-272`) e `TimeSinceSenseEnemy` (`:274-287`).

### 7.3 `ExtractionInfo`

Registro de saída (`SAIN/Interop/SAINInterop.cs:290-306`), feito pelo construtor `ExtractionInfo`. Tem `BotNickname`, `ProfileID`, `Reason`, `ExtractionPoint` e `TimeExtracted`.

### 7.4 Quem usa a API de verdade

| Mod | O que usa | Onde |
|---|---|---|
| QuestingBots | `Init`, `TryExtractBot`, `TrySetExfilForBot`, `IgnoreHearing` | `Client/BotLogic/ExternalMods/ModInfo/SAINModInfo.cs:27`, `Functions/Extract/SAINExtractFunction.cs:24-25`, `Functions/Hearing/SAINHearingFunction.cs:22` |
| ORBIT | Reflexão **fora da API**: `SAIN.Components.BotManagerComponent` (`Instance`, `Bots`), `BotComponent.Player.ProfileId`, `BotComponent.Info.Personality` e o tipo `SAIN.Models.Preset.Personalities.EPersonality`. Sem SAIN, todo PMC vira "Average" | `mods/ORBIT/original/Orbit/Sain/SainPersonality.cs:37-38`, `:143-155` |
| LootingBots | Nada (o SAIN é que chama o LootingBots) | — |

**Para o Cortex:** substituir o SAIN sem quebrar esses mods exige oferecer `SAIN.Interop.SAINExternal` com essas 4 funções (o QuestingBots degrada sem elas). O ORBIT perde a personalidade (vira "Average"), a menos que o Cortex exponha uma personalidade por outro caminho combinado com ele.

## 8. Atributos do gerenciador de configuração — `ConfigurationManagerAttributes`

Cópia do modelo oficial do BepInEx (`SAIN/Properties/ConfigurationManagerAttributes.cs:28-149`), a mesma do Waypoints (W01 §6.3), com uma palavra a mais no comentário. Campos:
- `ShowRangeAsPercent`, `CustomDrawer`, `CustomHotkeyDrawer` e `CustomHotkeyDrawerFunc`;
- `Browsable`, `Category`, `DefaultValue`, `HideDefaultButton`, `HideSettingName` e `Description`;
- `DispName`, `Order`, `ReadOnly`, `IsAdvanced`, `ObjToStr` e `StrToObj`.

**Nada no SAIN usa a classe.** É código morto.

## 9. Mod de servidor — `SAINServermodMetadata`, `PreSptLoad`, `SAINStaticRouter`, `ConfigService`, `NicknamesModel` e `EPersonality`

- `SAINServermodMetadata` (`SAINServerMod/SAINServermodMetadata.cs:7-20`): `ModGuid` "me.sol.sain", `Name`, `Author`, `Contributors`, `Version` 4.4.3, `SptVersion` "~4.0.0", `Incompatibilities`, `ModDependencies`, `Url`, `IsBundleMod` e `License`.
- `PreSptLoad.OnLoad` (`SAINServerMod/OnLoad/PreSptLoad.cs:8-14`): na carga do servidor, logo depois do carregador de mods, chama `ConfigService.LoadAsync`.
- `ConfigService` (`SAINServerMod/Services/ConfigService.cs:10-23`): `ModPath`, `NicknamesModel` e `LoadAsync`, que lê `Data/NicknamePersonalities.json` ou falha.
- `SAINStaticRouter` (`SAINServerMod/Routers/Static/SAINStaticRouter.cs:10-21`): rota `/sain/namepersonalities`, que devolve o JSON. O cliente a chama em `Models/Preset/Personalities/PersonalityDictionary.cs:20` (S14).
- `NicknamesModel` (`SAINServerMod/Models/Preset/Personalities/NicknamesModel.cs:3-19`): `NicknamePersonalities`, que dá uma personalidade fixa a 10 apelidos.
- `EPersonality` do servidor (`SAINServerMod/Models/Preset/Personalities/EPersonality.cs:3-19`): cópia da lista do cliente.
- **O servidor não mexe em geração de bot, dificuldade ou cérebro.** O Cortex não precisa de mod de servidor para substituir o SAIN, salvo se quiser essa tabela de apelidos.

## 10. Diferenças do fork multithread

Quatro arquivos diferem. Além disso, o fork tira o BOM do início dos arquivos (➖ sem efeito).

| Arquivo | Original | Fork | Origem | Veredito |
|---|---|---|---|---|
| `SAIN/Plugin/AssemblyInfoClass.cs:27` | `SAINVersion` "4.4.3" | "4.8.0" | — | ➖ |
| `SAIN/Plugin/ModDetection.cs:56-80` | `IsServer`/`IsClient` por `PropertyInfo.GetValue` (caixa por chamada) | Delegado `Func<bool>` criado uma vez em `InitializeInterop`; `?.` na busca das propriedades | `AUD-01-03` | ✅ Otimização melhor (tira reflexão e alocação do teste por frame do `WorldTickPatch`) |
| `SAIN/Plugin/ConfigEditingTracker.cs:63-65` | `value.GetType()` sem testar nulo | `value?.GetType()` | `AUD-06-02` | 🔧 Correção (só editor) |
| `SAIN/Plugin/PresetHandler.cs:127-130` | `LoadedPreset.Info.IsCustom` sem testar nulo | `?.` e `?? string.Empty` | `AUD-12-01` | 🔧 Correção (defensiva) |

O fork **não** mexe no `BigBrainHandler` (nomes de cérebro errados, `Request`), no `SAINEnableClass` nem no `SAINExternal` (comparação invertida). Esses problemas valem também para a versão instalada.

### 10.1 Patches do bloco

O S01 não tem patch Harmony próprio. Os 9 "alvos" do inventário são as buscas de método do `SAINInterop` (§7.2). Os patches do SAIN entram pelos blocos de cada tema, todos ligados pela descoberta automática (§2).

### 10.2 Camadas que existem e não são registradas

A camada de paz (`Layers/Peace/PeacefulLayer.cs:11`, classe `PeacefulLayer`) e a de atordoamento, classe `FlashBangedLayer` (`Layers/Flashbanged/PeacefulLayer.cs:7`, num arquivo com o mesmo nome), herdam de `SAINLayer`, mas nenhuma chamada `AddCustomLayer` as registra. Fora do `BigBrainHandler`, não há nenhuma no repositório. Elas entram só na lista de nomes (`SAINLayerNames`), onde "restaurar" ou "remover" não tem efeito. Detalhe no S03.

## 11. Respostas às perguntas do S01

1. **Quais camadas o SAIN adiciona e quais vanilla remove em cada cérebro?**
   - Adiciona 4 ou 5 camadas por grupo (§3.1). Remove, por nome, uma lista genérica por grupo.
   - Cérebro a cérebro: [S01a](S01a-tabela-camadas-sain.md). 16 cérebros sem SAIN, nomes que não existem e camadas vanilla que sobram acima do combate (§3.2).
   - O SAIN sozinho não causa a perda de regra do BIGBRAIN C8.
2. **O que a API expõe e quem usa?**
   - 9 funções (§7.1). O QuestingBots usa 4 entradas; o ORBIT lê o gerente e a personalidade por reflexão; o LootingBots não usa (§7.4).
   - A API tem um defeito de lógica (`CanBotQuest`, sem uso) e um modelo com nome de tipo errado.
3. **Quando o SAIN se desliga para um tipo de bot?**
   - Sempre para a lista estrita: Zryachiy, BTR, Marksman e infectados.
   - Por grupo, só com as opções "usar vanilla" do preset (todas desligadas por padrão, §4).
   - Os 16 cérebros sem camada ficam vanilla na prática, mas, salvo na lista estrita, não são excluídos (hipótese de custo, §3.2).

## 12. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| S1-C1 | Registro por nome de cérebro e de camada, com listas genéricas: 16 cérebros sem cobertura, nomes inexistentes, pedido de luta vanilla esquecido. | **Gerar** o registro do Cortex a partir da tabela `00a` (script), por cérebro, com teste que falha se um nome não existir. |
| S1-C2 | Camadas vanilla acima do combate (`Malfunction`, `FightReqNull`, `Warn`, `Exfiltration`, lutas de boss) seguram o bot fora do SAIN. | **Decidir por camada** no desenho do Cortex (S03 traz o efeito): remover, manter abaixo ou integrar. |
| S1-C3 | A API de outros mods de fato usada: `ExtractBot`, `TrySetExfilForBot`, `IgnoreHearing` (QuestingBots) e `BotManagerComponent.Bots`/`Info.Personality` (ORBIT). | **Oferecer** essas entradas no Cortex (ou combinar novas com os autores). Não copiar o `SAINInterop` com nome errado nem a comparação invertida. |
| S1-C4 | Todos os patches sempre ligados (descoberta automática). | **Registrar patches explicitamente**, com opção de desligar por sistema (medição A/B pelo BotMeter). |
| S1-C5 | IA só no host no FIKA; teste de cliente por reflexão todo frame. | **Copiar** a regra "só no host" e a técnica do fork (delegado). |
| S1-C6 | Presets de fábrica montados em código; personalizado mesclado sobre o padrão. | **Mapear no S14** os valores que mudam a agressividade antes de comparar com a config personalizada. |
| S1-C7 | Mod de servidor dispensável (só apelidos → personalidade). | Nada a fazer. |

## Checklist de cobertura (S01)

| Arquivo | Tipos e membros | Seção |
|---|---|---|
| `SAIN/SAINPlugin.cs` | `SAINPlugin` (`_patchManager`, `ForceSoloDecision`, `ForceSquadDecision`, `ForceSelfDecision`, `Awake`, `BindConfigs`, `OpenEditorButton`, `OpenEditorConfigEntry`, `Update`, `Start`, `LateUpdate`, `OnGUI`) | §2 |
| `SAIN/Plugin/AssemblyInfoClass.cs` | `AssemblyInfoClass` (21 constantes) | §2.1 |
| `SAIN/Interfaces.cs` | `ESAINTickState`, `IBotClass`, `IBotDecisionClass` | §2.2 |
| `SAIN/GlobalSuppressions.cs` | (atributos de análise) | §2 |
| `SAIN/Plugin/BigBrainHandler.cs` | `BigBrainHandler` (`INCLUDE_RAIDER_BRAIN_FOR_PMCS`, `_commonVanillaLayersToRemove`, `_SAINLayers`, `_SAINLayerNames`, `Init`, `FindAllSAINLayers`, `BigBrainInitialized`) · `BrainAssignment` (28 métodos, 60 chamadas BigBrain) | §3, §3.1 |
| `SAIN/Plugin/SAINEnableClass.cs` | `SAINEnableClass` (18 membros) | §4 |
| `SAIN/Plugin/ModDetection.cs` | `ModDetection` · `FikaInterop` | §5 |
| `SAIN/Plugin/PresetHandler.cs` | `PresetHandler` (19 membros) | §6.1 |
| `SAIN/Plugin/SAINDifficultyClass.cs`, `SAIN/Plugin/SAINDifficulty.cs` | `SAINDifficultyClass` (17 membros), `SAINDifficulty` | §6.2 |
| `SAIN/Plugin/ConfigEditingTracker.cs` | `ConfigEditingTracker` (15 membros) | §6.3 |
| `SAIN/Interop/SAINExternal.cs` | `SAINExternal` (16 membros), `ECombatReason` | §7.1 |
| `SAIN/Interop/SAINInterop.cs` | `SAINInterop` (25 membros, 9 alvos de reflexão), `ExtractionInfo` (6 membros) | §7.2, §7.3 |
| `SAIN/Properties/ConfigurationManagerAttributes.cs` | `ConfigurationManagerAttributes` (16 membros) | §8 |
| `SAINServerMod/*` (6 arquivos) | `SAINServermodMetadata`, `PreSptLoad`, `SAINStaticRouter`, `ConfigService`, `NicknamesModel`, `EPersonality` | §9 |
