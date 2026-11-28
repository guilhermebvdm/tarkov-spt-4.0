---
title: EFT núcleo — N06c — Caminhos
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: 2026-10-28
authors: [Saraiva, Claude]
status: aprovado
executor: Claude
---

# EFT núcleo — N06c — Caminhos

> Caminhos relativos a `references/eft-decompiled/Assembly-CSharp/`. Chamadas, campos e patches confirmados com `scripts/il-index`. Inventário: [`N06c-inventario-membros.md`](N06c-inventario-membros.md) (7 arquivos, lista em [`N06c-lista-arquivos.txt`](N06c-lista-arquivos.txt)).
> Terceira parte do N06. Complementa o [N05a](N05a-movimento-giro-portas.md) (o `BotMover` que **segue** o caminho, a inércia, o regrude no NavMesh e as portas): aqui está **como o caminho é calculado e guardado**. Entraram, fora do escopo original, `PathControllerClass` (trazido do N05a), `BotCurrentPathAbstractClass`, `GClass550`, `GClass551`, `GClass546` e `GClass371`. Ficam para o catálogo: `AICoversData`/`AICorePointHolder` (a malha de pontos-núcleo), `GClass552`, `GClass553`, `GClass554` (alvos e histórico de depuração), `GClass236` (quem assina as esquinas, §3).

## Resumo em linguagem simples

**Calcular o caminho** (`BotPathFinderClass`):
1. Primeiro tenta o caminho direto pelo NavMesh da Unity (`NavMesh.CalculatePath`, síncrono, na thread principal).
2. Se falha, usa uma **rede de pontos-núcleo** do mapa (pontos grandes ligados entre si): vai até o ponto de cobertura mais perto que tem caminho, de lá ao ponto-núcleo, atravessa a rede até o ponto-núcleo do destino e desce até o destino. Cada pedaço é outro `CalculatePath`.
3. A travessia da rede é uma **busca em profundidade** (até 20 saltos) que pega o **primeiro** caminho que acha, **não o mais curto**.
4. Se nada dá certo: **teletransporta o bot** (para o ponto de cobertura mais perto, em alguns casos) ou desiste.
- No pior caso, um único pedido percorre **todos os pontos-núcleo do mapa** tentando um `CalculatePath` em cada um, tudo no mesmo frame.

**Guardar e seguir o caminho** (`PathControllerClass` + `BotCurrentPathAbstractClass`): o caminho vira uma lista de esquinas; o `BotMover` (N05a) avança esquina por esquina. Pedir o mesmo destino de novo não recalcula (`IsSameWay`). Há também um **desvio de perigo**: quando um perigo cruza o caminho (área de perigo, mina), calcula dois desvios, um pela esquerda e um pela direita a 5 m do perigo, e escolhe o mais curto que passa longe.

**Achados principais:**
- ⚠️ **Picos de pathfinding síncrono:** o caminho direto já custa um `CalculatePath` e uma alocação de `NavMeshPath`; o plano B pode encadear dezenas (um por ponto-núcleo) no mesmo frame. Com muitos bots repensando ao mesmo tempo (ex.: todos reagindo a um tiro), isso pesa. Alvo claro para cache e para escalonar pedidos por frame.
- **Teleporte como último recurso:** sem caminho e com "precisa chegar", o bot é teletransportado para o ponto mais próximo; depois de 5 falhas do caminho completo, também (este segundo é raro: o aviso de falha é limitado a 1 a cada 5 s para todos os bots juntos). É uma das fontes de "bot que apareceu do nada".
- **O Waypoints troca o `FindPath`:** aceita caminho **parcial** como sucesso (o vanilla exige completo). Na prática, com Waypoints o bot anda até onde dá em vez de cair no plano B ou no teleporte. Conferir no bloco do Waypoints.
- **Defeitos:** no desvio de perigo, duas condições são impossíveis (`status == Completo && status != Completo`), então quando só um lado tem caminho **não há desvio**; o aviso de "mudou de esquina" é **apagado logo depois de ligado** e quase nunca dispara; `FindPointFarThan` soma a distância do bot a cada esquina (não a distância ao longo do caminho); várias strings de log montadas e descartadas.
- O SAIN faz patch no `method_0` (deitar/levantar antes de andar).

---

