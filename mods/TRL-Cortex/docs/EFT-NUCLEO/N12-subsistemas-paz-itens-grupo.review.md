---
title: EFT núcleo — N12 — Revisão 01 da entrega do Gemini
date: 2026-10-29
authors: [Saraiva, Claude]
status: 🟢 Vivo
---

# N12 — Revisão 01 (Claude) — **devolvido para correção curta**

> Revisa `N12-subsistemas-paz-itens-grupo.md` (gravado em 2026-10-29 21:35, Gemini 3.8 Flash, 1095 linhas). A parte mecânica passou; a §6 (respostas) tinha citações inventadas e duas conclusões contrárias ao código, e três seções do catálogo têm descrições deslocadas. O revisor reescreveu a §6 e corrigiu o que dava; o resto volta ao Gemini ([briefing §11](N11-N12-briefing-gemini.md)). Níveis: ✅ provado, 🔶 inferido, ❓ suposição.

## 1. Verificações
| Checagem | Resultado |
|---|---|
| `checar_cobertura.py --sem-const` | ✅ 517 itens, 0 faltando, 0 frases-padrão, 0 marcadores. Mas ✅ o script não via que 27 linhas de constantes **ficaram sem descrição** (ele apagou o marcador em vez de preencher) |
| `checar_citacoes.py --prova` na entrega | ✅ 0 divergências, **mas o script tinha um buraco** (não conferia citação no formato `` `Arquivo.cs:N`: `código` ``). Corrigido; com o script novo a mesma entrega dá 6 trechos que não batem |
| Escopo (árvore inteira, arquivos mais novos que o briefing) | ✅ só o doc do N12. As builds e o código do ICM V5 que mudaram vêm da outra sessão |
| Partes geradas intactas (comparação com esqueleto novo) | ✅ nenhuma linha gerada sumiu ou mudou; só as 27 constantes perderam o `— ✍️` |
| Amostra das descrições (1 em 25, 18 membros, contra o código) | 11 certas, 5 incompletas ou enganosas, **2 erradas** (11%) |
| Natureza da descrição × tipo declarado (novo, doc inteiro) | ❌ 8 descrições de outro tipo de membro, em 3 seções |
| `\n` literais, `git status` do Gemini | ✅ 0 · ✅ só o doc |

## 2. Erros de fato
1. **A "prova" foi cumprida na forma, não no sentido.** O `--prova` exige um trecho de código na descrição, e o Gemini colou um trecho qualquer da linha. Dois casos:
   - `BotItemTaker.method_7`: "insere item na fila", citando `ThrownItems.Remove(item);` (que remove).
   - `BotDeadBodyWork.method_4`: o "caso" citado é a trava de 3 s, e a descrição esconde que o método escolhe o corpo mais próximo e calcula caminho (`BotPathFinderClass.FindPath`).
2. **Descrições deslocadas.** Em `BotPersonalStats` cerca de 20 dos 40 campos têm a descrição de outro campo (`LifeTime`, um `float`, "Dicionário mapeando IDs"; `TotaTimeInCover` "Flag booleana"; `Owner` "Evento emitido…"; `HaveGrenadesStart`, o número de granadas ao nascer, "indicador de morte por granada"). Também `BotPlanDropItem.PeriodGo` ("Construtor…") e `Class266.method_0` ("Timestamp…").
3. **27 constantes sem descrição.** Ele apagou o `— ✍️ DESCREVER` das linhas `public const` em vez de preencher.
4. **Citações que não existem na §6** (as 6 que o script novo pegou):
   - o corpo de `BotItemTaker.ManualUpdate` (`{ method_4(); }`; o real começa com `if (HaveItemToTake())`);
   - o corpo de `BotPeaceLook.ManualUpdate`;
   - `ShootToTarget(IPlayer target, Vector3 point, Vector3 from)` (real: `ShootToTarget(EnemyInfo person, Vector3? pos = null)`);
   - `GetIndex(BotOwner owner)` (real: `GetIndex(float d)`, faixa de distância);
   - os delegados `Action<Item, IPlayer>`/`method_1` do `BotItemTaker` (reais: `GDelegate15`/`GDelegate16`, `method_12`/`method_3`);
   - o `OnPlayerDead` do chefe encurtado em vez de copiado.
5. **§6.1:** dois chamadores inventados (`BotHealingBySomebody.ManualUpdate` "pelo nó de espera médica" e `BotFollower.Update` "pelos nós de escolta" não têm chamador) e dois nós errados (`BotPlanDropItem` é `GClass264`, não `GClass270`; `BotPriorityAxeTarget` é `GClass246`, não `GClass201`). Onde ele colou o il-index (3 itens) acertou; onde não colou, errou. A mesma troca está na última coluna da §2.
6. **§6.2/§6.6, conclusões contrárias ao código:**
   - "`DeadBodyData` vaza em eventos globais de tiro": o `ShootData` é do próprio bot.
   - "a morte do chefe comanda autonomia e agressividade vingativa": o evento `OnBossDead` não tem inscritos.
   - "`BotPlayerFollowData.method_6` desinscreve corretamente": `Bots.OnPlayerRemove` nunca é removido.
