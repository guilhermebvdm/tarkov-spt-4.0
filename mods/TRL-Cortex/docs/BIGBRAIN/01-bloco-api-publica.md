---
title: BigBrain — Bloco 01 — API pública e registro de camadas
mod: DrakiaXYZ-BigBrain 1.4.0
fonte: references/spt-bigbrain
date: 2026-10-27
authors: [Saraiva, Claude]
status: aprovado
executor: Claude
---

# BigBrain — Bloco 01 — API pública e registro de camadas

> Caminhos relativos a `references/spt-bigbrain/`. Versão do fonte = versão instalada no jogo (1.4.0, conferido em `E:\Tarkov Red Line\BepInEx\plugins`).
> Este bloco cobre **o que um mod enxerga** ao usar o BigBrain. **Como** as camadas entram no cérebro da BSG (patches, wrappers, ciclo de update e custo por frame) é o Bloco 02.

## Resumo em linguagem simples

O BigBrain é um "cadastro" de comportamentos extras para os bots. Um mod chega e diz: *"para os bots com cérebro X e papel Y, adicione a minha camada Z com prioridade N"* ou *"remova a camada vanilla W"*. O BigBrain guarda essas regras e as aplica quando cada bot nasce.

Uma **camada** (`CustomLayer`) é quem decide **se** quer o controle do bot (`IsActive`) e **qual ação** fazer (`GetNextAction`). Uma **lógica** (`CustomLogic`) é quem **executa** a ação, frame a frame (`Update`). A camada escolhe e a lógica faz.

Três pontos importam para o Cortex:
1. **O BigBrain não permite criar um cérebro novo.** `CustomBrain` é uma classe vazia com `TODO`. Só dá para **inserir camadas dentro dos cérebros que a BSG já tem** e **remover camadas da BSG**. É exatamente o que o SAIN faz, e o Cortex terá de fazer o mesmo.
2. **Adicionar camadas só vale para bots que ainda vão nascer.** Remover e restaurar camadas valem também para os bots já vivos. Isso é assimétrico.
3. **Algumas consultas da API alocam memória ou usam reflection a cada chamada.** Não servem para o loop por frame do Cortex.

---

## 1. Ponto de entrada do plugin

### 1.1 `BigBrainPlugin`
- **O que faz:** é o plugin BepInEx. No `Awake`, confere a versão do EFT e liga os 6 patches Harmony. — `BigBrainPlugin.cs:17-46`
- **Identidade:** GUID `xyz.drakia.bigbrain`, nome `DrakiaXYZ-BigBrain`, versão `1.4.0`. — `BigBrainPlugin.cs:8`
- **Dependência:** `com.SPT.core` 4.0.0, só no build Release (`#if !DEBUG`). — `BigBrainPlugin.cs:9-11`
- **Logger estático pré-inicializado:** `BigBrainLogger` já nasce com um `ManualLogSource` próprio, *"porque outros mods podem interagir com o BrainManager antes deste plugin carregar"*; no `Awake` é trocado pelo logger do plugin. — `BigBrainPlugin.cs:14-15`, `:20`
- **Ordem de ativação dos patches:** `BotBaseBrainActivatePatch` → `BotBrainCreateLogicNodePatch` → `BotBaseBrainUpdatePatch` → `BotAgentUpdatePatch` → `BotBaseBrainActivateLayerPatch` → `BotStandartBotBrainActivatePatch`. — `BigBrainPlugin.cs:29-37` *(detalhados no Bloco 02)*
- **Falha:** se a versão do EFT não bater, lança `Exception("Invalid EFT Version")` e **nenhum patch é ligado**. Se um patch falhar, loga e relança. — `BigBrainPlugin.cs:22-25`, `:39-43`
- **Quando roda:** uma vez, no carregamento do BepInEx.
- **Custo:** desprezível (uma vez por boot).
- **Veredito para o Cortex:** **copiar o padrão.** Logger utilizável antes do `Awake` e falha explícita de versão são boas práticas.

