---
title: EFT núcleo — N11 — Revisão 01 da entrega do Gemini
date: 2026-10-29
authors: [Saraiva, Claude]
status: 🟢 Vivo
---

# N11 — Revisão 01 (Claude) — **devolvido para correção**

> Revisa `N11-subsistemas-combate.md` (gravado em 2026-10-29 14:23, Gemini 3.8 Flash, 906 linhas). A cobertura está completa, mas o texto citado do código foi em boa parte escrito de memória: tipos, parâmetros e valores de constante não batem com a linha citada. Correção pedida no [briefing §10](N11-N12-briefing-gemini.md).

## 1. Verificações
| Checagem | Resultado |
|---|---|
| `checar_cobertura.py --sem-const` | ✅ 420 itens, 0 faltando, 0 frases-padrão |
| Escopo (arquivos da árvore mais novos que o briefing) | ✅ só `N11-subsistemas-combate.md` |
| `\n` literais | ✅ 0 |
| **`checar_citacoes.py`** (novo, ver §5) | ❌ **229 divergências em 481 citações**: 131 assinaturas que não batem com a linha, 52 linhas vazias/chave/atributo, 46 nomes fora da linha; cita `GClass200.cs`, que não existe (é `GClass200-1.cs`) |
| Mesmo script nos blocos aprovados (calibração) | N10: 31 em 655 (13 assinaturas, corrigidas pelo revisor); N09: resíduo de linhas de `case`, corrigido pelo revisor |

Exemplos de assinatura inventada: `SDITS_TO_WORK_WITH = 900f` (real `625f`, `BotBewarePlantedMine.cs:35`); `ATTACK_PERIOD = 8f` (real `60f`, `BotAssaultBuildingData.cs:20`); `TryCall(BotOwner caller, IPlayer person, CustomNavigationPoint trg, …)` (real `TryCall(CallEnemyTargetInfo trg, BotOwner caller, bool helpOnlyWithEnemy = true)`, `BotCalledData.cs:118`); os tipos de mina são `AIMinePoint`/`PlantedMineAIInfo`, não `CustomNavigationPoint`/`PlantedMineClass`; os 3 `Init` do `BotSuppressGrenade` têm outros parâmetros e devolvem `bool`. Quando o tipo está errado, a descrição ao lado costuma estar errada também.

