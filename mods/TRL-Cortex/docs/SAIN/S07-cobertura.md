---
title: SAIN — S07 — Cobertura
mod: SAIN 4.4.3 (original)
date: 2026-11-01
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-01)
executor: Claude
---

# SAIN — S07 — Cobertura

> Fonte: `mods/SAIN/original` (caminhos relativos a essa pasta). Lista: [`S07-lista-arquivos.txt`](S07-lista-arquivos.txt). Inventário: [`S07-inventario-membros.md`](S07-inventario-membros.md) (10 arquivos, 2119 linhas, 15 tipos).
> Contexto vanilla: EFT núcleo [N06b](../EFT-NUCLEO/N06b-cobertura.md) (`CoverPointMaster`, pontos de cobertura gravados na cena). Waypoints: [W01 §3.2](../WAYPOINTS/W01-malha-caminho-ativacao.md) (pontos da cena sobre a malha nova) e as perguntas para depois.

## 1. Resumo em linguagem simples

- **O SAIN não usa os pontos de cobertura do jogo.** Ele gera os próprios, **na hora**, a partir da geometria da cena:
  1. a cada 4 s, pega todos os colisores numa caixa de 70 × 10 × 70 m em volta do bot;
  2. filtra por tamanho, com altura mínima de 0,75 m, e tira cercas, postes, placas e escadas;
  3. depois, **um colisor por frame**, procura um ponto da malha atrás dele, do lado oposto ao inimigo;
  4. confere 5 raios para ter certeza de que o colisor fica entre o ponto e o inimigo, que o ponto está a mais de 8 m do inimigo, que não há outro bot ali, e que o caminho até ele é **completo** e tem menos de 60 m;
  5. guarda até 5 pontos, ordenados pelo comprimento do caminho.
- **Consequência para o Waypoints:** como os pontos são achados com `SamplePosition` na malha **atual**, eles ficam sempre sobre a malha do Waypoints. O risco WO2 (ponto de cobertura fora da malha) **não existe no método do SAIN**, só nos pontos vanilla. **Responde em parte à pergunta 3 do Waypoints:** uma área andável maior dá mais lugares atrás de colisores, logo mais coberturas para o SAIN.
- **A busca roda sempre que o bot tem inimigo**, não só quando ele quer se cobrir: corrotina a 10 Hz mais um colisor por frame, com até um `CalculatePath` síncrono por frame por bot em combate. O BotMeter não vê nada disso: o gancho `sain_cover` mede `CoverFinderComponent.Update`, que só desenha a depuração (S02 §10).
- **Cobertura "descoberta":** tiros recebidos na cobertura somam pontos (dano, terceiro inimigo, pernas, atirador invisível). Com 3 ou mais, a cobertura fica "descoberta" por 2 s e o bot parte para a luta próxima (S03 §5).
- **Defeitos (nenhum corrigido no fork, salvo o 3):**
  1. **"Avançar para uma cobertura na direção do inimigo" escolhe uma cobertura atrás do bot.** O `FindPointInDirection` mede a direção da cobertura **para** o bot. No avanço até o inimigo (S03 §3.1), o bot vai para um ponto **mais longe** do inimigo, a mais de 3 m atrás dele. Junto com o defeito dos 40 m, é um forte candidato à passividade de "avançar".
  2. **A contagem de tiros na cobertura explode entre 40 e 120 de dano.** A interpolação devolve 40 a 120 em vez de 1 a 3: **um único tiro médio** descobre a cobertura na hora. Isso empurra o bot para a luta próxima (mais agressivo).
  3. **O teste "o caminho passa pelo inimigo" tinha a projeção errada**, e aceitava coberturas cujo caminho cruza o inimigo. O fork corrige.
- **Código morto:** duas classes antigas (`CoverPointClass`, `CoverPointBotDataClass`), o `SpottedCoverPoint` (só a constante de 2 s é usada) e uma função de atraso.

## 2. Busca — `CoverFinderComponent`

`SAIN/Components/CoverFinderComponent.cs:15-293`, um componente por bot, posto pelo `SAINCoverClass` (§4).
- `Init` (`:25-35`) liga ao bot (`Bot`) e assina:
  - ativo e em espera (`botEnabled`/`botInStandBy`, que desligam a busca);
  - o descarte do bot (`botDisposed`).
  
  `Dispose` (`:47-59`) e `OnDestroy` (`:258-262`) param e destroem.