## 1. `BotPathFinderClass` — calcular o caminho
Alias comunitário: `BotPathFinderCorePoints`. Um por estado do mover (N05a C9: normal e porta).
- **Estado:** `BotMover_0` e `BotMover_1` (o mover), `PathControllerClass` (o seguidor, §2), `AicoversData_0` (a malha), `SlowAtTheEnd`/`Bool_0` (desacelerar no fim; lido pelo `BotMover.method_16`), `Gclass546_0` (coletor de erros, §4), contadores `Int_2` (falhas do caminho completo), `Int_3` (falhas fora do NavMesh), `Int_4` (logs restantes, 5), constantes `Int_0` (5) e `Int_1` (10), `Float_0` (**estático**: última hora de log de erro, compartilhado por todos os bots), depuração `StartsFromDebug` e `StartsDiffDebug`. Construtor `BotPathFinderClass`.
- `GoToPosition(IAICorePointLink, …)` (`:501-535`, chamado por `BotMover.GoToPoint(CustomNavigationPoint)`): mesmo caminho → nada; `method_0`; escolhe o início (posição se está no NavMesh, senão o ponto fantasma do mover); `CalculatePathFull` até o ponto; entrega ao seguidor (`GoToByWay`).
- `GoToPosition(Vector3, …)` (`:537-569`, do `BotMover.GoToPoint`, `CurrentStateGoToPoint` e da máquina de estados `GClass548`): mesmo caminho e sem `force` → nada; com `slowCalcUsingNativeNavMesh`, um `CalculatePath` direto (aceita parcial); `method_0`; `CalculatePathFull`; falhou e `mustHaveWay` → **`Player.Teleport`** para `GetClosestPoint`.
- `method_0` (`:478-499`, **patch do SAIN** `CrawlPatch`): se deitado e o destino não está colado, levanta; se continua deitado, falha; avisa a arma estacionária e marca `SlowAtTheEnd`.
- `CalculatePathFull` até ponto de cobertura/núcleo (`:90-178`) e até posição (`:180-232`): direto; senão via ponto de cobertura com caminho (`GetClosestPointWithWay`) e rede de núcleos (`smethod_1`), juntando os pedaços com `LinkWays` (listas e arrays novos). O caminho até posição também **percorre todos os pontos-núcleo** procurando um com caminho até o destino (`:198-208`); o caminho até ponto, num caso de falha, **percorre todos os pontos-núcleo do grupo de conexão** tentando `FindPath` em cada um (`:109-126`). Sem saída → `NeedTeleport`, com três `Debug.LogError` interpolados.
- `FindPath` (`:458-468`, **patch do Waypoints** `FindPathPatch`): `new NavMeshPath()` + `NavMesh.CalculatePath`; vanilla exige `PathComplete`; o Waypoints aceita parcial. Também usado por `BotDeadBodyWork` e por um editor de Halloween.
- `GetClosestPoint` (`:262-298`): ponto de cobertura do mesmo grupo de conexão com caminho, no voxel e em anéis até 9 (um `FindPath` por candidato). `GetClosestPointWithWay` (`:300-378`): idem até 4 anéis, desiste depois de 10 tentativas e devolve o primeiro candidato **sem caminho**.
- `smethod_1` (`:380-409`): caminho entre dois pontos-núcleo: `smethod_2` acha a sequência e cada trecho vira um `FindPath`. `smethod_2` (`:411-438`): busca em profundidade por `smethod_4` (`:641-665`, recursiva, até 20 de profundidade) com `Struct15` (`hash`, `to`); devolve o **primeiro** caminho, não o mais curto.
- Falhas: `method_1` (`:571-582`, o callback de erro): **monta uma string e descarta**; depois de 5 falhas busca cobertura (`GetCoverPointMain`) e **teleporta** (sem checar nulo). `method_3` (`:588-627`, **sem chamador**): fora do NavMesh, depois de 10 tentativas, teleporta para o ponto mais perto. `smethod_3` (com `Struct16`: `errorCallback`, `from`, `coverFrom`, `coverTo`): no máximo a cada 5 s chama o callback e **monta outra string descartada**. Como `Float_0` é **estático**, essa janela de 5 s vale para **todos os bots juntos**: o contador de 5 falhas do `method_1` anda devagar e o teleporte por esse caminho é raro. `method_2`: vazio.
- `FindPathOfCoresTest` e `smethod_0`: teste de editor (desenho e log); **sem chamador** em jogo.

