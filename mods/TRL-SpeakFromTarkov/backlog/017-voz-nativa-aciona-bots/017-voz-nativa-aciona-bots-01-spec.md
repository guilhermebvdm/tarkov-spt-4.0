# 017 — Voz Nativa Aciona Bots

**Mod:** TRL-SpeakFromTarkov
**Status:** Backlog
**Criado:** 2026-10-21

## Visão geral

O jogador pode emitir uma fala de grito/provocação nativa do jogo (tecla de atalho, geralmente "Double F1" na configuração padrão) de forma totalmente independente do microfone do mod. Hoje essa fala nativa não produz nenhuma reação de bots hostis — é só um efeito sonoro cosmético tocado no próprio personagem. Investigação nesta sessão confirmou, por leitura direta do código do jogo, que o mecanismo nativo de fala (`Say`) só aciona um evento de "frase dita" que a IA de bots hostis simplesmente ignora para esse tipo de gatilho (ela só reage a um punhado de frases de comando usadas por bots aliados/seguidores, não a provocações). Não existe, em lugar nenhum do jogo base, uma ligação entre "jogador gritou/provocou" e "bot hostil percebe a origem do som". Este item estende o mecanismo já construído no item `010-bot-nao-ouve-convidado/` (que resolve isso para a voz captada pelo microfone) para cobrir também essa fala de grito nativa, reaproveitando a mesma lógica de autoridade host/convidado em vez de duplicá-la.

## Comportamento atual

Apertar a tecla de grito/provocação nativa toca a linha de voz audível no personagem do jogador (efeito cosmético, ouvido por quem estiver perto) e não produz nenhuma reação perceptível em bots hostis dentro de alcance — nem para o host, nem para convidados. O comportamento é idêntico ao de antes do mod existir; nenhuma lógica do mod intercepta esse gatilho hoje.

## Comportamento desejado

Ao apertar a tecla de grito/provocação nativa perto de um bot hostil (dentro de um raio fixo de 45 metros, equivalente ao nível "Grito" já usado pela calibração de volume do microfone), o bot deve perceber e reagir de forma perceptível (virar, se aproximar, entrar em alerta/combate) — com a mesma reação, independente de quem gritou ser o host ou um convidado da squad. O mecanismo reaproveita a notificação de bots já construída para o microfone no item `010`: quando quem grita é o host, a notificação é aplicada diretamente; quando é um convidado, um aviso é enviado ao host (reaproveitando o mesmo tipo de pacote de rede do item 010), que aplica a notificação usando sua própria referência autoritativa do jogador.

## Critérios de aceite

- [ ] Apertar a tecla de grito/provocação nativa perto de um bot hostil (dentro de 45m, sem oclusão) faz o bot perceber/reagir de forma perceptível, de forma consistente em testes repetidos.
- [ ] Um bot fora do raio de 45m não reage ao gatilho.
- [ ] O gatilho nativo continua tocando a linha de voz audível normalmente (efeito cosmético inalterado) — a notificação de bots é um comportamento adicional, não uma substituição.
- [ ] Apertar a tecla mais de uma vez dentro de uma janela de 1.5s produz no máximo 1 notificação de bots (mesmo intervalo de debounce já usado pela voz do microfone, para não gerar spam de reação).
- [ ] O jogador morto/sem vida não aciona notificação de bots ao apertar a tecla (mesma regra já aplicada à voz do microfone).
- [ ] Bots que já estavam em combate ativo (já perceberam o jogador por outro meio) não têm o estado de alerta artificialmente escalado só por ouvir o grito — mesma regra já definida para a voz do microfone no item 010.
- [ ] Apertar a tecla com um bot a 45m mas com uma parede/porta sólida entre o jogador e o bot aplica a mesma redução/corte de alcance por oclusão já usada pela voz do microfone (não é um canal "atravessa paredes").
- [ ] A configuração existente que liga/desliga a interação de voz com bots (`EnableBotInteraction`) também controla este gatilho — se desligada (em quem aperta a tecla ou em quem processa, no caso de convidado→host), a notificação não ocorre, mesma regra de dupla checagem já definida no item 010.
- [ ] **Fika/multiplayer:** um convidado apertando a tecla de grito deve produzir a mesma reação de bot que o host apertando na mesma posição/distância — este é o critério central deste item, análogo ao do item 010.
- [ ] **Estado entre raids:** N/A — nenhuma mudança introduz estado persistente entre raids; a notificação é processada em tempo real a cada acionamento.

