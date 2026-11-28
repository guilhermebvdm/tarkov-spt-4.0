# 028 — Reconectar numa raid onde já morreu bugra bots e deixa jogador invisível

**Mod:** FIKA
**Status:** Backlog
**Criado:** 2026-10-18

## Visão geral

Um jogador humano que morre numa raid de headless/host de longa duração pode voltar ao menu principal e reinvadir a MESMA raid (mesmo Raid Code), tentando recuperar os itens do próprio corpo. Esse cenário não é tratado pelo FIKA: o cliente que reconecta carrega referências de inventário da vida anterior que o servidor já reatribuiu ao corpo morto, causando uma cascata de erros de replicação. No caso real reportado, isso deixou o jogador reconectado invisível para os outros, incapaz de ver corpos/loot, e — numa correlação forte mas ainda não 100% confirmada (ver item correspondente no mod ORBIT) — parece ter travado a movimentação de bots pro resto da raid.

## Comportamento atual

1. Jogador humano entra numa raid de headless/host, joga normalmente, morre (`Killed`, registrado no Career Log). Seu personagem vira um corpo lootável; os itens do equipamento dele (rig, armas, bolsas) passam a pertencer a esse corpo.
2. O jogador volta ao menu principal e usa o fluxo de invasão (item 010) pra reentrar na MESMA raid (mesmo Raid Code) — a raid continua rodando porque outros jogadores/headless ainda estão dentro.
3. O cliente reconecta como um `ClientGameController` normal (sem distinção de "já morreu aqui antes"), recebe um novo `NetId` e spawna novamente.
4. **Confirmado em log real** (`LogOutput-kavera.log`, raid código `WULK38`, dois Raid Codes idênticos capturados nas linhas correspondentes às duas entradas):
   - Logo após a reconexão: ~198 ocorrências de `[Error :Fika.Client] OnNewWorldPacketReceived: GameWorld was null!`.
   - Em seguida, múltiplos `[Error :Fika.Client] HandleInventoryPacket::Unable to process descriptor from netId <N>, error: item X is not located at grid Y in item <rig/container da vida anterior>... It's at grid Y in item <rig/container do corpo>`.
   - Numa reconexão subsequente à mesma raid (outro `netId`), 29+ ocorrências de `Could not find item with id: <X>` — os IDs batem exatamente com itens do equipamento da vida anterior (confirmado cruzando com `LogOutput-headless.log`, onde os mesmos IDs aparecem atribuídos ao profile do jogador na primeira entrada).
5. Sintomas relatados pelo jogador afetado e pelos demais na raid: o jogador reconectado ficou invisível para os outros, não conseguia ver corpos nem loot; bots pararam de se mover/ficaram travados pro resto da raid.

## Comportamento desejado

Bloquear a reconexão de um profile que já morreu na raid atual, nos dois caminhos de entrada (Raid Code direto e MatchMaker) e também no servidor — fechando a mesma lacuna de "checagem só na UI" já corrigida para senhas no item 010.

**Decisão resolvida: opção (a) — bloquear** (duas alternativas foram consideradas: (a) bloquear/avisar vs. (b) reconciliar o estado de inventário pra permitir a reconexão de verdade). Investigação de código (ver Referências) confirmou que:
1. O mecanismo já existe e já é a decisão de design vigente do próprio FIKA: `MatchMakerUIScript.cs:927-944` já desabilita o botão de entrada (`button.enabled = false`, tooltip `UI_CANNOT_REJOIN_RAID_DIED`) quando `localPlayerDead` é verdadeiro, usando o sinal `LobbyEntry.Players[profileId]` (dicionário profileId→bool "já morreu nesta raid", já populado pelo backend e já usado de forma confiável por essa tela). Reconciliar (opção b) exigiria inventar um sistema de reconciliação de inventário do zero; bloquear reaproveita 100% de infraestrutura já validada.
2. O BUG é que esse bloqueio só existe no caminho do **MatchMaker** (lista de salas). O caminho de **Raid Code direto** (`MainMenuUIScript.cs`) nunca consulta esse sinal — zero checagem. Esse é quase certamente o caminho que o kavera usou.
3. Mesmo nos dois caminhos de UI, a checagem é só **client-side/cosmética** — o servidor (`FikaServer`) nunca rejeita a conexão de fato. Isso é o MESMO padrão de vulnerabilidade já corrigido no item 010 (senha só validada na UI, nunca na conexão real) — precedente direto para também corrigir aqui.

