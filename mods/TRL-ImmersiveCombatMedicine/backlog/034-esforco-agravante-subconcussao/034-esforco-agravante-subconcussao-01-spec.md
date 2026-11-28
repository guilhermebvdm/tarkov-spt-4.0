# 034 — Esforço, agravante e sub-concussão

**Mod:** TRL-ImmersiveCombatMedicine
**Status:** Backlog
**Criado:** 2026-11-11

## Visão geral

Uma concussão real piora com esforço e melhora com repouso. Este item faz o jogo copiar isso de forma moderada: uma **barra de esforço** mede o quanto o jogador se agita (girar a câmera sem parar, correr, pular) e alimenta duas fases. **Durante** a concussão o esforço **agrava** o efeito e, se o jogador insistir, pode levar ao **desmaio**. **Depois** que a concussão principal acaba, fica uma **sub-concussão** de 5 minutos, com pulsos leves e esporádicos de visão dupla; se o jogador se esforçar, os pulsos ficam mais frequentes até a **recaída** (uma nova concussão, sem zunido). Tudo se apoia no medidor de choque do item 033 e é **provisório** até o teste do usuário. Os **remédios** protegem da sub-concussão enquanto fazem efeito (a contagem de 5 minutos não para) e as concussões são **cumulativas**: a segunda tem efeitos maiores e a terceira ainda mais.

## Comportamento atual

- A concussão (029/030, e a partir do 033 pelo medidor de choque) tem duração e intensidade fixas por fonte; **nada** nela reage ao que o jogador faz.
- Quando a concussão termina, o jogador volta a 100% imediatamente. Não existe fase de recuperação.
- O ICM já conhece o desmaio (007/008) e o giro de câmera, mas não mede esforço.

## Comportamento desejado

### Barra de esforço (0 a 1) — só jogador local
- Só existe **enquanto há concussão ou sub-concussão**; fora disso fica em zero e **não acumula**.
- **Sobe** quando o jogador gira a câmera acima de uma **tolerância** (velocidade de giro média acima do limite; padrão 200 graus por segundo, para giros normais de combate não contarem), quando corre (sprint) e quando pula. **Desce** com repouso: parado, agachado ou deitado e sem giros fortes (padrão: leva 20 s de repouso para esvaziar a barra cheia).
- **Ritmo (valores propostos, a calibrar em jogo):** a velocidade de giro é a **média de 0,5 s** do giro total (horizontal e vertical juntos). Girando de forma contínua a **2× a tolerância** (400 graus/s por padrão) a barra enche em ~**10 s**; só **correndo** enche em ~**25 s**; cada **pulo** soma **0,05**; as entradas somam entre si (a barra nunca passa de 1) e o giro conta em proporção ao quanto passa da tolerância (giro apenas um pouco acima enche mais devagar). Durante a proteção por remédio a barra **não sobe**, mas **continua descendo** normalmente se já tinha valor.
- O jogo só **mede** o giro; o **giro da câmera nunca é alterado** (o mouse fica como está).

### Agravante (durante a concussão)
- Com a barra acima de zero, o esforço **soma** um acréscimo ao nível de choque (padrão: até +0,3, nunca acima do teto 1). Imagem, som e movimento acompanham o mesmo medidor (030/031/032), e o acréscimo some com suavidade quando o esforço cai. O acréscimo faz parte do nível total e segue as mesmas atenuações de remédio do 033 (imagem e som sim; movimento não).
- **Aviso:** a partir de 70% da barra a visão estreita um pouco mais e o som abafa mais, para o jogador perceber que precisa parar de girar.
- **Desmaio por agravante (ligado por padrão, decidido pelo usuário):** só desmaia se, **ao mesmo tempo**, o choque estiver em 0,6 ou mais **e** a barra estiver cheia por pelo menos 4 s contínuos. Usa o desmaio já existente do ICM (duração e regras do 007/008; o desmaio prevalece sobre qualquer outro efeito, como no 033). Depois de acordar ou de qualquer desmaio, **60 s de proteção**: sem novo desmaio por esforço nesse período.

