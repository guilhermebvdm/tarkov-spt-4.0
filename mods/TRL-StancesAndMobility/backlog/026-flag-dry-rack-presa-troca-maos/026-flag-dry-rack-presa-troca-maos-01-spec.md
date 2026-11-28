# 026 — Flag do Dry Rack presa na troca de mãos

**Mod:** TRL-StancesAndMobility
**Status:** Backlog
**Criado:** 2026-10-31

## Visão geral

Quando o jogador aciona o ciclo manual da arma com a câmara vazia (Shift + T, o "Dry Rack"), o mod marca internamente que essa animação está tocando e desmarca ~1 s depois. Se, dentro dessa janela, outra ação de mão assume (comer, curar, granada) ou a arma é trocada, a desmarcação é pulada e a marca fica ligada até o fim da raid. Enquanto presa, ela desliga o acompanhamento da "trava de ferrolho aberta" e deixa de proteger a trava de ser solta pelo jogo. É a mesma classe de bug corrigida no LoadAmmoAnim 1.8.19 (estado "animação em andamento" preso depois que outra ação de mão toma o controle).

## Comportamento atual

- Shift + T com câmara vazia inicia o Dry Rack: a arma vai ao centro, o ferrolho é puxado e, ~1 s depois, o mod restaura a postura e encerra o ciclo.
- Durante o Dry Rack o mod mantém uma marca de "ciclo manual em andamento". Ela só é desmarcada no passo final do ciclo, e só se o controlador de mãos da arma ainda existir nesse momento.
- Se o jogador troca as mãos ou a arma nessa janela (ex.: abre o inventário e come), o controlador da arma deixa de existir, o passo final pula a desmarcação e a marca permanece **ligada até o fim da raid** (só o reset de fim de raid a limpa). A postura e a fase do ciclo são restauradas normalmente; só a marca fica presa.
- Efeito observável com a marca presa, em armas cuja trava de ferrolho aberta é mantida pelo mod:
  - o mod deixa de acompanhar se a trava deve continuar presa quando a câmara ganha cartucho por outro caminho;
  - o mod deixa de impedir que o ferrolho seja liberado fora do ciclo manual — a trava "persistente" volta a soltar sozinha, como no vanilla.
- Não foi reproduzido em jogo; a causa foi encontrada por leitura de código.

## Comportamento desejado

- Qualquer que seja o motivo de o Dry Rack terminar — fim normal do ciclo, troca de arma, troca de mãos por outra ação (comer, curar, granada), morte ou fim de raid — a marca de "ciclo manual em andamento" está desligada no mais tardar no instante em que o ciclo deveria ter terminado (~1 s depois do início).
- A interrupção no meio do ciclo não deixa nenhum outro estado do Dry Rack ligado "para sempre" nem contaminando o ciclo seguinte; o comportamento da trava de ferrolho aberta é o mesmo de uma sessão em que o Dry Rack nunca foi interrompido.
- O Dry Rack que **não** é interrompido continua idêntico ao de hoje (mesma animação, mesma postura, mesmo efeito sobre a trava).

## Critérios de aceite

