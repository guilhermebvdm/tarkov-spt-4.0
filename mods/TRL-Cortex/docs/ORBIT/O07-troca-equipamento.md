---
title: ORBIT — O07 — Troca de arma, colete, armadura, mochila e fone
mod: ORBIT 1.2.1 (original) + forks 1.2.2 e 1.2.3 como delta
date: 2026-11-05
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-05)
executor: Claude (formato profundo)
---

# ORBIT — O07 — Troca de arma, colete, armadura, mochila e fone

> Fonte: `mods/ORBIT/original` (caminhos relativos a essa pasta). Lista: [`O07-lista-arquivos.txt`](O07-lista-arquivos.txt). Inventário: [`O07-inventario-membros.md`](O07-inventario-membros.md) (11 arquivos, 1714 linhas).
> O Cortex não copia código: aqui estudamos a lógica.

## 1. Resumo em linguagem simples

- **O bot só troca o que vale a pena.** O item novo precisa ser pelo menos 10% melhor que o atual, e cada tipo tem sua própria nota.
- **A nota da arma é a mais esperta.** Conta munição disponível, a munição que está **carregada**, e pesa ergonomia, recuo e alcance conforme o mapa.
- **Scav só pega para slot vazio.** Ele nunca troca o que já está vestindo.
- **Plate carrier é o ponto fraco.** O colete modular guarda a proteção nas placas, e as notas do ORBIT não enxergam isso. O fork 1.2.3 corrigiu só uma parte.
- **O rollback do colete não pode funcionar quando mais importa.** Se a sessão é cancelada no meio, ele nem roda, e os itens ficam no colete do corpo. Isso combina com a falha vista em raid.
- **A mochila nunca teve rollback.** O comentário diz que nada se perde, mas se perde.
- **Trocar antes de transferir, como no LootingBots, é a resposta certa.** Remove o problema, em vez de consertar depois.

## 2. Respostas às perguntas do bloco

1. **Como pontua arma e equipamento?** §3.
2. **O que muda do `original` ao `modded-V2`, e o rollback faz sentido?** §5 e §6. O rollback remenda um desenho errado, e falha justamente no cancelamento.
3. **Vale trocar antes de transferir, como no LootingBots?** Sim (§7).

## 3. As notas — `ArmorScorer`, `RigScorer`, `BackpackScorer`, `HeadsetScorer`, `WeaponScorer`, `AmmoSnapshot`, `MapWeaponWeights` e `WeaponWeights`

| Item | O que conta |
|---|---|
| Armadura e capacete (`ArmorScorer`, `Orbit/Looting/WeaponSwap/ArmorScorer.cs:10`) | Classe vale 100 pontos cada, durabilidade até 30, preço só desempata |
| Colete (`RigScorer`, `Orbit/Looting/WeaponSwap/RigScorer.cs:10`) | 5 pontos por célula, mais a classe se for blindado |
| Mochila (`BackpackScorer`, `Orbit/Looting/WeaponSwap/BackpackScorer.cs:10`) | 5 pontos por célula |
| Fone (`HeadsetScorer`, `Orbit/Looting/WeaponSwap/HeadsetScorer.cs:12`) | Só o preço |

**Margem.** `SwapMargin` (`Orbit/Looting/LootConfig.cs:30`) exige 10% de vantagem, para o bot não trocar à toa.

**Arma.** `Score` (`Orbit/Looting/WeaponSwap/WeaponScorer.cs:31`) soma:

- Quantidade de munição, com ganho decrescente até 200 tiros.
- Qualidade da munição: penetração pesa 3, dano pesa 0,5, com castigo abaixo de penetração 20.
- Ergonomia, recuo e alcance. Escopeta e arma sem automático sofrem menos com recuo.
- Preço só desempata.

Sem munição utilizável, a nota cai a 5% (`NoAmmoFloor`, `Orbit/Looting/WeaponSwap/WeaponScorer.cs:15`): arma sem bala é tijolo.