- **Concussão segurada pela barra cheia (decisão do usuário, 2026-11-12):** enquanto a barra de esforço estiver **cheia**, a contagem de duração da concussão principal (os 15 s do despertar, os 10 s de um golpe etc.) fica **reiniciada** a cada instante: o jogador agitado continua concussionado, com imagem, som e zunido. Só quando a barra **deixa de estar cheia** (o jogador para de girar e fica comportado) a contagem começa a cair, a partir do valor cheio, e a concussão termina normalmente (com a dissipação dos últimos segundos). O ícone da concussão continua enquanto a contagem está segurada. Lembrete: com a barra cheia por tempo suficiente o desmaio por esforço continua valendo. Opção no F12: `Hold Concussion While Bar Full` (ligada).

### Sub-concussão (depois da concussão principal)
- Começa quando o medidor de choque **chega a zero** depois de uma concussão relevante (pico de pelo menos 0,3 no episódio) e dura **5 minutos** (300 s). Cada nova concussão principal (granada, tiro na cabeça, queda…) **reinicia** a contagem dos 5 minutos ao acabar. A sub-concussão **só começa por fim natural do choque** (o tempo acabou, ou o jogo removeu a concussão por remédio, caso em que a proteção por remédio já vale); **não** começa quando o desmaio ou a morte limpam o choque (se ela já estava em curso, segue contando). A concussão do despertar (027) entra como fonte normal e a contagem começa ao fim dela. A duração da contagem usa o **número da última concussão contada**: 300 s na 1ª, 450 s na 2ª e 600 s na 3ª ou mais (tabela do acúmulo).
- A intensidade base **decai gradualmente** ao longo dos 5 minutos (nada termina de uma vez). (os pulsos do fim saem mais fracos que os do começo).
- **Pulsos esporádicos de visão dupla leve:** cada pulso dura de **1 a 5 s** (sorteado), com entrada e saída suaves, intensidade fraca (padrão: no máximo 25% da visão dupla do 030) e **só imagem**: sem zunido, sem som alterado, sem cambaleio, sem corte de sprint e **sem ícone** de concussão.
- **Frequência:** em repouso o intervalo médio entre pulsos começa em ~40 s e vai espaçando até ~120 s no fim dos 5 minutos; com a barra de esforço cheia o intervalo cai para ~10 s. Os intervalos têm sorteio (nunca um ritmo fixo). Com a contagem mais longa (2ª/3ª concussão) o espaçamento segue a mesma curva, esticada ao tempo total.

### Recaída (esforço durante a sub-concussão)
- Se a barra de esforço ficar **cheia por 5 s contínuos** durante a sub-concussão, acontece uma **nova concussão**: valores-base: choque 0,5 por ~8 s (com o acúmulo ligado a recaída conta como a concussão seguinte e recebe os multiplicadores; ex.: 0,7 por ~16 s se for a 2ª), **sem zunido**, com a **distorção do som** (e abafamento) da concussão normal, com o cambaleio normal do 032 e com o **ícone de concussão** do jogo.
- O nível de "ouvido ferido" publicado para o SFT (019) acompanha o abafamento e a distorção da recaída.
- Depois da recaída a barra cai pela metade, a sub-concussão **recomeça** com a duração do número da concussão (450 s se a recaída for a 2ª; 5 minutos com o acúmulo desligado) e há **intervalo mínimo de 30 s** antes de outra recaída, para não virar ciclo.
- Durante a recaída valem o agravante e o desmaio por agravante como em qualquer concussão (com a proteção de 60 s).

### Remédios e a sub-concussão (decidido pelo usuário em 2026-11-11)
- Os remédios que agem na concussão **protegem** o jogador da sub-concussão **enquanto o efeito do remédio durar** (a duração do efeito do próprio item): nesse período **não há pulsos nem recaída** e a barra de esforço **não sobe**. **Quem protege (decisão do usuário, 2026-11-11):** ibuprofeno (~4,7 min), morfina (5 min) e os estimulantes (Propital 4 min, Trimadol 3 min, adrenalina 1 min, PNB 40 s) pela duração do próprio efeito, e o **eTG-change por 2 min** (o jogo não lhe dá duração); o **bálsamo Estrela Dourada e o kit Grizzly não protegem** (o bálsamo continua atenuando a concussão principal como analgésico, regra do 033). A spec técnica do 033 traz a tabela por item.
- A **contagem dos 5 minutos não para**: corre sem interrupção, com ou sem remédio. Quando o efeito do remédio acaba e **ainda resta tempo**, a sub-concussão **volta** (pulsos e risco de recaída), com a intensidade que já corresponde ao tempo decorrido. Se os 5 minutos terminarem durante a proteção, o jogador está **recuperado** e nada volta.
- **Recuperado** significa que a contagem terminou sem recaída (com ou sem remédio): a sub-concussão acaba, a barra é zerada e o **contador de concussões acumuladas volta a zero**.
- Com vários remédios vale o que durar mais; usar outro não soma proteção nem reinicia a contagem.