- `ToggleCoverFinder`, `LookForCover` e `StopLooking` (`:77-105`) ligam e desligam a corrotina `_findCoverPointsCoroutine`. Desligar limpa `CoverPoints`.
- `FindCoverLoop` (`:110-216`), corrotina a cada 0,1 s (`FIND_COVER_INTERVAL`), só com alvo (`GoalEnemy`):
  1. a cada 4 s (`_nextGetCollidersTime`), `CoverData.OverlapBoxAndFilter` (§3.1): caixa de 35 × 5 × 35 m de meia-extensão no bot, máscara de malha alta + terreno sem grama, colisor entre `CoverMinHeight` e 30 m;
  2. `HandleLists` ordena por distância e corta além de 50 m;
  3. para cada colisor válido, **com um `yield return null` por colisor**: se já tem ponto, recheca quando `ShallUpdate` deixa (`RecheckCoverPoint`); senão, tenta criar (`CheckCreateNewCoverPoint`). Marca os ruins (`CoverData.IsBad`);
  4. para com 5 pontos (`max`) e ordena por caminho (`sort` → `OrderPointsByPathDist`, `:253-256`).
  
  `CurrentStatus`, `_totalChecked`, `log` e `_debugLogTimer` são de depuração.
- `Update` (`:38-45`): **só desenha a depuração**. É o método que o BotMeter mede como `sain_cover`.
- Configuração estática:
  - `PerformanceMode`, `CoverMinHeight` (0,75 m no preset), `CoverMinEnemyDist` (8 m), `CoverMinEnemyDistSqr` e `DebugCoverFinder`;
  - o construtor estático `CoverFinderComponent` assina `updateSettings` (`:279-292`) e carrega na hora.
- Membros de apoio: `CoverAnalyzer` (§3.2), `CoverData` (os colisores, §3.1).
- **Custo:** com um alvo, cada bot avalia **um colisor por frame**. Cada avaliação nova faz até 2 `SamplePosition`, 1 raio para baixo, 5 `Collider.Raycast`, 1 `OverlapSphere`, o laço pelos pontos dos colegas e **1 `NavMesh.CalculatePath` síncrono** (`PathData.CalcPath`, §3.4). A cada 4 s, um `OverlapBox` de 70 × 10 × 70 m (até 500 colisores).

## 3. Análise e dados (`SAIN/Classes/Coverfinder/`)

### 3.1 Colisores — `SainBotCoverData`, `SainBotColliderData` e `BotColliderQueryParams`

- `SainBotCoverData` (`SAIN/Classes/Coverfinder/SainBotCoverData.cs:6-174`):
  - `OverlapBoxAndFilter` (`:18-39`): `Physics.OverlapBoxNonAlloc` num vetor fixo de 500 (`PRELLOCATED_SIZE`, `_preAllocatedColliderArray`), zerado antes (`ClearColliderArray`);
  - `Filter` (`:101-142`): tamanho mínimo e máximo, e a lista de nomes proibidos (`_excludedColliderNames`: cercas, postes, placas, escadas, `:147-164`). O resultado entra em `ValidCollidersList`, sem repetir (`validCollidersHashSet`);
  - `HandleLists` (`:41-50`, `MIN_COLLIDERS` 30, `MAX_DISTANCE` 50 m): `UpdateColliderDistances` (`:52-67`), `SortCollidersByDistance` (`:88-91`) e `ClearCollidersOverDistance` (`:69-86`, só com mais de 30 colisores);
  - `CoverPoints` declarado sem uso.
- `SainBotColliderData` (`SAIN/Classes/Coverfinder/SainBotColliderData.cs:5-58`): `Collider`, o ponto de cobertura associado (`CoverPoint`) e `SqrMagnitude`. Os seis `operator ==`/`!=`, `Equals` e `GetHashCode` comparam pelo colisor.
- `BotColliderQueryParams` (`SainBotCoverData.cs:166-173`): `halfExtents`, `origin`, `mask`, `minColliderSize` e `maxColliderSize`.

### 3.2 Avaliar um colisor — `CoverAnalyzer`

