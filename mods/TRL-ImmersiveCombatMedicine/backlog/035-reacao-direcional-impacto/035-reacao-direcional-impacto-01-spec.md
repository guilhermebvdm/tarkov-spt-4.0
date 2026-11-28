# 035 — Reação direcional ao impacto

**Mod:** TRL-ImmersiveCombatMedicine
**Status:** Backlog
**Criado:** 2026-11-12

## Visão geral

Hoje um tiro ou uma explosão que acerta o personagem só produz os efeitos de concussão e de dano. Este item faz o **corpo reagir na direção do impacto**, como na vida real: um tiro no capacete vindo da esquerda joga a cabeça e o corpo para a direita, bem rápido, o corpo gira para a direção da inércia e o personagem **mergulha no chão**. A reação vale para o jogador e para os bots, para tiro e para explosão, com **três níveis de reação (fraco, médio e forte)**: o forte (a sequência completa com mergulho) vale para tiro de **escopeta (qualquer munição) ou de munição de 3000 J ou mais**; a **blindagem reduz o nível** e a **distância influencia só os chumbos de escopeta**. O item é construído em partes (câmera, giro e lean, mergulho), mas o build final é entregue completo. Tudo é **provisório até o usuário validar em jogo**, desligável e ajustável no F12, porque movimento involuntário e queda em combate contra jogadores pode ser frustrante.

## Comportamento atual

- O golpe na cabeça já gera concussão (item 033) e o jogo tem o seu próprio tremor de câmera e reação de corpo, mas **nenhum movimento do personagem depende da direção de onde veio o impacto**.
- O cambaleio da concussão (item 032) só desvia o movimento **quando o jogador está andando**; parado, não se move.
- O "lean" (inclinação do corpo para os lados) original do jogo é lento demais para servir de reação a um impacto.
- O personagem só mergulha no chão pelos desmaios, tropeços e quedas do ICM (itens 027 e 032), nunca por causa de um tiro.

## Comportamento desejado

**Direção.** A reação é calculada pela direção para onde o tiro **viaja**, em relação para onde o jogador está olhando: tiro vindo da esquerda empurra para a direita, e vice-versa; tiro de frente empurra para trás, tiro de trás empurra para frente. A direção é a que vai da **origem do disparo ao ponto do impacto** (não a direção depois de um ricochete ou de atravessar a blindagem) e só a componente **horizontal** conta: tiro vindo de cima ou de baixo, sem componente horizontal relevante, não gera reação lateral.

**Mira (ADS) (decisão do usuário, 2026-11-12):** para simular a inércia, o ADS é **desativado antes de qualquer reação agir**, se estiver ativo; sem isso o efeito pode quebrar ou parecer feio demais.

**A reação completa (decisão do usuário, 2026-11-12), em sequência e bem rápida:**
1. **Cabeça e lean, juntos (decisão do usuário, 2026-11-12):** no instante do impacto, a cabeça inclina na mesma direção do tiro, bem rápido (tranco de câmera com inclinação lateral que sobe rápido e volta devagar), **e o lean entra junto**, também bem rápido (muito mais rápido que o lean normal do jogo). A inclinação da cabeça só existe no tiro no capacete; o lean vale também no tiro no colete/placa.
2. **Corpo gira (decisão do usuário, 2026-11-12):** a intenção é simular **inércia**: logo depois da etapa 1 o corpo gira para a **direção da inércia**, isto é, a oposta à origem do tiro (tiro vindo da esquerda: o corpo gira para a direita). Durante o giro o **lean volta depressa ao neutro**, e a **velocidade da volta é definida pelo ângulo do giro**: o lean termina de voltar junto com o fim do giro (giro maior = volta um pouco mais lenta; giro menor = volta mais rápida). O giro leva o corpo a ficar de frente para a direção do empurrão e acontece **antes** da queda.
   - **Regra firme (decisão do usuário, 2026-11-12):** o corpo precisa estar **reto, sem nenhum lean**, no instante em que o mergulho começa. O mergulho nunca começa com o corpo inclinado.
