# 026 — Proteção temporária (godmode) ao spawnar invadindo raid

**Mod:** FIKA
**Status:** Backlog
**Criado:** 2026-10-14

## Visão geral

Ao invadir uma raid já em andamento (item 010), **reconectar depois de cair da raid** (item 009), **ou simplesmente começar a raid do jeito normal (spawn inicial, qualquer jogador)**, o jogador passa por alguns segundos de carregamento do próprio personagem (modelo, animações, etc.) antes de estar totalmente operacional. Durante essa janela, ele fica visível e vulnerável a qualquer bot próximo do ponto de spawn/reposicionamento, podendo morrer antes de sequer conseguir reagir ou se orientar. A proposta é dar uma proteção temporária contra dano logo após QUALQUER um desses três momentos de spawn, que se desliga automaticamente assim que o jogador começa a jogar de verdade (anda), dando uma pequena margem extra depois disso pra terminar de reagir.

Existe também um risco real de conflito com outros mods instalados que mexem no mesmo mecanismo nativo de invulnerabilidade (ver corner case dedicado) — a spec técnica precisa de um desenho cuidadoso pra não brigar com eles.

## Comportamento atual

- Jogador que invade, reconecta depois de cair, ou simplesmente spawna no início normal da raid, reaparece exposto, sem nenhuma proteção especial, podendo sofrer dano/morrer imediatamente por bots próximos, mesmo antes do carregamento do personagem terminar.
- Não existe hoje nenhum mecanismo de carência/proteção pós-spawn em nenhum desses três momentos.
- Outros mods já instalados (ex.: sistema de godmode manual, sistema de revivificação, sistema de proteção de respawn de outro mod) mexem nesse mesmo mecanismo nativo de invulnerabilidade de forma isolada, sem conhecimento uns dos outros — já existe hoje um risco latente (independente deste item) de um desligar o outro sem querer se usados ao mesmo tempo.

## Comportamento desejado

- Ao spawnar invadindo uma raid, reconectar depois de cair, ou spawnar no início normal da raid, o jogador fica temporariamente imune a dano enquanto o personagem ainda não se deslocou de posição nenhuma vez — critério é especificamente deslocamento (andar/correr), não qualquer ação (câmera, mira, agachar no lugar, troca de arma não contam).
- Essa proteção **não tem teto de tempo**: enquanto o personagem não se deslocar nem uma vez, a proteção continua ativa indefinidamente, mesmo que o carregamento trave por bug — decisão deliberada de nunca deixar o jogador exposto durante essa janela, por mais longa que ela acabe sendo num caso anômalo (o jogador decide se espera ou fecha o jogo).
- Assim que o primeiro deslocamento de posição acontece, a proteção continua ativa por mais um período curto (alvo: 5 segundos), contado de forma contínua a partir desse momento — não reinicia se o jogador parar de se mover de novo no meio da janela — e então se desliga automaticamente. Esse é o único teto de tempo que existe: começa a contar só depois do primeiro deslocamento, nunca antes.

## Critérios de aceite

- [ ] Jogador que acabou de invadir uma raid, reconectar depois de cair, ou spawnar no início normal da raid, não sofre dano enquanto o personagem ainda não se deslocou de posição nenhuma vez — mesmo que esse período se estenda bastante (ex.: carregamento anormalmente lento).
- [ ] Assim que o personagem se desloca de posição pela primeira vez, a proteção continua ativa por aproximadamente 5 segundos contínuos (sem reiniciar a contagem por paradas intermediárias) e então se desliga.
- [ ] Depois da proteção se desligar, o jogador volta a sofrer dano normalmente, como qualquer outro jogador da raid.
- [ ] A proteção se aplica igualmente aos três momentos de spawn (invasão, reconexão, início normal de raid) — nenhum dos três fica de fora.
- [ ] Encerrar esta proteção **nunca desliga à força** uma invulnerabilidade de outro sistema/mod que esteja ativa no mesmo jogador no momento — se o valor nativo de dano não for mais o que esta proteção gravou, ela não sobrescreve, só registra um aviso (ver corner case dedicado).
- [ ] **Fika/multiplayer:** a proteção é local ao jogador que spawnou/invadiu/reconectou (não afeta nem é afetada por outros jogadores); bots próximos continuam reagindo normalmente a ele (podem mirar/atirar), só o dano em si é anulado enquanto a proteção está ativa.
- [ ] **Estado entre raids:** N/A — a proteção é criada e encerrada inteiramente dentro de uma única raid, sem nenhum estado herdado de raids anteriores nem persistido entre elas.