`SAIN/Classes/Coverfinder/CoverAnalyzer.cs:10-314`.
- `CheckCreateNewCoverPoint` (`:12-36`) e `RecheckCoverPoint` (`:38-58`): `CheckColliderForCover`, depois `CheckPath`, depois cria ou move o ponto.
- `CheckColliderForCover` (`:104-137`):
  1. `FindNavMesh` (`:60-102`): ponto da malha a até 0,25 m atrás do colisor, do lado oposto ao inimigo, à distância da largura do colisor + 0,5 m. Tenta no pé, no meio da altura e, por último, com um raio para baixo;
  2. `checkDistToTarget` (`:150-153`): a mais de `CoverMinEnemyDist` do inimigo;
  3. `CheckCoverDirectionvsTargetDirection` (`:139-148`): não fica atrás do inimigo;
  4. `CheckLineOfSightToTarget` (`:292-313`): 5 raios de pontos aleatórios perto do topo do colisor (`RANDOM_SPHERE_RADIUS` 0,25, `RAY_MAX_DISTANCE` 3 m) **têm que bater no próprio colisor**, ou seja, o colisor está entre o ponto e o inimigo;
  5. `checkPositionVsOtherBots` (`:210-238`): nenhum jogador a 0,5 m (`checkIfPlayerCollidersNear`, `OverlapSphereNonAlloc` num vetor estático de 5, `_playerColliderArray`) e nenhum ponto de colega a 0,5 m (`isDistanceTooClose`, `DistanceToBotCoverThresh`, `distSqr`).
- `CheckPath` (`:155-174`):
  - exige caminho **completo** (`PathComplete`). Um caminho parcial descarta o ponto, então o SAIN já cumpre WO1 aqui;
  - comprimento ≤ `MaxCoverPathLength` (60 m);
  - o caminho não pode passar a menos de ~0,7 m do inimigo (`checkPathToEnemy`, `PATH_NODE_MIN_DIST_SQR`).
- ⚠️ **Defeito em `IsPositionNearLineSegment` (`:190-208`):**
  - `t = Dot(P − A, direção normalizada) / comprimento²` divide uma distância por um comprimento **ao quadrado**. Em segmentos longos, `t` fica perto de 0 e o "ponto mais próximo" vira o início do segmento;
  - o caso de segmento curto compara a distância **linear** com um limite ao quadrado.
  
  Resultado: **coberturas cujo caminho passa pelo inimigo são aceitas**, e o bot pode correr pela frente do inimigo para chegar à cobertura. O fork corrige (`AUD-04-01`, `AUD-04-02`).

### 3.3 O ponto — `CoverPoint`

`SAIN/Classes/Coverfinder/CoverPoint.cs:329-692`, por bot. O construtor `CoverPoint` recebe colisor, caminho e posição. `HardData` (`SAINHardCoverData`, S13) guarda id, altura e "valor" (soma das dimensões).
- Posição e proteção: `Position`, `updateDirAndPos` e a direção de proteção (do ponto para o colisor) em `CoverData`. `GetDistance`, `GetDistanceSqr` e `DistanceToBot`.
- Estado de distância:
  - `StraightDistanceStatus` (pela distância reta, atualizada a cada 0,25 s, `UpdateDist`, `_nextGetDistTime`) e `PathDistanceStatus` (pelo caminho): "na cobertura" a ≤ 1,25 m (fica até 1,5 m), perto ≤ 10, médio ≤ 20, longe;
  - `GetStraightDistanceStatus` e `checkStatus`, com `DIST_COVER_INCOVER`, `DIST_COVER_INCOVER_STAY`, `DIST_COVER_CLOSE` e `DIST_COVER_MID`.
- `ShallUpdate` (`:472-489`, `_lastCheckedProfileId`): recheca a cada 0,1 s ao trocar de alvo, 0,25 s se é a cobertura em uso, 1 s nos outros casos.
- "Descoberta" (`Spotted`, `checkSpotted`, `_hitsInCover`):
  - `GetHit` (`:502-552`) soma pontos por tiro recebido na cobertura: total; desconhecido; terceiro inimigo fora da direção de proteção; perna com atirador invisível; atirador invisível. `LastHitInCoverTime` guarda a hora;
  - descoberta com total ≥ 3, invisível ≥ 2, desconhecido ≥ 1, terceiro ≥ 1 ou pernas ≥ 2 (`SPOTTED_HITINCOVER_COUNT_TOTAL`, `SPOTTED_HITINCOVER_COUNT_CANTSEE`, `SPOTTED_HITINCOVER_COUNT_UNKNOWN`, `SPOTTED_HITINCOVER_COUNT_THIRDPARTY`, `SPOTTED_HITINCOVER_COUNT_LEGS`);
  - zera depois de 2 s (`ResetGetHit`).
