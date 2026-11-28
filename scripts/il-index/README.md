# il-index — quem chama quem, lido do IL das DLLs

Ferramenta de linha de comando que lê o **IL compilado** das DLLs .NET (Assembly-CSharp do EFT + DLLs de mods) com Mono.Cecil e responde perguntas **exatas** de chamada: cada `call`/`callvirt`/`newobj`/`ldftn` no IL aponta para o método certo, sem a ambiguidade de nome que o grafo do graphify tem.

**Complementa o grafo, não o substitui:**

| Pergunta | Ferramenta |
|---|---|
| "Que sistema é este? Onde fica? Quem são os hubs?" (orientação, comunidades) | grafo — `references/graphs/` + skill `graph-code-navigation` |
| "Quem chama `X::Update`?" / "O que `X` chama?" com nomes repetidos (`Update`, `ManualUpdate`, `method_N`) | **il-index** |
| Todas as sobrescritas de um virtual/abstrato (AP-03) | **il-index** `overrides` |
| Quem escreve/lê um campo, quem faz `+=` num evento sem `-=` | **il-index** `field` / `events` |
| O que um mod usa do EFT (superfície de dependência) | **il-index** `cross` |
| Quais mods patcheiam o método X? Quem pode pular o original? | **il-index** `patches` |
| Ler só o método, com a citação pronta | **il-index** `source` / `--src` → depois `Read` com offset no trecho |
| Assinatura, fórmula, linha exata | `Read` no `.cs` decompilado (o il-index aponta, a leitura prova) |

Exemplo do problema: `EFT.BotOwner.UpdateManual` chama 27 subsistemas; o grafo mostra 10 e não mostra o chamador. O il-index devolve os 27 e o chamador `BotsClass::UpdateByUnity`.

## Uso

```bash
bash scripts/il-index.sh <consulta> [args] [opções]            # recomendado (roda o exe já compilado)
dotnet run --project scripts/il-index -c Release -- <consulta>  # equivalente, ~1-2 s a mais por chamada
bash scripts/il-index.sh --help
```

- Pré-requisito: .NET SDK 9. O wrapper compila sozinho na 1ª vez (e de novo quando algum `.cs` muda) em `scripts/il-index/bin/tool/`.
- **Caminho do jogo:** `--game <path>` > `$SPT_PATH` > `.spt-path` da raiz > `D:/SPT` (mesma precedência do `/compile-mod`). Ex.: `--game "E:/Tarkov Red Line - SERVER TEST"`.
- **Somente leitura:** as DLLs são lidas para memória e o arquivo é liberado; nada é escrito na instalação do jogo.
- **Cache:** 1ª execução indexa (~3 s para o conjunto padrão) e grava `scripts/il-index/.cache/<dll>-<hash do caminho>.idx` (gitignored). Chave = caminho + tamanho + mtime da DLL: atualizar o jogo/mod reindexa só aquela DLL. Consultas seguintes: ~250 ms. `--rebuild` força reindexar. O `patches` tem cache próprio (`.patches.json` por DLL), chaveado também pelo Assembly-CSharp, porque os alvos são resolvidos contra ele.

### DLLs indexadas

Padrão: `eft` (Assembly-CSharp) + `sain`, `bigbrain`, `orbit`, `untar`, `morebots`, `icm`. Referências entre assemblies são resolvidas em `EscapeFromTarkov_Data/Managed`, `BepInEx/core` e todas as pastas de `BepInEx/plugins`, então os nomes completos e o assembly de cada método chamado são os reais.

- `--asm a,b` substitui o conjunto; `--add a,b` acrescenta. Aceita alias (`eft sain bigbrain orbit untar morebots icm fika`), `all-plugins`, nome de DLL (procurado em `BepInEx/plugins/**`, ex. `--add Fika.Core`) ou caminho.
- DLL que não existe na instalação vira aviso e é pulada.

## Consultas