## Critérios de aceite

- [ ] Jogador que morre e tenta reinvadir a mesma raid pelo **Raid Code direto** (`MainMenuUIScript.cs`) é bloqueado/avisado de forma clara (mesma mensagem/lógica do `UI_CANNOT_REJOIN_RAID_DIED` já usado no MatchMaker) — hoje esse caminho não faz checagem nenhuma.
- [ ] A rejeição também é aplicada no **handshake do servidor** (`FikaServer`), não só na UI — uma tentativa de conexão que contorne a UI oficial (ex.: chamando a API diretamente, como o bypass de senha do item 010) é igualmente rejeitada.
- [ ] Nenhum dos dois caminhos de reconexão bloqueados gera mais `OnNewWorldPacketReceived: GameWorld was null!` nem `HandleInventoryPacket::Unable to process descriptor` (esses erros só existiam porque a conexão chegava a ser aceita).
- [ ] Mensagem de bloqueio é clara sobre o motivo (já morreu nesta raid) — não um erro genérico de conexão.
- [ ] **Fika/multiplayer:** comportamento correto tanto para quem reconecta quanto para os jogadores já presentes na raid (nenhuma regressão na visão que eles têm do jogador reconectado).
- [ ] **Estado entre raids:** não é o caso raid1→exit→raid2 convencional (o host/headless nunca reinicia — a raid nunca "termina" do ponto de vista do servidor). É, em vez disso, estado **entre duas sessões de conexão do MESMO profile à MESMA raid** (vida1→morte→menu→vida2): o `CoopHandler`/estado de rede do servidor para esse profile precisa estar devidamente isolado entre as duas conexões, mesmo sem um ciclo de raid completo ocorrer. Critério verificável: nenhuma estrutura de dados do lado do host (listas/dicionários keyed por profile ID ou NetId) retém, após a reconexão, uma entrada da vida anterior que ainda seja lida como "ativa"/"viva".

## Corner cases

- [ ] Jogador morre, tenta reinvadir, é bloqueado — confirmar que o bloqueio continua valendo em quantas tentativas o jogador fizer (não é um bloqueio de uso único).
- [ ] Jogador caiu da conexão (sem morrer) e reconecta — **não** deve ser bloqueado; precisa continuar passando pelo caminho normal do item 009. O sinal usado para bloquear precisa distinguir "morreu" de "só caiu/desconectou enquanto vivo" (já é o que `localPlayerDead` vs. `localPlayerInRaid` fazem no MatchMaker — confirmar que a mesma distinção é respeitada no Raid Code e no servidor).
- [ ] Dois jogadores diferentes morrem na mesma raid e ambos tentam reinvadir — confirmar que o bloqueio isola corretamente por profile ID, sem um afetar a tentativa do outro.
- [ ] Jogador morre no HOST (não no headless) e reinvade — confirmar que o caminho de reconexão funciona igual independente de quem hospeda.
  <!-- review: verificar na spec técnica se esse corner case é sequer alcançável — se o HOST sair da raid (morrer E voltar ao menu), é possível que isso encerre a raid pra todos, tornando "reinvadir a própria raid como host" inalcançável. Confirmar por leitura de código antes de tratar como corner case real. -->
- [ ] Jogador morre, reinvade ENQUANTO o próprio corpo ainda não terminou de ser processado pelo servidor (race entre o evento de morte sendo finalizado no host e o cliente já estar de volta no menu tentando reconectar) — confirmar que não há uma janela em que o profile "não tem corpo nem está vivo" do ponto de vista do host.

## Fora de escopo

- [ ] Corrigir o loop de `NullReferenceException` em `Orbit.Tasks.Actions.LootContainerAction.SumSquadLootedAlive` (mod ORBIT) — tratado em item próprio no backlog do ORBIT. Este item cobre só o lado FIKA (estado de inventário/replicação na reconexão); a correlação entre os dois bugs ainda não está 100% confirmada e pode ser investigada em paralelo.
- [ ] Reconexão de um jogador ainda VIVO que caiu da conexão (sem morrer) — já tratado pelo item 009 (`009-reconnect-ressincronizacao-corpo-inplace`). Este item cobre exclusivamente o caso onde o profile já está MORTO (corpo lootável existe) no momento da reconexão.

## Referências

