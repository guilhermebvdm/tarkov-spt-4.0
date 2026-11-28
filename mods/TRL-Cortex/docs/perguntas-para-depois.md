---
title: TRL-Cortex — Perguntas para pensar depois
date: 2026-11-01
authors: [Saraiva, Claude]
status: 🟡 vivo (acrescentar conforme surgem)
---

# TRL-Cortex — Perguntas para pensar depois

> Perguntas do usuário anotadas durante a reanálise, para estudar quando ela terminar (ou quando o bloco certo chegar). Ainda não estão respondidas. Ao lado de cada uma está o que já se sabe e onde procurar.

## 1. Mecânicas criadas para o jogador podem ir para os bots? (2026-11-01, durante o S04 do SAIN)

**Exemplos do usuário:** subir escada vertical, curar um aliado, correr agachado ou deitado, "e outros".

**Mods do repositório onde essas mecânicas vivem hoje:**

| Mecânica | Mod | Observação inicial |
|---|---|---|
| Subir escada vertical | `mods/Climbable Ladders`, `mods/TRL-FikaSync-ClimbableLadders` | O bot anda pela malha de navegação. A escada precisa de uma ligação na malha (como as portas do Waypoints, W02) e de uma ação que suba. |
| Curar um aliado | `mods/TRL-ImmersiveCombatMedicine` (ICM) | O ICM já trabalha com o bot caído (camada BigBrain com prioridade 90, BIGBRAIN O2). O SAIN cura o próprio bot de graça (S03 §3.4). |
| Correr agachado ou deitado | `mods/TRL-StancesAndMobility` | O bot usa o mesmo `Player`/`MovementContext` do jogador; o SAIN já mexe em postura e velocidade (S08). |
| Posições da arma (stances): **High Ready**, **Low Ready**, lateral/custom (acrescentado pelo usuário em 2026-11-01) | `mods/TRL-StancesAndMobility/modded` (enum `Stance`: `Default`, `Stance1` = High Ready, `Stance2` = Low Ready, `Stance3` = lateral, em `Plugin.cs:51-57`) | O mod já sincroniza a stance no FIKA (`Networking/StanceSyncPacket.cs`, `ObservedStanceAnimator.cs`), então o jogador remoto já é desenhado com ela. Para o bot falta a decisão (patrulha em Low Ready, High Ready ao entrar em cômodo, levantar a arma ao ver inimigo) e conferir se os patches de rotação e de câmera testam o jogador local. Vários arquivos de `Patches/` citam `IsYourPlayer`/`MainPlayer`. Liga com a doutrina CQB do Cortex. |

**O que decidir no estudo, mecânica por mecânica:**
1. **O mod só age no jogador local?** Muitos patches testam `IsYourPlayer` ou o `MainPlayer` (AP-02). Quando testam, a mecânica não chega ao bot mesmo que a IA queira usá-la.
2. **A IA sabe quando usar?** O bot precisa de uma decisão (quando subir, quando curar o colega, quando correr agachado) e de uma ação na camada do Cortex.
3. **O caminho existe?** Escadas e passagens precisam estar na malha ou ter ligações próprias. Isso se liga à pergunta 1 do Waypoints, sobre pular e escalar.
4. **No FIKA, a ação aparece para os convidados?** O bot roda no host; a animação e o estado precisam ser sincronizados (bloco do FIKA, item 8 do procedimento).
5. **Custo:** a mecânica feita para um jogador vai rodar para N bots.

**Onde procurar quando chegar a hora:**
- o S08 do SAIN (movimento, postura, pulo e escalada);
- o S12 do SAIN (medicina e a cura de graça);
- o patch de cada mod (o alvo e o teste de "jogador local");
- a análise do FIKA.

## 2. Perguntas do Waypoints (2026-11-01)

