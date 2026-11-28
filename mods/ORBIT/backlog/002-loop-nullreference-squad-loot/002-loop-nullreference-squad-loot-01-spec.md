# 002 — Loop de NullReferenceException em LootContainerAction.SumSquadLootedAlive

**Mod:** ORBIT
**Status:** Backlog
**Criado:** 2026-10-18

## Visão geral

Numa raid real de headless, o log do servidor (`LogOutput-headless.log`) registrou um `NullReferenceException` repetido 39.720 vezes consecutivas, começando num ponto específico da raid e nunca mais parando até o fim do arquivo. A pilha de chamada passa diretamente pelo tick principal de atualização de IA de todos os bots (`BotsController` → `AICoreControllerClass.Update` → `Fika.Core...BotStateManager.Update` → `Orbit.Core.OrbitManager.Update` → `Orbit.Core.ActionManager.Update` → `LootContainerAction.Update/UpdateAgent/CheckExtractTrigger` → `SumSquadLootedAlive`). Isso é um candidato muito forte pra explicar bots "congelados"/parados de se mover, relatado pelos jogadores na mesma raid.

## Comportamento atual

1. `LootContainerAction.SumSquadLootedAlive(Squad squad, out int aliveCount)` (`Orbit/Tasks/Actions/LootContainerAction.cs:222-239`) itera `squad.Members`, somando o loot de cada membro vivo.
2. Em algum momento da raid analisada, essa chamada passa a lançar `NullReferenceException` todo tick, sem nunca se recuperar — 39.720 ocorrências idênticas no log, do ponto em que começou até o fim do arquivo capturado.
3. O build instalado não tem informação de linha nos stack traces (`(at <guid>:0)`), então não é possível apontar com certeza qual expressão exata lança o null — só confirmar QUAL método. Leitura do código-fonte (`mods/ORBIT/modded/Orbit/Tasks/Actions/LootContainerAction.cs:222-239`) mostra que o corpo visível do método já trata `squad == null`, `m == null` e `go == null` explicitamente; `squad.Members` é `readonly` e inicializado inline em `Squad` (`Orbit/Entities/Squad.cs:16`, nunca pode ser `null` por construção) e `Agent.Player`/`Agent.Bot` também são `readonly` capturados na construção (`Orbit/Entities/Agent.cs:22-23`) — então a causa provável não é um dos campos óbvios, e sim algo como um objeto Unity "destruído mas não nulo" (`m.Player` referenciando um `GameObject`/`Component` já destruído) sendo acessado de um jeito que lança exceção em vez de simplesmente comparar como nulo.
4. Esse momento do log coincide (temporalmente, por análise de posição relativa no arquivo — não confirmado por timestamp exato) com a janela entre a morte de um jogador humano e sua reconexão à mesma raid (ver item 028 do FIKA, aberto na mesma investigação). Não há confirmação de causalidade, só correlação de timing.

## Comportamento desejado

1. `SumSquadLootedAlive` (e qualquer outro ponto do ORBIT com o mesmo padrão de acesso) não deve lançar excepeção não tratada mesmo quando um membro do squad referencia um objeto Unity destruído/inválido — deve tratar esse membro como "não contável" (igual já faz pra `m == null`/`go == null`) e seguir adiante.
2. Uma falha nesse método (ou em qualquer método no caminho do tick principal de IA) nunca deve impedir a atualização de IA de bots não relacionados na mesma ou em ticks subsequentes — precisa de uma rede de segurança (try/catch no nível certo do pipeline, ou correção na origem) que garanta que um squad/agent corrompido não trava o progresso do resto da simulação de bots pro resto da raid.
3. Investigar se existe uma causa raiz identificável e corrigível no ORBIT (ex.: um Agent/Squad não sendo limpo corretamente quando o jogador associado passa por um evento anômalo, como morte seguida de reconexão) — se sim, corrigir na origem em vez de só capturar a exceção.

## Critérios de aceite

