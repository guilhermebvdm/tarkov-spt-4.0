---
title: BigBrain — Bloco 02 — Integração com o cérebro do EFT
mod: DrakiaXYZ-BigBrain 1.4.0
fonte: references/spt-bigbrain + references/eft-decompiled/Assembly-CSharp
date: 2026-10-27
authors: [Saraiva, Claude]
status: aprovado
executor: Claude
---

# BigBrain — Bloco 02 — Integração com o cérebro do EFT

> Caminhos do BigBrain relativos a `references/spt-bigbrain/`. Caminhos do EFT prefixados com `EFT:` são relativos a `references/eft-decompiled/Assembly-CSharp/`.
> Este bloco cobre **como** as camadas do Bloco 01 entram no cérebro da BSG: os 6 patches, os 2 adaptadores, as operações de remover/restaurar e o custo por frame. No fim está o **veredito sobre usar ou não o BigBrain no Cortex**.

## Resumo em linguagem simples

O cérebro de cada bot na BSG funciona assim. Existe uma **lista de camadas ordenada por prioridade**. **Todo frame**, o jogo percorre essa lista de cima para baixo e pergunta a cada camada se ela quer o controle. A primeira que disser "sim" ganha. A camada vencedora escolhe uma **decisão** (um número do enum `BotLogicDecision`), e um **nó** (objeto executor) correspondente a essa decisão roda.

O BigBrain se encaixa em quatro pontos:
1. Quando o cérebro nasce, ele **injeta** as camadas dos mods na lista.
2. Ele **substitui** a rotina de "percorrer a lista", para conseguir avisar as camadas dos mods quando entram (`Start`) e quando saem (`Stop`).
3. Ele **substitui** a rotina de "rodar o nó", para avisar a lógica quando começa.
4. Ele faz as decisões dos mods (números ≥ 9000) criarem os executores dos mods.

O custo extra do BigBrain por frame é pequeno. Encontrei, porém, **dois vazamentos de memória**, **uma lacuna no ciclo de vida** (as camadas e as lógicas nunca são avisadas quando o bot morre) e **duas armadilhas de comportamento**.

---

## 1. O pipeline do cérebro da BSG (contexto necessário)

### 1.1 Quem chama o cérebro e com que frequência — **todo frame, todo bot**
1. `BaseLocalGame<T>` é um `MonoBehaviour` (`EFT: EFT/AbstractGame.cs:14`). O `Update()` dele dispara o evento `UpdateByUnity` (`EFT: EFT/BaseLocalGame-1.cs:529-531`, evento em `:431`).
2. `BotsController` se inscreve nesse evento com `method_0` (`EFT: EFT/BotsController.cs:263`) e o remove em `:657`.
3. `BotsController.method_0()` executa, **nesta ordem**: `ArtilleryZonesController.ManualUpdate()`, **`AICoreController.Update()`**, `BotSmokesVisionSystem.Update()`, `AiTaskManager.Update()`, **`Bots.UpdateByUnity()`** e `EventsController.ManualUpdate()`. — `EFT: EFT/BotsController.cs:304-312`
   - Ou seja: **as decisões do cérebro rodam antes** dos subsistemas de cada bot (`BotOwner.UpdateManual`, chamado em `EFT: BotsClass.cs:272-288`).
4. `AICoreControllerClass.Update()` percorre **todos** os agentes registrados (um por bot) e chama `Update()` de cada um. **Não há fatiamento de tempo nem LOD.** — `EFT: AICoreControllerClass.cs:37-65`
   - ⚠️ **Exceções são engolidas em silêncio:** o `catch` só guarda o agente num `HashSet` (até 10) e **não registra nada no log**. — `:56-62`. Para o Cortex: um erro numa camada faz o bot "pular" o frame sem deixar rastro no log.
   - Agentes removidos vão para `HashSet_1` e saem de `HashSet_0` no próximo `Update`. Note que `HashSet_1` **nunca é limpo** fora de `method_0()` (`:77-81`, que só limpa `HashSet_0` e `HashSet_2`). **Confirmado no EFT núcleo (I-01, 2026-11-01):** `RemoveNodeController` só faz `Add` em `HashSet_1` e o `Update` percorre essa lista todo frame (`AICoreControllerClass.cs:27-49`). As referências seguram o agente, a estratégia, as camadas e o `BotOwner` de cada bot morto **até o fim da raid** (não são "só referências": mantêm o grafo do bot vivo).