- Logs completos da investigação: `D:\Drive\Google Drive\Users\Erick Saraiva\Downloads\Investigação\parte 9\` (`LogOutput-meulog.log`, `LogOutput-kavera.log`, `LogOutput-headless.log`).
- **Mecanismo de bloqueio já existente (MatchMaker):** `MatchMakerUIScript.cs:762-771` (computa `localPlayerDead`/`localPlayerInRaid` a partir de `LobbyEntry.Players[profileId]`) e `MatchMakerUIScript.cs:908-944` (desabilita o botão com `UI_CANNOT_REJOIN_RAID_DIED` quando `localPlayerDead == true`; quando vivo-mas-desconectado mostra `UI_REJOIN_RAID` e mantém habilitado — distinção já implementada aqui).
- **Modelo de dados:** `UI/Models/LobbyEntry.cs:36` (`Dictionary<string, bool> Players`, profileId→"já morreu nesta raid").
- **Gap confirmado (caminho sem checagem):** `MainMenuUIScript.cs` (fluxo de Raid Code direto) nunca consulta `LobbyEntry.Players` nem nenhum sinal equivalente antes de chamar `FikaBackendUtils.JoinMatch(...)`.
- **Gap confirmado (enforcement só client-side):** nem `FikaServer.OnConnectionRequest` nem `OnNetworkSettingsPacketReceived` (`FikaServer.Callbacks.cs:287-306`) consultam esse sinal — a conexão é aceita independente do que a UI mostrou. Mesmo padrão do bypass de senha já corrigido no item 010.
- **Causa dos erros observados:** `FikaServer.cs:141/180` (`_cachedConnections`, Dictionary ProfileId→netId, nunca invalidado em `FikaServer.cs` — sem nenhum `.Remove` encontrado — então o profile reconectando recebe o MESMO netId do corpo); `CoopHandler.cs:46` (`Players`, keyed por netId, só limpo em extração/transit, nunca em morte) e `CoopHandler.cs:485-506` (`SpawnObservedPlayer` loga "already there" e desiste de registrar o jogador reconectado — explica a invisibilidade); `CoopHandler.cs:307-313`/`:383-389` (`SpawnPlayer`/`QueueProfile` já fazem um check silencioso por `ProfileId` em `GameWorld.AllPlayersEverExisted`, mas é um no-op profundo no pipeline de spawn, não um gate de conexão).
- Item 010 (`010-join-in-progress-senha-lobby-headless`) — precedente direto: mesma classe de bug (checagem só na UI, nunca na conexão real).
- Item 025 (`025-invasor-mesmo-ponto-spawn`) — já mapeou `MainMenuUIScript.cs`/`MatchMakerUIScript.cs` como pontos de entrada de invasão.
- Item 009 (`009-reconnect-ressincronizacao-corpo-inplace`) — trata reconexão após QUEDA de conexão (não morte); mecanismo relacionado mas cenário distinto (lá o personagem ainda está vivo — `localPlayerInRaid && !localPlayerDead`).
- Item ORBIT correspondente (bots travados) — aberto na mesma sessão, correlação temporal forte não confirmada como causal.
- **TODO confirmar (spec técnica):** onde exatamente `LobbyEntry.Players[profileId]` é POPULADO no servidor (fora de `Fika.Core`, provavelmente `references/fika-server/`) — não investigado a fundo ainda; necessário só pra confirmar que o sinal está disponível no momento do handshake de conexão (não só na listagem de salas).

## Histórico

| Data | Evento |
|---|---|
| 2026-10-18 | Item criado via `/add-backlog-item` a partir de investigação de log real (três arquivos cruzados) disparada por relato do usuário. |
| 2026-10-18 | Revisão `/review-spec` — 2 gaps (critério "Estado entre raids" reescrito de N/A frágil para verificável; "Fora de escopo" ganhou exclusão explícita do item 009) + 2 corner cases adicionados (race de morte-em-processamento; host reinvadindo marcado como possivelmente inalcançável). 1 trecho marcado com `<!-- review: -->` pendente de decisão de design (bloquear vs reconciliar). |
| 2026-10-19 | Decisão de design resolvida via investigação de código (subagente): opção (a) bloquear. Confirmado que o FIKA já bloqueia reconexão de jogador morto no MatchMaker (`MatchMakerUIScript.cs:927-944`, sinal `LobbyEntry.Players`), mas não no Raid Code direto (`MainMenuUIScript.cs`) nem no servidor — mesma classe de bug do item 010 (checagem só client-side). Critérios de aceite, corner cases e referências atualizados. |