### Acúmulo de concussões (decidido em parte pelo usuário em 2026-11-11; valores a avaliar em jogo)
- O jogo conta quantas concussões o jogador sofreu **desde a última recuperação**. Uma fonte principal com **intensidade-base de pelo menos 0,3** conta como nova concussão se já se passaram **mais de 15 s desde o início da última concussão contada** (explosões ou golpes dentro dessa janela contam como **uma**, e o medidor do 033 já os combina). A **tecla de teste** do 029/030 **conta como concussão normal** (para poder testar o acúmulo; o log marca "teste"). A concussão do **despertar** (027) **não** conta; a **recaída conta** (ligado por padrão).
- Cada concussão nova usa o multiplicador do **seu número**, aplicado **só a ela** (nada retroativo). Valores propostos (o usuário pediu "efeitos dobrados" na 2ª, a avaliar):

| Concussão nº | Duração | Intensidade (teto 1) | Duração da sub-concussão | Esforço (a barra sobe mais rápido) |
|---|---|---|---|---|
| 1ª | ×1 | ×1 | 5 min | ×1 |
| 2ª | ×2 | ×1,4 | 7,5 min | ×1,25 |
| 3ª ou mais | ×2 | ×1,7 | 10 min | ×1,5 |

- **Terceira concussão (decisão delegada pelo usuário ao assistente em 2026-11-11, equilibrando realismo e jogabilidade):** pancadas repetidas na cabeça derrubam na vida real, então, além da tabela, a 3ª concussão (já com os multiplicadores) com intensidade de pelo menos 0,5 tem **35% de chance de "apagão"**: o jogador **desmaia** pelo desmaio já existente do ICM (007/008) e vale a proteção de 60 s após desmaio. A chance é moderada (e só vale para concussões fortes, não para uma granada distante) para que seja um risco real e não uma punição certa. A concussão de despertar não conta no acúmulo, então não há ciclo. O contador **não passa de 3**. Tudo ajustável ou desligável no F12. O sorteio é **único por concussão**, feito **no momento em que a 3ª começa**; o apagão **não** ocorre se o jogador já estiver desmaiado/caído ou dentro da proteção de 60 s. Se ocorrer, o desmaio limpa o choque na hora (regra do 033) e a concussão do despertar entra como fonte normal sem contar no acúmulo.

### Desmaio, morte e ferramentas
- **Desmaio, queda real (FIKA) ou morte:** o desmaio zera a barra e encerra pulsos em curso; a sub-concussão **continua contando** o tempo. A morte e o fim da raid encerram tudo sem resíduo.
- **Bots:** não têm barra de esforço nem sub-concussão (só os gatilhos do 033).
- **Teclas de teste (avançadas, sem tecla por padrão):** uma **enche a barra de esforço**; outra **inicia a sub-concussão agora**, para testar sem esperar a concussão acabar.
- **Registro (log):** a cada segundo, barra, entradas (giro, sprint, pulo), acréscimo ao choque, estado (concussão, sub-concussão, recaída, proteção) e o próximo pulso previsto; cada pulso, aviso, desmaio por agravante e recaída é registrado uma vez.
- **Tudo no F12**, em seção própria, com opção de desligar cada fase e um interruptor geral.

### Parâmetros no F12 (seção `18. Concussão (Esforço)`)

Valores **provisórios para teste**, a calibrar em jogo; só viram definitivos após validação do usuário.

