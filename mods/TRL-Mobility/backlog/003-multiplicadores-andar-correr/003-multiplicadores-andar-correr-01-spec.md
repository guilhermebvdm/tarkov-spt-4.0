# 003 — Multiplicadores de andar e correr

**Mod:** TRL-Mobility
**Status:** Em progresso
**Criado:** 2026-12-14

## Visão geral

Refaz o C3 do TRL-StancesAndMobility ([reanálise](../../docs/01-reanalise-corpo-stancesandmobility.md) §4): velocidade máxima de andar (80% da do jogo) e de correr (80% da do jogo); o peso continua reduzindo como no jogo, por cima. Vale para o próprio personagem pela chave dele e, pelo mesmo desenho do item 009, para os bots de quem os simula, por uma chave própria.

## Decisões do Guilherme

- **Construir já, sem a medição do 002** (2026-12-14 22:41, por chamada de voz na sessão BodyCamera: "Construir já"). Construído pela leitura do código do jogo; a medição do 002 entra no teste final e, se contrariar a leitura, o 003 é ajustado depois. Ao decidir, ele sabia que a corrida passa a ficar de fato 20% mais lenta que hoje (o ×0,8 do mod antigo não agia).
- **Velocidade geral em 80%, peso nativo** (2026-12-14 23:42, por chamada de voz na sessão BodyCamera): "O jogo original já reduz a velocidade com base no peso. A gente só tem que reduzir a velocidade geral. Deixa o peso influenciar nativamente pelo jogo. E eu acho que 90 é muito, pode botar 80. E o mesmo se aplica ao bot." Substitui o 90% e a regra "vale a menor redução" das 23:39, que existiram só na versão 0.12.0.
- **Ligada por padrão**, para o jogador e para os bots (2026-12-14 23:42): "por padrão já vem ativado. Depois, quem quiser, desliga."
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
- Bases no servidor (regra 10): andar ×0,8 e correr ×0,8; resultado final limitado a ×0,1 a ×1,4 no andar (acima disso o próprio jogo corta) e a ×0,1 a ×2,0 no correr.
- **O peso influencia como no jogo, por cima dos 80%.** Os limites de peso e de colete são frações da velocidade máxima, e a corrida já conta o peso antes do multiplicador. A razão entre o personagem pesado e o leve é a mesma com o Mobility ligado e desligado (leitura do código; a linha 003-6 da lista de testes confere). Com força no nível 0:

| Peso | Andar no jogo | Andar com o Mobility | Correr no jogo | Correr com o Mobility |
|---|---|---|---|---|
| 20 kg | 100% | 80% | 100% | 80% |
| 28 kg | 100% | 80% | 99% | 79% |
| 40 kg | 89% | 71% | 91% | 73% |
| 50 kg | 67% | 53% | 84% | 67% |

- **Há um segundo caminho do peso no andar, fora da lista de limites:** um teto em metros por segundo que o jogo aplica ao corpo (`GClass2175`, ligado na raid e no hideout). Ele só corta o que passar dele; não multiplica com os 80%.
- **Onde os 80% não agem:** mirando, com perna quebrada, no pântano e no arame, o jogo usa um limite fixo. Se ele já for menor que os 80%, a velocidade fica a do jogo, como no mod antigo. O Guilherme decide depois do teste se quer reduzir também ali.
- **Som dos passos no FIKA:** quem anda no máximo é ouvido pelos outros como quem anda a 80% no jogo normal, ou seja, mais baixo. Também fica para ele decidir depois do teste.
- **Postura do TRL-Handling (H-026):** soma por cima, porque é calculada sobre a velocidade máxima já reduzida: 72% na Stance 0, 76% na Stance 1 e 80% nas Stances 2 e 3 (Guilherme, 2026-12-14 23:44).
- Ajustes valem na hora, também no meio da raid.

## Critérios de aceite

- [ ] Com `Speed Readout` (item 002), a velocidade real de andar do próprio personagem fica perto de 80% da medida com a chave desligada.
- [ ] A velocidade real de correr fica perto de 80% da medida com a chave desligada.
- [ ] Com `Bots Too` ligada no solo, os bots andam e correm mais devagar; desligada, voltam ao normal.
- [ ] **Fika/multiplayer:** a chave do convidado só muda o personagem dele; a `Bots Too` do convidado não faz nada; com headless, decide o `.cfg` do headless. Os outros veem a velocidade real (a posição chega pela rede).
- [ ] **Estado entre raids:** ao fim da sessão, os limites voltam ao do jogo; na raid seguinte, aplica de novo.
- [ ] Debug Overlay: custo do `Walk & Sprint Speed` abaixo de 0,05 ms.

## Corner cases

- [ ] Personagem pesado ou com colete: a mesma redução proporcional do jogo, sobre os 80%.
- [ ] Bot que nasce no meio da raid recebe as velocidades.
- [ ] Servidor sem `walk.speed`/`sprint.speed`: aviso único e o recurso fica desligado.
- [ ] StancesAndMobility junto com os multiplicadores dele: os efeitos de andar se multiplicam; aviso no log; para trocar, pôr os dele em 1,0 (§7).

## Bônus (registro de uso)

Padrão: [docs/technical/trl-mechanic-usage-registry.md](../../../../docs/technical/trl-mechanic-usage-registry.md) §4.

- **Entra no bônus? Sim** — decisão do agente pelo critério da §4 do padrão (regra do Guilherme de 2026-12-14 22:44: o agente decide e registra; ele pode mudar), confirmada pela sessão BodyCamera às 22:46; o Guilherme já tinha citado "andar mais devagar" como exemplo de mecânica difícil. Motivo: andar e correr mais devagar são base do mod, mudam muito o jeito de jogar e deixam o jogo mais difícil.
- **`mechanics[].id`:** `walk-speed` (andar) e `sprint-speed` (correr), um por multiplicador.
- **Condição proposta para o mod de bônus:** o ajuste do F12 passa de ×1, então o jogador pode ficar mais rápido que o jogo. O tempo de uso deve contar só enquanto o multiplicador final estiver abaixo de 1 (mais devagar que o jogo). Para isso, o aviso ao servidor precisa levar também o multiplicador final, além do liga/desliga. Registrado como questão aberta na §5 do padrão; fica para o desenho do mod de bônus, sem mudança no 003 agora.
- Nada implementado (o aviso ao servidor entra em `Feature.SetActive`, §9 da reanálise).

## Fora de escopo

- [ ] Correr agachado e rastejar rápido (itens 004 e 005), que usam o mesmo ponto de andar.
- [ ] Cálculo de peso do jogo: nenhum item o altera.
- [ ] Inércia (item 006).

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Spec funcional criada com a decisão "Construir já" (22:41), com revisão inline (`/review-spec`): FIKA, headless, peso/armadura, convivência |
| 2026-12-14 | Bônus: entra (`walk-speed`, `sprint-speed`), decisão do Claude pelo critério (22:45) |
| 2026-12-14 | Novo desenho (23:39): andar como mais um limite do jogo (vale o menor), correr ×0,9 no lugar de ×0,8 |
| 2026-12-14 | Decisão final (23:42): andar e correr ×0,8, peso nativo por cima; volta o multiplicador (0.12.1) |
| 2026-12-14 | Revisão 03: limites fixos e som dos passos registrados; faixa do andar até ×1,4 (0.12.2) |
