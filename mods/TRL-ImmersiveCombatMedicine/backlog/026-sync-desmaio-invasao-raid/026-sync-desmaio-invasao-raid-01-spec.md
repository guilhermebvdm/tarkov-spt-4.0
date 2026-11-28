# 026 — Estado de desmaio/aggro de jogador remoto não sincroniza pra quem invade a raid em andamento

**Mod:** TRL-ImmersiveCombatMedicine
**Target:** `modded-V4`
**Status:** Backlog
**Criado:** 2026-09-24

## Visão geral

O sistema de trauma do mod tem um mecanismo (parte do subsistema mais antigo, herdado de antes da reformulação "Trauma 2.0") que rastreia se um jogador remoto está desmaiado e ajusta comportamento local (pose, mira, stamina, agressividade de bots contra ele, falas de dor) com base nesse estado. Esse estado é atualizado só no momento exato da transição (jogador desmaiou / jogador acordou), via um pacote de rede único (`TraumaFaintPacketV2`) — não existe reenvio nem consulta de "estado atual" quando um jogador novo entra na raid. Um jogador que invade uma raid já em andamento, enquanto outro jogador já está desmaiado, nunca recebe o pacote daquela transição (foi mandado antes dele existir na raid) — o resultado é que o invasor fica com informação desatualizada sobre aquele jogador até a próxima transição de estado dele (ele acordar, por exemplo).

Importante: o sistema novo de trauma (Trauma 2.0) já é resistente a esse problema — ele reage a evento de entrada de jogador na raid (`GameWorld.OnPersonAdd` e sweep inicial de `RegisteredPlayers`) e reconsulta o estado de saúde diretamente, cobrindo corretamente quem entra depois. O revive (reanimação de coma) também já é seguro, por depender do mecanismo nativo do FIKA. O problema descrito aqui é isolado ao mecanismo mais antigo de desmaio/aggro que ainda convive com o sistema novo.

## Comportamento atual

- Quando um jogador desmaia ou acorda, o mod avisa os outros jogadores da raid uma única vez, via um pacote de transição `TraumaFaintPacketV2`.
- Não existe nenhum mecanismo de "jogador novo conectou, me diga o estado atual de desmaio de todo mundo" nem re-anúncio — o estado só é conhecido por quem já estava presente no momento exato da transição.
- Um jogador que invade a raid enquanto outro já está desmaiado não recebe nenhuma informação sobre isso — seu processo trata aquele jogador como se não estivesse desmaiado, até a próxima transição real (ele acordar) atualizar essa informação.
- Isso pode causar comportamento incorreto do lado de quem invadiu: por exemplo, tocar uma fala de dor de um jogador que já está desmaiado, manter um "espelho" desatualizado de pose/mira daquele jogador ou, se o invasor for host de bots locais, bots poderem mirar indevidamente no desmaiado.

## Comportamento desejado

- Um jogador que invade uma raid já em andamento e vê outro jogador que já está desmaiado (segundo esse mecanismo mais antigo) precisa reconhecer esse estado corretamente desde o momento em que se conecta, sem depender da próxima transição real daquele jogador.
- A sincronização de entrada tardia deve transmitir a **duração remanescente** do desmaio (tempo restante até o deadline original), e não a duração cheia configurada, para que o jogador invasor veja o desmaiado acordar em sincronia com os demais peers.

## Critérios de aceite

- [ ] Jogador A está desmaiado (segundo o mecanismo de desmaio/aggro legado) quando o Jogador B invade a raid em andamento — B reconhece esse estado (`TraumaState.FaintedPlayerIds` e `TraumaState.BlackoutTimers`) assim que seu cliente registra os jogadores da raid, sem esperar A acordar ou desmaiar de novo.
- [ ] O tempo de desmaio atribuído no cliente do invasor B respeita a duração remanescente real do desmaio de A (`deadline - now`), evitando que A acorde no host/próprio cliente enquanto B ainda o enxerga desmaiado por tempo extra.
- [ ] Comportamentos que dependem desse estado (falas de dor silenciadas, espelho local de pose deitado/mira abaixada) funcionam corretamente pro jogador que invadiu, a partir do momento em que ele reconhece o estado.
- [ ] Se um bot estiver desmaiado no host no momento da invasão de B, o estado do bot desmaiado também é sincronizado para B.
- [ ] Jogadores que já estavam na raid desde o início continuam funcionando exatamente como hoje — a correção não pode regredir o caso já validado nem disparar loops de reenvio de pacotes.
- [ ] A correção não deve interferir no sistema novo de trauma (Trauma 2.0) nem no fluxo de revive via FIKA, que já funcionam corretamente pra entrada tardia.
- [ ] **Fika/multiplayer:** o comportamento correto se aplica independente de quantos jogadores invadem a raid depois do início, e independente de quantos jogadores/bots diferentes estão desmaiados simultaneamente.
- [ ] **Estado entre raids:** todo estado, cache ou subscrição adicionados para gerenciar a sincronização tardia deve ser limpo no fim da raid (`TraumaState.ResetAll()` / cleanup de raid), sem reter instâncias de `Player` ou timers órfãos entre sessões (AP-01/AP-04).

