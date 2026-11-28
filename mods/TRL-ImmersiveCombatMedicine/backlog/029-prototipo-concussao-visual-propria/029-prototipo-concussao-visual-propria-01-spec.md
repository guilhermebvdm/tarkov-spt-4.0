# 029 — Protótipo de concussão visual própria

**Mod:** TRL-ImmersiveCombatMedicine
**Status:** Backlog
**Criado:** 2026-11-11

## Visão geral

Protótipo de um efeito de concussão **feito pelo próprio mod**, sem usar o efeito de concussão nativo do jogo: **visão dupla** (cópias semitransparentes e dançantes da imagem, alimentadas por fotos pequenas da tela tiradas poucas vezes por segundo, com transição suave entre elas) somada a um **balanço de câmera nos três eixos** (cima/baixo, esquerda/direita e inclinação lateral) que não move a arma. O efeito é disparado por uma **tecla de teste** (padrão: ponto do teclado numérico) para poder ser avaliado sem precisar receber tiro, e todos os parâmetros ficam no F12.

O objetivo é decidir, com o efeito rodando no jogo, se ele tem boa aparência, custo baixo de desempenho e conforto aceitável. Se aprovado, ele passa a ser a base da concussão do ICM (item 027 e o futuro item de concussão nativa), eliminando a dependência do efeito original.

## Comportamento atual

- A concussão do jogo é o efeito nativo (embaçado de movimento, balanço de câmera e zunido). O ICM não tem concussão própria; quem a aplica é o jogo (tiro na cabeça, estilhaço, granada) ou, em alguns casos, outro mod.
- O efeito nativo é ignorado quando o personagem está desmaiado e só pode ser verificado indiretamente; o ICM não controla sua intensidade, duração nem aparência.
- Não existe nenhuma forma de ver ou testar uma concussão sem sofrer o dano que a causa.

## Comportamento desejado

> **Status das decisões:** todas as decisões desta spec (valores, tecla, comportamentos) foram aceitas pelo usuário em 2026-11-11 como **provisórias, para teste**. Só se tornam definitivas após o teste e a validação do protótipo em jogo.

- Com o personagem **vivo, consciente e em raid**, uma **tecla de teste** (padrão: **ponto do teclado numérico**, configurável no F12) **liga** o efeito de concussão do ICM por uma duração configurável (padrão 10 s), após a qual ele encerra sozinho. Se a tecla for apertada **enquanto o efeito está ativo**, ele **encerra** com saída suave; apertar **depois** de encerrado liga de novo. A tecla não faz nada fora de raid, nem com o personagem desmaiado, caído ou morto.
- O efeito é composto por duas camadas independentes, cada uma com liga/desliga e intensidade no F12:
  1. **Visão dupla:** o mod tira fotos reduzidas da imagem já desenhada pelo jogo, com frequência baixa (**padrão 10 por segundo**, ajustável, medida em tempo real e não em quadros), e mistura uma foto na outra com transição suave para nunca haver corte seco. Sobre a tela aparecem **2 ou 3 cópias** semitransparentes e desfocadas (a qualidade não importa), deslocadas e balançando em ritmo irregular. A intensidade controla a distância das cópias, a transparência e a velocidade do balanço. As cópias **não incluem a interface** (mira, contagem de munição, painéis); a interface continua nítida e os cliques do mouse funcionam normalmente. Se no protótipo a captura não puder ficar antes da interface, as cópias incluirão a interface: isso é **aceitável** (decisão provisória do usuário) e deve ser registrado como limitação no resultado do teste.
  2. **Balanço de câmera:** a câmera oscila nos três eixos (cabeça cai e sobe, vai de um lado a outro e inclina de lado), com ritmo irregular e amplitude máxima ajustável por eixo. A arma **não** acompanha a oscilação e a direção real para onde o personagem está virado não muda; é um efeito apenas visual do jogador local.