### 1.2 `TarkovVersion` (checagem de versão)
- **O que faz:** o assembly declara para qual build do EFT foi compilado, `[assembly: TarkovVersion(40087)]`, e compara com o `FilePrivatePart` do executável em execução. — `VersionChecker/TarkovVersion.cs:11`, `:45-49`
- **Se não bater:** loga o erro e, se receber o `Config`, cria uma entrada falsa no F12 com texto vermelho *"Plugin has been disabled!"* (`Config.Bind("", "TarkovVersion", …)` com `CustomDrawer`). — `VersionChecker/TarkovVersion.cs:50-71`, `:76-95`
- **`ConfigurationManagerAttributes`:** cópia local da classe de atributos do ConfigurationManager, usada só para desenhar essa mensagem. — `VersionChecker/TarkovVersion.cs:97-116`
  - Campos usados: `CustomDrawer`, `ReadOnly`, `HideDefaultButton`, `HideSettingName`, `Category` (`:60-66`).
  - Campos declarados e **não usados** (padrão da classe copiada): `ShowRangeAsPercent`, `CustomHotkeyDrawer`/`CustomHotkeyDrawerFunc`, `Browsable`, `DefaultValue`, `Description`, `DispName`, `Order`, `IsAdvanced`, `ObjToStr`, `StrToObj` (`:100-115`).
- **`BuildVersion`:** lê o atributo por reflection (`GetCustomAttributes` + LINQ). — `VersionChecker/TarkovVersion.cs:25-33`
- **Quando roda:** uma vez, no `Awake`.
- **Custo:** desprezível.
- **Consequência para o ecossistema:** se o EFT atualizar e o BigBrain não, o BigBrain se desliga e **todo mod que depende dele (SAIN, LootingBots, QuestingBots, ORBIT, futuro Cortex) perde as camadas**.
- **Veredito para o Cortex:** **copiar** o mecanismo, porque o Cortex também dependerá de nomes ofuscados do EFT (`GClassNNN`, `method_N`).

---

## 2. A API pública: `BrainManager`

`BrainManager` é um **singleton estático criado sob demanda** (`Instance`, com construtor privado). — `Brains/BrainManager.cs:19-31`, `:67`
Todos os métodos públicos são `static`, e nenhum tem trava de thread: devem ser chamados na **main thread**.

### 2.1 Estado interno (o "cadastro")

| Campo | Tipo | Para que serve | Linha |
|---|---|---|---|
| `CustomLayers` | `Dictionary<int, LayerInfo>` | Camadas registradas, por ID | `:51` |
| `CustomLogics` | `Dictionary<Type, int>` | Tipo de lógica → ID numérico | `:52` |
| `CustomLogicList` | `List<Type>` | Lista indexada das lógicas | `:53` |
| `ExcludeLayers` | `List<ExcludeLayerInfo>` | **Regras** de remoção de camadas vanilla | `:54` |
| `ActivatedBots` | `Dictionary<IPlayer, BotOwner>` | Bots vivos com cérebro já ativado | `:55` |
| `ExcludedLayers` | `List<ExcludedLayerInfo>` | Camadas **efetivamente removidas** de cada bot (para poder restaurar) | `:56` |

- Quem preenche `CustomLogics`/`CustomLogicList`: `CustomLayerWrapper.cs:45-49`, quando uma ação é usada pela primeira vez. *(Bloco 02)*
- Quem preenche `ActivatedBots`: `BotStandartBotBrainActivatePatch.cs:25-31`; a remoção ocorre no evento `OnPlayerDeadOrUnspawn`. *(Bloco 02)*
- Quem preenche `ExcludedLayers`: `BrainHelpers.cs:84`; a remoção ocorre em `BrainHelpers.cs:142`. *(Bloco 02)*
- `AllWildSpawnTypes`: lista com **todos** os valores do enum `WildSpawnType`, criada uma vez sob demanda. É o padrão de "todos os papéis". — `:33-47`
- `_strategyField`: `FieldInfo` resolvido **uma vez**, por tipo, no campo do agente que guarda a estratégia (`AICoreStrategyAbstractClass<>`). É usado em `GetActiveLayer`. — `:64`

### 2.2 IDs de camada e de lógica
- `START_LAYER_ID = 9000` e `START_LOGIC_ID = 9000`. — `:16-17`
- O ID de camada é um **contador estático global** (`_currentLayerId++`), sem reaproveitamento. — `:49`, `:150`
- Os IDs a partir de 9000 servem para não colidir com os valores do enum `BotLogicDecision` da BSG. — ~~⚠️ HIPÓTESE~~ **Confirmado em 2026-11-01:** o enum `BotLogicDecision` tem 93 membros sem valor explícito (0 a 92, `references/eft-decompiled/Assembly-CSharp/BotLogicDecision.cs`), bem abaixo de 9000 (`START_LAYER_ID`/`START_LOGIC_ID`, `Brains/BrainManager.cs:16-17`); os IDs viram `(BotLogicDecision)logicId` em `CustomLayerWrapper.cs:52`.