### 1.2 Peças do cérebro
| Peça | Classe EFT | O que é | Referência |
|---|---|---|---|
| Cérebro do bot | `StandartBotBrain` | Escolhe o `BaseBrain` pelo papel (`WildSpawnType`) e cria o agente | `EFT: StandartBotBrain.cs:40-209` |
| Estratégia (lista de camadas) | `BaseBrain : AICoreStrategyAbstractClass<BotLogicDecision>` | `Dictionary_0` (todas as camadas, por ID) + `List_0` (camadas **ativas**, ordenadas por prioridade) | `EFT: BaseBrain.cs:5`; `EFT: AICoreStrategyAbstractClass-1.cs:10-14` |
| Agente | `AICoreAgentClass<BotLogicDecision> : GClass32` | Roda a estratégia, guarda a última decisão (`Gstruct8_0`) e o cache de nós por decisão (`Dictionary_0`) | `EFT: AICoreAgentClass-1.cs:6-47` |
| Camada | `AICoreLayerClass<T>` → `BaseLogicLayerSimpleAbstractClass` | `ShallUseNow()`, `GetDecision()`, `ShallEndCurrentDecision()`, `Priority`, `Name()` | `EFT: AICoreLayerClass-1.cs:96-146` |
| Nó (executor) | `BotNodeAbstractClass` → `GClass176<T>` → `GClass177<T>` → `GClass200<T>` | `UpdateNodeByMain(data)` → `UpdateNodeByBrain(data as T)` | `EFT: BotNodeAbstractClass.cs:2-12`; `EFT: GClass176-1.cs`; `EFT: GClass177-1.cs`; `EFT: GClass200-1.cs` |
| Decisão | `enum BotLogicDecision` | ~92 valores implícitos (0..~91), sem valores explícitos | `EFT: BotLogicDecision.cs` |

- **Mapa papel → cérebro:** `StandartBotBrain.Activate` tem um `switch` com cerca de 60 papéis → ~50 classes `GClass3xx`. Exemplos: `pmcBEAR` → `GClass348`, `pmcUSEC` → `GClass350`, `pmcBot` → `GClass349`; o `default` (inclui `assault`) → `GClass355`. — `EFT: StandartBotBrain.cs:42-204`. *(O nome curto de cada cérebro (`ShortName()`) e as camadas de cada um ficam para o EFT núcleo.)*
- `BaseBrain` também injeta sozinho uma camada de **debug** (ID 1000) e camadas de **eventos** (IDs 501-507: `Khorovod`, `ForceAttack`, `ForcePersuit`, `FollowPlayer`, `HalloweenHide`, `GoToGenerator`), conforme `EventsPriority()`. — `EFT: BaseBrain.cs:17-28`, `:82-118`

### 1.3 O ciclo de uma atualização (vanilla)
1. `AICoreAgentClass.Update()` → `method_10()` (= `strategy.ManualUpdate()`) → `strategy.Update(últimaDecisão)`. — `EFT: AICoreAgentClass-1.cs:64-67`, `:131-134`
2. `AICoreStrategyAbstractClass.Update()` percorre `List_0` do índice 0 em diante e para na **primeira** camada cujo `ShallUseNow()` é `true`. Se trocou de camada, grava `GClass35_0` e dispara `OnLayerChangedTo`. Depois chama `camada.Update(últimaDecisão)`. — `EFT: AICoreStrategyAbstractClass-1.cs:92-116`
   - **Consequência de custo:** a cada frame, o `ShallUseNow()` de **todas as camadas acima da ativa** é executado. O custo do cérebro é a soma dos `IsActive()` de todas as camadas (de todos os mods) que ficam acima da que vence.
3. `AICoreLayerClass.Update(prev)`: sem decisão anterior → `GetDecision()`. Com decisão → `ManualUpdate()` → `ShallEndCurrentDecision(prev)`. Se terminou → `GetDecision()` nova. Senão → mantém a mesma. — `EFT: AICoreLayerClass-1.cs:107-126`
4. O agente procura o nó da decisão no cache (`Dictionary_0`). Se não achar, cria com `Func_0(decisão)` (lazy) e chama `UpdateNodeByMain(Gstruct8_0.Data)`. Só **depois** grava a nova decisão em `Gstruct8_0`. — `EFT: AICoreAgentClass-1.cs:72-86`
   - ⚠️ Repare: o nó recebe o `Data` da decisão **anterior** (`Gstruct8_0` ainda não foi atualizado). Isso é vanilla, e o BigBrain mantém o mesmo comportamento (§4.1, armadilha A2).
5. A cada decisão nova, o agente registra estatísticas com `obj.Action.ToString()` (**aloca uma string por troca de decisão**, vanilla). — `EFT: AICoreAgentClass-1.cs:49-52` → `EFT: GClass32.cs:250-281`

### 1.4 Prioridade
- `List_0` fica em **ordem decrescente de prioridade**: maior número = avaliado primeiro = vence. — `EFT: AICoreStrategyAbstractClass-1.cs:172-192` (`method_4`)
- Vanilla: uma camada nova entra **depois** das camadas de **mesma** prioridade (`layer.Priority > existente.Priority` para inserir antes). — `:181`

---

## 2. Patches na criação do cérebro

