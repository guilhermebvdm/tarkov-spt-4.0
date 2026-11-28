# 032 — Cambaleio, sprint e tropeção

**Mod:** TRL-ImmersiveCombatMedicine
**Status:** Backlog
**Criado:** 2026-11-11

## Visão geral

O efeito de concussão do ICM (itens 029 e 030) afeta a imagem e a câmera, mas o corpo do personagem continua andando reto e correndo normalmente. Este item cria o lado **físico** da concussão: as **mãos e a arma balançam** (o mesmo efeito do jogo quando a stamina dos braços acaba, sem gastar a stamina), o personagem **cambaleia** (anda "bêbado", derrapando para os lados e variando de velocidade), **não consegue correr** quando o choque é alto e, em choque **grave**, **tropeça e cai** (vai ao chão, mas **sem ficar preso**: o jogador pode tentar levantar). Os **bots** passam pelo mesmo efeito, com a diferença de que, ao cair, ficam **2 segundos** no chão para não levantar na hora.

Tudo é proporcional ao **nível de choque** do efeito de concussão (por enquanto o do efeito de teste; os gatilhos reais vêm no item 033), é visível para os outros jogadores (é movimento real, ao contrário do balanço de câmera) e ajustável no F12.

## Comportamento atual

- Com a concussão de teste ligada (030), o jogador anda e corre normalmente; só a imagem e a câmera mudam.
- O jogo vanilla não faz o personagem cambalear por concussão.
- O ICM já tem peças que este item reaproveita: o bloqueio do sprint (usado nas pernas quebradas e na desorientação de bots do item 028), a queda involuntária ao chão por pernas quebradas, o cambaleio de bot que acorda do desmaio (028) e a retenção de bot no chão.
- Mouse e mira nunca foram alterados por nenhum efeito do ICM (o jogador sempre tem o controle da visão).

## Comportamento desejado

- Enquanto há choque, o personagem **cambaleia**, em intensidade proporcional ao nível de choque:
  1. **Desvio lateral:** o comando de andar recebe um desvio lento e irregular para a esquerda e a direita (no máximo ~1 variação por segundo), de modo que o personagem derrapa de lado e o jogador precisa corrigir o rumo. Máximo padrão: ~30% do passo. Como o jogo lê o comando de andar como esquerda/direita/nenhum, o desvio é feito por **empurrões de lado intermitentes** (a fração do tempo com desvio cresce com o choque), de modo que o deslocamento lateral **médio** chegue a ~30% do passo no choque máximo.
  2. **Variação de velocidade:** a velocidade oscila levemente, com pequenas freadas ("tropeços" curtos).
  O cambaleio (desvio lateral e variação de velocidade; **não há giro do corpo extra**, para a mira nunca ser alterada) **só altera o movimento que o jogador comanda**: sem comando de andar o personagem fica parado (não anda sozinho nem é empurrado).
