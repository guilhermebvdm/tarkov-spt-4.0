# 029 — Barreira de registro do invasor no handshake de entrada
> **Nota 2026-11-17:** o fork `modded-V4-teste-sync` citado neste documento foi migrado inteiro para `modded-V4/` (Fika.Core 2.10.6) e pode ser apagado. Onde o texto diz `modded-V4-teste-sync`, leia `modded-V4`; frases como "não aplicado no `modded-V4`" descrevem o estado da época.

**Mod:** FIKA
**Fork:** `modded-V4-teste-sync`
**Status:** Em progresso (código compilado no fork; testes em raid pendentes)
**Criado:** 2026-10-21

> **Reescopo em 2026-10-22.** A versão original deste item propunha um "passaporte" que travava as ações do invasor *dentro do jogo*. Depois da pesquisa registrada no Histórico, o escopo mudou para uma **barreira na tela de carregamento**: o invasor só sai do carregamento quando o host já o registrou. O nome da pasta foi mantido para não quebrar referências. A parte de protocolo (espera passiva, resposta definitiva do host) virou o item [030](../030-resposta-definitiva-host-espera-passiva/030-resposta-definitiva-host-espera-passiva-01-spec.md).

## Visão geral

Quem invade uma raid em andamento (item 010) hoje sai da tela de carregamento antes de o host ter registrado o personagem dele. O host só o "conhece" alguns segundos depois, e esse atraso cresce quando o host está ocupado carregando bots. Tudo que o invasor faz nessa janela e que muda o estado do jogo (equipar arma, mover item, lootar) ou falha na hora ou fica guardado numa fila do host e é reaplicado tarde demais, e o inventário do host e o do cliente passam a divergir até o fim da raid (observado em raid real em 2026-10-21, Customs, código `7ACIPL`).

A correção é fazer o **handshake de entrada esperar o host**: o invasor continua na tela de carregamento, com um texto de status, até o host confirmar que já registrou o personagem dele por completo. Nada é bloqueado dentro do jogo, porque o jogador só ganha controle depois da confirmação.

## Comportamento atual

Linha do tempo reconstruída dos logs do host e do cliente (invasor "Sivan", identificador de rede `28`):

1. **O cliente avisa o host cedo e não espera a resposta.** No início da criação do personagem o invasor envia "existo, este é meu personagem". No fim do carregamento ele envia ainda um último aviso de "pronto" com o próprio identificador, e segue em frente **sem esperar resposta nenhuma**.
2. **O host só responde "pronto" olhando o próprio contador**, não se já registrou aquele jogador: o aviso final é lido antes de o registro terminar e simplesmente não anota nada.
3. **O registro no host demora.** Ele passa por uma fila e por carregamento assíncrono de recursos do personagem, competindo com o carregamento dos bots (o log do host mostra o `AddClientToBotEnemies: Sivan` só depois de dezenas de linhas de bots carregando). A duração exata **não foi medida** (os logs não têm hora por linha).
4. **Equipar arma falha na hora.** Enquanto o host não conhece o jogador, todo pedido de equipar/trocar item na mão é recusado com `Could not find player with id 28` (22 recusas no cliente; 8 avisos de "não encontrou jogador" no host).
5. **Operações de inventário são enfileiradas e reaplicadas tarde.** O host guarda as operações do jogador desconhecido (item 016) e as executa ao registrá-lo, mas o cliente já tinha desistido delas por timeout de 5 s (item 002) e as considerado falhas. Resultado: a arma ficou no slot no cliente e foi parar na mochila (célula 0,0) no host.
6. **O estado diverge e não se corrige.** Cada item lootado vai para a célula (0,0), ocupada no host: 26 recusas de loot nos dois logs. O pacote de ressincronização que existe só realinha o contador de operações, não o conteúdo do inventário.

Os pontos de protocolo que agravam o quadro (timeout de 5 s que transforma atraso em falha, falso timeout depois do registro, mensagem "rejeitada pelo servidor" enganosa) **não** são deste item: ver item 030.

## Comportamento desejado