| Opção | Padrão | Faixa | Estado neutro |
|---|---|---|---|
| Esforço habilitado | ligado | liga/desliga | desligado = nada deste item age (concussão como no 033) |
| Sensibilidade ao esforço | 1,0 | 0 a 2 | 0 = a barra nunca sobe |
| Tolerância de giro (graus/s) | 200 | 60 a 720 | maior = giros fortes ainda não contam |
| Sprint conta como esforço | ligado | liga/desliga | desligado = só giro e pulo |
| Pulo conta como esforço | ligado | liga/desliga | desligado = só giro e sprint |
| Tempo para encher girando a 2× a tolerância (s) | 10 | 3 a 60 | — |
| Tempo para encher só correndo (s) | 25 | 5 a 120 | — |
| Esforço por pulo | 0,05 | 0 a 0,3 | 0 = pulo não conta |
| Repouso para esvaziar a barra (s) | 20 | 5 a 120 | — |
| Agravo máximo no choque | 0,3 | 0 a 0,5 | 0 = sem agravante |
| Aviso a partir da barra | 0,7 | 0 a 1 | 1 = sem aviso |
| Desmaio por agravante habilitado | ligado | liga/desliga | desligado = nunca desmaia por esforço |
| Choque mínimo para desmaiar por esforço | 0,6 | 0 a 1 | 1 = nunca |
| Tempo com a barra cheia para desmaiar (s) | 4 | 1 a 15 | — |
| Proteção após desmaio (s) | 60 | 10 a 300 | — |
| Sub-concussão habilitada | ligada | liga/desliga | desligada = nada de pulsos nem recaída |
| Duração da sub-concussão (s) | 300 | 30 a 900 | — |
| Duração mínima do pulso (s) | 1 | 0,5 a 5 | — |
| Duração máxima do pulso (s) | 5 | 1 a 10 (≥ mínima) | — |
| Intensidade máxima do pulso (% da visão dupla) | 25 | 0 a 60 | 0 = sem pulsos visíveis |
| Intervalo médio entre pulsos no início, em repouso (s) | 40 | 5 a 300 | — |
| Intervalo médio entre pulsos no fim, em repouso (s) | 120 | 5 a 600 | — |
| Intervalo médio com a barra cheia (s) | 10 | 3 a 60 | — |
| Recaída habilitada | ligada | liga/desliga | desligada = esforço só aumenta os pulsos |
| Tempo com a barra cheia para recaída (s) | 5 | 1 a 30 | — |
| Choque da recaída | 0,5 | 0,1 a 1 | — |
| Duração da recaída (s) | 8 | 3 a 30 | — |
| Intervalo mínimo entre recaídas (s) | 30 | 10 a 300 | — |
| Remédios protegem da sub-concussão | ligado | liga/desliga | desligado = remédio não muda a sub-concussão |
| Acúmulo de concussões habilitado | ligado | liga/desliga | desligado = toda concussão vale como a 1ª |
| Janela para contar como a mesma concussão (s) | 15 | 0 a 60 | 0 = cada fonte conta |
| Recaída conta no acúmulo | ligado | liga/desliga | desligado = a recaída não conta |
| Multiplicador de duração: 2ª / 3ª ou mais | 2,0 / 2,0 | 1 a 4 | 1 = sem aumento |
| Multiplicador de intensidade: 2ª / 3ª ou mais | 1,4 / 1,7 | 1 a 3 | 1 = sem aumento (o teto é 1) |
| Duração da sub-concussão: 2ª / 3ª ou mais (s) | 450 / 600 | 30 a 1200 | — |
| Multiplicador de esforço: 2ª / 3ª ou mais | 1,25 / 1,5 | 1 a 3 | 1 = igual |
| Apagão na 3ª concussão habilitado | ligado | liga/desliga | desligado = a 3ª nunca desmaia sozinha |
| Chance de apagão na 3ª (%) | 35 | 0 a 100 | 0 = nunca |
| Intensidade mínima da 3ª para o apagão | 0,5 | 0 a 1 | 1 = nunca |
| Tecla de teste: encher a barra de esforço (avançado) | nenhuma | qualquer tecla | sem tecla = sem teste |
| Tecla de teste: iniciar sub-concussão (avançado) | nenhuma | qualquer tecla | sem tecla = sem teste |

## Critérios de aceite