- **Mãos e arma (reaproveita o efeito do jogo):** enquanto há choque, as mãos e a arma **balançam como quando a stamina dos braços acaba** (o jogo já tem esse efeito, aleatório e independente do balanço da cabeça). O ICM aciona o **mesmo efeito**, proporcional ao nível de choque, **sem gastar nem zerar a stamina real** dos braços. O balanço **dificulta a mira de verdade** (os tiros seguem a arma, como no vanilla), vale **também ao mirar (ADS)** e **segurar a respiração** ajuda a estabilizar, como no vanilla. Se a stamina real dos braços já estiver baixa, vale o **pior dos dois** (não soma além do máximo do jogo). Dissipa gradualmente nos últimos 5 s.
- **Peso e atraso da arma (decidido pelo usuário em 2026-11-11):** ao girar a câmera, a **arma e as mãos ficam um pouco para trás e alcançam depois** (como uma mola mole), proporcional ao nível de choque: dá a sensação de mão pesada e de reflexo lento, e dificulta a mira. A **câmera e o mouse não mudam** (a visão gira exatamente como sem o efeito); só a arma atrasa. Vale **também em ADS, com o mesmo multiplicador que no quadril** (padrão; a força absoluta em ADS segue menor porque o jogo já a reduz), para a mira ficar mais difícil de verdade. Cresce e cai com o nível de choque, dissipa nos últimos 5 s e some por completo ao fim. A intensidade é ajustável (padrão moderado: 40%) e pode ser desligada. O comportamento é inspirado no atraso de arma ("deadzone") do mod TarkovIRL, mas a lógica é **própria** do ICM; se o TarkovIRL (ou outro mod de atraso de arma) estiver instalado, o teste verifica a convivência.
- **Sprint cortado:** acima de um limiar de choque (padrão: 35%), **correr é bloqueado** (o jogador anda, mas não corre); abaixo, o sprint funciona normal.
- **Dissipação gradual:** nos **últimos 5 s** da concussão o cambaleio diminui suavemente até zero (mesma opção "Dissipação final" do 030); o sprint volta assim que o nível cruza o limiar para baixo.
- **Tropeção (choque grave):** acima de um limiar de choque grave (padrão: 80%), o personagem tem **chance** de perder o equilíbrio: **cai ao chão** (pose deitada) e o jogador **pode tentar levantar** normalmente; ele não fica preso. O tropeção tem **intervalo mínimo** entre quedas (padrão: 20 s) para não virar um ciclo de quedas.
- **Progressão (jogador e bot):** a concussão é um **conjunto**: primeiro o **andar bêbado** (cambaleio, com o sprint cortado a partir do limiar) e, se o choque for **grave**, o **tropeço** com queda. O jogador e o bot seguem a **mesma progressão**; a única diferença é a retenção de 2 s no chão do bot.
- **Teste em bot (decidido pelo usuário em 2026-11-11):** uma **tecla de teste** (avançada, sem tecla por padrão) aplica o conjunto **completo** da concussão ao **bot sob a mira** (se houver) ou, senão, ao **bot mais próximo até 30 m**, para validar o andar bêbado e o tropeço dele antes de existirem os gatilhos reais do item 033. O jogador se testa com a tecla do 029/030, que passa a incluir o movimento.
- **Bots:** os bots sob o mesmo efeito cambaleiam (reaproveitando o jeito do bot desorientado do 028) e, no tropeção, **caem e ficam retidos 2 s no chão** (padrão) antes de poderem levantar, para não levantar instantaneamente. A duração e a força seguem o nível de choque e o **multiplicador de intensidade de bots** já existente (item 028). O **balanço das mãos não se aplica a bots** (a mira deles já é afetada pela precisão do item 028).
- **Reduções e exceções:**
  - **Agachado:** o cambaleio cai (padrão: a 40%); **deitado:** não há cambaleio.
  - **Mirando (ADS):** o cambaleio **não é reduzido** (decisão do usuário, 2026-11-11): o efeito se mantém igual e só melhora com o tempo.
  - **Sem cambaleio nem tropeção** em escada, em arma fixa, durante salto de obstáculo (vault), ou dentro de veículo; nesses estados o efeito é suspenso e volta depois.
  - O tropeção só acontece quando é **seguro** derrubar o personagem (mesma regra já usada pela queda involuntária das pernas); caso contrário é adiado ou descartado.
- **Desmaio, queda real (FIKA) ou morte:** encerram o cambaleio na hora, sem resíduo; o desmaio continua mandando e a concussão do despertar (027) reinicia o efeito.
- O cambaleio **nunca bloqueia** ações do inventário nem altera o peso ou a stamina além do corte do sprint.
- **Tudo ajustável no F12**, com opção de desligar cada peça (cambaleio, corte de sprint, tropeção) e um interruptor geral.

### Parâmetros no F12 (seção `16. Concussão (Movimento)`)

Valores **provisórios para teste**, a calibrar em jogo; só viram definitivos após validação do usuário.