- [ ] Reprodução in-game (arma com carregador vazio e câmara vazia, opção de manter a trava de ferrolho aberta ligada): apertar Shift + T e, antes de 1 s, abrir o inventário e comer; depois de terminar de comer e sacar a arma, a trava de ferrolho aberta se comporta como antes de qualquer interrupção — continua presa enquanto deve e só solta pelo ciclo manual (Shift + T), sem soltar sozinha.
- [ ] A marca de "ciclo manual em andamento" está desligada em até ~1 s depois do início do Dry Rack, mesmo quando as mãos foram trocadas no meio (verificável por teste que force a troca e inspecione a marca, ou por log de depuração).
- [ ] Um Dry Rack completo, sem interrupção, comporta-se exatamente como hoje: animação, restauração de postura, armação do cão e trava de ferrolho em arma com carregador vazio.
- [ ] Interromper o Dry Rack por troca de arma (não só por comer/curar/granada) também deixa a marca desligada.
- [ ] Um novo Dry Rack iniciado depois de um interrompido toca e termina como um Dry Rack normal (nenhum indicador pendente do ciclo anterior — travar o ferrolho, armar o cão — vaza para ele).
- [ ] **Fika/multiplayer:** N/A com justificativa a confirmar na spec técnica: o Dry Rack só é acionado pelo jogador local (Shift + T) e a marca é um estado de processo único que não é enviado por pacote; peers e bots não a ligam nem dependem dela. A correção não cria nem altera nenhum pacote. <!-- review: N/A frágil em Fika — a marca é estática (processo inteiro) e é lida por patches que rodam também para armas de peers/bots; a spec técnica deve provar que esses patches só agem sobre armas registradas pelo jogador local (AP-02) e que o host/headless sem jogador local não é afetado. -->
- [ ] **Estado entre raids:** o reset de fim de raid continua zerando a marca (inalterado); raid1 (com Dry Rack interrompido) → saída → raid2 começa com a marca desligada, também após morte e alt-F4/MIA. <!-- review: confirmar na spec técnica se o reset roda em morte e em MIA/alt-F4 ou só em fim de raid normal; se não rodar, a correção por si (desligar a marca no fim do ciclo) já cobre o caso, mas o critério precisa dizer qual dos dois garante. -->

## Corner cases

- [ ] Troca de mãos exatamente no frame em que o ciclo termina (marca sendo desligada no mesmo instante).
- [ ] Jogador morre durante o Dry Rack.
- [ ] Trocar de arma (não só comer) dentro da janela, inclusive para uma arma sem câmara única/sem trava de ferrolho.
- [ ] Dry Rack iniciado de novo logo depois de um interrompido (a marca presa não pode contaminar o segundo ciclo, nem o segundo ciclo ligar/desligar uma marca de outro).
- [ ] Interação com o ciclo manual "pendente" pós-tiro (ferrolho de ação por ferrolho), que já tem tratamento próprio de troca de mãos: nenhum dos dois caminhos pode desfazer o estado do outro.
- [ ] Interação com outros mods que trocam as mãos por conta própria (ex.: animação de carregar munição, cura do ICM): a correção não pode depender de o outro mod avisar o fim da ação.
- [ ] Sair da raid (extração/abort) com o Dry Rack em andamento.
- [ ] Opção de manter a trava de ferrolho aberta desligada: o Dry Rack interrompido não muda nada observável (a correção não pode ligar o recurso nem alterar o caminho "desligado").
- [ ] Armas sem trava de ferrolho (ex.: de ferrolho manual ou pump) com Dry Rack interrompido: nenhum efeito colateral na trava de outra arma que esteja registrada como mantida aberta.

## Fora de escopo

- [ ] A definir <!-- review: decisão humana — candidatos a declarar fora de escopo: (a) o ciclo manual pendente pós-tiro, que já limpa o estado na troca de mãos; (b) a cura de aliado do ICM; (c) qualquer mudança de aparência/tempo do Dry Rack. Não inferi; marcar o que vale. -->

## Referências

- Mesma classe de bug: LoadAmmoAnim 1.8.19 / ContinuousLoadAmmo 1.2.1 (estado preso após outra ação de mão assumir).
- Memória do mod: snapshot de 2026-10-26 (Sessão 18); sem pendência 🔴 que afete este item.
- Auditoria de origem: conversa de 2026-10-31 (verificação de proteção contra troca externa de mãos em Stances, ICM e UIFixes).

## Histórico

| Data | Evento |
|---|---|
| 2026-10-31 | Item criado via `/add-backlog-item` |
| 2026-10-31 | Revisão `/review-spec` — 5 gaps + 2 corner cases corrigidos (efeito atribuído ao mod, critério de repro in-game, N/A de Fika e de estado entre raids marcados como frágeis, causa inclui troca de arma, critério do ciclo seguinte); 3 trechos marcados com `<!-- review: -->` |