## Corner cases

- [ ] Jogador morre ou é desconectado enquanto a proteção ainda está ativa (antes de se mover, ou durante os 5 segundos após o primeiro movimento) — a proteção precisa ser desfeita corretamente, sem deixar nenhum estado residual.
- [ ] **Decisão confirmada (investigação técnica):** a imunidade concedida é **total** — bloqueia qualquer tipo de dano (bala, queda, fome, sede) enquanto ativa, não só dano de combate. É o mesmo mecanismo nativo já usado pelos outros mods instalados (MegaMod, PlayerLives, TRL-PvpMode); bloquear só dano de combate exigiria reescrever a lógica de dano do zero, fora de escopo. Risco aceito: a janela normal é curta, fome/sede/queda dificilmente matariam nesse intervalo de qualquer forma.
- [ ] Jogador extrai da raid enquanto a proteção ainda está ativa — mesmo requisito do item anterior: encerrar a proteção de forma limpa.
- [ ] Jogador fica parado por muito tempo (de propósito, por AFK, ou por um bug de carregamento que nunca termina) — **decisão deliberada:** não existe teto de tempo máximo independente de movimento. A proteção fica ativa enquanto o personagem não se deslocar nem uma vez, por mais tempo que isso leve — prioridade explícita é nunca deixar o jogador exposto nessa janela, mesmo à custa de, num cenário anômalo, ficar protegido por mais tempo que o usual. O jogador tem controle próprio pra sair da situação (fechar o jogo) se achar que travou.
- [ ] "O personagem se moveu", pra fins desta spec, significa especificamente **deslocamento de posição** (andar/correr) — girar câmera, agachar/levantar no lugar, mirar ou trocar de arma **não** contam como o gatilho que inicia a contagem de 5 segundos.
- [ ] Jogador **reconecta** depois de cair da raid — esta proteção **também se aplica** nesse fluxo (item 009), não só na invasão nova (item 010); os dois fluxos usam o mesmo gatilho (primeiro deslocamento de posição) e a mesma janela de 5 segundos depois.
- [ ] A raid termina (todo mundo extrai/host encerra) enquanto a proteção de algum jogador ainda está ativa — não pode deixar nenhum estado pendente que afete a próxima raid.
- [ ] Jogador aperta uma tecla de movimento, mas o personagem ainda não se desloca em resposta (carregamento ainda não terminou o suficiente) — isso **não** inicia a contagem; só o deslocamento de posição de fato conta, não a tentativa de comando.
- [ ] Depois que a contagem de 5 segundos começa (primeiro deslocamento real confirmado), ela **não reinicia** mesmo que o jogador pare de se mover de novo no meio da janela — conta até o fim de forma contínua, uma única vez por spawn/reconexão.
- [ ] **Conflito com outros mods que mexem no mesmo mecanismo de invulnerabilidade** (confirmado nesta sessão: existem pelo menos 3 outros sistemas instalados que fazem isso — um godmode manual, um sistema de revivificação, e um sistema de proteção de respawn de outro mod nosso) — cada um guarda/restaura o estado de dano à própria maneira, sem saber dos outros. Se dois desses sistemas (incluindo o desta spec) estiverem ativos no mesmo jogador ao mesmo tempo, o que terminar primeiro pode desligar à força a proteção do outro por engano. Esta spec não pode resolver os outros mods, mas a própria implementação precisa, no mínimo: (a) capturar o estado "de antes" só no instante exato de ativar (nunca uma vez só, no início da raid), e (b) ao desligar, só restaurar se o estado atual ainda for exatamente o que esta proteção gravou — se mudou, não sobrescrever, só avisar em log.
- [ ] Spawn inicial de raid (não invasão/reconexão) com **vários jogadores ao mesmo tempo** (ex.: todo o esquadrão começando junto) — cada jogador tem sua própria proteção independente, sem interferir na dos outros nem gerar custo perceptível por rodar várias ao mesmo tempo.

