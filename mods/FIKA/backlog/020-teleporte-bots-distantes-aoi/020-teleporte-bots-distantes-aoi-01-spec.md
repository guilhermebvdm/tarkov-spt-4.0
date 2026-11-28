# 020 — Teleporte de bots distantes na Zona Morta do AoI (item 011)

**Mod:** FIKA
**Status:** Backlog
**Criado:** 2026-09-25

## Visão geral

O item 011 (Otimização de Rede do Host — AoI Culling) reduz a frequência de envio de estado (posição/rotação) de bots distantes pra economizar CPU/rede: Zona Tática (<250m ou em combate) em taxa cheia (~20-30Hz), Zona Periférica (250-500m) a ~5Hz, Zona Morta (>500m) a ~1Hz. Jogando como convidado via headless, foi observado que bots na Zona Morta aparecem "teleportando" alguns metros a cada ~1 segundo, em vez de andar suavemente o trajeto que já têm determinado — em vez de economizar rede de forma transparente (como a spec técnica original do item 011 previa), a redução de frequência ficou visualmente perceptível.

## Comportamento atual

O componente `PlayerSnapshotter` (cliente, `Networking/Snapshotting/PlayerSnapshotter.cs`) suaviza a posição recebida via pacotes `PlayerState`, mas limita a extrapolação (continuar o movimento sem dado novo) a um teto fixo de 100ms, igual pra qualquer entidade — jogador, bot próximo ou bot distante (`PlayerSnapshotter.cs:111`, comentário no próprio código: "hard limit extrapolation to 100ms. beyond this, predictions diverge too far from reality").

O `BotStateManager` (host, `Main/Components/BotStateManager.cs:301-308`) envia snapshot de bots na Zona Morta (>500m, fora de combate) só a cada 20 ticks — um intervalo real de aproximadamente 1000ms entre pacotes.

Como o teto de extrapolação (100ms) é ~10x menor que o intervalo real de envio da Zona Morta (~1000ms), o cliente só consegue suavizar os primeiros 100ms após cada pacote recebido; nos ~900ms restantes o bot fica sem nenhum dado pra continuar a predição (visualmente parece "congelar"), e quando o próximo pacote real chega, a posição salta de uma vez a distância inteira que o bot andou de verdade nesse intervalo — tipicamente poucos metros, dado a velocidade normal de bot.

A spec técnica original do item 011 (`011-otimizacao-rede-host-aoi-multithreading-02-spec-tech.md:137`) afirmava que "o componente PlayerSnapshotter no cliente mantém a interpolação suave entre os snapshots existentes. Nenhuma quebra ou divergência de estado ocorre" — essa afirmação não considerou a relação entre o teto fixo de extrapolação e o intervalo real de cada zona do AoI, então esse comportamento é um gap da entrega original, não um trade-off já aceito e documentado.

## Comportamento desejado

Bots classificados na Zona Morta do AoI devem se mover de forma visualmente contínua pro convidado que os observa, sem saltos perceptíveis, preservando integralmente a taxa de envio de rede (~1Hz) que o item 011 já estabeleceu pra essa zona — a correção deve ser inteiramente do lado de recepção/suavização do cliente (`PlayerSnapshotter`), não do lado de envio (`BotStateManager`).

O teto de extrapolação deve ser estendido especificamente para entidades classificadas na Zona Morta (cobrindo o intervalo real de envio dessa zona, hoje ~1000-1200ms), mantendo o teto atual de 100ms para jogadores e bots em Zona Tática/Periférica/combate — onde precisão de predição de curto prazo importa pra mira e decisão de combate.

## Critérios de aceite