Formato do alvo: `Tipo::Membro`. Tipo completo (`EFT.BotOwner`) ou curto (`BotOwner`); aninhado como `Outer/Inner` ou `Outer+Inner`; a aridade `` `1 `` é opcional. Para escolher uma sobrecarga, acrescente os parâmetros em nome curto: `Foo::Bar(Int32,String)`. Nada encontrado → a ferramenta lista os tipos que têm um membro com aquele nome (ou use `find`).

Saída: uma linha por resultado — `tipo-de-instrução  Tipo::Metodo(params)  [assembly]` + anotações (`x3` = ocorrências, `via <instância genérica>`, `{lambda ...}`).

### `callers <Tipo::Metodo>` — quem chama

```
$ bash scripts/il-index.sh callers EFT.BotOwner::UpdateManual --depth 3
callers of EFT.BotOwner::UpdateManual()  [Assembly-CSharp]
  callvirt  BotsClass::UpdateByUnity()  [Assembly-CSharp]
    callvirt  EFT.BotsController::method_0()  [Assembly-CSharp]
      ldftn     EFT.BotsController::Init(IBotGame,...)  [Assembly-CSharp]
```

Inclui `call`, `callvirt`, `newobj` (construtor), `ldftn`/`ldvirtftn` (o método vira delegate ali — é **registro** de callback, não chamada direta). `--depth N` sobe a cadeia em árvore (cada nó expandido uma vez; repetidos marcados `(see above)`). `--virtual` também lista os chamadores das declarações base/interface que o método sobrescreve (ver limites).

### `callees <Tipo::Metodo>` — o que chama

```
$ bash scripts/il-index.sh callees EFT.BotOwner::UpdateManual --name Update --no-accessors
callees of EFT.BotOwner::UpdateManual()  [Assembly-CSharp]  (27 distinct)
  callvirt  BotStandBy::Update()  [Assembly-CSharp]
  callvirt  LookSensor::ManualUpdate()  [Assembly-CSharp]
  ...
  callvirt  BotUnityEditorRunChecker::ManualLateUpdate()  [Assembly-CSharp]
```

Ordem do IL (ordem de execução no corpo). Sem filtros lista tudo, inclusive getters (`get_StandBy`) e chamadas de Unity/BCL. Os corpos de lambdas, funções locais e state machines (async/iterator) do método são **dobrados** nele e marcados `{lambda <Foo>b__3_0}` / `{iterator <Foo>d__47::MoveNext}`; a "fiação" do compilador (`<>c__DisplayClass`, builders async) é escondida. `--raw` mostra o IL cru, sem dobrar nem esconder.

### `overrides <Tipo::Metodo>` — todas as sobrescritas

```
$ bash scripts/il-index.sh overrides 'AICoreLayerClass`1::ShallUseNow'
overrides of AICoreLayerClass::ShallUseNow()  [Assembly-CSharp]  (abstract)  (120)
  Class100::ShallUseNow()  [Assembly-CSharp]  (virtual)
  GClass101::ShallUseNow()  [Assembly-CSharp]  (virtual)  (via GClass100)
  ...
  DrakiaXYZ.BigBrain.Internal.CustomLayerWrapper::ShallUseNow()  [DrakiaXYZ-BigBrain]  (virtual)
```

Transitivo (sobrescrita de sobrescrita aparece com `(via Base)`), entre assemblies, e inclui implementações de interface — também as feitas por **membro herdado** (`class LocalGame : BaseLocalGame<T>, IBotGame` usa `BaseLocalGame`1::add_UpdateByUnity` como `IBotGame::add_UpdateByUnity`). É a receita do **AP-03** (auditar todos os overrides antes de patchear um alvo virtual). Obs.: no IL do EFT vários genéricos ofuscados perdem o sufixo `` `1 `` (`AICoreLayerClass<T>` se chama `AICoreLayerClass`); a busca ignora a aridade quando necessário.

### `field <Tipo::campo>` — quem escreve e quem lê

```
$ bash scripts/il-index.sh field EFT.BotOwner::_botState
field EFT.BotOwner::_botState  [Assembly-CSharp]
  writes (stfld/stsfld): 1
    EFT.BotOwner::set_BotState(EBotState)  [Assembly-CSharp]
  reads (ldfld/ldsfld, & = ldflda): 4
    & EFT.BotOwner::method_6(EDamageType)  [Assembly-CSharp]
    ...