### 2.1 `BotBaseBrainActivatePatch` — injeta as camadas dos mods
- **Alvo:** `AICoreStrategyAbstractClass<BotLogicDecision>.Activate(GClass32 coreAgent)`, resolvido como `typeof(BaseBrain).BaseType` + `"Activate"`. — `Patches/BotBaseBrainActivatePatch.cs:21-31`; `EFT: AICoreStrategyAbstractClass-1.cs:71-90`
- **Tipo:** prefix (o original continua rodando).
- **Quando roda:** uma vez por bot, no construtor do agente (`EFT: AICoreAgentClass-1.cs:44`), chamado por `StandartBotBrain.Activate` (`EFT: StandartBotBrain.cs:207`).
- **O que faz:** acha o `BotOwner` pelo tipo do campo (`:24`) e, para cada `LayerInfo` registrada que afeta o bot (papel + cérebro, Bloco 01 §3.1), cria um `CustomLayerWrapper` e o adiciona com `method_0(id, wrapper, activeOnStart: true)` via **`MethodInfo.Invoke`**. — `:39-54`; `EFT: AICoreStrategyAbstractClass-1.cs:131-144`
- Como é prefix, quando o `Activate` original roda as camadas dos mods **já estão** no `Dictionary_0`/`List_0` e são registradas no agente (`AddLayer`/`ActivateLayer`, só para depuração). — `EFT: AICoreStrategyAbstractClass-1.cs:82-89`
- **Erros:** logados e engolidos (`catch` sem relançar). Se um mod falhar, o bot nasce sem as camadas daquele mod. — `:56-59`
- **Custo:** reflection (`GetValue`, `Invoke` com `new object[]`) e `Activator.CreateInstance` por camada por bot. Só no spawn, aceitável.

### 2.2 `BotStandartBotBrainActivatePatch` — registra o bot e remove as camadas vanilla
- **Alvo:** `StandartBotBrain.Activate()`. **Tipo:** postfix. — `Patches/BotStandartBotBrainActivatePatch.cs:13-19`
- **O que faz:** adiciona o bot em `ActivatedBots` (chave `IPlayer`) — `:30`; inscreve uma lambda em `OnPlayerDeadOrUnspawn` para removê-lo — `:31`; aplica todas as regras de remoção (`RemoveAllExcludedLayers`) — `:33`.
- Se o bot já estava registrado, lança `InvalidOperationException` — `:25-28`. O `catch` loga e **relança** (`:35-41`), apesar do comentário dizer *"tudo deve ficar em try porque uma exceção quebra o cérebro do bot"* (`:21`).
- **Ordem real no spawn:** cérebro vanilla criado → agente criado → **prefix injeta camadas dos mods** → `Activate` original → `OnSetStrategy` → **postfix remove camadas vanilla**.

### 2.3 `BotBrainCreateLogicNodePatch` — cria os executores dos mods
- **Alvo:** o método de `StandartBotBrain` com um parâmetro `BotLogicDecision decision`. É o `method_0`, gerado pelo compilador a partir da lambda passada como fábrica de nós ao agente. — `Patches/BotBrainCreateLogicNodePatch.cs:18-25`; `EFT: StandartBotBrain.cs:207`, `:262-266`
- **Tipo:** prefix que pula o original quando `decision ≥ 9000`. — `:35-51`
- **O que faz:** converte o ID em índice (`id − 9000`) em `CustomLogicList` e cria um `CustomLogicWrapper`. — `:39-43`
- **Quando roda:** só na **primeira vez** que um bot usa aquela lógica; depois o agente reaproveita o nó do cache (`EFT: AICoreAgentClass-1.cs:73-84`).
- **Conclusão:** **cada lógica é instanciada uma vez por bot e reutilizada pelo resto da vida do bot** (responde à pergunta 3 do Bloco 01).

### 2.4 Colisão de IDs
- `BotLogicDecision` tem ~92 valores implícitos (`EFT: BotLogicDecision.cs`, sem `=`). Os IDs de lógica dos mods começam em 9000 (`Internal/CustomLayerWrapper.cs:17`, `:47`). **Não há colisão** (responde à pergunta 4 do Bloco 01).
- Os IDs de **camada** (9000+) ficam no `Dictionary_0` da estratégia, junto com os IDs vanilla. A debug usa 1000 e os eventos usam 501-507 (`EFT: BaseBrain.cs`). Os IDs das camadas vanilla de cada cérebro estão na tabela [`00a`](../EFT-NUCLEO/00a-tabela-cerebros-camadas.md) do EFT núcleo (conferida em 2026-11-01).

---

## 3. Patches no update de cada frame

### 3.1 `BotBaseBrainUpdatePatch` — substitui a escolha de camada
- **Alvo:** `AICoreStrategyAbstractClass<BotLogicDecision>.Update(prevResult)`. **Tipo:** prefix que **substitui o original** (`return false`). — `Patches/BotBaseBrainUpdatePatch.cs:25-40`, `:42-95`
- **Quando roda:** **todo frame, todo bot** (§1.1).
- **O que faz:** replica o original (percorre `List_0`, a primeira com `ShallUseNow()` vence) e acrescenta:
  - se a camada que saiu é de mod → `Stop()` (`:66-70`);
  - se a camada que entrou é de mod → `Start()` (`:80-84`).
