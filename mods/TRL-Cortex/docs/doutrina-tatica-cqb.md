---
title: TRL-Cortex — Doutrina Tática de Movimentação CQB
date: 2026-10-26
status: 🟢 Vivo
authors: Guilherme / AI Assistant
---

# TRL-Cortex — Doutrina Tática de Movimentação CQB

Este documento detalha o **Eixo 3 (Doutrina Tática & Combate CQB)** do TRL-Cortex. Ele traduz os procedimentos operacionais padrão (SOP) das forças de operações especiais reais para **máquinas de estado, vetores matemáticos e regras de IA no Unity**, permitindo que os bots ajam como operadores profissionais em ambientes fechados (corredores, salas, dormitórios, escadas e cruzamentos).

---

## 1. Princípios Fundamentais do CQB Militar

O combate em ambientes confinados (*Close Quarters Battle*) é dominado por geometria de ângulos, gerenciamento de pontos de estrangulamento e sincronia de equipe.

```
       [ CORREDOR EXTERNO ]
                 │
                 ▼
         ┌───────────────┐
         │  FATAL FUNNEL │  <── Marco da porta: Ponto de maior risco.
         └───────┬───────┘      Proibido estagnar ou hesitar aqui.
                 │
      ┌──────────┴──────────┐
      ▼                     ▼
[ Canto Próximo ]     [ Canto Fundo ]
(Hard Corner)         (Soft Corner)
```

### 1.1 O Funil Fatal (*The Fatal Funnel*)
* **Conceito:** O marco de portas, vãos estreitos e acessos a escadas são estrangulamentos onde todo o fogo inimigo converge.
* **Regra de Ouro do Cortex:** **Nenhum bot pode permanecer parado no funil fatal (`InThreshold == true`)**. Ele deve transitar o marco em velocidade máxima (*Dynamic Entry*) ou realizar a limpeza completa do lado de fora sem cruzá-lo (*Limited Penetration*).

### 1.2 Avaliação de Soleira (*Threshold Evaluation*) & Limpeza Limitada
* Em vez de invadir às cegas, o operador posiciona-se a uma distância segura do marco (1.5m a 2.5m de *Standoff*) e executa o fatiamento angular (*Slicing the pie*) de fora para dentro.
* Se mais de 70% da geometria da sala puder ser visualmente limpa do lado de fora, a invasão física é adiada até que todos os ângulos visíveis sejam confirmados.

---

## 2. Técnicas de Brecha e Entrada em Cômodos

Quando a invasão física é autorizada pelo `Squad Coordinator`, os bots executam uma das duas manobras clássicas de duplas:

### 2.1 Entrada em Gancho (*Buttonhook Entry*)
O operador cruza o batente da porta e realiza uma curva fechada imediata de 90° para o mesmo lado da parede em que começou, tomando controle do canto cego imediato (*Hard Corner*).
* **Bot 1 (Ponta):** Passa a soleira e gira bruscamente para o canto direito/esquerdo colado à parede.
* **Bot 2 (Apoio):** Entra 0.3s depois e corta em linha reta para o canto oposto, cruzando as linhas de tiro.

### 2.2 Entrada Cruzada (*Crisscross Entry*)
Os operadores cruzam trajetórias no momento da travessia:
* **Bot 1:** Posicionado à esquerda do marco, avança cruzando diagonalmente para o canto fundo direito da sala.
* **Bot 2:** Posicionado à direita do marco, avança cruzando diagonalmente para o canto fundo esquerdo.
* **Vantagem:** Domina os dois cantos cegos (*Deep Corners*) no menor tempo possível.

### 2.3 Postura Escalonada Vertical (*High-Low Clearance*)
Para duplicar a cadência de fogo em portas e esquinas sem risco de fogo amigo:
* **Operador Baixo (*Low*):** O Bot 1 assume postura agachada (`PoseLevel = 0.3f`), avançando com mira baixa focada em ameaças no chão, sob mesas ou deitadas.
* **Operador Alto (*High*):** O Bot 2 avança logo atrás em pé (`PoseLevel = 1.0f`), mirando sobre a cabeça do colega para cobrir o fundo da sala, sacadas ou cantos altos.

### 2.4 Pontos de Dominação (*Points of Domination*)
Ao cruzar a porta, os bots **não ficam no centro da sala**. Eles se deslocam imediatamente para os cantos táticos (*Corners of Domination*), encostando as costas em paredes limpas e estabelecendo linhas de tiro cruzadas (*Interlocking Fields of Fire*), encurralando qualquer inimigo presente no centro.

---

## 3. Movimentação em Corredores e Cruzamentos

### 3.1 Avanço Alternado (*Bounding Overwatch / Leapfrog*)
Em corredores longos (ex: Dormitórios da Customs, Resort de Shoreline, Labs):

```
Fase 1:   [Bot A (Fixado/Mira no Fundo)] ──────────> [Bot B (Avança 10m até Cover 1)]
Fase 2:   [Bot B (Trava mira no Fundo)]  ──────────> [Bot A (Ultrapassa B até Cover 2)]
```