### 2.3 Adicionar camadas — `AddCustomLayer` / `AddCustomLayers`
- **Assinaturas:**
  - `int AddCustomLayer(Type customLayerType, List<string> brainNames, int customLayerPriority, List<WildSpawnType> roles)` — `:138`
  - `int AddCustomLayer(Type, List<string>, int)` → todos os papéis — `:155-158`
  - `void AddCustomLayers(List<Type>, List<string>, int, List<WildSpawnType>)` e a sobrecarga sem `roles` — `:160-168`
- **Validações:** o tipo precisa herdar `CustomLayer` e a lista de cérebros não pode estar vazia; caso contrário, `ArgumentException`. — `:140-148`
- **O que guarda:** um `LayerInfo(tipo, cérebros, prioridade, id, papéis)` em `CustomLayers`. Retorna o ID. — `:150-152`
- **O que NÃO faz:**
  - **não aplica a camada aos bots já vivos.** Ela só entra quando o cérebro de um bot é ativado (`BotBaseBrainActivatePatch.cs:42-44`, Bloco 02). Compare com `RemoveLayer`, que aplica retroativamente (§2.4);
  - **não deduplica:** registrar o mesmo tipo duas vezes cria duas camadas;
  - **não valida a prioridade.** O significado das prioridades (maior ganha?) e os valores das camadas vanilla ficam para o Bloco 02 e o EFT núcleo;
  - **não existe `RemoveCustomLayer`.** Uma camada adicionada não pode ser retirada pela API.
- **Quando roda:** no boot, no `Awake` de cada mod consumidor.
- **Custo:** desprezível (só no registro).
- **Uso real no repo:** é a chamada mais usada: 71 ocorrências entre SAIN, ORBIT, QuestingBots e LootingBots (grep `BrainManager\.\w+` nos `original/`).

### 2.4 Remover camadas vanilla — `RemoveLayer` / `RemoveLayers`
- **Assinaturas:** `RemoveLayer(string layerName, List<string> brainNames, List<WildSpawnType> roles)` e a sobrecarga sem papéis; `RemoveLayers(List<string>, …)` (aplica em loop via `ForEach` + lambda). — `:170-208`
- **Passo 1, registrar a regra:** `ExcludeLayerSplitter.SplitOrAddLayersForSettings(...)` cria ou divide regras em `ExcludeLayers` (§3.3). — `:173`
- **Passo 2, aplicar nos bots já vivos:** para cada regra com o mesmo nome **e** pelo menos um cérebro **e** um papel em comum, percorre todos os `ActivatedBots` vivos e chama `botOwner.RemoveLayerForBot(regra)`. — `:176-192` *(`RemoveLayerForBot` está em `BrainHelpers`, Bloco 02)*
- **Bots que nascem depois:** recebem a remoção na ativação (`BotStandartBotBrainActivatePatch.cs:33` → `RemoveAllExcludedLayers`, Bloco 02).
- **A camada é identificada por NOME** (`string`), o mesmo que a camada da BSG devolve em `Name()`. Os nomes vanilla (por exemplo os 11 que o SAIN remove) serão levantados no EFT núcleo e no SAIN.
- **Quando roda:** normalmente no boot. Também pode ser chamado no meio da raid, já que aplica retroativamente.
- **Custo:** proporcional a regras × bots vivos, com LINQ. Aceitável no boot; **não usar por frame**.

### 2.5 Restaurar camadas vanilla — `RestoreLayer` / `RestoreLayers`
- **Assinaturas:** espelham as de `RemoveLayer`. — `:210-247`
- **Passo 1:** divide regras existentes para isolar exatamente a combinação pedida (`SplitLayersForSettings`). — `:213`
- **Passo 2:** apaga de `ExcludeLayers` toda regra com o mesmo nome e algum cérebro e papel em comum. — `:215` → `ExcludeLayerHelpers.cs:131-166`
- **Passo 3:** para cada bot vivo afetado pelos cérebros e papéis pedidos, chama `botOwner.RestoreLayerForBot(layerName)`. — `:218-231` *(Bloco 02)*
- **Uso real no repo:** `RemoveLayers` e `RestoreLayers` aparecem 4 vezes cada; `RemoveLayer`, 3 vezes.
- **Veredito para o Cortex:** o par remover/restaurar **durante a raid** é a ferramenta para coexistir com outros mods. Exemplo: o Cortex pode devolver uma camada vanilla a um tipo de bot que ele decidir não controlar.

