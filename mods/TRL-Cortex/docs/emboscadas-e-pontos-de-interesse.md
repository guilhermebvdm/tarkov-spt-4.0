---
title: TRL-Cortex — Emboscadas, Comportamento Furtivo e Pontos de Interesse
date: 2026-10-26
status: 🟢 Vivo
authors: Guilherme / AI Assistant
---

# TRL-Cortex — Emboscadas, Comportamento Furtivo e Pontos de Interesse

Este documento detalha o sistema de **Emboscadas, Ocultamento, Comportamento de "Rato" (*Ratting*) e Interação Orgânica com Pontos de Interesse (POIs)** no TRL-Cortex.

Em simuladores táticos como o Escape From Tarkov, a imprevisibilidade de jogadores reais vem de ações que quebram o padrão de combate convencional: esperar em cantos escuros, montar armadilhas com iscas, esconder-se em folhagens densas e fingir recuos. O TRL-Cortex replica exatamente essas condutas humanas na IA.

---

## 1. Comportamento Orgânico em Pontos de Interesse (POIs)

No jogo base e em mods simplificados, os bots correm até um ponto de rota e ficam estáticos como estátuas. No TRL-Cortex, a frequência a um POI é composta por **micro-comportamentos contextuais**:

```
[ Chegada ao POI ] ──> Checagem Rápida de Segurança (360°)
                               │
                               ▼
               [ Tempo de Permanência (Dwell Time) ]
                               │
         ┌─────────────────────┼─────────────────────┐
         ▼                     ▼                     ▼
 [ Inspeção de Loot ]   [ Manutenção de Arma ] [ Vigilância Ativa ]
  Examina caixas/mesas   Mag-check, postura     Cobre entradas e
  e simula busca         em descanso            janelas em pausas
```

* **Tempo de Permanência (*Dwell Time*):** Os bots permanecem no local por um período orgânico sorteado (ex: 20s a 90s para PMCs; até 3 minutos para Scavs fuçando áreas de sucata).
* **Inspeção de Contêineres e Mesas:** O bot aproxima-se de caixas de madeira, jaquetas ou gavetas e simula inspeção (sons de zíper, revista ou toque de madeira), gerando pistas sonoras no ambiente para quem estiver por perto.
* **Manutenção Pessoal:** Em pausas sem combate, bots realizam ações de rotina militar: verificar quantidade de balas no carregador (*Check Magazine*), conferir a câmara da arma ou ajustar a bandoleira.

---

## 2. O Comportamento "Mocado" / Entocado em Quartos (*Room Camping / Ratting*)

O famoso comportamento de "Rato" (*Rat*) surge quando o bot calcula que enfrentar o inimigo abertamente é desvantajoso.

### 2.1 Gatilhos de Ativação
* Bot severamente ferido sem cobertura médica imediata;
* Bot desprovido de armadura pesada enfrentando passos de inimigo bem equipado;
* Bots com traço de personalidade *Rat*, *Coward* ou *SnappingTurtle*;
* Scav que encontrou item de altíssimo valor e prioriza a sobrevivência.

### 2.2 Protocolo de Ocultamento no Cômodo
1. **Escolha da Posição:** O bot entra em um quarto, banheiro ou sala sem saída e **fecha a porta atrás de si**.
2. **Posicionamento no Canto Cego:** Encosta-se no canto escuro mais distante do ângulo de abertura da porta, abaixando a postura (`PoseLevel = 0.2f` ou deitado atrás de camas/móveis).
3. **Apagão Total de Emissões:** Lanternas e lasers táticos são imediatamente desligados.
4. **Disciplina Rigorosa de Áudio:** O bot congela o movimento. É estritamente proibido girar o tronco bruscamente para não disparar o som característico de sapatos arrastando no piso (*footstep shuffle*), que jogadores experientes usam para detectar presença.
5. **Gatilho de Disparo:** A mira fica travada na maçaneta / fresta da porta. No momento em que a porta abre ou o jogador cruza o batente, o bot abre fogo em rajada violenta à queima-roupa mirando no tórax ou nas pernas.

---

## 3. Emboscada em Moitas e Vegetação (*Bush Camping / Foliage Concealment*)

Em mapas de mata densa (*Woods*, *Shoreline*, arredores de *Customs* e *Lighthouse*), o relevo vegetal é o principal esconderijo.

### 3.1 Seleção do Ponto de Emboscada
* O `Squad Coordinator` avalia nós de NavMesh que colidem com volumes de folhagem densa e possuem linha de visada para uma **rota de afunilamento de jogadores** (trilhas de terra, pontes de madeira, brechas em cercas de arame).

### 3.2 Postura de Camuflagem
* O bot entra no centro do colisor da moita e adota postura deitada (`PoseLevel = 0.0f` / *Prone*) ou agachada baixa entre os galhos.
* **Arma em Semiautomático:** Fuzil configurado em tiro único com silenciador (se equipado).
* **Imobilidade Absoluta:** O bot não se mexe para não emitir o som de galhos estalando (*bush rustling sound*).
* **Janela de Engajamento:** O bot não atira no primeiro instante em que vê o jogador a 40 metros. Ele **espera o jogador aproximar-se a menos de 15 metros** ou espera que o jogador ultrapasse sua linha de visão de costas antes de abrir fogo letal.

---

## 4. Espera Tática em Quinas e Troncos (*Corner Trapping*)