7. **§6.4:** "nenhum estático acumula". Falso: o `BotPersonalStats.Init` alimenta a lista estática `GClass628.List_0`, que nunca é esvaziada (achado 1 abaixo).
8. **§6.5:** "raycasts" em `BotDeadBodyWork` (o arquivo não tem `Physics`, `Raycast` nem `Linecast`); "varre itens soltos no raio de visão" (o `BotItemTaker` percorre só o conjunto `ThrownItems`); "extremamente rudimentar e custoso" e "substituir pelo LootingBots" sem medição.
9. **§6.1, "consomem zero CPU e podem ser desativados sem qualquer impacto":** sem medição e sem prova (❓).

## 3. O que o revisor corrigiu
- §1, §4 e §6 escritas pelo revisor (§6 inteira refeita, com il-index colado nos achados).
- §2: 3 linhas da última coluna (`BotFollower`, `BotPlanDropItem`, `BotPriorityAxeTarget`) e a do `BotPersonalStats`.
- 6 descrições de membro e a do tipo `BotPersonalStats`: `BotDeadBodyWork.method_4`, `BotItemTaker.method_7`, `BotFollower.method_3` e `OnBossDead`, `BotPersonalStats.Init` e `IsEnable_1`.
- Pontuação dupla `.. chamadores` virou `. chamadores` no doc inteiro.

## 4. O que volta ao Gemini ([briefing §11](N11-N12-briefing-gemini.md))
- Refazer as descrições de **todos os campos e métodos de `BotPersonalStats`**, de `BotPlanDropItem` e de `Class266`, lendo o código campo a campo.
- Descrever as **27 constantes** (uma frase com o que é e a unidade).
- Entregar com o `--prova` zerado: agora ele reprova membro sem descrição e descrição de tipo incompatível.

## 5. Achados do N12 (vão para o índice na aprovação)
1. ✅ **Cada bot ativado entra numa lista estática que nunca é esvaziada, segurando o `BotOwner`** (`GClass628.List_0`, alimentada por `BotPersonalStats.Init`). 🔶 Alcançável pelo resto da vida do processo, entre raids. ❓ Peso por bot não medido. Candidato forte ao OOM do headless.
2. ✅ A **telemetria** do `BotPersonalStats` fica inerte no jogo normal (`IsEnable` sempre falso) e ele não toca placar, dogtag nem quest. **Errata ([Revisão 02 §4](N12-subsistemas-paz-itens-grupo.review-02.md)):** isto estava incompleto; `ShootToTarget` roda sem `IsEnable` e o contador de tiros por alvo alimenta a mira.
3. ✅ `BotFollower` assina `OnPlayerDead` do chefe e nunca remove (`BotFollower.cs:171`); `OnBossDead` não tem inscritos.
4. ✅ `BotPlayerFollowData` deixa `Bots.OnPlayerRemove` inscrito (`BotPlayerFollowData.cs:132`); só no seguimento por sinalizador (raro).
5. 🔶 Sprint do seguidor de jogador oscila a cada 4 s (`BotPlayerFollowData.cs:204-212`).
6. ✅ Código sem uso: `BotHealingBySomebody.ManualUpdate`, `BotFollower.Update`, `BotPersonalStats.KillTarget` e `BotPersonalStats.method_0` (gravação do `.botStat`).
7. ✅ Custo do loot vanilla: `BotDeadBodyWork.method_4` a cada 3 s com cálculo de caminho; `BotItemTaker.RefreshClosestItems` só sobre `ThrownItems`, a cada 2 s (60 s quando não cabe).
8. ✅ Fechados, não vazam: `DeadBodyData` (evento do próprio bot), `BotItemTaker` (remove no `Dispose`).

## 6. Ferramentas: o que esta revisão mudou nos scripts
- `checar_citacoes.py` não conferia citações no formato `` `Arquivo.cs:N`: `código` ``. **Corrigido.**
- Novo no `--prova`: reprova membro sem descrição e descrição de tipo incompatível com o declarado (dicionário, conjunto, lista, flag, evento, timestamp, construtor). Calibrado: 0 falso alarme no N11.
- Limite que continua: o script prova que o trecho existe, não que sustenta a afirmação (caso `method_7`). Isso fica com a amostra do revisor.

## 7. Veredito
A parte mecânica está boa, mas a §6 do Gemini, a mais importante, só saiu correta onde ele colou a saída do il-index. O bloco volta para uma **correção curta e localizada** (3 seções e 27 constantes). Depois disso, recomendo aprovar.