```

`&` = endereço do campo (`ldflda`: `ref`/`out`, `Interlocked`, struct mutável) — pode ser escrita indireta. Para propriedade auto-implementada, o campo é `<Nome>k__BackingField` (`find` ajuda).

### `events <Tipo::Evento>` — `+=` e `-=`

```
$ bash scripts/il-index.sh events EFT.Player::OnPlayerDeadOrUnspawn --in bigbrain
event EFT.Player::OnPlayerDeadOrUnspawn
  += add: 1
    DrakiaXYZ.BigBrain.Patches.BotStandartBotBrainActivatePatch::PatchPostfix(StandartBotBrain)  [DrakiaXYZ-BigBrain]  handler: ...PatchPostfix(...)  {lambda <PatchPostfix>b__1_0}
  -= remove: 0
  added but never removed (by handler, within the indexed DLLs): 1
```

Lista quem chama `add_Evento` / `remove_Evento` e o **handler** (o `ldftn` logo antes). A seção final cruza handlers inscritos que nunca são removidos em nenhuma DLL indexada — candidato a vazamento (ver skill `spt-memory-leak-analysis`). Lambda nunca é removível; handler `?` = delegate vindo de campo/variável (não rastreado).

**Declarações relacionadas (padrão):** o mesmo evento costuma ter mais de uma declaração — na classe, na interface por onde outro código se inscreve, numa base ou numa derivada. O `events` junta todas (overrides/implementações nos dois sentidos + mesmo nome e assinatura na hierarquia), recalcula o "never removed" sobre o conjunto e marca por qual declaração cada `+=`/`-=` passou. `--exact` volta a olhar só a declaração pedida.

```
$ bash scripts/il-index.sh events 'EFT.BaseLocalGame`1::UpdateByUnity'
event EFT.BaseLocalGame`1::UpdateByUnity
  related declarations (base / interface / derived / implementers): EFT.BaseLocalGame`1, IBotGame
  += add: 3
    ArtilleryServerProjectileClass::.ctor()  [Assembly-CSharp]  handler: ArtilleryServerProjectileClass::OnUpdate()
    EFT.BotsController::Init(...)  [Assembly-CSharp]  [via IBotGame::add_UpdateByUnity]  handler: EFT.BotsController::method_0()
    ServerShellingControllerClass::method_0(CancellationToken)  {async Struct17::MoveNext}  handler: ServerShellingControllerClass::OnUpdate()
  -= remove: 1
    EFT.BotsController::StopGettingInfo()  [Assembly-CSharp]  [via IBotGame::remove_UpdateByUnity]  handler: EFT.BotsController::method_0()
  added but never removed (...): 2          ← method_0 NÃO aparece: o -= via IBotGame equilibra
```

Com `--exact` o `BotsController` some (ele só conhece `IBotGame`) e o `method_0` não aparece nem como `+=` — exatamente o falso negativo que o padrão evita.

### `cross <assemblyA> <assemblyB>` — o que A usa de B

```
$ bash scripts/il-index.sh cross sain eft --ns EFT.BotOwner
SAIN -> Assembly-CSharp: 41 methods, 350 call sites
  EFT.BotOwner::get_AimingManager()  x14 from 12 method(s)
  ...
```

A tem de estar indexado; B pode ser qualquer assembly referenciado (`UnityEngine.CoreModule`, `0Harmony`...). Útil para medir o impacto de uma atualização do EFT num mod.

### `source <Tipo::Metodo>` — só o trecho do método, numerado

```
$ bash scripts/il-index.sh source 'DrakiaXYZ.BigBrain.Internal.BrainHelpers::RemoveLayerForBot(BotOwner,String)'
DrakiaXYZ.BigBrain.Internal.BrainHelpers::RemoveLayerForBot(BotOwner,String)  [DrakiaXYZ-BigBrain]
references/spt-bigbrain/Internal/BrainHelpers.cs:45-94
    45          internal static void RemoveLayerForBot(this BotOwner botOwner, string layerName)
    ...