- **Fantasma preso à direção do mundo:** cada foto guarda para onde a câmera olhava. Conforme o jogador gira, a cópia desliza na tela acompanhando o mundo; se o giro passar do campo de visão (ex.: 180°), a cópia simplesmente deixa de aparecer, nunca ficando do lado errado. Opção para desligar (volta ao comportamento simples: cópias presas à tela). Ao girar rápido a transparência das cópias diminui, e opcionalmente a frequência de fotos aumenta.
- O efeito entra e sai **gradualmente** (rampa de entrada e de saída ajustáveis), sem salto de imagem nem de câmera. Ajustar a intensidade, a transparência, o número de cópias e as amplitudes no F12 **durante** o efeito vale ao vivo, para permitir calibrar vendo o resultado; alterar a frequência de fotos ou o divisor de resolução durante o efeito recria as imagens sem erro.
- **Desmaio, queda e morte:** se o personagem desmaiar (ICM), cair (FIKA) ou morrer com o efeito ativo, o efeito **encerra na hora** e a câmera e a imagem voltam ao normal. (Decisão provisória aceita pelo usuário; a alternativa descartada por ora era deixar a saída suave seguir por baixo do escurecimento.)
- **Desempenho:** o custo só existe enquanto o efeito está ligado; fora dele é zero. O **teto de aceitação** é perda de no máximo **5 %** do FPS médio com o efeito ligado (em 60 FPS, 3 FPS), medida na mesma cena; mas o **objetivo de projeto é ficar bem abaixo disso**, com o efeito otimizado (fotos pequenas e raras, nenhuma captura entre uma foto e outra, desenho barato). Ao encerrar, o protótipo grava no log um **resumo do efeito** (duração, número de fotos, tempo médio e máximo de cada captura em ms, FPS médio durante o efeito e FPS médio dos 2 s anteriores); o resultado medido decide se o plano segue como está ou é revisto.
- Nenhuma parte do efeito usa o mecanismo de concussão nativo do jogo, e o funcionamento do efeito não depende da saúde do personagem (as únicas restrições são as de acionamento listadas acima).

### Parâmetros no F12 (seção `14. Concussão (Protótipo)`)

Valores **provisórios** aceitos pelo usuário em 2026-11-11 para teste; o protótipo existe para calibrá-los e só serão definitivos após teste e validação.

| Opção | Padrão | Faixa | Estado neutro (comportamento sem o efeito) |
|---|---|---|---|
| Tecla de teste habilitada | ligada | liga/desliga | desligada = a tecla não faz nada |
| Tecla de teste | ponto do teclado numérico | qualquer tecla | — |
| Duração do teste (s) | 10 | 1 a 60 | — |
| Intensidade geral | 0,5 | 0 a 1 | 0 = nenhuma alteração visível |
| Visão dupla habilitada | ligada | liga/desliga | desligada = só o balanço |
| Balanço de câmera habilitado | ligado | liga/desliga | desligado = só a visão dupla |
| Fotos por segundo | 10 | 2 a 30 | — |
| Divisor de resolução da foto | 4 | 2 a 16 | — |
| Número de cópias | 3 | 2 a 3 | — |
| Transparência máxima das cópias | 0,35 | 0 a 0,8 | 0 = cópias invisíveis |
| Amplitude máx. do balanço: cima/baixo, lados, inclinação (graus) | 4 / 5 / 8 | 0 a 20 cada | 0 = eixo sem balanço |
| Rampa de entrada / de saída (s) | 0,5 / 1,0 | 0 a 5 | 0 = sem rampa |
| Fantasma preso ao mundo | ligado | liga/desliga | desligado = cópias presas à tela |
| Perda de transparência no giro rápido | ligada | liga/desliga | desligada = transparência fixa |
| Frequência extra no giro rápido | desligada | liga/desliga | desligada = frequência fixa |
| Multiplicador em ADS | 1,0 | 0 a 1 | 1 = sem redução na mira |

## Critérios de aceite