3. **Mergulho (decisão do usuário, 2026-11-12: sem corrida forçada; só o mergulho que o ICM já sabe aplicar — "girou, mergulhou"):** logo depois do giro o personagem **cai para a frente, mergulhando no chão**, na direção da inércia, com a mesma animação de mergulho dos tropeços e desmaios do ICM. **Se não houver espaço para deitar** à frente, o corpo se **arrasta sozinho para trás até ter espaço** (cai no próprio lugar e se encaixa onde couber), em vez de desistir do mergulho.
- **Tiro no colete/placa:** igual ao do capacete, **exceto a inclinação da cabeça** (o lean rápido, o giro e o mergulho continuam).
- **Cambaleio da concussão (032):** passa a agir também **sem comando de andar**, com o mesmo mecanismo de movimento sem comando.
- **Demais partes do corpo (braço, perna):** sem reação por padrão.
- **Ângulo do tiro (decisão do usuário: ângulos quase de frente, como 5°, 10° e 15°, também precisam de regra):** a reação é **contínua no ângulo, sem salto**. O ângulo é medido a partir da frente do jogador (0° = tiro de frente, 90° = de lado, 180° = de trás). A componente **lateral** (proporcional ao seno do ângulo) controla a inclinação lateral, o giro do corpo (90° × componente lateral; giros menores que 10° são suprimidos) e o lado dos passos laterais; a componente **longitudinal** (cosseno) decide se o empurrão é para trás (tiro de frente) ou para a frente (tiro de trás).
  - **Quase de frente (5°, 10°, 15°):** a componente lateral é pequena (cerca de 9%, 17% e 26%); o resultado é quase só **recuo para trás** (passos para trás), com uma inclinação lateral pequena e proporcional, **sem giro** e **sem mergulho**.
  - **Mergulho** só acontece se a componente lateral passar de 50% (tiro entre 30° e 150° do eixo frente-trás) **ou** se o tiro vier de trás; abaixo disso o nível forte vira recuo sem mergulho. Nas bordas (por volta de 30° e de 150°) a transição é suave, sem mudança brusca.
  - **Tiro de trás:** empurra para a frente; não há giro (o corpo já está de frente para o empurrão), só o mergulho no nível forte.

**Níveis de intensidade (decidido pelo usuário, 2026-11-12):** como a reação completa derruba o personagem, ela vale só para impactos fortes. Três níveis pela força do impacto: **fraco** = a sequência curta de inércia lateral, sem girar o corpo: (1) o tiro acerta; (2) a cabeça (câmera) e o corpo (**lean**) inclinam juntos, bem rápido; (3) o personagem dá **passos curtos para o lado oposto** ao de onde veio o tiro (padrão: 1 passo, ajustável); (4) **o corpo e a cabeça voltam a ficar retos quando os passos terminam** (a volta do lean e da câmera acompanha o fim dos passos); **médio** = a etapa 1 (câmera e lean), o giro do corpo e **2 passos curtos para a frente**, como se o personagem estivesse **freando a inércia recebida** (decisão do usuário, 2026-11-12), sem os passos laterais do fraco e sem mergulho; no fim dos passos o lean e a câmera voltam ao neutro; **forte** = a reação completa (câmera, lean, giro e mergulho). O corte de cada nível é calibrado em jogo. A **quantidade de passos** do fraco (padrão 1) e a do médio (padrão 2) são configuráveis no F12.

**Que nível cada golpe dá (aprovado pelo usuário, 2026-11-12):** o nível vem da **região atingida** e da **etiqueta de força da munição** (comum, ou forte = escopeta / ≥ 3000 J), e a blindagem desce o resultado:
| Região | Munição comum | Munição forte (escopeta ou ≥ 3000 J) |
|---|---|---|
| Cabeça (com ou sem capacete) | médio | forte |
| Tronco (colete/placa ou não) | fraco | forte |
| Braço, perna | sem reação | sem reação |
A blindagem (capacete ou colete/placa) desce o nível conforme a classe, sem nunca zerar (ver "Blindagem"). Os valores de corte entre os níveis são calibrados em jogo.