- [ ] **Barra de esforço:** com a concussão de teste ligada, girar a câmera acima da tolerância faz a barra subir (o log informa o valor por segundo e a entrada que contribuiu); girar abaixo da tolerância **não** sobe a barra; com o jogador parado e sem giros a barra esvazia em ~20 s (padrão); fora de concussão e de sub-concussão a barra fica em **zero** e nada é acumulado.
- [ ] **O giro nunca é alterado:** com a barra cheia, o mesmo movimento de mouse produz exatamente o mesmo giro de visão que sem este item (comparação em teste).
- [ ] **Agravante:** com a concussão ativa, a barra cheia aumenta o nível de choque total em até o agravo configurado (+0,3 por padrão), nunca acima de 1; imagem, som e movimento acompanham, e o acréscimo some suavemente quando o jogador para de se esforçar (o log informa o nível base, o acréscimo e o total).
- [ ] **Aviso:** ao cruzar 70% da barra o log registra o aviso e informa o **acréscimo de vinheta e de abafamento** (maior que zero a partir de 70% e crescente até a barra cheia); abaixo de 70% o acréscimo é zero e não há aviso.
- [ ] **Desmaio por agravante:** com choque ≥ 0,6 e a barra cheia por 4 s contínuos, o jogador **desmaia** com o desmaio existente do ICM (o log informa o motivo "esforço"); com choque abaixo de 0,6 ou barra cheia por menos de 4 s **nunca** desmaia por esforço; durante 60 s depois de um desmaio ou ao acordar **não** há novo desmaio por esforço; com a opção desligada nunca desmaia por esforço.
- [ ] **Sub-concussão:** ao fim de uma concussão com pico ≥ 0,3, o log informa o início da sub-concussão com duração de 300 s; durante ela surgem **pulsos de visão dupla leve** com duração entre 1 e 5 s (o log informa cada duração), sem zunido, sem som alterado, sem cambaleio, sem corte de sprint e sem ícone de concussão; a sub-concussão **não** começa quando o desmaio ou a morte limpam o choque; ao fim dos 300 s nenhum efeito permanece; uma concussão com pico < 0,3 **não** inicia sub-concussão.
- [ ] **Frequência dos pulsos:** em repouso, em 300 s ocorrem **entre 2 e 7 pulsos** (esperado ~4, intervalo medido do início de um pulso ao início do seguinte), mais frequentes no começo que no fim; com a barra cheia mantida o intervalo médio medido fica **perto de 10 s**; os intervalos **variam** (não há ritmo fixo), cada pulso entra e sai com suavidade (sem corte brusco) e o log informa a intensidade de cada pulso (os do último minuto são mais fracos que os do primeiro).
- [ ] **Recaída:** com a barra cheia por 5 s contínuos durante a sub-concussão ocorre uma nova concussão (valores-base: choque 0,5, ~8 s; com o acúmulo ligado a recaída conta como a concussão seguinte e recebe os multiplicadores: 0,7 e ~16 s se for a 2ª) **sem zunido**, **com distorção do som** e cambaleio normal, e o **ícone de concussão** do jogo aparece; depois a barra cai pela metade, a sub-concussão recomeça com a duração do número da concussão (450 s se for a 2ª; 300 s com o acúmulo desligado) e **não** há outra recaída antes de 30 s (o log informa cada etapa).
- [ ] **Remédios protegem:** com a sub-concussão em curso, usar um remédio que age na concussão (ex.: estimulante) faz os **pulsos e a recaída cessarem** enquanto o efeito dura (o log informa o início e o fim da proteção e o tempo restante da sub-concussão) e a barra de esforço **não sobe** nesse período; a **contagem dos 5 minutos não para** (o log informa o tempo restante por segundo); quando o efeito acaba e **ainda resta tempo**, os pulsos **voltam**; se os 5 minutos acabaram durante a proteção, nada volta e o log informa "recuperado"; o **bálsamo e o kit Grizzly não protegem**; o eTG-change protege por 2 min; vários remédios valem o que durar mais, sem reiniciar a contagem.
- [ ] **Recuperação:** ao terminar a contagem sem recaída (com ou sem remédio) o log informa "recuperado", a sub-concussão encerra, a barra é zerada e o **contador de concussões acumuladas volta a zero**; uma concussão nova depois disso conta como a **1ª**.
- [ ] **Acúmulo:** duas concussões de intensidade-base ≥ 0,3, com mais de 15 s entre o início de uma e o da outra (sem recuperação entre elas), fazem a **2ª** ter a duração ×2 e a intensidade ×1,4 (teto 1) em relação à 1ª de mesma origem, e a sub-concussão passa a 450 s (o log informa o número da concussão, os multiplicadores e a duração final); duas explosões com menos de 15 s de intervalo contam como **uma**; a concussão do despertar **não** conta; a recaída **conta**; a tecla de teste conta como concussão normal; fontes com intensidade-base < 0,3 não contam; o contador **não passa de 3**; os multiplicadores valem só para a concussão nova (a anterior não muda); com o acúmulo desligado toda concussão vale como a 1ª.
- [ ] **Terceira concussão:** a 3ª usa duração ×2, intensidade ×1,7 (teto 1), sub-concussão de 600 s e esforço ×1,5; com intensidade ≥ 0,5 há 35% de chance de **apagão** (desmaio existente do ICM; em 30 sorteios ocorrem entre 5 e 16 apagões; o log informa cada sorteio, feito uma única vez no início da 3ª); depois de um apagão há 60 s de proteção e a concussão do despertar não gera outro; o apagão **não** ocorre com o jogador já desmaiado/caído nem dentro da proteção de 60 s; com o apagão desligado a 3ª **nunca** desmaia sozinha.
- [ ] **Interruptores:** com "Esforço" desligado nada deste item age; com "Sub-concussão" desligada não há pulsos nem recaída; com o desmaio por agravante desligado nunca desmaia; com o agravo em 0 o choque não muda por esforço.
- [ ] **Teclas de teste:** com as teclas configuradas, uma enche a barra e a outra inicia a sub-concussão na hora; sem tecla nada acontece.
- [ ] **Ritmo da barra:** girando de forma contínua a 400 graus/s a barra enche em ~10 s (±3 s); só correndo, em ~25 s (±7 s); cada pulo soma 0,05; girar até 200 graus/s não sobe a barra (o log informa a taxa de subida por segundo e a velocidade média de giro em 0,5 s).
- [ ] **Fika/multiplayer:** a barra, o agravante, os pulsos e a recaída são **locais do jogador dono** (nenhum pacote novo é enviado); o desmaio por agravante usa o desmaio do ICM já sincronizado, então os outros jogadores veem o jogador desmaiar normalmente; funciona como host e como cliente e nunca age sobre outros jogadores nem sobre bots.
- [ ] **Estado entre raids:** ao sair da raid (extração, morte, MIA/abandono, troca de mapa) a barra, a sub-concussão, os pulsos, a recaída, a proteção de desmaio, a **proteção por remédio** e o **contador de concussões acumuladas** **são zerados**; na raid seguinte nada persiste (o log do início da raid informa 0 resíduos deste item); após 3 raids seguidas nada acumula.

