---
title: TRL-Cortex — Escalonamento de Grupo (1 a 5+) e Táticas em Campos Abertos
date: 2026-10-26
status: 🟢 Vivo
authors: Guilherme / AI Assistant
---

# TRL-Cortex — Escalonamento de Grupo (1 a 5+) e Táticas em Campos Abertos

Este documento detalha como o **TRL-Cortex** adapta a estratégia tática da IA em duas frentes fundamentais:
1. **Escalonamento por Tamanho de Grupo (1 a 5+ integrantes):** Como a doutrina de combate e CQB se reconfigura dinamicamente com base na quantidade de membros vivos no esquadrão.
2. **Doutrina para Campos Abertos e Terrenos Complexos:** Mecânicas de combate para ruas urbanas abertas, florestas/matas densas, ruínas com destruição vertical e emprego coordenado de armas montadas (*Stationary Weapons*).

---

## 1. Escalonamento Tático por Tamanho do Grupo (1 a 5+ Bots)

O `Squad Coordinator` avalia a contagem de membros ativos a cada ciclo de média frequência (5 a 10 Hz) e reatribui papéis e táticas de acordo com a tabela:

```
[ 1 Membro ]  ──> Lobo Solitário (Furtividade / Limited Penetration 100%)
[ 2 Membros ] ──> Dupla Tática / Buddy Team (Ponta + Suporte / High-Low)
[ 3 Membros ] ──> Trio / Cunha (Ponta + Suporte + Segurança de Retaguarda)
[ 4 Membros ] ──> Esquadrão Padrão (Ponta + Breacher + Flanco + Retaguarda)
[ 5 Membros ] ──> Esquadrão Reforçado (4 Operadores + Âncora / Atirador Pesado)
[ 6+ Membros] ──> Divisão em Células (Célula de Assalto + Célula de Perímetro)
```

---

### 1.1 Operador Solo (1 Bot — *Lone Wolf / Sniper / Sobrevivente*)
Quando o bot está sozinho (ou todos os seus companheiros morreram):
* **CQB:** Proibido de fazer invasões dinâmicas cegas. Aplica **100% *Limited Penetration*** (fatia a sala inteira de fora para dentro). Se precisar entrar, joga granada/flashbang antes de cruzar o batente, faz *pre-aim* no canto cego principal e recua para o corredor ao menor sinal de resistência.
* **Campo Aberto:** Movimentação furtiva (*Stealth Stalking*), pausando a cada 15m em coberturas sólidas. Evita tiroteios prolongados; dispara rajadas curtas e rotaciona de posição (*Shoot and Scoot*).

---

### 1.2 Dupla Tática (2 Bots — *Buddy Team / Fireteam Alpha*)
A unidade elementar do combate tático:
* **CQB:** Executa **`Buttonhook`** ou **`Crisscross`** simples. Um limpa o canto duro, o outro limpa o canto oposto. Em batentes estreitos, utilizam a postura vertical **`High-Low`** (um agachado, um em pé).
* **Campo Aberto:** **`Bounding Overwatch` Básico (Salto Sucessivo)**. O Bot 1 trava a mira na direção de perigo (*Overwatch*), o Bot 2 corre 10 a 15 metros até a próxima pedra/veículo. Assim que o Bot 2 firma posição, ele assume a cobertura e o Bot 1 avança.

---

### 1.3 Trio Tático (3 Bots — *Wedge Team*)
A introdução do elemento crucial de **Segurança de Retaguarda (*Rear Security*)**:
* **Papéis:**
  1. **Ponta (*Pointman*):** Limpeza primária de ângulos frontais.
  2. **Suporte (*Wingman*):** Arremesso de utilitários e cobertura de segundo ângulo.
  3. **Retaguarda (*Tail-End Charlie*):** Anda virado para trás ou cobre ativamente o corredor de onde o grupo veio.
* **CQB:** Bot 1 e Bot 2 entram na sala em *Crisscross*; **o Bot 3 permanece no corredor do lado de fora**, travado na quina de acesso para impedir que um terceiro embosque o esquadrão enquanto limpam a sala.
* **Campo Aberto:** Formação em **Cunha (*Wedge*)**, permitindo cobertura em 360° (Ponta frente, Ala esquerda, Ala direita/retaguarda).

---

### 1.4 Esquadrão Completo (4 Bots — *Standard Fireteam / 4-Man Stack*)
O padrão ouro militar para limpeza total de ambientes:
* **Papéis:**
  1. **Ponta:** Fatiamento e dominância do canto duro.
  2. **Breacher / Granadeiro:** Arrombamento de porta ou arremesso de flashbang.
  3. **Assalto / Flanco:** Corte rápido para o canto fundo oposto.
  4. **Retaguarda:** Segurança absoluta do perímetro externo.
* **CQB:** **Dominação Quádrupla de Cômodo (*Points of Domination*)**. Os 3 primeiros entram e ocupam os vértices da sala montando fogo cruzado; o 4º bot mantém guarda no corredor da porta de entrada.
* **Corredores:** Manobra **`Rolling T`** perfeita em cruzamentos (2 travam as alas laterais, 2 fluem pelo centro).

---

### 1.5 Esquadrão Reforçado (5 Bots — *Pentad Team*)
Ideal para esquadrões pesados de PMCs ou escoltas de Boss menores:
* **Papéis:** Os 4 papéis do esquadrão padrão + **1 Atirador Pesado / Âncora (*DMR/LMG/Sniper*)**.
* **CQB:** O 5º bot **nunca entra em salas pequenas**. Ele atua como **Âncora de Suporte**: fixa-se no final do corredor longo ou no pátio externo, suprimindo qualquer inimigo que tente fugir pelas janelas ou portas dos fundos.
* **Campo Aberto:** Formação em **V invertido ou Linha Escalonada**. O atirador pesado permanece 15m atrás em terreno elevado dando sobrelevação de tiro para o avanço dos outros 4.