`CollectUsableAmmo` (`Orbit/Looting/WeaponSwap/WeaponScorer.cs:97`) devolve um `AmmoSnapshot` (`Orbit/Looting/WeaponSwap/WeaponScorer.cs:89`) e é realista em dois pontos: munição presa em carregador incompatível não conta, e a qualidade vem da bala **carregada**, porque é ela que sai primeiro.

**Por mapa.** `MapWeaponWeights` (`Orbit/Looting/WeaponSwap/MapWeaponWeights.cs:26`) muda os pesos de `WeaponWeights` (`Orbit/Looting/WeaponSwap/MapWeaponWeights.cs:10`): Lighthouse e Woods valorizam alcance e munição, Factory e Labs valorizam ergonomia, e o resto é equilibrado.

⚠️ **Plate carrier invisível.** `ArmorScorer` lê a proteção em `ArmorComponent` (`Orbit/Looting/WeaponSwap/ArmorScorer.cs:19`), na raiz do item. Colete modular guarda isso nas placas, então a nota sai zero ou baixa. O mesmo vale para a parte de armadura do `RigScorer`. O LootingBots tem falha parecida (L03). O Cortex deve somar as placas.

**Lógica a aproveitar:** margem mínima, munição carregada, arma sem bala é tijolo, peso por mapa.

## 4. A troca — `WeaponSwapper`, `ArmorSwapper`, `HeadsetSwapper`, `Outcome` e `WouldSwapResult`

Cada trocador responde duas perguntas: `WouldSwap` (`Orbit/Looting/WeaponSwap/WeaponSwapper.cs:53`) só avalia, sem mexer em nada, e `TryHandleAsync` (`Orbit/Looting/WeaponSwap/WeaponSwapper.cs:137`) executa. `WouldSwapResult` traz a resposta, e `Outcome` diz o que aconteceu.

**Troca atômica.** `SwapInPlaceAsync` (`Orbit/Looting/WeaponSwap/WeaponSwapper.cs:394`) usa a mesma operação de arrastar um item sobre outro na tela. Nenhum slot fica vazio no meio, o que o controle das mãos não tolera.

**Rotação de armas.** `HandlePrimaryCandidateAsync` (`Orbit/Looting/WeaponSwap/WeaponSwapper.cs:259`) trata os casos: arma melhor que a principal vira principal, e a antiga passa a secundária. Isso exige duas trocas seguidas, com espera entre elas.

**Proteção contra piora.** Arma com penetração abaixo de 20 não substitui uma boa. Isso evita a cascata de submetralhadora tirando fuzil.

**Transação vigiada.** `RunGuardedTransactionAsync` (`Orbit/Looting/WeaponSwap/WeaponSwapper.cs:347`) espera até 3 s (`NetworkTransactionTimeoutMs`, `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:341`), porque a operação do jogo pode nunca terminar, e depois aguarda 2,5 s (`PostTransactionSettleMs`, `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:345`).

**Depois da troca.** `FinalizeWeaponSwapAsync` (`Orbit/Looting/WeaponSwap/WeaponSwapper.cs:505`) força sacar a arma nova. Sem isso, o bot "atira" com a arma que já jogou fora.

`ArmorSwapper` (`Orbit/Looting/WeaponSwap/ArmorSwapper.cs:15`) e `HeadsetSwapper` (`Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:15`) são trocas simples, sem conteúdo para mover.

⚠️ **Salvar peças pode nem funcionar.** `StripValuableModsBeforeDiscardAsync` (`Orbit/Looting/WeaponSwap/WeaponSwapper.cs:543`) passa `emptyGrids` (`Orbit/Looting/WeaponSwap/WeaponSwapper.cs:599`), uma lista vazia, onde o comentário fala em `null`. Se a busca de lugar respeitar a lista, nenhuma peça é salva. **Não confirmei:** a definição do método não está no dump.

**Cópias.** Os cinco trocadores repetem a mesma estrutura, com `Outcome` e `WouldSwapResult` duplicados. É a mesma lição do filtro copiado (O3-C3).