```

Imprime a declaração inteira (do primeiro token depois dos atributos até a `}`/`;` final) com o caminho e o intervalo — a citação `arquivo:linha` já sai pronta e dá para ler um método de `Player.cs` (25 mil linhas) sem abrir o arquivo todo.

- **De onde vem o fonte** — [`sources.json`](sources.json) (assembly → pasta, relativa ao repo):
  - `Assembly-CSharp` → dump decompilado `references/eft-decompiled/Assembly-CSharp/` com o caminho **derivado do FQN** (pasta = namespace com pontos, `Nome-1.cs` para genéricos; o campo `path` do `types-index.json` quando diverge). Genéricos ofuscados sem `` `1 `` no IL (`AICoreLayerClass`) acham `AICoreLayerClass-1.cs`.
  - Mods → a pasta é varrida e o arquivo é o que **declara o tipo** (namespace certo primeiro; ignora `bin/obj/References/graphify-out`). `{active-fork}` = `mods/<mod>/.active-fork` → `modded/` → o maior `modded-V<N>` (hoje o ICM cai em `modded-V5`).
  - Sem mapeamento → aviso + alternativa `ilspycmd -t <FQN> "<dll>"`. Dump ausente → `bash scripts/decompile-eft.sh`.
- **Como acha o membro** — o arquivo é "mascarado" (strings, comentários e `#if` viram espaço), as chaves são casadas e a busca é feita só no corpo do tipo (aninhados `Outer/Inner` descem nível a nível). Cobre métodos, sobrecargas (pelos tipos dos parâmetros: `int`→`Int32`, `ref`→`&`, namespaces/`?` ignorados), `.ctor`/`.cctor` (sem construtor explícito → mostra a declaração do tipo e avisa), `get_/set_` → a propriedade inteira (indexador `this[...]`), `add_/remove_` → o evento, `op_*` → `operator`, implementação explícita (`IFoo.Bar`) e lambda/state machine → o **método de origem**.

**`--src`** (em `callers`, `callees`, `overrides`, `field`, `events`, `find`): acrescenta `@ arquivo:linha` (início do método) a cada resultado que tem fonte mapeado:

```
$ bash scripts/il-index.sh callers EFT.BotOwner::UpdateManual --src
callers of EFT.BotOwner::UpdateManual()  [Assembly-CSharp]  @ references/eft-decompiled/Assembly-CSharp/EFT/BotOwner.cs:1021
  callvirt  BotsClass::UpdateByUnity()  [Assembly-CSharp]  @ references/eft-decompiled/Assembly-CSharp/BotsClass.cs:272
```

### `patches` — mapa dos patches Harmony instalados

Varre **todas** as DLLs de `BepInEx/plugins/**` (não só o conjunto padrão; ~1 s na 1ª vez, depois cache) e lista, agrupado por método-alvo, quem patcheia o quê:

```
$ bash scripts/il-index.sh patches --in bigbrain
AICoreAgentClass::Update()  [Assembly-CSharp]  via AICoreAgentClass<BotLogicDecision>
  prefix [skip-original possible]        DrakiaXYZ-BigBrain  ...BotAgentUpdatePatch::PatchPrefix  [static]
AICoreStrategyAbstractClass::method_4(AICoreLayerClass<T>)  [Assembly-CSharp]  via AICoreStrategyAbstractClass<BotLogicDecision>
  prefix [skip-original possible]        DrakiaXYZ-BigBrain  ...BotBaseBrainActivateLayerPatch::PatchPrefix
      [dynamic, resolved: AccessTools.GetDeclaredMethods(typeof(BaseBrain).BaseType).Single(lambda: params=1, names=layer, types=AICoreLayerClass)]
...
conflicts - targets patched by 2+ mods: 1  (! = a prefix may skip the original)
  ! StandartBotBrain::Activate()  [Assembly-CSharp]  DrakiaXYZ-BigBrain (postfix) | MoreBotsPlugin (postfix) | spt-custom (prefix [skip-original possible], postfix)
```