- **Como acessa a estratégia:** por **reflection a cada frame**: `_activeLayerListField.GetValue(...)` (`:51`) e `_activeLayerGetter.Invoke(...)` (`:52`). Na troca de camada também usa `_activeLayerSetter.Invoke(..., new object[] { layer })` (aloca) e `_onLayerChangedToField.GetValue` (`:73-78`). Os campos são achados **por tipo** no `GetTargetMethod` (`:30-37`).
  - Em compensação, outros patches do BigBrain acessam os mesmos campos públicos **diretamente** (`__instance.Gclass309_0`, `Dictionary_0`, `Gstruct8_0` em `Patches/BotAgentUpdatePatch.cs:31-61`; `BaseBrain.Dictionary_0`, `method_3` em `Internal/BrainHelpers.cs:58`, `:75`). A reflection aqui é uma escolha (robustez a renomeação), não uma necessidade.
- **Custo extra estimado:** ⚠️ ESTIMATIVA, não medido: um `FieldInfo.GetValue` + um `MethodInfo.Invoke` por bot por frame, na ordem de 0,3 a 1 µs no Mono. Com 30 bots, ~0,01–0,03 ms/frame. **Pequeno.** O custo real do cérebro está nos `IsActive()` das camadas acima da ativa (§1.3), que são escritos por cada mod.
- **Em Release não há `try`** (`#if DEBUG`, `:45-48`, `:97-107`): exceções sobem até o `AICoreControllerClass` e são engolidas (§1.1).

### 3.2 `BotAgentUpdatePatch` — substitui o update do agente
- **Alvo:** `AICoreAgentClass<BotLogicDecision>.Update()`. **Tipo:** prefix que **substitui o original**. — `Patches/BotAgentUpdatePatch.cs:19-22`, `:24-74`
- **Quando roda:** todo frame, todo bot.
- **O que faz:** replica o original (`ManualUpdate`, `strategy.Update`, nó do cache ou criado, `UpdateNodeByMain(Gstruct8_0.Data)`, grava a decisão) e acrescenta: se a decisão mudou **e** o nó é de mod → `customLogic.Start()`. — `:52-56`
  - Diferença sutil em relação ao vanilla: o BigBrain só adiciona o nó ao cache se ele não for nulo, e chama `UpdateNodeByMain` uma vez em ambos os caminhos (`:40-59`). O comportamento é equivalente ao vanilla (`EFT: AICoreAgentClass-1.cs:73-85`).
- **Custo extra:** um teste de tipo (`is CustomLogicWrapper`). Desprezível.

### 3.3 `BotBaseBrainActivateLayerPatch` — desempate de prioridade
- **Alvo:** o método da estratégia com um parâmetro `AICoreLayerClass<BotLogicDecision> layer` (= `method_4`). **Tipo:** prefix. — `Patches/BotBaseBrainActivateLayerPatch.cs:20-32`; `EFT: AICoreStrategyAbstractClass-1.cs:172-192`
- **O que faz:** para camadas vanilla, roda o original. Para camadas de mod, insere **antes** da primeira camada com prioridade **≥** (`>=`, `:56`), em vez de `>` como no vanilla.
- **Efeito:** em empate de prioridade, **a camada de mod vence a vanilla**. Entre camadas de mods com a mesma prioridade, vence **a que foi ativada por último** (entra na frente das iguais). ⚠️ Isso depende da ordem de `CustomLayers.Values` (`Dictionary<int,…>`) no spawn, ou seja, na prática da ordem de registro entre mods. Frágil.
- **Quando roda:** na ativação de cada camada (spawn) e quando o vanilla reativa camadas em runtime (`method_1`, `ActivateLayers` — `EFT: BaseBrain.cs:60-66`).
- **Custo:** reflection (`GetValue`) por ativação. Raro.

---

## 4. Adaptadores (wrappers)

### 4.1 `CustomLayerWrapper` — a camada do mod vista como camada BSG
— `Internal/CustomLayerWrapper.cs:15-133`, herda `BaseLogicLayerSimpleAbstractClass`.

| Membro | Faz | Linha |
|---|---|---|
| construtor | `Logger = BepInEx.Logging.Logger.CreateLogSource(GetType().Name)` + `Activator.CreateInstance(customLayerType, bot, priority)` | `:24-28` |
| `_currentLogicId` | Contador estático de IDs de lógica (9000+) | `:17` |
| `endAction` / `continueAction` | Structs pré-criados para "terminar" e "continuar" (sem alocação) | `:21-22` |
| `ShallUseNow()` | → `customLayer.IsActive()` | `:60-63` |
| `GetDecision()` | → `customLayer.GetNextAction()`; valida o tipo da lógica (`IsAssignableFrom`, a cada decisão); guarda em `CurrentAction`; registra o ID da lógica na primeira vez; devolve o struct `(BotLogicDecision)id` | `:30-53` |
| `ShallEndCurrentDecision(cur)` | decisão vanilla (< 9000) → termina (assume o controle); `CurrentAction == null` → termina; `IsCurrentActionEnding()` → `StopCurrentLogic()` + termina; senão → continua | `:65-87` |
| `Name()` | → `customLayer.GetName()` | `:55-58` |
| `Start()` / `Stop()` | `Start` → `customLayer.Start()`; `Stop` → `StopCurrentLogic()` + `customLayer.Stop()` | `:89-99` |
| `StopCurrentLogic()` | zera `CurrentAction` e chama `Stop()` na lógica ativa | `:101-109` |
| `GetLogicInstance(bot)` | nó ativo = `Agent.Dictionary_0[Agent.LastResult().Action]` | `:111-126` |
| `CustomLayer()` | devolve a camada do mod (usado por `GetActiveLayer`) | `:128-131` |
| `Logger` (campo) | **Só é usado em código comentado** (`:38-41`) | `:19` |