1. **Barreira de registro.** Depois dos passos atuais de carregamento, o cliente passa a perguntar ao host, periodicamente, "você já me registrou por completo?". Só sai do carregamento quando o host responde que sim.
2. **O que "registrado por completo" significa para o host:** (a) o personagem do invasor existe na lista de jogadores do host; (b) o carregamento do personagem terminou, inclusive o controle de mãos inicial; (c) as operações que o host tinha guardado dele (item 016) já foram reaplicadas. Antes disso a resposta é "ainda não".
3. **Feedback na tela de carregamento.** Enquanto espera, o invasor vê o texto de status de carregamento (sem tela nova) e os controles continuam bloqueados pelo próprio carregamento.
4. **Sem liberação silenciosa.** Se a confirmação não chegar em **60 s**, o cliente registra erro e mostra um aviso claro, repetido a cada 30 s, e **continua esperando** na tela de carregamento; nunca segue para o jogo sem a confirmação, porque isso recria o bug. A saída, se o host nunca responder, é sair do jogo, como em qualquer outra espera de carga do Fika (que também não tem limite de tempo). Decisão da review técnica 01 (PA-01-01): sair da raid à força durante a carga não tem caminho seguro comprovado.
5. **Reconexão.** Quem reconecta (itens 009/028) usa a mesma barreira; como o host já tem o personagem registrado, a primeira resposta já deve ser "sim".
6. **Início normal de raid, host e headless.** O host/headless nunca consulta a barreira. No início normal de raid ela é satisfeita na primeira pergunta, sem atraso perceptível.
7. **Proteção de spawn (item 026).** A barreira alonga o tempo entre a criação do personagem e o início do jogo. A proteção contra dano continua valendo exatamente como hoje, mas seu temporizador de segurança precisa ser maior que o tempo máximo da barreira (ver Fora de escopo/dependência).

## Critérios de aceite

- [ ] Invadindo uma raid com o host carregando bots, o invasor permanece na tela de carregamento até o host confirmar. Verificação por log: o log do cliente mostra a confirmação de registro **antes** da liberação dos controles; o log do host **não** contém `Could not find player with id`, nem "Host recebeu pedido de reset mas não encontrou jogador", nem `Operation conversion failed` do invasor; o log do cliente não contém `Could not execute callback` do invasor.
- [ ] Depois de entrar, a arma inicial está na mão sem ação do jogador, e uma sequência de teste (mover a arma para a mochila e de volta, lootar 5 itens) termina com o **mesmo** conteúdo e posições de inventário no host e no cliente (nenhum "Client operation rejected by server", nenhum "is not located at slot", nenhum "is taken by another item" nos dois logs). (Confirmado na review técnica 01, PA-01-03: no log do cliente da raid `7ACIPL`, o início do jogo, L92683–L92684, vem antes do primeiro pedido de equipar recusado, L92710; portanto o pedido sai depois da barreira.)
- [ ] Se o host não confirma em 60 s (teste T5 da spec técnica: host que responde sempre "ainda não"), o cliente mostra o aviso aos 60 s e a cada 30 s depois disso, continua na tela de carregamento e não entra no jogo; nenhuma exceção aparece nos logs.
- [ ] Início normal de raid e host/headless não geram nenhuma linha de espera por registro no log e o tempo até o início da raid não ganha espera adicional.
- [ ] A proteção de spawn (026) não encerra por temporizador de segurança durante a barreira: o log mostra a ativação da proteção somente depois do início do jogo.
- [ ] **Fika/multiplayer:** com host jogador **e** com host headless, e com dois invasores entrando juntos, cada invasor é liberado só pela confirmação do próprio registro. Um build do `Fika.Core.dll` com bytes diferentes do host é recusado na entrada pelo controle de CRC já existente (verificar), portanto não existe cliente com a barreira falando com host sem ela.
- [ ] **Estado entre raids:** raid 1 (invadir) → sair → raid 2 (invadir de novo): a barreira recomeça do zero na raid 2, sem herdar confirmação, contagem de tempo ou texto da raid 1; sair da raid (menu, alt-F4 ou morte) durante a espera não deixa estado preso nem o invasor "meio registrado" no host.

## Corner cases

