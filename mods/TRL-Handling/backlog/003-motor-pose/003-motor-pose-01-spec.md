# 003 — Motor de pose

**Mod:** TRL-Handling
**Status:** Backlog
**Criado:** 2026-12-14

## Visão geral

A postura guardada pelo H-002 passa a mover a arma do jogador local. A pose de cada postura (posição e giro da arma) vem da parte de servidor (H-034), em seis canais com nomes por extenso nos eixos da câmera, e é somada como **diferença** sobre a pose que o jogo deixou no quadro, sem apagar o que o jogo ou o BodyCamera fazem. O giro acontece em volta de um ponto escolhido por postura (coronha, mão direita ou cano). Cobre MOV-01, MOV-02, MOV-08, MOV-10 e MOV-11 da [reanálise](../../docs/01-reanalise-e-arquitetura.md) (§2, §3, §5.1 princípios 4, 5 e 8, §5.2, §5.3). A transição por curva por canal é do H-004; aqui a troca usa uma transição simples e provisória.

## Comportamento atual

- O TRL-Handling 0.3.1 guarda a postura (H-002), mas a arma não se move: a postura só aparece no log.
- O StancesAndMobility reescreve a pose inteira a cada quadro, a partir da pose do jogo antes do balanço final, e apaga o que outro mod escreveu antes dele (§2.2). Gira em volta da origem do osso da arma, nos eixos locais da arma, onde Y é ao longo do cano e Z é vertical; isso já inverteu dois eixos para o Guilherme (MP-01-02). Usa uma mola igual para os seis canais, o que faz a troca parecer uma reta (§2.3). Lê seis campos por reflexão a cada quadro.
- Comportamento do StancesAndMobility que o Guilherme usa e que este item **mantém**: pose por postura (High Ready, Low Ready, Custom); ao mirar, a pose da postura sai e a mira é a do jogo; proteções contra a câmera virar com FPS baixo; a chave de mira em trilho lateral que endireita ou não a arma (item 021, padrão desligada); a posição da câmera em primeira pessoa.

## Comportamento desejado

**Pose por postura, da parte de servidor.** Para cada postura 1 a 3, o servidor envia:
- seis canais, nos eixos da câmera: **lado** (direita +), **altura** (cima +), **frente** (frente +), em metros; **cano sobe/desce** (sobe +), **cano aponta** (direita +), **tomba** (horário +), em graus;
- o **ponto de giro**: coronha, mão direita ou cano;
- o desvio de cada **cotovelo** (esquerdo e direito), em metros nos eixos da câmera, padrão zero;
- a duração da transição provisória para entrar na postura, em segundos.

Também do servidor: a duração da transição provisória para entrar e sair da mira.

A Stance 0 não tem pose: é o jogo base. Os valores de fábrica partem dos números do StancesAndMobility convertidos para os eixos novos; o Guilherme fecha os valores finais no editor (H-005).

**Escrita relativa, em camadas.** A cada quadro, depois que o jogo monta a pose da arma, o motor soma a diferença da postura. Camadas, nesta ordem: postura, mira, reação (a reação é o H-006; aqui fica vazia). O motor guarda a diferença que aplicou. Outro mod que leia a pose depois dele vê a pose com a postura (o BodyCamera soma a dele por cima).

**Ordem com o BodyCamera.** O motor roda antes do BodyCamera no mesmo quadro, mesmo se o BodyCamera religar no meio da raid. Se a ordem inverter, o motor não apaga o BodyCamera (escrita relativa); só os pontos de giro do BodyCamera passam a ver a pose sem a postura.

**Mira.** Ao mirar, a diferença da postura vai a zero com a transição provisória e a mira é a do jogo. Ao soltar a mira, volta à pose da postura. A curva de mira própria (com o caminho pela Stance 0, MOV-04) é do H-004.

**Transição provisória (até o H-004).** Ao trocar de postura ou de mira, cada canal sai da diferença **visível naquele instante** e chega à nova em tempo fixo, com aceleração e frenagem suaves, sem passar do alvo. Trocar de alvo no meio do caminho parte da diferença visível, sem salto.

**Ponto de giro.** O giro de cada postura acontece em volta do ponto escolhido: o ponto não se desloca com o giro; o resto da arma gira em volta dele. Coronha é o ponto de giro do próprio jogo para a arma.