**O que conta como impacto forte (decisão do usuário, 2026-11-12):**
- **Escopeta com qualquer munição** (chumbo, balote e demais), identificada pela arma que atirou, não pelo calibre.
- **Armas de calibre pesado**, como snipers e fuzis de precisão pesados (lista ou limiar a definir; proposta: classe da arma mais um limiar de energia do projétil).
- Todos os projéteis do mesmo disparo contam como **uma única** reação.

**Como reconhecer o impacto forte, de forma leve e rápida (proposta para discutir; o usuário pediu uma checagem barata):**
- O próprio golpe já traz a **munição que acertou**, a **arma que atirou**, o **ponto de origem do disparo**, o **ponto do impacto** e um **número de disparo** que é o mesmo para todos os chumbos do mesmo tiro. Nenhuma busca no mundo nem raio extra é necessário.
- **Classe da arma** (escopeta, fuzil de precisão, atiradora) e **energia da munição** (massa × velocidade², calculada **uma vez por tipo de munição** e guardada) viram uma **etiqueta de força** por tipo de munição e por tipo de arma, guardada em tabelas pequenas. Em cada golpe a checagem é só duas consultas a tabela, sem custo por quadro.
- Regra proposta: **escopeta** (qualquer munição) = forte; **energia acima de um limiar** (calibres pesados de fuzil de precisão e de longo alcance) = forte; abaixo disso, a força normal da região.
- O **número de disparo** agrupa os chumbos do mesmo tiro: o primeiro chumbo que acerta já dispara a reação com a força-base e cada chumbo seguinte do **mesmo disparo** só **aumenta** a força (contador pequeno por alvo, sem espera e sem adiar nada); a reação nunca é refeita por chumbo.
**Limiar de calibre pesado (aprovado pelo usuário, 2026-11-12):** **energia da munição ≥ 3000 J** (massa × velocidade² ÷ 2, calculada uma vez por tipo de munição). Pega calibres como 7,62×51, 7,62×54R, .338 e 12,7 mm e deixa de fora 5,45, 5,56, 7,62×39 e pistola. O valor fica fixo no código e pode ser recalibrado depois.
**Blindagem (aprovado pelo usuário, 2026-11-12):** o capacete ou o colete/placa **reduz o nível do impacto conforme a classe de blindagem**: classe mais alta amortece mais, mas **nunca zera** a reação (um tiro pesado ainda empurra, só menos). O fator por classe fica fixo no código e é calibrado em jogo; um impacto que a blindagem absorve por inteiro ainda gera o nível fraco, se passou do limiar de força.

**Distância (decisão do usuário, 2026-11-12):** a distância influencia **apenas os chumbos de escopeta**. **Balote e todos os outros calibres não sofrem influência de distância** (o impacto é o mesmo de perto ou de longe). Para os chumbos a distância é medida do ponto de origem do disparo até o ponto do impacto, sem raio extra.
- **Proposta para os chumbos (a discutir):** em vez de (ou além de) uma curva fixa, usar **quantos chumbos do mesmo disparo acertaram o alvo**: de perto, muitos chumbos acertam e o impacto é forte; de longe, o espalhamento faz poucos acertarem e o impacto cai sozinho, de forma natural. Uma curva fixa (cheia até uns 10 m e caindo a um mínimo por volta de 40 m) fica como reserva.
<!-- review: decidido: contar os chumbos que acertaram (aprovado pelo usuário, com a condição de desempenho da seção "Desempenho"). Falta só o valor de reserva da curva de distância, se for mantida. -->