### 2.6 Consultas — `IsCustomLayerActive`, `GetActiveLayerName`, `GetActiveLayer`, `GetActiveLogic`
| Método | O que devolve | Como | Linha |
|---|---|---|---|
| `GetActiveLayer(bot)` | A camada ativa: a `CustomLayer` do mod (desembrulhada do wrapper) ou a camada vanilla (`AICoreLayerClass<BotLogicDecision>`), como `object` | `_strategyField.GetValue(bot.Brain.Agent)` (**reflection a cada chamada**) → `BaseBrain.CurLayerInfo` | `:269-289` |
| `IsCustomLayerActive(bot)` | `true` se a camada ativa é uma `CustomLayer` **de qualquer mod** | chama `GetActiveLayer` | `:249-258` |
| `GetActiveLayerName(bot)` | Nome da camada ativa | `bot.Brain.ActiveLayerName()` (EFT) | `:260-263` |
| `GetActiveLogic(bot)` | A lógica ativa: a `CustomLogic` ou o nó vanilla | `CustomLayerWrapper.GetLogicInstance` (Bloco 02). Comentário: *"principalmente para o BotDebug, por favor não use em plugins"* | `:291-310` |

- `CurLayerInfo` é uma propriedade do `BaseBrain` do EFT que lê `GClass35_0`. — `references/eft-decompiled/Assembly-CSharp/BaseBrain.cs:15`
- **Custo:** `GetActiveLayer` e `IsCustomLayerActive` fazem um `FieldInfo.GetValue` (reflection) por chamada. Para 30 bots por frame isso pesa.
- **Uso real no repo:** `GetActiveLayer` e `GetActiveLogic` aparecem uma vez cada, em `SPTQuestingBots/original/Client/Helpers/BotBrainHelpers.cs`. A frequência dessas chamadas será medida na análise do QuestingBots.
- **Veredito para o Cortex:** nas camadas do próprio Cortex, **não consultar o BigBrain por frame**. O Cortex já sabe qual camada dele está ativa, porque `Start()`/`Stop()` avisam (§4.1) e esse estado pode ficar guardado no próprio bot. Se for necessário saber a camada ativa de outros mods com frequência, usar um **delegate compilado** no lugar de `FieldInfo.GetValue`, como o SAIN faz com o Fika (a conferir no SAIN).

### 2.7 Coleções somente-leitura
| Propriedade | Comportamento | Linha |
|---|---|---|
| `CustomLayersReadOnly` | **Cria um `Dictionary` novo a cada leitura** (`ToDictionary`) | `:59` |
| `CustomLogicsReadOnly` | **Cria um `Dictionary` novo a cada leitura** | `:60` |
| `ExcludeLayersReadOnly` | Wrapper `AsReadOnly()` (aloca um wrapper pequeno) | `:61` |
| `ExcludedLayerCount` | ⚠️ Devolve `ExcludeLayers.Count`, que é o número de **regras**, não `ExcludedLayers.Count`, o número de camadas **removidas de bots**. O nome engana. | `:62` |

- **Uso real no repo:** `CustomLayersReadOnly` aparece uma vez (a localizar na análise do mod que usa).
- **Veredito para o Cortex:** só usar fora do loop (boot ou diagnóstico).

### 2.8 Tipos de informação de regra
- **`LayerInfo`** (camada adicionada): `customLayerType`, `customLayerPriority`, `customLayerId`, `CustomLayerBrains`, `CustomLayerRoles`. Por padrão, os papéis são **a mesma instância** da lista `AllWildSpawnTypes`, compartilhada (não é uma cópia). — `Brains/BrainManager.cs:69-93`
- **`ExcludeLayerInfo`** (regra de remoção): `excludeLayerName`, `ExcludeLayerBrains`, `ExcludeLayerRoles`; também compartilha `AllWildSpawnTypes` por padrão. — `:95-115`
- **`ExcludedLayerInfo`** (interno, registro de camada removida de um bot específico): guarda `BotOwner`, a camada (`AICoreLayerClass<BotLogicDecision>`), `BrainName`, `LayerName` e `Index` (posição original, para restaurar no mesmo lugar). `Role` é lido do perfil na hora. — `:117-136`
- **`AbstractLayerInfo`** (base das duas regras): listas `brainNames` e `roles` mais os testes `AffectsBot`, `ContainsAll` e `ContainsAny` (LINQ). — `Internal/AbstractLayerInfo.cs:10-22`
  - `AffectsBot` → `ExcludeLayerHelpers.IsAffectedByLayer`. — `:15`
  - `ContainsAll` (`:17-18`): ⚠️ **nenhum chamador** no BigBrain (grep). É código morto.
  - `ContainsAny` (`:20-21`): usado por `HasOneOrMoreOfEachSetting`.

