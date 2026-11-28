# 011 — Corrigir Bots Congelados em Pé na Morte (Colapso de Ragdoll Ativo)

**Mod:** VisceralCombat  
**Status:** Backlog  
**Criado:** 2026-09-27  

## Visão geral

Garante que todo bot eliminado caia no chão de forma natural, realista e consistente, corrigindo o problema em que bots morrem e permanecem rígidos e congelados em pé como manequins. O item ajusta a transição de rigidez muscular do ragdoll ativo, cria salvaguardas contra falhas de animação de agonia e impede o adormecimento cinemático prematuro de corpos suspensos.

## Comportamento atual

Ao sofrer um disparo fatal com a opção de ragdolls ativos ligada, o mod qualifica o bot para o ciclo de agonia. Para isso, ele reativa o componente de animação do corpo e aplica rigidez muscular física para tentar sustentar a pose enquanto um clipe de agonia é executado.

Contudo, na versão atual do jogo, o clipe de agonia pode não ser acionado (devido à camada de animação de morte não existir mais no formato legado do mod) ou ser intencionalmente pulado (como no caso de sorteio em tiros na cabeça). Quando isso acontece, o corpo fica sustentado pela alta rigidez muscular virtual na última pose em que estava vivo (em pé). Logo em seguida, a rotina de repouso físico constata que o corpo não está se movendo e desativa a gravidade dos ossos (marcando-os como cinemáticos), cimentando o cadáver em pé permanentemente no cenário da raid.

## Comportamento desejado

1. Nenhum bot deve permanecer em pé ou rígido no ar após a morte sob qualquer circunstância.
2. Caso a animação de agonia não possa ser tocada ou falhe, a rigidez muscular deve ser zerada imediatamente, permitindo que a gravidade e o impulso do tiro derrubem o corpo no chão pelo ragdoll físico nativo.
3. Quando a animação de agonia tocar com sucesso, a musculatura física deve decair suavemente até zero (colapso progressivo), garantindo que o bot perca as forças e desabe sobre o terreno.
4. A rotina de repouso físico (sleep do ragdoll) só deve travar a física do corpo se ele estiver efetivamente em repouso no solo (tronco/pélvis assentados no chão), nunca enquanto estiver suspenso em pé.
5. Tiros subsequentes recebidos por um corpo agonizante devem cessar imediatamente a rigidez muscular restante, colapsando o corpo instantaneamente.

## Critérios de aceite

- [ ] Todo bot eliminado a qualquer distância, calibre ou parte do corpo deve desabar e repousar completamente no chão, sem permanecer rígido em pé.
- [ ] Em tiros fatais na cabeça ou no torso onde a agonia é sorteada, o decaimento da força muscular é garantido até o colapso total do corpo.
- [ ] O sistema de repouso físico só adormece o corpo (kinematic sleep) se o cadáver estiver deitado no solo, evitando estátuas congeladas no ar.
- [ ] Tiros adicionais no corpo durante a transição de morte interrompem a rigidez muscular na hora e aceleram a queda física.
- [ ] **Fika/multiplayer:** A queda e acomodação física do corpo ocorrem de maneira consistente no host e nos clientes remotos, sem divergência onde um jogador vê o corpo caído e outro o vê em pé.
- [ ] **Estado entre raids:** Timers de agonia, listas de corpos monitorados e estados musculares são limpos no início e fim de raid, sem retenção de estado entre sessões.

## Corner cases

- [ ] **Morte em posição agachada ou deitada:** O corpo não deve "estalar" para a pose ereta antes de cair; a física deve continuar a partir da pose em que o tiro foi recebido.
- [ ] **Rajada de tiros rápidos (burst-fire):** O primeiro tiro inicia o estado de morte e os tiros seguintes não devem causar reinício de rigidez muscular ou anomalias de posicionamento.
- [ ] **Morte em escadas, rampas e desníveis acentuados:** O corpo deve rolar/deslizar conforme a gravidade e não ficar cimentado no ar na metade do desnível.
- [ ] **Morte por fontes contínuas/não-balísticas (fogo, sangramento, veneno):** O corpo deve tombar diretamente sem acionamentos espúrios de força muscular ereta.

## Fora de escopo

- [ ] Criação ou importação de novas malhas 3D de modelos ou novos clipes de animação nos asset bundles externos.
- [ ] Alterações nas tabelas de probabilidade de desmembramento por calibre (escopo exclusivo do Item 004).

## Referências

- [`KillPatch.cs:769-805`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Combined.Patches/KillPatch.cs#L769-L805) — Setup do ciclo de morte e rigidez do PuppetMaster.
- [`RagdollHelperClass.cs:161-383`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs#L161-L383) — Lógica de animação de agonia e caso de tiro na cabeça.
- [`RagdollHelperClass.cs:673-745`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs#L673-L745) — Rotina de adormecimento (`SleepCorpseWhenAtRest`).

## Histórico

| Data | Evento |
|---|---|
| 2026-09-27 | Item criado via `/add-backlog-item` e spec funcional elaborada via `/create-spec` |
