# 002 — Dono da postura e teclas

**Mod:** TRL-Handling
**Status:** Backlog
**Criado:** 2026-12-14

## Visão geral

O TRL-Handling passa a guardar a postura da arma do jogador local (Stance 0 a 3) num lugar só. Teclas, roda do mouse e as travas do jogo (deitar, apoiar a arma, bipé, arma fixa do cenário, escada) **pedem** a troca com um motivo, e o dono decide pela prioridade do motivo. Quem precisa saber da troca (o motor de pose do H-003, a rede do H-007, o CustomClasses e mods futuros) assina o evento de troca. Este item não mexe na pose da arma: a postura existe como estado e aparece no log; a arma só se move com o H-003. Cobre ST-01 a ST-05, HS-01, PL-09 e PM-07 da [reanálise](../../docs/01-reanalise-e-arquitetura.md) (§4.1, §4.2, §4.4, §4.5; princípios §5.1 itens 2, 3 e 7).

## Comportamento atual

- O TRL-Handling 0.2.0 tem só a base (H-001) e a parte de servidor (H-034); não tem postura.
- O StancesAndMobility guarda a postura num campo estático (`SAM/StanceManager.cs:27-46`) e, **a cada quadro, inclusive no menu**, lê teclas e roda do mouse e confere deitar, apoio, bipé, arma fixa e escada; a escada é procurada pelo nome do componente a cada quadro (`:127-256`, escada em `:160`). Essa rotina mediu 0,50 ms por quadro no item 024 antigo.
- A guarda de mãos (`SAM/HandsStateGuard.cs:13-48`) tem um ramo de remédio e comida que nunca é verdadeiro, porque já exige arma de fogo antes.
- Comportamento do StancesAndMobility que o Guilherme usa e que este item **mantém**: roda do mouse com a tecla modificadora (padrão Alt esquerdo) em modo Linear; teclas dedicadas por postura com toggle de volta à Stance 0; tecla de ciclo; travas que forçam a Stance 0; teclas ignoradas mirando e deitado; começar a raid em Low Ready (Stance 2); bloquear o apoio ativo nas Stances 1 a 3 sem mirar (item 015); a roda com o modificador não muda a velocidade de andar do jogo.

## Comportamento desejado

**Um dono, pedidos com motivo.** A postura do jogador local fica num lugar só, dentro da sessão (raid ou hideout) e descartada no fim dela. Toda troca é um pedido com um destes motivos, do mais forte para o mais fraco:

| Prioridade | Motivo | Quem pede | Neste item |
|---|---|---|---|
| 0 | **Desligar** | a mecânica desliga (F12, chave geral, fim da sessão): vai à Stance 0, sem recusa possível | sim |
| 1 | **Trava** | deitar, apoio ativo, bipé, arma fixa do cenário, escada | sim |
| 2 | Ação | checagem, recarga (H-008) | reservado |
| 3 | Tiro | primeiro tiro a partir de postura (H-008) | reservado |
| 4 | Tecla | teclas dedicadas, tecla de ciclo, roda do mouse | sim |
| 5 | Início | postura inicial da raid | sim |

Enquanto uma trava está ativa, a postura fica na Stance 0 e todo pedido de prioridade menor é recusado (fica no log de depuração). Quando a trava termina, a postura continua na Stance 0, como hoje.

**Teclas** (lidas por quadro, porque a Unity não avisa tecla; só a leitura da tecla roda por quadro):
- teclas dedicadas Stance 0 a 3: vai para a postura; apertar a da postura atual volta à Stance 0 (a da Stance 0 não faz nada se já está nela);
- tecla de ciclo: próxima postura do ciclo, pulando as desligadas no ciclo; a Stance 0 entra no ciclo só se a chave dela estiver ligada;
- roda do mouse com a tecla modificadora segurada, intervalo mínimo de 0,15 s entre trocas:
  - **Linear** (padrão): eixo fixo Stance 1 (topo) ↔ Stance 0 (centro) ↔ Stance 2 (fundo); da Stance 3, para cima vai à 1 e para baixo vai à 2; ignora as chaves de ciclo;
  - **Cycle**: próxima ou anterior do ciclo;
- teclas e roda são ignoradas quando: está mirando; está deitado; não tem arma de fogo nas mãos; está morto; há trava ativa.