---

## 3. Como as regras de remoção são casadas e divididas

### 3.1 Que bot uma regra afeta — `ExcludeLayerHelpers.IsAffectedBySettings`
- Um bot é afetado se o **papel** (`Profile.Info.Settings.Role`, um `WildSpawnType`) estiver na lista **e** o **nome curto do cérebro** (`Brain.BaseBrain.ShortName()`) estiver na lista de cérebros. — `Internal/ExcludeLayerHelpers.cs:20-33`
- **As duas chaves de filtro do BigBrain são, portanto, o cérebro (string) e o papel (enum).** Não há filtro por facção, lado, distância ou estado. Qualquer outra condição tem de ficar dentro do `IsActive()` da própria camada.
- `ShortName()` é abstrato em `BaseBrain` (`references/eft-decompiled/Assembly-CSharp/BaseBrain.cs:78`). A **lista de nomes de cérebro** está na tabela [`00a`](../EFT-NUCLEO/00a-tabela-cerebros-camadas.md) do EFT núcleo (50 cérebros; `ShortName` calculado em runtime em `GClass324` e `GClass331`, ver [N09](../EFT-NUCLEO/N09-cerebros.md)).
- **Veredito para o Cortex:** para registrar camadas, o Cortex precisa do **mapa completo cérebro × papel** do EFT (levantar no EFT núcleo). Exemplo: os PMCs usam cérebros de outros tipos de bot, e isso é configurado no servidor SPT (conferir no bloco SPT).

### 3.2 Comparações de regras
| Função | O que testa | Linha |
|---|---|---|
| `HasSameSettings` | Mesmo nome **e** mesmos papéis **e** mesmos cérebros (comparação de conjunto via `Utils.HasSameContents`) | `ExcludeLayerHelpers.cs:66-104` |
| `HasOneOrMoreOfEachSetting` | Mesmo nome **e** algum cérebro em comum **e** algum papel em comum | `:106-129` |
| `DoesLayerExist` / `GetFirstMatch` | Existe regra idêntica? | `:35-51` |
| `GetFirstWithOneOrMoreOfEachSetting` | Existe regra que se sobrepõe? | `:53-64` |
| `RemoveAllWithOneOrMoreOfEachSetting` | Apaga as regras que se sobrepõem (usado no `RestoreLayer`) | `:131-166` |
| `RemoveDuplicates` | Apaga regras idênticas duplicadas (O(n²)) | `:168-223` |
| `WriteAllToConsole` | Despeja as regras no log. ⚠️ **Nenhum chamador** (grep): utilitário de depuração morto | `:225-238` |

- `Utils.HasSameContents` compara contagem + "todo item de A está em B". ⚠️ Com itens repetidos dá falso positivo: `[a,a,b]` ≡ `[a,b,b]`. Na prática, listas de cérebros e papéis não têm repetição, então o impacto é baixo. — `Utils.cs:23-36`

### 3.3 Divisão de regras — `ExcludeLayerSplitter`
**Problema que resolve:** o mod A remove a camada "X" dos cérebros {1,2,3}. Depois, o mod B restaura "X" só para o cérebro {2}. Sem divisão, a regra {1,2,3} inteira teria de sumir ou ficar. O splitter quebra a regra em pedaços {2} e {1,3}, para poder mexer só no pedaço certo.

- **Entradas:** `SplitOrAddLayersForSettings` (usado pelo `RemoveLayer`) e `SplitLayersForSettings` (usado pelo `RestoreLayer`). Cada chamada cria uma instância descartável do splitter. — `Internal/ExcludeLayerSplitter.cs:27-35`
- **`splitOrAddLayersForSettings`:** se já existe uma regra idêntica, não faz nada. Senão, tenta dividir. Se nada foi dividido e já existe sobreposição, não faz nada. Senão, **adiciona** uma regra nova. — `:37-64`
  - ⚠️ **Caso a conferir:** se a nova regra cobre os cérebros {1,2} e já existe uma regra {2,3} com **os mesmos papéis**, a divisão gera {2}, {3} e {1}. Se os papéis forem **diferentes nas duas dimensões ao mesmo tempo**, nenhuma divisão acontece (cada passada exige que a outra dimensão seja idêntica, `:71`, `:80`). Aí a sobreposição parcial faz `GetFirstWithOneOrMoreOfEachSetting` encontrar a regra antiga, e a regra nova **não é adicionada** (`:52-55`). Resultado: a parte da remoção sem sobreposição pode não ser registrada para bots futuros. Isso só ocorre quando vários mods removem a mesma camada com cérebros **e** papéis cruzados. **Hipótese a validar** na análise do SAIN e do QuestingBots (eles se sobrepõem?).
