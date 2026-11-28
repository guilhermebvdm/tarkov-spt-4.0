# 027 — Headless encerra raid na hora ao fechar o jogo sem extrair · Spec Técnica

**Mod:** FIKA
**Target / Fork:** `mods/FIKA/modded-V4/`
**Spec funcional:** [027-fechar-jogo-encerra-raid-headless-01-spec.md](027-fechar-jogo-encerra-raid-headless-01-spec.md)
**Versão planejada:** `2.5.2`
**Criado:** 2026-10-15

> **Memória consultada:** topo de `mods/FIKA/memory/sessions.md` (snapshot Sessão 17, 2026-10-14) + grep por "027"/"headless"/"WaitBeforeStopping" nas entradas de sessão — nenhuma entrada prévia sobre este mecanismo. Nenhuma pendência 🔴 afeta este item.
>
> **Nota de fonte:** este item não envolve o Assembly do EFT (`references/eft-decompiled/Assembly-CSharp/`) nem nenhum patch Harmony — é uma correção direta no código-fonte próprio do FIKA (camada de rede, `Fika.Core`), fora do sandbox `modded/<mod>` convencional porque o fork inteiro do FIKA É o "modded" aqui. Fonte primária: `mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Networking/`.
> **Docs técnicos lidos (gatilho disparado):** `spt-antipatterns.md` (sempre). `fika-packet-desync-prevention-plan.md` não disparado — este item não declara nenhum `INetSerializable` novo nem muda formato de pacote existente; reaproveita 100% sinais/estado que já existem.

## 0. Causa raiz confirmada (leitura direta do código do mod, nesta sessão)

Rastreamento completo, ponta a ponta, de por que "fechar o jogo sem extrair" e "extrair de verdade" produzem hoje o mesmo resultado (raid encerrada na hora):

