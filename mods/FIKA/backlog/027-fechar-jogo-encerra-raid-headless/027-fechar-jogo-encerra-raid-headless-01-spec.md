# 027 — Headless encerra raid na hora ao fechar o jogo sem extrair

**Mod:** FIKA
**Target / Fork:** `mods/FIKA/modded-V4/`
**Status:** Backlog
**Criado:** 2026-10-15

## Visão geral

Quando um jogador está sozinho numa raid hospedada por um Headless e fecha o jogo sem ter extraído (botão de fechar a janela, Alt+F4, ou qualquer outra forma de encerrar o processo que deixe o próprio jogo rodar seu desligamento normal), a raid é encerrada imediatamente e some por completo — como se nunca tivesse existido, sem nenhuma chance de reconectar. Isso é diferente do que acontece numa queda de rede real (cabo arrancado, processo morto à força, crash de verdade): nesse caso, a raid espera alguns minutos por uma reconexão antes de encerrar. Investigação desta sessão confirmou que o jogo hoje trata "fechar normalmente" e "cair de rede silenciosamente" como dois casos diferentes, e só o segundo ganha a espera — mesmo "fechar sem extrair" sendo, na prática, o jeito mais comum de alguém querer voltar pra raid depois.

## Comportamento atual

- Hoje existem dois caminhos distintos quando o único jogador humano de uma raid Headless se desconecta:
  - **Se a desconexão foi "educada"** (o jogo conseguiu avisar que estava saindo antes de fechar — o que acontece na grande maioria dos fechamentos normais do jogo, extraindo ou não): a raid é encerrada **imediatamente**, sem nenhuma espera.
  - **Se a desconexão foi "silenciosa"** (a conexão simplesmente parou de responder, sem aviso — típico de queda de energia, cabo de rede arrancado, processo morto à força antes de conseguir avisar, ou crash real): a raid espera **5 minutos** por uma reconexão antes de encerrar.
- O problema: fechar o jogo sem extrair (a forma mais comum de "eu quero sair rápido e volto depois") quase sempre cai no primeiro caminho — o jogo tem tempo de avisar que está saindo antes do processo realmente morrer — então a raid é destruída na hora, igual a uma saída intencional e definitiva.
- Resultado prático: o jogador fecha o jogo achando que pode voltar, e quando tenta reconectar, a raid já não existe mais.
- **Confirmado nesta revisão:** hoje, "extrair de verdade" e "fechar o jogo sem extrair" caem exatamente no mesmo caminho ("educado"/imediato) descrito acima — a decisão de desconexão de rede, isolada, não distingue os dois casos. Existe, porém, um sinal de aplicação já presente no mod, separado da camada de rede: quando um jogador extrai de verdade, o próprio jogo marca esse jogador numa lista própria de "quem já extraiu" antes mesmo da conexão cair. Esse sinal hoje simplesmente não é consultado na hora de decidir se a raid espera por reconexão ou não — é um candidato forte pra resolver a ambiguidade, a ser avaliado na spec técnica (ver Referências).

## Comportamento desejado

- Fechar o jogo sem ter extraído, estando sozinho numa raid Headless, deve dar a mesma chance de reconexão que uma queda de rede real já dá hoje — a raid não deve ser destruída instantaneamente só porque o jogo conseguiu avisar educadamente que estava saindo.
- Extrair de verdade (sair da raid pelo caminho intencional de extração) deve continuar encerrando a raid imediatamente, sem nenhum atraso artificial — esse comportamento já está correto e não pode regredir.
- A forma exata de distinguir "saiu de propósito e não vai voltar" de "fechou o jogo mas pode querer voltar" é uma decisão técnica a ser resolvida na spec técnica — não necessariamente é "todo fechamento sem extrair ganha a espera", pode haver uma forma mais precisa de capturar a intenção real do jogador.

## Critérios de aceite

- [ ] Jogador sozinho numa raid Headless fecha o jogo (ex.: botão de fechar a janela) sem ter extraído — a raid continua existindo e aceitando reconexão por, no mínimo, a mesma duração da janela que já existe hoje pra queda de rede real, em vez de desaparecer instantaneamente.
- [ ] Jogador reconecta dentro dessa janela de espera — volta pra mesma raid normalmente, sem perder progresso nem itens.
- [ ] Jogador extrai de verdade da raid (saída intencional) — a raid continua encerrando imediatamente, sem nenhum atraso novo.
- [ ] Jogador sozinho sofre uma queda de rede real e silenciosa (sem o jogo conseguir avisar) — o comportamento de espera por reconexão que já existe hoje continua funcionando igual, sem regressão.
- [ ] Se a janela de espera por reconexão expira sem que ninguém volte, a raid encerra normalmente — igual já acontece hoje no caso de queda de rede real.
- [ ] **Fika/multiplayer:** a janela de espera se aplica sempre que o Headless fica sem nenhum jogador humano conectado, independente de quantos jogadores diferentes já passaram por aquela raid antes — não é um comportamento exclusivo de "só o anfitrião original pode salvar a raid".
- [ ] **Estado entre raids:** N/A — confirmado nesta revisão que a estrutura que guarda o estado de conexão/desconexão do Headless é recriada do zero a cada nova raid (não é um estado compartilhado que sobrevive de uma raid pra outra), então não há risco de uma janela de espera "vazando" ou contaminando a raid seguinte. Este item trata exclusivamente do ciclo de vida de encerramento de UMA raid Headless específica.