- **`splitLayersForSettings`:** duas passadas, primeiro dividindo por cérebros (com papéis iguais) e depois por papéis (com cérebros iguais), e no fim `RemoveDuplicates`. O comentário traz um exemplo real com cérebros de bosses. — `:66-97`
- **`splitForSettingsGeneric<T>`:** para cada regra com o mesmo nome, calcula interseção e diferenças (`CollectionIntersection`), gera as regras novas que ainda não existem e remove a original quando ela não coincide com nenhum dos pedaços. — `:99-184`
- **`generateNewExcludeLayers<T>`:** só divide se houver parte comum **e** parte exclusiva. — `:186-236`
- **`CollectionIntersection<T>`:** calcula `CommonElements`, `UniqueCollection1Elements` e `UniqueCollection2Elements` com `Intersect`/`Except` do LINQ, **avaliados de forma preguiçosa** (cada `.Any()` reavalia). — `Internal/CollectionIntersection.cs:9-27`
  - `HasCommonAndUniqueElements`: há parte comum **e** alguma parte exclusiva (condição para dividir). — `:17`
  - `GetUniqueElementCollections()`: devolve (via `yield`) as partes exclusivas não vazias. — `:29-40`
  - `GetAllElementCollections()`: devolve a parte comum mais as exclusivas, todas não vazias. — `:42-53`
- **Quando roda:** só dentro de `RemoveLayer`/`RestoreLayer`.
- **Custo:** LINQ, lambdas e alocações à vontade, mas só no registro. Desprezível se não for chamado por frame.
- **Veredito para o Cortex:** **não reimplementar.** Se o Cortex for o "dono" da IA, deve registrar as próprias remoções **uma vez no boot**, com conjuntos simples, e evitar remover e restaurar camadas durante a raid em padrões cruzados com outros mods.

---

## 4. Contrato para quem escreve camadas e lógicas

### 4.1 `CustomLayer` (a camada decide)
— `Brains/CustomLayer.cs:7-47`

| Membro | Obrigatório? | Papel |
|---|---|---|
| `CustomLayer(BotOwner, int priority)` | sim | O construtor recebe o bot e a prioridade. **Uma instância por bot** (confirmado no Bloco 02: a camada é criada uma vez por bot, no spawn; a lógica, uma vez por bot por tipo). `:13-17` |
| `string GetName()` | abstrato | Nome da camada (o mesmo tipo de nome que `RemoveLayer` usa para as camadas vanilla). `:19` |
| `bool IsActive()` | abstrato | "Quero o controle deste bot agora?" `:20` |
| `Action GetNextAction()` | abstrato | Qual lógica executar e por quê. `:21` |
| `bool IsCurrentActionEnding()` | abstrato | "A ação atual terminou? Peça outra." `:22` |
| `Start()` / `Stop()` | virtual | Avisos de quando a camada ganha e perde o controle. `:24-25` |
| `BuildDebugText(StringBuilder)` | virtual | Texto para ferramentas de depuração (BotDebug). `:27` |
| `CurrentAction` | propriedade pública | A ação em curso. `:11` |
| `BotOwner`, `Priority` | somente leitura | `:9-10` |

- **`CustomLayer.Action`:** `Type` (tipo da `CustomLogic` a executar), `Reason` (texto) e `Data` (`ActionData`). — `:29-41`
  - ⚠️ **Custo:** `Action` é uma **classe**. Se `GetNextAction` fizer `new Action(...)` a cada decisão, aloca. `GetNextAction` é chamado só quando a decisão termina (Bloco 02 §4.1, `GetDecision`), não todo frame. Uma camada bem escrita pode **reusar instâncias de `Action`** pré-alocadas.
- **`CustomLayer.ActionData`:** herda de `GClass26`, uma classe abstrata vazia da BSG (rótulo comunitário `CoreActionResultParams`). — `:43-46`; `references/eft-decompiled/Assembly-CSharp/GClass26.cs`
  - É o "envelope de parâmetros" que a camada passa à lógica (por exemplo, posição alvo e modo de avanço).

### 4.2 `CustomLogic` (a lógica executa)
— `Brains/CustomLogic.cs:6-21`