**Explosões** também empurram, na direção oposta ao ponto da explosão; o nível segue a **zona** da concussão do item 033 (decisão do usuário): zona forte = nível forte; zona média = nível médio; zona fraca = nível fraco; fora das zonas, sem reação. A **zona forte da granada passa de 4 m para 6 m** (decisão do usuário, já aplicada no ICM 1.21.2).

**Bots:** os bots também reagem, com os **mesmos níveis** (fraco = passos laterais; médio = giro e 2 passos freando; forte = giro e mergulho), **sem câmera nem lean** (que são do jogador). Só reagem os bots que o jogador pode estar vendo (ver "Desempenho").
**O ICM prevalece sobre a IA (decisão do usuário, 2026-11-12):** em **toda** tentativa de movimento que o ICM aplica a um bot (esta reação e também as dos itens 028 e 032), o ICM **vence a disputa** pelo controle: a IA fica pausada enquanto a reação do ICM durar e retoma o controle depois. Vale como regra geral do mod.

**Escalas e proteções:** a força cresce com o dano e diminui com a proteção (capacete e blindagem); há uma **pausa mínima** entre reações (sem tremedeira em rajadas nem mergulhos em sequência); cada parte (câmera, giro, lean, mergulho) liga e desliga separadamente no F12, com intensidade ajustável.

**Uma reação por vez (decisão do usuário, 2026-11-12):** enquanto um movimento de inércia criado pelo ICM estiver em andamento (esta reação, o tropeço da concussão do item 032 e o cambaleio sem comando), **nenhuma nova tentativa é aceita** — vale para o jogador e para cada bot. Os chumbos do **mesmo disparo** (que chegam juntos) ainda elevam a reação em curso; um novo disparo só é considerado depois que a reação termina e a pausa passa.

**Desempenho (requisito do usuário, 2026-11-12):** o mod não pode virar "verificar cada tiro de cada bot". Muitos bots trocando tiro e rajadas automáticas são o cenário de pior caso e o item deve ser **desprezível no desempenho**:
- **Portões baratos, nesta ordem, que descartam quase todo golpe sem nenhum cálculo:** (1) opção ligada; (2) a parte do corpo atingida é cabeça ou tronco (comparação de um valor); (3) o alvo é o jogador local **ou um bot a até ~80 m dele** (distância ao quadrado, sem raiz) — bots longe, que o jogador nem vê, não são processados; (4) a força da munição vem de **uma única consulta** a uma tabela já calculada (a etiqueta por tipo de munição); força zero encerra aqui.
- **Sem nada por quadro e sem alocação:** nenhuma busca em lista do mundo, nenhum raio, nenhuma operação de texto nem LINQ por golpe; o estado por alvo é um registro pequeno reaproveitado e limpo no fim da raid e ao morrer o alvo.
- **A parte cara é executar a reação, não checar o golpe:** por isso há **pausa por alvo** e um **teto de bots reagindo ao mesmo tempo** (padrão: 4); um bot já em reação não é reprocessado até terminar.
- **Medição:** o log registra, ao fim da raid, quantos golpes foram checados, quantos viraram reação e o tempo total gasto; critério de aceite abaixo.

## Critérios de aceite