* **Elemento de Cobertura (*Overwatch*):** Fica abaixado junto a um batente de porta, mantendo a mira travada na profundidade do corredor.
* **Elemento de Movimento (*Bounder*):** Corre de 8 a 15 metros até o próximo ponto de cobertura. Assim que atinge o ponto, sinaliza via rádio (*"Posição firme!"*), vira e assume a cobertura do corredor.
* O processo se repete em saltos sucessivos, garantindo que o corredor **nunca** fique desprotegido.

### 3.2 Cobertura Cruzada em Corredor (*Cross-Cover*)
Em corredores com portas em ambos os lados:
* O bot que caminha colado na **parede esquerda** mantém sua arma apontada para os batentes e quinas da **parede direita**.
* O bot que caminha colado na **parede direita** cobre as portas da **parede esquerda**.
* **Motivo geométrico:** O ângulo de visão cruzado permite enxergar muito mais fundo dentro de uma sala aberta do que tentar olhar para a porta colada ao seu próprio lado.

### 3.3 Cruzamento em L (*L-Intersection*)
Ao abordar uma curva fechada de 90°:
* O bot recua 2 metros da quina (*Standoff*) e executa o fatiamento circular (*The Carve*): passos laterais curtos em arco em torno do vértice da parede.
* Cada micro-passo revela 10° a 15° do novo corredor, garantindo que ele aviste o inimigo antes que seu corpo inteiro seja exposto.

### 3.4 Cruzamento em T e a Manobra "Rolling T"
Cruzamentos em T são perigosíssimos porque expõem o esquadrão a duas direções simultâneas (esquerda e direita):
* **Divisão de Ponta (*Pointman Split*):**
  * Bot 1 e Bot 2 chegam na quina do T lado a lado.
  * No sinal de avanço, o Bot 1 corta para a esquerda e o Bot 2 corta para a direita simultaneamente, cada um tomando posse de uma ala do corredor.
* **Manobra Rolling T:** Enquanto os bots 1 e 2 suprimem ou travam as duas direções laterais, os bots 3 e 4 fluem pelo centro mantendo o ímpeto da progressão sem parar no cruzamento.

---

## 4. Retração de Arma em Espaços Apertados (*Compressed Ready*)

No Escape From Tarkov, armas longas sofrem colisão física com paredes, fazendo o personagem levantar o cano (*weapon collision*) e ficar impossibilitado de atirar.

* **Comportamento no Cortex:**
  * Quando a distância para um obstáculo frontal for menor que o comprimento da arma (`DistanceToWall < WeaponLength + 0.3m`), o bot ativa a postura **Compressed Ready**:
    * Retrai a arma colada à axila/peito com o cano apontado para frente ligeiramente inclinado;
    * Permite contornar portas e cruzar batentes sem prender o cano da arma na parede;
    * Reduz o tempo necessário para levantar e disparar ao dobrar uma esquina.

---

## 5. Emprego Tático de Granadas Utilitárias (Fumaça, Flashbang e Concussão)

O TRL-Cortex rompe com a limitação do EFT vanilla e de mods legados, onde todas as granadas são arremessadas na cabeça do inimigo como se fossem fragmentação. Granadas utilitárias possuem **lógicas vetoriais e propósitos táticos distintos**:

```
┌──────────────────┬───────────────────────────────────────┬───────────────────────────────┐
│ TIPO DE GRANADA  │ ALVO DE ARREMESSO (VETOR)             │ EFEITO TÁTICO                 │
├──────────────────┼───────────────────────────────────────┼───────────────────────────────┤
│ Fragmentação     │ Pé do inimigo / atrás da cobertura.   │ Letalidade / Desalojar abrigo │
│ Flashbang (Stun) │ Interior de cômodo fechado (Breach).  │ Cegueira total + Concussão    │
│ Concussão (Blast)│ Parede interna / teto do cômodo.      │ Tontura, surdez e zumbido     │
│ Fumaça (Smoke)   │ NUNCA no inimigo! Ponto médio / rota. │ Quebra de linha de visada     │
└──────────────────┴───────────────────────────────────────┴───────────────────────────────┘
```

---

### 5.1 Protocolo de Fumaça (Smoke Grenades: M18, RDG-2B)

A fumaça é tratada como **ferramenta puramente defensiva e de mascaramento de rota**:

1. **Cortina de Travessia (*Crossing Screen*):**
   * Ao precisar atravessar ruas abertas ou corredores longos sob vigilância de atiradores, o bot calcula o arremesso no **ponto médio (45% do vetor)** entre sua posição e a ameaça:
     $$\vec{PontoSmoke} = \vec{BotPos} + (\vec{EnemyPos} - \vec{BotPos}) \times 0.45$$
   * A cortina sobe no meio do caminho, bloqueando a linha de visão do sniper e permitindo a travessia segura do squad.
