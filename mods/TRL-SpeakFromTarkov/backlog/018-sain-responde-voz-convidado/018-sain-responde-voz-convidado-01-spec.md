# 018 — SAIN Responde Voz Convidado

**Mod:** TRL-SpeakFromTarkov
**Status:** Backlog
**Criado:** 2026-10-21

## Visão geral

O mod de overhaul de IA SAIN (quando instalado) tem uma feature própria onde um bot que já considera o jogador um inimigo responde verbalmente com um xingamento/provocação ao ouvi-lo gritar ou falar perto dele. Investigação nesta sessão confirmou que essa feature do SAIN depende de interceptar a chamada nativa de fala do jogo — e essa chamada nativa **nunca acontece** no host quando é um **convidado** quem fala (o FIKA usa um caminho de rede separado pra tocar o áudio da fala do convidado, que não passa pelo ponto que o SAIN intercepta). Resultado: hoje, só o host recebe essa resposta verbal do SAIN; um convidado fazendo exatamente a mesma coisa (grito nativo do item 017, ou fala no microfone do item 010) nunca a recebe, mesmo com o SAIN instalado. Este item estende essa integração pro convidado, e de bônus, também ativa a mesma resposta pra fala do host via microfone (que hoje também nunca a dispara, já que o microfone nunca passa pelo ponto que o SAIN observa).

## Comportamento atual

- Host grita (Double F1) ou fala perto de um bot que já o conhece como inimigo, com o SAIN instalado: o bot responde verbalmente com um xingamento/provocação, de forma nativa do SAIN — sem nenhuma intervenção deste mod.
- Convidado faz exatamente a mesma coisa (grito ou microfone) na mesma situação: o bot **não** responde verbalmente — só o efeito de percepção/alerta já implementado nos itens 010 e 017 continua funcionando (o bot nota/reage, mas não fala de volta).
- Host falando no microfone (não gritando): o bot também nunca responde verbalmente hoje, mesmo sendo o host — porque a fala do microfone nunca passa pelo ponto que o SAIN observa pra decidir responder.

## Comportamento desejado

- Convidado gritando ou falando no microfone perto de um bot que já o conhece como inimigo produz a mesma resposta verbal do SAIN que o host produziria na mesma situação — quando o SAIN está instalado.
- Host falando no microfone (grito, tier mais alto) também passa a poder produzir essa resposta verbal — mesmo comportamento que o Double F1 do host já tem hoje.
- Quando o SAIN **não** está instalado, nada muda: o mod continua funcionando exatamente como hoje (itens 010/011 a 017), sem erro, sem log de aviso repetido tentando achar um mod que não existe.
- O caminho que já funciona nativamente hoje (host gritando com Double F1, SAIN respondendo por conta própria) continua funcionando exatamente igual — sem resposta duplicada/dobrada.
- Um bot que **nunca** percebeu o jogador antes (nem viu, nem ouviu) continua recebendo só o alerta temporário de presença já implementado — este item não adiciona nenhuma forma do bot passar a "conhecer" permanentemente um jogador só por ouvir um grito/fala.

## Critérios de aceite

- [ ] Convidado gritando (Double F1) perto de um bot que já tem esse convidado como inimigo conhecido produz a resposta verbal de xingamento/provocação do SAIN, de forma equivalente ao que já acontece hoje quando é o host quem grita na mesma situação.
- [ ] Convidado falando alto no microfone (tier "Grito") perto de um bot nas mesmas condições produz a mesma resposta verbal.
- [ ] Host falando alto no microfone (tier "Grito") também passa a produzir a resposta verbal (comportamento novo, hoje inexistente mesmo pro host).
- [ ] Com o SAIN **desinstalado**, nenhuma das mudanças deste item causa erro, exceção ou log de aviso repetido — o mod se comporta exatamente como antes deste item.
- [ ] O host gritando com Double F1 (caminho que já funciona hoje via SAIN nativamente) não produz resposta duplicada/dobrada depois desta mudança.
- [ ] Um bot que nunca notou o jogador antes não passa a "conhecer" esse jogador permanentemente só por ouvir o grito/fala — continua restrito ao alerta temporário de presença já existente (itens 010/017), sem nenhuma mudança nesse comportamento.
- [ ] **Fika/multiplayer:** este é o critério central do item — convidado falando produz o mesmo resultado que o host falando na mesma posição/distância, com o SAIN instalado.
- [ ] **Estado entre raids:** a referência à instância ativa do gerenciador de IA do SAIN (que muda a cada raid, igual a outros singletons de raid deste mod) deve ser resolvida de novo em cada raid, nunca reaproveitada de uma raid anterior — só a detecção de que o SAIN está instalado (algo que não muda durante a sessão do jogo) pode ficar em cache entre raids.

## Corner cases

- [ ] SAIN instalado mas em versão muito diferente da testada (API interna mudou/removida) — o mod não deve travar nem gerar erro repetido; deve simplesmente não conseguir ativar essa integração e seguir funcionando normalmente sem ela.
- [ ] Bot que já respondeu uma vez durante o combate e o jogador grita de novo em sequência rápida — não deve floodar respostas; o próprio SAIN já tem seu próprio controle de frequência de resposta, este item não deve tentar reimplementar isso.
- [ ] Jogador (host ou convidado) grita perto de múltiplos bots simultaneamente, alguns já o conhecendo como inimigo e outros não — só os que já conhecem devem poder responder verbalmente; os outros continuam só no alerta temporário.
- [ ] SAIN instalado só no host, mas não no cliente do convidado (ou vice-versa) — como a resposta é decidida inteiramente no host (que já processa a notificação de bots do item 010/017), o que importa é só se o SAIN está instalado no host; a presença ou ausência do SAIN no cliente do convidado não deve ter efeito nenhum aqui.
- [ ] Raid termina ou jogador sai no meio de uma resposta do SAIN em andamento — não deve gerar erro no teardown do mod.

## Fora de escopo

- [ ] Qualquer modificação no código-fonte do SAIN em si — a integração é só pelo lado do TRL-SpeakFromTarkov, consumindo uma funcionalidade pública já existente do SAIN sem alterá-la.
- [ ] Fazer um bot que nunca notou o jogador passar a conhecê-lo permanentemente como inimigo só por ouvir um grito/fala — decisão explícita do usuário de manter isso fora deste item (ver "Comportamento desejado").
- [ ] Qualquer ajuste na frequência, distância ou condições que o próprio SAIN já usa pra decidir quando um bot responde — este item só garante que o SAIN *receba* o aviso quando é um convidado (ou o microfone) que gerou o estímulo; a decisão de responder ou não continua 100% do SAIN.

## Referências

- `mods/TRL-SpeakFromTarkov/backlog/010-bot-nao-ouve-convidado/` — pipeline host-autoritativo (`NotifyBotsOfVoice`/`OnReceiveBotVoicePower`) que este item se conecta.
- `mods/TRL-SpeakFromTarkov/backlog/017-voz-nativa-aciona-bots/` — item irmão (grito nativo Double F1), mesma dependência de pipeline.
- `mods/SAIN/modded-multithread/` — código-fonte vendorizado do SAIN, usado nesta sessão para confirmar o mecanismo de resposta verbal e seu ponto de interceptação da fala nativa.

## Histórico

| Data | Evento |
|---|---|
| 2026-10-21 | Item criado via `/add-backlog-item`, a partir da investigação desta sessão sobre a mecânica de resposta verbal do SAIN e sua limitação de autoridade host/convidado. Decisão do usuário de não fazer bots desconhecidos passarem a "conhecer" o jogador permanentemente só por ouvir — mantido fora de escopo. |