**Travas por evento.** Deitar, apoio ativo, bipé, arma fixa e escada são percebidos quando mudam (evento do jogo ou patch no método que muda o estado), não conferidos a cada quadro. A escada vem do mod Climbable Ladders: se ele não está instalado, a trava de escada simplesmente não existe (dependência passiva); se está, o tipo é resolvido uma vez, sem busca pelo nome a cada quadro.

**Postura inicial.** Com `Start In Low Ready` ligada, a primeira vez que a mecânica liga numa raid (não no hideout), a postura vai direto para a Stance 2, com o motivo "início". Se os valores do servidor chegarem tarde, isso acontece quando chegarem. Religar a chave no meio da mesma raid não repete.

**Roda do mouse e velocidade do jogo.** Com a mecânica ligada e a roda de postura ligada, a roda com o modificador segurado não muda a velocidade de andar do jogo, só do jogador local. Com a mecânica desligada, a roda com o modificador volta a fazer o que o jogo faz.

**Apoio ativo bloqueado nas posturas** (PM-07, item 015 antigo): nas Stances 1 a 3, sem mirar e em pé ou agachado, a tecla de apoiar a arma numa superfície não apoia. Na Stance 0, mirando ou deitado, apoia normalmente. O bipé não é afetado.

**Interruptor do jogador.** `Enable Stances` (seção `2. Stances`) liga a mecânica. Desligada (ou com `Enable Mod (Global)` desligada, ou sem os valores do servidor): a postura vai para a Stance 0 com evento de troca, as teclas são ignoradas, o apoio ativo não é bloqueado e a roda volta ao jogo. Vale só para o próprio personagem.

**Evento de troca e ponto público.** Toda troca dispara um evento com a postura anterior, a nova e o motivo, na thread principal. Uma classe pública do TRL-Handling expõe a versão do ponto público, a postura atual (0 quando a mecânica está desligada ou fora da sessão) e o evento. É o ponto que o CustomClasses e mods futuros usam por dependência passiva (§5.1 item 7). Um assinante que lança erro não derruba os outros nem a troca.

**Bônus de uso** ([padrão TRL](../../../../docs/technical/trl-mechanic-usage-registry.md), R5). Resposta do Guilherme às 22:44 de 14/12/2026, por chamada de voz (corrige a das 22:43): "Postura é a base do mod, é o que modifica muito. Então isso entra como bônus."
- `Enable Stances`: **entra no bônus**, com `mechanics[].id` = `posture`.
- `Block Active Mount In Stance`: **fora do bônus**, sem `mechanics[].id`. Motivo (dele): as posturas altas e baixas já não apoiam na parede; a chave só garante o que a postura já faz e não acrescenta dificuldade.

**Termos criados neste item**

**Dono da postura** — o lugar único que guarda a postura do jogador local e decide cada troca.
**Pedido** — a solicitação de troca de postura, com a postura desejada e o motivo.
**Trava** — estado do jogo que obriga a Stance 0 enquanto dura (deitar, apoio ativo, bipé, arma fixa, escada).
**Ponto público** — a classe do TRL-Handling que outros mods leem para saber a postura e assinar a troca.

## Critérios de aceite