- **O que detecta:** classes `ModulePatch` (SPT) — alvo pelo IL de `GetTargetMethod`, papéis por `[PatchPrefix]/[PatchPostfix]/[PatchTranspiler]/[PatchFinalizer]/[PatchILManipulator]`; classes `[HarmonyPatch(...)]` — argumentos do atributo (classe + método, `MethodType` getter/setter/ctor/enumerator) ou `TargetMethod()`, papéis por `[HarmonyPrefix]...` ou pelo nome (`Prefix`, `Postfix`...); chamadas manuais `harmony.Patch(original, prefix: new HarmonyMethod(...))`.
- **`skip-original possible`** = prefix que retorna `bool` (pode devolver `false` e pular o método original e os prefixes seguintes).
- **Alvo estático vs. dinâmico:** `[static]` = `typeof(X)` + nome. Quando o alvo é calculado em runtime, um avaliador simbólico percorre o IL (`typeof`, `ldstr`, `.BaseType`, `AccessTools.Method/DeclaredMethod/PropertyGetter/PropertySetter/Constructor/GetDeclaredMethods/FirstMethod/TypeByName/Inner/EnumeratorMoveNext`, `Type.GetMethod/GetProperty/GetConstructor(s)/GetMethods`, `.Single/.First(lambda)`). Se consegue provar o alvo → `[dynamic, resolved: <como>]`; se não → entra em **"dynamic targets NOT resolved"** com a **pista** (o que travou + tipos e strings usados), nunca um alvo inventado. Lambdas de filtro são lidos pelas constantes (`GetParameters().Length == N`, nomes de parâmetro/método, `typeof` dos parâmetros) e só resolvem se exatamente 1 método satisfaz tudo.
- **Conflitos:** alvos patchados por 2+ mods (assemblies), os com prefix que pode pular o original primeiro (`!`). Com `--in`, só os que envolvem aquele mod.
- Filtros: `--in <mod>` (alias, nome do assembly ou da DLL), `--target <Tipo::Metodo>`, `--ns <prefixo do tipo-alvo>`, `--conflicts` (só o resumo), `--limit`.

### `find <texto>` e `index`

- `find <texto>` — símbolos (métodos e campos) cujo id contém o texto, sem diferenciar maiúsculas; definidos primeiro.
- `index` — (re)constrói o cache e mostra contagens por DLL.

### Filtros (valem para todas as consultas, aplicados ao "outro lado": chamador, chamado, sobrescrita, acesso)

| Opção | Efeito |
|---|---|
| `--ns <prefixo>` | só tipos que começam com o prefixo (`--ns SAIN.Components`) |
| `--in <assembly>` | só resultados daquele assembly (nome ou alias) |
| `--name <texto>` | só membros cujo nome contém o texto |
| `--no-accessors` | esconde `get_*`/`set_*` |
| `--src` | acrescenta `@ arquivo:linha` a cada resultado |
| `--exact` | `events`: só a declaração pedida (sem juntar base/interface/derivadas) |
| `--limit N` | máx. de linhas (padrão 200; `0` = tudo) |
| `--time` | tempo de carga/consulta no stderr |

## Limites (o que o IL não mostra)

