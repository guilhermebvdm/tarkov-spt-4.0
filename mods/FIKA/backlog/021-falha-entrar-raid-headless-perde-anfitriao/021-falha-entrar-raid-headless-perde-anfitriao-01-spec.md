# 021 — Falha ao entrar em raid headless recém-criada perde status de anfitrião

**Mod:** FIKA
**Status:** Backlog
**Criado:** 2026-09-26

## Visão geral

Ao criar uma raid usando um servidor headless, existe uma janela de tempo em que o cliente do jogador tenta se conectar automaticamente à raid antes dela estar totalmente pronta pro lado dele. Quando isso acontece, a conexão falha com uma mensagem de erro técnica e confusa, em vez de uma mensagem clara. Reconectar manualmente contorna a falha de conexão em si, mas o jogador deixa de ser reconhecido como o "anfitrião" da própria raid que ele criou — o botão de iniciar/entrar na raid como anfitrião não aparece mais pra ele depois disso.

## Comportamento atual

1. Jogador aciona a criação de uma raid via headless.
2. O headless carrega a raid normalmente, sem problema.
3. Em paralelo, o cliente do jogador tenta se conectar automaticamente a essa raid recém-criada.
4. Se essa tentativa automática acontecer cedo demais (antes do cliente ter o identificador real da raid), a conexão falha com uma mensagem de erro técnica ilegível pra qualquer jogador (referência a exceção de biblioteca interna, não uma frase compreensível).
5. O jogador consegue reconectar manualmente com sucesso (a raid em si não é perdida).
6. Porém, depois de reconectar, o jogador **não vê mais o botão de "iniciar raid"** que normalmente aparece pra quem é o anfitrião/criador daquela partida — ele perde esse reconhecimento mesmo continuando a ser, de fato, quem criou a raid.

## Comportamento desejado

1. Se o cliente tentar se conectar automaticamente cedo demais, o jogo deve **aguardar/tentar novamente até ter os dados reais da raid**, em vez de falhar com um erro técnico na primeira tentativa.
2. Se, mesmo assim, a primeira tentativa de conexão falhar por qualquer motivo, o jogador **deve continuar sendo reconhecido como o anfitrião/criador** daquela raid — o botão de iniciar/entrar como anfitrião deve continuar disponível, sem precisar de nenhuma ação extra além de reconectar.
3. Caso apareça alguma mensagem de erro pro jogador nesse fluxo, ela deve ser compreensível (algo como "a raid ainda está carregando, tentando de novo" ou similar), nunca uma mensagem técnica de exceção interna.

## Critérios de aceite

- [ ] Criar uma raid via headless e a conexão automática nunca deve falhar por causa da raid ainda estar sendo preparada — o cliente aguarda/repete até os dados reais estarem disponíveis.
- [ ] Se a conexão automática falhar por qualquer outro motivo (rede instável, etc.), a mensagem mostrada ao jogador é compreensível, sem termos técnicos de exceção interna.
- [ ] Depois de uma falha de conexão automática (de qualquer causa) seguida de reconexão manual, o botão de iniciar/entrar como anfitrião continua disponível pro jogador que criou a raid.
- [ ] Criar uma raid via headless, deixar a conexão automática funcionar normalmente (caminho feliz, sem falha), e confirmar que o status de anfitrião nunca foi afetado (comportamento de referência, não deve regredir).
- [ ] **Fika/multiplayer:** o comportamento vale especificamente para o jogador que **criou** a raid via headless (o "anfitrião"/requisitante) — outros jogadores entrando depois não são afetados por esse fluxo específico.
- [ ] **Estado entre raids:** N/A — o problema é isolado ao momento de criação/entrada numa única raid; não há persistência de estado entre raids diferentes envolvida.

## Corner cases

- [ ] Jogador cancela a criação da raid (ou fecha o jogo) durante a janela de espera/repetição da conexão automática — não deve travar o jogo esperando indefinidamente nem gerar erro ao sair.
- [ ] Jogador tenta entrar manualmente na raid (por conta própria) enquanto a tentativa automática ainda está em andamento — as duas tentativas não devem conflitar nem duplicar o efeito colateral de perda de status de anfitrião.
- [ ] A raid headless nunca fica pronta (falha real de criação, não só demora) — o cliente não deve ficar tentando pra sempre; precisa de um limite razoável antes de desistir com uma mensagem clara.
- [ ] Jogador reconecta múltiplas vezes seguidas (não só uma) após a falha inicial — o status de anfitrião deve se manter estável em todas as tentativas, não só na primeira.

## Fora de escopo

- [ ] A definir

## Referências

- Relato original do usuário nesta sessão, incluindo o texto completo do erro técnico observado no console.
- Investigação preliminar (não confirmada em profundidade) apontando para o momento de conexão automática pós-criação via headless como o gatilho mais provável — a ser validado na spec técnica.

## Histórico

| Data | Evento |
|---|---|
| 2026-09-26 | Item criado via `/add-backlog-item`, a partir de relato direto do usuário nesta sessão |
