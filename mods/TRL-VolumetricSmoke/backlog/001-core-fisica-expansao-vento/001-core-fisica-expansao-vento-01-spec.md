# 001 — Core de física, expansão gradual e vento

**Mod:** TRL-VolumetricSmoke  
**Status:** Backlog  
**Criado:** 2026-09-26  

## Visão geral

Implementa o núcleo de física e dispersão da fumaça, substituindo o surgimento abrupto e estático das granadas fumígenas vanilla por um ciclo de expansão progressiva ao longo de 6 segundos. A fumaça passa a ser expelida na direção física do bocal da lata quando deitada no solo, sofre arrasto atmosférico, ganha sustentação vertical por empuxo de calor e é arrastada pelo vento da cena em áreas abertas, enquanto a área de bloqueio de visão dos bots acompanha precisamente esse deslocamento com teto de dispersão para evitar deslocamento infinito.

## Comportamento atual

Ao detonar uma granada de fumaça, a nuvem é instanciada visualmente quase de forma instantânea em seu raio máximo no ponto de impacto. O volume é estático e não é afetado pela direção ou força do vento do mapa. A área analítica que cega a inteligência artificial dos bots é ativada em raio pleno nos primeiros segundos e fica ancorada fixa no ponto original da detonação, gerando discrepâncias severas onde a fumaça é arrastada ou cortada, mas a IA se comporta como se o ponto inicial continuasse permanentemente cego. Ao final da duração, a fumaça e o bloqueio da IA desaparecem de forma brusca.

## Comportamento desejado

1. A detonação inicia com um jato direcional concentrado de alta velocidade alinhado ao bocal da lata deitada no chão (acompanhando o objeto caso ele ainda role nos primeiros instantes).
2. A fumaça desacelera com o atrito do ar no primeiro metro e curva suavemente para cima impulsionada pelo calor da reação química.
3. O volume atinge seu raio pleno de forma progressiva e contínua ao longo de 6 segundos (configurável no menu de opções).
4. Em ambientes externos (outdoor), o vento do mapa arrasta a nuvem lateralmente; em ventos fortes, deita o gás formando uma cortina tática estendida até um limite físico de diluição (teto de arraste de ~20m da origem).
5. Em ambientes fechados (indoor), o vento é ignorado e a fumaça acumula verticalmente até o teto, espalhando-se lateralmente.
6. A área matemática de bloqueio de visão dos bots se expande na mesma velocidade e translada em perfeita sincronia com o centro de massa da fumaça.
7. Ao término do tempo de vida útil da fumaça, ocorre uma fase de dissipação gradual (decaimento de opacidade e redução do raio do colisor de IA ao longo de 5 segundos), eliminando o desaparecimento instantâneo vanilla.

## Critérios de aceite

- [ ] Expandir o volume visual e o raio de bloqueio de visão progressivamente de zero até o tamanho máximo em 6 segundos a partir da detonação.
- [ ] Projetar a emissão inicial no eixo longitudinal do modelo da granada repousada no chão antes de curvar verticalmente, atualizando a direção caso a lata ainda esteja rolando.
- [ ] Deslocar a fumaça visual e a área de oclusão de visão dos bots na direção e velocidade do vento da cena quando em ambiente externo.
- [ ] Limitar o deslocamento lateral acumulado pelo vento a um raio máximo de 20 metros da posição da granada <!-- review: confirmar se 20m de deslocamento máximo é o ideal para o gameplay militar de Tarkov -->.
- [ ] Desativar o deslocamento por vento e manter a fumaça contida ao redor do ponto de detonação quando a granada estiver em ambiente fechado (indoor).
- [ ] Dissipar suavemente a fumaça visual e o colisor da IA ao longo de 5 segundos ao final do tempo de vida da granada, sem corte brusco de um frame para o outro.
- [ ] Permitir configurar via menu F12 o tempo de expansão (1s a 15s) e ligar/desligar a física de vento.
- [ ] **Fika/multiplayer:** Sincronizar o ponto de origem e a semente de física para garantir que todos os clientes no mesmo raid vejam a fumaça se deslocar no mesmo sentido e com o mesmo envelope de proteção contra bots, sem envio de pacotes de dados por frame.
- [ ] **Estado entre raids:** Limpar completamente quaisquer instâncias ativas, corrotinas, timers e forças de vento ao final da raid (ou ao retornar ao menu principal/desconectar), iniciando a próxima raid sem vazamento de memória ou colisores órfãos na cena.

## Corner cases

- [ ] *Granada parada de pé ou inclinada em declive acentuado:* O jato inicial deve respeitar a rotação física exata do objeto sem atravessar o piso em ângulos invertidos.
- [ ] *Vento com velocidade zero ou quase nulo:* A fumaça deve subir em coluna vertical simétrica ao redor da granada sem travamento ou divisão por zero na física.
- [ ] *Detonação exatamente na transição entre porta/janela (limite indoor/outdoor):* O sistema deve adotar o estado detectado no centro da granada sem alternância frenética entre com vento e sem vento.
- [ ] *Múltiplas granadas de fumaça acionadas simultaneamente no mesmo local:* Cada granada deve manter sua própria orientação de bocal e tempo de expansão sem interferência mútua ou conflito de colisores.
- [ ] *Granada detonando sobre plataforma móvel (trens de Streets/Reserve ou elevadores):* O ponto base da emissão e o colisor devem herdar a movimentação da plataforma sem ficar para trás no ar.
- [ ] *Granada caindo na água rasa (pântano de Shoreline / rio de Customs):* O sistema deve manter o ciclo de física e expansão sem falhas de física ou colisores invisíveis travados.

## Fora de escopo

- [ ] Renderização volumétrica estilo CS2 via Compute Shader / Raymarching (escopo reservado para a Fase 3 / Item 003).
- [ ] Furos e cortes na fumaça provocados por disparos de balas ou explosões de granadas HE (escopo reservado para a Fase 4 / Item 004).

## Referências

- [docs/arquitetura-fumaca-volumetrica-hibrida.md](../../docs/arquitetura-fumaca-volumetrica-hibrida.md) §4 ("Dinâmica de Dispersão e Balística da Fumaça")

## Histórico

| Data | Evento |
|---|---|
| 2026-09-26 | Item criado via `/add-backlog-item` e spec funcional elaborada |
| 2026-09-26 | Revisão `/review-spec` — 3 gaps corrigidos (dissipação/fade-out, teto de arrasto de vento e acompanhamento de rotação da lata) + 2 corner cases adicionados (água e plataformas móveis) |
