# 001 — Medidor de desempenho da IA dos bots

**Mod:** TRL-BotMeter
**Status:** Backlog
**Criado:** 2026-10-29

## Visão geral

Medidor que registra, a cada raid, quanto tempo cada parte da IA dos bots gasta por frame, junto com o número de bots, os maiores picos de frame e o uso de memória. Os dados vão para um arquivo local e servem para decidir o que construir primeiro no TRL-Cortex e para saber, com número, onde o custo da IA está. O mod é distribuído a vários jogadores para cobrir mapas, hardwares e situações que um teste controlado não cobre. Ele só mede: não altera o comportamento do jogo nem de nenhum bot.

## Comportamento atual

Hoje não existe medição do custo da IA dos bots durante o jogo. A análise do código do jogo diz quem chama o quê e com que frequência, mas não diz quanto tempo cada parte consome, em que situações há picos nem como a memória evolui entre raids. O SAIN e os outros mods de IA têm custo próprio, sem atribuição por dono. O crescimento de memória que suspeitamos existir entre raids (relevante para o servidor headless do FIKA) não está medido.

## Comportamento desejado

1. **Ao abrir o jogo**, o mod escreve no log do BepInEx uma linha de status (versão, ligado ou desligado, pasta onde grava os arquivos, em caminho relativo à raiz do jogo) e uma linha curta dizendo o que é gravado e que nada é enviado.
2. **Em cada raid**, com o mod ligado, cria um arquivo próprio na pasta do mod; fora de raid (menu, esconderijo) não grava nada. A primeira linha é o contexto da sessão; as seguintes são uma linha por janela de tempo.
3. **Contexto da sessão:**
   - versão do medidor e do formato do arquivo;
   - mapa e horário de início (o jogo só define o mapa no fim do carregamento, então ele pode vir numa linha própria logo depois, e os picos também levam o mapa);
   - modo da sessão (offline, host, cliente ou headless);
   - versão do jogo e lista de mods instalados com versão;
   - identificador aleatório de instalação;
   - identificador da raid, só se existir e não identificar ninguém; sem ele, o arquivo do host e os dos convidados se casam por mapa e horário de início;
   - hardware básico (modelo de CPU e de GPU, quantidade de RAM, resolução e nível de qualidade gráfica; o preset gráfico do jogo não é acessível, ver spec técnica).
4. **Por janela** (duração inicial de 10 s, a calibrar; 1 s nos primeiros 60 s da raid):
   - para cada sistema medido, os percentis 50, 95 e 99 e o máximo do tempo por frame, e o número de chamadas;
   - número de bots, em três contagens separadas (cada uma com mínimo, média e máximo): vivos acordados, vivos em suspensão e mortos ainda presentes no mundo;
   - custo por frame gasto com bots mortos, quando for possível separar, para saber se um bot morto ainda pesa ou registra algo;
   - tempo de frame total (os mesmos percentis);
   - memória gerenciada alocada por frame (média e máximo) e número de coletas de lixo;
   - custo do próprio medidor (os mesmos percentis), medido por ele mesmo.
