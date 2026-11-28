# 029 — grupos-lider-chefe-guardas

**Mod:** TRL-DynamicSpawn
**Status:** Backlog
**Criado:** 2026-11-09

## Visão geral

Os grupos que o mod cria (esquadrões de PMC, Scav, Raiders, Rogues, Bloodhounds e chefes não nativos com guardas) nascem aos poucos, um membro por vez. A leitura do código mostrou dois defeitos: o mod pode criar um segundo chefe no mesmo grupo quando o líder demora a nascer (mais provável com FIKA), e um chefe não nativo nasce sem seguidores de verdade, com os guardas soltos e às vezes antes dele. Este item define a regra de liderança (decisão do usuário em 2026-11-09), corrige os dois casos e cria o estado de **grupo em formação**, que o teleporte (itens 024 e 027), o mínimo de bots (026) e o nascimento fora da bolha (030) respeitam. Origem: defeitos 5 e 6 das notas do item 023.

## Comportamento atual

- O mod escuta o nascimento do líder só durante uma pausa de 0,8 a 1,8 s. Se o líder demorar mais, o mod promove um seguidor a chefe por conta própria, sem verificar se o jogo já escolheu um chefe. Efeito: grupo com dois chefes. Confirmado pela leitura do código, não em jogo.
- Chefe não nativo e seus guardas entram na fila como itens separados, de um bot cada, e a fila dos especiais é embaralhada: um guarda pode nascer antes do chefe. Ninguém marca o chefe como chefe, então os guardas não o seguem. Confirmado pela leitura do código, não em jogo.
- O teleporte não sabe se um grupo ainda está nascendo e pode mover só os membros que já existem.

## Comportamento desejado

### Regra de liderança (decisão do usuário em 2026-11-09)

- **Grupo comum** (PMC, Scav, Raiders, Rogues, Bloodhounds: todos do mesmo tipo): o mod pede o líder primeiro e os demais membros logo em seguida, sem esperar a confirmação do líder. **Quem nascer primeiro é o líder**, que é a regra do próprio jogo. Se o membro pedido como líder atrasar e outro nascer antes, o atrasado perde a liderança e entra como seguidor. Nenhum grupo segura a onda: o grupo seguinte começa normalmente.
- **Chefe com guardas** (chefe não nativo criado pelo mod): o chefe nasce primeiro. Os guardas não são pedidos enquanto o chefe não nascer de fato; depois da confirmação, os guardas nascem perto dele e já o seguem.
  - **Prazo do chefe:** 30 s em partida solo e 150 s quando há convidado (o FIKA pode esperar até 120 s por bot). O prazo não corre durante a pausa de entrada de jogador (item 022).
  - **Prazo vencido:** a tentativa é cancelada (o chefe atrasado não pode mais aparecer) e os guardas dela são descartados. O mod faz **uma segunda tentativa** completa. Se ela também vencer, chefe e guardas são descartados de vez. **Nunca há terceira tentativa.**
  - **Aviso no console do BepInEx, mesmo com o log de debug desligado:** aviso quando a primeira tentativa falha e erro quando a segunda falha, com mapa, chefe, tentativa e tempo esperado.
  - A espera do chefe roda à parte: os outros grupos da onda seguem normalmente.
- **O mod só nomeia um líder depois de verificar que o grupo não tem um** (nem já nomeado, nem a ser nomeado pelo jogo). O mod **nunca rebaixa** um chefe. Fora do nascimento, o mod não mexe na liderança: a troca de líder na morte continua com o jogo.
- **Detector de dois chefes:** quando um grupo do mod termina de se formar, o mod conta quantos chefes vivos ele tem; se houver mais de um, registra um aviso no console do BepInEx (mesmo sem debug) com mapa, grupo e quem são os chefes. Serve para descobrir se algum outro mod ou o próprio jogo causou o problema.
- Vale para grupos criados pelo mod. Grupos nativos do jogo (bosses e Raiders das ondas nativas) seguem as regras do jogo e não passam por este estado.

### Grupo em formação

- Um grupo está em formação desde o pedido do primeiro membro até que todos os membros previstos tenham nascido, o prazo de formação vença ou o nascimento seja cancelado. Enquanto estiver em formação:
  - nenhum membro é teleportado nem removido pelo despawn;
  - os membros que ainda vão nascer contam como "a caminho" para a reposição do mínimo (item 026);
  - os membros que ainda vão nascer usam como referência o ponto do líder.
- **Prazo de formação:** os mesmos 30 s (solo) e 150 s (com convidado), sem correr durante a pausa de entrada de jogador.
- **Quando o grupo termina de se formar** com membros faltando (falha de criação ou prazo vencido), ele segue com os que existem, e o log de debug registra quantos faltaram.
- **Membro nascido fora da bolha e restante ainda por nascer:** o membro que já nasceu espera onde está; os que faltam nascem no ponto do grupo. Só depois de formado o grupo passa a ser elegível para o teleporte, e então vai inteiro para um único ponto.
- O log de debug registra, por grupo: membros previstos, quem nasceu e em quanto tempo, quem é chefe, quantos seguidores o chefe tem e se cada seguidor tem chefe.
- Vale só no host ou em partida solo; o convidado FIKA não executa a lógica de spawn.

## Critérios de aceite