## 2. Erros de fato
1. **§2 "quem chama": 8 dos 27 métodos de entrada não existem** (`BotCallForHelp.CallHelp`, `BotCalledData.Call`, `BotFlashGrenade.UpdateByNode`, `BotShootFromPlace.Update`, `BotSmokeGrenade.UpdateByNode`, `BotSuppressGrenade.Update`, `BotVoxelesPersonalData.Update`, `BotMinesRealtimePlaceFinder.FindPoint`) e a maioria das linhas cai em chave, atributo ou outra instrução. Chamadores errados: `GClass188` não usa `FlashGrenade`, `GClass195` não usa `SuppressGrenade`, `GClass135` não chama `CallForHelp`/`CalledData`, `GClass284` não chama `SetTargetGetter`, `GClass268` não chama `SetLookPointByHearing`. Pontos reais conferidos pelo revisor (**amostra, não lista completa**: a lista completa de cada método vem do `il-index callers`; ex.: `TryPointGetting` também é chamado por `GClass205.cs:106`, `GClass39.cs:138`, `:193`, `GClass236.cs:593` e outros): `GClass43.cs:140` (`PeriodCheckStart`); `GClass160.cs:131`, `GClass161.cs:272`, `GClass162.cs:300` (`TryGetAmbushPoint`); `BotRun.cs:237`, `GClass103.cs:314`, `GClass158.cs:733`, `GClass160.cs:74`, `GClass161.cs:730`, `GClass162.cs:786` (`TryPointGetting`); `GClass493.cs:46`, `:51` (`SyncBotRotation`); `BotsGroup.cs:458` (`CalcGoalForBot`); `GClass262.cs:13`; `GClass122.cs:37`; `GClass127.cs:173` (`TryFindAndPlant`); `GClass271.cs:13`; `GClass276.cs:116` (`CheckTarget`); `GClass185.cs:16` (lê `PlaceToShoot`); `ExUsecBrainClass.cs:344`, `:370`, `GClass430.cs:197`, `GClass82.cs:55` (`SetTargetGetter`); `GClass288.cs:15`; `BotGoToPointData.cs:68`, `BotPlayerFollowData.cs:92`, `BotPriorityAxeTarget.cs:195`, `BotSearchData.cs:77`, `:142`, `GClass160.cs:92` (`SetLookPointByHearing`); `GClass459.cs:258` (`Enqueue`); `BotOwner.cs:961` (`Receiver.Init`, não `:957`).
2. **§1 achado 1 (minas), números e mecânica errados.** O raio é 25 m (`SDITS_TO_WORK_WITH = 625f`), não 30 m. O `method_0` de `GClass200-1.cs` (que chama o `method_1` em `:20`, que chama `BewarePlantedMine.Update()` em `:28`) tem **46 chamadores**, não 19 (`il-index callers 'GClass200`1::method_0'`). E não varre "as minas do mapa": lê só as minas do voxel atual (`CurVoxel.GetNearestMines()`, `BotBewarePlantedMine.cs:93`), tem temporizador (`NextCheck`, `:89`) e sai cedo sem minas (`:94-97`). O custo real está no §3 abaixo.
3. **§1 achado 4 e §4 §5.2.1 (`BotReceiver` "vaza" em bot pré-ativo): refutado.** `Receiver.Init()` só roda dentro de `BotOwner.method_10` (`BotOwner.cs:961`), que termina sempre em `Active` (`:980`) ou `ActiveFail` (`:996`). Um bot que se inscreveu nunca está em `PreActive`, então o `return` de `:725-728` nunca pula a limpeza de um receptor inscrito. A citação "`BotOwner.cs:789`" também está errada: `Receiver?.Dispose()` está em `:803`.
4. **§4 §5.2.2 (`BotCalledData`): direção e causa erradas.** Quem se inscreve é o bot chamado, nos eventos do chamador (`BotCalledData.cs:140`, `:142`, `:143`). O problema real é outro, ver §3.
5. **§1 achado 2 e §4 §5.1.3: linhas erradas.** `BotNeutralsCheskData.ManualUpdate` está em `:27` (o §1 diz `:17`). `GClass459.EndOneMeleeAttack()` está em `GClass459.cs:258` (o §1 diz `DecisionQueue.cs:23`, a §4 diz `GClass459.cs:33`). O conteúdo dos dois achados está certo (sem chamador; sem `+=`; fila sem consumo).
6. **§4 §5.5:** `CheckIsClose = 400f` não existe em `BotAssaultDangerArea` (a constante é `DIST_TO_COME_CLOSE = 20f`, `:8`); `BotAssaultDangerArea.cs:6` é chave. `TryPointGetting` está em `BotAttackManager.cs:25`, não `:49`.
7. **§7 Autoconferência: trechos inventados.** Exemplos: `BotMinesData.ManualUpdate() { PlantedMinesCount++; }` (o real fecha o plantio após 20 s, `BotMinesData.cs:294-305`); `DecisionQueue.Enqueue(BotDecision decision)` (real `GClass537`); `BotAmbushData.cs:100` está fora do arquivo (72 linhas). A tabela diz "Conferido" em todas as linhas.
8. **§5 "Divergências":** cita "análises preliminares" e "documentações genéricas" que não existem no repositório (mesmo erro do N10). A seção é só para divergência com os nossos docs.

## 3. Achados do revisor (entram no índice quando o N11 for aprovado)
- **`OnBotStateChange` nunca entrega `Disposed`.** `BotOwner.Dispose` zera o evento (`BotOwner.cs:723`) antes de mudar o estado para `Disposed` (`:729`). Quem espera esse estado para se limpar nunca é chamado:
  - `BotCalledData.method_1` (`BotCalledData.cs:190-196`): o bot chamado para ajudar não solta o chamador morto. `Caller` fica preenchido, e `TryCall` recusa novos pedidos para sempre (`:124-127`). O bot continua inscrito em `OnEnemyAdd`/`OnMemberAdd` do grupo do chamador (`:140`, `:143`), segura o `BotOwner` morto até ele próprio morrer, e o `PanicType` original não volta. A única outra saída é o `FreeSavages` do chamador (`BotCallForHelp.cs:38-53`, via `GClass160.cs:90`), que só roda com o chamador vivo.
  - Fora do N11: `GClass431.method_3` (`GClass431.cs:60-66`, rótulo `BossBoarSniper`) também espera `Disposed` para se desinscrever do grupo do chefe.
- **Supressão com metralhadora fixa sempre para em 3 s contra inimigo conhecido.** `BotSuppressStationary.method_2` (`:86-92`) é o único lugar que escreve `LastHitTargetTime`, e nunca é inscrito (só há o `-=` em `:77`). O `GClass81.EndSuppressStationary` (`GClass81.cs:117`, rótulo `StationaryWithSuppressLayer`) encerra com `"noHit"` quando `Time.time - LastHitTargetTime > 3f`. Com o valor sempre 0, toda supressão com `EnemyInfo` termina 3 s depois de começar, acertando ou não.
- **Checagem de minas por frame, com alocação, perto de minas.** Com mina no voxel e caminho em andamento, `BotBewarePlantedMine.Update` sai sem armar o temporizador em dois pontos: a chance de ignorar (`:104-107`) e nenhuma mina à frente (`:132-135`). Nesses casos roda a cada frame de cada nó de movimento e aloca `new List<Vector3>()` (`:112`) por chamada. Efeito colateral: a chance `CHANCE_TO_IGNORE_TRIPWIRE` é sorteada de novo a cada frame, então na prática o bot quase nunca ignora a mina por muito tempo. Longe de minas, o custo é só pegar a lista do voxel.
- ~~**`DecisionQueue` cresce sem consumo.**~~ **Errado, ver [Revisão 02 §3](N11-subsistemas-combate.review-02.md):** a fila tem no máximo 1 item e trava a camada de emboscada do Tagilla. Texto original: Um item por fim de golpe corpo a corpo (`GClass459.cs:258`), sem `Dequeue` nem `HaveDeferredDecisions` chamados. O crescimento é pequeno (só melee), mas dura a vida do bot.

## 4. Veredito
A cobertura está completa e a estrutura segue o modelo, mas 37% das assinaturas e a maior parte da tabela §2 foram escritas sem copiar do código, e um dos quatro achados principais é falso. O bloco será **refeito sobre um esqueleto gerado por script** ([briefing §10](N11-N12-briefing-gemini.md)): assinaturas, chamadores e fatos de custo vêm prontos do código; o Gemini só escreve as descrições, e as §1, §2 e §4 ficam com o revisor. A 1ª versão foi guardada fora do repositório (scratchpad da sessão) e não deve ser reaproveitada.

> **Errata do revisor (2026-10-29):** a 1ª versão desta revisão dizia que `GClass205` não chama `TryPointGetting`. Chama (`GClass205.cs:106`); a busca por texto do revisor estava cortada nos 6 primeiros resultados. As listas de chamadores agora vêm do il-index, no esqueleto.

## 5. Ferramenta nova
`mods/TRL-Cortex/scripts/checar_citacoes.py <doc>`: confere cada `Arquivo.cs:N` do doc contra o código.
- **Assinatura citada:** tem de estar na linha (±1).
- **Trecho de código citado:** mesmo teste.
- **Nome citado:** tem de estar na linha, ou a linha tem de ficar dentro do método com esse nome (ponto de chamada).
- **Linha citada:** nunca pode ser vazia, só chave, só atributo ou fora do arquivo.

Saída 0 = nenhuma divergência. Limitação conhecida: um nome de tipo usado como rótulo de lista ("`GClass315` (`GClass315.cs:70`)") dá falso alarme; nesses casos, cite o membro (`GClass315.ManualUpdate`).