5. **Sistemas medidos**, com o custo atribuído ao dono do código: o cérebro vanilla do bot (total por frame), os componentes de IA do SAIN, a busca de caminho, a visão, a audição e a criação e ativação de bots (spawn). Sistemas aninhados (por exemplo, o SAIN roda dentro do cérebro vanilla) são informados como parte do total do sistema que os contém, sem somar duas vezes; o "resto" é a diferença e nunca fica negativo. Quando o jogador é cliente no FIKA, mede também o custo dos jogadores remotos (inclusive os bots que ele só vê) e conta quantos jogadores remotos vivos existem em cada amostra.
6. **Picos de frame.** Quando um frame ultrapassa um limiar (valor inicial a calibrar), registra um evento com o contexto: duração, sistema dominante, número de bots, mapa. O contexto do pico leva só o mapa, sem coordenadas do jogador. Nada é descartado no início da raid: o medidor mede desde o primeiro instante e marca cada janela com a fase (carregando, antes de a raid começar; início, nos primeiros 60 s; ou regime), para separar o custo do começo do resto e atribuir a travada inicial a quem a causa (o jogo, o SAIN ou outro mod). Os picos do início têm orçamento próprio de até 20, para não esgotar o limite da raid; o carregamento tem orçamento próprio de 3 picos, sem o detalhe de 5 s, para que as travadas do carregamento não gastem o orçamento dos primeiros 60 s da raid. O evento de pico inclui também os últimos 5 s de detalhe por frame, guardados num buffer circular de memória pré-alocada (como uma caixa-preta). Para o arquivo não crescer sem limite: no máximo 1 pico a cada 5 s, no máximo 50 picos por raid e no máximo 1 MB de picos por arquivo de raid (valores iniciais, a calibrar); ao atingir um limite, o medidor para de gravar picos e registra isso no resumo. Além disso, o arquivo inteiro (janelas incluídas) tem teto rígido de 2 MB, para que raids muito longas não o façam crescer sem limite; ao atingi-lo, o medidor para de gravar e marca o resumo como truncado. Frames sem foco da janela ou com o jogo pausado não contam como pico.
7. **Crescimento entre raids.** No início e no fim de cada raid, registra o tamanho da lista global de estatísticas por bot do jogo, que o jogo não esvazia, o total de bots ativados na sessão do jogo, quantos bots mortos ainda estão presentes, quantas entradas da lista ficaram com o bot já destruído (as "zumbis") e a memória gerenciada em uso; quando a lista não é encontrada nesta versão do jogo, o valor é -1 (e não 0).
8. **Fim da raid**, isto é, quando a raid termina nesta máquina (extração, saída para o menu ou encerramento da raid pelo host): o arquivo recebe uma linha de resumo e é fechado. A morte do jogador não fecha o arquivo se esta máquina continua com a raid rodando (por exemplo, um host que segue observando) (a confirmar no código do FIKA, na spec técnica). Se o jogo for fechado à força, o arquivo continua legível até a última gravação, com perda máxima de cerca de 1 minuto (valor a calibrar). Cada linha completa é um JSON válido; só a última pode estar cortada, e uma linha cortada é ignorada na leitura.
9. **Retenção.** O mod apaga os arquivos mais antigos quando passa de 30 arquivos ou de 20 MB no total, o que vier primeiro. Nunca apaga o arquivo mais recente.
10. **Configuração (F12):** liga e desliga a medição. O padrão é ligado.
11. **Sem rede.** O medidor não envia nada. O jogador compacta a pasta e envia manualmente, sabendo o que está nela.
12. **Privacidade.** O arquivo não contém nome de jogador, ID de perfil, conta nem outro dado pessoal. Também não grava nome da máquina, do usuário do sistema nem endereço de rede. Os únicos identificadores são o aleatório da instalação e, se existir, o da raid.
13. **Segurança.** Uma falha do medidor nunca derruba nem atrasa o jogo: ele se desliga e registra uma linha no log do BepInEx. A gravação em disco não acontece dentro do frame do jogo. Em versão do jogo diferente da suportada (4.0.13 / 0.16.9), o medidor não ativa as medições que dependem de pontos do jogo e registra uma linha no log.

## Critérios de aceite