## 5. Colete e mochila — `RigSwapper` e `BackpackSwapper`

Colete e mochila carregam itens, e aí mora o problema. O desenho do ORBIT:

1. Move item por item para o colete **do corpo** (`TransferRigContentsAsync`, `Orbit/Looting/WeaponSwap/RigSwapper.cs:137`).
2. Só depois faz a troca atômica.

`RigSwapper` (`Orbit/Looting/WeaponSwap/RigSwapper.cs:16`) só troca colete do mesmo tipo: simples por simples, blindado por blindado. `BackpackSwapper` (`Orbit/Looting/WeaponSwap/BackpackSwapper.cs:16`) confere as células livres com `FreeCells` (`Orbit/Looting/WeaponSwap/BackpackSwapper.cs:122`), porque a mochila do corpo pode ter sobras.

⚠️ **Falha no meio perde os itens.** Se o quinto item não couber, os quatro primeiros já estão no equipamento do corpo, e o bot desiste da troca. O comentário de `TransferBackpackContentsAsync` (`Orbit/Looting/WeaponSwap/BackpackSwapper.cs:131`) diz que nada se perde, mas se perde. O fork 1.2.3 corrigiu só o colete. **A mochila continua assim em todos os forks.**

**Log de 02/11 (1.2.2).** Três falhas de troca com plate carrier: `Ana Lisa`, `Володарчик Московский` e `Diva Gina Berta`. Depois, `Рауль Морган` quebrou dentro de `TransferRigContentsAsync`, já desmontado.

## 6. O que mudou nos forks, e por que o rollback falha

**1.2.3, além do que está no O06:**

- `IsArmoredRig` (`Orbit/Looting/WeaponSwap/RigScorer.cs:36`) passa a reconhecer plate carrier por `ArmorHolderComponent`.
- `RigSwapper` não coloca colete blindado sobre armadura vestida.
- Rollback: se a transferência ou a troca falhar, devolve os itens ao colete atual.
- Transferência ordenada do maior para o menor, o que ajuda a caber.
- `WeaponSwapper` trata bot desmontado no meio da operação.

**Por que o rollback falhou em raid** (Simas Turbano, F80893–81053: travou, o vigia cancelou, e os itens ficaram no colete errado). Li o código do `modded-V2` e o mecanismo está lá:

1. **Cancelar pula o rollback.** O rollback só roda quando a transferência devolve falha. O cancelamento vem como exceção (`ThrowIfCancellationRequested`), e nada a captura ali. A sessão termina, e os itens ficam no corpo.
2. **O vigia cancela transferência saudável.** Cada item leva 2,5 s de espera, e os trocadores não avisam o vigia de 30 s (`BumpLootActivity` só existe no `OrbitLootHandler`). Um colete com 12 itens já estoura o tempo sem nada estar errado.
3. **Combate faz o mesmo.** Qualquer inimigo visto cancela a sessão no meio da transferência.

Não tenho o log daquela raid à mão, então não sei qual dos três aconteceu com o Simas. Qualquer um termina como ele terminou.

**Conclusão:** o rollback falha exatamente nos casos em que seria necessário.

## 7. Trocar antes de transferir

| | ORBIT: transferir, depois trocar | LootingBots: trocar, depois transferir |
|---|---|---|
| Se falha no meio | Itens do bot ficam no corpo, bot segue com o colete velho vazio | Bot já veste o novo, sobra só o que faltou mover |
| Precisa de rollback | Sim | Não |
| Risco ao cancelar | Alto | Baixo: o pior caso é deixar parte para trás |
| Quando deixa de ser reversível | A cada item movido | Só na troca atômica |

**Veredito:** trocar antes. A troca atômica é um passo só, que ou acontece ou não acontece. Depois, mover itens é trabalho comum, que pode parar a qualquer hora sem deixar nada quebrado. O resto da sessão pode até voltar a pegar o que faltou, como saque normal.