- ⚠️ **Defeito em `calcHitCount` (`:647-667`):** entre 40 e 120 de dano (`HITINCOVER_MIN_DAMAGE`, `HITINCOVER_MAX_DAMAGE`), `Mathf.Lerp(min, max, …)` devolve **40 a 120** em vez de 1 a 3 (`HITINCOVER_DAMAGE_COEF`). Um único tiro de dano médio dá 40+ pontos e descobre a cobertura na hora. Só tiros fracos (≤ 40) e muito fortes (≥ 120, 3 pontos) seguem a regra.
- Também: `IsCurrent`, `BotInThisCover`, `RoundedPathLength`, `PathToPoint`, `CoverHeight`, `Collider`, `PathData`, `OnPositionUpdated` (sem ouvinte), `_count`, `Bot` e as constantes de atraso (`CHECKDIST_MAX_DIST`, `CHECKDIST_MIN_DIST`, `CHECKDIST_MAX_DELAY`, `CHECKDIST_MIN_DELAY`) da função `calcMagnitudeDelay` (`:669-687`), **sem uso**.

### 3.4 Dados de apoio — `CoverData`, `CoverHitCounts`, `PathData` e `SpottedCoverPoint`

- `CoverData` (`SAIN/Classes/Coverfinder/CoverData.cs:7-21`): `Position`, `TimeLastUpdated`, `ProtectionDirection`, `BotDistance`, `IsBad`, `PathLengthStatus`, `StraightLengthStatus`, `DirectionData` e `TimeSinceUpdated`.
- `CoverHitCounts` (`SAIN/Classes/Coverfinder/CoverHitCounts.cs:3-26`): `Spotted`, `TimeSpotted`, `TimeLastHit`, `Total`, `Unknown`, `ThirdParty`, `CantSee` e `Legs`, zerados por `Reset`.
- `PathData` (`SAIN/Classes/Coverfinder/PathData.cs:6-35`): `Path`, `PathLength`, `RoundedPathLength`, `TimeLastUpdated`. `CalcPath` (`:18-34`) é um **`NavMesh.CalculatePath` síncrono**; caminho incompleto vira comprimento infinito. Cada ponto novo cria um `PathData` e um `NavMeshPath`.
- `SpottedCoverPoint` (`SAIN/Classes/Coverfinder/SpottedCoverPoint.cs:5-26`): só a constante `SPOTTED_PERIOD` (2 s) é usada. `TooClose`, `CoverPoint`, `TimeCreated` e `ExpireTime` não têm uso: nada cria um `SpottedCoverPoint`.

### 3.5 Classes antigas sem uso — `CoverPointClass` e `CoverPointBotDataClass`

`SAIN/Classes/Coverfinder/CoverPoint.cs:14-327`. Primeira versão do ponto de cobertura, dividida em parte comum e parte por bot. **Nada as cria** (uma `grep` no mod só acha as declarações).
- `CoverPointClass`: construtor `CoverPointClass`, `OnPositionUpdated`, `Collider`, `ColliderPosition`, `Id`, `Height`, `Value`, `IsInUse`, `ProtectionDirection`, `TimeLastUpdated`, `_position` e `_count`.
- `CoverPointBotDataClass`:
  - construtor `CoverPointBotDataClass`, `CoverPoint`, `BotDistance`, `SetInUse`, `_straightDistStatus`, `_pathLengthStatus`, `LastHitInCoverTime`, `GetHit`, `ResetGetHit`, `PathData`, `_hitsInCover`, `CheckStatus`, `CheckSpotted`, `CalcHitCount` e `Bot`;
  - as mesmas constantes (`SPOTTED_HITINCOVER_COUNT_TOTAL`, `SPOTTED_HITINCOVER_COUNT_THIRDPARTY`, `SPOTTED_HITINCOVER_COUNT_CANTSEE`, `SPOTTED_HITINCOVER_COUNT_LEGS`, `SPOTTED_HITINCOVER_COUNT_UNKNOWN`, `HITINCOVER_MAX_DAMAGE`, `HITINCOVER_MIN_DAMAGE`, `HITINCOVER_DAMAGE_COEF`, `DIST_COVER_INCOVER` 1 m, `DIST_COVER_INCOVER_STAY` 1,25 m, `DIST_COVER_CLOSE`, `DIST_COVER_MID`);
  - o mesmo defeito do `calcHitCount`.

## 4. A cobertura do bot — `SAINCoverClass`, `CoverFinderState` e `ECoverSeekingState`

