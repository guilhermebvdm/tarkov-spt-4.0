# 004 — Transição por curvas

**Mod:** TRL-Handling
**Status:** Backlog
**Criado:** 2026-12-15

## Visão geral

A troca de postura deixa de ser um movimento igual para todos os canais. Cada canal da arma (lado, altura, frente, cano sobe, cano aponta, tomba) ganha a própria curva em cada transição, com atraso e duração próprios, vinda da parte de servidor. A entrada na mira acompanha o tempo de mira da arma, e a câmera vai direto ao olho, sem mergulhar. Cobre MOV-04 a MOV-07 da [reanálise](../../docs/01-reanalise-e-arquitetura.md) (§2.3, §2.4, §5.2) e o requisito PA-01-02 do H-003.

## Comportamento atual

- **TRL-Handling 0.4.1:** os seis canais andam juntos, em tempo fixo (0,35 s entre posturas, 0,20 s na mira). Trocar de alvo no meio do caminho para a arma de um quadro para o outro.
- **Câmera ao mirar:** ela segue a mira enquanto a arma ainda está em postura, e mergulha por um instante (cerca de 7 cm na AK-74M em High Ready, por simulação).
- **StancesAndMobility:** usa uma mola igual para os seis canais. Nas Stances 1 e 3, ao mirar, a arma passa pela Stance 0 por 120 ms com a mira segurada, para não fazer a volta de cima para baixo (item 017). Tem uma compressão da velocidade de mira entre armas leves e pesadas, em 0% no uso do Guilherme.

## Comportamento desejado

**Curvas por canal.** Cada postura tem um conjunto de curvas para **entrar** nela e um para **voltar à frente**; há mais um conjunto para **entrar na mira**. Mira → postura e postura → postura usam o "entrar" da postura de destino. Cada curva diz, ao longo do tempo, quanto do caminho o canal já andou; atraso e duração fazem parte da curva. De fábrica:
- ao voltar à frente, o cano parte primeiro e a coronha chega ao ombro por último;
- ao entrar em postura, a coronha sai do ombro primeiro e o cano vem depois;
- partindo do repouso, nenhum canal passa do alvo;
- tempos totais: High Ready 0,38 s para entrar e 0,36 s para voltar; Low Ready 0,30 s; Custom 0,32 s.

**Mira no tempo da arma.** Entrar na mira a partir de uma postura acompanha a velocidade de mira da arma: rápida numa pistola, lenta numa metralhadora, entre 0,12 s e 0,45 s. A pose termina de sair quando a câmera está a cerca de 90% do caminho.

**Câmera sem mergulho.** Ao mirar, a câmera vai do ponto normal direto ao ponto final da mira, enquanto a arma sobe até o olho. O mod não segura nem altera a velocidade de mira do jogo.

**Trocar de ideia no meio.** Trocar de postura ou de mira durante um movimento parte do ponto e da velocidade visíveis naquele instante: a velocidade antiga some em 0,12 s, sem salto, sem parada seca e sem se acumular entre trocas. Se a arma já ia rápido para uma posição além da nova, ela pode passar um pouco da nova antes de voltar (até cerca de 7° no pior caso do teste), mas nunca da antiga.

**Compressão da velocidade de mira (MOV-07).** `ADS Speed Compression (%)` (seção `4. Aiming`, 0 a 100, padrão 0): aproxima a velocidade de mira de armas leves e pesadas. O bônus de velocidade de mira das skills fica de fora. Só no próprio personagem. Desligada (0), devolve a velocidade do jogo na hora.

**Régua de transição (MOV-06).** Com o log de depuração do item ligado, cada transição terminada escreve uma linha: de onde para onde, duração, se interrompeu outra, maior velocidade de giro, maior excesso além do alvo e a faixa percorrida pela câmera.

**Interruptor.** As curvas não têm chave própria: fazem parte de `Enable Stances`.

**Bônus de uso** ([padrão TRL](../../../../docs/technical/trl-mechanic-usage-registry.md), R5, decisão por critério):
- Transição por curvas: sem chave própria; conta como `posture` (H-002).
- `ADS Speed Compression (%)`: **fora do bônus**. Motivo: ajuste de sensação, que deixa a arma pesada mais rápida de mirar.

