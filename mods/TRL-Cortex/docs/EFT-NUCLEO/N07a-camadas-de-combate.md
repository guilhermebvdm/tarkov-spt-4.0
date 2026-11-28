---
title: EFT núcleo — N07a — Camadas de combate de PMC e Scav
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: 2026-10-28
authors: [Saraiva, Claude]
status: aprovado
executor: Claude
---

# EFT núcleo — N07a — Camadas de combate de PMC e Scav

> Caminhos relativos a `references/eft-decompiled/Assembly-CSharp/`. Chamadas e campos confirmados com `scripts/il-index`. Valores de `references/spt-source/.../database/bots/types/*.json` (PMC `usec` e Scav `assault`, dificuldade normal, e `hard` quando indicado) e padrões das classes `BotGlobals*Settings`. Inventário: [`N07a-inventario-membros.md`](N07a-inventario-membros.md) (6 arquivos, lista em [`N07a-lista-arquivos.txt`](N07a-lista-arquivos.txt)).
> **Divisão do N07/N08** (27 camadas dos cérebros `PmcBear`, `PmcUsec`, `PMC`, `Assault`, `Marksman`, `CursAssault`, `ExUsec` e `assaultGroup`, ver [`00a`](00a-tabela-cerebros-camadas.md)): **N07a** (este) as camadas que decidem o combate (`GClass141` PmcBear, `GClass145` PmcUsec, `GClass142` Pmc, `GClass39` AssaultHaveEnemy, `GClass45` AssaultEnemyFar, `GClass41` PushAndSuppress); **N07b** reações e grupo (`GClass48`, `GClass118`, `GClass87`, `GClass84`, `Class105`, `GClass88`, `GClass81`, `GClass40`); **N08** paz, patrulha, loot e extração (as 13 restantes).
> As camadas devolvem uma **decisão** (`BotLogicDecision`: `shootFromPlace`, `runToCover`, `attackMoving`, `attackMovingFlank`, `holdPosition`, `goToEnemy`, `search`, `dogFight`…); quem executa é o nó correspondente (catálogo N10). Cada `End*` diz se a decisão atual termina. A classe-mãe `BaseLogicLayerSimpleAbstractClass` está no N01; `GClass38`, no N02.

## Resumo em linguagem simples

**Quem decide o combate de cada bot** (a de maior prioridade que quer agir):
- **PMC em grupo** (BEAR, USEC e o cérebro "PMC"): a camada `PmcBear`/`PmcUsec`/`Pmc` (60). Ela **só vale para quem tem chefe ou é o chefe**: o primeiro bot de um grupo criado pelo spawner vira chefe (`BotSpawner.cs:1012-1016`).
- **PMC sozinho** e **Scav**: a camada `AssaultHaveEnemy` (50/55). **Um PMC solo luta com a mesma lógica do Scav.**
- **Scav**: antes dela, `AssaultEnemyFar` (59) quando o inimigo está longe (100 m; 30 m com pistola ou escopeta) e, só na dificuldade **difícil**, `PushAndSuppress` (58).

**A camada de PMC em grupo é de guarda-costas.** O centro de tudo é a **posição do chefe**: busca cobertura de onde atirar **perto do chefe** (até 65 m), fica a até 10 m dele, e quando não acha, vai para um ponto aleatório a 0,5–2,5 m do chefe. Ela só "quer matar" se o grupo viu o inimigo há menos de 1,5 s e só "segura" se viu há menos de 8,5 s. Fora isso, protege o chefe. O chefe, por sua vez, protege a si mesmo pelo mesmo código.