`SAIN/Classes/Bot/SAINCoverClass.cs:14-480`. Tick "fora de espera". O construtor `SAINCoverClass` põe o `CoverFinder` (§2) no bot. `Init` e `Dispose` (`:324-337`, depuração em `_debugCoverObject`, `createDebug`).
- `CoverFinderState` (`:14-18`, `CurrentCoverFinderState`) e `ECoverSeekingState` (`:20-27`: nenhum, sem cobertura, indo, trocando, segurando; `CoverSeekingState`).
- `ManualUpdate` (`:74-83`) → `ActivateCoverFinder` (`:388-399`): **liga a busca sempre que há inimigo** e desliga sem inimigo.
- `UpdateCover` (`:180-249`), chamado pela ação de cobertura (S03 §3.4) com intervalo (`GetInterval`, `:251-266`, `_timeLastUpdate`: 0,05 s procurando, 1 s indo e andando, 0,5 s na cobertura):
  1. com cobertura em uso e boa, segura (`GoToCoverPoint` para ajustar);
  2. indo para uma (`CoverPoint_MovingTo`): pede ou corta a corrida e, ao chegar a "na cobertura", passa a usá-la (`CoverInUse`);
  3. sem destino, `FindCoverPoint` (`:87-111`): o primeiro ponto bom (`GetGoodCover`, `_coverPoints`) com caminho aceito pelo movimento;
  4. **sem ponto, luta próxima agressiva** (`AGGRESSIVE_NO_COVER` = `true`).
- Corrida até a cobertura (`CheckStartRun`, `:131-171`, `_shallSprint`, `SprintingToCover`):
  - corre se está fazendo uma autoação (curar, recarregar) ou contra atirador de elite;
  - senão, depois de 1,5 s × 0,66 a 1,33 (`OnStartMoveToCover`, `_runToCoverTime`, `_runToCoverTimeRandomMin`, `_runToCoverTimeRandomMax`, `_startRunCoverTimer`).
- `SetCoverSeekingState` (`:270-296`): ⚠️ o estado "trocar" lança `NotImplementedException` (`:279-280`); nada o pede hoje. `StopSeekingCover` zera.
- Descoberta na cobertura (`GetHit`, `:373-386`): repassa ao ponto. Se ele ficou descoberto, liga `SpottedInCover` por 2 s (`_spottedTime`) e dispara `OnSpottedInCover`. `LastHitInCoverTime` e `TimeSinceLastHitInCover`.
- `FindPointInDirection` (`:339-360`), usado só por `MoveToEngageAction` (`Layers/Combat/Solo/MoveToEngageAction.cs:56`):
  - ⚠️ **Defeito: `directionToPoint = botPosition − coverPosition`** (da cobertura para o bot);
  - com `Dot(…, direção do inimigo) > 0,5`, o teste aceita pontos **atrás do bot** em relação ao inimigo, a mais de 3 m;
  - o bot que "avança até o inimigo" (a até 40 m) **vai para uma cobertura mais longe dele**. O fork mantém.
- `TrySetProneConditional` (`:426-453`): deita se o preset deixa, se a posição pede (S08) e se o bot está numa autoação ou muito suprimido.
- `CheckLimbsForCover` e `CheckLimbForCover` (`:455-477`, `rayDistance` 3 m): um raio de cada braço e perna até a arma do inimigo. Se algum bate, o membro está protegido (usado na granada, S03 §3.6).
- `CheckMoveToCover` (`:315-322`) sem uso. `SortPointsByPathDist` repassa. `HasCover`, `CoverPoints` e `CoverFinder` são atalhos.

## 5. Diferenças do fork multithread

| Arquivo | Original | Fork | Origem | Veredito |
|---|---|---|---|---|
| `CoverAnalyzer.cs` (`IsPositionNearLineSegment`) | Projeção dividida pelo comprimento² e comparação linear × quadrado | Projeção canônica `Dot(P − A, V) / |V|²`; comparação ao quadrado | `AUD-04-01`, `AUD-04-02` | 🔧 Correção: coberturas cujo caminho cruza o inimigo passam a ser recusadas (menos coberturas, mas mais seguras) |
| `CoverAnalyzer.cs` (`CheckColliderForCover`) | Malha → distância → direção → 5 raios → colegas | Triagem geométrica antes de amostrar a malha; colegas antes dos 5 raios | `AUD-09-05` | ✅ Otimização (mesmo resultado, ordem mais barata). ⚠️ A triagem prévia aceita até `−0,2` de produto escalar e metade da distância mínima, só como filtro grosso; o teste final continua |
| `CoverAnalyzer.cs` (`checkIfPlayerCollidersNear`) | Zera o vetor e conta não-nulos | Usa o retorno do `OverlapSphereNonAlloc` | `AUD-04-02` | ✅ |
| `CoverFinderComponent.cs` | — | Limpa `CoverPoints` no `Dispose` | `AUD-10-02` | 🔧 defensiva |