## Corner cases

- [ ] Jogador A acorda exatamente no instante em que o Jogador B está entrando na raid (corrida entre o pacote de "acordou" e a entrada de B) — B não deve ficar com um estado travado de "A está desmaiado" que nunca é corrigido (se `deadline <= now`, nenhum estado ativo deve ser criado em B).
- [ ] Múltiplos jogadores e/ou bots desmaiados simultaneamente no momento em que um novo jogador invade — o novo jogador precisa reconhecer o estado correto de cada um deles individualmente.
- [ ] Jogador que invade e o jogador que ele acha que está desmaiado, na verdade, já morreu (transição pra estado de coma/morte via FIKA) — o estado do mecanismo legado não deve reanimar ou sobrescrever o estado de morte/destruição do personagem.
- [ ] Invasor entra durante o período de graça pós-desmaio (5s de grace period): o jogador acordou recentemente e está imune a aggro; o invasor não deve registrar o jogador como desmaiado ativo se o desmaio já encerrou.
- [ ] Queda ou desconexão do invasor B durante o handshake de entrada: não deve causar vazamento de callbacks ou exceções não tratadas na fila de rede (AP-11).

## Fora de escopo

- Reestruturar o pipeline de desmaio do Trauma 2.0 ou reescrever a máquina de estados contínua (itens 002/007/008).
- Alterar mecânicas de cura, bandagem ou cirurgia (`BandAidController`, `EmergencyDrop`, itens 023-025).
- Alterar o fluxo de reanimação com desfibrilador do FIKA nativo (`FikaRevivePatch.cs`).
- Criar novos pacotes de rede se o `TraumaFaintPacketV2` existente for suficiente com re-emissão de estado pontual (respeitando compatibilidade wire format AP-11).

## Referências

- Investigação técnica realizada em auditoria de compatibilidade com o item 010 do backlog do FIKA (Join In Progress / Invasão) — mecanismo identificado: o mecanismo legado de desmaio/aggro só atualiza estado de jogador remoto via pacote de transição único, sem hook de "jogador entrou" que reenvie o estado atual (diferente do sistema novo de Trauma 2.0, que já assina esse tipo de evento corretamente).
- Mesma classe de problema identificada e corrigida no item 014 do backlog do FIKA (bots nunca reconheciam jogador invasor como inimigo, por causa de uma checagem pontual cedo demais que falhava silenciosamente pra quem chegava depois) — nesse caso, o efeito é majoritariamente cosmético (falas de dor, espelho de pose), não uma falha crítica de jogabilidade.
- O sistema novo de Trauma 2.0 (itens 001-022 deste mesmo backlog) já resolve esse tipo de problema via `GameWorld.OnPersonAdd` e sweep inicial em `ActivateTracking` e serve de referência de padrão arquitetural.
- Arquitetura de rede do FIKA e manuseio de pacotes: [docs/technical/fika-packet-desync-prevention-plan.md](../../../docs/technical/fika-packet-desync-prevention-plan.md).

## Histórico

| Data | Evento |
|---|---|
| 2026-09-24 | Item criado via `/add-backlog-item`, a partir de auditoria de compatibilidade com a feature de invasão de raid em andamento do FIKA (item 010) |
| 2026-09-24 | Revisão `/review-spec` — especificação da duração remanescente, autoridade de bots/jogadores, 3 corner cases adicionados e fora de escopo formalizado |