- [ ] Em raid, com o personagem vivo e consciente, apertar a tecla de teste (padrão: ponto do teclado numérico) liga o efeito em até 0,2 s; as duas camadas ficam visíveis (2 ou mais cópias semitransparentes e balanço de câmera) pela duração configurada (padrão 10 s) e o efeito encerra sozinho com saída suave.
- [ ] Apertar a tecla **durante** o efeito o encerra com saída suave em até 1 s (o tempo da rampa de saída); apertar depois de encerrado liga de novo. Apertada N vezes em sequência rápida, o estado final é o do N-ésimo toque (ligado se N é ímpar, desligado se par), sem acumular efeitos nem fotos duplicadas. Apertar fora de raid (menu, esconderijo) ou com o personagem desmaiado/caído/morto não faz nada e não gera erro.
- [ ] Todos os parâmetros da tabela "Parâmetros no F12" existem na seção `14. Concussão (Protótipo)` com os padrões, faixas e estados neutros indicados; intensidade geral 0 ou todas as camadas desligadas deixam a tela e a câmera sem nenhuma alteração visível; mudar valores durante o efeito aplica ao vivo (frequência de fotos e divisor de resolução recriam as imagens sem erro no log).
- [ ] Em gravação de tela, não há corte seco entre uma foto e a seguinte; o log confirma que a duração da mistura é igual ao intervalo entre fotos, em qualquer frequência de 2 a 30 por segundo.
- [ ] Ao girar a câmera 180° em até 0,5 s com o efeito ligado, nenhuma cópia permanece visível no lado errado da tela; ao girar pouco (≤ 30°), as cópias acompanham o giro de forma contínua.
- [ ] O balanço de câmera usa os três eixos: o log de debug informa a cada segundo o deslocamento máximo aplicado em cada eixo, e os valores ficam entre 0 e (amplitude configurada × intensidade geral), com os três eixos diferentes de zero na intensidade padrão.
- [ ] Com o balanço ligado, a posição da arma na tela não varia mais que 2 % da largura da tela entre quadros (gravação) e a direção para a qual o personagem está virado não muda; o teste registra para onde saem os tiros com o efeito ligado (se acompanham a arma ou a câmera).
- [ ] As cópias da visão dupla não incluem a interface e os cliques do mouse, o inventário e o HUD funcionam normalmente com o efeito ligado (ou a limitação é registrada, conforme a marca de decisão em "Comportamento desejado").
- [ ] Ao fim do efeito (ou ao ser interrompido), a imagem e a câmera voltam exatamente ao normal: sem inclinação residual, sem cópia visível, sem desvio de câmera; o log confirma que as imagens de captura foram liberadas (contagem de imagens alocadas = 0).
- [ ] Desempenho: o FPS médio com o efeito ligado, medido durante 30 s numa mesma cena (mesmo mapa, personagem parado, mesma resolução, 3 medições), cai no máximo 5 % em relação a 30 s sem o efeito (teto; o objetivo é ficar bem abaixo, e o número medido é sempre reportado); nenhum quadro com mais de 30 ms causado pela captura (o log registra o tempo máximo de captura); resultado acima do teto é reportado, não escondido, e leva à revisão do plano.
- [ ] Ao encerrar o efeito, o log do BepInEx traz o resumo descrito em "Desempenho" (duração, fotos, tempo médio/máximo de captura, FPS durante e antes), permitindo avaliar o protótipo sem ferramenta externa.
- [ ] Conforto: a oscilação do balanço e a variação de transparência das cópias têm período mínimo de 0,5 s (no máximo 2 ciclos por segundo), sem piscadas bruscas; com a intensidade no mínimo ou cada camada desligada o efeito pode ser totalmente eliminado.
- [ ] Com o efeito desligado (ou nunca acionado), o custo é zero: nenhuma foto é tirada e nenhum elemento visual do efeito está ativo.
- [ ] **Fika/multiplayer:** o efeito é exclusivamente local; nenhum pacote novo é enviado e, em teste com dois jogadores, o outro jogador não vê a cabeça do personagem balançando nem sofre nenhum efeito. A tecla funciona igualmente como host, como cliente e em jogo sem o FIKA.
- [ ] **Estado entre raids:** ao sair da raid com o efeito ligado (extração, morte, MIA/abandono, troca de mapa), a câmera volta ao normal, as imagens de captura são liberadas (contagem de imagens alocadas = 0 no log ao fim da raid e no início da seguinte) e o efeito não reaparece na raid seguinte; após 3 raids seguidas com o efeito acionado a contagem continua em 0 entre as raids.

## Corner cases

