# 012 — Declutter: lixo fundido pelo jogo e Collider residual

**Mod:** TRL-CoreSight
**Status:** Backlog
**Criado:** 2026-11-23

## Visão geral

O `DeclutterManager` hoje procura lixo cosmético pelo **nome da peça original** e varre o mapa **uma vez só**, no início da raid. O próprio jogo, porém, funde várias peças de lixo que compartilham material numa malha única ("objeto fundido", nome `Baked_mesh_...`) e, nesse processo, destrói o `Renderer` da peça original — mas mantém o `Collider` dela. Resultado: o `DeclutterManager` não vê nem o objeto fundido (nunca procura por ele) nem o `Collider` que sobra na peça original (hoje ele só olha pelo `Renderer`, que já não existe mais ali). Este item corrige os dois pontos, confirmados no código decompilado do EFT 0.16.9 / SPT 4.0.13 (`CW2/AdditiveMeshBaker.cs`, `GClass1042.cs`).

## Comportamento atual

- `DeclutterManager.cs:243-343` (`TimeSlicedScanRoutine`) varre a árvore de objetos do mapa **uma única vez**, disparada por `OnRaidStarted` (`DeclutterManager.cs:60-83`). Não há nova varredura depois disso.
- `EvaluateGameObject` (`DeclutterManager.cs:345-423`) só considera a peça se ela tiver pelo menos um `Renderer` válido (`DeclutterManager.cs:289,311`: `if (validRenderers.Count == 0) continue;`).
- Peças cuja malha já foi fundida (`Renderer` destruído pelo jogo, `Collider` preservado) caem exatamente nesse `continue` — nunca entram em `_trackedItems`, nunca são escondidas.
- O objeto novo criado pela fusão (`"Baked_mesh_" + nome da peça`, `GClass1042.cs:72`) nunca é procurado — o mod não sabe que ele existe.

## Comportamento desejado

1. A varredura passa a identificar e esconder também os objetos fundidos (`Baked_mesh_...`), usando a mesma categorização por palavra-chave já existente — **só** quando o nome do objeto fundido contiver uma das palavras-chave já curadas (`GarbageKeywords`, `HeapKeywords` etc.). Objeto fundido sem palavra-chave reconhecível **não** é tocado (evita esconder fusões de coisas que não são lixo cosmético).
2. Peças originais que já perderam o `Renderer` mas baterem o nome/categoria e ainda tiverem `Collider` passam a ter esse `Collider` desativado (`enabled = false`), em vez de serem simplesmente ignoradas. Nunca destruir o `GameObject` nem o `Collider` em si — só desativar, pelo mesmo padrão de reversibilidade (`RestoreItem`) já usado para `Renderer`.
3. Em vez de repetir a varredura completa do mapa (custaria percorrer de novo os ~400 mil objetos a cada repetição — o próprio log do mod mostra esse tamanho, `DeclutterManager.cs:339`), o mod passa a **ser avisado** no exato momento em que o jogo funde uma peça, interceptando o método do próprio jogo que faz a fusão (`GClass1042.Add`, `GClass1042.cs:27`). Esse método já recebe a peça original na hora da fusão — não precisa procurar nada na árvore do mapa. Isso cobre peças fundidas em qualquer momento da raid, sem custo de varredura repetida.
4. O log de fim de varredura passa a informar também quantas peças foram descartadas por falta de `Renderer` (o sinal direto de que a fusão aconteceu), além do total já logado hoje.

## Critérios de aceite