- [ ] Com o mod ligado, uma raid completa gera **um arquivo** na pasta do mod, com a linha de contexto e pelo menos uma linha de janela a cada 10 s de raid. Verificável abrindo o arquivo.
- [ ] O arquivo **não contém** o nome do perfil nem o ID do perfil do jogador. Verificável buscando esses textos no arquivo (0 ocorrências).
- [ ] O custo do próprio medidor, registrado por ele em cada janela, fica em **até 0,1 ms por frame na média em regime**, com 30 bots, **ou o modo leve entra** (o medidor remove sozinho os ganchos de alta frequência) **e o arquivo registra isso**, e o medidor **não aloca memória gerenciada por frame** em regime. O medidor nunca aparece como o sistema dominante de um pico registrado. Meta inicial: a spec técnica estimou que, com muitos bots, a meta provavelmente só se sustenta no modo leve; o piloto decide se ela muda. Verificável lendo o arquivo (custo próprio, marca de modo leve e picos) e por um contador de alocação.
- [ ] Um frame que ultrapassa o limiar gera **um evento de pico** com duração, sistema dominante, número de bots, mapa e os últimos 5 s de detalhe; picos repetidos respeitam os limites do item 6 (no máximo 1 a cada 5 s e 50 por raid). Verificável pelo arquivo depois de uma raid com picos (ou de uma carga provocada).
- [ ] Com a medição desligada no F12, nenhum arquivo é criado e nenhuma medição é feita.
- [ ] Se a pasta não puder ser escrita (disco cheio ou sem permissão), o jogo segue normal e o medidor se desliga, com uma linha no log do BepInEx.
- [ ] Ao exceder 30 arquivos ou 20 MB no total, os arquivos mais antigos são removidos e os mais recentes ficam.
- [ ] Sem o SAIN (ou outro mod de IA) instalado, o medidor funciona e registra esse sistema como ausente, sem erro.
- [ ] **Fika/multiplayer:** o arquivo registra o modo da sessão (offline, host, cliente ou headless). O FIKA simula os bots só no host (ou no headless), então no cliente o custo de IA aparece como "não aplicável" em vez de zero, e o arquivo traz o custo dos jogadores remotos (confirmado no código do FIKA). O medidor não envia pacotes nem altera o tráfego de rede. Verificável jogando como host e como cliente e comparando os dois arquivos.
- [ ] **Estado entre raids:** raid 1 → saída → raid 2 geram **dois arquivos distintos**, sem dados do primeiro no segundo (contadores de janela zerados). O tamanho da lista global é registrado nos dois, para mostrar o crescimento. Em fechamento à força ou morte no meio da raid, o arquivo da raid interrompida fica legível até a última gravação, e uma raid diferente começa um arquivo novo (reconectar na mesma raid segue a regra de reconexão dos casos-limite).

## Corner cases

- [ ] **Raid sem bots** (ou durante o spawn): janelas com contagem zero não geram divisão por zero nem valores inválidos.
- [ ] **Raid muito longa** (mais de 1 hora): o arquivo e o buffer em memória têm tamanho limitado e não crescem sem fim.
- [ ] **Saída do menu antes de a raid carregar:** não deve restar arquivo vazio ou incompleto; arquivos sem dados são descartados (sessão que nunca saiu do carregamento e durou menos de 2 min, ou sem nenhuma janela nem pico).
- [ ] **Mod de IA ausente ou em outra versão** (SAIN, ORBIT, MoreBotsAPI): o sistema correspondente é marcado como ausente ou incompatível, sem erro.
- [ ] **Ligar ou desligar no meio da raid pelo F12:** o arquivo é fechado com marcação, e ao religar começa um arquivo novo, já em início ou regime e marcado como entrada no meio da raid, porque o fim do carregamento já passou.
- [ ] **Outro mod mexendo nos mesmos pontos do jogo** (o SAIN altera o cérebro do bot): a ordem dos patches não pode causar medição dupla nem perda, e o medidor não altera o resultado de nenhum método medido.
- [ ] **Frame muito longo** (mais de 1 s, por exemplo um travamento): os contadores e percentis não estouram nem distorcem a janela.
- [ ] **Headless sem placa de vídeo:** os campos de hardware gráfico aparecem como "n/d".
- [ ] **Horário do sistema alterado durante a raid:** as durações usam um relógio monotônico; o horário vai só no nome do arquivo e na linha de contexto.
- [ ] **Perda de foco da janela ou jogo pausado** (alt-tab, menu de pausa): o tempo sem foco é marcado e não conta como pico nem entra nos percentis. No servidor sem janela (headless, batchmode ou sem placa de vídeo) o teste de foco não se aplica.
- [ ] **Entrada no meio da raid:** o arquivo registra que começou no meio da raid e em que instante (o tempo desde o início da raid nesta máquina; o minuto da raid no servidor não é lido).
- [ ] **Reconexão na mesma raid** (queda de rede ou jogo fechado e reaberto): o medidor continua o **mesmo arquivo** quando todas as condições batem: o último arquivo é do mesmo mapa, é da mesma raid (pelo identificador da raid; sem ele, o último arquivo também não pode ter linha de resumo), foi gravado há pouco tempo (limite inicial de 30 min, a calibrar) e ainda cabe no tamanho máximo. Com o identificador igual, a linha de resumo do arquivo anterior **não** impede a continuação, porque a queda de rede e a saída para o menu também a gravam; a linha de reconexão registra que o arquivo já tinha resumo. Nesse caso acrescenta uma linha de reconexão e segue gravando nele. Se alguma condição falhar, abre um arquivo novo cuja primeira linha aponta para o anterior. O medidor nunca reescreve linhas já gravadas.
- [ ] **Dois jogos abertos no mesmo computador** (por exemplo, headless e cliente): os nomes de arquivo não colidem e a retenção nunca apaga o arquivo aberto por outra instância.
- [ ] **Fora de raid** (menu, esconderijo): nada é gravado e nenhuma medição roda.
- [ ] **Versão do jogo diferente da suportada:** o medidor se desliga, sem ativar medições que dependem do jogo, e registra uma linha no log.
- [ ] **Host que morre com a raid ainda rodando:** o arquivo segue até o fim da raid, e o resumo registra o instante da morte.
- [ ] **Muitos picos seguidos** (por exemplo, uma sequência de travadas): respeitam o intervalo e o limite por raid, e o arquivo não passa do tamanho máximo.