## Corner cases

- [ ] Jogador aperta a tecla de grito fora de raid (menu, hideout, tela de carregamento) — não deve fazer nada (nem erro, nem log de spam).
- [ ] Jogador aperta a tecla perto de múltiplos bots hostis simultaneamente — todos dentro do raio devem poder reagir, nenhum crash por iteração.
- [ ] Jogador aperta a tecla enquanto também está falando no microfone no mesmo instante — as duas notificações (microfone e grito nativo) não devem conflitar nem se cancelar; podem coexistir como dois estímulos independentes.
- [ ] Convidado aperta a tecla de grito enquanto o host está temporariamente sem conexão/latência alta — o aviso ao host não deve travar o cliente do convidado nem acumular fila indefinidamente se atrasar ou se perder (mesma regra já aceita no item 010 para o aviso de voz do microfone).
- [ ] Jogador seleciona, na roda/menu completo de falas nativas, qualquer frase que **não** seja a do atalho direto de grito/provocação (Double F1) — inclusive outras frases da roda que também possam "parecer" grito ao jogador — essas **não** devem acionar a notificação de bots nesta versão. Escopo deliberadamente restrito só ao atalho Double F1 por decisão do usuário (ver "Fora de escopo").

## Fora de escopo

- [ ] Qualquer frase nativa de comando de esquadra (ex.: "Siga-me", "Pare", "Agrupar") — essas não representam uma provocação/grito e não devem acionar bots.
- [ ] Qualquer outra frase de grito/provocação selecionável na roda completa de falas, fora do atalho direto Double F1 — por decisão do usuário, esta versão cobre deliberadamente só esse atalho, pra validar e testar o mecanismo com o menor escopo possível antes de considerar expandir. **Nota pra expansão futura (opcional, não obrigatória):** se o atalho Double F1 validar bem em jogo, mapear quais outras entradas da roda de falas nativas (`EFT.UI.Gestures/`) fazem sentido como "grito" e incluí-las pode ser um item de backlog separado — não é compromisso deste item.
- [ ] Ajuste do raio de 45m por volume ou qualquer forma de interpolação — é um valor fixo, decisão do usuário (ao contrário do microfone, que interpola por intensidade real captada).
- [ ] Mudanças no efeito sonoro/cosmético da fala nativa em si.

## Referências

- `mods/TRL-SpeakFromTarkov/backlog/010-bot-nao-ouve-convidado/` — pipeline de notificação de bots (host-autoridade, `SftBotVoicePowerPacket`) que este item reaproveita.
- `references/eft-decompiled/Assembly-CSharp/EFT/Player.cs:28799-28830` (`Say`) — confirma que a fala nativa só aciona `SayPhrase`, sem ligação com o sensor de audição do bot (`PlaySound`).
- `references/eft-decompiled/Assembly-CSharp/BotReceiver.cs:71-99` — confirma que `OnPhraseSay`/`SayPhrase` só reage a uma lista fixa de frases de comando (Silence, NeedHelp, FollowMe, Stop, GetInCover, Spreadout), ignorando qualquer outra, incluindo provocação.
- `references/eft-decompiled/Assembly-CSharp/EFT.UI.Gestures/` — sistema nativo de roda de gestos/falas onde a tecla de atalho provavelmente se origina (ponto exato de disparo ainda não identificado — fica para a spec técnica).

## Histórico

| Data | Evento |
|---|---|
| 2026-10-21 | Item criado via `/add-backlog-item`, a partir de investigação na sessão sobre por que o grito nativo (Double F1) não aciona reação de bots — usuário decidiu reaproveitar o pipeline do item 010 em vez de criar um mecanismo novo. Raio fixo de 45m e trigger "Grito" (`OnFight`) confirmados pelo usuário. |
| 2026-10-21 | Escopo restrito só ao atalho Double F1 por decisão do usuário (validar antes de expandir) — corner case resolvido, nota de expansão futura opcional registrada em "Fora de escopo". |
| 2026-10-21 | Revisão `/review-spec` — 1 critério reescrito para verificabilidade (debounce com valor concreto), 3 critérios novos adicionados (combate ativo sem escalada artificial, oclusão por parede/porta herdada, dupla checagem de `EnableBotInteraction`), nenhum gap marcado para decisão humana (todos resolvidos inline reaproveitando regras já estabelecidas no item 010). |