| Opção | Padrão | Faixa | Estado neutro |
|---|---|---|---|
| Movimento da concussão habilitado | ligado | liga/desliga | desligado = nenhum efeito físico (só visual e áudio) |
| Cambaleio habilitado | ligado | liga/desliga | desligado = sem desvio nem variação de velocidade |
| Desvio lateral máximo (% do passo) | 30 | 0 a 60 | 0 = sem desvio |
| Variação de velocidade máxima (%) | 15 | 0 a 40 | 0 = velocidade constante |
| Velocidade das ondas do cambaleio | 0,5 | 0 a 1 (máx. ~1 variação/s) | — |
| Corte de sprint habilitado | ligado | liga/desliga | desligado = sprint livre |
| Limiar de choque para cortar o sprint | 0,35 | 0 a 1 | 1 = nunca corta |
| Tropeção habilitado | ligado | liga/desliga | desligado = nunca cai |
| Limiar de choque para tropeçar | 0,8 | 0 a 1 | 1 = nunca tropeça |
| Chance de tropeçar a cada 3 s acima do limiar (%) | 35 | 0 a 100 | 0 = nunca tropeça |
| Intervalo mínimo entre tropeções (s) | 20 | 5 a 120 | — |
| Retenção do bot no chão (s) | 2 | 0,5 a 10 | — |
| Fator agachado | 0,4 | 0 a 1 | 1 = igual em pé |
| Balanço das mãos habilitado | ligado | liga/desliga | desligado = mãos estáveis (só o resto do efeito) |
| Intensidade máxima do balanço das mãos (% do efeito de braços sem stamina) | 70 | 0 a 100 | 0 = sem balanço; 100 = como braços totalmente sem stamina |
| Atraso da arma habilitado | ligado | liga/desliga | desligado = a arma acompanha a câmera como no vanilla |
| Intensidade do atraso da arma (%) | 40 | 0 a 100 | 0 = sem atraso |
| Atraso em ADS (% do valor do quadril) | 100 | 0 a 100 | 0 = sem atraso em ADS |
| Tecla de teste: concussão completa no bot mais próximo (avançado) | nenhuma | qualquer tecla | sem tecla = sem teste de bot |

## Critérios de aceite

- [ ] Com a concussão de teste ligada (tecla do 029/030), andando para frente em linha reta, o personagem **deriva para os lados em empurrões intermitentes**: o log informa a cada segundo a **fração do tempo com desvio** e o **deslocamento lateral médio** (% do passo), e este fica entre 0 e o máximo configurado (padrão 30%), nunca acima.
- [ ] O desvio e a variação de velocidade mudam com ritmo de **no máximo ~1 variação por segundo** (sem tremor rápido) e crescem e caem suavemente com o nível de choque, sem salto ao ligar ou desligar.
- [ ] **Dissipação gradual:** nos últimos 5 s de uma concussão o desvio e a variação de velocidade caem suavemente a zero (o log informa o nível por segundo), sem o personagem "endireitar" de uma vez.
- [ ] Acima do limiar de choque (padrão 35%), a tentativa de **sprint é bloqueada** (o personagem anda, não corre; o log informa o bloqueio) e abaixo do limiar o sprint funciona normal; ao fim do efeito o sprint volta imediatamente.
- [ ] A **mira com o mouse não é alterada**: com o cambaleio no máximo, o movimento do mouse produz exatamente o mesmo giro de visão que sem o efeito (comparação em teste); com o **balanço das mãos e o atraso da arma desligados**, a posição da arma na tela também não muda (com eles ligados, a arma balança e atrasa por desenho, ver critérios abaixo).
- [ ] **Sem comando, sem movimento:** com o cambaleio no máximo e nenhuma tecla de andar apertada, o personagem não sai do lugar (o log informa deslocamento zero) e só passa a derrapar quando o jogador comanda o movimento.
- [ ] **Balanço das mãos:** com a concussão de teste no máximo, as mãos e a arma balançam de forma visível e **diferente** do balanço da cabeça (não acompanha o mesmo ritmo nem o mesmo sentido); a **stamina real dos braços não muda** (o log informa a stamina antes e depois, iguais) e o log informa o **nível de stamina efetivo visto pelo balanço** (1 = sem balanço; 0,05 = máximo do jogo), que acompanha o nível de choque × a intensidade configurada; a mira fica mais difícil: em um grupamento de 10 tiros mirados em um alvo parado a 25 m (inclusive em ADS), a dispersão com o efeito é **maior** que sem ele; o balanço cresce e cai com o nível de choque, dissipa gradualmente nos últimos 5 s e some por completo ao fim.
- [ ] **Balanço das mãos × stamina real e respiração:** com a stamina real dos braços baixa, o balanço é o maior dos dois (nunca a soma acima do máximo do jogo); segurando a respiração o balanço diminui como no vanilla; com o balanço das mãos desligado no F12 as mãos ficam estáveis.
- [ ] **Atraso da arma:** com a concussão de teste no máximo e a intensidade padrão, ao girar a câmera rápido a arma **fica para trás e alcança em até ~0,5 s** (o log informa o atraso angular máximo por segundo, em graus) e o giro da câmera é **idêntico** ao de sem o efeito (comparação em teste); em ADS o atraso é igual ao do quadril (padrão 100%); com a opção desligada ou a intensidade 0 a arma acompanha a câmera como no vanilla; o atraso cresce e cai com o nível de choque, dissipa nos últimos 5 s e some por completo ao fim.
- [ ] **Tropeção (jogador):** com o choque mantido acima do limiar grave (forçando o nível pelo F12 ou pelo efeito de teste no máximo) e o intervalo mínimo no valor mínimo (5 s), o log informa cada sorteio (chance e resultado) e, em **30 sorteios**, ocorrem **entre 6 e 15 quedas** (chance padrão de 35%); com o intervalo padrão (20 s) **nunca** há duas quedas dentro do intervalo; depois de cair o jogador **consegue levantar** normalmente (não fica preso nem trava o controle).
- [ ] **Teste em bot:** apertando a tecla de teste do bot (com ela configurada no F12), o bot mais próximo passa pela progressão completa: andar bêbado e, em choque grave, tropeço com retenção de 2 s; o log informa o bot, o nível de choque e cada etapa; sem tecla configurada nada acontece.
- [ ] **Tropeção (bot):** o bot sob o mesmo efeito cai e fica **retido no chão pelo tempo configurado (padrão 2 s)** antes de poder levantar; o log informa início e fim da retenção; o bot não levanta antes disso e levanta normalmente depois.
- [ ] **Reduções:** agachado, o desvio lateral cai ao fator configurado (padrão 40%); deitado, o desvio é zero; mirando (ADS), o cambaleio **não muda**; em escada, arma fixa, salto de obstáculo e veículo não há cambaleio nem tropeção e o efeito retoma ao sair.
- [ ] Com o movimento da concussão desligado no F12 (geral ou por peça), o personagem anda, corre e nunca tropeça por concussão, e os efeitos visual, sonoro e de câmera seguem como no 030/031.
- [ ] **Fika/multiplayer:** o cambaleio e o tropeção são **movimento real** e, em teste com dois jogadores, o outro jogador **vê** o personagem derrapando e caindo, sem teleporte (a posição vista pelo outro jogador difere da local em **menos de 1 m** em qualquer instante); o teste registra também se o outro jogador vê o balanço da arma; o desvio vale só para o jogador dono do efeito (filtro de jogador local) e nunca altera outros jogadores; funciona como host e como cliente; bots são tratados pelo host.
- [ ] **Estado entre raids:** ao sair da raid com o efeito ligado (extração, morte, MIA/abandono, troca de mapa), nenhum desvio, limite de sprint, retenção de bot, pose forçada, balanço das mãos ou atraso da arma permanece (o nível de stamina efetivo volta a ser o real); na raid seguinte o personagem anda e corre normalmente e as mãos ficam estáveis (o log do início da raid informa 0 resíduos de movimento); após 3 raids seguidas nada acumula.