- **Frequência:** `ShallUseNow` roda todo frame (se a camada estiver acima da ativa ou for a ativa). `ShallEndCurrentDecision` roda todo frame enquanto a camada estiver ativa. `GetDecision` roda só quando a decisão termina.

### 4.2 `CustomLogicWrapper` — a lógica do mod vista como nó BSG
— `Internal/CustomLogicWrapper.cs:9-37`, herda `GClass200<GClass26>` (nó de movimento da BSG, rótulo `MoveNode`).
- Construtor: `Activator.CreateInstance(logicType, bot)` (`:13-16`). Pela herança de `GClass200`, também lê `BotOwner.Memory.botObserveData` (`EFT: GClass200-1.cs:12-16`).
- `UpdateNodeByBrain(data)` → `customLogic.Update((CustomLayer.ActionData)data)`, com **cast forçado** (`:18-21`).
- `Start()`, `Stop()` e `CustomLogic()` repassam para a lógica do mod (`:23-36`).
- Herda `GClass200`, então a lógica do mod tem à disposição (via `BotOwner`) os auxiliares de movimento da BSG, mas o wrapper não os expõe.

---

## 5. Remover e restaurar camadas num bot — `BrainHelpers`
— `Internal/BrainHelpers.cs:10-145`

- **`RemoveAllExcludedLayers(bot)`:** aplica todas as regras de `ExcludeLayers` (`:12-23`). Chamado no spawn (§2.2).
- **`RemoveLayerForBot(bot, regra)`:** confere se a regra afeta o bot (`AffectsBot`) e chama a versão por nome (`:25-43`).
- **`RemoveLayerForBot(bot, nome)`** (`:45-94`):
  1. procura no `Dictionary_0` da estratégia a camada com aquele `Name()` (`:58-67`);
  2. `method_3(índice)` → tira de `List_0` e marca como desativada no agente (`:75`; `EFT: AICoreStrategyAbstractClass-1.cs:159-170`);
  3. confere que saiu (`method_2`), senão lança exceção (`:78-81`);
  4. **guarda a camada em `BrainManager.ExcludedLayers`** com o `BotOwner`, o índice e o nome do cérebro, para poder restaurar (`:84`);
  5. **remove do `Dictionary_0`** (`:90-93`). O comentário avisa que o `method_3` não faz isso.
  - Só remove a **primeira** camada com aquele nome (`break`, `:86`).
- **`RestoreLayerForBot(bot, nome)`** (`:96-144`): para cada entrada de `ExcludedLayers` do mesmo bot e nome, recoloca com `method_0(índice, camada, true)` (`:131`; `EFT: AICoreStrategyAbstractClass-1.cs:131-144`) e depois tira da lista. Aloca uma `List` por chamada (`:111`). Lança exceção se o índice já estiver ocupado ou a recolocação falhar.
  - ⚠️ A recolocação não chama `Gclass32_0.ActivateLayer(nome)`, então o registro de depuração do agente não é atualizado (`EFT: GClass32.cs:224-227`). Só afeta ferramentas de debug.

---

## 6. Problemas encontrados

