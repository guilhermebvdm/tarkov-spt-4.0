# 030 — Resposta definitiva do host e espera passiva de operações
> **Nota 2026-11-17:** o fork `modded-V4-teste-sync` citado neste documento foi migrado inteiro para `modded-V4/` (Fika.Core 2.10.6) e pode ser apagado. Onde o texto diz `modded-V4-teste-sync`, leia `modded-V4`; frases como "não aplicado no `modded-V4`" descrevem o estado da época.

**Mod:** FIKA
**Fork:** `modded-V4-teste-sync`
**Status:** Em progresso (código compilado no fork; testes em raid pendentes)
**Criado:** 2026-10-22

## Visão geral

Quando o convidado pede ao host para executar algo (mover item, equipar arma), o cliente hoje desiste sozinho depois de **5 s** sem resposta e trata a operação como falha. Só que o host continua com a operação na fila e a executa mais tarde. O resultado é um inventário diferente no host e no cliente até o fim da raid. Esse temporizador (item 002) é uma adição deste fork: o Fika original não tem nada parecido e trata divergência por **rejeição explícita do host**.

Este item troca a regra: **o cliente nunca decide sozinho que uma operação falhou por tempo**. Quem decide é o host, e o host passa a responder **toda** requisição, com sucesso ou com recusa e motivo, inclusive nos casos em que hoje fica em silêncio. É a mesma direção do item 022 (watchdog passivo), que existe só no fork `modded-V3-instavel` e nunca foi portado.

## Comportamento atual

- **Timeout que inventa falha.** Depois de 5 s sem resposta, o cliente marca a operação como falha, libera os controles e descarta a resposta que chegar depois ("pacote tardio ignorado"). Na raid `7ACIPL` (2026-10-21):
  - a operação 0 (mover o M4A1 para a mochila) foi dada como falha no cliente e executada depois no host, e o jogador tentou de novo três vezes, gerando mais rejeições;
  - a operação 4 (troca de carregador) deu timeout **depois** de o host já ter registrado o jogador; o cliente já a tinha aplicado e acusou "status diferente: servidor falhou, cliente teve sucesso".
- **Mensagem enganosa.** O cancelamento por tempo aparece no log como "Client operation rejected by server", mas foi o próprio cliente que desistiu.
- **Casos em que o host nunca responde:**
  - a fila de operações guardadas de um jogador ainda não registrado (item 016) tem limite; ao estourar, a operação nova é descartada **sem aviso ao cliente**;
  - se o registro do jogador nunca termina, as operações guardadas dele nunca são executadas nem respondidas (só aparecem num aviso no fim da raid);
  - a fila guardada só é limpa no fim da raid, nunca quando o convidado desconecta.
- **Equipar arma de jogador ainda não registrado** volta como erro definitivo ("Could not find player"), quando o certo seria "ainda não".
- **A resposta do host e o transporte são confiáveis e ordenados**: um pacote de resposta não "se perde" enquanto a conexão existe. O motivo original do item 002 (controles travados para sempre esperando uma resposta perdida) vem, na prática, dos casos de silêncio do host listados acima.

## Comportamento desejado

1. **Espera passiva.** O cliente espera a resposta do host pelo tempo que for. Nenhuma operação é marcada como falha por tempo, e nenhuma resposta do host é descartada por ter chegado "tarde".
2. **Resposta definitiva do host.** Toda requisição de operação e de equipar recebe exatamente uma resposta final: sucesso ou recusa com motivo. Os casos de silêncio passam a responder:
   - fila de operações guardadas estourada → recusa com motivo;
   - registro do jogador que não completa, ou convidado que desconecta → as operações guardadas dele são descartadas (sem execução posterior);
   - equipar arma de jogador ainda não registrado → "ainda não" (o cliente tenta de novo) em vez de erro definitivo. <!-- review: decisão técnica — repetir no cliente ou guardar no host como o inventário; preferir o que não cria uma segunda fila. -->
3. **Recusa do host desfaz no cliente.** Quando o host recusa, o item volta para onde estava no cliente, como no Fika original. Hoje isso só funciona quando a recusa chega **antes** de o cliente aplicar a operação; se o cliente já aplicou (caso da operação 4), o código atual só registra "status mismatch" e não desfaz nada. <!-- review: decisão técnica — desfazer localmente ou pedir o estado ao host nesse caso; avaliar custo na spec técnica. -->
4. **Telemetria discreta (do item 022).** Operação respondida em menos de 3 s: nenhum log. Acima de 3 s: um aviso único ("aguardando o host há X s") e, quando chegar, um log único de conclusão com o tempo total.
5. **Alarme longo, sem falha local.** Se uma operação passar de **60 s** sem resposta com a conexão ativa, o cliente registra um erro claro e avisa o jogador, mas **não** marca a operação como falha nem libera o item. <!-- review: decisão humana — além do aviso, oferecer algo (ex.: orientar a reconectar)? Valor de 60 s confirmar. -->
6. **Mensagens corretas.** O log distingue "recusada pelo host (motivo)" de "sem resposta do host há X s".