## 2. `PathControllerClass` — guardar o caminho
Alias comunitário: `BotPathController`. Um por estado do mover.
- **Estado:** `CurPath`/`BotCurrentPathAbstractClass_1` (atual) e `BotCurrentPathAbstractClass` (anterior); `HavePath`; `TargetPoint`; `Vector3_0` (último destino, `LastDestination`); `Vector3_1`/`PrevCorner` e `Vector3_2`/`CurrentCornerPoint`; `PlayerRemainingDist`/`Float_0`; `LastPathSetTime`/`Float_1`; `LastEndPathTime`/`Float_2`; `StopPos`; `Float_3` (25, sem uso), `Float_4` (5 m, raio do desvio), `Float_5` (1,44 = 1,2², distância mínima ao perigo no desvio); `NavMeshPath_0`, `NavMeshPath_1`, `NavMeshPath_2` (sem uso), `NavMeshPath_3`, `NavMeshPath_4` (**estáticos**, reaproveitados por todos os bots no desvio); `Gclass551_0` (histórico, §4); `String_0`/`PathStack` e `String_1`/`CallstackPathComeFrom` (depuração, nunca preenchidas aqui); `onPathCornerChanged` (escrito pelo `BotMover`, que recebe do `GClass236`); evento `OnWayChanged`/`action_0` (assinado pelo `BotMover`, `GClass494` e `GClass497`, N05a; e pelo `GClass474`, N06a). Construtor `PathControllerClass`.
- Setter de `CurPath` (`:192-224`): passa o `onPathCornerChanged` ao caminho novo, dispara `CurPathChanged` e, em seguida, **zera o callback no mesmo caminho** (`value` é o próprio caminho novo). ⚠️ O aviso de esquina só dispara uma vez, na troca de caminho; nunca a cada esquina.
- Definir caminho: `GoToByWay` (do `GoToPosition` e do `BotMover.GoToByWay`) e `SetPath` (via `GoToPointNoWay`, caminho de um ponto só) criam um `GClass550` e chamam `method_0` (troca, marca tempos, histórico, dispara `OnWayChanged`). `method_1` (fim do caminho): `Stop` + avisa o alvo.
- Seguir: `IncCornerIndex`, `CurrentCorner`, `IsLast`, `CheckShouldMove` (ainda longe do alvo além do `ReachDist`? senão `Stop`), `Stop` (marca terminado e limpa), `SetReachDist`, `IsSameWay` (duas sobrecargas; cada chamada **aloca um alvo** para comparar, §3), `GoToSamePoint` (sem chamador), `OnEndInteract` (ao terminar interação, refaz o caminho até o último destino).
- Consultas: `LastTargetPoint` (`:361-384`, ponto a uma fração do caminho, por soma de distâncias **ao quadrado**; com `smethod_0` evita parar no mesmo ponto de patrulha de um colega), `GetWayPoints` (array novo), `GetCornersFromIndex` (lista nova), `IsPointOnCurrentWay`, `FindPointFarThan` (`:726-755`: ⚠️ soma a distância **do bot** a cada esquina, não ao longo do caminho; acha o ponto "mais longe que X" cedo demais).
- **Desvio de perigo** `TryReplacePathAround` (`:515-600`, do `BotMover.TryRelacePathAround` ← `BotAvoidDangerPlaces`, `BotBewarePlantedMine`): acha a primeira esquina depois do perigo; calcula dois `CalculatePath` até pontos a 5 m à esquerda e à direita do perigo; `method_3` liga cada lado ao resto e escolhe; `TryRuildbuildWay` emenda as esquinas restantes; `method_4` junta duas listas. A medida de "passa longe" usa a closure `Class249` (`centerAvoid`, `subAvoids`, `method_0` para um perigo, `method_1` para vários). Chama funções de desenho de depuração (`DebugPoint`, `DebugDrawArc`, `DebugDrawWay`) em todo desvio.
- ⚠️ `method_3` (`:602-681`): os dois primeiros testes (`p1.status == PathComplete && p1.status != PathComplete`, idem `p2`) **nunca são verdadeiros**. Intenção provável: "só o lado 1 tem caminho" e "só o lado 2 tem caminho". Resultado: com um lado bloqueado, **não desvia**.
- `method_2` (valida caminho com segmento vertical e loga): **sem chamador**. `ReturnToNavExtra`: vazio. `DrawSelectedGizmosWay`, `DrawSelectedGizmosLastWay`, `DebugDrawLastWay`: desenho.