**A camada de assalto (Scav e PMC solo)**, em ordem:
1. Inimigo longe e o bot não levou tiro nem ficou sob fogo nos últimos **120 s** (`GClass38.Bool_4`, a pendência do N02): **não ataca**, fica na cobertura ou corre para uma.
2. Atirar já (inimigo a menos de 25 m, mas veja o achado sobre "atirar já"), atirar da cobertura, briga de perto (dogfight).
3. Depois de 5 s numa cobertura, tendo atirado nos últimos 4 s: **troca de posição** (8 m para trás do lado de onde espiava, mais 3 m para longe do inimigo) e "flanqueia" até lá.
4. Cura se precisa e o inimigo não está perto/olhando; usa metralhadora fixa a até 25 m; **procura** o inimigo quando é hora (N06d); na cobertura e sem ver o inimigo, **segura**.
5. Vendo o inimigo: busca cobertura de onde atirar (a cada 1 s), corre até ela se está perto e ele levou dano recentemente, atira parado se a cobertura está longe (25 m), e o resto vira "atacar andando" ou "correr para cobertura" (50%).

**Achados principais:**
- ⚠️ **"Atirar já" quase nunca dispara:** exige que o inimigo tenha sido **adicionado à lista há menos de 5 s** (`AddTime`), e os inimigos entram na lista **no spawn** (N06a §4). Na prática só vale para quem acabou de nascer.
- ⚠️ **O tiro de supressão da `PushAndSuppress` nunca acontece:** a condição depende de `Bool_5`, que **ninguém escreve** (sempre falso). E a camada inteira só existe para Scav na dificuldade difícil.
- **PMC solo = Scav:** sem chefe, o PMC cai na mesma camada de assalto do Scav; as diferenças vêm só das configurações (tempo de mira, distâncias de corrida).
- **"Flanco" não é flanco:** é trocar de posição para trás e para o lado depois de 5 s atirando da mesma cobertura. Não contorna o inimigo.
- **Nada de coordenação entre membros no combate**, fora "ficar perto do chefe" e a regra "se um colega está colado, o de `Id` menor atira e o outro não".
- BEAR e USEC são **idênticas** (só muda o nome); `Pmc` é igual mais o "flanco".

---

## 1. `GClass141` (PmcBear) e `GClass145` (PmcUsec) — PMC em grupo

As duas são idênticas linha a linha, trocando só o nome da classe e o `Name()` (`"PmcBear"`/`"PmcUsec"`). Tudo abaixo vale para as duas; os nomes de membros são os mesmos.

### 1.1 `GClass141` — estado e decisão
- **Estado:** `Float_3` (1) e `Float_4` (10), constantes sem uso; `Float_5` (100 = 10 m², distância máxima do chefe); `Float_6` (5 m, raio do ponto aleatório); `Float_7` (próxima busca de cobertura perto do chefe, 1 s); `Bool_4` (achou cobertura perto do chefe); `Bool_5` (já registrou erro); `Vector3_0` (último ponto aleatório); `CustomNavigationPoint_0` (cobertura perto do chefe); `BotFollower_0`; `Float_8` (próxima busca de cobertura para atirar, 1 s); `Float_9` (última chegada a ponto); `HaveCoverToShoot`/`Bool_6`; `PointToShoot`/`CustomNavigationPoint_1`. Construtor `GClass141`. `Name` devolve `"PmcBear"`.
- `ShallUseNow` (`:88-99`): tem inimigo **e** (tem chefe **ou** é o chefe).
- `GetDecision` (`:101-209`), dentro de `try/catch` (erro → `Debug.LogError` uma vez e "segurar"):
  1. `InFightLogic` (N01): atirar já / atirar da cobertura; depois `method_4` (atirar já) de novo.
  2. Sem alvo → segurar.
  3. Calcula `ProtectWantKill` (o grupo viu o inimigo há menos de `ATTACK_ENEMY_IF_PROTECT_DELTA_LAST_TIME_SEEN` = 1,5 s) e `ProtectCareKill` (há menos de `HOLD_IF_PROTECT_DELTA_LAST_TIME_SEEN` = 8,5 s; tempo real ou "sentido" por `PROTECT_TIME_REAL`, `method_19`); atualiza a cobertura de tiro (`method_14`).
  4. Alvo invisível e granada de fumaça pede tiro → atirar na fumaça.
  5. Tem cobertura de tiro e quer matar: dá para ver a última posição (`method_5`) mas não o alvo agora, e viu há menos de 3 s → segurar; senão, alvo a mais de 10 m → reserva a cobertura e **corre** (ou "ataca andando"); já nela → atirar da cobertura; senão "atacar andando".
  6. Dá para atirar e o colega mais próximo não está colado (ou tem `Id` maior) → visível: atirar parado; invisível: segurar, salvo se levou tiro nos últimos `IF_I_HITTED_GO_AWAY_SEC_HIT` (2 s) ou está sob fogo → "atacar andando".
  7. Quer segurar: sem ver agora e viu há menos de 3 s → segurar; quer matar → **ir até o inimigo**.
  8. Na cobertura: cura se precisa e o último inimigo sumiu há `PROTECT_DELTA_HEAL_SEC` (10 s); longe do chefe (> 10 m) → `method_18`; senão segurar.
  9. Tem cobertura de tiro → segurar ou ir à cobertura; senão `method_18`.