- [ ] Uma raid de longa duração com pelo menos um jogador morrendo e reconectando à mesma raid não produz mais o loop de `NullReferenceException` em `SumSquadLootedAlive` (verificável revisando o `LogOutput` do headless após o teste).
- [ ] Se a condição que causa o null ainda ocorrer por algum motivo, ela gera no máximo 1 log de erro (não um loop infinito) e a IA do(s) bot(s) afetado(s) continua funcionando nos ticks seguintes.
- [ ] Bots não relacionados ao squad/agent problemático continuam se movendo e reagindo normalmente mesmo se um squad específico tiver dados corrompidos.
- [ ] **Fika/multiplayer:** a pilha do erro passa por `Fika.Core.Main.Components.BotStateManager.Update()` antes de chegar no tick do ORBIT — ou seja, o ponto de integração com o FIKA já existe e É o caminho que propaga a falha pro resto da simulação. Critério verificável: numa raid coop com múltiplos jogadores humanos (incluindo um que reconecta após morrer, replicando o cenário suspeito do item 028), bots continuam reagindo normalmente (perseguindo, atirando, se movendo) por toda a duração da raid, sem o loop de exceção.
- [ ] **Estado entre raids:** N/A esperado — squads/agents deveriam ser recriados do zero em toda raid nova via `SquadData`/`EntityStorage`. <!-- review: confirmar na spec técnica se `SquadData`/`EntityStorage`/qualquer registry do ORBIT usa campo `static` que sobreviveria ao fim de uma raid — não verificado ainda, N/A fica frágil até essa confirmação. -->

## Corner cases

- [ ] Squad com todos os membros mortos/inválidos simultaneamente — `SumSquadLootedAlive` deve retornar `0f`/`aliveCount = 0` sem lançar, não travar.
- [ ] Objeto Unity "fake null" (destruído mas referência C# não nula) especificamente em `m.Player` ou no `GameObject` dele — cenário suspeito principal, precisa de teste dedicado (ex.: forçar a destruição do `Player` de um bot/jogador no meio do tick e confirmar que o ORBIT não quebra).
- [ ] Reproduzir o cenário gatilho suspeito (jogador morre + reconecta na mesma raid, ver item 028 do FIKA) com ORBIT ativo e confirmar se o loop realmente se repete — isso decide se a correlação observada é causal ou coincidência.
- [ ] Squad cujo `Objective`/outra referência interna (não só `Members[i]`) aponta pra um objeto Unity destruído — a blindagem proposta não deve ficar restrita só ao loop de `SumSquadLootedAlive`; outros métodos de `LootContainerAction`/`WaypointSystem`/`GotoObjectiveStrategy` que acessam `squad.Members[i].Player` no mesmo padrão (`MovementSystem.cs:1057`, `WaypointSystem.cs:1970`, `GotoObjectiveStrategy.cs:536/548/1427/1443` — todos já fazem `squad?.Members == null` mas nenhum parece checar o `Player` individual do mesmo jeito) merecem a mesma auditoria.

## Fora de escopo

- [ ] Corrigir o bug de reconexão do FIKA em si (item 028, mod FIKA) — tratado em item próprio; este item cobre só a robustez do ORBIT contra o sintoma (não travar a IA pra sempre), independente de qual mod/cenário o dispara.

## Referências

- Log completo: `D:\Drive\Google Drive\Users\Erick Saraiva\Downloads\Investigação\parte 9\LogOutput-headless.log` (primeira ocorrência do loop, repetição ininterrupta até o fim do arquivo capturado).
- `mods/ORBIT/modded/Orbit/Tasks/Actions/LootContainerAction.cs:222-239` (`SumSquadLootedAlive`).
- `mods/ORBIT/modded/Orbit/Entities/Squad.cs:16` (`Members` é `readonly`, nunca nulo).
- `mods/ORBIT/modded/Orbit/Entities/Agent.cs:22-23` (`Player`/`Bot` são `readonly`, capturados na construção).
- Item 028 do FIKA (`028-reconexao-raid-apos-morte`) — cenário suspeito de gatilho, aberto na mesma investigação.

## Histórico

| Data | Evento |
|---|---|
| 2026-10-18 | Item criado via `/add-backlog-item` a partir de investigação de log real disparada por relato do usuário (bots travados numa raid real). |
| 2026-10-18 | Revisão `/review-spec` — critério "Fika/multiplayer" reescrito (N/A frágil → verificável, citando o ponto de integração real via `BotStateManager.Update`); critério "Estado entre raids" marcado `<!-- review: -->` (N/A ainda não confirmado por leitura de código); adicionado 1 corner case (auditar os outros pontos do ORBIT com o mesmo padrão de acesso a `squad.Members[i].Player`). |