**Termos criados neste item**

**Conjunto de curvas** — as seis curvas, uma por canal, de um tipo de transição.
**Fase da mira** — o quanto da entrada na mira já passou, medido pela velocidade de mira da arma em vez do relógio.
**Resíduo** — a velocidade que o canal tinha quando a transição foi interrompida, que some em tempo fixo.

## Critérios de aceite

- [ ] Ao voltar da High Ready para a frente, o cano começa a descer antes de a coronha avançar; ao entrar, a coronha sai antes de o cano subir (visível em câmera lenta ou no editor do H-005).
- [ ] Mirar a partir das Stances 1, 2 e 3 não mostra mergulho nem volta da câmera; a régua do log mostra a câmera sempre entre o ponto normal e o ponto da mira, com folga de 5 mm.
- [ ] No fim da mira, o retículo fica alinhado como no jogo, com mira de ferro, colimador e luneta.
- [ ] Mirar com uma pistola termina visivelmente antes de mirar com uma metralhadora, a partir da mesma postura.
- [ ] Inverter a postura no meio do movimento, várias vezes seguidas, não dá salto nem parada seca, e a arma nunca passa do batente de ±60° e ±0,5 m.
- [ ] Com FPS 30, 60 e 144, a troca de postura leva o mesmo tempo (diferença de até um quadro).
- [ ] `ADS Speed Compression (%)` em 50 aproxima o tempo de mira de uma pistola e de uma metralhadora; em 0, o tempo volta ao do jogo sem reiniciar a raid.
- [ ] Cronômetro: pose da arma em até 0,05 ms por quadro na média, trocando de postura sem parar.
- [ ] **Fika/multiplayer:** curvas, câmera e compressão agem só no personagem do próprio jogador; bots e outros jogadores não mudam. A troca vista pelos outros é do H-007.
- [ ] **Estado entre raids:** nenhuma transição, velocidade ou correção de câmera sobra de uma sessão para outra; a velocidade de mira do jogo é devolvida quando a compressão desliga.

## Corner cases

- **Mirar no meio de uma volta à frente:** a pose passa a sair no tempo da mira.
- **Soltar a mira no meio da entrada:** a arma volta à postura a partir do ponto visível; a câmera volta ao normal pelo jogo.
- **Ombro esquerdo, recarga com a arma mirando, tiro às cegas:** a correção da câmera vale em todos os caminhos em que o jogo calcula a câmera da mira. No ombro esquerdo o jogo põe a arma numa posição própria, e a correção se ajusta a ela.
- **Arma apoiada ou arma fixa:** o jogo usa outra câmera; a correção não age.
- **Mira lateral endireitada:** faz parte da mira final e não entra na correção.
- **Troca de arma ou morte no meio:** a transição é descartada.
- **FOVFix instalado:** ele troca a suavização da câmera, mas usa o mesmo alvo; a correção continua valendo. A posição da câmera fora da mira passa a ser a dele (`Enable Camera Position` do H-003 fica sem efeito).
- **CustomClasses instalado:** o bônus de velocidade de mira da classe entra depois da compressão.
- **StancesAndMobility com a compressão dele ligada:** comprime duas vezes; o guia de convivência manda deixar em 0.
- **Curva com defeito no servidor** (não começa em 0, não termina em 1): o motor não liga nesta sessão e o aviso diz qual.

## Fora de escopo

- Editor das curvas (H-005).
- Tranco no fim da mira e kick de troca (H-006).
- Transição vista pelos outros jogadores (H-007).

## Histórico

| Data | Evento |
| --- | --- |
| 2026-12-15 | Spec criada via `/create-spec` |
| 2026-12-15 | Revisão `/review-spec` — 4 corner cases (mirar no meio da volta, FOVFix, CustomClasses, curva com defeito); critérios da câmera e de FPS com número |
| 2026-12-15 | Review técnica 01: passar do alvo em interrupção, ombro esquerdo, skill fora da compressão |