- `method_15`: alvo visível e dá para atirar.

### 1.2 `GClass141` — coberturas perto do chefe
- `method_17`: posição do chefe (ou a própria, se é o chefe).
- `FollowerCheckData` (`:211-222`): busca cobertura "perto do ponto pedido" (o chefe), de onde atirar no alvo (ou só esconder se não há alvo), raio de 110 m (`START_DIST_TO_COV`).
- `method_14` (`:256-295`, no máximo a cada 1 s): `FollowerCheckData`; ponto livre, não queimado e a menos de `MAX_DIST_COVER_BOSS` (PMC 65 m) do chefe → `HaveCoverToShoot` (se quer segurar, só se dali dá para atirar); se mudou, larga a atual (`Spotted`) e reserva a nova.
- `method_13` (`:229-254`, 1 s): cobertura de esconder a até 10 m do chefe → `Bool_4`.
- `method_18` (`:450-485`): cobertura perto do chefe (`Bool_4`) → correr até ela; senão um ponto aleatório a 0,5–2,5 m do chefe: a cobertura mais próxima dele → correr; senão (a cada 10 s) um ponto de NavMesh a 5 m → ir até lá; na cobertura → segurar 4 s; senão correr para cobertura.
- **Fins de decisão:** `EndShootFromPlace` (sem alvo, briga de perto, não dá para atirar, alvo a menos de 1 m, recarregando → termina; atirar já → continua), `EndRunToCover` (atirar já → termina; atualiza a cobertura), `EndGoToEnemy` (continua só se quer matar, quer segurar e não tem cobertura de tiro), `EndAttackMoving` (tem cobertura de tiro e está nela → termina), `EndGoToCoverPoint` (sem cobertura perto do chefe e sem cobertura de tiro → termina), `EndGoToPoint` → `method_16` (achou cobertura perto do chefe, o ponto ficou longe do chefe, ou chegou → termina), `EndHoldPosition` (longe do chefe, ou tem cobertura de tiro e quer matar → termina).

### 1.3 `GClass145` — PmcUsec
Idêntica à `GClass141` (confirmado por `diff` com os nomes trocados). Membros: `Float_3`, `Float_4`, `Float_5`, `Float_6`, `Float_7`, `Bool_4`, `Bool_5`, `Vector3_0`, `CustomNavigationPoint_0`, `BotFollower_0`, `Float_8`, `Float_9`, `Bool_6`, `CustomNavigationPoint_1`, construtor `GClass145`, `ShallUseNow`, `FollowerCheckData`, `Name` (`"PmcUsec"`), `method_13`, `method_14`, `EndShootFromPlace`, `method_15`, `EndRunToCover`, `ProtectWantKill`, `ProtectCareKill`, `EndGoToEnemy`, `EndAttackMoving`, `EndGoToCoverPoint`, `EndGoToPoint`, `method_16`, `EndHoldPosition`, `method_17`, `method_18`, `method_19`: mesmo comportamento descrito em §1.1 e §1.2.