- [ ] **Host fecha ou cai durante a espera:** o cliente cai no fluxo normal de desconexão; nada persiste para a próxima raid.
- [ ] **Convidado desiste (alt-F4) durante a espera:** o host não pode deixar o jogador "meio registrado" de forma que quebre outra entrada. Limitação conhecida, confirmada em 2026-10-22: a fila de operações guardadas do host (item 016) só é limpa no fim da raid, nunca na desconexão do convidado. Com a barreira, o invasor praticamente não envia operações antes do registro, então o impacto cai; a limpeza por desconexão fica no item 030.
- [ ] **Registro do invasor falha no host** (ex.: falha ao carregar os recursos do personagem): a resposta nunca vira "sim"; o cliente cai no erro de 60 s em vez de ficar sem feedback.
- [ ] **Pergunta repetida ou resposta duplicada/atrasada:** idempotente; resposta "sim" tardia depois de o jogador já ter saído não causa erro.
- [ ] **Host sobrecarregado com travada longa** (ex.: 9 s sem processar): a barreira atrasa mas não falha dentro de 60 s.
- [ ] **Dois invasores simultâneos:** a resposta de um não libera o outro (consulta por identificador de rede).
- [ ] **Reconexão com o mesmo identificador de rede (item 028):** uma confirmação de uma conexão anterior não vale para a nova.
- [ ] **Espectador:** não usa a barreira (não cria personagem jogável).
- [ ] **Host/headless de versão sem a barreira:** o cliente nunca fala com ele (o CRC do `Fika.Core.dll` diverge), então não há risco de o cliente esperar para sempre uma resposta que o host não sabe dar.
- [ ] **Terceiro cliente que ainda não registrou o invasor:** continua coberto pela fila de operações pendentes do lado cliente (item 016); a barreira garante só o lado do host.

## Fora de escopo

- [ ] **Bloquear ações do invasor dentro do jogo** (a ideia original do "passaporte"): descartada. A barreira na carga atinge a causa sem interceptar inventário, mãos, tiro e interações, nem depender de cada mod de terceiros.
- [ ] **Resposta definitiva do host a toda requisição, espera passiva de operações e porte do item 022:** item [030](../030-resposta-definitiva-host-espera-passiva/030-resposta-definitiva-host-espera-passiva-01-spec.md). A barreira fecha só a janela de entrada; o 030 cobre o falso timeout que acontece depois do registro.
- [ ] **Ressincronização do conteúdo do inventário** como rede de segurança: avaliada, adiada.
- [ ] **Reduzir a demora do host** em carregar bots (ex.: pausar as ondas do TRL-DynamicSpawn durante um join): item de outro mod.
- [ ] **Ajuste do temporizador de segurança da proteção de spawn** (item 026, Fix 02): dependência. A evidência do mesmo log mostra que ele foi atingido na invasão (`17.4s após o Init`), e com esta barreira passaria a ser atingido com mais frequência. Tratar como `06-fix-03` do item 026, na mesma entrega.

## Referências

- Logs de 2026-10-21 (Customs, `7ACIPL`): host `E:\Tarkov Red Line\BepInEx\LogOutput.log` (L4062 conexão; L4163–L4182 reset não encontrou jogador; L4311 `AddClientToBotEnemies: Sivan`; L4321–L4323 conversão falhou; L4636–L4817 loot recusado) e cliente `LogOutput (3)` (sessão L92655–L94818; L92710–L92812 proceed recusado; L92850–L92867 timeout/tardio da operação 0).
- Pesquisa (2026-10-22): Fika upstream [0.9.9015](https://github.com/project-fika/Fika-Plugin/releases/tag/v0.9.9015.15435) rejeita operações pelo host; padrão de estados de admissão no join (Source `SIGNONSTATE`, Unreal `PostLogin`); fila de admissão no join (CleanJoin).
- Itens relacionados: 002, 007, 013, 016, 022, 026, 010, 025, 028, 030.

## Histórico

| Data | Evento |
|---|---|
| 2026-10-21 | Item criado via `/add-backlog-item` como "Passaporte de sincronização do invasor" (bloqueio de ações em jogo) |
| 2026-10-21 | Revisão `/review-spec` — 5 critérios de aceite reescritos para verificabilidade, 1 corner case adicionado e 1 trecho marcado para decisão técnica. |
| 2026-10-22 | **Reescopo.** Análise estratégica + pesquisa web: o watchdog de 5 s é adição do fork (0 ocorrências no Fika original) e o upstream trata divergência por rejeição pelo host; o padrão de mercado é uma etapa de admissão antes de o jogador ter controle. Decisão: trocar o bloqueio em jogo por uma barreira no handshake de carga e mover o conserto de protocolo para o item 030. Fork alterado para `modded-V4-teste-sync`. |
| 2026-10-22 | Review técnica 01: timeout de 60 s deixa de sair da raid e passa a avisar e continuar esperando (PA-01-01); marcador do equipar automático fechado por evidência de log (PA-01-03). |