- [ ] Com os valores do servidor recebidos e `Enable Stances` ligada, na raid, segurar Alt esquerdo e girar a roda para cima na Stance 0 leva à Stance 1; para baixo, da Stance 1 à 0 e da 0 à 2. Com `Debug Log H-002 (Stance Owner)` ligada, cada troca gera uma linha `[TRL-Handling][H-002]` com a postura anterior, a nova e o motivo.
- [ ] Com uma tecla dedicada configurada (ex.: Stance 3 = F7): apertar leva à Stance 3; apertar de novo volta à Stance 0.
- [ ] Ao deitar, a postura vai para a Stance 0 (linha de log com motivo trava); deitado, teclas e roda não trocam; ao levantar, continua na Stance 0. O mesmo vale para apoio ativo, bipé, arma fixa do cenário e, com o Climbable Ladders instalado, escada.
- [ ] Mirando, teclas e roda não trocam a postura.
- [ ] Com `Start In Low Ready` ligada, a raid começa na Stance 2 (linha de log com motivo início); no hideout não.
- [ ] Na raid, Alt + roda não muda a velocidade de andar com a mecânica ligada; com `Enable Stances` desligada, Alt + roda muda a velocidade como no jogo base.
- [ ] Na Stance 1, 2 ou 3, sem mirar, a tecla de apoiar a arma numa parede não apoia; na Stance 0 apoia. `Block Active Mount In Stance` desligada libera o apoio em qualquer postura.
- [ ] Desligar `Enable Stances` no meio da raid leva a postura à Stance 0 na hora e gera o evento de troca; religar não repete o Low Ready.
- [ ] Sem a parte de servidor, a mecânica fica desligada: teclas ignoradas, Alt + roda muda a velocidade como no jogo base.
- [ ] O custo da entrada (teclas e roda) fica em até 0,01 ms por quadro no cronômetro de custo do H-001, e nenhuma conferência de deitar, apoio, arma fixa ou escada roda a cada quadro.
- [ ] **Fika/multiplayer:** a postura, as travas, o bloqueio do apoio e o bloqueio da velocidade valem só para o jogador local; bots e jogadores observados não passam pelo dono da postura nem têm a velocidade ou o apoio afetados. No headless a mecânica não liga (sem jogador local). Este item não envia nada pela rede (a sincronização é o H-007).
- [ ] **Estado entre raids:** no fim da raid ou do hideout (extração, morte, MIA, sair para o menu) a postura volta à Stance 0 com o evento de troca (motivo desligar) e a postura e as travas são descartadas junto da sessão; a raid seguinte começa do zero (Stance 0 ou Low Ready, conforme a chave), sem trava presa de antes.

## Corner cases

- [ ] Deitar e girar a roda no mesmo quadro: a trava vence; a postura fica na Stance 0.
- [ ] Valores do servidor chegam no meio da raid: a mecânica liga nesse momento e aplica o Low Ready se for a primeira vez na raid.
- [ ] Faca, granada, mãos vazias ou remédio nas mãos: teclas ignoradas; a postura guardada se mantém e vale quando a arma volta às mãos.
- [ ] Morrer com trava ativa (ex.: apoiado): a sessão termina e a trava some com ela.
- [ ] O StancesAndMobility instalado com a roda de postura dele ligada: os dois reagem ao Alt + roda. O guia de convivência ([02-convivencia-stancesandmobility.md](../../docs/02-convivencia-stancesandmobility.md)) manda desligar a roda, as teclas e as posturas do StancesAndMobility; o TRL-Handling não muda o outro mod.
- [ ] Climbable Ladders ausente: nenhuma trava de escada, nenhum erro no log.
- [ ] Tecla dedicada igual à tecla de ciclo ou duas dedicadas iguais: a de menor número vence e a de ciclo não dispara no mesmo quadro.
- [ ] Hideout: teclas, roda, travas e bloqueio do apoio funcionam como na raid; só o Low Ready inicial não se aplica.
- [ ] Um assinante do evento lança erro: o erro vai para o log com `[H-002]` uma vez (com limite de repetição) e a troca segue.

## Fora de escopo

- [ ] Mover a arma: pose, curvas e editor (H-003, H-004, H-005).
- [ ] Enviar a postura aos outros jogadores e reenviar ao mirar (H-007; o ST-04 depende dele).
- [ ] Postura de ação e tiro a partir de postura (H-008); os motivos estão reservados.
- [ ] Corrida tática (H-009), apoio passivo (H-010), stamina de braço (H-025), limite de velocidade por postura (H-026).

## Referências

- [Reanálise e arquitetura](../../docs/01-reanalise-e-arquitetura.md) §4.1, §4.5, §5.1
- [Guia de convivência com o StancesAndMobility](../../docs/02-convivencia-stancesandmobility.md)
- `mods/TRL-StancesAndMobility/modded/StanceManager.cs` (comportamento de referência; código novo, D-1)

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Item criado via `/add-backlog-item` |
| 2026-12-14 | Revisão `/review-spec` — 2 gaps (motivo desligar com evento no fim da sessão; hideout) corrigidos; sem decisão pendente |
| 2026-12-14 | Bônus decidido pelo Guilherme (22:44): `Enable Stances` entra (`posture`); `Block Active Mount In Stance` fica fora |