- **Chamada virtual aponta para a declaração base.** `callvirt` registra o método que o compilador viu (geralmente a base/interface), não a sobrescrita que roda. `callers Derivada::Foo` costuma vir vazio — use `overrides` para listar as implementações e `callers --virtual` (ou `callers Base::Foo`) para os pontos de chamada.
- **Delegates, eventos e reflection não têm destino no IL.** Quem *invoca* um `Action`/evento aparece como `Invoke` no tipo do delegate; o il-index mostra onde o método foi **registrado** (`ldftn`, `events`), não quando dispara. `AccessTools.Method("...")`, `Traverse` e `MethodInfo.Invoke` são strings para o call index — use Grep (para alvos de patch, `patches` já resolve o que dá).
- **Patches Harmony não são chamadas:** o EFT não chama o `Prefix/Postfix` do mod no IL — `callers` não os mostra. Use `patches --target <Tipo::Metodo>`.
- **`patches` — limites do avaliador:** percorre o IL em linha reta, **sem seguir desvios** (`if`/`?:`/`try`): alvo escolhido por condição vira "não resolvido" com a pista. Não modela valores vindos de outros métodos/campos preenchidos fora do `GetTargetMethod` (ex.: tipo do Fika guardado num campo estático), `Traverse`, `PatchAll` com atributos herdados, `CreateClassProcessor`, nem `TargetMethods()` (vários alvos → marcado). `AccessTools.Method` sem tipos de parâmetro com várias sobrecargas no mesmo nível → "ambiguous" (no jogo o Harmony também falharia ou escolheria pelo runtime). "not found on X" costuma ser patch **quebrado** para a versão instalada. Conflito = mesmo método-alvo; ordem de execução (`[HarmonyPriority]`, `before/after`) e se o prefix de fato retorna `false` não são avaliados — o `!` é "possível", confirme lendo o patch.
- **`source` — limites:** a linha só é exata se a DLL instalada foi compilada **daquele** fonte (mods: `original/` vs `modded*`; ICM resolvido por `{active-fork}`). O scanner é estrutural, não um compilador: `#if` com chaves desbalanceadas entre ramos, raw strings interpoladas exóticas ou sobrecargas que só diferem por genéricos aninhados podem confundir (a nota "overload picked by parameter count/ambiguous" avisa). Construtor implícito / propriedade auto mostram a declaração, não um corpo.
- **`events` — limpeza por atribuição:** um evento esvaziado de uma vez (`gdelegate_0 = null`, `action_0 = null` no backing field, como `BotEventHandler.Stop()`) não é um `-=`, então os handlers aparecem em "added but never removed" mesmo sendo limpos. Antes de concluir vazamento, confira com `field '<Tipo>::<backing field>'` quem escreve no campo do delegate.
- **`events` relacionado:** junta declarações pela relação de override/implementação e por mesmo nome+assinatura na hierarquia — um evento com **nome diferente** que repassa inscrições (`add { other.X += value; }`) não é seguido.
- **Origem de lambda por nome:** lambdas/funções locais são ligadas ao método de origem pelo nome gerado (`<Foo>b__N_M`); com sobrecargas de `Foo` liga à primeira. State machines (`<Foo>d__N`, inclusive as ofuscadas como `Struct538`) são ligadas pelo atributo `AsyncStateMachine`/`IteratorStateMachine`, exatas.
- **Sobrescritas com genéricos:** a comparação de assinatura trata parâmetros genéricos como curinga — raramente pode juntar sobrecargas genéricas diferentes.
- **Só o que está indexado:** um chamador numa DLL fora do conjunto não aparece (`--add` / `--asm all-plugins`).
- **Evidência:** como o grafo, o il-index **aponta**; a citação em spec/review continua sendo `arquivo.cs:linha` do decompilado/código do mod (hierarquia em `.agents/resources.md`).

## Estrutura

| Arquivo | Papel |
|---|---|
| `Program.cs` | CLI: opções, ajuda, despacho das consultas |
| `Inputs.cs` | caminho do jogo, conjunto de DLLs, resolver de assemblies, cache em disco |
| `Indexer.cs` | leitura com Mono.Cecil: arestas, acessos a campo, overrides, origem de código gerado |
| `IndexModel.cs` | formato do índice (binário, versionado por `AsmIndex.FormatVersion`) e grafo em memória |
| `Queries.cs` | as consultas e a formatação da saída |
| `Source.cs` | `source`/`--src`: mapa assembly → fonte, scanner C# (máscara de strings/comentários, chaves, sobrecargas) |
| `sources.json` | assembly → pasta de fonte (editar para mapear um mod novo) |
| `Patches.cs` | `patches`: varredura de ModulePatch/[HarmonyPatch]/Harmony.Patch, avaliador simbólico de `GetTargetMethod`, relatório e conflitos |

Mudou o que o indexador grava? Suba `AsmIndex.FormatVersion` — os caches antigos são descartados sozinhos. Mudou o scanner de patches? Suba `PatchScanner.Version`.