## 3. `BotCurrentPathAbstractClass` e `GClass550` — o caminho em si
- **`BotCurrentPathAbstractClass`** (alias `AbstractBotPath`): `Vector3_0` (as esquinas), `Vector3_1` (o início), `Int_0`/`CurIndex`, `Length`, `ReachDist`/`Float_0` (0,5 m por padrão), `onPathCornerChanged`, `TargetPoint` (abstrato), `DebugInfo` ("TODO"). Construtor `BotCurrentPathAbstractClass`. `SetReachDist`, `GetPoint`, `CurrentCorner`, `LastCorner`, `IsLast`, `IncCornerIndex` (avança e dispara o aviso; no fim, `Complete`), `CurPathChanged`, `CheckIsFinished` (perto do alvo e não acima de 0,4 m → `Complete`), `IsPointOnWay` (via `GClass369`), `GetCornersFromIndex` (lista nova), `GetReturnPoint` (**sem chamador**). Abstratos: `DrawSelectedGizmosWay`, `DrawDebugWay`, `Complete`, `IsSame` (duas sobrecargas).
- **`GClass550`** (alias `VectorTargetBotPath`, o único caminho concreto aqui): construtor `GClass550` cria o alvo `Gclass554_0` na última esquina e guarda o callback `Action_0`; `TargetPoint`; `Complete` (uma vez só, `Bool_0`); `IsSame` (duas sobrecargas) **aloca um alvo novo** (`GClass554` ou `GClass553`) a cada comparação; `DrawSelectedGizmosWay` e `DrawDebugWay` (desenho); `DebugInfo` (texto, sem uso).

## 4. `GClass551`, `GClass546` e `GClass371` — apoio
- **`GClass551`** (alias `DebugPathController`): `MaxCount` (10), `_curIndex`, `Elements`, `Gclass552_0`; `AddWay` e `DrawLastWay` **vazios** na build. Sem custo além da chamada.
- **`GClass546`** (alias `BotMoverLogicCollector`): `_collectedErrors`, `AddLog` (guarda texto), `ClearAndPrint` (monta e limpa, sem imprimir). Só o `method_3` (sem chamador) usa.
- **`GClass371`** (alias `NavMeshPathExtension`): `CalculatePathLength` (duas sobrecargas: de `NavMeshPath` e de esquinas; usado no desvio), `DrawPathGizmo` e `DrawPathDebug` (desenho).

---

## 5. Patches de mods nesta área

| Alvo | Mod | Patch |
|---|---|---|
| `BotPathFinderClass.FindPath` | Waypoints (DrakiaXYZ) | `FindPathPatch` (prefix, substitui: aceita caminho **parcial**) |
| `BotPathFinderClass.method_0` | SAIN | `CrawlPatch` (prefix, pode pular: decide levantar antes de andar) |

---

## 6. Conclusões do bloco para o Cortex

| # | Conclusão | Uso |
|---|---|---|
| C1 | Pathfinding **síncrono na thread principal**, um `NavMeshPath` novo por pedido; plano B encadeia até dezenas de `CalculatePath` (um por ponto-núcleo) no mesmo frame. | Orçamento de pathfinding por frame (fila de pedidos, N por frame), cache de caminho por destino/ponto, reaproveitar `NavMeshPath`. Pilar 2 das diretrizes. |
| C2 | Rede de pontos-núcleo atravessada por busca em profundidade: **primeiro caminho achado**, não o mais curto. | Para movimento tático, o Cortex pode usar A* na rede de núcleos (ou no grafo de cobertura do N06b) e pesar exposição, não só distância. |
| C3 | **Teleporte** quando não há caminho (com "precisa chegar") ou depois de 5 falhas. | Medir quantos teleportes acontecem por raid; no Cortex, preferir "andar até onde dá" e reportar o erro. |
| C4 | O Waypoints aceita caminho parcial no `FindPath`. | Conferir no bloco do Waypoints se isso reduz teleportes e o plano B. A política "parcial é sucesso" provavelmente vale para o Cortex. |
| C5 | Desvio de perigo existe (5 m para os lados), mas **não funciona quando só um lado tem caminho** (condições impossíveis). | Base para "contornar área exposta". Corrigir as condições se for reaproveitado. |
| C6 | O aviso de troca de esquina é zerado no setter e quase nunca dispara. | Quem precisa saber da esquina (olhar para a próxima porta, checar canto) não pode contar com esse evento; o Cortex deve ler o índice da esquina direto. |
| C7 | Alocações por pedido: `NavMeshPath`, arrays de esquinas, `LinkWays`, listas em `GetCornersFromIndex`/`GetWayPoints`, alvo em `IsSame`, strings descartadas em `method_1`/`smethod_3`. | Pool e remoção das strings mortas. |
| C8 | Código morto: `method_3`, `method_2` dos dois arquivos, `FindPathOfCoresTest`, `smethod_0` do buscador, `GoToSamePoint`, `GetReturnPoint`, `ReturnToNavExtra`, `GClass551.AddWay`, `NavMeshPath_2`, `Float_3`. | Inventário de corte. |