## Corner cases

- [ ] **Beira de plataforma, varanda ou escada aberta:** com o cambaleio ativo perto de uma borda, o desvio é limitado ao máximo configurado (nunca empurra o personagem de forma repentina) e o tropeção não é disparado enquanto o personagem está sobre uma borda; o teste registra se o padrão de 30% é seguro ou precisa ser menor.
- [ ] **Pernas quebradas ou outro efeito de movimento ativo** (mancar, limite de velocidade do ICM): os efeitos somam sem conflito; o sprint segue bloqueado se qualquer um bloquear; o tropeção respeita o mesmo intervalo da queda das pernas e nunca dispara duas quedas ao mesmo tempo.
- [ ] **Desmaio logo após um tropeção (ou durante a queda):** o desmaio prevalece, sem pose duplicada nem personagem em estado inconsistente; ao acordar, o jogador está deitado e pode levantar.
- [ ] **Ações em andamento ao tropeçar** (recarga, uso de item médico, abrir porta, saque, mira ADS): seguem o que o jogo já faz ao mudar a pose (a mira sai, a ação continua ou cancela como no vanilla); o tropeção nunca deixa o jogador com mãos vazias nem item travado (o teste registra o resultado de cada ação).
- [ ] **Bot em combate ou já atordoado** (desorientação do 028): os dois efeitos não se sobrepõem de forma conflitante; o bot só tem uma retenção por vez e não fica preso além do maior tempo configurado.
- [ ] **Outros mods de movimento ou postura** (ex.: ActionPOV, mods de lean/stance): o desvio não quebra nem é quebrado por eles; o item de estudo do ActionPOV (001) registra a interação; qualquer retenção de pose é liberada ao fim.
- [ ] **Outros efeitos que mexem nas mãos** (tremor dos braços feridos do ICM, fratura, apoio/bipé): coexistem sem conflito; o apoio reduz o balanço como no vanilla; o tremor existente do ICM continua igual.
- [ ] **Outro mod com atraso ou "deadzone" de arma** (ex.: TarkovIRL, hoje não instalado; ActionPOV): o atraso do ICM não quebra nem é quebrado por eles; se os dois estiverem ativos o teste registra o resultado (somar, ou o ICM ceder) e a decisão vai para o item de estudo do ActionPOV (001); nenhum dos dois altera o giro da câmera.
- [ ] **Troca rápida de pose** (agachar, levantar, deitar) com o efeito ativo: o fator de redução acompanha a pose atual sem salto de velocidade.
- [ ] **Inventário, menu e extração:** o cambaleio não age com os controles ignorados pelo jogo (inventário/menu abertos) e não impede a extração.
- [ ] **Peso excessivo ou stamina zerada:** o corte de sprint e o cambaleio não alteram o peso nem a stamina (só impedem o sprint, que já estaria limitado).
- [ ] **Conforto:** o desvio é lento, a ondulação respeita o limite de ~1 variação por segundo e cada peça pode ser desligada no F12.