- [ ] Tiro forte no capacete vindo da esquerda inclina a câmera para a direita em até 0,15 s e a devolve ao normal **no fim da reação** (junto com o fim dos passos no nível fraco, ou com o fim do giro nos demais), em no máximo 1 s; vindo da direita, o oposto; de frente ou de trás, o tranco é para trás ou para frente, sem inclinação lateral relevante.
- [ ] No impacto, a inclinação da cabeça (só no capacete) e o lean entram **juntos**, e o lean atinge a inclinação máxima em no máximo 0,2 s; em seguida o corpo gira na direção da inércia (ângulo a calibrar).
- [ ] O lean volta ao neutro em tempo definido pelo ângulo do giro (termina junto com o giro, mais devagar para giros maiores e mais depressa para giros menores) e **o corpo está sem nenhum lean no instante em que o mergulho começa**; nunca começa o mergulho inclinado (conferido em gravação quadro a quadro).
- [ ] No nível fraco não há giro do corpo: a cabeça (câmera) e o corpo (lean) inclinam juntos no impacto, o personagem dá os passos laterais para o lado oposto ao do tiro e **a cabeça e o corpo voltam a ficar retos exatamente quando os passos terminam** (nem antes, nem deixando o personagem inclinado).
- [ ] Com o personagem parado, sem nenhuma tecla, um tiro forte no capacete faz o corpo **girar para a direção da inércia e então mergulhar no chão**, sem corrida; o giro e o mergulho se encadeiam sem pausa perceptível.
- [ ] Tiro forte no colete/placa produz a mesma sequência, **sem inclinação de cabeça**.
- [ ] Tiro fraco (arma comum no colete a distância, por exemplo) produz o nível fraco: cabeça e lean inclinam juntos, passos curtos para o lado oposto ao do tiro, e corpo e cabeça voltam retos ao fim dos passos, **sem girar o corpo** e sem mergulho.
- [ ] No nível forte o corpo gira para a direção da inércia (oposta à do tiro) **antes** de os 2 passos e do mergulho; a queda é para a frente já na direção em que o corpo girou.
- [ ] Tiro de escopeta (testar com pelo menos dois calibres, com chumbo e balote) no colete ou na placa produz impacto forte a curta distância; os vários projéteis do mesmo disparo geram **uma** reação.
- [ ] Só os **chumbos** de escopeta sofrem influência de distância: de perto (muitos chumbos acertam) o impacto é forte; de longe (poucos chumbos) cai para o nível fraco ou nenhum.
- [ ] **Balote** de escopeta e tiro de qualquer outro calibre produzem o mesmo impacto a 5 m e a 100 m (sem influência de distância).
- [ ] Tiro de arma de calibre pesado (sniper e similares) produz impacto forte com pouca queda por distância.
- [ ] Tiro em braço ou perna não produz reação por padrão.
- [ ] A inclinação de câmera não altera para onde a mira aponta. O **giro do corpo** (decisão do usuário: o jogador gira e cai na direção da inércia) gira **até ficar de frente para a direção do empurrão, no máximo 90°**, e é proporcional à força. **Durante a reação o jogador não controla a mira** (para não girar o corpo para o lado errado): no nível fraco **não há trava** (não há giro do corpo); no médio o controle volta ao fim da reação; **no mergulho o controle só volta depois que o mergulho termina**. A trava **nunca dura mais de 2,5 s** (valor ajustável) e é liberada na hora se a reação for cancelada, se o jogador morrer ou desmaiar.
<!-- review: (1) confirmar que o nível fraco NÃO trava a mira (a trava existe para o giro do corpo, que o fraco não tem); (2) o tempo máximo de 2,5 s é proposta; (3) esta trava é a primeira vez que o ICM mexe no controle de mira do jogador (os itens 032 e 034 prometiam nunca alterá-lo) — decisão do usuário, registrada aqui como exceção. --> A mira devolvida aponta para onde o corpo ficou.
- [ ] O cambaleio da concussão (032) move o personagem parado, sem comando de andar, quando o nível de choque passa do limiar configurado, e para quando o choque acaba.
- [ ] **Desempenho:** com 10 bots ao alcance atirando em rajada automática no jogador, o item não reduz a taxa de quadros de forma mensurável (custo médio abaixo de 0,05 ms por quadro e abaixo de 20 µs por golpe checado) e não gera alocação por golpe; o log de fim de raid confirma o número de golpes checados, o número de reações e o tempo total.
- [ ] Explosão a menos de 6 m (zona forte da granada) dá o nível forte e empurra o jogador para longe do ponto da explosão; as zonas média e fraca dão os níveis médio e fraco, e fora das zonas não há reação.
- [ ] Tiros a 5°, 10° e 15° da frente produzem recuo com passos para trás, **sem mergulho** e **sem giro maior que 10°**; um tiro a 45° produz giro e inclinação proporcionais; não existe salto brusco de comportamento entre ângulos vizinhos (conferido variando o ângulo em passos de 5°).
- [ ] O ADS é desfeito antes da reação em todos os níveis e com qualquer mira; nenhuma reação começa com o ADS ainda ativo.
- [ ] Em toda reação aplicada a um bot, a IA não retoma o controle do movimento até a reação terminar (sem briga de comandos: o bot não anda sozinho no meio do mergulho).
- [ ] Bot atingido por tiro forte reage com giro e mergulho na direção do tiro; o ICM prevalece sobre a IA durante a reação e depois dela o bot continua funcional (levanta, anda, atira, usa a IA).
- [ ] A pausa mínima entre reações (padrão 0,4 s; mergulho com pausa maior, padrão 3 s) impede reações empilhadas; em rajada, a reação mais forte do intervalo prevalece.
- [ ] No F12 existe uma opção geral e uma por parte (câmera, giro, lean, mergulho), mais a **intensidade geral**, a **quantidade de passos** do nível fraco, a duração do passo lateral e os cortes de nível; padrão ligado só para câmera, giro e lean até o usuário validar o mergulho.
- [ ] **Fika/multiplayer:** a câmera é local; o lean, o giro e o mergulho do jogador seguem a pose e a posição que o jogador já envia aos outros e aparecem para eles como o jogo normalmente mostra (o lean aparece se o jogo o sincroniza, e o mergulho pode aparecer como deitar normal, como já ocorre nos itens 027 e 032); a reação de bot é aplicada só em quem controla o bot (o host) e o resultado chega aos outros pela posição dos bots; a direção e a munição do golpe precisam estar disponíveis também para o jogador que é **client** (conferir na spec técnica); nenhum pacote novo; verificar como host e como client.
- [ ] **Estado entre raids:** inclinação, lean, giro, mergulho pendentes, a trava de reação por vez e as pausas são zerados ao terminar a raid (extração, morte, MIA, troca de mapa) e a raid seguinte começa sem resíduo; desmaiado ou caído não reage.