**Cotovelos.** O desvio de cada cotovelo da postura é somado ao alvo do cotovelo antes de o jogo resolver o braço. As mãos continuam presas à arma. Os eixos do desvio são os do corpo, com 65% da inclinação do olhar (conta do jogo). Com desvio zero (padrão), os braços ficam como o jogo faz.

**Proteções contra a câmera virar (MOV-02).** Cada canal de giro fica limitado a ±60° e cada canal de posição a ±0,5 m, depois de somar os valores. Se alguma conta der valor inválido (não número), o quadro não aplica nada e a diferença volta a zero, com aviso no log uma vez.

**Parede (D-4).** A postura continua visível enquanto o jogo confere se a arma atravessa a parede, mas a conferência não a considera: com a arma no ombro direito, o jogo mede a partir do corpo, com o cano reto para a frente. Em postura, o cano pode atravessar uma parede ao lado, e a arma recua de frente para a parede como se estivesse na Stance 0. É o comportamento de hoje.

**Mira em trilho lateral (MOV-08).** `Straighten Weapon On Canted Sights` (seção `2. Stances`, padrão desligada): ligada, ao mirar por uma mira lateral, a arma fica reta (sem o tombamento do jogo); desligada, o jogo decide.

**Posição da câmera em primeira pessoa (MOV-10).** Chave própria `Enable Camera Position` (seção `3. Camera`, padrão ligada, como o Guilherme usa hoje no StancesAndMobility) e três ajustes finos (lado, altura, frente, em metros) somados à posição-base do servidor, aplicados uma vez quando a sessão começa e quando a chave ou um valor muda. Desligada, a câmera fica como o jogo faz. Código próprio, reescrito do zero (D-1).

**Terceira pessoa (MOV-11).** Não existe: o motor age só no jogador local em primeira pessoa.

**Interruptores.** O motor de pose segue `Enable Stances` (H-002): desligada, a diferença vai a zero e o motor não roda. A posição da câmera tem a chave própria. Sem os valores do servidor, nada disso liga.

**Custo (D-12).** No máximo 0,05 ms por quadro para a pose, medido pelo cronômetro do mod, sem alocar memória a cada quadro; as referências da arma (pontos de giro, ossos) são buscadas uma vez por troca de arma.

**Bônus de uso** ([padrão TRL](../../../../docs/technical/trl-mechanic-usage-registry.md), R5, decisão por critério):
- O motor de pose não tem chave própria: é a postura (`posture`, H-002), que já entra no bônus.
- `Enable Camera Position`: **fora do bônus**. Motivo: ajuste de conforto da câmera, não deixa o jogo mais difícil.
- `Straighten Weapon On Canted Sights`: **fora do bônus**. Motivo: ajuste de conforto da mira.

**Termos criados neste item**

**Diferença** — o quanto o motor desloca e gira a arma em relação à pose que o jogo deixou no quadro.
**Camada** — uma fonte de diferença (postura, mira, reação); as camadas se somam.
**Ponto de giro** — o ponto da arma que não se move quando a postura gira a arma.
**Transição provisória** — a passagem em tempo fixo entre duas diferenças, usada até o H-004 trazer as curvas por canal.

## Critérios de aceite