## Corner cases

- [ ] **Combate frenético com concussão leve:** a tolerância de giro e o choque mínimo para desmaiar (0,6) impedem desmaio por giros normais de combate; o teste registra se o padrão (200 graus/s) é confortável ou precisa subir.
- [ ] **Concussões em sequência** (várias granadas): o medidor combina as fontes (033), a barra e o agravante usam o nível total, e a sub-concussão só começa quando o **último** choque termina; nunca há duas sub-concussões ao mesmo tempo.
- [ ] **Recaída em cadeia:** como a recaída conta no acúmulo, uma 2ª ou 3ª concussão por recaída sai mais forte e mais longa; o intervalo mínimo de 30 s entre recaídas, a proteção de desmaio e o teto de 3 impedem ciclos infinitos (o teste registra se o conjunto é justo ou punitivo demais).
- [ ] **Nova concussão durante a sub-concussão** (tiro na cabeça, granada): a sub-concussão pausa os pulsos enquanto há choque e **recomeça os 5 minutos** ao fim.
- [ ] **Remédio usado no último segundo da sub-concussão, ou remédio que acaba junto com ela:** o jogador termina **recuperado** sem pulso residual; um remédio usado **antes** de a sub-concussão começar (durante a concussão principal) segue a regra do 033 e a proteção continua valendo até o efeito acabar, mesmo depois que a concussão principal terminou.
- [ ] **Desmaio durante a sub-concussão ou a recaída:** o desmaio prevalece, zera a barra e encerra o pulso; a concussão do despertar (027/033) entra como uma fonte normal e a sub-concussão continua contando.
- [ ] **Ações e telas:** com o inventário, o menu ou a lupa de item abertos o giro da câmera não conta como esforço; em escada, arma fixa, água e veículo só contam as entradas que o jogo permitir; observando outro jogador (espectador) nada deste item age.
- [ ] **Ótica e upscaler:** os pulsos de visão dupla seguem as mesmas guardas do 030 (troca de óptica, DLSS/FSR); se o visual estiver suspenso, os pulsos também ficam suspensos, sem acumular fila.
- [ ] **Conforto:** os pulsos são leves e curtos (no máximo 25% por padrão), o aviso vem antes do desmaio e cada fase pode ser desligada no F12.
- [ ] **Outros mods de câmera ou movimento** (ActionPOV, TarkovIRL, mods de lean): a medição do giro usa só o giro real do jogador e não conta balanços de câmera produzidos por outros efeitos nem pelo próprio ICM.
- [ ] **Mudar o F12 com o efeito ativo:** alterar qualquer opção deste item durante a concussão ou a sub-concussão aplica o novo valor **sem salto brusco**; desligar "Esforço" ou "Sub-concussão" encerra a parte correspondente **na hora e sem resíduo** (barra, pulsos, proteção, contador).
- [ ] **Concussão removida por remédio no estilo vanilla** (opção "Remédios realistas" do 033 desligada): o fim antecipado conta como fim natural e a sub-concussão começa já com a proteção do remédio valendo; se o remédio não protege (ex.: kit Grizzly), os pulsos começam normalmente.
- [ ] **Concussão de intensidade baixa** (< 0,3, ex.: granada distante): não conta no acúmulo e não inicia sub-concussão; os pulsos e a recaída só existem depois de concussões relevantes.
- [ ] **Giro por desvio de câmera do jogo** (queda, tropeço, desmaio, cutscene de extração): rotações que o jogo faz sozinho **não contam** como esforço; só o giro comandado pelo jogador.