| # | Problema | Evidência | Gravidade |
|---|---|---|---|
| **P1** | **Vazamento por bot: `ExcludedLayers` nunca é limpo.** Cada camada vanilla removida de cada bot vira uma entrada com **referência ao `BotOwner` e à camada**. As entradas só saem em `RestoreLayerForBot`. Não há limpeza na morte do bot nem no fim da raid. O `BotOwner` (destruído pela Unity, mas ainda referenciado no C#) mantém vivo o grafo gerenciado dele (perfil, memória, cérebro…). O SAIN remove várias camadas vanilla de cada cérebro via `RemoveLayers` (`mods/SAIN/original/SAIN/Plugin/BigBrainHandler.cs:338-367`; a contagem exata fica para a análise do SAIN), então são N entradas por bot spawnado, acumulando **raid após raid** na mesma sessão. Repare também que o SAIN **alterna** camadas em runtime (remove as próprias e restaura as vanilla, ou o contrário, conforme `useVanillaLayers`), então o caminho `RestoreLayer` é usado de verdade. | Adição em `Internal/BrainHelpers.cs:84`; única remoção em `:142`; grep confirma que não há `Clear` nem remoção em `ActivatedBots`/eventos. | **Alta**, especialmente no headless do Fika, que fica aberto por muitas raids. Tamanho real ⚠️ a medir. |
| **P2** | **Vazamento por bot: um `ManualLogSource` por camada de mod por bot.** `Logger.CreateLogSource` adiciona a fonte em `BepInEx.Logging.Logger.Sources` (conferido no `BepInEx.dll` instalado), e ela nunca é removida. O campo só é usado em código comentado. | `Internal/CustomLayerWrapper.cs:26`; `BepInEx.Logging.Logger.CreateLogSource` (`Sources.Add`) | Média: objetos pequenos, mas cresce sem limite (bots × camadas). |
| **P3** | **Sem aviso de morte ou despawn.** `CustomLayerWrapper` e `CustomLogicWrapper` não sobrescrevem `Dispose()`, então a `CustomLayer`/`CustomLogic` do mod **nunca fica sabendo** que o bot sumiu, a não ser que a camada perca o controle antes. | `EFT: AICoreLayerClass-1.cs:152-154` e `EFT: BotNodeAbstractClass.cs:6-8` (virtuais vazios); wrappers sem `Dispose` | Média: mod que guarda estado ou se inscreve em eventos precisa de outro gancho (por exemplo, `OnPlayerDeadOrUnspawn`). |
| **P4** | ⚠️ **Armadilha A1 — `Stop()` sem `Start()` seguinte.** Se `IsCurrentActionEnding()` devolve `true`, a lógica recebe `Stop()` (`CustomLayerWrapper.cs:80-83`). Se a próxima `GetNextAction` escolher **o mesmo tipo de lógica**, o ID é o mesmo, a decisão "não mudou" para o agente e **`Start()` não é chamado de novo** (`Patches/BotAgentUpdatePatch.cs:53`). A lógica continua recebendo `Update()` depois de um `Stop()`. O mesmo acontece ao trocar entre duas camadas de mod que usam a mesma lógica. | Leitura do fluxo (não testado em jogo). | Média: as lógicas precisam ser robustas a isso. |
| **P5** | ⚠️ **Armadilha A2 — `Data` atrasado e cast forçado.** No primeiro `Update` de uma lógica nova, ela recebe o `Data` da decisão **anterior** (comportamento vanilla, §1.3). Se a decisão anterior for vanilla com `Data` de outro tipo, `(CustomLayer.ActionData)data` lança `InvalidCastException` (`Internal/CustomLogicWrapper.cs:20`). A exceção acontece **antes** de a nova decisão ser gravada (`Patches/BotAgentUpdatePatch.cs:58-61`), então o próximo frame repetiria o mesmo caminho: **o bot poderia ficar travado**, com as exceções engolidas (§1.1). | Leitura do fluxo. Depende de quais decisões vanilla carregam `Data` não nulo. ~~HIPÓTESE~~ **confirmado no EFT núcleo** (ver P5+). | Potencialmente alta, se ocorrer. |
| P5+ | **Atualização 2026-11-01 (EFT núcleo, X-01):** o cast forçado está confirmado no código. As camadas vanilla que entregam `Data` não nulo são: `GClass39` (`GClass29`, ponto de flanco), `GClass41` (`GClass27`/`GClass28` de mira e `GClass31` de cobertura), `GClass159` (`GClass31`) e dez camadas com `GClass30` (ponto de `goToPoint`): `GClass62`, `GClass76`, `GClass80`, `GClass87`, `GClass96`, `GClass121`, `GClass142`, `GClass146`, `GClass161`, `GClass162` (levantamento por `new GClassNN(` no código). Se uma camada de mod ganhar no frame seguinte a uma dessas decisões, o primeiro `Update` da lógica recebe esse objeto e o cast falha. O SAIN remove várias dessas camadas vanilla, o que reduz o caso. | `GClass39.cs`, `GClass41.cs`, `GClass159.cs:179`; `Internal/CustomLogicWrapper.cs:20` | Média; **efeito em jogo ainda não observado.** |
| P6 | Desempate entre mods de mesma prioridade depende da ordem de registro. | §3.3 | Baixa: o Cortex deve usar prioridade exclusiva. |
| P7 | Reflection a cada frame em `BotBaseBrainUpdatePatch`. | §3.1 | Baixa (~µs/bot). |
| P8 | Exceções de camadas/lógicas somem do log (o BSG engole; o BigBrain só tem `try` em DEBUG). | §1.1, §3.1 | Média para depuração. |

---

## 7. Veredito: o Cortex deve usar o BigBrain ou ter um gestor próprio?

### 7.1 Os fatos que decidem
1. **O BigBrain não é o gargalo de CPU.** O custo extra dele é de microssegundos por bot. O custo real do cérebro está em (a) a BSG chamar o cérebro **de todos os bots em todo frame**, sem LOD (§1.1), e (b) os `IsActive()` e as lógicas que **cada mod** escreve (§1.3). Um gestor próprio que ainda use o pipeline da BSG não muda (a) nem (b).
2. **Os problemas reais do BigBrain (P1–P5) são contornáveis** sem abandoná-lo (§7.3).
3. **O LootingBots (que decidimos usar via interop) depende do BigBrain**, assim como QuestingBots, ORBIT e outros mods de bot que o usuário possa instalar. Mesmo que o Cortex não use o BigBrain, **ele continuará instalado**.
4. **Os patches de update do BigBrain substituem os métodos originais** (`return false`, §3.1/§3.2). Um gestor próprio do Cortex teria de patchear **os mesmos métodos** (`AICoreStrategyAbstractClass.Update`, `AICoreAgentClass.Update`). Dois prefixes que pulam o original no mesmo método **brigam entre si**: um anula o outro, dependendo da ordem do Harmony. Para evitar isso, o Cortex teria de (i) reimplementar a API do BigBrain para manter LootingBots e companhia funcionando, ou seja, virar um fork do BigBrain, ou (ii) abrir mão desses mods.

### 7.2 Opções
| Opção | Ganho | Custo / risco |
|---|---|---|
| **A. Usar o BigBrain "como os outros"** (várias camadas do Cortex registradas no BigBrain) | Simples e compatível | Herda P1–P5; o Cortex fica espalhado em várias camadas avaliadas pelo laço da BSG |
| **B. Gestor próprio, sem BigBrain** | Controle total, zero reflection | Conflito com o BigBrain, que continua instalado por causa do LootingBots (§7.1-4). Só funciona virando um fork do BigBrain e mantendo a API dele. Muito trabalho de manutenção para um ganho de µs. |
| **C. Híbrido: BigBrain só como "porta de entrada"** | Compatível **e** o Cortex controla tudo por dentro | Pequeno contorno para P1–P3 |

### 7.3 Veredito: **opção C** (manter o BigBrain como dependência, usado no mínimo)

**Como fica:**
1. O Cortex registra **uma única camada "hospedeira" por cérebro**, com prioridade **exclusiva e acima de todas**. Dentro dela roda o **gestor próprio do Cortex**: Squad Coordinator, time-slicing, LOD, máquina de estados e tokens. Para a BSG e para o BigBrain, o Cortex é só uma camada.
2. `IsActive()` da hospedeira é **O(1)**: lê um estado já calculado pelo gestor, nunca calcula nada. Como ela fica no topo, é a única camada cujo `IsActive` roda todo frame em bots controlados pelo Cortex.
3. As decisões viram **poucas lógicas reutilizáveis** (mover, atirar, curar…). Cada uma é instanciada uma vez por bot (§2.3), com `Action`/`ActionData` pré-alocados (Bloco 01, C6).
4. As camadas vanilla de combate são removidas **uma vez, no boot**, via `RemoveLayers`, com conjuntos simples de cérebro e papel.
5. **Contornos:**
   - **P1/P2 (vazamentos):** um patch pequeno de correção no Cortex que, no fim da raid (e/ou na morte do bot), remove de `BrainManager.ExcludedLayers` as entradas de bots mortos. Também vale **propor a correção ao autor do BigBrain (DrakiaXYZ)**, porque o problema afeta todo o ecossistema. ⚠️ O tamanho real do P1 precisa ser medido antes (spt-memory-leak-analysis).
   - **P3:** o Cortex mantém o próprio registro de bots e se inscreve em `OnPlayerDeadOrUnspawn` para liberar estado.
   - **P4:** as lógicas do Cortex tratam `Start`/`Stop` como **idempotentes** e não dependem deles para inicializar estado crítico.
   - **P5:** as decisões vanilla que carregam `Data` estão listadas na linha P5+ (§6), confirmadas em 2026-11-01. Se houver risco, as lógicas do Cortex leem o `Data` com `as` em vez de usar o cast do wrapper. Isso exige que o Cortex receba o `Data` cru; ⚠️ a viabilidade será avaliada na spec técnica.
   - **P8:** a hospedeira do Cortex embrulha o próprio código em `try/catch` com log (limitado por taxa).

**O que mudaria esse veredito (revisar no EFT núcleo e no SAIN):**
- Se a medição mostrar que o **pipeline da BSG em si** (agente + estratégia + nós em todo frame) é caro demais e precisa ser **pulado** para bots distantes (LOD real), o Cortex precisará de um patch próprio **antes** do pipeline, por exemplo no `AICoreControllerClass.Update` ou no `BotsClass.UpdateByUnity`, para não atualizar bots em LOD baixo. Isso fica **acima** do BigBrain e não conflita com ele, então continua compatível com a opção C.
- Se o LootingBots (ou outro mod essencial) deixar de ser usado, a opção B volta a ser discutível.

---

## 8. Respostas às perguntas do Bloco 01
1. **Prioridade:** maior número = avaliado primeiro = vence (`List_0` decrescente). Em empate, mod vence vanilla. As prioridades vanilla por cérebro ficam para o EFT núcleo.
2. **Frequência:** `IsActive` de todas as camadas acima da ativa (mais a ativa) **todo frame**; `IsCurrentActionEnding` todo frame na camada ativa; `GetNextAction` só quando a decisão termina; `CustomLogic.Update` **todo frame** na lógica ativa. Tudo para **todo bot**, sem LOD.
3. **Instâncias:** a camada é criada uma vez por bot (no spawn); a lógica é criada uma vez por bot por tipo (lazy) e reutilizada.
4. **IDs 9000+:** sem colisão com `BotLogicDecision` (~92 valores).
5. **Nomes de cérebro e mapa papel → cérebro:** o mapa papel → classe está em `StandartBotBrain.Activate` (§1.2). Os `ShortName()` e as camadas de cada classe ficam para o EFT núcleo.

## 9. Perguntas para o EFT núcleo
1. `ShortName()` e lista de camadas (nome, ID, prioridade) de cada `BaseBrain` (`GClass3xx`).
2. Quais decisões vanilla carregam `Data` não nulo (P5)?
3. Quais camadas vanilla sobrescrevem `Dispose()`? Ao remover uma camada do `Dictionary_0`, ela deixa de receber `Dispose` (§5), o que pode deixar inscrições de eventos penduradas.
4. Quanto custa o `BotOwner.UpdateManual` (os subsistemas por bot) em comparação com o cérebro? É lá que mora o "monolito" citado na arquitetura.
5. `AICoreControllerClass.HashSet_1` cresce dentro da raid (§1.1)?

---

## Checklist de cobertura (bloco 02)

| Item do inventário | Coberto em |
|---|---|
| `Internal/BrainHelpers.cs` · `BrainHelpers` · `RemoveAllExcludedLayers` · `RemoveLayerForBot` ×2 · `RestoreLayerForBot` | §5 |
| `Internal/CustomLayerWrapper.cs` · `CustomLayerWrapper` · `_currentLogicId` · `Logger` · `customLayer` · `endAction` · `continueAction` · construtor · `GetDecision` · `Name` · `ShallUseNow` · `ShallEndCurrentDecision` · `Start` · `Stop` · `StopCurrentLogic` · `GetLogicInstance` · `CustomLayer` | §4.1 |
| `Internal/CustomLogicWrapper.cs` · `CustomLogicWrapper` · `customLogic` · construtor · `UpdateNodeByBrain` · `Start` · `Stop` · `CustomLogic` | §4.2 |
| `Patches/BotAgentUpdatePatch.cs` · `BotAgentUpdatePatch` · `GetTargetMethod` · `PatchPrefix` · alvo `AccessTools.Method(typeof(AICoreLogicAgentClass), "Update")` · `[PatchPrefix]` | §3.2 |
| `Patches/BotBaseBrainActivateLayerPatch.cs` · `BotBaseBrainActivateLayerPatch` · `_activeLayerListField` · `GetTargetMethod` · `PatchPrefix` · alvos `List_0` e método `(layer)` · `[PatchPrefix]` | §3.3 |
| `Patches/BotBaseBrainActivatePatch.cs` · `BotBaseBrainActivatePatch` · `_botOwnerField` · `_addLayerMethod` · `GetTargetMethod` · `PatchPrefix` · alvos `GetDeclaredFields`/`GetDeclaredMethods`/`Activate` · `[PatchPrefix]` | §2.1 |
| `Patches/BotBaseBrainUpdatePatch.cs` · `BotBaseBrainUpdatePatch` · `_activeLayerGetter` · `_activeLayerSetter` · `_activeLayerListField` · `_onLayerChangedToField` · `_ownerField` · `GetTargetMethod` · `PatchPrefix` · alvos `Owner`/`PropertyGetter`/`PropertySetter`/`Update` · `[PatchPrefix]` | §3.1 |
| `Patches/BotBrainCreateLogicNodePatch.cs` · `BotBrainCreateLogicNodePatch` · `GetTargetMethod` · `PatchPrefix` · alvo `GetDeclaredMethods(typeof(StandartBotBrain))` · `[PatchPrefix]` | §2.3 |
| `Patches/BotStandartBotBrainActivatePatch.cs` · `BotStandartBotBrainActivatePatch` · `GetTargetMethod` · `PatchPostfix` · alvo `AccessTools.Method(typeof(StandartBotBrain), "Activate")` · `[PatchPostfix]` | §2.2 |

### Arquivos do EFT lidos para este bloco (nível 2 — guiado pelos alvos de patch)
`AICoreStrategyAbstractClass-1.cs` (inteiro), `AICoreAgentClass-1.cs` (inteiro), `AICoreLayerClass-1.cs` (inteiro), `AICoreControllerClass.cs` (inteiro), `BaseBrain.cs` (inteiro), `StandartBotBrain.cs` (inteiro), `BotNodeAbstractClass.cs`, `GClass176-1.cs`, `GClass177-1.cs`, `GClass200-1.cs` (inteiros), `GClass32.cs` (linhas 160-307), `BaseLogicLayerSimpleAbstractClass.cs` (linhas 1-140), `BotLogicDecision.cs`, `BotsClass.cs` (linhas 265-300), `EFT/BotsController.cs` (linhas 260-312, 657), `EFT/BaseLocalGame-1.cs` (linhas 429-436, 529-531), `EFT/AbstractGame.cs:14`. Também `BepInEx.Logging.Logger.CreateLogSource` (ilspycmd no `BepInEx.dll` instalado).