## Fora de escopo

- [ ] A definir

## Referências

- Proposta do usuário, motivada pela vulnerabilidade observada no carregamento pós-invasão (item 010).
- Usuário apontou `mods/MegaMod` como referência de como aplicar invulnerabilidade temporária a um jogador — a spec técnica deve investigar essa implementação como ponto de partida (mecanismo exato é decisão de spec técnica, não desta spec funcional).
- Relacionado ao item 010 (Join In Progress / Invasão) e ao item 025 (ponto de spawn do invasor) — os dois mexem no momento de spawn do invasor; a spec técnica de qualquer um dos dois deve considerar a ordem de aplicação em relação ao outro.
- Relacionado também ao item 009 (reconexão) — decisão do usuário ampliou o escopo desta proteção pra cobrir também o momento de reconectar depois de cair da raid, não só a invasão nova. A spec técnica precisa identificar o ponto de reposicionamento usado pelo item 009 (`ForceTeleport`, por nome já conhecido de sessões anteriores) como o segundo gatilho de ativação da proteção, além do spawn de invasão do item 010.
- Escopo ampliado nesta sessão (2026-10-14) pra incluir também o spawn inicial normal de qualquer jogador (terceiro gatilho), a pedido do usuário.
- **Risco de conflito entre mods confirmado por investigação de código nesta sessão.** Mods que também escrevem no mesmo mecanismo nativo de invulnerabilidade usado nesta spec (nomes e paths devem ser reconferidos pela spec técnica, já que podem mudar):
  - Um mod de godmode manual (toggle por configuração) que captura o "valor normal" uma única vez, no início da raid — se esse momento coincidir com esta proteção já estar ativa, ele grava o valor errado como "normal".
  - Um mod de sistema de vidas/revivificação, que já usa um dicionário por jogador pra capturar o valor certo no instante de cada ativação — padrão mais seguro, mas ainda vulnerável a ativações sobrepostas de dois sistemas diferentes no mesmo jogador.
  - Um mod de respawn em modo PvP (nosso, mesmo ecossistema) com temporizador fixo (não por movimento) que sempre restaura pro valor "padrão" hardcoded — mesma classe de risco do godmode manual.
  - Um mod de realismo que só **lê** esse valor (sem escrever) pra decidir se pula lógica própria — sem risco de escrita, mas mais um sistema que assume que só existe um "dono" desse mecanismo.
  A spec técnica precisa decidir o nível de defesa adequado (capturar só no instante de ativação + não restaurar às cegas se o valor mudou no meio do caminho, no mínimo) sem tentar resolver os outros mods.

## Histórico

| Data | Evento |
|---|---|
| 2026-10-14 | Item criado via `/add-backlog-item`, a partir de proposta do usuário |
| 2026-10-14 | Revisão `/review-spec` — 3 gaps marcados pra decisão humana (teto máximo absoluto desde o spawn; definição exata de "movimento" pra fins do gatilho; se reconexão também ganha a proteção ou fica fora de escopo) |
| 2026-10-14 | Decisões do usuário aplicadas: (1) sem teto de tempo máximo independente de movimento — proteção fica ativa indefinidamente até o primeiro deslocamento, mesmo em cenário de bug; (2) "movimento" = só deslocamento de posição, câmera/postura/mira/troca de arma não contam; (3) proteção se estende também à reconexão (item 009), não só à invasão nova (item 010) — escopo da spec ampliado |
| 2026-10-14 | Escopo ampliado pra cobrir também o spawn inicial normal de qualquer jogador (terceiro gatilho) + adicionado corner case/critério de aceite sobre risco de conflito com outros mods que mexem no mesmo mecanismo de invulnerabilidade (confirmado por investigação de código: 3 mods diferentes escrevem nesse mecanismo hoje, sem coordenação entre si) |
| 2026-10-14 | Spec técnica revelou que o mecanismo nativo (`SetDamageCoeff`) bloqueia QUALQUER dano (não só combate) — corner case sobre fome/sede/queda revisado: usuário confirmou imunidade total (mesmo padrão dos outros mods já instalados), já que filtrar por tipo de dano exigiria reescrever a lógica de dano do zero |