- [ ] Na raid e no hideout, com `Enable Stances` ligada e os valores do servidor recebidos, as Stances 1, 2 e 3 levam a arma para três poses diferentes; a Stance 0 deixa a arma igual ao jogo sem o mod.
- [ ] Cada canal mexe no eixo que o nome diz: aumentar o valor de **lado** leva a arma para a direita da tela, **altura** para cima, **frente** para longe; **cano sobe/desce** levanta o cano, **cano aponta** vira o cano para a direita, **tomba** gira a arma no sentido horário (conferível no editor do H-005 ou mudando o `values.json` do servidor).
- [ ] Com o ponto de giro na coronha, um giro de cano sobe/desce mantém a coronha no lugar na tela; com o ponto no cano, mantém a boca do cano no lugar.
- [ ] Mirar a partir de qualquer postura leva a arma à mira do jogo, sem desvio no retículo; soltar volta à postura.
- [ ] Trocar de postura no meio de uma transição não dá salto visível na arma.
- [ ] Com o BodyCamera ligado, o balanço e a inércia dele continuam aparecendo por cima da postura; ligar e desligar o BodyCamera no meio da raid não apaga a postura.
- [ ] Com FPS travado em 20, trocar de postura repetidamente por 30 s não vira a câmera nem gera aviso de valor inválido.
- [ ] Desligar `Enable Stances` no F12 com a arma em postura leva a arma ao jogo base; religar volta à postura atual (Stance 0 depois do desligar, pelo H-002).
- [ ] `Enable Camera Position` ligada muda a posição da câmera; desligada, volta à do jogo, sem reiniciar a raid.
- [ ] Cronômetro de custo: a pose fica em até 0,05 ms por quadro na média de 60 s em raid.
- [ ] **Fika/multiplayer:** o motor age só no personagem do próprio jogador, em cada cliente; o host e o headless não movem a arma de convidados nem de bots. Até o H-007, os outros jogadores veem a minha arma na pose do jogo base (sem postura), e eu vejo a deles do mesmo jeito.
- [ ] **Estado entre raids:** a diferença começa em zero a cada sessão (raid ou hideout); a referência da arma e dos ossos é descartada no fim da sessão; nada da raid anterior sobra na próxima (sem retorno da arma no início, ao contrário do StancesAndMobility).

## Corner cases

- **Troca de arma:** a pose continua aplicada na arma nova, partindo de zero diferença para a arma que entra (sem herdar a da anterior); referências relidas uma vez.
- **Arma sem coronha:** o ponto de giro coronha usa o ponto do jogo para arma sem coronha.
- **Arma não de fogo nas mãos (faca, granada, remédio):** sem pose; a diferença vai a zero.
- **Travas do H-002 (deitar, apoio, bipé, arma fixa, escada):** a postura vai a 0 pelo dono; o motor leva a diferença a zero com a transição. Na arma fixa e no apoio o motor só termina de levar a diferença a zero; não aplica postura.
- **StancesAndMobility instalado:** se a parte de arma dele estiver ligada, ele pode reescrever a pose depois do motor; o guia de convivência ([02](../../docs/02-convivencia-stancesandmobility.md)) diz o que desligar nele. A spec técnica confirma a ordem.
- **Tiro às cegas:** a postura sai enquanto ele dura e vale a pose do jogo.
- **Coronha dobrada ou aberta em postura:** a arma passa suavemente para a pose com o ponto de giro novo.
- **Morte:** sem pose a partir da morte; nenhuma linha de erro.
- **FPS muito baixo ou travada longa (alt-tab):** a transição avança pelo tempo real, limitada a um passo máximo por quadro; não salta além do alvo.
- **Valores do servidor fora do limite** (por exemplo 90° num canal de giro): o servidor já limita pelo mínimo e máximo; o cliente aplica os batentes de ±60° e ±0,5 m mesmo assim.
- **Hideout:** pose aplicada igual à raid; a postura inicial do H-002 não se aplica no hideout.
- **Entrar na mira no meio de uma troca de postura:** a diferença parte do ponto visível e vai a zero no tempo da mira; o retículo só fica alinhado quando a diferença chega a zero.
- **Valores do servidor chegando tarde:** o motor liga quando chegarem (pela base do H-034), partindo de diferença zero.
- **`Enable Mod (Global)` desligada no meio da raid:** igual a desligar `Enable Stances`: diferença a zero no mesmo quadro em que o motor desliga (sem transição, porque o motor para de rodar).

## Fora de escopo

- Curvas por canal, duração e atraso por transição e a curva de mira (H-004).
- Editor no jogo (H-005).
- Camada de reação, tranco e kick (H-006).
- Sincronização da postura com os outros jogadores (H-007).
- Ajuste fino da pose pelo jogador no F12: fica para o editor (H-005), como deslocamento sobre a base do servidor.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-12-14 | Spec criada via `/create-spec` |
| 2026-12-14 | Revisão `/review-spec` — 1 gap (duração da mira) + 3 corner cases (mira no meio da troca, valores tarde, chave geral) |
| 2026-12-14 | Ajustes da spec técnica: câmera ligada por padrão (valor em uso hoje), apoio e arma fixa só terminam a transição |
| 2026-12-14 | Review técnica 01: parede corrigida, eixos do cotovelo, tiro às cegas, coronha dobrada |