- [ ] **Mira óptica/ADS:** com o jogador mirando por ponto vermelho ou luneta, o balanço de câmera e a visão dupla não podem causar erro nem travar a mira; o multiplicador em ADS da tabela permite reduzir o efeito, e o teste registra qual valor é confortável.
- [ ] **Luneta com imagem própria (óptica de zoom):** a imagem dentro da luneta pode ser desenhada à parte da câmera principal; o teste registra se a visão dupla aparece, não aparece ou aparece torta dentro dela. Qualquer dessas situações é aceita no protótipo desde que não haja erro; o resultado é registrado.
- [ ] **Desmaio do ICM, queda do FIKA ou morte durante o efeito:** o efeito encerra na hora, sem travar, duplicar nem ficar preso (decisão em "Comportamento desejado"), e a tecla de teste não o liga enquanto o personagem está desmaiado, caído ou morto.
- [ ] **Escada (Climbable Ladders) e olhar livre:** com olhar livre ativo (inclusive o liberado na escada), o balanço soma-se ao movimento do mouse sem brigar com ele e sem deixar resíduo ao soltar.
- [ ] **Inclinar-se (Q/E) e mods de postura:** a inclinação lateral do balanço soma-se à inclinação do próprio jogo e de mods de postura, sem ficar presa depois do fim do efeito e sem ultrapassar o limite de inclinação do jogo.
- [ ] **Resolução e supersampling:** mudar a resolução ou a escala de renderização do jogo com o efeito ligado não pode gerar imagem com tamanho errado, tela preta nem erro no log.
- [ ] **Outros mods de câmera/efeito de tela (ex.: Realism, BringBackConcussion):** o efeito não pode quebrar nem ser quebrado por eles; se o efeito nativo de concussão estiver ativo ao mesmo tempo, os dois somam-se sem erro.
- [ ] **Tecla com NumLock desligado:** o usuário confirmou que o ponto do teclado numérico continua funcionando com o NumLock desligado; o teste inclui as duas situações (NumLock ligado e desligado) e a tecla segue configurável no F12.
- [ ] **Janela do F12 aberta:** a tecla de teste **funciona** com a janela do F12 aberta, para calibrar ao vivo (decisão provisória do usuário), desde que o foco não esteja num campo de texto; o teste confirma que digitar num campo do F12 não aciona o efeito.
- [ ] **FPS baixo ou variável:** a frequência de fotos é medida em tempo real; em FPS baixo o efeito reduz o número de fotos efetivas em vez de acumular atraso, sem erro.
- [ ] **Pausa, inventário ou menu aberto:** o efeito não avança fotos nem balanço fora do tempo de jogo, e retoma sem salto.
- [ ] **Conforto:** a intensidade mínima configurável e a opção de desligar cada camada permitem eliminar qualquer enjoo; padrões moderados.

## Fora de escopo

- [ ] Zunido no ouvido (som próprio ou nativo) e corte de sprint durante a concussão — peças separadas do futuro item de concussão do ICM.
- [ ] Gatilhos automáticos (tiro na cabeça, granada próxima, desmaio, despertar); neste protótipo o efeito só é disparado pela tecla de teste.
- [ ] Concussão de bots (bots não têm câmera; o item 028 já cuida do comportamento deles).
- [ ] Remoção do BringBackConcussion e qualquer mudança no efeito nativo.
- [ ] A definir: integração do efeito aprovado no item 027 e no futuro item de concussão (decidida **depois** da avaliação do protótipo).

## Referências

- Item 027 e sua review técnica 01 (PA-01-01 e PA-01-02): os dois bloqueadores que o efeito próprio eliminaria.
- Memória do projeto: plano de efeitos colaterais de combate (concussão nativa, sprint cortado, zunido).
- Discussão desta sessão: fotos de baixa resolução com transição suave, fantasma preso ao mundo e balanço de câmera nos três eixos.

## Histórico

| Data | Evento |
|---|---|
| 2026-11-11 | Item criado via `/add-backlog-item` |
| 2026-11-11 | Spec funcional criada via `/create-spec` |
| 2026-11-11 | Ajuste (usuário): 5 % vira teto de aceitação; objetivo é ficar bem abaixo, protótipo segue para medir |
| 2026-11-11 | Revisão `/review-spec` — 12 gaps + 8 corner cases corrigidos; 5 trechos marcados com `<!-- review: -->` |
| 2026-11-11 | Os 5 pontos de decisão resolvidos pelo usuário (valores, desmaio encerra na hora, interface nas cópias aceitável, NumLock, tecla com F12 aberto) — todos **provisórios, para teste**; definitivos só após validação |