## Fora de escopo

- [ ] Medidor de choque, gatilhos e remédios: item 033; áudio: 031; movimento, tropeço, balanço e atraso da arma: 032.
- [ ] Bots com esforço ou sub-concussão.
- [ ] A definir: sub-concussão com sintomas além de visão dupla (dor de cabeça, sensibilidade à luz); remédios que esvaziam a barra de esforço mais rápido.
- [ ] A definir: o jogador ver a barra de esforço na tela (hoje só há o aviso de visão e som).

## Referências

- Itens 029/030 (efeito visual), 031 (áudio), 032 (movimento, mãos, atraso da arma), 033 (medidor de choque e gatilhos), 027 (desmaio e concussão ao acordar), 007/008 (desmaio).
- Conversa de 2026-11-11: decisões do usuário sobre agravante, sub-concussão de 5 min com pulsos de 1 a 5 s e recaída sem zunido.
- Memória do projeto: plano de efeitos colaterais de combate.

## Histórico

| Data | Evento |
|---|---|
| 2026-11-11 | Item criado via `/add-backlog-item` |
| 2026-11-11 | Spec funcional criada via `/create-spec` |
| 2026-11-11 | Decisões do usuário: sub-concussão de **5 minutos** com pulsos esporádicos de **1 a 5 s**; demais valores propostos aprovados (desmaio por agravante ligado com choque ≥ 0,6, barra cheia 4 s e proteção de 60 s); tudo provisório até o teste em jogo |
| 2026-11-11 | Decisões do usuário: **remédios protegem** da sub-concussão enquanto fazem efeito (a contagem de 5 minutos não para; ao acabar o remédio com tempo restante os efeitos voltam; passou dos 5 minutos = recuperado) e as concussões são **cumulativas** (2ª com efeitos dobrados, a avaliar; 3ª proposta pelo assistente: multiplicadores maiores, sub-concussão de 10 min e apagão com 50% de chance — aguardando decisão) |
| 2026-11-11 | Decisão delegada pelo usuário ao assistente: **apagão na 3ª concussão com 35% de chance** (só com intensidade ≥ 0,5, usando o desmaio existente), multiplicadores da tabela mantidos; tudo ajustável no F12 e provisório até o teste |
| 2026-11-11 | Revisão `/review-spec` — 16 gaps + 4 corner cases corrigidos (recaída × acúmulo, duração da sub-concussão por número da concussão, quando a sub-concussão começa ou não, momento e guardas do apagão, ritmo mensurável da barra e janela de medição do giro, aviso e intensidade dos pulsos mensuráveis, faixa de pulsos recalculada, tecla de teste e contagem, remédios × agravo, duração da proteção, ícone, SFT e mudança de F12 em curso) |
| 2026-11-11 | Decisão do usuário (revisão técnica do 033): lista de proteção por remédio definida — ibuprofeno, morfina, estimulantes (duração do efeito) e eTG-change (2 min) protegem; **bálsamo e kit Grizzly não** |