## 2. `GClass142` — Pmc (cérebro "PMC": raiders, ExUsec, `assaultGroup`)
A mesma camada, com estas diferenças (`diff` contra `GClass141`):
- **Estado extra:** `Bool_6` (liga a troca de posição; verdadeiro no construtor e **nunca desligado**), `Float_10` (5 s, constante). O "tem cobertura de tiro" passa a ser `Bool_7`. Os demais: `Float_3`, `Float_4`, `Float_5`, `Float_6`, `Float_7`, `Bool_4`, `Bool_5`, `Vector3_0`, `CustomNavigationPoint_0`, `BotFollower_0`, `Float_8`, `Float_9`, `CustomNavigationPoint_1`. Construtor `GClass142`; `Name` devolve `"Pmc"`; `ShallUseNow` igual (tem inimigo e chefe ou é chefe).
- `GetDecision`: briga de perto (`method_3`) → dogfight logo no início; depois de 5 s numa cobertura → marca "descoberto" e faz **`attackMovingFlank`**.
- `EndShootFromCover` (novo): depois de 5 s na cobertura, termina para trocar ("ghyFlank"). `EndAttackMovingFlank` (novo): termina em briga de perto ou ao entrar em cobertura.
- `method_18` devolve a decisão já com o motivo e, para "ir a ponto", passa o ponto como parâmetro (`GClass30`) em vez de usar `GoToSomePointData`.
- Os demais membros (`FollowerCheckData`, `method_13`, `method_14`, `EndShootFromPlace`, `method_15`, `EndRunToCover`, `ProtectWantKill`, `ProtectCareKill`, `EndGoToEnemy`, `EndAttackMoving`, `EndGoToCoverPoint`, `EndGoToPoint`, `method_16`, `EndHoldPosition`, `method_17`, `method_19`): iguais à §1.

## 3. `GClass39` — AssaultHaveEnemy (Scav e PMC solo)
Herda `GClass38` (N02: `Gclass25_0` chama `method_13` a cada 3 s).
- **`GClass38.Bool_4` (pendência do N02):** verdadeiro quando o bot **não** ficou sob fogo nem levou tiro nos últimos 120 s (`Float_3`) **e** o alvo está além de `DIST_TO_HIDE_ASSAULT` (95 m) ou não existe. Com ele verdadeiro, a camada **não ataca**: cura se precisa, senão segura ou corre para cobertura ("toofar").
- **Estado:** `Nullable_1` ("próxima decisão": **nunca escrito**, ramo morto), `Float_4` (próxima busca de cobertura, 1 s), `Bool_5` (liga a troca de posição; verdadeiro e nunca desligado), `Nullable_2` (ponto da troca de posição), `Float_5` (5, constante), `Gstruct8_1` (resultado reaproveitado da cura). Construtor primário.
- `ShallUseNow`: tem alvo. `Name`: `"AssaultHaveEnemy"`.
- `FindPoint` (`:38-49`): se há ataque a área de perigo pendente, a cobertura de lá; se o ponto de tiro está numa área de perigo, só esconder; senão a busca normal (N06b).
- `GetDecision` (`:51-208`): longe e calmo → cura ou segurar/correr; `InFightLogic`; briga de perto; troca de posição pendente (depois de 5 s em cobertura) → `attackMovingFlank` até `Nullable_2`; cura (`method_14`: kit ou cirurgia, e o inimigo não está a menos de 10 m nem olhando há 2 s a menos de 30 m); metralhadora fixa (até `STATIONARY_WEAPON_MAX_DIST_TO_USE` = 25 m); **procurar** (`CanSearchEnemy`); em cobertura sem ver → segurar; sem munição e com `ShallRunIfNoAmmo` → correr para cobertura.
  - **Vendo o alvo:** deitado → continuar deitado; estado de briga de perto → atirar parado ou dogfight; Scav pode correr atirando (`CheckRunByShoots`, N06d); a cada 1 s pede cobertura (`BotAttackManager.TryPointGetting`; tipo "atirar" em tática de ataque ou proteção, senão "esconder"); cobertura perto (menos de `RUN_IF_FAR`: PMC 15 m, Scav 7 m) e levou dano recentemente, alvo a mais de 10 m → correr; cobertura longe (mais de `STAY_IF_FAR` = 25 m) e dá para atirar → atirar parado (recarregando → dogfight; emboscada → correr); emboscada sem ver → segurar ou ir à cobertura; alvo a menos de 7 m **no caminho** da cobertura → atirar parado (um `NavMeshPath` novo); em cobertura → segurar 2 s; alvo a mais de 15 m → 50% correr para cobertura; senão "atacar andando".
  - **Sem ver o alvo:** pede cobertura (sem limite de 1 s); correr se perto e levou dano; senão segurar (em cobertura) ou "atacar andando" (`method_15`).