- [ ] Bot classificado na Zona Morta (>500m, fora de combate) não apresenta salto visual perceptível (congelar + corrigir de uma vez) entre snapshots reais, quando observado por um convidado — o movimento aparenta contínuo ao longo de todo o intervalo de ~1s entre pacotes.
- [ ] O teto de extrapolação estendido cobre o intervalo real de envio configurado pra Zona Morta (`BotStateManager`) — se esse intervalo for reconfigurado no futuro, o teto de extrapolação correspondente acompanha (não fica um valor fixo desalinhado do intervalo real).
- [ ] Jogadores e bots em Zona Tática (<250m) ou em combate (`bot.InCombat`) continuam usando o teto de extrapolação atual (100ms), sem nenhuma mudança de precisão de predição nesses casos.
- [ ] Um bot que transita de Zona Morta pra Zona Periférica/Tática (ex.: jogador se aproxima) volta a usar o teto de precisão normal assim que a mudança de zona é percebida pelo cliente — não fica com resíduo da janela estendida depois que passa a receber updates mais frequentes.
- [ ] A taxa de envio de rede da Zona Morta (`BotStateManager.cs`, ~1Hz) permanece inalterada — a correção não deve aumentar o tráfego de rede que o item 011 já otimizou.
- [ ] **Fika/multiplayer:** este item é inteiramente sobre sincronização multiplayer host→convidado — o comportamento corrigido só é observável em partidas com pelo menos um convidado (ou headless) observando bots distantes de um host/servidor autoritativo. Host/headless (que simula os bots localmente, sem depender de `PlayerSnapshotter`) não é afetado.
- [ ] **Estado entre raids:** N/A — o teto de extrapolação e a classificação de zona são recalculados a cada snapshot/raid, sem nenhum estado persistente entre raids envolvido.

## Corner cases

- [ ] Bot muda de direção abruptamente durante a janela de extrapolação estendida (ex.: ORBIT decide um novo objetivo perto do fim do intervalo de ~1s) — a predição diverge da posição real por um instante; deve autocorrigir suavemente (ou no mínimo sem salto maior que o problema original) assim que o próximo pacote real chegar, sem acumular erro entre ciclos.
- [ ] Bot entra em combate (`bot.InCombat = true`) enquanto ainda está fisicamente a mais de 500m — já recebe taxa cheia hoje (`BotStateManager.cs:289`, checagem de `bot.InCombat` independente da distância); confirmar que o teto de extrapolação nesse caso já usa o valor normal (100ms), não o estendido, já que o envio já é frequente.
- [ ] Bot parado (ex.: guarda em posto fixo, sem movimento) classificado na Zona Morta — extrapolar velocidade zero não deve gerar nenhum artefato (bot simplesmente permanece parado); confirmar que o teto estendido não introduz jitter/drift em bots parados.
- [ ] Múltiplos convidados observando o mesmo bot distante, cada um a uma distância diferente do host (mas o mesmo bot pode estar em zonas diferentes pra cada peer, já que a zona é calculada por par bot↔peer) — a correção deve ser aplicada corretamente por peer, sem misturar o teto de um observador com o de outro.
- [ ] Reconexão de um convidado enquanto observa um bot na Zona Morta — o buffer de snapshot do `PlayerSnapshotter` para aquele bot deve reiniciar de forma limpa, sem herdar um teto estendido "travado" de antes da desconexão.

## Fora de escopo

- [ ] A definir

## Referências

- Item 011 — [011-otimizacao-rede-host-aoi-multithreading/](../011-otimizacao-rede-host-aoi-multithreading/) (spec técnica original, ponto que fez a suposição otimista sobre interpolação: `011-otimizacao-rede-host-aoi-multithreading-02-spec-tech.md:137`)
- `Networking/Snapshotting/PlayerSnapshotter.cs:111` — teto de extrapolação fixo (100ms)
- `Main/Components/BotStateManager.cs:249-320` — classificação de zona AoI e intervalo de envio por zona

## Histórico

| Data | Evento |
|---|---|
| 2026-09-25 | Item criado via `/add-backlog-item`, a partir de diagnóstico feito em conversa (causa raiz confirmada no código antes da criação do item) |