- [ ] Um objeto `Baked_mesh_...` cujo nome contenha uma palavra-chave de `GarbageKeywords`/`HeapKeywords`/etc. tem seu `Renderer` desativado pelo mod, igual a qualquer outro item rastreado.
- [ ] Um objeto `Baked_mesh_...` cujo nome **não** contenha nenhuma palavra-chave reconhecida não é tocado.
- [ ] Uma peça original que bate o nome de categoria, não tem mais `Renderer`, mas ainda tem `Collider`, tem esse `Collider` desativado.
- [ ] Desligar o mod (F12) ou trocar de modo restaura o `Collider` desativado, igual já acontece hoje com `Renderer`/`GameObject` (`RestoreItem`, `DeclutterManager.cs:198-228`).
- [ ] Uma peça fundida em qualquer momento da raid (não só no início) é identificada sem rodar uma nova varredura completa do mapa — a detecção reage ao momento da fusão, não a um temporizador que percorre tudo de novo.
- [ ] Nenhuma varredura completa adicional (além da já existente no início da raid) é introduzida por este item — custo de CPU por fusão individual deve ser O(1)/baixo, não proporcional ao total de objetos do mapa.
- [ ] O log de fim de cada varredura mostra: objetos avaliados, detritos identificados, e quantos foram descartados por falta de `Renderer`.
- [ ] Nenhuma peça protegida (`IsProtectedTarkovComponent`, `DontDisableWords`) é afetada por esta mudança — as blindagens existentes continuam valendo tanto para a peça original quanto para o objeto fundido.
- [ ] **Fika/multiplayer:** comportamento idêntico para todos os jogadores conectados — isso é puramente visual/local de cada cliente, sem sincronização de rede envolvida. `N/A: não há estado compartilhado`.
- [ ] **Estado entre raids:** `Cleanup()` (`DeclutterManager.cs:230-241`) continua limpando `_trackedItems` no fim da raid; a nova varredura periódica não deixa nenhum timer/coroutine rodando depois que a raid termina.

## Corner cases

- [ ] Fusão acontecendo fora de uma raid válida (ex.: no hub/hideout, se o jogo usar o mesmo sistema lá) — a interceptação do método do jogo não deve agir fora do contexto de raid que o `DeclutterManager` já respeita hoje (`IsInHideout`, mapa habilitado no F12).
- [ ] Duas peças de categorias diferentes (ex.: uma de `GarbageKeywords` e outra de `ShardKeywords`) compartilhando o mesmo `Material` e fundidas no mesmo `Baked_mesh_...` — o objeto fundido recebe uma categoria só (a que bater primeiro na varredura de palavras-chave); registrar essa ambiguidade, não travar nela.
- [ ] `Collider` da peça original sendo usado por outro sistema do jogo (ex.: física de debris que ainda pode ser chutado/empurrado) — desativar o `Collider` muda esse comportamento; aceitável para uma peça já sem `Renderer` nenhum (não há feedback visual de qualquer jeito), mas registrar como mudança de comportamento, não só de desempenho.
- [ ] **Limitação conhecida, não é bug deste item:** o cache interno do jogo que guarda a malha fundida (`GClass1042.Dictionary_0`/`Dictionary_1`) nunca é limpo pelo próprio jogo entre raids da mesma sessão. Se um material já foi fundido numa raid anterior, pode não existir objeto fundido novo nesta raid pra esconder — a peça original (com `Collider` residual) ainda é tratada normalmente, só o objeto fundido que pode não aparecer. Não tentar "corrigir" isso limpando esse cache do jogo — isso quebra a próxima fusão (ver spec técnica, `PA-01-01`).

## Fora de escopo

- [ ] Mudar o sistema de fusão do próprio jogo (`AdditiveMeshBaker`/`GClass1042`) — é código do jogo, não do mod.
- [ ] Remover o `Collider` de peças que **ainda têm** `Renderer` (ainda não fundidas) — essas já são tratadas pelo fluxo existente, sem mudança.

## Referências

- `references/eft-decompiled/Assembly-CSharp/CW2/AdditiveMeshBaker.cs` — gatilho da fusão (`Rigidbody.IsSleeping()`).
- `references/eft-decompiled/Assembly-CSharp/GClass1042.cs` — mecânica de fusão: cria `Baked_mesh_...` (linha 72), destrói componentes da peça original exceto `Transform`/`Collider` (linhas 85-100).
- `references/eft-decompiled/Assembly-CSharp/GarbageEmitter.cs` — confirma `SaveCollider=true`, `DontDesttroyComponents=false` para peças de lixo.
- `mods/TRL-CoreSight/modded/Core/DeclutterManager.cs` — código atual a corrigir.

## Histórico

| Data | Evento |
|---|---|
| 2026-11-23 | Item criado a partir de diagnóstico de sessão (lixo fundido não removido pelo Declutter) |