## Critérios de aceite

- [ ] Com o host sob carga (bots carregando), nenhuma operação do convidado é marcada como falha por tempo: o log do cliente não contém mais "timed out após 5s" nem "Pacote tardio ... ignorado", e operações que levam mais de 5 s terminam com o status real do host.
- [ ] Repetindo o cenário da raid `7ACIPL` (convidado mexendo no inventário enquanto o host está sobrecarregado), o inventário termina igual no host e no cliente: nenhum "status mismatch", nenhum "is not located at slot", nenhum "is taken by another item" nos dois logs.
- [ ] Toda operação enviada pelo convidado tem, no log, exatamente um resultado final (sucesso ou recusa com motivo); nenhuma fica sem resposta até o fim da raid.
- [ ] Forçando o estouro da fila de operações guardadas (teste a definir na spec técnica), o cliente recebe a recusa e o item volta ao lugar; nada fica "piscando".
- [ ] Operações abaixo de 3 s não geram log; acima de 3 s geram exatamente um aviso e um log de conclusão.
- [ ] Uma operação sem resposta por 60 s com a conexão ativa gera o alarme de erro e o aviso ao jogador, sem falha local.
- [ ] **Fika/multiplayer:** vale para convidado com host jogador e com host headless; operações de bots e do próprio host não mudam de comportamento; terceiros clientes continuam recebendo as operações do convidado na mesma ordem.
- [ ] **Estado entre raids:** raid 1 → sair → raid 2: nenhuma operação, temporizador, aviso ou fila guardada da raid 1 sobrevive; sair no meio de uma operação pendente (menu, alt-F4, morte, extração) não deixa estado preso.

## Corner cases

- [ ] **Conexão cai com operações pendentes:** o fluxo normal de desconexão encerra tudo; nenhuma espera infinita sobrevive à raid.
- [ ] **Host recusa uma operação já aplicada localmente pelo cliente** (o caso da operação 4): o cliente desfaz, sem "status mismatch".
- [ ] **Resposta chega em duas partes** (início e conclusão): o tempo da telemetria conta até a conclusão; o aviso de 3 s não se repete.
- [ ] **Jogador tenta outra ação com uma operação pendente:** comportamento igual ao de hoje enquanto a operação espera (controles que já dependem da resposta continuam aguardando); nenhuma operação nova é enviada em cima de uma pendente que conflita.
- [ ] **Mods que esperam o callback de operação** (UIFixes, HANB, auto-cura TRL): recebem o resultado real, só que possivelmente mais tarde; nenhum recebe falha falsa.
- [ ] **Host morre ou extrai com operações do convidado pendentes:** encerramento normal da raid.

## Fora de escopo

- [ ] **Barreira de registro na entrada** do invasor: item [029](../029-passaporte-sincronizacao-invasor/029-passaporte-sincronizacao-invasor-01-spec.md). Os dois itens são complementares: o 029 fecha a janela de entrada, o 030 cobre atraso do host em qualquer momento da raid.
- [ ] **Ressincronização completa do conteúdo do inventário** quando já divergiu: adiada; reavaliar se o 029 + 030 não bastarem.
- [ ] Reduzir a carga do host (ondas de spawn de bots, carregamento de recursos).
- [ ] Mudar o canal de rede usado pelas operações (item 013).

## Referências

- Logs da raid `7ACIPL` (2026-10-21): cliente `LogOutput (3)` L92850–L92867 (operação 0), L93199–L93206 (operação 4); host L4321–L4323 (replay da fila do 016).
- Item 002 (watchdog de 5 s, origem do comportamento atual) e item 022 (watchdog passivo e telemetria, fork `modded-V3-instavel`, nunca portado).
- Fika upstream: release [0.9.9015](https://github.com/project-fika/Fika-Plugin/releases/tag/v0.9.9015.15435) ("operações agora são rejeitadas pelo host"; o item "volta para onde você o arrastou") e issue [#126](https://github.com/project-fika/Fika-Plugin/issues/126).
- Princípio geral de resultado ambíguo em timeout (repetir com o mesmo identificador, consultar o status, não decidir pelo tempo): [NATS](https://docs.nats.io/learn/resilient-clients/request-reply-resilience.md), [PlayFab](https://learn.microsoft.com/en-us/gaming/playfab/features/multiplayer/lobby/lobby-and-matchmaking-client-sdk-retry-behavior).

## Histórico

| Data | Evento |
|---|---|
| 2026-10-22 | Item criado a partir do reescopo do item 029 (análise estratégica + pesquisa web). |