2. **Cortina de Auto-Preservação e Cura (*Emergency Self-Care Screen*):**
   * Se o bot sofrer ferimento crítico (sangramento pesado, perna quebrada) e estiver sob fogo supressivo, lança a fumaça **3 a 5 metros à frente de seu abrigo**. A nuvem impede que o inimigo faça *pre-fire*, permitindo aplicar torniquete e cirurgia em segurança.
3. **Desengajamento Militar e Fuga (*Break Contact*):**
   * Em desvantagem numérica ou colapso de moral, lança a fumaça na soleira da porta/corredor e inicia a retirada coordenada (*Bounding Overwatch* de recuo).
4. **Oclusão Volumétrica da Visão da IA (Fim do "Bot enxerga na fumaça"):**
   * O Cortex registra uma esfera de oclusão (`SmokeVolume`, raio 4.5m, duração de 40 a 60s). Qualquer raycast de visão de bot que atravesse essa esfera tem percepção reduzida a **ZERO**.
   * **Exceção de Mira Térmica:** PMCs de elite ou Bosses com miras térmicas (FLIR RS32, Reap-IR, óculos T-7) ignoram a oclusão e atiram através da fumaça como operadores reais.

---

### 5.2 Protocolo de Granadas Flashbang (Luz e Som: Zarya, Model 7290)

1. **Procedimento de Invasão (*Breach & Bang*):**
   * O Bot 1 arromba/abre a porta da sala suspeita e recolhe-se imediatamente atrás da alvenaria;
   * O Bot 2 arremessa a flashbang em ângulo de ricochete na parede interna (*Bank Shot*);
   * O esquadrão aguarda o estrondo (1.5s a 2.0s) abrigado fora da linha de visada;
   * **0.2s após o flash**, os operadores invadem em *Crisscross* dominando os cantos cegos.
2. **Comportamento Humano sob Efeito de Flash (Fim do "Bot cego com mira laser"):**
   * Se o bot sofrer cegueira total (*Stun*), ele entra obrigatoriamente no nó `FlashedNode`:
     * Dispersão de tiro ampliada em 30°;
     * Atira às cegas em pânico (*blind spray*) ou recua tateando de costas para a parede mais próxima;
     * Jamais rastreia o jogador com mira cravada enquanto estiver cego.

---

### 5.3 Análise e Emprego de Granadas de Concussão no EFT Vanilla

No Escape From Tarkov vanilla, a concussão é um efeito fisiológico independente da cegueira:

* **Granadas de Concussão Específicas no Jogo:**
  * **Granadas Ofensivas de Impacto (RGN / RGO):** Possuem casca leve de alumínio e detonam instantaneamente por impacto contra paredes/chão. Em ambientes fechados, o choque de pressão (*blast wave*) gera concussão imediata em toda a sala.
  * **Efeito Parcial da Zarya / Model 7290:** Quando detonam fora do campo visual direto da vítima (ex: o jogador ou bot virou de costas para a granada, ou estava atrás de uma divisória leve), **não ocorre cegueira (sem flash branco)**, mas a vítima sofre o efeito total de **Concussão pura (`Contusion`)**.
* **Efeitos Mecânicos da Concussão na IA do TRL-Cortex:**
  1. **Surdez Temporária por Zumbido (*Tinnitus*):** A audição do bot fica abafada com apito contínuo por 8 a 15 segundos. Ele **perde a capacidade de ouvir passos, recargas de arma ou pinos de granada**.
  2. **Reflexo Lento e Visão Borrada:** A rotação de mira fica amortecida e o tempo para disparar (*Reaction Time*) aumenta em **200%**.
  3. **Janela Tática para o Jogador:** O jogador pode utilizar granadas atiradas de costas ou de impacto para ensurdecer os defensores de uma sala e invadir pelos flancos sem ser detectado pelo som.

---

## 6. Matriz de Comportamento CQB: PMC vs Scav

| Tática CQB | PMCs e Bosses Táticos | Scavs Civis / Amadores |
|---|---|---|
| **Abordagem de Porta** | *Threshold Evaluation* a distância; uso de *Buttonhook* ou *Crisscross*. | Correm de frente para o marco da porta; ficam presos no funil fatal. |
| **Limpeza de Canto** | Fatiamento metódico (*Slicing the pie*); verifica os cantos profundos primeiro. | Ignoram cantos cegos; olham apenas para o centro da sala. |
| **Passagem em Corredor** | Avanço alternado (*Bounding Overwatch*) com cobertura cruzada. | Andam em fila indiana ou correm desordenados sem cobertura mútua. |
| **Cruzamentos (L e T)** | Parada e fatiamento angular; divisão simultânea (*Rolling T*). | Viram a esquina correndo às cegas de peito aberto. |
| **Uso de Granadas** | Flashbang tática com quique na parede antes da invasão. | Granada de fragmentação jogada no susto, frequentemente batendo no marco e voltando. |
| **Postura de Arma** | *Compressed Ready* em corredores apertados para não prender o cano. | Cano longo colide na parede e a arma sobe descontrolada. |