## Corner cases

- [ ] Jogador no meio de outra ação de movimento (escada, pulo, escalada, posição fixa em arma montada, veículo): sem mergulho; só a câmera, ou nada.
- [ ] Jogador já deitado ou agachado: o mergulho não se aplica (já está no chão); câmera reduzida (a definir).
- [ ] **Mira (ADS) ativa no instante do golpe, com qualquer mira (ferro, ponto vermelho ou luneta):** o ADS é **desfeito antes** de a reação agir (em todos os níveis), para o efeito de inércia não quebrar nem ficar feio; o jogador pode mirar de novo ao fim da reação (se mantiver a tecla pressionada, o ADS só volta depois da trava de mira).
- [ ] Se o giro ou o mergulho forem cancelados (jogador morre, desmaia, ação de movimento em curso), o lean e o giro **terminam de voltar ao neutro** normalmente e nunca deixam o personagem inclinado.
- [ ] **Falta de espaço para deitar (decisão do usuário):** se não há espaço à frente para o mergulho (parede, móvel), o corpo se **arrasta sozinho para trás** o necessário (no máximo ~1,2 m em ~1 s) até caber; o movimento respeita colisão e gravidade e nunca atravessa obstáculo. Se nem assim couber (espaço fechado), o personagem só gira, não mergulha, a trava de mira é liberada e o caso fica no log.
- [ ] Tiro que não penetra (blindagem segura, ricochete): ainda causa reação, com força reduzida pela blindagem.
- [ ] Vários impactos no mesmo quadro (escopeta com vários projéteis, estilhaços, rajada na placa): uma reação só, a maior; direção pela soma ponderada.
- [ ] Escopeta ou calibre pesado contra alvo com blindagem que bloqueia o dano: ainda empurra, com a força reduzida pela blindagem (o impacto físico existe mesmo sem dano).
- [ ] Jogador morto, desmaiado, caído ou com o desmaio ativo no momento do golpe: nenhuma reação.
- [ ] Mergulho em sequência: depois de mergulhar, o jogador pode levantar normalmente; um novo tiro forte enquanto deitado, ou dentro da pausa, não repete o mergulho.
- [ ] Interação com o cambaleio de concussão, a sub-concussão e o esforço (itens 032, 034): os efeitos somam-se com teto, sem passar da velocidade máxima configurada.
- [ ] Interação com mods de movimento e de IA de terceiros: a reação do bot não pode conflitar com o controle de movimento da IA (item 028 e a IA); testar com a IA ativa.
- [ ] Bot sem BotOwner local (espelho de outro jogador no FIKA): não reage localmente.
- [ ] **Cabeça sem capacete:** o tiro que não mata e acerta a cabeça sem capacete reage como com capacete (a mesma tabela de níveis, sem redução de blindagem).
- [ ] **Golpe letal:** se o golpe mata o alvo (jogador ou bot), não há reação; vale o que o jogo já faz (ragdoll e morte).
- [ ] **Concussão, piscada e desmaio no mesmo golpe (itens 027, 033):** a reação, a concussão e a piscada podem acontecer juntas sem se atrapalhar; se o golpe causa **desmaio**, o desmaio prevalece e cancela a reação em curso (lean e giro voltam ao neutro).
- [ ] **Mãos e itens:** jogador usando item médico (cura própria ou de aliado) ou em qualquer sequência de mãos do ICM (curas, cirurgia, drop de emergência): **sem giro e sem mergulho**, para não interferir na sequência de mãos, que já se mostrou frágil (itens 023 a 025); só a câmera e o lean. O ADS é desfeito antes (ver a regra de mira).
- [ ] **Entrada de movimento durante a reação:** nos níveis médio e forte as teclas de movimento e o mouse do jogador são **ignorados** durante o giro e o mergulho; no nível fraco os passos laterais somam-se ao movimento do jogador. Jogador **já andando** no instante do golpe: a reação substitui a direção pela da inércia.
- [ ] **Chumbos de escopeta:** o número de chumbos que acertam para dar nível fraco, médio e forte é calibrado em jogo (valores iniciais no F12); um único chumbo isolado não passa do nível fraco.
- [ ] **Novo golpe com uma reação em curso:** é **ignorado** (uma reação por vez); só os chumbos do mesmo disparo elevam a reação em curso, e só enquanto ela ainda está nas etapas 1 e 2 (antes do mergulho).
- [ ] **Tiro de frente ou de trás:** ver as regras de "Comportamento desejado" (de frente: recuo sem mergulho; de trás: empurra para a frente).