## Fora de escopo

- [ ] Gatilhos automáticos e o cálculo do nível de choque real: item 033; aqui o nível vem do efeito de teste do 030 (ou do ajuste manual no F12).
- [ ] Áudio da concussão: item 031.
- [ ] A definir: tropeção que causa dano de queda.

## Referências

- Itens 029/030 (efeito de concussão) e 028 (bot acorda desorientado: cambaleio de bot e retenção no chão).
- Item de estudo `TRL-ActionPOV` 001 (interação de câmera e movimento).
- Mod TarkovIRL (pasta `mods/TarkovIRL-SPT4.0-beta`): o "deadzone" da arma serve de referência de comportamento (média suavizada do giro horizontal somada à rotação da arma, escalada por pose); nada de código é copiado.
- Auditoria da sessão de 2026-11-11: o ICM já intercepta o comando de movimento (usado para travar os controles no desmaio) e o de sprint; já existe a queda involuntária ao chão por pernas quebradas e a retenção de bot (camada de comportamento), a reaproveitar.

## Histórico

| Data | Evento |
|---|---|
| 2026-11-11 | Item criado via `/add-backlog-item` |
| 2026-11-11 | Spec funcional criada via `/create-spec` |
| 2026-11-11 | Decisões do usuário: teste de bot com o conjunto completo (andar bêbado → tropeço), mesma progressão para jogador e bot; valores provisórios confirmados |
| 2026-11-11 | Decisão do usuário: os itens 031, 032 e 033 são construídos em partes, mas o **build entregue** terá todos aplicados juntos (um único build/versão) |
| 2026-11-11 | Decisão do usuário: **mirar (ADS) não reduz o efeito** (visual, balanço, som e movimento se mantêm; o multiplicador em mira deixa de existir) e **dissipação gradual nos últimos 5 s** de cada concussão (nada termina de uma vez) |
| 2026-11-11 | Decisão do usuário: reaproveitar o balanço de mãos do jogo (braços sem stamina) sem zerar a stamina, dentro deste item (nenhum item novo) |
| 2026-11-11 | Revisão `/review-spec` — 9 gaps + 1 corner case corrigidos (contradição da posição da arma na tela, critérios de balanço das mãos e de tropeção tornados mensuráveis, movimento só sob comando, alvo do teste de bot, bots sem balanço das mãos, estado entre raids do balanço) |
| 2026-11-11 | Decisão do usuário: **peso e atraso da arma** (a câmera gira primeiro e a arma alcança depois), inspirado no deadzone do TarkovIRL; intensidade padrão 40%, vale em ADS igual ao quadril. O esforço que agrava a concussão e a sub-concussão ficam no item 034 |
| 2026-11-11 | Alinhamento com a revisão técnica 01: desvio lateral por empurrões intermitentes (o jogo lê o andar como esquerda/direita/nenhum), **giro do corpo removido** (decisão delegada ao assistente: viola a mira intocada), ADS = mesmo multiplicador do quadril, **nadando/água removidos** (o EFT 0.16.x não tem nado) |