Anotadas em [`WAYPOINTS/90-conclusao.md`](WAYPOINTS/90-conclusao.md#perguntas-em-aberto-para-pensar-depois-do-usuário-2026-11-01):
1. O bot pula ou escala obstáculos? Existe rota para isso? Resposta parcial no [S03 §3.2](SAIN/S03-camadas.md): o SAIN pula só no avanço agressivo (rush).
2. A malha do Waypoints é maior e mais segura?
3. Essa área ajuda cobertura, flanco e furtividade?

## 3. Corrigir os ganchos do SAIN no BotMeter (2026-11-01)

Anotado no `mod-backlog.md` do TRL-BotMeter ("Anotado para depois"). Detalhe no [S02 §10](SAIN/S02-ciclo-de-vida-custo.md). O usuário decidiu fazer isso depois da reanálise. **Atualização (2026-11-04):** sem prioridade; o foco é desmontar e planejar.

## 4. Bot dentro da moita fica cego e preso (2026-11-01, durante o S07 do SAIN)

**Relato do usuário:**
- O SAIN não deixa o bot ver através da moita. **Isso é bom:** evita o bot matar o jogador do outro lado da moita de forma injusta.
- **O problema:** quando o bot **entra** na moita, fica completamente cego, não vê inimigos e às vezes não sabe sair de lá.
- **O ideal:** manter "não vê através da moita", mas, **quando o próprio bot está dentro da moita, ele vê para fora**.

**O que já se sabe (conferido no código):**
1. **Do SAIN:** o raio de linha de visão (`_losParams` em `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:15`) usa a máscara terreno + paredes + **folhagem** (`HighPolyWithTerrainNoGrassMask`, `LayerMaskClass.cs:104`). Folhagem vira parede, grama não. O raio sai do olho do bot (`VisionRaycastJob.cs:140`). Com o olho dentro da moita, as folhas em volta cortam todos os raios. É o mesmo mecanismo que dá o lado bom (não ver através). Hipótese a provar em jogo: os raios batem nos colisores da própria moita (ou de moitas vizinhas encostadas).
2. **Do jogo base:** o bot com mais de 70% do corpo dentro de folhagem enxerga **5× mais devagar** (`method_10` em `EnemyInfo.cs:815-822`, `INSIDE_BUSH_COEF` = 0,2, `BotGlobalLookData.cs:148`). Os dois efeitos se somam.
3. **O sinal para a regra já existe:** o jogo sabe quando o bot está dentro da moita (`Owner.AIData.IsInTree` e `FoliageIntersectionPercent`, os mesmos que o `method_10` lê).
4. **O SAIN declara incompatibilidade com o mod `BushNoESP`** (`SAINPlugin.cs:19`), porque faz o próprio controle de moita.

**Ideia de regra para o Cortex (a decidir):**
- quando o bot está dentro da moita, ignorar os acertos de folhagem **perto do olho** (o primeiro trecho do raio, por exemplo até 1,5 a 2 m, ou só os colisores da moita em que ele está);
- folhagem mais longe continua bloqueando, então o bot ainda não vê através de uma moita do outro lado;
- rever o fator vanilla de 5× mais lento (talvez só uma penalidade leve);
- decidir se vale para o caso inverso (inimigo dentro da moita visto de fora): o vanilla já tem o "verde transparente" para isso (N06a).

**"Não sabe sair":** é problema de movimento e destravamento.
- **Visto no S08** ([§3.3 e §7.2](SAIN/S08-movimento.md)): o SAIN só detecta "travado" quando o bot está **andando** e não chega na esquina; aí escala, pula e recalcula. Um bot **parado** dentro da moita (segurando posição, cego) não aciona nada. A classe de destravamento que teleportaria o bot está desligada (código morto). Não existe lógica de "sair da moita".
- Falta conferir no W01 do Waypoints se a moita pode ficar fora da malha ou numa ilha dela.
- **Visto no S13** ([§4.3](SAIN/S13-patches-gerais-utilitarios.md)): a posição "na malha" do SAIN usa o x e o z do próprio bot com a altura do ponto achado, então não fica sobre a malha quando o bot está até ~1 m fora dela, e o status diz "na malha" mesmo assim. O movimento do S08 começa o caminho desse ponto. **Hipótese forte:** dentro da moita (ou colado numa quina), o bot fica um pouco fora da malha, o cálculo de caminho falha e ele não sai. Teste sugerido: com a depuração de navegação, ver se o bot preso está fora da malha e se `CanGoToPoint` falha.
- Para o Cortex: destravamento por estado (sem progresso, sem visão útil ou dentro de folhagem → ir ao ponto livre mais próximo), conclusão S8-C2.

**Onde mexer quando chegar a hora:** a visão do Cortex (raios em lote, S4-C*), ou um ajuste pontual no `VisionRaycastJob` do fork do SAIN, se ele continuar em uso até lá.

## 5. Papel no grupo pela arma: progressão e flanco (2026-11-01, durante o S11 do SAIN)

**Ideia do usuário:** no grupo, o tipo de progressão ou flanco depende da arma que cada bot está usando:
- **fuzil de precisão (sniper / DMR):** flanqueia **mais afastado** do alvo e, em geral, **não puxa a frente** em cômodos;
- **escopeta e submetralhadora:** **puxam a frente** no CQB (entrada em cômodos, curta distância);
- **metralhadora:** prioridade ao **fogo de apoio** (supressão enquanto os outros se movem);
- e assim por diante (fuzil de assalto como coringa, pistola só de emergência etc.).

**O que já existe no SAIN (conferido no código):**
1. **O SAIN tinha a mesma ideia e não terminou.** Existe o enum de papel `ESquadRole` (`Assault`, `Support`, `Sniper`, `Leader`, em `SAIN/Models/Enums/ESquadRole.cs:3-10`) e o dicionário `Roles` no esquadrão (`Squad.cs`, S11 §4.1), mas **nada preenche nem lê** esse dicionário.
2. **A classe da arma já é conhecida por bot** (`EWeaponClass`, S09 §8.2) e já muda comportamento:
   - alcance de combate por classe (`EngagementDistance` em `ShootSettings.cs:341-354`): escopeta e pistola 50 m, submetralhadora 70 m, carabina e metralhadora 125 m, fuzil de assalto 150 m, DMR 175 m, sniper 300 m. Decide o "ficar e atirar" (S09 §4.2);
   - metralhadora: rajada própria ao suprimir e supressão mais "grudada" (S10 §2.3, §4.1);
   - troca de arma pela distância (S10 §2.1, só num caso raro).
3. **Mas o grupo não usa a arma para nada:** as duas manobras reais (S09 §6) e a busca (S11) não olham a classe da arma.

**Como encaixaria no Cortex (a decidir):**
- o líder (ou o grupo) atribui papéis pela arma **atual** de cada um, e reatribui quando alguém troca de arma ou cai;
- cada papel tem uma doutrina de movimento:
  - ponta (SMG/escopeta): entra primeiro, curta distância, pouca espera;
  - apoio (metralhadora): posição com campo de tiro, suprime durante o lance dos outros;
  - atirador (sniper/DMR): ponto elevado ou afastado, cobre o flanco de longe, não entra em cômodo;
  - fuzil de assalto: segue a ponta ou faz o flanco médio;
- liga com S9-C2 (manobras de grupo), S10-C3 (supressão coordenada), S11-C1 (busca por área) e com as stances das perguntas §1 (Low Ready na progressão, High Ready na entrada);
- e com o planejamento de rota do Waypoints (flanco mais largo = rota mais longa e coberta, S7-C1).

**Onde olhar quando chegar a hora:** S14 do SAIN (valores por classe de arma e por personalidade), o EFT núcleo N11 (subsistemas de combate vanilla) e a doutrina CQB do Cortex.

## 6. Comunicação do grupo por voz e gesto (2026-11-01, durante o S13 do SAIN)

**Decisão do usuário (a detalhar mais para frente):** no Cortex, os membros do mesmo grupo **vão se comunicar por voz e gesto**, ao contrário do SAIN, que em combate ignora pedidos, voz e gestos de outras IAs (S13 §2.4).
- A ação em si é passada por um **valor enviado e lido** (o membro recebe a ordem como dado, não "entende" o áudio).
- Mas **todo envio de ordem dispara a voz ou o gesto correspondente**, para o jogador ver e ouvir a equipe se coordenando.

**O que já existe e serve de base (conferido):**
- **Voz e gesto do bot:** o SAIN toca as falas pelo componente do jogador e faz gestos (ok, não, e os do líder) na fala de grupo (S11 §5.1 e §5.2). Hoje é só "sabor", sem ligação com a ordem.
- **Sistema de pedidos vanilla:** o jogo tem pedidos entre bots (`BotRequestController`, `AIDataRequestController`, `BotReceiver`), que o SAIN bloqueia em combate (S13 §2.4). Dá para estudar se o Cortex reaproveita esse canal ou faz o próprio.
- **Quem escuta:** toda fala passa pela audição dos bots (S11 §5.3, S05). Uma ordem gritada pode **revelar a equipe ao inimigo**: é desejável (realismo), mas precisa de regra (sussurro, gesto quando há inimigo perto, rádio com fone, S11 §4.2).

**Pontos a decidir:**
1. Tabela ordem → voz/gesto (ex.: avançar → "Gogogo" ou gesto; cobrir → "Cover me"; segurar → "Hold position"; recuar → "Get back"). As frases já estão na tabela do jogo (S11 §5.1).
2. Quando usar **gesto em vez de voz** (inimigo perto, furtividade, sem fone).
3. Atraso entre a ordem e a execução (tempo de "ouvir" e reagir), e chance de não ouvir sem rádio.
4. **FIKA:** a voz e o gesto precisam aparecer nos convidados (o bot roda no host). Conferir como o FIKA sincroniza fala e gesto de bot (bloco do FIKA no procedimento).
5. Interop: não bloquear `Player.Say` (S11 §6) para outros mods de voz.

**Resposta do ponto 4 (F08, 2026-11-08):** a fala do bot chega ao convidado (F8-C3). O gesto só chega se for feito pelo corpo (`vmethod_7`). O gesto pela mão (`ShowGesture`), que o SAIN usa, fica só no host (F8-C2). O Cortex faz gesto sempre pelo corpo, e o jogo recusa esse caminho com o bot correndo, apoiado ou com a arma fora de repouso.

**Liga com:** S9-C2 (manobras de grupo), S11-C3 (quadro do grupo), perguntas §5 (papel por arma) e §1 (stances).

## 7. Painel do usuário: simples, ou nenhum (2026-11-04, durante o S15 do SAIN)

**Anotação do usuário:** não se sente confortável com o painel do SAIN. Tem opção demais e é confuso. Para o usuário final, teria que ser mais simples e genérico, alterando poucas coisas no bot.

**Exemplos citados:** dificuldade, precisão, tempo de resposta (reflexo) e desempenho.

**A discutir:**
1. Quais poucas opções entram num painel, e o que cada uma muda por dentro.
2. Se é viável **não ter painel nenhum**.
3. Separar a tela do usuário final das ferramentas de quem desenvolve (configuração detalhada e painel de depuração, S15 §5).

**Liga com:** S15 §5, S14 (só uma das quatro "agressividades" funciona) e o teste que reprova opção sem uso.

## 8. Bots com cinto tático e mods novos para estudar (2026-11-04, durante o LootingBots)

**Anotação do usuário:** hoje só os jogadores têm cinto tático, e é chato ver bots sem ele. Quer ver se dá para os bots nascerem com cinto ou lootarem cintos. Não sabe se é assunto do Cortex ou um mod novo à parte, porque precisa ser compatível com o mod de cinto.

**Mods a acrescentar:** o usuário indicou `mods/botplacementsystem-csharp-2.0.19` e `mods/BeltSlot`. O ABPS só cuida de onde e quando os bots nascem, sem nenhum código de equipamento. Quem monta o equipamento é o APBS (`mods/progressivebotsystem-csharp`), que já trata o slot `ArmBand` (`Generators/CustomBotInventoryGenerator.cs:147`, `ArmBandWeight` em `Models/ApbsServerConfig.cs:910`) e está instalado no SERVER TEST. O usuário confirmou (2026-11-04): o mod de inventário é o APBS, que entra na fila com o BeltSlot. O ABPS foi citado por engano e saiu da fila.

**Primeira leitura (2026-11-04):** o BeltSlot usa o slot `ArmBand` como cinto, e o slot existe em todo personagem. Nascer com cinto parece trabalho de servidor, num mod pequeno à parte. Lootar cinto é trabalho de quem saqueia (ORBIT hoje, Cortex depois). A interface do BeltSlot não importa para bot. Falta conferir como os cintos são definidos e como o servidor preenche esse slot.

**Resposta (2026-11-06, [C01](CINTO-6B/C01-cinto.md)):** nascer com cinto é configuração do APBS, e a recomendação é um preset, só para PMCs no começo. Lootar e usar o cinto é trabalho do Cortex. Mod novo não precisa. O teste do preset fica a critério do usuário.

**Liga com:** BeltSlot, item 033 do FIKA e o L03 do LootingBots.

## 9. Cortex como mod único, com ORBIT e LootingBots embutidos (2026-11-04, durante o O02 do ORBIT)

**Situação:** o saque dentro do Cortex está decidido (usuário, 2026-11-05). O resto da unificação segue em formação.

**A ideia do usuário:** unificar ao máximo as mecânicas de decisão da IA num mod só, com as funções do ORBIT e do LootingBots dentro do Cortex. O objetivo é ter menos mods mexendo na mesma coisa e menos "emendas" de um mod no outro.

**Fronteira com o DynamicSpawn (2026-11-05):** o Cortex não pode depender do DynamicSpawn. Manter bots perto do jogador é regra do DynamicSpawn (bolha e teleporte, cerca de 400 m), e por isso a convergência deve ficar lá. O Cortex só oferece a API para isso acontecer. O caminho natural é o DynamicSpawn registrar um interesse temporário perto do jogador.

**API pública (esclarecido em 2026-11-04):** o Cortex **terá** API pública. O mod não será fechado: se outros devs tiverem ideias que agreguem, a API é o caminho leve, e a alternativa seria reflexão, que é pior. A API precisa ser pensada desde o início, como parte do desenho.

**Efeito na reanálise:** as próximas leituras passam a perguntar "como isso funcionaria dentro do Cortex", e não "como conviver com esse mod". Fecha, se confirmada, a pergunta "saque embutido ou separado" e a O2-C9 (ORBIT exige o SAIN).

**A decidir no fechamento:** o que fica de fora do mod único (BigBrain e Waypoints, por exemplo), o tamanho do trabalho somado, e quais mods de terceiros leem SAIN ou LootingBots hoje.

**Primeira busca por texto (2026-11-04, não confirma dependência real):** citam SAIN, LootingBots, ORBIT ou BigBrain os mods ImmersiveCombatMedicine (20 arquivos), FIKA (6), TRL-DynamicSpawn (4), TRL-BotMeter (3), TRL-Fixes (2), CustomClasses (2), CompoundingPerf (2), TrueTrauma (1) e TRL-CoreSight (1). Falta ver quais quebram sem o SAIN.

**Liga com:** `LOOTING-BOTS/90-conclusao.md`, `ORBIT/O02-agentes-objetivos.md` e a matriz de paridade.

## 10. Rotas de extração com perigo real e sistema de interesses (2026-11-05, durante o O03 do ORBIT)

**A ideia do usuário:** no Reserve, bots andam pelo bunker normalmente. O que fica vazio é o trecho específico até a porta hermética D-2, que começa descendo escadas e segue por rota única. Lá existe loot, mas nunca aparece bot, então o trecho vira rota segura e frustra. Seria melhor atravessar uma rota de extração com medo real.

**Sistema de interesses (sugestão do usuário):** o Cortex poderia ter um sistema que dá aos lugares motivo para atrair bots.

**O que se sabe:**

- A D-2 tem bloqueio duplo no ORBIT: todas as saídas do Reserve são recusadas, e a D-2 ainda exige um evento do mundo (`WorldEvent`), que bot não cumpre.
- O ORBIT tem só uma forma crua de interesse: zonas de força, as 10 células de maior valor e os objetivos principais. O Reserve só tem duas zonas de força, `ZoneSubStorage` e `ZoneBarrack`.
- Loot só atrai de perto: até 80 m do líder, e com caminho completo até o ponto. Fora de um objetivo, um lugar sem força depende do acaso para receber visita.

**Hipóteses, nada provado:** o corredor fica fora das células de maior valor, ou a malha de navegação não chega lá, ou uma porta corta o caminho, ou falta ponto de spawn. Os dados do servidor não têm a posição da D-2 e não permitem isolar o trecho. Para saber, é preciso medir em raid.

**Para o Cortex:** cada lugar teria um valor de interesse vindo de várias fontes, como loot, rota de extração, ponto de passagem obrigatória, quest e tempo sem visita. Esse último faz lugar esquecido ficar mais atraente, o que ataca a "rota sempre vazia" em qualquer mapa. Cuidados: o bot precisa ser possível, não garantido, e o interesse não pode depender de saber onde o jogador está.

**A alavanca da D-2 (2026-11-05):** a porta só abre com a energia do bunker ligada. ORBIT, SAIN e LootingBots não usam alavanca. O QuestingBots sabe acionar alavanca como passo de quest (`ToggleSwitchAction`), e o `rezervbase.json` dele tem quests para isso (`Hermetic Door Switch`, `D2 Switch` e `D2 Extract Switch`). Ainda não sei se ele liga a alavanca à decisão de extrair: isso fica para o bloco do QuestingBots. O Cortex precisaria de plano com pré-requisito: "quero sair pela D-2, a energia está desligada, vou ligar antes". A conferir: como o FIKA sincroniza a alavanca acionada por bot.

**Medo do ímã forte (2026-11-05):** o usuário quer poder encontrar bot em qualquer ponto do mapa, até nos mais inesperados. Exemplo: em Woods, entre a serraria e o acampamento USEC há vários caminhos e quase nunca há bot. Ideia dele: sortear uma coordenada e mandar o bot até lá.

**Proposta para discutir:** interesse nunca decide sozinho.

- Parte das viagens é passeio: destino sorteado em qualquer ponto alcançável do mapa, sem olhar interesse.
- Todo lugar tem chance mínima, e nenhum interesse passa de um teto.
- Viagens longas passam por um ponto intermediário sorteado, para a rota não ser sempre a linha reta.
- O sorteio muda a cada raid, para o jogador não decorar.
- Bot parado também surpreende: descansando, saqueando ou vigiando em lugar sem motivo aparente.

**Limite:** com poucos bots num mapa grande, o sorteio sozinho raramente cruza com o jogador. Com a bolha do DynamicSpawn, o sorteio dentro da bolha resolve isso. Sem ela, é preciso ter mais bots.

**Ressalva do usuário (2026-11-05):** coordenada aleatória pode gerar "bot desaparecido" e silêncio no mapa, porque um bot não encontra outro para confrontar. Alternativa dele: projetar o ponto de interesse **na direção em que o jogador está andando**. O jogador toparia com bot de repente, no meio da floresta ou na rota da D-2.

**Tensão a resolver:** essa alternativa usa a posição do jogador, o que contraria o cuidado anotado acima. Um caminho possível é ela ficar no DynamicSpawn, pela API, como a convergência (§9).

**Decisão adiada:** o usuário volta a este assunto durante a construção do Cortex, para escolher a estratégia.

**Liga com:** O3-C7, O05 (extração), o bloco 6a (spawn), QuestingBots e `simulacao-quests-e-objetivos-raid.md`.

## 11. Bot preso: resolver sozinho, sem teleporte (2026-11-05, durante o O04 do ORBIT)

**Posição do usuário:** não gosta do teleporte de resgate. Em vez de manter o bot burro e ajudar teleportando, o Cortex deve fazer o bot achar solução para sair da situação.

**Ideias de saída, para discutir:** recuar e tentar outro caminho, abrir ou fechar a porta que atrapalha, desistir do alvo e pedir outro, marcar o trecho como ruim para o esquadrão, e seguir um colega.

**Último recurso (decisão do usuário, 2026-11-05):** bot sem saída de fato, como o nascido num pedaço solto do mapa, passa por verificadores. Só com todos validados ele é movido, e nunca para perto dali: vai para outro ponto de spawn, como no DynamicSpawn, e conta como um bot que acabou de nascer. Vale um raio de segurança, para não surgir ao lado do jogador.

**Pontos a detalhar na spec:**

- Verificadores sugeridos: o bot já tentou as saídas normais, largou o alvo e mesmo assim não alcança nenhuma referência do mapa, não está em combate e nenhum humano o vê.
- Largar o alvo vem antes de validar. Assim o recurso não vira atalho para entrar em sala trancada.
- O raio de segurança precisa existir no próprio Cortex, que não depende do DynamicSpawn.
- O que acontece com o esquadrão: bot sozinho se separa, ou o grupo todo é movido.
- Limite por raid, para não virar laço.
- Referência para estudar no bloco 6a: `GetValidTeleportPoint` e `SafeResetBotForTeleport`, no `BotDespawnManager` do DynamicSpawn.

**Relato (2026-11-05):** um amigo do usuário viu bot em sala trancada, que depois saiu sem abrir a porta, e achou sala marcada vazia. O código permite isso (O04 §4 e §5). O usuário não quer testar isso no ORBIT: a rotina própria do Cortex deve cercar esses cenários.

**Porta trancada no Cortex (decisão do usuário, 2026-11-05):**

- Bot não precisa ter a chave. A abertura pode ser por chance, e o container seguro serve de pretexto: a chave poderia estar lá. Isso dá dinamismo ao mapa.
- Só existe abertura com motivo. Bot que abre sala marcada vai para saquear o que há de raro ali e sair o mais rápido possível, como um jogador faria. Porta aberta à toa, com o loot intacto dentro, não faz sentido.
- Nunca atravessar porta: a entrada e a saída são pela porta, que abre de verdade, e sem teleporte.
- Chance moderada em sala marcada (2026-11-05): não pode ser alta, ou a porta vai estar sempre aberta por um bot e o jogador nunca terá a chance de abrir.

**Consequências para a spec:**

- A decisão de abrir nasce do plano de saque, não de passar por perto. O ORBIT usa "porta a até 12 m", e o Cortex precisa saber que aquela porta é a da sala.
- Dentro da sala não vale sortear loot que "não percebeu", como faz a cobertura de saque do ORBIT.
- Exceção natural: bot interrompido por combate ou morto deixa a porta aberta com loot, e isso faz sentido.
- A abertura precisa passar pelo caminho que o FIKA envia aos convidados.

**Salto curto até a malha (2026-11-06, durante o Q05 do QuestingBots):** o QuestingBots devolve à malha um bot com caminho inválido a até 2 m dela, sem olhar se alguém vê. **Decisão do usuário:** por enquanto, conta como teleporte e o Cortex não usa. Rediscutir só se der problema.

**Liga com:** O4-C5, S8-C2, Q5-C17 e a nota §4 (bot preso na moita).

## 12. Bot usando o V-Ex (2026-11-05, durante o O05 do ORBIT)

**Decisão do usuário:** bot solo ou esquadrão pode usar o V-Ex, porque jogador pode. Segue as mesmas regras: pagar por integrante e esperar 60 s dentro do raio de ação até a extração ser aprovada.

**Exceção possível:** o pagamento. Bot nem sempre tem o dinheiro, e o container seguro serve de pretexto, como na porta trancada. Fica para discutir na produção.

**Liga com:** O5-C10 e o pretexto do container seguro em §11.

## 13. Alvo impossível: limite de tentativas e memória (2026-11-05, durante o O06 do ORBIT)

**Ideia do usuário:** no caso do Trimadol, talvez ninguém tenha pegado o item, e o bot só repetiu sem sucesso. O bot precisa de um limite de tentativas: passou do limite, perde o interesse, marca como "item impossível" e segue. O próximo objetivo não pode ser o mesmo alvo, ou o laço recomeça.

**Para a spec:**

- A tentativa conta como falha quando nada mudou: nenhum item pego, nenhum avanço.
- A marca fica guardada e todo sorteio de alvo a respeita. Isso depende do filtro único (O3-C3): se um caminho esquecer a marca, o laço volta.
- Alcance da marca: alvo quebrado vale para todos os bots, e alvo que só aquele bot não consegue vale só para ele ou o esquadrão.
- Combate não conta como falha (O6-C5): interrompido volta depois da luta.

**Liga com:** O3-C3, O5-C4, O6-C5 e §11.

## 14. Dados do QuestingBots: licença (2026-11-06, durante o Q04 do QuestingBots)

**O que achei:** `Shared/LICENSE.txt` do QuestingBots é CC BY-NC-SA 4.0: exige crédito, proíbe uso comercial e obriga a mesma licença em derivados. Vale para as 751 quests à mão, com posições, emboscadas e pontos de tiro.

**Por que importa:** esses pontos são o maior valor do mod. Refazer dá muito trabalho, e copiar pode prender o Cortex àquela licença. Não é parecer jurídico.

**Decisão do usuário (2026-11-06):** manter o Cortex livre. Gerar os pontos a partir das zonas e dos itens do mapa, e completar com um catálogo próprio pequeno, com posições escolhidas por nós. Os dados do QuestingBots não entram.

**Os três caminhos avaliados:**

- Gerar os pontos no Cortex, a partir das zonas e dos itens do mapa, sem usar os dados.
- Fazer um catálogo próprio, com posições escolhidas por nós.
- Usar os dados e aceitar as condições da licença, inclusive no próprio Cortex.

**Regra:** nenhum ponto do QuestingBots entra no Cortex. Estudar a lógica continua liberado.

**Liga com:** Q4-C19, [regra de código próprio](procedimento-reanalise-mods.md) e a nota de licença do TRL-DynamicSpawn.

## 15. Motor de movimento do Cortex: proposta (2026-11-06, durante o Q05 do QuestingBots)

**Status: DECIDIDO pelo usuário (2026-11-06): motor próprio.** Troca só o condutor do bot pela rota: o corpo continua sendo o do jogo (`Player.Move`, animações, estamina, escalada, colisão). Saída prevista: se o passo 1 não ficar melhor e mais barato que o motor do jogo, voltar a discutir antes de construir o resto. Nada medido ainda. Desvio de perigo sai junto com o motor original e precisa ser refeito pelas regras da §16, sem recortar a malha. Desvio entre bots: avaliar, porque o QuestingBots o desliga de fábrica (Q6-C16).

**Objetivo do usuário:** otimizado, fluido, orgânico e parecido com um humano. O ORBIT serve só para aprender: nem cópia, nem dependência.

**Proposta:** um motor próprio, único para paz e combate. O motor do jogo fica só para o bot que estiver fora do controle do Cortex.

**Partes:**

1. **Pedido com estilo.** Quem manda andar diz o destino e o estilo: calmo, cauteloso, apressado, tático ou fuga. O estilo define velocidade, postura, corrida e olhar.
2. **Rota com orçamento.** Pedidos entram numa fila, com limite por frame. Aceita caminho parcial. O polimento da rota acontece aqui, uma vez, e não a cada frame.
3. **Rota humana.** Afastar a rota de paredes e quinas, e dar a cada membro do grupo uma linha levemente diferente.
4. **Seguir leve.** Por frame, só medir a quina e mandar o corpo andar, sem grudar na malha a cada passo.
5. **Velocidade que respira.** Arranque suave, redução antes da curva, sem parada seca.
6. **Olhar separado do corpo.** A cabeça chega antes na curva, olha de onde veio e confere portas, numa fila de prioridades.
7. **Pausas com motivo.** Parar em porta, ouvir, conferir um canto. Nunca tremida aleatória.
8. **Portas e preso.** Uma receita de porta pelo caminho sincronizado, e uma regra de progresso sem teleporte.
9. **Distância.** Bot longe recalcula menos. Sono para quem está muito longe.
10. **Medição desde o início**, com chave para comparar com o motor do jogo.

**A conferir antes de codar:**

- O que o jogo perde ao pular o passo original, como o registro do bot no voxel e o desvio entre bots.
- A âncora do motor original, para o jogo não mandar o bot a um ponto velho.
- A troca limpa entre motor próprio e motor do jogo.
- Coop e headless em jogo.

**Ordem sugerida:** andar em paz com 1 bot, medindo contra o motor do jogo. Depois portas, preso, estilos de combate, grupo e distância.

**Liga com:** Q2-C8, Q5-C18, O4-C1, S8-C1, S8-C5, S8-C6, N05a C5 e C8, §11.

## 16. Perigos, portas sem energia e animação de porta (2026-11-06, durante o Q06 do QuestingBots)

**Decisões do usuário:**

**Armadilha de jogador (tripwire e parecidas).** O bot não sabe dela desde o início. Só sabe se viu, e aí decide desviar ou desarmar. Se ela estiver bem escondida ou camuflada na grama, ele não vê e pode cair nela.

**Campo minado do mapa.** O bot sabe que existe e onde fica. Andando de frente ou correndo para ele, não entra. Em confronto, pode esquecer: recuando de costas enquanto troca tiro, sem ver onde pisa, entra por acidente e explode.

**Porta sem energia.** O bot pode tentar abrir, entende que falta algo e vai cumprir o requisito. Se queria mesmo sair por ali, volta e libera a porta, ou muda a rota de saída.

**Animação.** O bot precisa rodar a animação de abrir e de destrancar porta, no host e no convidado.

**Ilha do Lightkeeper.** Sem quests na ilha no começo. Não gastar energia agora, mas não esquecer: ao definir as fases, vira item de backlog para depois do núcleo do Cortex. Está na matriz como Q6-C17, com fase "depois do núcleo".

**Para a spec:**

- Conhecimento de perigo é por bot, com repasse ao esquadrão. Por isso, nada de recortar a malha: isso avisaria todos os bots e impediria o acidente.
- "Viu" usa a visão do Cortex: distância, linha de visão e cobertura de grama. Nada de varrer todo frame: só perto do bot.
- Campo minado: a lista de zonas nasce com a raid. A rota evita as zonas ao ser criada, e o motor confere à frente.
- Regra do descuido, sem sorteio: o bot só desvia quando anda para onde olha. Andando de costas ou de lado em combate, a conferência não vale.
- Porta: a tentativa ensina. O bot e o esquadrão guardam "esta porta precisa de energia", e o plano usa a corrente de pré-requisitos (O5-C9, Q5-C4).
- Chave no coop: a chave precisa existir no convidado, com o modelo carregado, antes do aviso de início. Caminho provável: pacote próprio do Cortex. A conferir no bloco do FIKA, junto com como a animação de porta chega ao convidado hoje.

**A conferir:** se o campo minado do mapa pega bot, e como. A classe é `Minefield`, e o teste é em jogo.

**Liga com:** Q6-C2, Q6-C3, Q6-C4, Q6-C15, Q6-C17, Q5-C4, Q5-C5, O5-C9, OO3, §10, §11, §15.

## 17. Porta no Cortex: lógica própria (2026-11-06, ao fechar o QuestingBots)

**Decisão do usuário:** o Cortex terá lógica própria de porta. Dos mods vêm só as armadilhas conhecidas do jogo e o canal que chega ao convidado.

**Proposta do Claude, a detalhar na spec:**

1. Notar a porta: só a que cruza a rota, no mesmo andar.
2. Decidir: abrir, arrombar, destrancar, procurar outra rota ou desistir, com o motivo guardado.
3. Preparar: parar de correr, ficar em pé, baixar a mira e se pôr do lado certo, fora do arco da folha.
4. Agir: uma interação só, pelo canal que o FIKA envia, com animação no host e no convidado.
5. Esperar: sem mover o corpo, até o estado mudar ou dar o tempo-limite.
6. Conferir: abriu, travou ou falhou. Malha nova só depois de pausa curta.
7. Entrar: cauteloso em cômodo desconhecido, com a dupla cobrindo, conforme a doutrina CQB.
8. Lembrar: memória por porta, repartida com o esquadrão, com o que faltou.

**Liga com:** O4-C2, O4-C3, O4-C4, Q5-C5 a Q5-C8, Q6-C4, Q6-C15, S8-C4, W2-C2, §11, §16.

## 18. Teleporte de outro mod contra o plano do bot (2026-11-06, durante o D01 do bloco 6a)

**Problema:** o DynamicSpawn leva de volta para a bolha o bot que está longe dos humanos, sem saber o que ele faz. Isso quebra objetivo distante, saque e combate entre bots.

**Decisão do usuário (2026-11-06):**

- O Cortex oferece na API a pergunta "este bot pode ser movido agora?". A resposta é não para bot em combate, saqueando ou a caminho de um objetivo.
- O DynamicSpawn consulta pela API, sem depender do Cortex, como na convergência (§9).
- O Cortex detecta o salto de posição por conta própria e refaz o plano, para funcionar com qualquer mod.

**Pontos a detalhar na spec:** quem responde pelo esquadrão quando só um membro está ocupado, e o que acontece se o mapa ficar sem bots perto do jogador porque todos estão ocupados.

**Liga com:** D1-C10, D1-C11, D1-C17, §9, §11.

## 19. Hostilidade entre facções (2026-11-06, durante o B01 do bloco 6a)

**Problema:** sem QuestingBots e sem ABPS, nada troca a regra do jogo, e bots do mesmo papel são amigos.

**Decisão do usuário (2026-11-06):**

- O Cortex cuida da regra.
- Por padrão, BEAR e USEC atacam entre si, inclusive dentro da mesma facção.
- Só membros do mesmo grupo não se atacam.
- Um grupo pode ter membros de facções iguais ou diferentes.
- Uma configuração liga "facção não ataca a mesma facção", e o jogador escolhe.

**Alcance (usuário, 2026-11-06):** a regra vale só para BEAR e USEC. Scavs, chefes, Raiders, Rogues e cultistas mantêm a relação do jogo. O "outros" da primeira resposta era uma dúvida sobre PMC bot e PMC jogador, que são a mesma coisa para o jogo.

**Pontos a detalhar na spec:**

- A autoridade é a lista de membros do Cortex, não o lado do bot, porque o grupo pode misturar facções.
- Quem forma um grupo misto, já que o Cortex não spawna: o gerador pela API ou o esquadrão do Cortex.
- Detectar outro mod que troque a mesma regra.

**Liga com:** Q7-C7, Q7-C8, B1-C1, B1-C2, B1-C10, §9.

## 20. Bot em desvantagem: sobreviver primeiro, depois virar o jogo (2026-11-07, durante o F06 do FIKA)

**Posição do usuário:** bot atacado ou sob fogo não pode andar na direção do agressor sem estratégia, porque isso parece bot sem inteligência. A prioridade é salvar a própria vida: abrigar-se primeiro. Depois o bot avalia a situação. Se dá para virar a desvantagem em vantagem, ele trabalha para isso. Se não dá, ele foge ou se realoca até ter vantagem.

**Ordem de decisão proposta (para discutir na spec):**

1. **Sair da linha de tiro.** Cobertura mais próxima que proteja de onde vêm os tiros. Sem cobertura perto, ocultação (mato, sombra) ou ao menos quebrar a linha de visada.
2. **Avaliar.** Saúde, munição, quantos inimigos, de onde atiram, se há aliados perto, se o inimigo tem posição melhor (altura, alcance da arma).
3. **Escolher uma saída**, entre as que o usuário citou e outras:
   - Melhor posição de tiro: mudar para um ângulo que o inimigo não cobre, ou ganhar altura.
   - Rota de fuga: planejar antes de precisar, longe da linha de visada do agressor.
   - Cortar a visada do inimigo com fumaça; flashbang para ganhar segundos de reposição.
   - Chamar reforço: avisar o grupo, que pode mandar alguém flanquear ou cobrir.
   - Tiro de supressão para prender o inimigo enquanto o bot ou um colega se move.
   - Tiro por cima da cobertura (às cegas): só se o jogo permitir isso ao bot, o que ainda não foi verificado.
   - Curar ou recarregar abrigado antes de voltar à luta.
   - Recuar em lances, um cobrindo o outro, quando o grupo decide sair.
4. **Se nada vira o jogo:** fugir ou realocar, e voltar só quando tiver vantagem. O inimigo fica marcado como perigo naquela área.

**Pontos a detalhar na spec:**

- O que conta como "desvantagem": tomar dano, estar suprimido, inimigo sem posição conhecida, inferioridade numérica, arma pior para a distância.
- O avanço contra o agressor continua possível, mas só com motivo: vantagem clara, inimigo recarregando ou curando, colega dando cobertura.
- Diferença por arquétipo: Scav tende a fugir ou entrar em pânico, PMC e chefe tendem a reposicionar e coordenar (doutrina §6).
- O bot não pode saber de onde vêm os tiros de forma mágica: a direção sai do que ele ouve e vê (regras anti-wallhack da arquitetura §5).
- A fuga precisa de prazo e saída, para o bot não ficar escondido para sempre (liga com §13).
- Tudo isso passa pelas mãos do jogo, que o FIKA já envia aos convidados (F06): fumaça, flash, supressão e recarga chegam sem pacote próprio do Cortex.

**O que a análise já trouxe:**

- O SAIN prometeu e não fez recuar em lances, cercar e segurar posição (S3-C3).
- Sem cobertura, o SAIN parte para luta próxima agressiva. O Cortex decide por doutrina: recuar, suprimir ou avançar (S7-C6).
- O SAIN tem supressão por ponto visível e níveis de supressão recebida. O Cortex copia a ideia e acrescenta supressão coordenada pelo grupo (S10-C3, S14a-C5).
- "O inimigo está mirando em mim" é informação legítima para sair da cobertura mirada (S4-C3).
- Cobertura (para bala) e ocultação (para vista) são coisas separadas (S7-C5).
- A doutrina já prevê fumaça na soleira e retirada coordenada em desvantagem (doutrina §5.1).

**Liga com:** S3-C3, S4-C3, S7-C5, S7-C6, S9-C2, S10-C3, S14a-C5, doutrina §5 e §6, perguntas §5 (papel no grupo), §6 (comunicação) e §13.

## 21. Personalidade de Scav e de PMC (2026-11-07, durante o F06 do FIKA)

**Posição do usuário:**

- **Scav:** barulhento, falante, xingão e fujão quando está em desvantagem. Não tem treino militar de progressão nem de CQB.
- **PMC:** o oposto. Silencioso, fala o mínimo possível, estrategista, usa táticas militares.

**O que isso muda no que já está escrito:**

- Confirma a tabela de arquétipos da arquitetura (§7) e a matriz da doutrina (§6). A novidade é o **som**: a fala vira traço de personalidade, não só sabor.
- **Na desvantagem (§20):** o Scav tende a fugir, xingando e gritando. O PMC tende a se reposicionar em silêncio e virar o jogo.
- **Na comunicação do grupo (§6):** o PMC prefere gesto e rádio e fala só o necessário. O Scav grita as ordens, ou grita sem ordem nenhuma.
- **Consequência boa para o jogo:** o Scav barulhento se entrega pela voz, porque toda fala passa pela audição dos outros bots e chega ao jogador. O PMC silencioso é mais perigoso justamente por não se entregar.

**Pontos a detalhar na spec:**

- Frequência de fala por arquétipo: quanto o Scav fala parado, em combate, ferido e fugindo; quando o PMC quebra o silêncio (ordem curta, aviso de granada, ferido grave).
- Quais falas existem no jogo para cada voz de Scav e de PMC, e se há xingamentos suficientes para não repetir. Ainda não verificado.
- Chefes e seguranças: perto do PMC ou com regra própria (alguns chefes falam muito no jogo).
- Raiders e Rogues: treinados, então mais perto do PMC.
- A voz do bot chega aos convidados do FIKA? Pendente para o F08 (gestos e fala).
- Variação dentro do arquétipo: um Scav mais calado e um PMC mais nervoso, para não ficar previsível.

**Liga com:** arquitetura §7, doutrina §6, perguntas §6 (comunicação) e §20 (desvantagem).

## 22. Quando abrir fogo: Scav e PMC escolhem a luta (2026-11-07, durante o F06 do FIKA)

**Posição do usuário, Scav:**

- Prioriza o saque e evita confronto.
- Avalia o equipamento do inimigo. Sozinho, só enfrenta um contra um quando o inimigo está mais fraco. Contra inimigo bem equipado, prefere fugir.
- Em grupo ganha confiança. Se alguns membros se ferem, volta a ser covarde.
- Pode ver um inimigo passando no horizonte e não atirar, para não se expor a outros inimigos por perto.
- Só prioriza combate quando o tiro é certeiro (mesmo que não mate) ou para sobreviver: deu de cara com inimigo perto, ou o inimigo atirou nele.

**Posição do usuário, PMC:**

- Prioriza a missão e não atira em qualquer alvo, para não revelar a posição a outros inimigos.
- Atira em inimigo distante quando a missão é matar e ele confia na cobertura em que está.
- Andando na rua sem cobertura, ao ver inimigo distante, não atira na hora. Procura cobertura antes e só então dispara: se o tiro não matar, ele já está abrigado.
- Sequência: (1) contato, (2) abrigar-se, (3) vigiar o inimigo e estudar como iniciar o combate, (4) agir conforme a decisão.

**O que isso muda:**

- Ver o inimigo não é mais o mesmo que atirar. Entre os dois entra uma decisão: atirar agora, esperar, se abrigar primeiro, desviar ou fugir.
- A meta "bot perigoso", que o usuário preferiu no SAIN (S6-C6), continua. Perigo passa a vir de **escolher bem a luta**, e não de atirar em tudo que aparece. O S3-C7 (não parar de atirar em cobertura) vale para a luta já começada e não conflita com isto.
- Situações de sobrevivência pulam a decisão: inimigo perto demais ou atirando no bot fazem o bot reagir na hora, Scav ou PMC.

**Pontos a detalhar na spec:**

- **Avaliar o equipamento sem trapaça:** o bot só julga o que vê, como capacete, colete, arma e talvez o tipo de PMC. Nada de ler o inventário do inimigo (arquitetura §5).
- **"Tiro certeiro":** distância, arma, mira, se o alvo está parado ou de costas, e se ele está exposto.
- **Coragem do grupo de Scavs:** como somar membros vivos, membros feridos e inimigos vistos num valor que sobe e desce.
- **Exposição:** quantos outros inimigos o bot conhece por perto, e se o tiro revela a posição dele (som do disparo, clarão).
- **Missão do PMC:** "missão de matar" depende do sistema de objetivos (simulação de quests). Fora dessa missão, o PMC evita a luta como o Scav, mas por motivo diferente.
- **Vigiar antes de agir:** prazo máximo, para o PMC não ficar olhando para sempre (liga com §13), e o que o faz desistir e seguir a missão.
- **Inimigo que some** durante a vigilância: marcar como perigo na área, como em §20.
- **Saque do Scav e combate:** quando o Scav larga o saque para fugir e quando volta.

**Liga com:** S3-C7, S6-C6, S9-C3 (limite de exposição), S11-C2 (estados do contato: ativo, perdido, buscando, desengajado), Q1-C10, arquitetura §5 e §7, perguntas §13, §20 e §21.

## 23. Escuridão: o bot enxerga demais em lugar escuro (2026-11-07, durante o F06 do FIKA)

**Relato do usuário:** num barracão mal iluminado da Customs, cheio de cantos escuros, o jogador tem dificuldade de identificar um inimigo, mas os bots o enxergam muito bem. É preciso equilibrar: bot também tem mais dificuldade de enxergar no escuro.

**Ideia do usuário:** no escuro, ouvindo passos sem ver ninguém, o bot pode entrar em desespero e atirar espalhado na direção do som, com taxa de acerto bem baixa.

**O que a análise já mostra (S04):**

- O SAIN reduz a visão pela **hora do dia**, pelo clima, pela lanterna e pela visão noturna. Na tabela dos fatores que atrasam a visão não há nenhum de **luz do local**: sombra, interior escuro, canto sem luz (S04 §4.4).
- O SAIN sabe quando o bot está em "prédio escuro", mas só usa isso para decidir se **acende a lanterna**, não para enxergar menos (S04 §2.4).
- **No jogo (conferido em 2026-11-07):** o mapa tem áreas marcadas como escuras (`IsDark`, `AIPlaceInfo.cs:24`). A única leitura dessa marca é `PlayerAIDataClass.cs:979`: quando o **próprio bot** entra numa área escura, `IsInDarkPlace` é ligado e ele acende a lanterna (`BotLight.cs:67-79`). Com a lanterna acesa, o bot ganha um alcance mínimo de visão garantido (`VISIBLE_DISNACE_WITH_LIGHT`, `BotLight.cs:185-191`).
- Ou seja: a área escura **não atrasa** a visão do bot sobre o inimigo. No máximo faz o bot acender a lanterna, o que até melhora a visão dele. O SAIN mantém isso por padrão (`AllowLightOnForDarkBuildings = true`, `FlashlightSettings.cs:13`; uso em `VisionPatches.cs:245`).
- Resultado provável: de dia, dentro de um barracão escuro, o bot enxerga como se estivesse na rua. Isso bate com o relato. Falta confirmar em jogo.

**Para o Cortex:**

- **Luz do local entra na visão:** interior escuro, sombra e canto sem luz atrasam o bot para enxergar e encurtam a distância, como acontece com o jogador.
- **Sem trapaça e sem cegueira injusta:** a regra vale para os dois lados. Inimigo com lanterna ou laser ligado no escuro aparece mais (já existe no SAIN). Bot com visão noturna ou lanterna enxerga melhor, e a lanterna o denuncia.
- **Clarão do disparo:** no escuro, quem atira se revela mais.
- **Desespero no escuro:**
  - Gatilho: ouve passos ou movimento perto, não vê ninguém, está em lugar escuro.
  - Ação: atira espalhado na direção estimada do som, com acerto bem baixo. A posição estimada já tem erro (S5-C1).
  - Mais provável em Scav e em bot ferido ou sozinho (§21, §22). PMC tende a ficar quieto, acender a lanterna ou jogar flash.
  - O tiro às cegas revela o bot e gasta munição. Isso precisa ser uma escolha com custo, não a reação padrão.
  - Precisa de limite: rajadas curtas e intervalo, para não virar fogo contínuo.

**Pontos a detalhar na spec:**

- **Medir a luz do local:** as áreas escuras do mapa (`IsDark`) são um ponto de partida barato, porque já existem. Falta saber se cobrem os cantos escuros dentro de um prédio claro e se todos os mapas as marcam. Medir a luz de verdade (sombra, canto) custa mais e tem de caber no orçamento de CPU (a IA não pode derrubar FPS).
- **Lanterna automática no escuro:** decidir se o bot do Cortex acende a lanterna sozinho ao entrar em área escura, como o jogo faz. Isso o denuncia, e talvez o PMC prefira ficar no escuro.
- **Mapas e horários:** o efeito precisa ser testado nos lugares escuros conhecidos de cada mapa, de dia e de noite.
- **FIKA:** a luz pode ser diferente na tela do convidado? A visão do bot roda no host, então vale a luz do host.
- **Desespero e outros bots:** o bot que atira às cegas pode acertar um aliado. Ele precisa saber onde estão os colegas.

**Liga com:** S4-C2, S5-C1, S7-C5 (ocultação), arquitetura §5 e §8, diretrizes de desempenho, perguntas §20, §21 e §22.

**Bot com visão noturna apaga lâmpadas (ideia do usuário, 2026-11-08, durante o F09 do FIKA):**

- Bot usando visão noturna tende a atirar nas lâmpadas que atrapalham a visão dele com a claridade.
- Só lâmpada que pode ser destruída.
- Só num raio próximo a ele e num raio próximo ao inimigo.
- Só fora de paz e patrulha: quando o bot está investigando, caçando ou em confronto (usuário, 2026-11-08). Em paz, a lâmpada fica como está.

**O que já se sabe:**

- Lâmpada quebrada fica apagada para todos: o host manda o estado e o convidado aplica (F9-C6). O escuro que o bot cria vale também para os amigos.
- O jogo tem lâmpadas que mudam de estado com dano (golpe de faca em lâmpada vai ao host, F07 §3; estado vai por `SyncableItemPacket`, F09 §3).

**Pontos a detalhar na spec:**

- Como saber se a lâmpada é destrutível e onde ela está, sem varrer o mapa a cada frame: uma lista feita uma vez por raid.
- O que conta como "atrapalha": lâmpada acesa dentro do campo de visão do bot, perto da linha até o inimigo ou do lugar onde ele vai lutar.
- O tiro na lâmpada faz barulho e clarão. Encaixa na doutrina: o PMC faz isso antes do contato ou quando ganha vantagem, de preferência com supressor. O Scav quase nunca pensa nisso (§21).
- O momento: antes de entrar num cômodo iluminado, ao montar emboscada, ou quando o inimigo está sob uma luz.
- Só funciona a favor de quem tem visão noturna. Bot sem visão noturna prefere a luz, e não deveria apagá-la.
- Limite de tiros por lâmpada e de lâmpadas por bot, para não virar tiro ao alvo.

**Liga com:** F9-C6, S4-C2, perguntas §21 e §22.

## 24. Rede e threads no Cortex (2026-11-08, durante o F07 do FIKA)

**Decisão do usuário (2026-11-08), rede:**

- O Cortex não cria pacote de rede próprio. Tudo o que o bot faz passa pelas mãos do jogo, e o FIKA replica (F6-C1).
- Canal de rede separado está descartado. A API do FIKA não tem parâmetro de canal, e o host repassa tudo pelo canal 0 (F7-C10). O TRL-SpeakFromTarkov já tinha chegado a isso (`mods/TRL-SpeakFromTarkov/docs/investigacao-canal-litenetlib-voip.md`).
- Se um dia precisar de pacote, segue o padrão do TRL-SpeakFromTarkov e do guia do repositório (`docs/technical/fika-packet-desync-prevention-plan.md`):
  - canal 0, pela API do FIKA;
  - envelope de tamanho e leitura com `TryGet`;
  - proteção no tratador;
  - registro conferido pela instância do gerente de rede;
  - envio só na thread principal;
  - nome novo do tipo a cada mudança de formato;
  - o host só manda a quem já mostrou que tem o Cortex.
- Dado frequente que se substitui vai sem garantia de entrega. Com garantia, só evento raro, porque divide a fila de tiro, porta e inventário (F7-C4).

**Decisão do usuário (2026-11-08), threads:**

- Cérebro e ação do bot ficam na thread principal. A Unity, o cérebro do jogo e o envio do FIKA só funcionam nela (F7-C11).
- Jobs da Unity para raios em lote (visão, linha de tiro, cobertura) e contas em massa sobre listas simples. Nada de objeto do jogo dentro do job (S02 §8.4).
- Thread de fundo só para planejamento pesado, sobre cópia dos dados, com prazo, retorno por fila e descarte do que chegar atrasado. Só se a medição pedir.
- O ganho principal vem do agendador com orçamento por sistema, do LOD, do trabalho em lote e do serviço único de caminho (S2-C2 a S2-C5). Picos no host pioram a imagem de todos os convidados (F7-C2), e fatiar o trabalho resolve isso melhor que thread.
- Fato da análise: o fork "multithread" do SAIN não cria thread própria. Usa raios em jobs da Unity, e o ganho dele veio do LOD.

**A conferir:**

- se a versão da Unity do jogo oferece busca de caminho dentro de jobs;
- se um mod consegue usar o compilador Burst (suspeita: não).

**Liga com:** F6-C1, F7-C2, F7-C4, F7-C10, F7-C11, S2-C2 a S2-C5, diretrizes de desempenho.

## 25. TRL-SpeakFromTarkov e a reação dos bots à voz (2026-11-08, durante o F07 do FIKA)

**O que o SFT faz hoje, no host** (`modded-V4/Audio/BotVoiceBridge.cs`, item 010 do SFT):

- transforma a fala do jogador num som de passo para a audição dos bots, com alcance pelo volume (3 a 60 m);
- força uma resposta em todo bot no raio, com teste de parede: põe o bot em alerta e o faz gritar uma fala de combate, PMC incluído.

**Conflito:** a resposta forçada vai contra o PMC silencioso (§21) e contra a escolha da luta (§22). Quem decide se o bot reage, fala ou fica quieto deveria ser o Cortex.

**Para decidir:**

- O Cortex expõe na API "o bot ouviu voz", e o SFT deixa de forçar a resposta quando o Cortex está presente, como na convergência (§9).
- A audição do Cortex precisa ouvir o som que o SFT gera, porque o Cortex desliga a audição do jogo nos bots dele (S5-C2).
- Bots que o Cortex não comanda continuam com o comportamento atual do SFT.

**Correção pendente no SFT:** o `relatorio_redes_fika.md` diz que o FIKA manda a posição dos jogadores com entrega garantida e em ordem. O código mostra entrega sem garantia (F07 §3 e §5). O campo `Channel` do pacote do SFT é a sala de rádio, não o canal da rede. Não muda o desenho do SFT, só o texto.

**Liga com:** §6, §9, §21, §22, S5-C2, F7-C12.

## 26. Alvo que não leva dano: imune ou trapaceiro (2026-11-08, durante o F10 do FIKA)

**Posição do usuário:** cuidado com a regra "não gastar tiro em alvo imune". Um jogador com modo deus (trapaça para não morrer) também fica sem levar dano, e o bot pararia de atirar nele. Além disso, o FIKA original não tem a imunidade de recém-nascido; ela é só do fork.

**O que se sabe:**

- A proteção de nascimento do fork zera o fator de dano do próprio jogador até ele andar, mais 5 s (F10 §10). O modo deus produz o mesmo efeito visto de fora.
- O humano caído do FIKA está vivo e não leva dano (F4-C8). É um estado explícito, sincronizado por pacote (`DownedSyncPacket`, F08 §5), e existe no FIKA original.

**Direção proposta (a decidir):**

- O Cortex nunca deixa de atirar porque o alvo "não leva dano". O fator de dano não entra na decisão.
- Só um estado explícito e conhecido pode mudar a conduta, como "caído" do FIKA, e ainda assim com prazo: se o alvo continuar ameaçando (atirando, se movendo), volta a ser alvo.
- Alvo que leva tiro e não sofre nada vira **alvo duro**, não alvo ignorado: o bot muda de tática (outra arma, cabeça, granada, recuar e chamar o grupo), como faria com um inimigo de armadura pesada.
- Nada de detectar trapaça nem punir: o bot só não fica bobo diante dela.

**Decisão do usuário (2026-11-08):** o Cortex não protege humano caído nem desmaiado. O bot atira. A proteção de desmaio é uma mecânica do outro mod do usuário, o TRL-ImmersiveCombatMedicine (ICM), e é ele quem deve criá-la, influenciando o Cortex pela API, como já faz hoje com o SAIN e com o jogo.

**Como o ICM faz hoje** (`mods/TRL-ImmersiveCombatMedicine/modded-V5`):

- Guarda os desmaiados numa lista por perfil (`TraumaState.FaintedPlayerIds`), atualizada por pacote próprio no FIKA (`FikaBridge.UpdateFaintedList`, chamado pelo `BandAidNetworkHandler` ao receber o desmaio).
- Patches nos bots do jogo (`Patches/Trauma/BotPatches.cs`): o grupo responde "não é inimigo" para desmaiado (`BotsGroup.IsEnemy`, `IsPlayerEnemy`, `CheckAndAddEnemy`, `AddEnemy`), a memória não registra (`BotMemoryClass.AddEnemy`), o alvo é limpo a cada cálculo de objetivo (`BotOwner.CalcGoal`) e o desmaiado sai da lista de inimigos a cada tick (`BotOwner.UpdateManual`).
- Ao desmaiar, apaga o desmaiado da memória dos bots focados nele e os manda de volta à patrulha (`AggroHelper.NeutralizeAggro`). No SAIN, chama por reflexão `EnemyController.RemoveEnemy(profileId)`. Ao acordar, devolve o inimigo e aponta o bot para a posição (`AggroHelper.RestoreAggro`).

**Para a API do Cortex (a detalhar na spec):**

- Um ponto público e estável para outro mod dizer "não tratar este perfil como alvo", com dono e motivo (por exemplo, "ICM: desmaio"), e o pedido de desfazer. O Cortex respeita enquanto o pedido existir e avisa os próprios bots para largar o alvo.
- Consulta sem dependência, por reflexão, como o ICM já faz com o SAIN e como na convergência (§9 e §18). O Cortex funciona sem o ICM, e o ICM funciona sem o Cortex.
- Se a hostilidade do Cortex não passar pelo grupo do jogo (§19), os patches atuais do ICM no `BotsGroup` deixam de alcançar os bots do Cortex. Por isso a API é necessária, não opcional.
- No FIKA, a lista do ICM precisa existir no host, onde o Cortex roda. Hoje ela chega por pacote do ICM.
- O pedido de proteção vale só enquanto o dono o mantém. Isso evita o problema do modo deus: sem pedido explícito, o bot atira.

**"Tiro sem efeito" (explicação, 2026-11-08):** tiro que o bot acertou, pelo que ele consegue perceber como um jogador perceberia (sangue, tranco do corpo, som de bala na placa), mas o alvo continua agindo normal: não cai, não manca, não para de atirar. O bot não lê a vida do alvo, que seria trapaça.

- Causas possíveis: armadura que segurou (legítimo), modo deus (trapaça), proteção de nascimento do fork, ou atraso de rede (F7-C3).
- O bot não precisa saber qual é a causa. A resposta é a mesma de um jogador experiente diante de um alvo blindado: mirar perna ou cabeça, trocar de arma ou de munição, usar granada, recuar e chamar o grupo.

**Proposta aprovada pelo usuário (2026-11-08), com dois acréscimos dele:**

1. **Tiro de susto não escolhe zona.** Ao dar de cara com um inimigo e precisar reagir rápido, o bot não pensa onde atirar: atira para acertar em qualquer lugar, no centro da silhueta, com o espalhamento natural da reação. Correção do usuário em 2026-11-09: não é "100% no peito". A escolha de zona só existe quando há tempo (contato com distância, emboscada, inimigo parado).
2. **Escolher a zona antes do primeiro tiro, quando há tempo.** O bot vê o equipamento do alvo (§22) e conhece a própria munição. Perna contra colete pesado é **esporádica ou estratégica**, nunca padrão: se todo bot mirar perna em quem usa colete forte, o jogador se frustra por levar dano sempre nas pernas. Peso por perfil e chance, com variação entre bots.
3. **Contador de acertos sem efeito, por alvo.** Zera quando o alvo mostra efeito ou após uns 10 s sem acertar. Limite inicial: tronco 4 e pernas 4 (PMC e chefe), 6 e 6 (Scav); cabeça 2 (PMC), 3 (Scav).
4. **Ordem das alternativas (PMC e chefe):** trocar a zona; trocar munição ou arma; granada (frag ou flash); sair, chamar o grupo e marcar o alvo como "alvo duro" para o grupo. Prazo geral de uns 30 s sem efeito: recua e evita o alvo. Nunca ignora o alvo.
5. **Scav (§21):** atira mais e espalhado, entra em pânico e foge mais cedo. Não troca de munição nem planeja.
6. **Números são ponto de partida:** viram configuração e são ajustados em teste. Acerto que some atrás de parede é tratado como alvo que se escondeu (§20), não como tiro sem efeito.

**Liga com:** F4-C8, F10-C9, F2-C9, perguntas §9, §18, §19, §20 e §22.

## 27. Matar chefe, guarda, Raider ou Rogue conta como Scav nas missões (2026-11-09, anotação do usuário)

**Pergunta do usuário:** isso é verdade? Quem é o responsável: o jogo, o SAIN, o SPT?

**Resposta (conferida no código em 2026-11-09): é verdade, e é do próprio jogo, com os dados de missão da BSG.**

- **Quem é "Savage":** o servidor do SPT gera todo bot que não é PMC com o lado "Savage" (`Side`, `BotController.cs:350`). Isso inclui chefes, guardas, Raiders, Rogues e cultistas.
- **Como o jogo conta a morte:** quando o lado da vítima é Savage, o jogo manda à missão o alvo "Savage", sem olhar o papel (`Savage`, `LocationStatisticsCollectorAbstractClass.cs:549`). A estatística separa chefe de Scav, mas a missão não.
- **Como a missão confere:** compara o alvo (`TargetSide`, `GClass4042.cs:80`; `GClass4042` = ConditionHitProgressChecker) e só filtra o papel se a condição tiver a lista `savageRole` (`savageRole`, `GClass4042.cs:162`).
- **Os dados:** no banco de missões do SPT, que é cópia do jogo, há 178 condições de "matar Savage". **63 não têm filtro de papel**, então qualquer bot do lado Savage conta. Exemplos: Debut, Overpopulation, Pest Control, Shootout Picnic, Rite of Passage, Intimidator, Silent Caliber, Peacekeeping Mission. As outras 115 pedem papéis certos (chefe específico, Raider, Rogue, infectados).
- **SAIN:** não mexe em missão nem no lado do bot.
- **FIKA:** repete a mesma regra do jogo na morte creditada ao companheiro (`HandleTeammateKill` em `FikaPlayer.cs`). Não muda nada.

**Resumo:** não é defeito de mod. É a regra do jogo. Dá para mudar com um mod de servidor que acrescente `savageRole: ["assault", "marksman"]` (Scav comum e atirador) nas 63 condições, se o usuário quiser que só Scav comum conte. Isso fica fora do Cortex.

## 28. Ideias de uma conversa externa sobre a arquitetura (2026-11-13, aprovadas pelo usuário em 2026-11-18)

O usuário trocou ideias com uma sessão separada que não tinha acesso aos arquivos nem à análise. O Claude separou o que vale, o que já existia e o que conflita com o que foi provado. Entram como **aproveitamento aprovado**:

1. **Camada de adaptadores.** Todo acesso ao código da BSG fica numa camada só, uma interface por capacidade (mover, mirar, ler inimigos). O resto do Cortex não referencia classes do jogo. Atualização do jogo ou troca de versão se conserta num lugar.
2. **Testes da lógica fora do jogo**, com um "mundo falso", graças à camada de adaptadores.
3. **Reserva de posições.** O comandante reserva uma cobertura por soldado, com validade curta, para dois não disputarem o mesmo lugar. Realoca só em baixa, posição comprometida ou fim de fase.
4. **Escolha de plano por pontuação, com penalidade de troca.** Cada plano tem entrada, fases e condição de término ou aborto. A penalidade evita o bot indeciso.
5. **Ordem com confirmação.** O soldado confirma, executa e reporta sucesso, falha ou bloqueio. Pode recusar ou abandonar (ferido, sem munição, sem rota), e o comandante replaneja.
6. **Registro de decisões e testes reproduzíveis.** Cada troca de plano ou ordem grava hora, motivo e pontuação dos candidatos. Cenários com sorteio fixo. Métricas de combate: quem viu primeiro, tempo até o primeiro tiro, causa da morte, duração e sucesso de cada plano. Complementa o protocolo de teste A/B.
7. **Regra de ouro do equilíbrio.** Quem morre deve conseguir apontar o que o bot fez melhor. Se a causa foi mira perfeita ou visão inexplicável, o equilíbrio está errado.
8. **Modo automático de desempenho**, com ordem de redução (frequência de decisão, depois percepção, depois raio de detalhe) e subida só depois de alguns segundos estáveis. Com poucos botões, respeitando o painel simples (§7).
9. **Folga de CPU pela API.** O Cortex não faz nascer bot (bloco 6a). Em vez disso, informa pela API quanta folga de orçamento tem, e o DynamicSpawn decide quantos bots criar. Mesmo modelo de consulta da §18.

**Descartado ou já resolvido, com o motivo:**

- **Esquadrão "abstrato" sem corpo, materializado perto do jogador:** conflita com o FIKA. Desligar o objeto do bot faz o convidado perdê-lo (F3-C1), o bot só nasce depois de todos carregarem o modelo, até 120 s (F2-C2), e cada nascimento manda o perfil inteiro comprimido (F9-C1, F11-C1). O LOD do Cortex mantém o corpo e reduz só o cérebro.
- **Diretor que cria e apaga bots:** o Cortex não faz nascer bot (bloco 6a). Virou o item 9.
- **".NET 4.7.2, sem C# moderno":** coisa do SPT 3.x. No SPT 4.0 os mods usam netstandard2.1 e o FIKA usa a sintaxe nova. O cuidado com coleta de lixo do Mono continua.
- **Busca de caminho fora da thread principal:** a da Unity só roda na principal. Pendência de jobs já está na §24.
- **BigBrain opcional, decidir depois:** já decidido (BigBrain 90, dependência com camada única). Waypoints também fechado.
- **Render-se por moral:** o jogo não tem essa mecânica.

**Já existia e foi confirmado:** hierarquia diretor, comandante e soldado; bot sem trapaça; comunicação com atraso e alcance (§6); orçamento sem pico e sem lixo de memória (diretrizes, F7-C2); trabalho pesado fora da thread principal (§24); regras do FIKA (F01 a F11); substituir o SAIN e avisar se ele estiver instalado.