## Fora de escopo

- [ ] Reação de **outros jogadores** vista por você (cada jogador reage no seu próprio cliente).
- [ ] Ragdoll ou animação nova de queda (usa-se só o mergulho que já existe); queda de costas.
- [ ] Grunhido ou voz de dor do impacto (cabe ao item de voz do SFT, 019).
- [ ] Veículos, BTR, posição fixa em arma montada e a base (esconderijo): sem reação.
- [ ] Dano extra por queda ou colisão causada pela reação.

## Referências

- Itens relacionados: 028 (bot que acorda desorientado), 032 (cambaleio, sprint e tropeção; reaproveita o mergulho), 033 (gatilhos automáticos da concussão), 034 (esforço e sub-concussão).
- Conversa de 2026-11-12: decisões do usuário (reação completa em sequência: cabeça, giro do corpo, corrida de 2 passos e mergulho; colete igual ao capacete sem a inclinação da cabeça; força maior com escopeta de qualquer munição e com calibre pesado; distância influencia; bots e explosões incluídos; construído em partes com build final completo; lean acelerado; movimento sem comando também para o cambaleio da concussão).

## Histórico

| Data | Evento |
|---|---|
| 2026-11-12 | Item criado via `/add-backlog-item` |
| 2026-11-12 | Decisões do usuário na revisão técnica: a corrida forçada foi descartada ("girou, mergulhou", só o mergulho já existente); falta de espaço = o corpo se arrasta para trás; uma reação por vez (nenhuma nova tentativa enquanto uma estiver em andamento, jogador e bots, incluindo o tropeço 032); nível médio = câmera, lean, giro e 2 passos curtos freando a inércia |
| 2026-11-12 | Aprovado pelo usuário: a tabela região × munição → nível (bala comum na cabeça = médio; bala comum no tronco = fraco; escopeta ou ≥ 3000 J na cabeça ou no tronco = forte; braço e perna sem reação). Restam duas confirmações: a trava de mira no nível fraco (proposta: sem trava) com o teto de 2,5 s, e o valor de reserva da curva de distância dos chumbos |
| 2026-11-12 | Respostas do usuário à revisão: ângulo do tiro contínuo (5°, 10° e 15° da frente = recuo sem mergulho); mapeamento explosão → nível pela zona aprovado, zona forte da granada 4 → 6 m; o ICM prevalece sobre a IA em todo movimento aplicado a bot; ADS desativado antes de qualquer reação. Em aberto: a tabela região × munição → nível |
| 2026-11-12 | Revisão `/review-spec` — 12 gaps/contradições corrigidos (visão geral desatualizada, nível médio ambíguo, câmera × fim dos passos, tiro de frente/trás, direção do tiro, mira travada com teto e exceção às promessas dos itens 032/034, bots, explosões por zona, desempenho mensurável, lean no FIKA) + 9 corner cases + fora de escopo preenchido; 5 decisões novas marcadas com `<!-- review -->` |
| 2026-11-12 | Acréscimo do usuário: tiro de escopeta (qualquer calibre) no colete/placa tem impacto forte |
| 2026-11-12 | Aprovado pelo usuário: a blindagem reduz o nível do impacto conforme a classe, sem nunca zerar |
| 2026-11-12 | Aprovado pelo usuário: limiar de calibre pesado em 3000 J de energia da munição |
| 2026-11-12 | Decisões do usuário: quantidade de passos configurável no F12; giro até 90° aprovado; mira travada durante a reação e, no mergulho, só devolvida depois do mergulho; contar chumbos aprovado com requisito de desempenho (portões baratos, sem checar bots longe, sem alocação, teto de bots reagindo) |
| 2026-11-12 | Decisão do usuário: lean também no nível fraco; a sequência do fraco é tiro, câmera e lean inclinam, passos laterais para o lado oposto, corpo e cabeça voltam retos quando os passos terminam |
| 2026-11-12 | Correção do usuário: o lean entra junto com a inclinação da cabeça, na etapa 1 (não no giro); no giro o lean só volta ao neutro, com velocidade definida pelo ângulo do giro |
| 2026-11-12 | Acréscimo do usuário: o lean rápido faz parte da sequência de inércia (giro, corrida, mergulho); sobe e volta depressa, com a velocidade da volta definida pelo ângulo do giro; o corpo deve estar reto, sem lean, quando a corrida começa |
| 2026-11-12 | Respostas do usuário à revisão: níveis aprovados (fraco com um passo lateral sem girar); giro do corpo na direção da inércia e queda para a frente depois; distância afeta só os chumbos de escopeta (balote e demais calibres sem distância); proposta de checagem leve (classe da arma + energia por munição + número de disparo) registrada para discussão |
| 2026-11-12 | Revisão pelo usuário: a reação vira a sequência completa (cabeça, giro, corrida de 2 passos, mergulho); armas de calibre pesado entram na lista de impacto forte; a distância passa a influenciar a força (curva a definir); passos simples substituídos |