Isso vale para colete e mochila. O Cortex precisa de duas regras junto: trabalho em andamento avisa o vigia de progresso (O5-C4), e a limpeza roda mesmo em cancelamento.

## 8. Diferenças dos forks

Só `RigScorer`, `RigSwapper` e `WeaponSwapper` mudam, e só no 1.2.3 (§6). O 1.2.2 não mexe neste bloco.

## 9. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| O7-C1 | Margem mínima de 10% para trocar. | **Aproveitar a lógica**. |
| O7-C2 | Nota de arma com munição carregada, tijolo e peso por mapa. | **Aproveitar a lógica**. |
| O7-C3 | Proteção contra piora por penetração. | **Aproveitar a lógica**. |
| O7-C4 | Troca atômica, sem slot vazio no meio. | **Aproveitar a lógica**. |
| O7-C5 | Transação com tempo-limite e espera entre operações. | **Aproveitar a lógica**. |
| O7-C6 | Trocar antes de transferir, em colete e mochila. | Adotar. Elimina o rollback. |
| O7-C7 | Trabalho longo sem avisar o vigia, e limpeza pulada no cancelamento. | Progresso real avisa o vigia, e a limpeza sempre roda. |
| O7-C8 | Plate carrier avaliado errado. | Somar as placas, em armadura e colete. |
| O7-C9 | Cinco trocadores copiados. | Um motor de troca, com regras por tipo. |
| O7-C10 | Forçar sacar a arma nova depois da troca. | **Aproveitar a lógica**. |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `ArmorScorer`

`ArmorClassWeight` · `DurabilityWeight` · `PriceTieBreakerWeight`

### `WouldSwapResult`

`CandidateScore` · `DisplacedItem` · `No` · `DisplacedWeapon`

### `ArmorSwapper`

`margin` · `TryEquipOnlyAsync`

### `BackpackScorer`

`CellWeight` · `PriceTieBreakerWeight`

### `BackpackSwapper`

`WouldSwap` · `margin` · `TryEquipOnlyAsync` · `TryHandleAsync`

### `HeadsetSwapper`

`margin` · `TryEquipOnlyAsync`

### `WeaponWeights`

`Recoil` · `EffectiveDist` · `AmmoQuality`

### `MapWeaponWeights`

`LongRange` · `Balanced` · `CloseQuarters` · `Profiles` · `Resolve`

### `RigScorer`

`CellWeight` · `ArmorClassWeight` · `PriceTieBreakerWeight` · `IsArmoredRig` · `TotalCells` · `UsedCells`

### `RigSwapper`

`WouldSwap` · `margin` · `TryEquipOnlyAsync` · `TryHandleAsync`

### `WeaponScorer`

`AmmoCountWeight` · `AmmoCountCap` · `PriceTieBreakerWeight` · `PenWeight` · `DamageWeight` · `LowPenThreshold` · `LowPenPenalty` · `ShotgunRecoilFactor` · `SemiAutoRecoilFactor` · `DescribeWeaponMods` · `IsAmmoUsableByWeapon` · `ResolveRecoilFactor` · `ConsiderAmmoQuality` · `Walk` · `IsSecuredContainerSlot`

### `AmmoSnapshot`

`TotalRounds` · `BestPenetration` · `BestDamage`

### `WeaponSwapper`

`margin` · `WeaponSlotsPrimaryFirst` · `TryEquipOnlyAsync` · `TryEquipIntoFirstEmptySlotAsync` · `EvaluateAndPerformAsync` · `HandleHolsterCandidateAsync` · `MoveIntoSlotAsync` · `DescribeAddress` · `ResolveOwnerLabel` · `SyncBotBetweenSwaps` · `WaitForIsChangingWeaponAsync` · `maxWaitMs` · `pollIntervalMs` · `BotHasGoodPenWeapon` · `GatherPostSwapWeapons` · `CombineAmmoPools` · `CollectBotInventoryAmmoPool`