- [ ] Grupo comum em raid com convidado FIKA, com o membro pedido como líder nascendo depois de outro membro: o log mostra que quem nasceu primeiro virou chefe, e o grupo termina com exatamente um chefe.
- [ ] Nenhum grupo do mod termina com dois chefes: o aviso "dois chefes" não aparece no console em raids normais.
- [ ] Chefe não nativo com guardas: o chefe nasce antes de qualquer guarda (o log mostra a ordem); ao final, a quantidade de seguidores do chefe é igual ao número de guardas que nasceram, e cada guarda mostra que tem chefe.
- [ ] Os guardas acompanham o chefe em jogo (ficam perto dele e o seguem quando ele se move).
- [ ] Chefe que não nasce no prazo: aparece o aviso da primeira tentativa no console, uma segunda tentativa é feita, e no máximo um chefe daquele tipo existe no mapa. Se a segunda também falhar, aparece o erro no console e nenhum guarda daquele chefe nasce.
- [ ] Os outros grupos da onda continuam nascendo enquanto um chefe espera.
- [ ] Enquanto o grupo está em formação, nenhum membro é teleportado: o log de debug do teleporte mostra o grupo pulado por "em formação".
- [ ] Depois de formado, o grupo é teleportado inteiro e junto, ou não é; nunca só parte dele.
- [ ] **Fika/multiplayer:** com convidado conectado, a espera dos peers (até 2 minutos por bot) não gera dois chefes nem separa o grupo, e o chefe com guardas usa o prazo de 150 s.
- [ ] **Estado entre raids:** o estado de grupo em formação e as tentativas de chefe são da raid; raid1 → sair → raid2 começa sem grupos em formação nem tentativas pendentes, inclusive depois de morte, MIA ou alt-F4.

## Corner cases

- [ ] Grupo de tamanho 1 (bot sozinho): termina a formação assim que nasce; não bloqueia o teleporte.
- [ ] O chefe de um grupo comum morre antes de os outros nascerem: os que nascem depois ficam sem chefe pelo jogo; o mod verifica que não há chefe vivo no grupo e nomeia o primeiro vivo, uma única vez.
- [ ] Todos os membros previstos morrem antes de terminar de nascer: a formação é encerrada sem erro.
- [ ] Raid termina com grupo em formação ou chefe esperando: nenhuma corrotina fica viva e nenhum erro é registrado.
- [ ] Pausa de entrada de jogador (item 022) durante a formação ou a espera do chefe: o grupo continua nascendo se já foi pedido, e os prazos não vencem por causa da pausa.
- [ ] Chefe da primeira tentativa terminando de nascer depois do cancelamento: o jogo o retira do mapa e ele não conta; não pode haver dois chefes iguais.
- [ ] Chefe que nasce já marcado como chefe pelo jogo: o mod não o nomeia de novo.
- [ ] Chefe morto (antes ou depois de os guardas nascerem): **alterado pelo item 031 em 2026-11-10** — chefe morto → um guarda vira líder; se esse guarda morrer, outro guarda vira líder (o mod espera 2 s pela troca do jogo, checa antes e nunca rebaixa).
- [ ] Bots do jogo misturados com os do grupo: não entram na contagem do grupo.
- [ ] Interação com o item 024: chefe com guardas é todo "especial" e nunca é teleportado; o estado de formação não muda isso.

## Fora de escopo

- [ ] Mudar o tamanho dos grupos ou a distribuição por preset.
- [ ] Mudar a IA dos seguidores ou a troca de líder na morte (é do jogo e de SAIN/ORBIT/Cortex).
- [ ] Interceptar a nomeação de líder do jogo ou de outros mods (decisão do usuário em 2026-11-09: em vez disso, o mod verifica antes de nomear e detecta dois chefes).
- [ ] A regra de combate no teleporte — item 027.
- [ ] A escolha do ponto de nascimento do grupo — item 030.

## Referências

- Notas do item 023, defeitos 5 e 6: [023-defeitos-reanalise-cortex-00-notas.md](../023-defeitos-reanalise-cortex/023-defeitos-reanalise-cortex-00-notas.md).
- [016-elite-nao-nativo-clona-boss/](../016-elite-nao-nativo-clona-boss/) — chefe não nativo com guardas.
- [022-pausar-ondas-durante-join-peer/](../022-pausar-ondas-durante-join-peer/) — espera de peers do FIKA.
- [024-raiders-fora-limite-despawn/](../024-raiders-fora-limite-despawn/) e [027-teleporte-combate-limpeza/](../027-teleporte-combate-limpeza/) — consomem o estado de grupo em formação.

## Histórico

| Data | Evento |
|---|---|
| 2026-11-09 | Item criado a partir das decisões do usuário sobre as notas do item 023, incluindo a regra de grupo em formação |
| 2026-11-09 | Ajuste pós-spec técnica: se houver promoção por prazo vencido, o promovido segue chefe e o líder tardio vira seguidor |
| 2026-11-09 | Revisão `/review-spec` — 4 gaps corrigidos (grupos nativos fora do estado, prazo de formação movido de fora de escopo para o comportamento desejado, critério do líder tardio verificável, regra do líder que reassume) + 0 corner cases; 1 trecho marcado com `<!-- review: -->` |
| 2026-11-09 | Corner case do líder lento: a onda espera até 20 s e a formação continua separada (review técnica 01, PA-01-01) |
| 2026-11-09 | **Regra de liderança redefinida pelo usuário:** grupo comum = quem nasce primeiro lidera, sem espera do líder e sem segurar a onda (remove a espera de 20 s); chefe com guardas = chefe primeiro, guardas esperam a confirmação, prazo 30/150 s, uma segunda tentativa e nunca terceira, aviso/erro no console; o mod só nomeia líder depois de verificar que não há um e nunca rebaixa; detector de dois chefes; fase 2C deixa de depender de log. Prazos 30/150 s confirmados. |
| 2026-11-10 | Regra dos guardas alterada pelo item 031 (CR-01-01): chefe morto → um guarda vira líder; se esse guarda morrer, outro guarda vira líder |