## Corner cases

- [ ] O Headless está hospedando mais de um jogador humano, e um deles fecha o jogo sem extrair — como ainda existe outro jogador conectado, a raid não deve encerrar nem entrar em nenhuma janela de espera; esse comportamento já está correto hoje e não pode regredir.
- [ ] Jogador fecha o jogo sem extrair; durante a janela de espera, um jogador **diferente** (não o mesmo que saiu) entra na raid — a raid deve continuar normalmente, sem exigir que seja especificamente o jogador original quem volte.
- [ ] O jogo realmente crasha ou o processo é morto à força antes de conseguir avisar que está saindo — esse já é o caminho que hoje recebe a janela de espera; este item não deve alterar esse comportamento, só estender a mesma proteção pro caso de fechamento "educado" sem extração.
- [ ] Jogador fecha o jogo sem extrair, a janela de espera é concedida, mas ele reconecta no último instante, quase no limite do tempo — a reconexão deve ser aceita normalmente, sem corrida entre "o tempo expirou" e "o jogador voltou" destruindo a raid por uma diferença de milissegundos.
- [ ] Jogador extrai da raid e, segundos depois, tenta entrar de novo (não é o cenário deste item, mas precisa continuar funcionando) — a raid já deve ter sido destruída pelo caminho de extração normal, sem nenhuma janela de espera indevida atrasando esse encerramento.
- [ ] O sinal de "este jogador já extraiu de verdade" (ver nota em Comportamento atual) e a queda de conexão em si não chegam necessariamente juntos — a solução não pode depender de uma ordem de chegada que nem sempre se garante; precisa se comportar de forma segura mesmo se, por algum motivo, esse sinal ainda não tiver chegado no exato instante em que a desconexão é processada.
- [ ] Dar a mesma janela de espera pra "fechou sem extrair" (cenário muito mais comum no dia a dia do que queda de rede real) significa que o Headless passa a manter a raid (e a simulação de bots) ativa por mais tempo, com muito mais frequência, mesmo quando na prática ninguém vai voltar — a spec técnica precisa reconhecer esse custo de recurso do servidor e decidir se é aceitável como está ou se precisa de algum limite adicional.

## Fora de escopo

- [ ] A definir

## Referências

- Investigação realizada nesta sessão (relato real do usuário: fechou o jogo sem extrair, sozinho num Headless, e a raid desapareceu sem chance de reconectar) — rastreamento completo do mecanismo de desconexão/encerramento do Headless do `modded-V4`, incluindo a distinção entre desconexão "educada" (via aviso de rede antes de fechar) e "silenciosa" (sem aviso), e a janela de 5 minutos de espera que hoje só se aplica ao segundo caso.
- Relacionado, mas sem overlap de mecanismo, com os itens 009 (reconexão com ressincronização de corpo) e 016 (desync de inventário ao invadir raid em andamento) — aqueles tratam do que acontece **depois** que alguém reconecta; este item é sobre **se a raid ainda existe** pra reconectar.
- Confirmado nesta revisão: existe, já implementado no mod, um sinal de rede separado que marca explicitamente quando um jogador extrai de verdade (enviado e registrado numa lista própria de "quem já extraiu" antes da conexão cair) — candidato forte pra servir de critério de distinção na spec técnica, em vez de depender só do motivo de desconexão de rede (que hoje é idêntico nos dois casos).
- Confirmado nesta revisão: a estrutura que guarda o estado de conexão/desconexão do Headless (incluindo o timestamp usado pra decidir a janela de espera) é recriada do zero a cada raid nova — não é um objeto único reaproveitado entre raids.

## Histórico

| Data | Evento |
|---|---|
| 2026-10-15 | Item criado via `/add-backlog-item`, a partir de relato real do usuário nesta sessão e investigação completa do mecanismo de desconexão do Headless |
| 2026-10-15 | Revisão `/review-spec` — 1 erro lógico corrigido (extração e fechamento sem extrair hoje caem no mesmo caminho de rede; achado um sinal de aplicação já existente que distingue os dois) + 1 critério reescrito para verificabilidade + 2 corner cases adicionados (ordem de chegada do sinal de extração vs. desconexão; custo de recurso do servidor ao estender a janela pro caso mais comum) + justificativa de "Estado entre raids" reforçada com confirmação de que o estado é recriado por raid |