1. **Fechar o jogo roda o desligamento normal da Unity.** `FikaClient.OnDestroy()` ([`FikaClient.cs:359-361`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaClient.cs#L359-L361)) chama `_netClient.Stop()` — esse callback roda sempre que o `GameObject` do cliente de rede é destruído, o que a Unity garante fazer na saída normal do processo (fechar a janela, Alt+F4 com tempo de rodar o shutdown), extraindo ou não.
2. **`.Stop()` manda um pacote real de despedida.** O LiteNetLib do lado do Headless recebe esse pacote (`PacketProperty.Disconnect`) e classifica a desconexão como `DisconnectReason.RemoteConnectionClose` ([`LiteNetManager.cs:1033-1047`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/LiteNetLib/LiteNetManager.cs#L1033-L1047)) — "o lado remoto encerrou a conexão de forma educada". Isso acontece **igualmente** se o jogador extraiu ou só fechou o jogo — nenhum dos dois caminhos impede esse pacote de ser enviado.
3. **A decisão de dar ou não a janela de espera usa exatamente esse motivo.** Em `FikaServer.OnPeerDisconnected` ([`FikaServer.cs:991-1033`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L991-L1033)), quando `_netServer.ConnectedPeersCount == 0`, o código checa `disconnectInfo.Reason != DisconnectReason.RemoteConnectionClose` ([`:1021`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L1021)) pra decidir entre `WaitBeforeStopping()` (5 minutos de espera, [`:1035-1050`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L1035-L1050)) e `DisconnectHeadless()` imediato ([`:1052-1062`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L1052-L1062)). Como o motivo é `RemoteConnectionClose` em praticamente todo fechamento normal (item 2), a janela de espera só é concedida no caso raro (queda de energia, processo morto à força, crash real — qualquer coisa que impeça o pacote de despedida de ser enviado).

## 1. Estratégia

**Não usar o motivo de desconexão de rede pra decidir a janela de espera.** Em vez disso, reaproveitar um sinal de aplicação que já existe e que **só é verdadeiro quando o jogador extraiu de verdade**:

- Toda extração real passa por `ClientExtract` ([`ClientExtract.cs:29-70`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientExtract.cs#L29-L70)) — o cliente manda esse pacote ([`ClientGameController.cs:450-456`](../../modded-V4/Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs#L450-L456)) **antes** de iniciar a transição de tela preta/saída de cena ([`:467`](../../modded-V4/Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs#L467), 2s+2s de fade — a desconexão real da rede só acontece depois disso, dando tempo de sobra pro pacote chegar).
- O Headless recebe e executa esse pacote (`OnGenericPacketReceived` → `packet.Execute()`, [`FikaServer.Callbacks.cs:783-791`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs#L783-L791)), e `ClientExtract.Execute()` **remove o jogador de `CoopHandler.HumanPlayers`** ([`ClientExtract.cs:38-41`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientExtract.cs#L38-L41)) — isso roda no servidor **antes** do peer efetivamente desconectar.
- Fechar o jogo sem extrair **nunca** dispara esse caminho — ninguém remove o jogador de `HumanPlayers`, então ele fica lá como entrada "fantasma" até algo mais encerrar a raid.

**Consequência direta, sem precisar resolver identidade de peer/nickname:** no instante em que o último peer desconecta (`ConnectedPeersCount == 0`), basta olhar `_coopHandler.HumanPlayers.Count` **combinado com** `_coopHandler.ExtractedPlayers.Count`:
- **`HumanPlayers` vazio E `ExtractedPlayers` não-vazio** → todo mundo que chegou a entrar na raid já extraiu de verdade (cada extração já tirou a própria entrada de `HumanPlayers` antes de desconectar, e deixou rastro em `ExtractedPlayers`) → encerrar na hora é o comportamento certo, igual já é hoje pra extração.
- **Qualquer outro caso** (ainda sobra alguém em `HumanPlayers`, **ou** `ExtractedPlayers` ainda está vazio) → conceder a mesma janela de 5 minutos que já existe hoje pra queda de rede real, independente do motivo de desconexão.

> **Correção pós-review (PA-01-01):** checar só `HumanPlayers.Count == 0` não bastava — essa lista também está vazia **antes** de qualquer jogador terminar de carregar na raid (existe uma janela assíncrona entre conectar e ser efetivamente registrado em `CoopHandler.Players`/`HumanPlayers`, o mesmo padrão já documentado no item 016). Uma queda de conexão **durante esse carregamento** deixaria `HumanPlayers` vazio por um motivo que nada tem a ver com extração, e seria tratada incorretamente como "todo mundo já extraiu" — reintroduzindo o bug original num ponto mais cedo do ciclo de vida. Exigir também `ExtractedPlayers.Count > 0` (prova positiva de que pelo menos uma extração real aconteceu) fecha esse gap: lista vazia por "nunca chegou a entrar" não satisfaz mais a condição de encerrar na hora.

Essa abordagem foi escolhida sobre a alternativa de resolver a identidade exata do peer que desconectou (via `peer.Tag`/nickname) e checar se o `NetId` correspondente está em `ExtractedPlayers`: essa alternativa exigiria reconstruir uma referência que `ClientExtract.Execute()` já apaga de `CoopHandler.Players` no momento da extração (o objeto `FikaPlayer` é descartado, [`:64-68`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientExtract.cs#L64-L68)), tornando o lookup por nickname frágil depois do fato. Checar `HumanPlayers.Count` evita esse problema por completo — não precisa saber **quem** desconectou, só **se sobra alguém que não extraiu**.

**Direção seguramente tendenciosa pro lado da espera.** Se `_coopHandler` for `null` por qualquer motivo inesperado, o código trata como "ainda não extraiu" (concede a janela) — o pior caso dessa escolha é o Headless esperar 5 minutos à toa antes de encerrar uma raid que já deveria ter acabado; o pior caso do lado contrário seria destruir uma raid que alguém ainda queria retomar. Mesma lógica resolve o corner case de corrida (pacote de extração ainda não processado no instante exato da desconexão): o cenário "sobrou alguém em `HumanPlayers`" nesse caso é só temporário até o pacote chegar, mas como a checagem roda uma vez só (no momento da desconexão), o efeito prático seria, no pior caso, conceder a janela de espera a uma extração legítima que chegou atrasada — espera extra, não quebra nada.

**Sem necessidade de lock/thread-safety nova:** `OnPeerDisconnected` e o processamento de `ClientExtract` (via `OnGenericPacketReceived`) já rodam no mesmo contexto single-threaded de rede do FIKA (mesmo padrão de todos os outros handlers deste arquivo); não há concorrência nova introduzida.

## 2. Pontos de patch

| Alvo (`modded-V4`, código próprio do FIKA) | Tipo | Motivo |
|---|---|---|
| [`FikaServer.cs:1017-1029`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L1017-L1029) (`OnPeerDisconnected`, bloco `if (FikaBackendUtils.IsHeadless)`) | Edição direta (sem Harmony — código próprio do mod) | Troca o critério de decisão da janela de espera: de `disconnectInfo.Reason` (motivo de rede) para `_coopHandler.HumanPlayers.Count` (sinal de aplicação: alguém que não extraiu de verdade ainda está na lista). |

O check de `disconnectInfo.Reason` em [`FikaServer.cs:994`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L994) (decide só se mostra uma notificação de alerta) **não é tocado** — é um uso cosmético, fora do escopo deste item.

## 3. Novas propriedades F12 (BepInEx)

N/A — nenhuma `ConfigEntry` nova. Decisão deliberada: a janela de espera reaproveita a mesma duração fixa de 5 minutos (`WaitBeforeStopping`, inalterado) que já existe e já é aceita hoje pro caso de queda de rede real; o item 027 só estende **quando** essa janela é concedida, não **quanto tempo** ela dura. Se o aumento de frequência (corner case 5 da spec funcional) se mostrar um problema real na prática, um `ConfigEntry` de duração pode ser adicionado depois, num item separado — não introduzir complexidade de configuração sem um caso real que a justifique.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.cs` | MODIFICAR | `OnPeerDisconnected`: troca o critério de "conceder janela de espera" de motivo de desconexão de rede pra `_coopHandler.HumanPlayers.Count`. |
| `modded-V4/Fika-Plugin/Fika.Core/FikaPlugin.cs` | MODIFICAR | Bump de versão SemVer patch `2.5.1` → `2.5.2`. |
| `modded-V4/Fika-Plugin/Fika.Core/Fika.Core.csproj` | MODIFICAR | `<Version>` acompanha o bump acima (`2.5.2`). |

## 5. Stubs de código

```csharp
// mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.cs
// ref: item 027 do backlog — ver §0/§1 da spec técnica para o raciocínio completo

public void OnPeerDisconnected(NetPeer peer, DisconnectInfo disconnectInfo)
{
    _logger.LogInfo($"Peer disconnected {peer.Port}, info: {disconnectInfo.Reason}");
    if (disconnectInfo.Reason != DisconnectReason.RemoteConnectionClose)
    {
        NotificationManagerClass.DisplayMessageNotification(string.Format(LocaleUtils.PEER_DISCONNECTED.Localized(), [peer.Port, disconnectInfo.Reason]),
                iconType: EFT.Communications.ENotificationIconType.Alert);
    }

    if (peer.Tag is string nickname)
    {
        var disconnectPacket = ClientDisconnected.FromValue(nickname);
        disconnectPacket.Execute();
        SendGenericPacket(EGenericSubPacketType.ClientDisconnected,
            disconnectPacket, true, peer);
    }

    PlayerAmount--;
    SendGenericPacket(EGenericSubPacketType.UpdateBackendData,
        UpdateBackendData.FromValue(PlayerAmount), true);

    if (_netServer.ConnectedPeersCount == 0)
    {
        TimeSinceLastPeerDisconnected = DateTime.Now;
    }

    if (FikaBackendUtils.IsHeadless)
    {
        if (_netServer.ConnectedPeersCount == 0)
        {
            // Antes: a decisão usava disconnectInfo.Reason != DisconnectReason.RemoteConnectionClose.
            // Problema (item 027): fechar o jogo sem extrair TAMBÉM produz RemoteConnectionClose
            // (Unity roda OnDestroy -> FikaClient._netClient.Stop() -> manda pacote de despedida
            // antes do processo morrer), então caía sempre no caminho imediato. A janela de espera
            // só protegia o caso raro (queda de energia/crash real, sem tempo de avisar).
            //
            // Agora: usa um sinal de aplicação que só fica "limpo" quando alguém extrai de verdade.
            // ClientExtract.Execute (ref: Networking/Packets/Generic/SubPackets/ClientExtract.cs:38-41)
            // remove o jogador de _coopHandler.HumanPlayers E adiciona em _coopHandler.ExtractedPlayers
            // no momento da extração real, ANTES do peer desconectar de fato. Fechar sem extrair nunca
            // passa por esse caminho -- o jogador fica "fantasma" em HumanPlayers até algo mais encerrar
            // a raid.
            //
            // ref: PA-01-01 (review técnica 01) -- checar só HumanPlayers.Count == 0 não bastava: essa
            // lista TAMBÉM está vazia antes de qualquer jogador terminar de carregar na raid (janela
            // assíncrona entre conectar e ser registrado, mesmo padrão do item 016). Por isso exigimos
            // também ExtractedPlayers.Count > 0 -- prova positiva de que pelo menos uma extração real
            // aconteceu, não só "a lista está vazia por qualquer motivo".
            //
            // Direção segura: qualquer ambiguidade (coopHandler nulo, HumanPlayers não-vazio, ou
            // nenhuma extração real ainda confirmada) -> trata como "ainda não extraiu" e concede a
            // janela (pior caso: espera 5min à toa). Só pula a janela quando temos prova de que todo
            // mundo que chegou a entrar na raid já extraiu de verdade.
            var everyoneExtracted = _coopHandler != null
                && _coopHandler.ExtractedPlayers.Count > 0
                && _coopHandler.HumanPlayers.Count == 0;
            if (!everyoneExtracted)
            {
                _ = Task.Run(WaitBeforeStopping);
            }
            else
            {
                DisconnectHeadless();
            }
        }
    }

    FikaEventDispatcher.DispatchEvent(new PeerDisconnectedEvent(peer, this));
}
```

`WaitBeforeStopping()` e `DisconnectHeadless()` **não mudam** — permanecem exatamente como estão hoje ([`FikaServer.cs:1035-1062`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L1035-L1062)).

## 6. Fluxo de dados

**Caso "fechou sem extrair" (o bug deste item):**
```
[A] Jogador fecha o jogo (botão X / Alt+F4 com tempo de a Unity rodar o shutdown)
  → [B] FikaClient.OnDestroy (FikaClient.cs:359-361) chama _netClient.Stop()
  → [C] Pacote de despedida chega no Headless -> DisconnectReason.RemoteConnectionClose
        (LiteNetManager.cs:1033-1047)
  → [D] FikaServer.OnPeerDisconnected roda com ConnectedPeersCount == 0
  → [E] _coopHandler.HumanPlayers ainda contém o jogador (nenhuma extração removeu ele)
        -> everyoneExtracted == false (HumanPlayers não está vazio)
  → [F] WaitBeforeStopping() -- Headless espera 5 minutos por reconexão antes de
        DisconnectHeadless(), em vez de encerrar na hora (comportamento corrigido)

Mesma conclusão (WaitBeforeStopping) se a desconexão acontecer ANTES do jogador terminar
de carregar na raid: nesse caso HumanPlayers está vazio, mas ExtractedPlayers também está
vazio (nenhuma extração real ainda ocorreu) -> everyoneExtracted == false do mesmo jeito
(ver PA-01-01).
```

**Caso "extraiu de verdade" (não pode regredir):**
```
[A] Jogador extrai -> ClientGameController envia ClientExtract (ClientGameController.cs:450-456)
  → [B] Headless recebe e executa: ClientExtract.Execute remove o jogador de
        _coopHandler.HumanPlayers (ClientExtract.cs:38-41) -- ANTES da desconexão real
  → [C] Alguns segundos depois (fade de tela, ClientGameController.cs:467), a conexão
        de fato cai -> FikaServer.OnPeerDisconnected roda com ConnectedPeersCount == 0
  → [D] _coopHandler.HumanPlayers já está vazio E ExtractedPlayers já tem pelo menos
        esse NetId -> everyoneExtracted == true
  → [E] DisconnectHeadless() imediato -- raid encerra na hora, igual já funciona hoje
```

## 7. Riscos e dependências

- **Corrida entre o pacote de extração e a desconexão real (corrigido pós-review, PA-01-02):** se o pacote `ClientExtract` ainda não tiver sido processado no instante exato em que `OnPeerDisconnected` roda, `HumanPlayers`/`ExtractedPlayers` aparentariam "ninguém extraiu ainda" e a janela de espera seria concedida a uma extração legítima. Efeito prático: o Headless fica de pé por até 5 minutos extras antes de se encerrar sozinho (via `WaitBeforeStopping` → `_netServer.ConnectedPeersCount == 0` continua verdadeiro, então encerra no fim da janela igual). Não quebra nenhum dado, não bloqueia reconexão de ninguém — só atrasa um encerramento que já ia acontecer.
  **A folga real de tempo depende da configuração `AutoExtract`/Transit, e não é a mesma nos dois caminhos:** no caminho sem `AutoExtract` e sem Transit, há ~4s de fade de tela (`ClientGameController.cs:467`, `StartBlackScreenShow(2f, 2f, ...)`) entre o envio do pacote e a desconexão real — folga confortável. No caminho com `AutoExtract.Value == true` **ou** `FikaBackendUtils.IsTransit` (`ClientGameController.cs:489-492`), `coopGame.Stop(...)` é chamado na mesma execução do método, imediatamente após o envio do pacote (`:454-456`) — sem esperar o fade. Nesse caminho a folga real é só a ordem de entrega dentro do mesmo canal confiável (`ReliableOrdered`), não um buffer de tempo. Os dois caminhos precisam ser testados separadamente (ver checklist §8) — não basta validar só o caminho com folga grande.
- **Custo de recurso do servidor (já sinalizado na spec funcional, corner case 5):** estender a janela de espera pro caso mais comum (fechar sem extrair, não só queda de rede real) significa que o Headless passa a manter a raid — e a simulação de bots — ativa por até 5 minutos adicionais, com muito mais frequência do que antes. Decisão tomada em §3: aceitar esse custo como está, sem adicionar configuração nova, porque é exatamente o mesmo custo que o mecanismo já impõe hoje pro caso de queda real — só a frequência de ocorrência aumenta, não o mecanismo em si.
- **Nenhum outro patch em `modded-V4` toca `FikaServer.OnPeerDisconnected`** (confirmado por grep nesta sessão) — sem conflito.
- **Sem relação com os itens 014/015/016/023/024/025/026** (todos sobre sincronização de inventário/spawn/bots) nem com o item 009 (ressincronização pós-reconexão, que já assume que a raid ainda existe — este item é justamente o que garante que ela ainda exista pra 009 entrar em ação).
- **Ordem de inicialização:** nenhuma — edição direta num método já existente, sem registro de patch novo.

## 8. Checklist de implementação

- [x] Editar `FikaServer.OnPeerDisconnected` conforme stub §5: trocar a condição do bloco `if (FikaBackendUtils.IsHeadless) { if (ConnectedPeersCount == 0) {...} }` pra usar `_coopHandler.ExtractedPlayers.Count > 0 && _coopHandler.HumanPlayers.Count == 0` (`everyoneExtracted`, pós-PA-01-01) em vez de `disconnectInfo.Reason`.
- [x] Confirmar que o check de notificação em `:994` (motivo de desconexão) permanece intocado.
- [x] Bump de versão (`FikaPlugin.cs` + `Fika.Core.csproj`) — `2.5.1` → `2.5.2`.
- [x] Compilar Release (`dotnet build -c Release`) e validar 0 erros.
- [ ] **Teste manual dedicado (cenário principal):** sozinho num Headless, fechar o jogo (botão de fechar a janela) sem extrair — confirmar que a raid continua existindo e aceitando reconexão por pelo menos os 5 minutos esperados, não desaparece na hora. **Pendente — in-game.**
- [ ] **Teste manual dedicado (regressão — extração real):** extrair de verdade da raid, sozinho num Headless — confirmar que a raid encerra imediatamente, sem nenhum atraso novo. **Pendente — in-game.**
- [ ] **Teste manual dedicado (multiplayer):** dois jogadores humanos; um extrai de verdade, o outro depois fecha o jogo sem extrair — confirmar que a janela de espera é concedida (porque o segundo jogador ainda não extraiu), independente do primeiro já ter saído limpo. **Pendente — in-game.**
- [ ] **Teste manual dedicado (expiração da janela):** fechar sem extrair e NÃO reconectar dentro da janela — confirmar que a raid encerra normalmente ao fim dos 5 minutos, igual já acontece hoje pra queda de rede real. **Pendente — in-game.**
- [ ] **Teste manual dedicado (regressão — extração com `AutoExtract` habilitado, PA-01-02):** ativar `AutoExtract` no F12, extrair sozinho num Headless — confirmar que a raid encerra imediatamente mesmo sem o fade de tela de 4s dar a folga normal (caminho de timing mais apertado). **Pendente — in-game.**
- [ ] **Teste manual dedicado (corner case — jogador diferente conecta durante a janela, PA-01-03):** fechar o jogo sem extrair sozinho num Headless; durante a janela de espera, um jogador **diferente** (perfil distinto) conecta — confirmar que a conexão é aceita normalmente e a raid continua. **Pendente — in-game.**
- [ ] **Teste manual dedicado (corner case — queda durante o carregamento, PA-01-01):** se for possível forçar/reproduzir, cair a conexão **antes** do personagem terminar de carregar na raid (ainda não registrado como `HumanPlayer`) — confirmar que a janela de espera é concedida mesmo assim, não só quando a queda acontece depois de já estar jogando. **Pendente — in-game (cenário difícil de forçar deliberadamente; validar por leitura de log se a reprodução direta não for viável).**

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid — AP-01 | N/A | Não introduz estado estático novo nem hook de início/fim de raid — só lê `_coopHandler.HumanPlayers`, coleção já gerenciada pelo ciclo de vida existente do `CoopHandler` (criada/limpa por raid, ver check 5). |
| 2 | Filtro MainPlayer/Fika — AP-02 | N/A | `OnPeerDisconnected` já é um handler de rede do FIKA por natureza — não há "ação de player" fora desse contexto a filtrar. |
| 3 | Alvos ofuscados/virtuais — AP-03 | N/A | Não é patch Harmony sobre o Assembly do EFT — é edição direta de um método concreto, não-virtual, do próprio código-fonte do FIKA (`FikaServer`, classe do mod, não do jogo). |
| 4 | Mudança de estado via API canônica; side-effects mapeados — AP-04 | ✅ | O patch só **lê** `_coopHandler.HumanPlayers.Count` — não escreve em nenhum estado novo. O único side-effect é qual dos dois caminhos já existentes (`WaitBeforeStopping`/`DisconnectHeadless`, ambos inalterados) é escolhido. |
| 5 | Estado entre raids | N/A | `_coopHandler` (e `HumanPlayers` dentro dele) é recriado por raid — confirmado na revisão da spec funcional que a estrutura de conexão do Headless não sobrevive entre raids distintas. |
| 6 | ConfigEntry — AP-05 | N/A | Nenhuma `ConfigEntry` nova (§3, decisão justificada). |
| 7 | Reentry-guard — AP-07 | N/A | Não há re-invocação do método patcheado nem recursão — `OnPeerDisconnected` é um callback de evento do LiteNetLib, chamado uma vez por desconexão. |
| 8 | Flags/caches revalidados após troca de contexto — AP-08 | ✅ | O próprio bug corrigido por este item É um caso de AP-08 (a decisão usava um sinal — motivo de desconexão de rede — que não reflete mais o contexto real de "o jogador extraiu ou não"). O fix troca pro sinal que reflete o contexto atual de verdade (`HumanPlayers.Count`, lido ao vivo no momento da checagem, sem cache). |
| 9 | Patch-point reconfirmado no dump — AP-09 | ✅ | Todas as linhas citadas nesta spec (`FikaServer.cs`, `FikaClient.cs`, `LiteNetManager.cs`, `ClientExtract.cs`, `ClientGameController.cs`, `FikaServer.Callbacks.cs`) foram lidas diretamente no `modded-V4` nesta sessão — nenhuma citação herdada de memória ou suposição. |
| 10 | Skill EFT como lever — AP-10 | N/A | Não usa skill do EFT. |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Não declara nenhum `INetSerializable` novo nem altera o formato de `ClientExtract`/`ClientDisconnected` — só passa a **ler** um estado que esses pacotes já produzem como side-effect. |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-15 | Spec técnica criada via `/create-technical-spec` — causa raiz confirmada por leitura direta do código do mod (sem necessidade de log real, mecanismo é determinístico): `RemoteConnectionClose` não distingue extração de fechamento sem extrair porque ambos chamam `_netClient.Stop()` no mesmo ciclo de vida da Unity. Fix: trocar o critério de decisão de `disconnectInfo.Reason` pra `_coopHandler.HumanPlayers.Count`, sinal de aplicação que só fica vazio quando toda extração real já aconteceu. |
| 2026-10-15 | Review técnica 01 — 3 achados resolvidos (todos aceitos): PA-01-01 (🟡, gap de queda durante carregamento — condição agora exige também `ExtractedPlayers.Count > 0`), PA-01-02 (🟡, §7 sobrestimava a folga de tempo no caminho `AutoExtract`/Transit — corrigido com a distinção real dos dois caminhos), PA-01-03 (🟢, 2 testes adicionados ao checklist §8) |