## 7. Pendências para os próximos blocos
1. **N06d:** `BotAvoidDangerPlaces` e `BotBewarePlantedMine` (usam o desvio), `BotRun` (corrida e zigue-zague), `BotLay`, `BotSearchData`, `BotMoveToEnemyData`, `BotDangerArea`, `BotDangerPointsData`, `BotBewareGrenade`.
2. **Waypoints:** o `FindPathPatch` (parcial como sucesso) e o NavMesh personalizado do mod.
3. **SAIN:** o `CrawlPatch`.
4. **Catálogo:** `AICoversData`, `AICorePointHolder`/`AICorePoint` (a rede de núcleos), `GClass236` (o único que assina as esquinas), `GClass552`, `GClass553`, `GClass554`.
5. **Em jogo:** contar `CalculatePath` por frame (pico) e teleportes por raid, com e sem Waypoints.

## 8. Nota de descoberta — bots atravessando portas e enroscando (relato do usuário, 2026-10-28)
Sem item de backlog (regra da reanálise). Junta o N05a §8 (`BotDoorOpener`) com o que foi conferido agora.
1. **O NavMesh trata porta fechada como passagem livre.** `NavMeshDoorLink` (`NavMeshDoorLink.cs`) tem três "cortadores": `Carver_Opened` e `Carver_Breached` recortam a **folha aberta** (normal ou arrombada); `Carver_Closed` recortaria o vão, mas só é ligado por `SetAllCarvers` (editor). Em jogo, todo caminho passa pela porta fechada e cabe ao `BotDoorOpener` abri-la.
2. **O abridor só roda se o nó ativo chamar.** `UpdateDoorInteractionStatus` é chamado por **6 nós vanilla** (`GClass191`, `GClass200`, `GClass281`, `GClass286`, `GClass287`, `GClass304`) e por 2 ações do MoreBots; os demais nós e camadas de mods não chamam. Além disso, só detecta porta a menos de 2 m, na mesma altura (±0,6 m), registrada no voxel atual, e quando o segmento **bot → esquina atual** cruza o vão (`method_10`, `:791-865`). Fora disso, o bot anda até a porta fechada, o corpo para na colisão e o mover tenta regrudar; no `superFail` **teleporta um passo à frente no caminho** (N05a §2.4), que pode ser **do outro lado da porta**. Hipótese forte para "atravessou como se não houvesse porta". **Medir:** registrar teleportes do mover com a distância à porta mais próxima.
3. **Atravessar no começo da animação:** o vanilla **nunca** desliga a colisão com a porta (`MovementContext.IgnoreInteractionCollision` só é chamado com `null` na saída dos estados de porta, `DoorInteractionStateClass.cs:100`, `BreachDoorStateClass.cs:32`). Quem desliga é o **SAIN** (`DoorOpener.TryInteractWithDoor`: ignora o colisor da porta por 1 s, 1,25 s se a porta abre para o bot) e o **ORBIT** (`MovementSystem.OpenDoor`). Nessa janela o bot passa pela folha ainda fechando o vão. O vanilla, por sua vez, pausa o movimento por tempo fixo (`WAIT_DOOR_OPEN_SEC` = 2,5 s), sem olhar o ângulo da porta.
4. **Enroscar em porta que abre para o lado dele:** (a) o ponto de interação (`WorldInteractiveObject.GetInteractionPosition`, `:808-821`) fica em frente à maçaneta, do lado do bot, a `LockDistance`, **sem considerar para que lado a folha abre**: em porta "de puxar" o bot fica dentro do arco da folha; (b) depois de aberta, a folha só é recortada no NavMesh quando **nenhum bot está a menos de 2 m** do vão (`NavMeshDoorLink.method_1`, `:351-370`, checado 1 vez por segundo); o caminho refeito logo após abrir (`OnEndInteract`) ignora a folha e passa por ela. Não existe código de "dar um passo para trás".
- **Caminhos de correção a avaliar no fim da reanálise:** tratar portas no mover do Cortex (independente do nó ativo), varrendo as **próximas esquinas** do caminho contra os vãos; escolher o ponto de interação pelo lado de abertura (porta de puxar: ficar fora do arco ou recuar 1 a 2 m ao começar a abrir); esperar pelo **ângulo** da porta (`Door.CurrentAngle`) e não por tempo fixo; não desligar colisão (ou só depois de aberta); depois de abrir, passar primeiro por um ponto no meio do vão; perto de porta, **trocar o teleporte por recuo e nova tentativa**. Confirmar em jogo como a folha interage com o `CharacterController` (empurra, atravessa ou trava).

## Checklist de cobertura (N06c)
Conferida com `checar_cobertura.py` contra [`N06c-inventario-membros.md`](N06c-inventario-membros.md), por seção de tipo, com a checagem de frases-padrão.