---

### 1.6 Grupos Grandes (+5 Bots — Pelotão / Bosses como Glukhar e Reshala)
**Regra Crítica Anti-Gargalo:** Tentar colocar 6 ou 7 bots dentro de um mesmo prédio ou sala pequena gera colisões de NavMesh, bugs físicos e carnificina por granadas. 

Para grupos de 6 ou mais membros, o Cortex realiza uma **Divisão Automática em Duas Células Táticas**:

```
[ Pelotão de 6 a 8 Bots ]
           │
           ├──> Célula de Assalto (3 a 4 Bots): Invade o prédio e limpa cômodos.
           │
           └──> Célula de Cerco/Perímetro (2 a 4 Bots): Cerca as saídas externas,
                janelas térreas e rotas de fuga para impedir a evasão do jogador.
```

Se a célula de assalto sofrer baixas severas, a célula de cerco é convocada pelo rádio para recompor o avanço.

---

## 2. Doutrina para Cenários de Campo Aberto e Ambientes Complexos

O combate em Tarkov não acontece apenas em salas fechadas. O TRL-Cortex estabelece rotinas específicas para 4 tipos de terreno exterior:

---

### 2.1 Ruas Urbanas e Vias Abertas (Ex: *Streets of Tarkov*, Avenida de *Customs*)
Ruas são funis fatais lineares gigantescos sem cobertura vertical.

* **Aderência às Paredes (*Wall Hugging*):** Bots nunca correm pelo centro do asfalto. Deslocam-se colados às fachadas dos edifícios para reduzir o ângulo de exposição a 180°.
* **Saltos de Cobertura (*Vehicle-to-Cover Bounds*):**
  * O avanço entre cruzamentos usa carcaças de carros, muretas e bancas de jornal como nós de salto.
  * Bots evitam ficar colados ao compartimento de motor de carros inflamáveis se houver fogo pesado.
* **Travessia Rápida com Fumaça (*Smoke Concealment*):** Se o grupo precisar cruzar uma avenida aberta sob fogo de sniper, o suporte arremessa uma granada de fumaça na pista antes de autorizar a travessia em sprint escalonado.

---

### 2.2 Florestas e Matas Abertas (Ex: *Woods*, Matas de *Shoreline*, *Customs*)
Em florestas, não existem paredes sólidas; a proteção depende de camuflagem (*concealment*) e micro-relevo (*defilade*).

* **Espaçamento Aberto (*Loose Dispersion*):**
  * O esquadrão mantém **10 a 15 metros de distância entre cada integrante**. Isso impede que uma única granada atinja múltiplos bots e dificulta que o jogador localize todo o grupo de uma vez.
* **Aproveitamento de Micro-Relevo:**
  * Bots priorizam se abrigar em depressões do terreno, valas de terra, atrás de pedras maciças ou troncos caídos grossos.
  * Em repouso ou trocação de tiros a média distância, adotam postura deitada (`PoseLevel = 0.0f` / *Prone*) entre arbustos densos para quebrar a silhueta.
* **Disciplina de Tiro:**
  * Em distâncias superiores a 50 metros na floresta, fuzis automáticos são travados em **modo semiautomático** para garantir precisão e conservação de munição.

---

### 2.3 Construções Destruídas e Ruínas Verticais (Ex: *Reserve*, Fábricas Abandonadas)
Terrenos com lajes quebradas, buracos no teto e passarelas suspensas criam perigo tridimensional.

* **Varredura Vertical Escalonada (*Sector Stacking*):**
  * Em áreas destruídas, os bots dividem os eixos verticais:
    * Bot 1 cobre o nível dos olhos / piso térreo.
    * Bot 2 e Bot 3 mantêm armas erguidas em 45° a 60° (*High Scan*), vigiando buracos de laje, passarelas e janelas do andar superior.
* **Atenção a Escombros:** Bots evitam terrenos com barulho excessivo (vidro quebrado, chapas de ferro soltas) se estiverem em modo de busca furtiva (*Ghost*).

---

### 2.4 Emprego Coordenado de Armas Montadas (*Stationary Weapons / HMGs e AGMs*)
O EFT possui metralhadoras pesadas montadas (NSV Utes 12.7mm, DShK) e lança-granadas automáticos (AGS-30 30mm) com suporte nativo em `BotStationaryWeaponData.cs`. No jogo base, bots apenas usam essas armas aleatoriamente.

No TRL-Cortex, a arma montada vira um **Ativo Tático de Esquadrão**:

```
[ Inimigo Detectado no Setor ] 
              │
              ├──> Squad Coordinator avalia arco de tiro da metralhadora montada
              │
              ▼
   [ Setor no Arco da Arma? ]
              │
         SIM  ├──> Designa 1 Bot para a ARMA FIXA (Fogo de Supressão Massivo)
              │
              └──> Designa os outros 2 Bots para FLANQUEAR o alvo suprimido!
```

* **Protocolo de Designação:**
  1. Se uma arma montada funcional estiver a menos de 20m de um bot de suporte e o setor do jogador estiver dentro do ângulo de mira da torre:
  2. O bot assume a arma fixa e dispara rajadas pesadas de supressão no abrigo do jogador.
  3. Enquanto o jogador é forçado a abaixar a cabeça sob fogo de calibre 12.7mm, os outros integrantes do esquadrão aproveitam a janela para avançar pelo flanco cego.
* **Protocolo de Abandono de Emergência:**
  * Se o operador da arma montada sofrer dano direto de sniper ou receber uma granada próxima, ele larga a arma fixa imediatamente (`CanLeave = true`), se joga no chão e recua para cobertura móvel.
