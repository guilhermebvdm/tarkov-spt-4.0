# 003 — Multiplicadores de andar e correr

**Mod:** TRL-Mobility
**Status:** Em progresso
**Criado:** 2026-12-14

## Visão geral

Refaz o C3 do TRL-StancesAndMobility ([reanálise](../../docs/01-reanalise-corpo-stancesandmobility.md) §4): velocidade máxima de andar (90% da do jogo) e de correr (90% da do jogo), sem somar com as outras reduções de andar. Vale para o próprio personagem pela chave dele e, pelo mesmo desenho do item 009, para os bots de quem os simula, por uma chave própria.

## Decisões do Guilherme

- **Construir já, sem a medição do 002** (2026-12-14 22:41, por chamada de voz na sessão BodyCamera: "Construir já"). Construído pela leitura do código do jogo; a medição do 002 entra no teste final e, se contrariar a leitura, o 003 é ajustado depois. Ao decidir, ele sabia que a corrida passa a ficar de fato 20% mais lenta que hoje (o ×0,8 do mod antigo não agia).
- **Reduzir pouco e sem empilhar** (2026-12-14 23:39, por chamada de voz na sessão BodyCamera): "Tem muito lugar que tá alterando a velocidade e tem lugar que vai afetar também com relação a peso. Faz um recomendado aí, só para a gente reduzir a velocidade, que não afete tanto, ainda mais quando tiver com peso. Tem que ser algo meio que padrão, para a gente não ficar gerando cálculo extremamente pesado." Os números abaixo são recomendação da sessão BodyCamera; ele não os escolheu.
- **Chave desligada = velocidade normal do jogo** (2026-12-14 23:34).
- **Bots:** pela D5 da reanálise ("para todos, como hoje"), `Bots Too` fica ligada por padrão. Seguido o desenho do 009 (regra 8): próprio personagem pela chave dele; bots só pela chave `Bots Too` da máquina que os simula; personagem de outro jogador nunca. O jogo permite separar (ver spec técnica).

## O que vem da leitura do código e não foi medido

- O andar do jogo é limitado por um teto de velocidade de cada personagem; o mod antigo multiplicava esse teto para todos, e isso provavelmente agia.
- O multiplicador de corrida do mod antigo **não agia** (achado 5 da reanálise): hoje, a corrida é a do jogo.
- O novo ponto da corrida (o limite da rampa de corrida, por personagem) age no próprio personagem e, nos bots, depende da ordem em que o jogo e a IA gravam a velocidade de corrida no mesmo quadro.

## Comportamento atual

- StancesAndMobility: andar ×0,9 para todos os personagens que a máquina calcula; correr sem efeito.

## Comportamento desejado

- Seção `4. Walk & Sprint` no F12: `Walk & Sprint Speed` (ligada), `Walk Speed Adjust` e `Sprint Speed Adjust` (1 = a base do servidor), `Bots Too (Host/Headless)` (ligada).
- Bases no servidor (regra 10): andar ×0,9 e correr ×0,9. O andar final vai de ×0,1 a ×1,0 (o mod só reduz); o correr, de ×0,1 a ×2,0.
- **O andar não soma com as outras reduções:** vale a menor entre o andar do Mobility, o peso, a armadura, a mira e a postura. Exemplo com força no nível 0: com 28 kg, o andar fica em 90%; com 40 kg, o peso já limita a 89% e o Mobility não tira mais nada (no desenho anterior ficaria em 80%).
- **O correr multiplica com o peso:** a corrida do jogo já cai com a carga, e os 90% se aplicam sobre ela. O jogo não tem uma lista de limites para a corrida como tem para o andar.
- **O medidor de velocidade do HUD** mostra o limite: as marcas acima de 90% somem, como já acontece no jogo com excesso de peso.
- Ajustes valem na hora, também no meio da raid.

## Critérios de aceite

- [ ] Com `Speed Readout` (item 002), a velocidade real de andar do próprio personagem fica perto de 90% da medida com a chave desligada.
- [ ] A velocidade real de correr fica perto de 90% da medida com a chave desligada.
- [ ] Com `Bots Too` ligada no solo, os bots andam e correm mais devagar; desligada, voltam ao normal.
- [ ] **Fika/multiplayer:** a chave do convidado só muda o personagem dele; a `Bots Too` do convidado não faz nada; com headless, decide o `.cfg` do headless. Os outros veem a velocidade real (a posição chega pela rede).
- [ ] **Estado entre raids:** ao fim da sessão, os limites voltam ao do jogo; na raid seguinte, aplica de novo.
- [ ] Debug Overlay: custo do `Walk & Sprint Speed` abaixo de 0,05 ms.

## Corner cases

- [ ] Personagem pesado ou com armadura: se o limite do jogo já for menor que 90%, o andar fica igual ao do jogo.
- [ ] Correr agachado (004) ligado: durante a corrida agachada, o limite sobe junto (90% de ×1,25), senão anularia o ganho.
- [ ] Subir o nível de força no meio da raid: o limite continua o calculado no início (diferença menor que 1%); refaz na sessão seguinte.
- [ ] Bot que nasce no meio da raid recebe as velocidades.
- [ ] Servidor sem `walk.speed`/`sprint.speed`: aviso único e o recurso fica desligado.
- [ ] StancesAndMobility junto com os multiplicadores dele: os efeitos de andar se multiplicam; aviso no log; para trocar, pôr os dele em 1,0 (§7).

## Bônus (registro de uso)

Padrão: [docs/technical/trl-mechanic-usage-registry.md](../../../../docs/technical/trl-mechanic-usage-registry.md) §4.

- **Entra no bônus? Sim** — decisão do agente pelo critério da §4 do padrão (regra do Guilherme de 2026-12-14 22:44: o agente decide e registra; ele pode mudar), confirmada pela sessão BodyCamera às 22:46; o Guilherme já tinha citado "andar mais devagar" como exemplo de mecânica difícil. Motivo: andar e correr mais devagar são base do mod, mudam muito o jeito de jogar e deixam o jogo mais difícil.
- **`mechanics[].id`:** `walk-speed` (andar) e `sprint-speed` (correr), um por multiplicador.
- **Condição proposta para o mod de bônus:** o ajuste de correr vai até ×2, então o jogador pode correr mais rápido que o jogo (o de andar não passa do jogo). O tempo de uso deve contar só enquanto o multiplicador final estiver abaixo de 1 (mais devagar que o jogo). Para isso, o aviso ao servidor precisa levar também o multiplicador final, além do liga/desliga. Registrado como questão aberta na §5 do padrão; fica para o desenho do mod de bônus, sem mudança no 003 agora.
- Nada implementado (o aviso ao servidor entra em `Feature.SetActive`, §9 da reanálise).

## Fora de escopo

- [ ] Correr agachado e rastejar rápido (itens 004 e 005).
- [ ] Inércia (item 006).

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Spec funcional criada com a decisão "Construir já" (22:41), com revisão inline (`/review-spec`): FIKA, headless, peso/armadura, convivência |
| 2026-12-14 | Bônus: entra (`walk-speed`, `sprint-speed`), decisão do Claude pelo critério (22:45) |
| 2026-12-14 | Novo desenho (23:39): andar como mais um limite do jogo (vale o menor), correr ×0,9 no lugar de ×0,8 |