## Fora de escopo

- [ ] Envio automático ou qualquer comunicação de rede (decidido: o envio é manual).
- [ ] Alterar o comportamento ou as decisões de qualquer bot (decidido: o mod só mede).
- [ ] Ferramenta de agregação e análise dos arquivos: **A definir** (provavelmente um item separado).
- [ ] Painel ou overlay de métricas dentro do jogo: **A definir**.
- [ ] Modo ou painel dedicado ao headless: **A definir**. O medidor funciona no headless e registra o crescimento entre raids (item 7); fica fora só o que seria específico dele.

## Referências

- [README do mod](../../README.md)
- [TRL-Cortex (o que o medidor alimenta)](../../../TRL-Cortex/README.md)
- [Índice de achados da reanálise](../../../TRL-Cortex/docs/EFT-NUCLEO/91-indice-achados.md), em especial os de desempenho (D-xx) e de memória (I-xx)

## Histórico

| Data | Evento |
|---|---|
| 2026-10-29 | Item criado via `/add-backlog-item` |
| 2026-10-29 | Spec funcional criada via `/create-spec` |
| 2026-10-29 | Revisão `/review-spec` — 13 gaps + 7 corner cases corrigidos; 4 trechos marcados com `<!-- review: -->` para decisão (resolvidos em seguida) |
| 2026-10-29 | Decisões em aberto resolvidas com o usuário: padrão ligado; retenção de 30 arquivos ou 20 MB; só o mapa nos picos; caixa-preta de 5 s; religar abre arquivo novo; casar host e convidados por mapa e horário |
| 2026-10-29 | Marcadores resolvidos com o usuário: bots vivos, em suspensão e mortos contados à parte; medição desde o primeiro instante, com fase por janela; host segue gravando até o fim da raid; reconexão continua o mesmo arquivo sob condições estritas |
| 2026-10-29 | Refinamentos vindos da `/create-technical-spec`: fase "carregando" além de início/regime; picos limitados a 1 MB e arquivo inteiro a 2 MB (truncado); "nível de qualidade gráfica" no lugar de "preset gráfico" |
| 2026-10-30 | Refinamentos da `/review-technical-spec` 01: contagem e custo dos jogadores remotos no cliente; orçamento próprio de 3 picos no carregamento; reconexão continua o arquivo com o mesmo identificador de raid mesmo com linha de resumo; critério de custo aceita o modo leve; teste de foco não vale no servidor sem janela; religar o medidor no meio da raid abre arquivo já em início ou regime |
| 2026-10-30 | Refinamentos da `/review-technical-spec` 02: o mapa pode vir em linha própria (o jogo só o define no fim do carregamento) e os picos levam o mapa; descarte do arquivo vazio vale só para sessão curta que não saiu do carregamento |
| 2026-10-30 | Refinamento da `/code-review` 01: contagem das entradas zumbis da lista estática (`retained_gone`) e -1 quando a lista não é achada |