| Membro | Papel |
|---|---|
| `CustomLogic(BotOwner)` | Construtor. Instanciação e ciclo de vida no Bloco 02 (`BotBrainCreateLogicNodePatch`, `CustomLayerWrapper.GetLogicInstance`). |
| `Start()` / `Stop()` | Início e fim da ação. |
| `Update(CustomLayer.ActionData data)` | **Abstrato.** Executado a cada atualização do cérebro do bot: **todo frame**, enquanto a decisão da lógica estiver ativa (Bloco 02 §1.1). |
| `BuildDebugText(StringBuilder)` | Depuração. |

### 4.3 `CustomBrain`
- Classe abstrata **vazia** com o comentário `// TODO: Implement full custom brains`. — `Brains/CustomBrain.cs:7-12`
- **Consequência para o Cortex:** **não existe caminho pelo BigBrain para substituir o cérebro inteiro.** O Cortex vai:
  1. inserir as próprias camadas com prioridade acima das vanilla e das de outros mods;
  2. remover as camadas vanilla de combate que competem com ele (como o SAIN faz);
  3. ou, como alternativa, patchear diretamente a estratégia do EFT, sem passar pelo BigBrain. Essa opção será avaliada depois do Bloco 02 e do EFT núcleo, pesando compatibilidade com outros mods contra controle total.

---

## 5. Utilitários de reflection — `Utils`
- **`GetFieldByType(classType, fieldType)`:** devolve o primeiro campo declarado cujo tipo é compatível, inclusive com definição genérica aberta. Serve para achar campos ofuscados (`GClassNNN`) **pelo tipo, não pelo nome**. — `Utils.cs:11-15`
- **`GetPropertyNameByType(classType, propertyType)`:** idem para propriedades; devolve o nome. — `Utils.cs:17-21`
- **`HasSameContents<T>`:** ver §3.2. — `Utils.cs:23-36`
- **`CreateCollectionText<T>`:** texto para log; se houver mais de 10 itens, mostra só a contagem. — `Utils.cs:38-48`
- **Custo:** chamados na inicialização estática ou em registro.
- **Veredito para o Cortex:** **copiar a técnica de localizar pelo tipo.** Ela resiste melhor a reofuscação entre versões do EFT do que nomes fixos como `GClass35_0`.

---

## 6. Uso da API pelos mods do repositório

Contagem de `BrainManager.<membro>` nos `original/` de SAIN, ORBIT, QuestingBots e LootingBots:

| Membro | Ocorrências |
|---|---|
| `AddCustomLayer` | 71 |
| `RemoveLayers` | 4 |
| `RestoreLayers` | 4 |
| `RemoveLayer` | 3 |
| `GetActiveLayer` | 1 (QuestingBots) |
| `GetActiveLogic` | 1 (QuestingBots) |
| `CustomLayersReadOnly` | 1 |

O detalhe de quem chama o quê, com que prioridade e para quais cérebros, entra na análise de cada mod.

---

## 7. Conclusões do bloco para o Cortex

| # | Conclusão | Impacto |
|---|---|---|
| C1 | O BigBrain só insere e remove **camadas** em cérebros existentes; não cria cérebros (`CustomBrain` vazio). | O Cortex segue o modelo do SAIN: camadas próprias de prioridade alta mais remoção das vanilla. |
| C2 | Filtros disponíveis: só **nome do cérebro** e **papel**. | O resto (facção, distância, estado) fica no `IsActive()` das camadas do Cortex; o custo de `IsActive` entra no orçamento por frame (Bloco 02). |
| C3 | `AddCustomLayer` não é retroativo e não tem desfazer. | Registrar tudo no boot. Para ligar ou desligar o Cortex na raid, a camada deve ficar sempre registrada e decidir no `IsActive()`. |
| C4 | `RemoveLayer`/`RestoreLayer` são retroativos. | Ferramenta para coexistência, por exemplo devolver camadas vanilla a tipos de bot que o Cortex não controla. |
| C5 | As consultas `GetActiveLayer`/`IsCustomLayerActive` usam reflection; `*ReadOnly` aloca. | Proibidas no loop do Cortex. O estado da própria camada é guardado via `Start`/`Stop`. |
| C6 | `Action` é classe; `GetNextAction` pode alocar. | O Cortex pré-aloca e reusa as `Action`/`ActionData` por bot (Zero-GC). |
| C7 | Checagem de versão e logger pré-inicializado. | Copiar no Cortex. |
| C8 | ⚠️ Possível perda de regra de remoção com sobreposição cruzada (cérebros **e** papéis diferentes). | Validar nas análises do SAIN e do QuestingBots. |