- `EndShootFromCover` (`:229-250`): depois de 5 s na cobertura e tendo atirado nos últimos 4 s, calcula o ponto da troca: 8 m no sentido oposto ao lado de tiro da cobertura, mais 3 m para longe do alvo; marca "descoberto" e termina. Desenha arcos de depuração.
- `EndAttackMovingFlank` (termina em briga de perto ou ao entrar em cobertura), `EndSearch` (continua enquanto `CanSearchEnemy`), `EndAttackMoving` (padrão), `EndHoldPosition` (termina para curar; continua enquanto "longe e calmo"), `EndHeal` (termina sem o que curar ou com inimigo perto/olhando, cancelando a cura), `EndRunToStationary` (termina se não pode correr).
- `method_16` e `method_17`: as lambdas que reservam a cobertura achada.

## 4. `GClass45` — AssaultEnemyFar (Scav, inimigo longe)
- `Float_3` (fim da janela de "contato visual" na cobertura), `Float_4` (sem uso). Construtor primário. `Name`: `"AssaultEnemyFar"`.
- `ShallUseNow`: alvo além de `method_13`: `FAR_DISTANCE_ALL_WEAPONS` (100 m), `FAR_DISTANCE_SHOTGUNS` ou `FAR_DISTANCE_PISTOLS` (30 m).
- `FindPoint`: só pontos de esconder (`minDefenceLevel` 22), sem checar tiro.
- `GetDecision`: na cobertura não queimada → segurar; senão ir até uma cobertura.
- `EndHoldPosition`: vendo o alvo por mais de `FAR_DIST_EYE_CONTACT_TIME_TO_CHANGE_COVER` (5 s) → marca "descoberto" (raio 10 m) e troca de cobertura; fora da cobertura → termina. `EndGoToCoverPoint` e `EndRunToCover`: terminam ao chegar, em briga de perto ou se a cobertura queimou.
- Presente no cérebro `Assault` (59) e no `assaultGroup` (61).
- **Na prática:** Scav com inimigo a mais de 100 m **só se esconde e troca de cobertura quando é visto**; não atira por esta camada (as camadas acima dela são perigo, arma travada, ajuda e pedido de luta; o tiro só volta quando o inimigo se aproxima e `AssaultHaveEnemy` assume).

## 5. `GClass41` — PushAndSuppress (Scav difícil)
Herda `GClass38`. Ativa no início **só se a dificuldade é `hard`** (`GClass355.cs:80-82`).
- **Estado:** `Float_4` (último tiro de supressão), `Bool_5` (liga a supressão: **nunca escrito**, sempre falso), `Float_5` (20 m, distância de "avisar o grupo"), `Single_1` (`PUSH_AND_SUPPRESS_HIDE` = 70 m), `Single_2` (`PUSH_AND_SUPPRESS_PUSH` = 20 m). Construtor `GClass41`. `ShallUseNow`: tem inimigo. `Name`: `"PushAndSup"`.
- `GetDecision` (`:27-103`): longe e calmo → segurar/correr; `InFightLogic`; vendo e podendo atirar → atirar parado (sem munição e fora da cobertura: recarrega e corre); ⚠️ **supressão** (atirar na última posição a cada 10 s, se viu há menos de 15 s): **nunca roda** (`Bool_5`); alvo a mais de 70 m → esconder (cobertura de esconder perto); alvo a menos de 20 m e no NavMesh → **correr até o inimigo** (com bala e sem recarregar); senão segurar 2 s ou "flanquear"; fora da cobertura → "flanquear" (até 50 m) ou correr para cobertura; senão segurar 1 s.
- `EndHoldPosition` (termina: fora da cobertura, tempo de segurar acabou, pode atirar, alvo visível a menos de `END_HOLD_IF_ENEMY_CLOSE_AND_VISIBLE` = 15 m; alvo a menos de 20 m → avisa o grupo e marca "descoberto"), `EndShootFromPlace` (padrão), `EndRunToCover`, `EndSuppressFire` (6 s), `EndAttackMovingFlank`, `EndRunToEnemy` (padrão).