O fork **não** corrige:
- o `FindPointInDirection` invertido;
- o `calcHitCount`;
- o `NotImplementedException`;
- a busca rodando com qualquer inimigo.

## 6. Respostas às perguntas do S07

1. **Pontos do jogo, gerados por raio, ou os dois?**
   - **Só gerados**, a partir dos colisores da cena e da malha atual. Os pontos vanilla (`CoverPointMaster`, N06b) não entram na escolha do SAIN.
   - Por isso a malha do Waypoints casa com eles (WO2 não se aplica).
   - E uma área andável maior dá mais candidatos (pergunta 3 do Waypoints). Mas a qualidade depende de haver colisor entre o ponto e o inimigo: o SAIN não procura dobras do terreno nem vegetação densa (a grama fica fora da máscara).
2. **Custo da busca e quando roda.**
   - Sempre que o bot tem alvo: 10 Hz mais um colisor por frame, até um `CalculatePath` síncrono por frame por bot, e um `OverlapBox` grande a cada 4 s.
   - Não é medido pelo BotMeter (§2).

## 7. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| S7-C1 | Cobertura gerada da geometria e da malha atual, com teste de que o colisor fica entre o ponto e o inimigo. | **Copiar a ideia.** Casa com a malha do Waypoints e responde à pergunta 3 (pontos táticos próprios). |
| S7-C2 | Busca por bot, sempre ligada em combate, com caminho síncrono por candidato. | **Por grupo e por região:** um mapa de colisores por área (cache por raid), pontos avaliados em lote (raios em lote) e caminho só para os finalistas, via serviço com orçamento. |
| S7-C3 | "Avançar com cobertura" escolhe cobertura atrás. | **Corrigir no desenho:** avanço em lances, de cobertura em cobertura **à frente** (doutrina CQB, escalonamento). |
| S7-C4 | Cobertura "descoberta" por tiros recebidos: boa ideia, com a conta quebrada. | **Copiar** com a conta certa (1 a 3 pontos por tiro) e somar "estou sendo mirado" (S4-C3). |
| S7-C5 | Grama e vegetação fora da máscara: o SAIN não usa ocultação, só proteção. | O Cortex separa **cobertura** (para bala) de **ocultação** (vista: mato, sombra, fumaça), útil para furtividade e emboscada. |
| S7-C6 | Sem cobertura → luta próxima agressiva. | Decidir por doutrina (recuar, suprimir, avançar) em vez de fixo. |

## Checklist de cobertura (S07)

| Arquivo | Tipos | Seção |
|---|---|---|
| `SAIN/Components/CoverFinderComponent.cs` | `CoverFinderComponent` | §2 |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs`, `SainBotColliderData.cs` | `SainBotCoverData`, `BotColliderQueryParams`, `SainBotColliderData` | §3.1 |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs` | `CoverAnalyzer` | §3.2 |
| `SAIN/Classes/Coverfinder/CoverPoint.cs` | `CoverPoint`, `CoverPointClass`, `CoverPointBotDataClass` | §3.3, §3.5 |
| `SAIN/Classes/Coverfinder/CoverData.cs`, `CoverHitCounts.cs`, `PathData.cs`, `SpottedCoverPoint.cs` | `CoverData`, `CoverHitCounts`, `PathData`, `SpottedCoverPoint` | §3.4 |
| `SAIN/Classes/Bot/SAINCoverClass.cs` | `SAINCoverClass`, `CoverFinderState`, `ECoverSeekingState` | §4 |

## Errata

- **2026-11-01 (achado no S09):** o §1 e o §4 chamam o `FindPointInDirection` invertido de "forte candidato à passividade de avançar". O único usuário dele é o `MoveToEngageAction`, e **a decisão `MoveToEngage` nunca é escolhida** ([S09 §4](S09-decisao-combate.md)). O defeito é real, mas está **adormecido** hoje. A conclusão S7-C3 (avanço em lances para a frente) continua valendo para o Cortex.