Em vez de fatiar ativamente para fora, o bot monta uma **Armadilha de Ângulo Reverso (*Reverse Angle Trap*)**:

```
[ Parede / Quina ]
        │
        │ <── Jogador vem avançando pelo corredor
        │
────────┘
       ▲
       │  (Distância de 3 a 4 metros)
       │
   [ Bot Agachado em Ângulo Fechado ] ──> Mira travada no ponto de surgimento
```

* **Como Funciona:** O bot recua 3 a 4 metros do vértice da parede e posiciona-se em um ângulo obtuso.
* **Vantagem de Reação:** Quando o jogador dobra a esquina, a cabeça do jogador surge primeiro na linha de visada do bot, que já está com a arma estabilizada e descansada, conferindo a vantagem do primeiro disparo sem precisar mover a mira.
* **Atrás de Árvores:** O bot posiciona-se atrás de troncos grossos e utiliza inclinação tática leve (*Lean Q/E*), mantendo a silhueta 80% coberta pela madeira maciça.

---

## 5. A Manobra da Isca (*The Bait & Switch*)

Uma das táticas mais sofisticadas de esquadrão, onde dois bots cooperam para enganar o jogador:

```
                      [ JOGADOR ]
                          │
          (Ouve tiros/    │  (Avança achando que vai pegar kill fácil)
           vê o Bot A)    │
                          ▼
                  [ Bot A (A ISCA) ]
                   • Dispara 2 tiros ao léu
                   • Finge recuar mancando ou correndo
                          │
                          │ (Passa pelo ponto de emboscada)
                          │
                  ┌───────┴───────┐
                  ▼               ▼
          [ Rota de Fuga ]   [ Bot B (O EMBOSCADOR) ]
                              • Escondido na sala ao lado
                              • Atira nas costas/flanco do jogador!
```

### 5.1 Sequência Operacional da Isca:
1. **Detecção do Jogador em Posição Forte:** O esquadrão percebe que o jogador está em uma posição difícil de invadir de frente.
2. **Ativação da Isca (Bot A):**
   * Dispara tiros propositais na parede ou grita uma fala de provocação/dor;
   * Mostra a silhueta rapidamente no corredor e corre fingindo desespero, simulando estar sem munição ou ferido.
3. **O Golpe de Flanco (Bot B):**
   * Permanece em silêncio absoluto atrás de um balcão, porta entreaberta ou carcaça de carro.
   * Quando o jogador se empolga na perseguição ao Bot A e cruza a linha de visada, o Bot B surge no flanco cego ou pelas costas do jogador e efetua o abate.

---

## 6. Outros Cenários Especiais de Trapaça e Emboscada

### 6.1 A Armadilha de Cadáver / Loot (*The Loot Trap*)
* Em áreas de passagem frequente, após abater um Scav ou PMC, o esquadrão não vai imediatamente saquear o corpo.
* Um integrante posiciona-se em *Overwatch* a 25 metros vigiando a mochila do cadáver.
* Quando um jogador ou Player Scav se abaixa para saquear o corpo (ficando imóvel na tela de inventário), o bot atirador desfere o disparo cirúrgico na cabeça.

### 6.2 O Falso Recuo (*Feigned Retreat*)
* Em tiroteio de corredor, o bot é atingido por um tiro no braço, grita de dor e corre desesperadamente para dentro de uma sala.
* O jogador ouve os passos de corrida e avança rápido para finalizar o bot antes que ele se cure.
* Ao cruzar a porta afobado, o bot **não está se curando**: ele parou imediatamente atrás da porta de arma empunhada e aguarda a entrada do jogador.

### 6.3 A Emboscada de Apagão (*Blackout Ambush*)
* Em áreas industriais ou subterrâneas escuras (Bunkers de *Reserve*, Túneis da *Factory*, corredores escuros de *Interchange*):
  * Bots cortam todas as lanternas e operam no escuro absoluto.
  * O feixe de luz da lanterna tática só é acionado no **exato milissegundo em que o bot puxa o gatilho**, ofuscando a visão do jogador (*dazzle effect*) enquanto dispara em rajada.

---

## 7. Matriz de Frequência de Emboscadas por Arquétipo

| Tipo de Emboscada | PMC Operador | Scav Comum | Boss / Guarda | Cultistas |
|---|---|---|---|---|
| **Mocado em Quarto (*Rat*)** | Raro (só se ferido grave). | Comum se ouvir passos pesados. | Nunca (mantêm postura dominante). | Médio (escondidos em banheiros escuros). |
| **Camuflagem em Moita** | Médio (snipers e posições de vigilância). | Comum no susto / fuga. | Raro (preferem estruturas e barricadas). | **Altíssimo (emboscada com faca/fumo).** |
| **Manobra da Isca (*Bait*)** | **Alto (tática coordenada de esquadrão).** | Acidental / Caótico. | Alto (guardas avançam enquanto Boss cobre). | Raro (usam fumaça e ataque silencioso). |
| **Armadilha de Loot** | Alto (vigiam caixas abertas e corpos). | Raro (o próprio scav vai direto catar o loot). | Médio (Glukhar e guardas vigiam mortos). | Raro. |
| **Falso Recuo** | **Alto (recua para ângulo fechado pré-mirado).** | Raro (fuga real em pânico). | Alto (Shturman/Tagilla atrai para emboscada). | Alto. |
