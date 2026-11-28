---
title: TRL-Cortex — Matriz de paridade
date: 2026-11-04
authors: [Saraiva, Claude]
status: 🟡 em construção (cresce mod a mod)
---

# TRL-Cortex — Matriz de paridade

> Uma linha por comportamento. **Prova:** o link leva ao bloco, onde estão as citações `arquivo:linha`. **Custo:** o total do SAIN foi medido (8 a 10 FPS a mais que o vanilla), mas não por comportamento, então cada linha fica "não medido" até corrigir os ganchos do BotMeter (S02 §10). **Fase:** A, B e C ainda não foram definidas. **Regra:** nada é copiado; o Cortex tem código próprio, e "aproveitar" quer dizer usar a lógica estudada. **Depende de fork?:** sempre "não". O alvo do Cortex são os mods originais, e os forks do usuário são só extra (procedimento §9, regra de 2026-11-07). **Decisão:** classificada por script a partir da ação escrita no bloco; revisar ao planejar a fase.

| Mod | # | Comportamento | Prova | Custo | Decisão no Cortex | Depende de fork? | Fase | Status |
|---|---|---|---|---|---|---|---|---|
| SAIN | S1-C1 | Registro por nome de cérebro e de camada, com listas genéricas: 16 cérebros sem cobertura, nomes inexistentes, pedido de luta vanilla esquecido. | [S01 §12](SAIN/S01-entrada-registro-interop.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S1-C2 | Camadas vanilla acima do combate (`Malfunction`, `FightReqNull`, `Warn`, `Exfiltration`, lutas de boss) seguram o bot fora do SAIN. | [S01 §12](SAIN/S01-entrada-registro-interop.md) | não medido | Decidir depois | não | a definir | ⚪ |
| SAIN | S1-C3 | A API de outros mods de fato usada: `ExtractBot`, `TrySetExfilForBot`, `IgnoreHearing` (QuestingBots) e `BotManagerComponent.Bots`/`Info.Personality` (ORBIT). | [S01 §12](SAIN/S01-entrada-registro-interop.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S1-C4 | Todos os patches sempre ligados (descoberta automática). | [S01 §12](SAIN/S01-entrada-registro-interop.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S1-C5 | IA só no host no FIKA; teste de cliente por reflexão todo frame. | [S01 §12](SAIN/S01-entrada-registro-interop.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| SAIN | S1-C6 | Presets de fábrica montados em código; personalizado mesclado sobre o padrão. | [S01 §12](SAIN/S01-entrada-registro-interop.md) | não medido | Decidir depois | não | a definir | ⚪ |
| SAIN | S1-C7 | Mod de servidor dispensável (só apelidos → personalidade). | [S01 §12](SAIN/S01-entrada-registro-interop.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| SAIN | S2-C1 | O custo do SAIN está no tick do mundo, nas peças por bot e nas corrotinas de job, e nunca foi medido. | [S02 §13](SAIN/S02-ciclo-de-vida-custo.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S2-C2 | Peças sem intervalo próprio, rodando todo frame. | [S02 §13](SAIN/S02-ciclo-de-vida-custo.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S2-C3 | O LOD do fork funciona e é a técnica certa, mas só corta bots longe. | [S02 §13](SAIN/S02-ciclo-de-vida-custo.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| SAIN | S2-C4 | Coleções de jogadores que não encolhem; pares jogador×jogador todo frame. | [S02 §13](SAIN/S02-ciclo-de-vida-custo.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S2-C5 | Busca de caminho direta por inimigo, fora do controle do vanilla. | [S02 §13](SAIN/S02-ciclo-de-vida-custo.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S2-C6 | Raios em lote com direção crua e alcance 1. | [S02 §13](SAIN/S02-ciclo-de-vida-custo.md) | não medido | Decidir depois | não | a definir | ⚪ |
| SAIN | S2-C7 | Componente completo para bots sem camada do SAIN. | [S02 §13](SAIN/S02-ciclo-de-vida-custo.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S2-C8 | Singletons que seguram a raid anterior. | [S02 §13](SAIN/S02-ciclo-de-vida-custo.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S3-C1 | Camadas finas que só traduzem a decisão. | [S03 §11](SAIN/S03-camadas.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| SAIN | S3-C2 | Avanço a mais de 40 m com a ordem de correr comentada. | [S03 §11](SAIN/S03-camadas.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S3-C3 | Decisões sem ação (cercar, recuar em lances, espalhar, segurar posição, flanquear, caçar) e arquivos vazios de flanco e caça. | [S03 §11](SAIN/S03-camadas.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S3-C4 | Cura de graça na cirurgia. | [S03 §11](SAIN/S03-camadas.md) | não medido | Não aproveitar | não | a definir | ⚪ |
| SAIN | S3-C5 | Pulo só no rush; bunny hop por personalidade. | [S03 §11](SAIN/S03-camadas.md) | não medido | Decidir depois | não | a definir | ⚪ |
| SAIN | S3-C6 | SAIN não freia o LootingBots em combate. | [S03 §11](SAIN/S03-camadas.md) | não medido | Decidir depois | não | a definir | ⚪ |
| SAIN | S3-C7 | Fork: parar de atirar em cobertura contra ameaça não vista. | [S03 §11](SAIN/S03-camadas.md) | não medido | Não aproveitar | não | a definir | ⚪ |
| SAIN | S4-C1 | Pilotar a visão vanilla em vez de reescrever: o medidor, a memória e o grupo do jogo continuam funcionando. | [S04 §9](SAIN/S04-visao-luz.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| SAIN | S4-C2 | Fatores de percepção ricos (hora, clima, luz, movimento, postura, altura, periferia, roupa, terceiro inimigo). | [S04 §9](SAIN/S04-visao-luz.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| SAIN | S4-C3 | `NoAIESPPatch` cega o vanilla para "inimigo mirando em mim", que é informação legítima. | [S04 §9](SAIN/S04-visao-luz.md) | não medido | Não aproveitar | não | a definir | ⚪ |
| SAIN | S4-C4 | Mira padrão em tronco e pernas, cabeça só por opção. | [S04 §9](SAIN/S04-visao-luz.md) | não medido | Decidir depois | não | a definir | ⚪ |
| SAIN | S4-C5 | Bloqueio de tiro por cenário no fork. | [S04 §9](SAIN/S04-visao-luz.md) | não medido | Decidir depois | não | a definir | ⚪ |
| SAIN | S4-C6 | Estado de lanterna relido só na troca de luz. | [S04 §9](SAIN/S04-visao-luz.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S5-C1 | Som próprio com fila, tempo de viagem do som, ensurdecimento e posição estimada com erro: boas ideias. | [S05 §7](SAIN/S05-audicao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| SAIN | S5-C2 | Duas audições ao mesmo tempo nos bots do SAIN e nenhuma nos vanilla. | [S05 §7](SAIN/S05-audicao.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S5-C3 | Posição estimada por até 20 buscas de caminho síncronas por som. | [S05 §7](SAIN/S05-audicao.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S5-C4 | Todo som de animação vira "recarga" no original e alimenta avanço. | [S05 §7](SAIN/S05-audicao.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S5-C5 | Bots longe de humanos não se ouvem (alcances 0). | [S05 §7](SAIN/S05-audicao.md) | não medido | Decidir depois | não | a definir | ⚪ |
| SAIN | S5-C6 | Fork: impacto global acorda todos. | [S05 §7](SAIN/S05-audicao.md) | não medido | Não aproveitar | não | a definir | ⚪ |
| SAIN | S5-C7 | Passos de bots fora do som próprio. | [S05 §7](SAIN/S05-audicao.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S6-C1 | Ficha por inimigo com lugares separados (visto, ouvido, do grupo) e ponto visível do caminho para mirar e suprimir. | [S06 §12](SAIN/S06-estado-por-inimigo.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| SAIN | S6-C2 | Caminho síncrono por bot × inimigo. | [S06 §12](SAIN/S06-estado-por-inimigo.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S6-C3 | Vetores de 512/1024 pontos por ficha. | [S06 §12](SAIN/S06-estado-por-inimigo.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S6-C4 | Escolha de alvo rica, com um erro de índice que derruba o tick. | [S06 §12](SAIN/S06-estado-por-inimigo.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| SAIN | S6-C5 | Contagem de humanos e assinaturas de morte frágeis. | [S06 §12](SAIN/S06-estado-por-inimigo.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S6-C6 | Fator de mira 1,25 fixo por defeito (mira ~20% mais rápida). | [S06 §12](SAIN/S06-estado-por-inimigo.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S6-C7 | Fork: esquecer aos 20 s mesmo na busca. | [S06 §12](SAIN/S06-estado-por-inimigo.md) | não medido | Não aproveitar | não | a definir | ⚪ |
| SAIN | S7-C1 | Cobertura gerada da geometria e da malha atual, com teste de que o colisor fica entre o ponto e o inimigo. | [S07 §7](SAIN/S07-cobertura.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| SAIN | S7-C2 | Busca por bot, sempre ligada em combate, com caminho síncrono por candidato. | [S07 §7](SAIN/S07-cobertura.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S7-C3 | "Avançar com cobertura" escolhe cobertura atrás. | [S07 §7](SAIN/S07-cobertura.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S7-C4 | Cobertura "descoberta" por tiros recebidos: boa ideia, com a conta quebrada. | [S07 §7](SAIN/S07-cobertura.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| SAIN | S7-C5 | Grama e vegetação fora da máscara: o SAIN não usa ocultação, só proteção. | [S07 §7](SAIN/S07-cobertura.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S7-C6 | Sem cobertura → luta próxima agressiva. | [S07 §7](SAIN/S07-cobertura.md) | não medido | Decidir depois | não | a definir | ⚪ |
| SAIN | S8-C1 | Motor próprio por esquinas, dois caminhos preparados, corrida por estamina e urgência. | [S08 §14](SAIN/S08-movimento.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| SAIN | S8-C2 | Destravar só andando; nada para bot parado preso (moita, quina). | [S08 §14](SAIN/S08-movimento.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S8-C3 | Pulo e escalada só como reação. | [S08 §14](SAIN/S08-movimento.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S8-C4 | Portas: intervalo quebrado, fecha porta aberta no caminho, nunca arromba. | [S08 §14](SAIN/S08-movimento.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S8-C5 | Patches que mudam o corpo e o tiro de todos os bots. | [S08 §14](SAIN/S08-movimento.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S8-C6 | Olhar por fila de prioridades, com terceiro atirador e som. | [S08 §14](SAIN/S08-movimento.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| SAIN | S8-C7 | Postura de patrulha do jogo já usada pelo SAIN. | [S08 §14](SAIN/S08-movimento.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S8-C8 | Inclinar só pela esquina do caminho do inimigo. | [S08 §14](SAIN/S08-movimento.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| SAIN | S9-C1 | Não existe decisão de avançar; a padrão é cobertura. | [S09 §11](SAIN/S09-decisao-combate.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S9-C2 | Grupo com duas manobras reais; o resto é enum. | [S09 §11](SAIN/S09-decisao-combate.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S9-C3 | "Ficar e atirar" sem limite contra quem não olha. | [S09 §11](SAIN/S09-decisao-combate.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S9-C4 | Regras de recarga e cura seguras e bem pensadas. | [S09 §11](SAIN/S09-decisao-combate.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| SAIN | S9-C5 | Alvo do jogo apagado aos 2 minutos. | [S09 §11](SAIN/S09-decisao-combate.md) | não medido | Não aproveitar | não | a definir | ⚪ |
| SAIN | S9-C6 | Decisão a 10 Hz por bot, toda em sequência. | [S09 §11](SAIN/S09-decisao-combate.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S10-C1 | Queda da bala, avanço, tempo de mira por curvas: bom modelo. | [S10 §10](SAIN/S10-armas-tiro-granadas.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| SAIN | S10-C2 | Tiro substitui o do jogo e cala os eventos vanilla. | [S10 §10](SAIN/S10-armas-tiro-granadas.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S10-C3 | Supressão por ponto visível do caminho, com níveis de supressão recebida. | [S10 §10](SAIN/S10-armas-tiro-granadas.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| SAIN | S10-C4 | Atira em qualquer estado do corpo. | [S10 §10](SAIN/S10-armas-tiro-granadas.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S10-C5 | Granada: boa escolha de alvo (última posição, esquina) e dispersão; percepção de granada generosa. | [S10 §10](SAIN/S10-armas-tiro-granadas.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| SAIN | S10-C6 | Explosão revela o lançador. | [S10 §10](SAIN/S10-armas-tiro-granadas.md) | não medido | Não aproveitar | não | a definir | ⚪ |
| SAIN | S11-C1 | Busca = ir à última posição e parar. | [S11 §9](SAIN/S11-grupo-busca-fala.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S11-C2 | Esquecer × buscar desencontrados (fork). | [S11 §9](SAIN/S11-grupo-busca-fala.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S11-C3 | Repasse por chance, sem setor. | [S11 §9](SAIN/S11-grupo-busca-fala.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S11-C4 | Fala do inimigo vira posição sem parede. | [S11 §9](SAIN/S11-grupo-busca-fala.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S11-C5 | Voz assumida e `Player.Say` bloqueado. | [S11 §9](SAIN/S11-grupo-busca-fala.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S11-C6 | Personalidade de esquadrão com agressividade sem uso. | [S11 §9](SAIN/S11-grupo-busca-fala.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S12-C1 | Cirurgia grátis e sem kit. | [S12 §10](SAIN/S12-medicina-extracao-ambiente.md) | não medido | Não aproveitar | não | a definir | ⚪ |
| SAIN | S12-C2 | Cura de aliado inexistente. | [S12 §10](SAIN/S12-medicina-extracao-ambiente.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S12-C3 | Ferimento no braço e peso não afetam o bot. | [S12 §10](SAIN/S12-medicina-extracao-ambiente.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S12-C4 | Extração com caminho completo, carro coordenado e exclusões. | [S12 §10](SAIN/S12-medicina-extracao-ambiente.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| SAIN | S12-C5 | Clima e hora em visão e audição. | [S12 §10](SAIN/S12-medicina-extracao-ambiente.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| SAIN | S13-C1 | Dificuldade mexida no jogo inteiro (erros de propósito, tiro na cabeça, núcleo) sem opção. | [S13 §11](SAIN/S13-patches-gerais-utilitarios.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S13-C2 | Patch que pula o original para todos por um `return` fora do lugar. | [S13 §11](SAIN/S13-patches-gerais-utilitarios.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S13-C3 | Posição na malha mal calculada. | [S13 §11](SAIN/S13-patches-gerais-utilitarios.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S13-C4 | Dados por par de jogadores alocados e sem uso. | [S13 §11](SAIN/S13-patches-gerais-utilitarios.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S13-C5 | Bloqueio dos pedidos entre bots. | [S13 §11](SAIN/S13-patches-gerais-utilitarios.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S14a-C1 | 24 opções globais sem efeito, algumas com nome importante (agressividade global, atraso de reação). | [S14a §10](SAIN/S14a-config-global.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S14a-C2 | A agressividade fica espalhada (dificuldade em quatro níveis, personalidade, supressão, alcance de arma). | [S14a §10](SAIN/S14a-config-global.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S14a-C3 | Poder do equipamento reescrito para todos, decide a "busca na hora". | [S14a §10](SAIN/S14a-config-global.md) | não medido | Decidir depois | não | a definir | ⚪ |
| SAIN | S14a-C4 | Cópia rasa dos padrões. | [S14a §10](SAIN/S14a-config-global.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S14a-C5 | Supressão em níveis com efeito em precisão, visão e audição. | [S14a §10](SAIN/S14a-config-global.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| SAIN | S14b-C1 | Quatro "agressividades" no editor, uma funciona. | [S14b §9](SAIN/S14b-config-bot-personalidades.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S14b-C2 | Personalidades decidem quase toda a agressividade (busca, paralisia, avanço), sem ligação com o grupo. | [S14b §9](SAIN/S14b-config-bot-personalidades.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S14b-C3 | Dificuldade em quatro níveis que se multiplicam. | [S14b §9](SAIN/S14b-config-bot-personalidades.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S14b-C4 | Categorias vazias e opções sem leitor. | [S14b §9](SAIN/S14b-config-bot-personalidades.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S14b-C5 | Personalidade e papel por arma (perguntas §5) são independentes. | [S14b §9](SAIN/S14b-config-bot-personalidades.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S15-C1 | Aproveitar a lógica | [S15 §5](SAIN/S15-editor-presets.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S15-C2 | Corrigir o defeito dela | [S15 §5](SAIN/S15-editor-presets.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S15-C3 | Manter editar em memória e aplicar com um botão | [S15 §5](SAIN/S15-editor-presets.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S15-C4 | Avisar uma vez por salvamento | [S15 §5](SAIN/S15-editor-presets.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S15-C5 | Manter um painel de depuração | [S15 §5](SAIN/S15-editor-presets.md) | não medido | Refazer | não | a definir | ⚪ |
| SAIN | S15-C6 | Editar em raid pede cuidado | [S15 §5](SAIN/S15-editor-presets.md) | não medido | Refazer | não | a definir | ⚪ |
| LootingBots | L1-C1 | Camada fina, de prioridade baixa, que cede ao combate sem testar nada. | [L01 §10](LOOTING-BOTS/L01-entrada-integracao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| LootingBots | L1-C2 | Limites simples de custo: bots saqueando e varreduras simultâneas. | [L01 §10](LOOTING-BOTS/L01-entrada-integracao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| LootingBots | L1-C3 | Desliga o saque do jogo para todos os bots. | [L01 §10](LOOTING-BOTS/L01-entrada-integracao.md) | não medido | Decidir depois | não | a definir | ⚪ |
| LootingBots | L1-C4 | Mudanças globais: troca de arma e limite de descarte. | [L01 §10](LOOTING-BOTS/L01-entrada-integracao.md) | não medido | Refazer | não | a definir | ⚪ |
| LootingBots | L1-C5 | Interop sem dependência, com defeito de tipo. | [L01 §10](LOOTING-BOTS/L01-entrada-integracao.md) | não medido | Refazer | não | a definir | ⚪ |
| LootingBots | L1-C6 | Limpeza por bot e por raid bem feita. | [L01 §10](LOOTING-BOTS/L01-entrada-integracao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| LootingBots | L1-C7 | Funções de mods ficam sem saque, porque a lista de tipos é fixa. | [L01 §10](LOOTING-BOTS/L01-entrada-integracao.md) | não medido | Decidir depois | não | a definir | ⚪ |
| LootingBots | L2-C1 | Fichas limitam varreduras, com recuo em região vazia. | [L02 §10](LOOTING-BOTS/L02-decidir-procurar.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| LootingBots | L2-C2 | Varredura dividida em frames, mas com ordenação e prioridades num frame só. | [L02 §10](LOOTING-BOTS/L02-decidir-procurar.md) | não medido | Refazer | não | a definir | ⚪ |
| LootingBots | L2-C3 | Varredura é estado do bot, que fica parado. | [L02 §10](LOOTING-BOTS/L02-decidir-procurar.md) | não medido | Refazer | não | a definir | ⚪ |
| LootingBots | L2-C4 | Loot conhecido através da parede por padrão. | [L02 §10](LOOTING-BOTS/L02-decidir-procurar.md) | não medido | Refazer | não | a definir | ⚪ |
| LootingBots | L2-C5 | Prioridade para quem o bot matou e airdrop. | [L02 §10](LOOTING-BOTS/L02-decidir-procurar.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| LootingBots | L2-C6 | Reserva de alvo entre bots. | [L02 §10](LOOTING-BOTS/L02-decidir-procurar.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| LootingBots | L2-C7 | Cancelamento por token e `finally` que sempre limpa. | [L02 §10](LOOTING-BOTS/L02-decidir-procurar.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| LootingBots | L2-C8 | Lista nova por frame e unidades misturadas. | [L02 §10](LOOTING-BOTS/L02-decidir-procurar.md) | não medido | Não aproveitar | não | a definir | ⚪ |
| LootingBots | L2-C9 | Alvo sem rota ignorado para sempre. | [L02 §10](LOOTING-BOTS/L02-decidir-procurar.md) | não medido | Refazer | não | a definir | ⚪ |
| LootingBots | L3-C1 | Trocar antes de transferir evita perda de item. | [L03 §10](LOOTING-BOTS/L03-inventario.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| LootingBots | L3-C2 | Reconhecer plate carrier por slot de placa e testar bloqueio de slot. | [L03 §10](LOOTING-BOTS/L03-inventario.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| LootingBots | L3-C3 | Esperas sem saída prendem a tarefa do bot. | [L03 §10](LOOTING-BOTS/L03-inventario.md) | não medido | Refazer | não | a definir | ⚪ |
| LootingBots | L3-C4 | Sucesso mesmo sem pegar nada. | [L03 §10](LOOTING-BOTS/L03-inventario.md) | não medido | Refazer | não | a definir | ⚪ |
| LootingBots | L3-C5 | Preço depende do manual do jogo. | [L03 §10](LOOTING-BOTS/L03-inventario.md) | não medido | Refazer | não | a definir | ⚪ |
| LootingBots | L3-C6 | Decisão de equipamento por armadura, tamanho e valor. | [L03 §10](LOOTING-BOTS/L03-inventario.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| LootingBots | L3-C7 | Tempo de jogador simulado. | [L03 §10](LOOTING-BOTS/L03-inventario.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| LootingBots | L3-C8 | Saque embutido ou por mod separado: decidido, fica dentro do Cortex (2026-11-05). | [L03 §10](LOOTING-BOTS/L03-inventario.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O1-C1 | Gestor central, com a camada do bot só como chave. | [O01 §9](ORBIT/O01-entrada-gestor.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O1-C2 | Decisão por pontuação com folga, esquadrão mais lento que o bot. | [O01 §9](ORBIT/O01-entrada-gestor.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O1-C3 | Só percebe saída do bot pela morte. | [O01 §9](ORBIT/O01-entrada-gestor.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O1-C4 | Um erro no gestor parava todos os bots. | [O01 §9](ORBIT/O01-entrada-gestor.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O1-C5 | Bots sem modo de espera. | [O01 §9](ORBIT/O01-entrada-gestor.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O1-C6 | Patches ligados um a um, com falha isolada. | [O01 §9](ORBIT/O01-entrada-gestor.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O1-C7 | Nomes de cérebro por enumeração. | [O01 §9](ORBIT/O01-entrada-gestor.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O1-C8 | Log de depuração sem custo quando desligado. | [O01 §9](ORBIT/O01-entrada-gestor.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O1-C9 | Aprender com o resgate do jogo que um alvo é inalcançável. | [O01 §9](ORBIT/O01-entrada-gestor.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O1-C10 | Dependência de nome de camada de outro mod. | [O01 §9](ORBIT/O01-entrada-gestor.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O1-C11 | API pública com tipos próprios. | [O01 §9](ORBIT/O01-entrada-gestor.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O1-C12 | 65 opções repetidas por personalidade. | [O01 §9](ORBIT/O01-entrada-gestor.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O2-C1 | Dados compactos de agente e esquadrão, com id reaproveitado. | [O02 §9](ORBIT/O02-agentes-objetivos.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O2-C2 | Plano de longo prazo por esquadrão, sem olhar o jogador (a convergência do O03 é à parte). | [O02 §9](ORBIT/O02-agentes-objetivos.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O2-C3 | Tempo de saque que não conta durante combate. | [O02 §9](ORBIT/O02-agentes-objetivos.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O2-C4 | Memória de falha por bot e por esquadrão. | [O02 §9](ORBIT/O02-agentes-objetivos.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O2-C5 | Detecção de ilha de malha. | [O02 §9](ORBIT/O02-agentes-objetivos.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O2-C6 | Saída sozinha do ferido, olhando a tendência de vida. | [O02 §9](ORBIT/O02-agentes-objetivos.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O2-C7 | Limite de saque por membro, somado no esquadrão. | [O02 §9](ORBIT/O02-agentes-objetivos.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O2-C8 | Personalidade em poucos tipos, sorteada uma vez. | [O02 §9](ORBIT/O02-agentes-objetivos.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O2-C9 | O ORBIT exige o SAIN para carregar. | [O02 §9](ORBIT/O02-agentes-objetivos.md) | não medido | Decidir depois | não | a definir | ⚪ |
| ORBIT | O2-C10 | Esquadrão de muitos campos soltos. | [O02 §9](ORBIT/O02-agentes-objetivos.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O3-C1 | Grade de células e direção por soma de forças. | [O03 §11](ORBIT/O03-pontos-de-interesse.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O3-C2 | Repulsão por ocupação, aplicada só depois de escolher. | [O03 §11](ORBIT/O03-pontos-de-interesse.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O3-C3 | Filtros copiados em três lugares divergiram. | [O03 §11](ORBIT/O03-pontos-de-interesse.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O3-C4 | Alcance guardado: "sim" para todos, "não" por esquadrão. | [O03 §11](ORBIT/O03-pontos-de-interesse.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O3-C5 | Patches em método virtual não veem o convidado do FIKA. | [O03 §11](ORBIT/O03-pontos-de-interesse.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O3-C6 | Airdrop nunca virou ponto. | [O03 §11](ORBIT/O03-pontos-de-interesse.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O3-C7 | Reserve sem extração de bot. | [O03 §11](ORBIT/O03-pontos-de-interesse.md) | não medido | Decidir depois | não | a definir | ⚪ |
| ORBIT | O3-C8 | Convergência puxa para humanos, com lista fixa. | [O03 §11](ORBIT/O03-pontos-de-interesse.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O3-C9 | Parecer humano: não notar loot, errar de célula, andar por andar. | [O03 §11](ORBIT/O03-pontos-de-interesse.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O3-C10 | Porta trancada: abrir o corte da malha e destrancar na chegada. | [O03 §11](ORBIT/O03-pontos-de-interesse.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O3-C11 | Corte da malha em minas, zonas de sniper e portas. | [O03 §11](ORBIT/O03-pontos-de-interesse.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O3-C12 | Trabalho pesado concentrado no início da raid. | [O03 §11](ORBIT/O03-pontos-de-interesse.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O4-C1 | Movimento pelo caminho de controle humano, com quinas e mola. | [O04 §10](ORBIT/O04-movimento-portas.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O4-C2 | Receita de porta: preparar, parar, esperar, não repetir. | [O04 §10](ORBIT/O04-movimento-portas.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O4-C3 | Colisão de porta conforme o estado. | [O04 §10](ORBIT/O04-movimento-portas.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O4-C4 | Destrancar e gravar estado fora do caminho do FIKA. | [O04 §10](ORBIT/O04-movimento-portas.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O4-C5 | Bot preso em dois níveis, com teleporte só sem testemunha. | [O04 §10](ORBIT/O04-movimento-portas.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O4-C6 | Trabalho caro com espera crescente, nunca por frame. | [O04 §10](ORBIT/O04-movimento-portas.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O4-C7 | Estado estático sem limpeza entre raids. | [O04 §10](ORBIT/O04-movimento-portas.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O4-C8 | Regras de corrida: fora de prédio, sem alvo, caminho reto. | [O04 §10](ORBIT/O04-movimento-portas.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O4-C9 | Olhar à frente no caminho. | [O04 §10](ORBIT/O04-movimento-portas.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O4-C10 | Medidor interno leve e diagnóstico que não custa quando desligado. | [O04 §10](ORBIT/O04-movimento-portas.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O4-C11 | Bot entra em sala trancada sem chave, por teleporte ou pelo sorteio de porta. | [O04 §10](ORBIT/O04-movimento-portas.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O5-C1 | Laço do esquadrão com ordem clara de urgência. | [O05 §9](ORBIT/O05-estrategia-extracao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O5-C2 | Alvo por membro em volta do alvo do grupo. | [O05 §9](ORBIT/O05-estrategia-extracao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O5-C3 | Socorro: colegas vão até quem entrou em combate. | [O05 §9](ORBIT/O05-estrategia-extracao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O5-C4 | Sete vigias contra bot parado. | [O05 §9](ORBIT/O05-estrategia-extracao.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O5-C5 | Vigia pelas linhas de visão mais longas. | [O05 §9](ORBIT/O05-estrategia-extracao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O5-C6 | Quatro motivos para extrair, com vida testada em duas janelas. | [O05 §9](ORBIT/O05-estrategia-extracao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O5-C7 | Saída forçada fora da zona. | [O05 §9](ORBIT/O05-estrategia-extracao.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O5-C8 | Bot removido por outro sistema fica na lista. | [O05 §9](ORBIT/O05-estrategia-extracao.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O5-C9 | Nenhuma lógica de alavanca para saída. | [O05 §9](ORBIT/O05-estrategia-extracao.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O5-C10 | Bot leva o V-Ex e o jogador perde a saída. | [O05 §9](ORBIT/O05-estrategia-extracao.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O5-C11 | Reserve: rondar até o fim da raid. | [O05 §9](ORBIT/O05-estrategia-extracao.md) | não medido | Decidir depois | não | a definir | ⚪ |
| ORBIT | O6-C1 | Sessão com tempos humanos e equipamento por último. | [O06 §9](ORBIT/O06-saque.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O6-C2 | Valor por espaço, com limite por personalidade e itens que sempre entram. | [O06 §9](ORBIT/O06-saque.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O6-C3 | Munição da arma que o bot terá no fim da sessão. | [O06 §9](ORBIT/O06-saque.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O6-C4 | Cancelar na hora ao entrar em combate. | [O06 §9](ORBIT/O06-saque.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O6-C5 | Interrupção de combate descarta o ponto para sempre. | [O06 §9](ORBIT/O06-saque.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O6-C6 | Preço pelo servidor quando a tabela do jogo não existe. | [O06 §9](ORBIT/O06-saque.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O6-C7 | Descartar ponto só para quem recusaria. | [O06 §9](ORBIT/O06-saque.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O6-C8 | Cancelar a saída se o morto levava o motivo, e buscar o corpo. | [O06 §9](ORBIT/O06-saque.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O6-C9 | Três vigias de saque, com um comentário errado. | [O06 §9](ORBIT/O06-saque.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O6-C10 | Saque embutido, fases do ORBIT e fichas do LootingBots. | [O06 §9](ORBIT/O06-saque.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O6-C11 | Bot repete alvo impossível sem limite. | [O06 §9](ORBIT/O06-saque.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O7-C1 | Margem mínima de 10% para trocar. | [O07 §9](ORBIT/O07-troca-equipamento.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O7-C2 | Nota de arma com munição carregada, tijolo e peso por mapa. | [O07 §9](ORBIT/O07-troca-equipamento.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O7-C3 | Proteção contra piora por penetração. | [O07 §9](ORBIT/O07-troca-equipamento.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O7-C4 | Troca atômica, sem slot vazio no meio. | [O07 §9](ORBIT/O07-troca-equipamento.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O7-C5 | Transação com tempo-limite e espera entre operações. | [O07 §9](ORBIT/O07-troca-equipamento.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O7-C6 | Trocar antes de transferir, em colete e mochila. | [O07 §9](ORBIT/O07-troca-equipamento.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O7-C7 | Trabalho longo sem avisar o vigia, e limpeza pulada no cancelamento. | [O07 §9](ORBIT/O07-troca-equipamento.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O7-C8 | Plate carrier avaliado errado. | [O07 §9](ORBIT/O07-troca-equipamento.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O7-C9 | Cinco trocadores copiados. | [O07 §9](ORBIT/O07-troca-equipamento.md) | não medido | Refazer | não | a definir | ⚪ |
| ORBIT | O7-C10 | Forçar sacar a arma nova depois da troca. | [O07 §9](ORBIT/O07-troca-equipamento.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ORBIT | O5-C12 | Componente de mod fica no objeto do jogador quando ele volta ao pool. | [O05 §7](ORBIT/O05-estrategia-extracao.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q1-C1 | Fatiar trabalho por milissegundos por frame. | [Q01 §8](QUESTING-BOTS/Q01-entrada-config.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q1-C2 | Conviver com outro mod detectando, sem exigir. | [Q01 §8](QUESTING-BOTS/Q01-entrada-config.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q1-C3 | Estado da raid preso ao `GameWorld`. | [Q01 §8](QUESTING-BOTS/Q01-entrada-config.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q1-C4 | Remover componentes ao voltar ao pool. | [Q01 §8](QUESTING-BOTS/Q01-entrada-config.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q1-C5 | Tipo ofuscado achado por membro, com resultado único. | [Q01 §8](QUESTING-BOTS/Q01-entrada-config.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q1-C6 | Erro de carga visível ao jogador, com conferência de versão. | [Q01 §8](QUESTING-BOTS/Q01-entrada-config.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q1-C7 | Configuração única, vinda do servidor. | [Q01 §8](QUESTING-BOTS/Q01-entrada-config.md) | não medido | Decidir depois | não | a definir | ⚪ |
| QuestingBots | Q1-C8 | Limpeza da raid sem proteção contra erro. | [Q01 §8](QUESTING-BOTS/Q01-entrada-config.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q1-C9 | Patches ligados sem isolar falha. | [Q01 §8](QUESTING-BOTS/Q01-entrada-config.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q1-C10 | Bot precisa estar apto para sair em missão. | [Q01 §8](QUESTING-BOTS/Q01-entrada-config.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q2-C1 | Capacidade como interface, com versão interna e versão de outro mod. | [Q02 §9](QUESTING-BOTS/Q02-cerebro-integracao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q2-C2 | Arquivo de interop que outro mod copia, seguro sem o mod instalado. | [Q02 §9](QUESTING-BOTS/Q02-cerebro-integracao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q2-C3 | Escutar `BotOwner.Dispose` cobre toda saída de bot. | [Q02 §9](QUESTING-BOTS/Q02-cerebro-integracao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q2-C4 | Sono com o objeto inteiro desligado. | [Q02 §9](QUESTING-BOTS/Q02-cerebro-integracao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q2-C5 | Trocar a zona do grupo ao parar. | [Q02 §9](QUESTING-BOTS/Q02-cerebro-integracao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q2-C6 | Campo estático com valor por camada. | [Q02 §9](QUESTING-BOTS/Q02-cerebro-integracao.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q2-C7 | Monitor fora da limpeza do pool. | [Q02 §9](QUESTING-BOTS/Q02-cerebro-integracao.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q2-C8 | Motor do jogo ou motor próprio. | [Q02 §9](QUESTING-BOTS/Q02-cerebro-integracao.md) | não medido | Decidir depois | não | a definir | ⚪ |
| QuestingBots | Q2-C9 | Regras de corrida: curva e porta fechada. | [Q02 §9](QUESTING-BOTS/Q02-cerebro-integracao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q2-C10 | Desligar o modo de espera do jogo. | [Q02 §9](QUESTING-BOTS/Q02-cerebro-integracao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q2-C11 | Depender de nome de camada e de método ofuscado por nome. | [Q02 §9](QUESTING-BOTS/Q02-cerebro-integracao.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q3-C1 | Uma decisão central por bot, com camadas que só leem. | [Q03 §11](QUESTING-BOTS/Q03-monitores-seguidores-hivemind.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q3-C2 | Decisão guarda o motivo, mesmo quando o mod não age. | [Q03 §11](QUESTING-BOTS/Q03-monitores-seguidores-hivemind.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q3-C3 | Listas separadas para líder e seguidor. | [Q03 §11](QUESTING-BOTS/Q03-monitores-seguidores-hivemind.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q3-C4 | Folga nas distâncias: começa num valor, para em outro. | [Q03 §11](QUESTING-BOTS/Q03-monitores-seguidores-hivemind.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q3-C5 | O grupo não trava por um: ferido ou preso sai, e chefe é substituído. | [Q03 §11](QUESTING-BOTS/Q03-monitores-seguidores-hivemind.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q3-C6 | Grupo nasce fechado: bot de fora não entra. | [Q03 §11](QUESTING-BOTS/Q03-monitores-seguidores-hivemind.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q3-C7 | Espelhar o grupo do jogo em vez de criar outro. | [Q03 §11](QUESTING-BOTS/Q03-monitores-seguidores-hivemind.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q3-C8 | Perguntas por escopo: bot, chefe, seguidores, grupo. | [Q03 §11](QUESTING-BOTS/Q03-monitores-seguidores-hivemind.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q3-C9 | Desconfiança com teto por mapa e descanso. | [Q03 §11](QUESTING-BOTS/Q03-monitores-seguidores-hivemind.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q3-C10 | Extrair pelo trabalho feito, com escala para raid encurtada. | [Q03 §11](QUESTING-BOTS/Q03-monitores-seguidores-hivemind.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q3-C11 | Pedido que ninguém lê e contador que zera sozinho. | [Q03 §11](QUESTING-BOTS/Q03-monitores-seguidores-hivemind.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q3-C12 | Dois monitores no mesmo interruptor. | [Q03 §11](QUESTING-BOTS/Q03-monitores-seguidores-hivemind.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q3-C13 | Estático fora da limpeza da raid. | [Q03 §11](QUESTING-BOTS/Q03-monitores-seguidores-hivemind.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q3-C14 | Nome que promete o chefe e entrega o bot; leitura que muda estado. | [Q03 §11](QUESTING-BOTS/Q03-monitores-seguidores-hivemind.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q3-C15 | Um ouvinte de som por bot, com filtro caro antes da distância. | [Q03 §11](QUESTING-BOTS/Q03-monitores-seguidores-hivemind.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q3-C16 | Separar grupo com aliança pela metade. | [Q03 §11](QUESTING-BOTS/Q03-monitores-seguidores-hivemind.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q3-C17 | `IsDead` do jogo também marca bot que saiu. | [Q03 §11](QUESTING-BOTS/Q03-monitores-seguidores-hivemind.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q4-C1 | Três níveis: quest, objetivo e passo, com tudo em dados. | [Q04 §10](QUESTING-BOTS/Q04-quests-modelo-construcao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q4-C2 | Achar o mapa pelas zonas carregadas, sem tabela. | [Q04 §10](QUESTING-BOTS/Q04-quests-modelo-construcao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q4-C3 | Ponto dentro da zona por custo, punindo subir de andar. | [Q04 §10](QUESTING-BOTS/Q04-quests-modelo-construcao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q4-C4 | Nível da quest pela corrente de quests exigidas. | [Q04 §10](QUESTING-BOTS/Q04-quests-modelo-construcao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q4-C5 | Nota com ruído: perto, desejo e rumo. | [Q04 §10](QUESTING-BOTS/Q04-quests-modelo-construcao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q4-C6 | Rumo pela saída mais distante, trocada ao chegar. | [Q04 §10](QUESTING-BOTS/Q04-quests-modelo-construcao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q4-C7 | Vagas por quest espalham os bots. | [Q04 §10](QUESTING-BOTS/Q04-quests-modelo-construcao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q4-C8 | Janela de tempo e pré-requisito de alavanca e alarme na quest. | [Q04 §10](QUESTING-BOTS/Q04-quests-modelo-construcao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q4-C9 | Quest criada na hora, como no airdrop. | [Q04 §10](QUESTING-BOTS/Q04-quests-modelo-construcao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q4-C10 | Memória de falha por bot, com limite. | [Q04 §10](QUESTING-BOTS/Q04-quests-modelo-construcao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q4-C11 | Interrompido volta a pendente. | [Q04 §10](QUESTING-BOTS/Q04-quests-modelo-construcao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q4-C12 | Só o líder escolhe. | [Q04 §10](QUESTING-BOTS/Q04-quests-modelo-construcao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q4-C13 | Construção dividida entre quadros. | [Q04 §10](QUESTING-BOTS/Q04-quests-modelo-construcao.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q4-C14 | Ângulo com a posição subtraída duas vezes. | [Q04 §10](QUESTING-BOTS/Q04-quests-modelo-construcao.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q4-C15 | Cache sem a zona na chave. | [Q04 §10](QUESTING-BOTS/Q04-quests-modelo-construcao.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q4-C16 | Espera ativa no fio principal. | [Q04 §10](QUESTING-BOTS/Q04-quests-modelo-construcao.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q4-C17 | Campo aceito no arquivo e ignorado no código. | [Q04 §10](QUESTING-BOTS/Q04-quests-modelo-construcao.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q4-C18 | "Quest feita" com um só objetivo. | [Q04 §10](QUESTING-BOTS/Q04-quests-modelo-construcao.md) | não medido | Decidir depois | não | a definir | ⚪ |
| QuestingBots | Q4-C19 | Pontos à mão com licença CC BY-NC-SA. | [Q04 §10](QUESTING-BOTS/Q04-quests-modelo-construcao.md) | não medido | Decidido | não | a definir | ⚪ |
| QuestingBots | Q4-C20 | Documento de design com dados errados sobre o mod. | [Q04 §10](QUESTING-BOTS/Q04-quests-modelo-construcao.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q5-C1 | Ações pequenas sobre ações prontas do jogo. | [Q05 §13](QUESTING-BOTS/Q05-execucao-objetivo.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q5-C2 | Plantar como teatro: deitar pelo tempo certo. | [Q05 §13](QUESTING-BOTS/Q05-execucao-objetivo.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q5-C3 | Olhar para a última quina. | [Q05 §13](QUESTING-BOTS/Q05-execucao-objetivo.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q5-C4 | Corrente de pré-requisitos com alavanca. | [Q05 §13](QUESTING-BOTS/Q05-execucao-objetivo.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q5-C5 | Chave por sorteio no container seguro. | [Q05 §13](QUESTING-BOTS/Q05-execucao-objetivo.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q5-C6 | Pausa após destrancar, até a malha atualizar. | [Q05 §13](QUESTING-BOTS/Q05-execucao-objetivo.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q5-C7 | Carregar o modelo da chave antes da animação. | [Q05 §13](QUESTING-BOTS/Q05-execucao-objetivo.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q5-C8 | Interação pelo caminho sincronizado. | [Q05 §13](QUESTING-BOTS/Q05-execucao-objetivo.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q5-C9 | Escada do caminho incompleto. | [Q05 §13](QUESTING-BOTS/Q05-execucao-objetivo.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q5-C10 | Recalcular só com motivo. | [Q05 §13](QUESTING-BOTS/Q05-execucao-objetivo.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q5-C11 | Rotas costuradas onde a malha está partida. | [Q05 §13](QUESTING-BOTS/Q05-execucao-objetivo.md) | não medido | Decidir depois | não | a definir | ⚪ |
| QuestingBots | Q5-C12 | Bot preso: pular, escalar, trocar, desistir. | [Q05 §13](QUESTING-BOTS/Q05-execucao-objetivo.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q5-C13 | Fôlego com folga. | [Q05 §13](QUESTING-BOTS/Q05-execucao-objetivo.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q5-C14 | Abrir chama fechar. | [Q05 §13](QUESTING-BOTS/Q05-execucao-objetivo.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q5-C15 | Estado de alavanca escrito direto. | [Q05 §13](QUESTING-BOTS/Q05-execucao-objetivo.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q5-C16 | Teste de rota que nunca dispara e eixo repetido. | [Q05 §13](QUESTING-BOTS/Q05-execucao-objetivo.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q5-C17 | Devolver bot à malha, até 2 m. | [Q05 §13](QUESTING-BOTS/Q05-execucao-objetivo.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q5-C18 | Motor do jogo ou próprio. | [Q05 §13](QUESTING-BOTS/Q05-execucao-objetivo.md) | não medido | Decidido | não | a definir | ⚪ |
| QuestingBots | Q6-C1 | Dados do mapa num objeto que nasce e morre com a raid. | [Q06 §10](QUESTING-BOTS/Q06-mapa-ajustes.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q6-C2 | Perigo fixo vira obstáculo na malha, ligado à alavanca. | [Q06 §10](QUESTING-BOTS/Q06-mapa-ajustes.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q6-C3 | Ligar alavanca e armadilha pelos ids do jogo. | [Q06 §10](QUESTING-BOTS/Q06-mapa-ajustes.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q6-C4 | Detectar porta sem energia. | [Q06 §10](QUESTING-BOTS/Q06-mapa-ajustes.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q6-C5 | Filtro de pontos de nascimento ruins por mapa. | [Q06 §10](QUESTING-BOTS/Q06-mapa-ajustes.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q6-C6 | Ponto mais distante de todos os jogadores. | [Q06 §10](QUESTING-BOTS/Q06-mapa-ajustes.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q6-C7 | Tecla que grava posição. | [Q06 §10](QUESTING-BOTS/Q06-mapa-ajustes.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q6-C8 | Bot dormindo invisível aos outros. | [Q06 §10](QUESTING-BOTS/Q06-mapa-ajustes.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q6-C9 | Só desarmar o que dá para alcançar. | [Q06 §10](QUESTING-BOTS/Q06-mapa-ajustes.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q6-C10 | Headless sem jogador principal. | [Q06 §10](QUESTING-BOTS/Q06-mapa-ajustes.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q6-C11 | Vaga presa por só escutar a morte. | [Q06 §10](QUESTING-BOTS/Q06-mapa-ajustes.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q6-C12 | Caches sem a chave completa, em três lugares. | [Q06 §10](QUESTING-BOTS/Q06-mapa-ajustes.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q6-C13 | Reflexão repetida em caminho quente. | [Q06 §10](QUESTING-BOTS/Q06-mapa-ajustes.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q6-C14 | Estático sem limpeza em patch. | [Q06 §10](QUESTING-BOTS/Q06-mapa-ajustes.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q6-C15 | Chave criada só no host. | [Q06 §10](QUESTING-BOTS/Q06-mapa-ajustes.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q6-C16 | Desvio entre bots desligado de fábrica. | [Q06 §10](QUESTING-BOTS/Q06-mapa-ajustes.md) | não medido | Decidir depois | não | a definir | ⚪ |
| QuestingBots | Q6-C17 | Ilha do Lightkeeper, cheia de exceções. | [Q06 §10](QUESTING-BOTS/Q06-mapa-ajustes.md) | não medido | Decidido | não | depois do núcleo | ⚪ |
| QuestingBots | Q7-C1 | Gerar perfis na carga e ativar na raid. | [Q07 §12](QUESTING-BOTS/Q07-spawn-pmc-pscav.md) | não medido | Decidir depois | não | a definir | ⚪ |
| QuestingBots | Q7-C2 | Gerador como base pública e extensível. | [Q07 §12](QUESTING-BOTS/Q07-spawn-pmc-pscav.md) | não medido | Decidir depois | não | a definir | ⚪ |
| QuestingBots | Q7-C3 | Bots simulados contam como humanos para o spawn do jogo. | [Q07 §12](QUESTING-BOTS/Q07-spawn-pmc-pscav.md) | não medido | Decidir depois | não | a definir | ⚪ |
| QuestingBots | Q7-C4 | Raio de segurança como fração do mapa. | [Q07 §12](QUESTING-BOTS/Q07-spawn-pmc-pscav.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q7-C5 | Ritmo e teto de scavs. | [Q07 §12](QUESTING-BOTS/Q07-spawn-pmc-pscav.md) | não medido | Decidir depois | não | a definir | ⚪ |
| QuestingBots | Q7-C6 | Espera na carga, com progresso e caminho para o headless. | [Q07 §12](QUESTING-BOTS/Q07-spawn-pmc-pscav.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q7-C7 | Membro do grupo nunca é inimigo. | [Q07 §12](QUESTING-BOTS/Q07-spawn-pmc-pscav.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q7-C8 | Contrato com quem spawna (§8). | [Q07 §12](QUESTING-BOTS/Q07-spawn-pmc-pscav.md) | não medido | Decidir depois | não | a definir | ⚪ |
| QuestingBots | Q7-C9 | Bot de teste com tecla e camada que o segura. | [Q07 §12](QUESTING-BOTS/Q07-spawn-pmc-pscav.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q7-C10 | Distância da Factory em todo mapa, e checagem final sem humanos. | [Q07 §12](QUESTING-BOTS/Q07-spawn-pmc-pscav.md) | não medido | Decidir depois | não | a definir | ⚪ |
| QuestingBots | Q7-C11 | Laço de geração sem limite. | [Q07 §12](QUESTING-BOTS/Q07-spawn-pmc-pscav.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q7-C12 | Lista estática que cresce a cada raid. | [Q07 §12](QUESTING-BOTS/Q07-spawn-pmc-pscav.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q7-C13 | Falta de `return` que conta duas vezes. | [Q07 §12](QUESTING-BOTS/Q07-spawn-pmc-pscav.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q8-C1 | Conferir a instalação ao carregar e desligar com aviso. | [Q08 §11](QUESTING-BOTS/Q08-servidor.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q8-C2 | Detectar mods em conflito e recuar só na parte afetada. | [Q08 §11](QUESTING-BOTS/Q08-servidor.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q8-C3 | Configuração no servidor, lida pelo cliente. | [Q08 §11](QUESTING-BOTS/Q08-servidor.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q8-C4 | Campo que falta recebe o padrão. | [Q08 §11](QUESTING-BOTS/Q08-servidor.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q8-C5 | Ordem de carga por prioridade. | [Q08 §11](QUESTING-BOTS/Q08-servidor.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q8-C6 | Marca no pedido, sem rota nova. | [Q08 §11](QUESTING-BOTS/Q08-servidor.md) | não medido | Decidir depois | não | a definir | ⚪ |
| QuestingBots | Q8-C7 | Hostilidade gravada no banco, com exceção no cliente. | [Q08 §11](QUESTING-BOTS/Q08-servidor.md) | não medido | Decidir depois | não | a definir | ⚪ |
| QuestingBots | Q8-C8 | PMC com cérebro de outro tipo, e lista de exclusão. | [Q08 §11](QUESTING-BOTS/Q08-servidor.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q8-C9 | Chave de configuração lida sem conferir. | [Q08 §11](QUESTING-BOTS/Q08-servidor.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q8-C10 | Peças sem uso no mod. | [Q08 §11](QUESTING-BOTS/Q08-servidor.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q8-C11 | Cortex precisa de pouca coisa no servidor. | [Q08 §11](QUESTING-BOTS/Q08-servidor.md) | não medido | Decidir depois | não | a definir | ⚪ |
| QuestingBots | Q9-C1 | Marcar método por etiqueta, sem custo na versão final. | [Q09 §8](QUESTING-BOTS/Q09-depuracao-medicao-testes.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q9-C2 | Medir somando por bloco, com contagem, média e pico. | [Q09 §8](QUESTING-BOTS/Q09-depuracao-medicao-testes.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q9-C3 | Etiqueta sobre o bot com decisão e motivo. | [Q09 §8](QUESTING-BOTS/Q09-depuracao-medicao-testes.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q9-C4 | Separar a lógica do jogo, para testar sem abrir o jogo. | [Q09 §8](QUESTING-BOTS/Q09-depuracao-medicao-testes.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| QuestingBots | Q9-C5 | Eventos de configuração sem cancelar. | [Q09 §8](QUESTING-BOTS/Q09-depuracao-medicao-testes.md) | não medido | Refazer | não | a definir | ⚪ |
| QuestingBots | Q9-C6 | Depuração desligada ainda custa. | [Q09 §8](QUESTING-BOTS/Q09-depuracao-medicao-testes.md) | não medido | Refazer | não | a definir | ⚪ |
| DynamicSpawn | D1-C1 | Raio de segurança em losango, com peso para a altura. | [D01 §12](SPAWN-6A/D01-dynamicspawn.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| DynamicSpawn | D1-C2 | Raio e visão como regras absolutas, e o resto em ordem de preferência. | [D01 §12](SPAWN-6A/D01-dynamicspawn.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| DynamicSpawn | D1-C3 | Teste barato antes do raio físico, com cache por grade. | [D01 §12](SPAWN-6A/D01-dynamicspawn.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| DynamicSpawn | D1-C4 | Histórico dos últimos destinos. | [D01 §12](SPAWN-6A/D01-dynamicspawn.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| DynamicSpawn | D1-C5 | Um grupo por frame. | [D01 §12](SPAWN-6A/D01-dynamicspawn.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| DynamicSpawn | D1-C6 | Parar, zerar velocidade, acertar chão e malha antes de mover. | [D01 §12](SPAWN-6A/D01-dynamicspawn.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| DynamicSpawn | D1-C7 | Limpeza parcial e silenciosa depois de mover. | [D01 §12](SPAWN-6A/D01-dynamicspawn.md) | não medido | Refazer | não | a definir | ⚪ |
| DynamicSpawn | D1-C8 | Um membro decide pelo grupo todo. | [D01 §12](SPAWN-6A/D01-dynamicspawn.md) | não medido | Refazer | não | a definir | ⚪ |
| DynamicSpawn | D1-C9 | Mover sem olhar o que o bot faz. | [D01 §12](SPAWN-6A/D01-dynamicspawn.md) | não medido | Refazer | não | a definir | ⚪ |
| DynamicSpawn | D1-C10 | Qualquer mod pode mover o bot sem avisar. | [D01 §12](SPAWN-6A/D01-dynamicspawn.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| DynamicSpawn | D1-C11 | Bolha contra vida própria do bot. | [D01 §12](SPAWN-6A/D01-dynamicspawn.md) | não medido | Decidido | não | a definir | ⚪ |
| DynamicSpawn | D1-C12 | Corpo pode virar mochila ou sumir. | [D01 §12](SPAWN-6A/D01-dynamicspawn.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| DynamicSpawn | D1-C13 | Grupo do jogo aberto, por zona e papel. | [D01 §12](SPAWN-6A/D01-dynamicspawn.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| DynamicSpawn | D1-C14 | Grupo pode ter dois chefes, ou nenhum. | [D01 §12](SPAWN-6A/D01-dynamicspawn.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| DynamicSpawn | D1-C15 | Dificuldade sorteada quando o SAIN não está. | [D01 §12](SPAWN-6A/D01-dynamicspawn.md) | não medido | Decidir depois | não | a definir | ⚪ |
| DynamicSpawn | D1-C16 | Bot nasce ao lado de inimigo. | [D01 §12](SPAWN-6A/D01-dynamicspawn.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| DynamicSpawn | D1-C17 | Outro mod limpa IA por nome de componente. | [D01 §12](SPAWN-6A/D01-dynamicspawn.md) | não medido | Decidir depois | não | a definir | ⚪ |
| DynamicSpawn | D1-C18 | Pausar trabalho novo enquanto jogador entra. | [D01 §12](SPAWN-6A/D01-dynamicspawn.md) | não medido | Decidir depois | não | a definir | ⚪ |
| ABPS | B1-C1 | Lista própria de membros, válida antes de o jogo registrar o grupo. | [B01 §11](SPAWN-6A/B01-abps.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ABPS | B1-C2 | Vínculo por perfil, não por zona. | [B01 §11](SPAWN-6A/B01-abps.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ABPS | B1-C3 | Reserva de lugar antes da ação, com saída garantida. | [B01 §11](SPAWN-6A/B01-abps.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ABPS | B1-C4 | Distância de todos, não só dos humanos. | [B01 §11](SPAWN-6A/B01-abps.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ABPS | B1-C5 | Ponto de referência do motor do jogo gravado só na criação. | [B01 §11](SPAWN-6A/B01-abps.md) | não medido | Decidir depois | não | a definir | ⚪ |
| ABPS | B1-C6 | Listas de vivos por tipo, mantidas por nascimento e morte. | [B01 §11](SPAWN-6A/B01-abps.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ABPS | B1-C7 | Bot que some sem morrer. | [B01 §11](SPAWN-6A/B01-abps.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ABPS | B1-C8 | Zona do bot pode mentir. | [B01 §11](SPAWN-6A/B01-abps.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ABPS | B1-C9 | Humano entra depois do início. | [B01 §11](SPAWN-6A/B01-abps.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| ABPS | B1-C10 | Quem cuida da hostilidade sem QuestingBots e ABPS. | [B01 §11](SPAWN-6A/B01-abps.md) | não medido | Decidido | não | a definir | ⚪ |
| ABPS | B1-C11 | Esperar travando a thread. | [B01 §11](SPAWN-6A/B01-abps.md) | não medido | Refazer | não | a definir | ⚪ |
| ABPS | B1-C12 | Reescrever método interno do jogo para mudar um detalhe. | [B01 §11](SPAWN-6A/B01-abps.md) | não medido | Refazer | não | a definir | ⚪ |
| ABPS | B1-C13 | Medir pelo centro dos jogadores. | [B01 §11](SPAWN-6A/B01-abps.md) | não medido | Refazer | não | a definir | ⚪ |
| ABPS | B1-C14 | Plano de ondas e scav de jogador. | [B01 §11](SPAWN-6A/B01-abps.md) | não medido | Decidir depois | não | a definir | ⚪ |
| APBS | P1-C1 | Equipamento chega pronto, sem explicação. | [P01 §10](SPAWN-6A/P01-apbs.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| APBS | P1-C2 | Nível não mede força. | [P01 §10](SPAWN-6A/P01-apbs.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| APBS | P1-C3 | Braçadeira não indica facção. | [P01 §10](SPAWN-6A/P01-apbs.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| APBS | P1-C4 | Bot com arma curta e arma longa. | [P01 §10](SPAWN-6A/P01-apbs.md) | não medido | Decidir depois | não | a definir | ⚪ |
| APBS | P1-C5 | Luz, laser e visão noturna com estado só inicial. | [P01 §10](SPAWN-6A/P01-apbs.md) | não medido | Decidir depois | não | a definir | ⚪ |
| APBS | P1-C6 | Chave real pode existir na mochila. | [P01 §10](SPAWN-6A/P01-apbs.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| APBS | P1-C7 | Arma gasta falha mais. | [P01 §10](SPAWN-6A/P01-apbs.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| APBS | P1-C8 | Quest só como equipamento. | [P01 §10](SPAWN-6A/P01-apbs.md) | não medido | Decidir depois | não | a definir | ⚪ |
| APBS | P1-C9 | Cinto pelo slot de braçadeira. | [P01 §10](SPAWN-6A/P01-apbs.md) | não medido | Decidir depois | não | a definir | ⚪ |
| APBS | P1-C10 | Nível da raid em coop e headless. | [P01 §10](SPAWN-6A/P01-apbs.md) | não medido | Decidir depois | não | a definir | ⚪ |
| BeltSlot | T1-C1 | Bot nascer com cinto é configuração, não IA. | [C01 §10](CINTO-6B/C01-cinto.md) | não medido | Decidir depois | não | a definir | ⚪ |
| BeltSlot | T1-C2 | Cinto entra na ficha do bot. | [C01 §10](CINTO-6B/C01-cinto.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| BeltSlot | T1-C3 | Remédio e munição solta no cinto ficam fora das rotinas do jogo. | [C01 §10](CINTO-6B/C01-cinto.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| BeltSlot | T1-C4 | Lista de alcance muda com mod instalado. | [C01 §10](CINTO-6B/C01-cinto.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| BeltSlot | T1-C5 | Bot pode recarregar da mochila com o UseItemsFromAnywhere. | [C01 §10](CINTO-6B/C01-cinto.md) | não medido | Decidir depois | não | a definir | ⚪ |
| BeltSlot | T1-C6 | Vestir cinto no saque, por regras gerais do jogo. | [C01 §10](CINTO-6B/C01-cinto.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| BeltSlot | T1-C7 | Slot pode estar apagado, e item pode ser impossível de tirar. | [C01 §10](CINTO-6B/C01-cinto.md) | não medido | Aproveitar a lógica | não | a definir | ⚪ |
| BeltSlot | T1-C8 | Conteúdo do cinto no convidado. Respondido: aparece certo, o convidado recebe o equipamento inteiro na morte (F9-C2). | [C01 §10](CINTO-6B/C01-cinto.md), [F09 §4](FIKA/F09-pacotes-mundo.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F1-C1 | O FIKA diz o papel do computador numa propriedade estática. | [F01 §10](FIKA\F01-entrada-config-api.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F1-C2 | Todo humano está no grupo `Fika`. | [F01 §10](FIKA\F01-entrada-config-api.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F1-C3 | Eventos do FIKA sem cancelamento e sem proteção. | [F01 §10](FIKA\F01-entrada-config-api.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F1-C4 | Opções locais do FIKA só existem segundos depois de abrir. | [F01 §10](FIKA\F01-entrada-config-api.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F1-C5 | O FIKA baixa as dificuldades de bot do servidor ao abrir. | [F01 §10](FIKA\F01-entrada-config-api.md) | não medido | Decidir depois | não | a definir | ⚪ |
| FIKA | F1-C6 | O servidor pode exigir a mesma DLL em todos. | [F01 §10](FIKA\F01-entrada-config-api.md) | não medido | Decidir depois | não | a definir | ⚪ |
| FIKA | F1-C7 | Raid solo e headless podem criar a raid sem `CreateMatch`. | [F01 §10](FIKA\F01-entrada-config-api.md) | não medido | Decidir depois | não | a definir | ⚪ |
| FIKA | F1-C8 | Patch de bolsa no chão ligado duas vezes no fork. | [F01 §10](FIKA\F01-entrada-config-api.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F1-C9 | Trava de item do fork pode recusar o saque de bot. | [F01 §10](FIKA\F01-entrada-config-api.md) | não medido | Decidir depois | não | a definir | ⚪ |
| FIKA | F2-C1 | Com FIKA, toda raid é coop e o host tem o único controlador de bots. | [F02 §12](FIKA\F02-partida-raid.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F2-C2 | Bot só nasce depois que todos os convidados carregam o modelo, até 120 s. | [F02 §12](FIKA\F02-partida-raid.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F2-C3 | A atualização dos bots passa pelo `BotStateManager`. | [F02 §12](FIKA\F02-partida-raid.md) | não medido | Decidir depois | não | a definir | ⚪ |
| FIKA | F2-C4 | Erro ao destruir personagem trava o fim da raid. | [F02 §12](FIKA\F02-partida-raid.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F2-C5 | Jogador extraído fica 500 m acima, e espectador morto 75 m abaixo. | [F02 §12](FIKA\F02-partida-raid.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F2-C6 | "Nível da raid" do APBS é do último a entrar; o nível dos PMCs vem de quem pede o bot (errata de 2026-11-08, §6). | [F02 §12](FIKA\F02-partida-raid.md) | não medido | Decidir depois | não | a definir | ⚪ |
| FIKA | F2-C7 | Item jogado e granada de bot são sincronizados pelo host. | [F02 §12](FIKA\F02-partida-raid.md) | não medido | Decidir depois | não | a definir | ⚪ |
| FIKA | F2-C8 | Minas e arames rodam no host. | [F02 §12](FIKA\F02-partida-raid.md) | não medido | Decidir depois | não | a definir | ⚪ |
| FIKA | F2-C9 | Jogador recém-nascido pode estar imune no fork. | [F02 §12](FIKA\F02-partida-raid.md) | não medido | Decidir depois | não | a definir | ⚪ |
| FIKA | F3-C1 | O FIKA não desliga bot por distância. O convidado copia o ligado e desligado do host. | [F03 §12](FIKA\F03-bots-host.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F3-C2 | O laço dos bots é o `method_0` do jogo, a cada frame, chamado pelo `BotStateManager`. | [F03 §12](FIKA\F03-bots-host.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F3-C3 | Posição de todos os bots vai em lote, a `SendRate` por segundo. Bot desligado não envia. | [F03 §12](FIKA\F03-bots-host.md) | não medido | Decidir depois | não | a definir | ⚪ |
| FIKA | F3-C4 | Operação de inventário do bot vai à rede antes da conferência. | [F03 §12](FIKA\F03-bots-host.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F3-C5 | O FIKA trava o tiro por 0,7 s depois de encher carregador. | [F03 §12](FIKA\F03-bots-host.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F3-C6 | Arame plantado por bot não vai como operação. | [F03 §12](FIKA\F03-bots-host.md) | não medido | Decidir depois | não | a definir | ⚪ |
| FIKA | F3-C7 | Fala de bot chega ao convidado. | [F03 §12](FIKA\F03-bots-host.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F3-C8 | Tiro de convidado em bot só faz o bot reagir no host. O dano vem de pacote. | [F03 §12](FIKA\F03-bots-host.md) | não medido | Decidir depois | não | a definir | ⚪ |
| FIKA | F3-C9 | Inscrever convidado como inimigo falha em silêncio se o mundo ainda não o reconhece vivo. | [F03 §12](FIKA\F03-bots-host.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F3-C10 | Bot devolvido ao pool manda "desligou" e "apagou", e o convidado limpa. Só na raid em andamento. | [F03 §12](FIKA\F03-bots-host.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F3-C11 | No headless todo bot conta como visível e não há som. | [F03 §12](FIKA\F03-bots-host.md) | não medido | Decidir depois | não | a definir | ⚪ |
| FIKA | F3-C12 | Vida e efeitos do bot vão para o convidado. A morte vai pelo pacote de corpo. | [F03 §12](FIKA\F03-bots-host.md) | não medido | Decidir depois | não | a definir | ⚪ |
| FIKA | F4-C1 | O FIKA substitui 46 métodos de personagem sem chamar o jogo, entre eles tiro, troca de mão e início de porta. | [F04 §13](FIKA\F04-jogador-host.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F4-C2 | O pacote de dano de convidado passa pelo `ApplyDamageInfo` do jogo, que marca o agressor e avisa os bots. | [F04 §13](FIKA\F04-jogador-host.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F4-C3 | Errata de 2026-11-06: tiro de bot em convidado é decidido no host, contra a cópia do convidado no host. | [F04 §13](FIKA\F04-jogador-host.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F4-C4 | Porta: o bot do jogo manda só a execução e sem chave. Com chave, o número vai no pacote. | [F04 §13](FIKA\F04-jogador-host.md) | não medido | Decidir depois | não | a definir | ⚪ |
| FIKA | F4-C5 | O corpo leva o equipamento serializado do host na hora da morte. | [F04 §13](FIKA\F04-jogador-host.md) | não medido | Decidir depois | não | a definir | ⚪ |
| FIKA | F4-C6 | Animação de visão noturna, viseira, mochila e bipé não vai por pacote de gesto. | [F04 §13](FIKA\F04-jogador-host.md) | não medido | Decidir depois | não | a definir | ⚪ |
| FIKA | F4-C7 | Cache de armadura não é refeito com troca de placa dentro do colete. | [F04 §13](FIKA\F04-jogador-host.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F4-C8 | Humano caído está vivo e imune. | [F04 §13](FIKA\F04-jogador-host.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F4-C9 | No fork, bot com a mão ocupada pode ocupar arma fixa. No original, não pode. | [F04 §13](FIKA\F04-jogador-host.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F5-C1 | No convidado, cada bot é uma cópia sem cérebro que repete os instantâneos do host. | [F05a §11](FIKA\F05a-personagem-observado.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F5-C2 | Dano de bot é decidido no host, contra a cópia interpolada do convidado. O tiro copiado no convidado é visual. | [F05a §11](FIKA\F05a-personagem-observado.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F5-C3 | Dano de convidado em bot é decidido no convidado e chega por pacote. | [F05a §11](FIKA\F05a-personagem-observado.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F5-C4 | Inclinação, passo lateral, postura, deitado e fogo cego aparecem no convidado. A posição da arma é refeita na cópia. | [F05a §11](FIKA\F05a-personagem-observado.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F5-C5 | Teleporte de bot aparece como deslize de cerca de 50 ms. | [F05a §11](FIKA\F05a-personagem-observado.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F5-C6 | Porta aberta por bot abre no convidado com animação de mão. Com chave, a chave precisa estar no inventário da cópia. | [F05a §11](FIKA\F05a-personagem-observado.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F5-C7 | No host, a cópia do convidado move o corpo pelo jogo, e os bots ouvem e veem isso. | [F05a §11](FIKA\F05a-personagem-observado.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F5-C8 | No headless, toda cópia conta como visível. | [F05a §11](FIKA\F05a-personagem-observado.md) | não medido | Decidir depois | não | a definir | ⚪ |
| FIKA | F6-C1 | A arma, a granada e a faca do bot usam os controladores do cliente, que mandam tudo por pacote. | [F06 §10](FIKA\F06-convidado-maos.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F6-C2 | Lanterna, laser, mira, mira óptica e ombro esquerdo do bot chegam ao convidado. | [F06 §10](FIKA\F06-convidado-maos.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F6-C3 | Cada tiro de cada bot é um pacote confiável para cada convidado. | [F06 §10](FIKA\F06-convidado-maos.md) | não medido | Decidir depois | não | a definir | ⚪ |
| FIKA | F6-C4 | Pedido de recarga recusado fica sem resposta. | [F06 §10](FIKA\F06-convidado-maos.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F6-C5 | A animação de plantar arame do bot chega ao convidado. A operação de inventário, não. | [F06 §10](FIKA\F06-convidado-maos.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F6-C6 | O convidado só executa o próprio inventário depois de o host autorizar. | [F06 §10](FIKA\F06-convidado-maos.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F6-C7 | Dano de explosão é calculado na máquina de quem é atingido. ⚠️ Errata de 2026-11-08: vale para onda de choque, atordoamento e cegueira; estilhaço segue a regra da bala (F10-C1). | [F06 §10](FIKA\F06-convidado-maos.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F6-C8 | A chave usada por bot existe no convidado. | [F06 §10](FIKA\F06-convidado-maos.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F7-C1 | Posição de bot: 40 bytes, `SendRate` vezes por segundo, para cada convidado. Até 28 bots por pacote. | [F07 §11](FIKA\F07-rede.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F7-C2 | O host envia no máximo um lote por frame, e travada vira rajada e mais atraso para todos. | [F07 §11](FIKA\F07-rede.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F7-C3 | O convidado vê os bots 50 a 250 ms atrás, mais meia viagem. O host vê os convidados igual. | [F07 §11](FIKA\F07-rede.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F7-C4 | Tudo o que é confiável divide uma fila por convidado. | [F07 §11](FIKA\F07-rede.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F7-C5 | Erro num pacote perde o frame de rede inteiro no original. | [F07 §11](FIKA\F07-rede.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F7-C6 | Código chamado de dentro de um tratador de pacote derruba o frame se lançar erro. | [F07 §11](FIKA\F07-rede.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F7-C7 | O gerente de rede é trocado a cada raid, menos no trânsito. | [F07 §11](FIKA\F07-rede.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F7-C8 | Operação de inventário de personagem ainda não criado no convidado se perde no original. | [F07 §11](FIKA\F07-rede.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F7-C9 | O FIKA registra no log o total de pacotes, bytes e perda da sessão, e mostra o FPS do host aos convidados. | [F07 §11](FIKA\F07-rede.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F7-C10 | Canal de rede separado não funciona pela API do FIKA: ela não tem parâmetro de canal, e o host repassa tudo pelo canal 0. O TRL-SpeakFromTarkov chegou à mesma conclusão em 2026-09-09. | [F07 §11](FIKA\F07-rede.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F7-C11 | O FIKA só aceita envio pela thread principal, e toda ação do bot vira pacote. | [F07 §11](FIKA\F07-rede.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F7-C12 | O TRL-SpeakFromTarkov, no host, transforma a voz do jogador em som para os bots e força uma resposta de todo bot no raio: alerta e fala de combate, PMC incluído. | [F07 §11](FIKA\F07-rede.md) | não medido | Decidir depois | não | a definir | ⚪ |
| FIKA | F8-C1 | A mão e o corpo do bot mandam pela rede tudo o que fazem, em 48 tipos de pacote. | [F08 §12](FIKA\F08-pacotes-jogador-arma.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F8-C2 | Gesto pelo corpo chega ao convidado. Gesto pela mão, não. | [F08 §12](FIKA\F08-pacotes-jogador-arma.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F8-C3 | Fala de bot chega, e só toca se a cópia estiver ligada e viva. | [F08 §12](FIKA\F08-pacotes-jogador-arma.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F8-C4 | Estado da visão noturna chega por inventário; a animação, não. | [F08 §12](FIKA\F08-pacotes-jogador-arma.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F8-C5 | Tiro: cerca de 58 bytes para cada convidado, um pacote confiável por disparo. | [F08 §12](FIKA\F08-pacotes-jogador-arma.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F8-C6 | Destrancar só na execução é aplicado na cópia sem procurar chave. | [F08 §12](FIKA\F08-pacotes-jogador-arma.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F8-C7 | No headless a cópia não anima pulo de obstáculo. | [F08 §12](FIKA\F08-pacotes-jogador-arma.md) | não medido | Decidir depois | não | a definir | ⚪ |
| FIKA | F8-C8 | Estado fora do instantâneo e fora dos pacotes não chega. | [F08 §12](FIKA\F08-pacotes-jogador-arma.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F9-C1 | Bot nasce no convidado com o perfil inteiro, e o host reenvia quem faltar. | [F09 §10](FIKA\F09-pacotes-mundo.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F9-C2 | Na morte, o convidado recebe o equipamento inteiro do host, cinto incluído. | [F09 §10](FIKA\F09-pacotes-mundo.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F9-C3 | Destrancar só na execução é aplicado no convidado sem chave. | [F09 §10](FIKA\F09-pacotes-mundo.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F9-C4 | A queda do corpo não é sincronizada. | [F09 §10](FIKA\F09-pacotes-mundo.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F9-C5 | Mina explodida, arame plantado e arame desarmado chegam ao convidado. | [F09 §10](FIKA\F09-pacotes-mundo.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F9-C6 | Lâmpada e janela têm o mesmo estado para todos. | [F09 §10](FIKA\F09-pacotes-mundo.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F9-C7 | O bot recém-criado vai direto ao ponto de nascimento no convidado, sem deslizar. | [F09 §10](FIKA\F09-pacotes-mundo.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F9-C8 | O fork acrescenta pacotes que exigem todos na mesma versão. | [F09 §10](FIKA\F09-pacotes-mundo.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F10-C1 | Estilhaço segue a regra da bala; onda de choque, atordoamento e cegueira são do computador de quem é atingido. | [F10 §12](FIKA\F10-mundo.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F10-C2 | Campo minado: dano errado ou ausente conforme quem pisa, e erro de nulo com cópia por perto. | [F10 §12](FIKA\F10-mundo.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F10-C3 | Mina direcional, arame, foguete e artilharia rodam no host. | [F10 §12](FIKA\F10-mundo.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F10-C4 | No Lighthouse com FIKA, ferir Rogue na zona não marca agressor. | [F10 §12](FIKA\F10-mundo.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F10-C5 | Dificuldade dos bots é a baixada do servidor, carregada uma vez, e a carga quebra se o download falhar. | [F10 §12](FIKA\F10-mundo.md) | não medido | Decidir depois | não | a definir | ⚪ |
| FIKA | F10-C6 | O teste de distância de nascimento usa todos os humanos. | [F10 §12](FIKA\F10-mundo.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F10-C7 | Itens jogados com física são sincronizados por quem joga, até parar. | [F10 §12](FIKA\F10-mundo.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F10-C8 | O gerente de saídas do FIKA não extrai bot. | [F10 §12](FIKA\F10-mundo.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F10-C9 | A proteção de nascimento só existe no fork e zera o fator de dano do jogador; um trapaceiro com modo deus produz o mesmo efeito. | [F10 §12](FIKA\F10-mundo.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F11-C1 | Cada bot que nasce custa uma compressão maior do que precisava no host. | [F11 §7](FIKA\F11-serializacao-modelos.md) | não medido | Decidir depois | não | a definir | ⚪ |
| FIKA | F11-C2 | Operação de inventário de tipo desconhecido desalinha a rede. | [F11 §7](FIKA\F11-serializacao-modelos.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F11-C3 | O FIKA original tem o próprio caído, configurável, inclusive se tiro na cabeça mata. | [F11 §7](FIKA\F11-serializacao-modelos.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F11-C4 | Dificuldade dos bots e configuração vêm do servidor por HTTP ao abrir. | [F11 §7](FIKA\F11-serializacao-modelos.md) | não medido | Decidir depois | não | a definir | ⚪ |
| FIKA | F12a-C1 | Placa de nome e barra de vida só para humanos. | [F12a §6](FIKA\F12a-interface.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F12a-C2 | O painel de depuração do FIKA mostra os bots vivos a cada 5 s. | [F12a §6](FIKA\F12a-interface.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F12b-C1 | A voz do FIKA não avisa a audição dos bots. | [F12b §6](FIKA\F12b-camera-voz-console.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F12b-C2 | O modo deus do FIKA é o fator de dano zero. | [F12b §6](FIKA\F12b-camera-voz-console.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F12b-C3 | Comandos de bot e "simular atraso" só existem na versão de depuração. | [F12b §6](FIKA\F12b-camera-voz-console.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F13-C1 | A visão dos bots não depende de gráfico, e a animação dos corpos é forçada no headless. | [F13 §8](FIKA\F13-headless.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F13-C2 | A luz das lâmpadas não existe no headless. | [F13 §8](FIKA\F13-headless.md) | não medido | Decidido | não | a definir | ⚪ |
| FIKA | F13-C3 | Por padrão nenhum bot dorme no headless. | [F13 §8](FIKA\F13-headless.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F13-C4 | O headless roda a 60 quadros por segundo por padrão. | [F13 §8](FIKA\F13-headless.md) | não medido | Nada a fazer | não | a definir | ⚪ |
| FIKA | F13-C5 | O perfil do headless é novo, sem quests. | [F13 §8](FIKA\F13-headless.md) | não medido | Nada a fazer | não | a definir | ⚪ |