---

## 6. Patches de mods nesta área

Nenhum patch nestas seis camadas. O **SAIN** e o BigBrain atuam **por cima** delas: o BigBrain insere camadas próprias por prioridade e remove camadas por `Name()` (N01; Bloco 01 do BigBrain); o SAIN registra suas camadas de combate acima destas. Confirmar no bloco do SAIN quais destas ele remove ou deixa ativas.

---

## 7. Conclusões do bloco para o Cortex

| # | Conclusão | Uso |
|---|---|---|
| C1 | **PMC solo usa a camada do Scav**; PMC em grupo usa uma camada de **guarda-costas** centrada no chefe. | O Cortex define papéis no esquadrão (líder, ponta, apoio, retaguarda) em vez de "todos protegem o chefe". PMC solo precisa de doutrina própria. |
| C2 | "Atirar já" depende de `AddTime < 5 s`, e o inimigo entra na lista no spawn: quase nunca dispara. | Reação imediata a contato próximo deve vir da primeira **visão**, não da entrada na lista. |
| C3 | Supressão da `PushAndSuppress` morta (`Bool_5` nunca escrito); a camada só existe em Scav difícil. | Supressão real é peça central do CQB do Cortex (cobrir o avanço do colega); o vanilla não tem. |
| C4 | "Flanco" = trocar de posição para trás/lado depois de 5 s atirando da mesma cobertura. | Bom hábito (não ficar parado); flanco de verdade (contornar pelo grafo de cobertura, N06b) fica com o Cortex. |
| C5 | Scav com inimigo longe e sem ser atacado há 120 s **não ataca**; a mais de 100 m só se esconde. | Comportamento "não se expor de longe" razoável; o Cortex pode decidir por papel e por arma. |
| C6 | Decisões com sorteios simples (50% correr), regras de distância fixas, e cobertura buscada a cada 1 s em combate. | Custo: uma busca de cobertura por segundo por bot em combate (N06b C7). O Cortex agenda isso pelo coordenador. |
| C7 | Coordenação quase nula: "perto do chefe" e "o de `Id` menor atira se estão colados". | Espaço inteiro para o coordenador de esquadrão. |
| C8 | Código morto: `GClass39.Nullable_1`, `GClass41.Bool_5`, `GClass45.Float_4`, `Float_3`/`Float_4` das camadas de PMC; BEAR/USEC duplicadas. | Inventário de corte. |

## 8. Pendências para os próximos blocos
1. **N07b:** `GClass48` (evitar perigo, 80), `GClass118` (arma travada), `GClass87` (ajuda), `GClass84` (pedido de luta), `Class105` (perseguição), `GClass88` (ataque em grupo), `GClass81` (arma fixa com supressão), `GClass40` (atirador de elite).
2. **N08:** as 13 camadas de paz, patrulha, loot e extração.
3. **Catálogo N10:** os nós de cada decisão (`attackMovingFlank`, `runToCover`, `shootFromPlace`, `dogFight`, `search`, `suppressFire`, `runToEnemy`…), `BotAttackManager.TryPointGetting`, `BotAssaultDangerArea`, `GClass29`, `GClass30`, `GClass31` (parâmetros de decisão).
4. **SAIN:** quais destas camadas o SAIN remove ou sobrepõe (via BigBrain).
5. **SPT server:** quais cérebros o servidor atribui aos PMC (`pmcConfig`, tipos de cérebro por papel): define se um PMC usa de fato `PmcBear`/`PmcUsec` ou outro cérebro.

## Checklist de cobertura (N07a)
Conferida com `checar_cobertura.py` contra [`N07a-inventario-membros.md`](N07a-inventario-membros.md), por seção de tipo, com a checagem de frases-padrão.