## 8. Perguntas que passam para o Bloco 02 / EFT núcleo
1. Qual o significado numérico da prioridade e qual a prioridade das camadas vanilla?
2. Com que frequência `IsActive`, `GetNextAction`, `IsCurrentActionEnding` e `CustomLogic.Update` são chamados por bot?
3. As instâncias de `CustomLayer`/`CustomLogic` são criadas uma vez por bot ou recriadas a cada troca de ação?
4. Os IDs 9000+ são convertidos para `BotLogicDecision` sem colidir com o enum da BSG?
5. Qual a lista de nomes de cérebro (`ShortName`) e o mapa cérebro × papel?

---

## Checklist de cobertura (bloco 01)

| Item do inventário | Coberto em |
|---|---|
| `BigBrainPlugin.cs` · `BigBrainPlugin` · `BigBrainLogger` · `Awake` · `[BepInPlugin]` · `[BepInDependency]` | §1.1 |
| `Utils.cs` · `Utils` · `GetFieldByType` · `GetPropertyNameByType` · `HasSameContents` · `CreateCollectionText` · alvos `AccessTools.GetDeclaredFields/Properties` (`:13`, `:19`) | §5, §3.2 |
| `Brains/BrainManager.cs` · `BrainManager` · `START_LAYER_ID` · `START_LOGIC_ID` · `_instance`/`Instance` · `_allWildSpawnTypes`/`AllWildSpawnTypes` · `_currentLayerId` · `CustomLayers` · `CustomLogics` · `CustomLogicList` · `ExcludeLayers` · `ActivatedBots` · `ExcludedLayers` · `_strategyField` · construtor | §2, §2.1, §2.2 |
| `CustomLayersReadOnly` · `CustomLogicsReadOnly` · `ExcludeLayersReadOnly` · `ExcludedLayerCount` | §2.7 |
| `LayerInfo` (+ propriedades e 2 construtores) · `ExcludeLayerInfo` (+ propriedades e 2 construtores) · `ExcludedLayerInfo` (+ propriedades e construtor) | §2.8 |
| `AddCustomLayer` ×2 · `AddCustomLayers` ×2 | §2.3 |
| `RemoveLayer` ×2 · `RemoveLayers` ×2 | §2.4 |
| `RestoreLayer` ×2 · `RestoreLayers` ×2 | §2.5 |
| `IsCustomLayerActive` · `GetActiveLayerName` · `GetActiveLayer` · `GetActiveLogic` | §2.6 |
| `Brains/CustomBrain.cs` · `CustomBrain` | §4.3 |
| `Brains/CustomLayer.cs` · `CustomLayer` (todos os membros) · `Action` (+ membros) · `ActionData` | §4.1 |
| `Brains/CustomLogic.cs` · `CustomLogic` (todos os membros) | §4.2 |
| `Internal/AbstractLayerInfo.cs` · `AbstractLayerInfo` · `brainNames` · `roles` · `AffectsBot` · `ContainsAll` ×2 · `ContainsAny` ×2 | §2.8 |
| `Internal/CollectionIntersection.cs` · `CollectionIntersection<T>` (todos os membros) | §3.3 |
| `Internal/ExcludeLayerHelpers.cs` · `ExcludeLayerHelpers` · `IsAffectedByLayer` · `IsAffectedBySettings` · `DoesLayerExist` · `GetFirstMatch` · `GetFirstWithOneOrMoreOfEachSetting` · `HasSameSettings` ×2 · `HasOneOrMoreOfEachSetting` · `RemoveAllWithOneOrMoreOfEachSetting` · `RemoveDuplicates` · `WriteAllToConsole` | §3.1, §3.2 |
| `Internal/ExcludeLayerSplitter.cs` · `ExcludeLayerSplitter` · `_layerName`/`_brainNames`/`_roles` · construtor · `SplitOrAddLayersForSettings` · `SplitLayersForSettings` · `splitOrAddLayersForSettings` · `splitLayersForSettings` · `splitForSettingsGeneric<T>` · `generateNewExcludeLayers<T>` | §3.3 |
| `VersionChecker/TarkovVersion.cs` · `TarkovVersion` · `version` · `BuildVersion` · `CheckEftVersion` · `ErrorLabelDrawer` · `ConfigurationManagerAttributes` · `Config.Bind` (`:58`) · `[assembly: TarkovVersion(40087)]` | §1.2 |
