---
title: SAIN — Índice de achados
date: 2026-11-04
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-04)
---

# SAIN — Índice de achados

> Uma linha por conclusão ou achado dos blocos aprovados, para consultar sem reler os blocos (procedimento §5, etapa 5, passo 4).
> - **Temas:** `desempenho`, `memória`, `tática`, `realismo`, `Fika`, `mods`, `defeito`, `morto` (código sem efeito). Nas conclusões, foram marcados por script a partir do texto, então servem para busca, não como classificação fina.
> - Tudo aqui é **descoberta**: nenhum item vira backlog antes do fim da reanálise.
> - Busca rápida: `grep -n "morto" 91-indice-achados.md`.

## Achados de maior peso

| # | Achado | Código | Bloco | Temas |
|---|---|---|---|---|
| A-01 | Não existe decisão de avançar: a função existe e nada a chama | `shallMoveToEngage` (`SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:408`) | [S09](S09-decisao-combate.md) | tática, defeito, morto |
| A-02 | Só uma das quatro agressividades do editor funciona | `GlobalAggression` (`SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:61`) | [S14b](S14b-config-bot-personalidades.md) | tática, morto |
| A-03 | Fork esquece aos 20 s, antes do tempo de busca da maioria | — | [S11](S11-grupo-busca-fala.md) | tática, defeito |
| A-04 | Ensurdecimento por tiro invertido: não funciona | `IsBotDeafened` (`SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:29`) | [S05](S05-audicao.md) | realismo, defeito |
| A-05 | Destravamento desligado: corrotina vazia por bot, todo frame | — | [S08](S08-movimento.md) | desempenho, defeito, morto |
| A-06 | Cirurgia: o ramo com kit nunca roda; a cura grátis vem do `Stop` | `AreaClearForSurgery` (`SAIN/Classes/Bot/Medical/BotSurgery.cs:34`) | [S12](S12-medicina-extracao-ambiente.md) | realismo, defeito |
| A-07 | Alvo do jogo apagado depois de 2 minutos de raid | — | [S09](S09-decisao-combate.md) | tática, defeito |
| A-08 | Pontuação de tiros na cobertura vem 40 a 120, não 1 a 3 | — | [S07](S07-cobertura.md) | tática, defeito |
| A-09 | Distância do tiro usa a do olho, por erro de digitação | `weaponDist` (`SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:163`) | [S04](S04-visao-luz.md) | defeito |
| A-10 | Folhagem bloqueia a visão: bot dentro da moita fica cego | `_losParams` (`SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:15`) | [S04](S04-visao-luz.md) | realismo, tática, defeito |
| A-11 | Limite de IA do original não economiza CPU | `CheckAILimit` (`SAIN/Classes/Bot/SAINAILimit.cs:26`) | [S02](S02-ciclo-de-vida-custo.md) | desempenho |
| A-12 | Bots vanilla surdos, bots do SAIN com duas audições | — | [S05](S05-audicao.md) | realismo, defeito |
| A-13 | Fator de mira 1,25 fixo: mira cerca de 20% mais rápida | — | [S06](S06-estado-por-inimigo.md) | realismo, defeito |
| A-14 | 16 cérebros sem camada do SAIN | — | [S01](S01-entrada-registro-interop.md) | mods, desempenho |
| A-15 | Atraso de reação ao ouvir e fala de grupo: configuração sem efeito | — | [S14a](S14a-config-global.md) | morto |
| A-16 | Braço ferido não aumenta o recuo | — | [S12](S12-medicina-extracao-ambiente.md) | realismo, defeito |
| A-17 | Poder do equipamento reescrito para todos os jogadores | `ReCalcPowerOfEquipment` (`SAIN/Classes/Player/Equipment/EquipmentClass.cs:73`) | [S14a](S14a-config-global.md) | tática |
| A-18 | Posição na malha usa x e z do jogador, e o caminho pode sair de fora da malha | — | [S13](S13-patches-gerais-utilitarios.md) | defeito, tática |
| A-19 | Editor mostra opções que não fazem nada | — | [S15](S15-editor-presets.md) | morto |
| A-20 | Custo total medido (8 a 10 FPS a mais que o vanilla), mas não por sistema: os ganchos do BotMeter não pegam o SAIN | — | [S02](S02-ciclo-de-vida-custo.md) | desempenho |

## Conclusões dos blocos

| # | Conclusão | Ação | Bloco | Temas |
|---|---|---|---|---|
| S1-C1 | Registro por nome de cérebro e de camada, com listas genéricas: 16 cérebros sem cobertura, nomes inexistentes, pedido de luta vanilla esquecido. | **Gerar** o registro do Cortex a partir da tabela `00a` (script), por cérebro, com teste que falha se um nome não existir. | [S01 §12](S01-entrada-registro-interop.md) | tática, defeito |
| S1-C2 | Camadas vanilla acima do combate (`Malfunction`, `FightReqNull`, `Warn`, `Exfiltration`, lutas de boss) seguram o bot fora do SAIN. | **Decidir por camada** no desenho do Cortex (S03 traz o efeito): remover, manter abaixo ou integrar. | [S01 §12](S01-entrada-registro-interop.md) | memória |
| S1-C3 | A API de outros mods de fato usada: `ExtractBot`, `TrySetExfilForBot`, `IgnoreHearing` (QuestingBots) e `BotManagerComponent.Bots`/`Info.Personality` (ORBIT). | **Oferecer** essas entradas no Cortex (ou combinar novas com os autores). Não copiar o `SAINInterop` com nome errado nem a comparação invertida. | [S01 §12](S01-entrada-registro-interop.md) | mods, defeito |
| S1-C4 | Todos os patches sempre ligados (descoberta automática). | **Registrar patches explicitamente**, com opção de desligar por sistema (medição A/B pelo BotMeter). | [S01 §12](S01-entrada-registro-interop.md) | desempenho |
| S1-C5 | IA só no host no FIKA; teste de cliente por reflexão todo frame. | **Copiar** a regra "só no host" e a técnica do fork (delegado). | [S01 §12](S01-entrada-registro-interop.md) | desempenho, Fika |
| S1-C6 | Presets de fábrica montados em código; personalizado mesclado sobre o padrão. | **Mapear no S14** os valores que mudam a agressividade antes de comparar com a config personalizada. | [S01 §12](S01-entrada-registro-interop.md) | geral |
| S1-C7 | Mod de servidor dispensável (só apelidos → personalidade). | Nada a fazer. | [S01 §12](S01-entrada-registro-interop.md) | geral |
| S2-C1 | O custo do SAIN está no tick do mundo, nas peças por bot e nas corrotinas de job, e nunca foi medido. | **Corrigir o BotMeter** (§10) e medir de novo SAIN × vanilla antes de fechar o orçamento do Cortex. É a medição que decide quanto o Cortex precisa ganhar. | [S02 §13](S02-ciclo-de-vida-custo.md) | desempenho |
| S2-C2 | Peças sem intervalo próprio, rodando todo frame. | No Cortex, **todo sistema declara frequência e orçamento** (agendador central por fatias, como previsto nas diretrizes de desempenho), sem `ManualUpdate` livre por frame. | [S02 §13](S02-ciclo-de-vida-custo.md) | desempenho |
| S2-C3 | O LOD do fork funciona e é a técnica certa, mas só corta bots longe. | **Copiar** o LOD com despertar imediato e **estender** às peças de combate (frequência por distância e visibilidade, não liga/desliga). | [S02 §13](S02-ciclo-de-vida-custo.md) | desempenho |
| S2-C4 | Coleções de jogadores que não encolhem; pares jogador×jogador todo frame. | **Uma lista viva só**, com remoção na morte; distâncias e direções em lote a frequência fixa (10–20 Hz), não todo frame. | [S02 §13](S02-ciclo-de-vida-custo.md) | desempenho, memória |
| S2-C5 | Busca de caminho direta por inimigo, fora do controle do vanilla. | Passar **toda** busca de caminho do Cortex por um serviço único com orçamento por frame (liga com D-05 do EFT núcleo e WO1 do Waypoints). | [S02 §13](S02-ciclo-de-vida-custo.md) | desempenho, tática, mods |
| S2-C6 | Raios em lote com direção crua e alcance 1. | **Testar em jogo** (§8.9) e, no Cortex, montar sempre o comando com direção normalizada e comprimento real. | [S02 §13](S02-ciclo-de-vida-custo.md) | desempenho |
| S2-C7 | Componente completo para bots sem camada do SAIN. | O Cortex só cria estado para bots que ele realmente comanda (registro gerado do S01, S1-C1). | [S02 §13](S02-ciclo-de-vida-custo.md) | geral |
| S2-C8 | Singletons que seguram a raid anterior. | Zerar tudo no fim da raid (o fork já faz parte). | [S02 §13](S02-ciclo-de-vida-custo.md) | memória |
| S3-C1 | Camadas finas que só traduzem a decisão. | **Copiar a ideia:** no Cortex, a camada BigBrain é só hospedeira (BIGBRAIN O1), e a decisão fica num sistema próprio. | [S03 §11](S03-camadas.md) | mods |
| S3-C2 | Avanço a mais de 40 m com a ordem de correr comentada. | **Corrigir no desenho:** avanço de longe com rota coberta (lances, cobertura em cobertura), não ficar parado. | [S03 §11](S03-camadas.md) | tática, morto |
| S3-C3 | Decisões sem ação (cercar, recuar em lances, espalhar, segurar posição, flanquear, caçar) e arquivos vazios de flanco e caça. | São **táticas que o SAIN prometeu e não fez**. Entram como candidatas do Cortex (doutrina CQB, emboscada, escalonamento em campo aberto). | [S03 §11](S03-camadas.md) | tática, morto |
| S3-C4 | Cura de graça na cirurgia. | **Não copiar.** No Cortex, a cura usa itens e tempo de verdade (ICM). | [S03 §11](S03-camadas.md) | realismo, mods |
| S3-C5 | Pulo só no rush; bunny hop por personalidade. | Avaliar no S08 (pergunta 1 do Waypoints); pulo como parte do movimento, não só do rush. | [S03 §11](S03-camadas.md) | mods |
| S3-C6 | SAIN não freia o LootingBots em combate. | Decidir na análise de interop do LootingBots (saque embutido × LootingBots). | [S03 §11](S03-camadas.md) | mods |
| S3-C7 | Fork: parar de atirar em cobertura contra ameaça não vista. | **Não adotar** sem medir; vai contra a meta "agressivo e perigoso". | [S03 §11](S03-camadas.md) | desempenho, tática |
| S4-C1 | Pilotar a visão vanilla em vez de reescrever: o medidor, a memória e o grupo do jogo continuam funcionando. | **Copiar** a abordagem: o Cortex dirige o `CheckLookEnemy` com orçamento próprio (agendador, S2-C2) e corta o raio vanilla com raios em lote. | [S04 §9](S04-visao-luz.md) | desempenho, tática, realismo |
| S4-C2 | Fatores de percepção ricos (hora, clima, luz, movimento, postura, altura, periferia, roupa, terceiro inimigo). | **Copiar a ideia**, com fórmulas revistas: sem a borda zero (§4.3), ofuscamento com gradiente de verdade (§3.3), e valores no preset documentados (S14). | [S04 §9](S04-visao-luz.md) | realismo |
| S4-C3 | `NoAIESPPatch` cega o vanilla para "inimigo mirando em mim", que é informação legítima. | **Não copiar.** No Cortex, "o inimigo está mirando em mim" é uma entrada tática (sair da cobertura mirada, recuar), como o próprio SAIN usa internamente. | [S04 §9](S04-visao-luz.md) | tática, realismo |
| S4-C4 | Mira padrão em tronco e pernas, cabeça só por opção. | Decidir por papel e personalidade no S10/S14; documentar o padrão. | [S04 §9](S04-visao-luz.md) | realismo |
| S4-C5 | Bloqueio de tiro por cenário no fork. | **Medir** antes de adotar; supressão contra cobertura é tática do Cortex (doutrina). | [S04 §9](S04-visao-luz.md) | desempenho, tática |
| S4-C6 | Estado de lanterna relido só na troca de luz. | No Cortex, reler também na troca de arma (evento de mãos). | [S04 §9](S04-visao-luz.md) | geral |
| S5-C1 | Som próprio com fila, tempo de viagem do som, ensurdecimento e posição estimada com erro: boas ideias. | **Copiar a ideia**, sem os defeitos: ensurdecimento que funcione, conversas processadas, erro que diminui perto da última posição (fórmula certa). | [S05 §7](S05-audicao.md) | realismo, defeito |
| S5-C2 | Duas audições ao mesmo tempo nos bots do SAIN e nenhuma nos vanilla. | **Uma audição só**: o Cortex desliga a vanilla nos bots dele (a intenção do `HearingSensorPatch`), deixa a vanilla intacta nos outros, e entrega o som com custo limitado (grade espacial, não jogador²). | [S05 §7](S05-audicao.md) | desempenho, realismo |
| S5-C3 | Posição estimada por até 20 buscas de caminho síncronas por som. | Usar a malha amostrada uma vez e o serviço de caminho com orçamento (S2-C5). | [S05 §7](S05-audicao.md) | desempenho, tática, realismo |
| S5-C4 | Todo som de animação vira "recarga" no original e alimenta avanço. | Classificar o som pelo evento real (recarga, checar câmara, mirar). O "inimigo recarregando" é um gatilho tático **real** e deve ser confiável. | [S05 §7](S05-audicao.md) | tática, realismo |
| S5-C5 | Bots longe de humanos não se ouvem (alcances 0). | **Decidir de propósito** quanto bot × bot longe do jogador o Cortex simula. É uma alavanca de desempenho, mas que mude o comportamento por escolha, não por defeito. | [S05 §7](S05-audicao.md) | tática, defeito |
| S5-C6 | Fork: impacto global acorda todos. | **Não copiar**; acordar por evento local (bala perto, som ouvido, colega atingido). | [S05 §7](S05-audicao.md) | realismo |
| S5-C7 | Passos de bots fora do som próprio. | No Cortex, bots também geram passo, corrida e salto no mesmo sistema (furtividade bot × bot e jogador × bot iguais). | [S05 §7](S05-audicao.md) | realismo |
| S6-C1 | Ficha por inimigo com lugares separados (visto, ouvido, do grupo) e ponto visível do caminho para mirar e suprimir. | **Copiar o modelo**, que é o núcleo da percepção tática. | [S06 §12](S06-estado-por-inimigo.md) | tática, realismo |
| S6-C2 | Caminho síncrono por bot × inimigo. | Caminho por **grupo** (uma vez por esquadrão por inimigo) e em serviço com orçamento (S2-C5). | [S06 §12](S06-estado-por-inimigo.md) | desempenho, tática |
| S6-C3 | Vetores de 512/1024 pontos por ficha. | Pontos gerados sob demanda, num buffer compartilhado por frame. | [S06 §12](S06-estado-por-inimigo.md) | desempenho |
| S6-C4 | Escolha de alvo rica, com um erro de índice que derruba o tick. | **Copiar a lógica** com testes; isolar o tick de cada bot (exceção de um bot não para os outros). | [S06 §12](S06-estado-por-inimigo.md) | tática, defeito |
| S6-C5 | Contagem de humanos e assinaturas de morte frágeis. | Contadores derivados da lista (sem incremento manual); assinaturas canceladas na remoção (regra do vazamento: só após `OnDead` para placar e quests, mas aqui é assinatura do bot, não do jogo). | [S06 §12](S06-estado-por-inimigo.md) | memória |
| S6-C6 | Fator de mira 1,25 fixo por defeito (mira ~20% mais rápida). | Recalibrar o tempo de mira do Cortex sem esse bônus escondido (S10, S14); o SAIN "perigoso" que o usuário prefere inclui esse bônus. | [S06 §12](S06-estado-por-inimigo.md) | realismo, defeito |
| S6-C7 | Fork: esquecer aos 20 s mesmo na busca. | **Não adotar** como está. Desengajar é decisão tática (com memória do inimigo), não apagar a ficha. | [S06 §12](S06-estado-por-inimigo.md) | tática, defeito |
| S7-C1 | Cobertura gerada da geometria e da malha atual, com teste de que o colisor fica entre o ponto e o inimigo. | **Copiar a ideia.** Casa com a malha do Waypoints e responde à pergunta 3 (pontos táticos próprios). | [S07 §7](S07-cobertura.md) | tática, mods |
| S7-C2 | Busca por bot, sempre ligada em combate, com caminho síncrono por candidato. | **Por grupo e por região:** um mapa de colisores por área (cache por raid), pontos avaliados em lote (raios em lote) e caminho só para os finalistas, via serviço com orçamento. | [S07 §7](S07-cobertura.md) | desempenho, tática |
| S7-C3 | "Avançar com cobertura" escolhe cobertura atrás. | **Corrigir no desenho:** avanço em lances, de cobertura em cobertura **à frente** (doutrina CQB, escalonamento). | [S07 §7](S07-cobertura.md) | tática |
| S7-C4 | Cobertura "descoberta" por tiros recebidos: boa ideia, com a conta quebrada. | **Copiar** com a conta certa (1 a 3 pontos por tiro) e somar "estou sendo mirado" (S4-C3). | [S07 §7](S07-cobertura.md) | tática, realismo, defeito |
| S7-C5 | Grama e vegetação fora da máscara: o SAIN não usa ocultação, só proteção. | O Cortex separa **cobertura** (para bala) de **ocultação** (vista: mato, sombra, fumaça), útil para furtividade e emboscada. | [S07 §7](S07-cobertura.md) | tática, realismo |
| S7-C6 | Sem cobertura → luta próxima agressiva. | Decidir por doutrina (recuar, suprimir, avançar) em vez de fixo. | [S07 §7](S07-cobertura.md) | tática |
| S8-C1 | Motor próprio por esquinas, dois caminhos preparados, corrida por estamina e urgência. | **Copiar a ideia**, com o caminho pedido a um serviço com orçamento (cálculo assíncrono ou em lote) em vez de `CalculatePath` síncrono por pedido. | [S08 §14](S08-movimento.md) | desempenho, realismo |
| S8-C2 | Destravar só andando; nada para bot parado preso (moita, quina). | Destravamento **por estado**: sem progresso, sem visão útil ou dentro de folhagem → sair para o ponto livre mais próximo (perguntas §4). Teleporte só como último recurso e longe de humanos (a ideia do SAIN está certa, só nunca foi ligada). | [S08 §14](S08-movimento.md) | realismo |
| S8-C3 | Pulo e escalada só como reação. | Ligações na malha para escalada e pulo (Waypoints), usadas pelo planejador de rota. | [S08 §14](S08-movimento.md) | mods |
| S8-C4 | Portas: intervalo quebrado, fecha porta aberta no caminho, nunca arromba. | Memória por porta **compartilhada no grupo**; abrir, arrombar, deixar aberta ou fechar atrás por doutrina (CQB). | [S08 §14](S08-movimento.md) | tática, defeito |
| S8-C5 | Patches que mudam o corpo e o tiro de todos os bots. | O Cortex só mexe nos **seus** bots e decide cada regra (atirar correndo? estamina na mira?) de forma explícita e configurável. | [S08 §14](S08-movimento.md) | realismo |
| S8-C6 | Olhar por fila de prioridades, com terceiro atirador e som. | **Copiar**, e somar **setores de vigia por grupo** (cada membro cobre um lado). | [S08 §14](S08-movimento.md) | tática, realismo |
| S8-C7 | Postura de patrulha do jogo já usada pelo SAIN. | Ponto de partida para as stances do jogador nos bots (Low Ready na patrulha, High Ready ao entrar em cômodo; perguntas §1). | [S08 §14](S08-movimento.md) | geral |
| S8-C8 | Inclinar só pela esquina do caminho do inimigo. | Manter, e somar a inclinação ao **espiar da cobertura** (o SAIN só atira às cegas da cobertura, não espia inclinando). | [S08 §14](S08-movimento.md) | tática, realismo |
| S9-C1 | Não existe decisão de avançar; a padrão é cobertura. | Fila de decisão com **avançar** como saída normal (alcance, iniciativa, doutrina), e cobertura como meio, não como fim. | [S09 §11](S09-decisao-combate.md) | tática |
| S9-C2 | Grupo com duas manobras reais; o resto é enum. | Manobras de grupo como primeira classe: cobrir e avançar, cercar, recuar em lances, segurar setor (CQB). Decididas pelo líder ou pelo grupo, não por bot. | [S09 §11](S09-decisao-combate.md) | tática |
| S9-C3 | "Ficar e atirar" sem limite contra quem não olha. | Limite de exposição e troca de posição depois de atirar. | [S09 §11](S09-decisao-combate.md) | geral |
| S9-C4 | Regras de recarga e cura seguras e bem pensadas. | **Copiar** as tabelas, como dados do preset do Cortex. | [S09 §11](S09-decisao-combate.md) | realismo |
| S9-C5 | Alvo do jogo apagado aos 2 minutos. | Não repetir; se o Cortex limpar estado vanilla, usar idade (`agora − criação`). | [S09 §11](S09-decisao-combate.md) | tática |
| S9-C6 | Decisão a 10 Hz por bot, toda em sequência. | Mesma ideia de prioridade, mas com o grupo decidindo a manobra e o bot só a execução; ritmo menor fora de contato. | [S09 §11](S09-decisao-combate.md) | desempenho, tática |
| S10-C1 | Queda da bala, avanço, tempo de mira por curvas: bom modelo. | **Copiar**, com o fator do equipamento corrigido (S06). | [S10 §10](S10-armas-tiro-granadas.md) | tática, realismo |
| S10-C2 | Tiro substitui o do jogo e cala os eventos vanilla. | Se o Cortex trocar o gatilho, **disparar os mesmos efeitos** do jogo (evento, contadores), ou não trocar. | [S10 §10](S10-armas-tiro-granadas.md) | geral |
| S10-C3 | Supressão por ponto visível do caminho, com níveis de supressão recebida. | **Copiar**; somar supressão **coordenada pelo grupo** (quem suprime, quem avança) e espalhamento moderado. | [S10 §10](S10-armas-tiro-granadas.md) | tática, realismo |
| S10-C4 | Atira em qualquer estado do corpo. | Regra explícita: sem tiro mirado escalando, abrindo porta ou na transição de deitar. | [S10 §10](S10-armas-tiro-granadas.md) | realismo |
| S10-C5 | Granada: boa escolha de alvo (última posição, esquina) e dispersão; percepção de granada generosa. | Copiar o arremesso; percepção de granada pelo mesmo canal de visão e audição do resto, sem atalho por parede. | [S10 §10](S10-armas-tiro-granadas.md) | tática, realismo |
| S10-C6 | Explosão revela o lançador. | Não repetir: a explosão é um som **no estouro**; achar o lançador é trabalho da busca. | [S10 §10](S10-armas-tiro-granadas.md) | tática, realismo |
| S11-C1 | Busca = ir à última posição e parar. | Busca por **área**: dividir os cômodos e cantos em volta da última posição, limpar por ordem (CQB), com o grupo repartindo. | [S11 §9](S11-grupo-busca-fala.md) | tática |
| S11-C2 | Esquecer × buscar desencontrados (fork). | Uma só **máquina de estados do contato** (ativo, perdido, buscando, desengajado), com tempos coerentes entre si e por personalidade. | [S11 §9](S11-grupo-busca-fala.md) | tática, defeito |
| S11-C3 | Repasse por chance, sem setor. | Quadro do grupo (o que cada um sabe), com rádio e distância. O líder distribui setores e manobras. | [S11 §9](S11-grupo-busca-fala.md) | tática |
| S11-C4 | Fala do inimigo vira posição sem parede. | Fala entra pela **audição** (oclusão e distância do S05), como qualquer som. | [S11 §9](S11-grupo-busca-fala.md) | realismo |
| S11-C5 | Voz assumida e `Player.Say` bloqueado. | Expor um caminho de fala para outros mods (ou não bloquear `Player.Say`). | [S11 §9](S11-grupo-busca-fala.md) | mods |
| S11-C6 | Personalidade de esquadrão com agressividade sem uso. | Usar a personalidade do grupo na escolha de manobra (S9-C2). | [S11 §9](S11-grupo-busca-fala.md) | tática, defeito, morto |
| S12-C1 | Cirurgia grátis e sem kit. | **Não copiar** (S3-C4). A cura passa pelo ICM, com item, tempo e animação. | [S12 §10](S12-medicina-extracao-ambiente.md) | realismo, mods |
| S12-C2 | Cura de aliado inexistente. | Papel de "médico" no grupo, usando o ICM (perguntas §1 e §5). | [S12 §10](S12-medicina-extracao-ambiente.md) | tática, realismo, mods, defeito |
| S12-C3 | Ferimento no braço e peso não afetam o bot. | Consequências físicas reais (recuo, inércia, velocidade) para o bot como para o jogador. | [S12 §10](S12-medicina-extracao-ambiente.md) | realismo |
| S12-C4 | Extração com caminho completo, carro coordenado e exclusões. | **Copiar** a lógica (e manter a API que o QuestingBots usa). | [S12 §10](S12-medicina-extracao-ambiente.md) | mods |
| S12-C5 | Clima e hora em visão e audição. | **Copiar** como fatores do sentido, centralizados. | [S12 §10](S12-medicina-extracao-ambiente.md) | realismo |
| S13-C1 | Dificuldade mexida no jogo inteiro (erros de propósito, tiro na cabeça, núcleo) sem opção. | Cada mudança global vira **opção** com padrão documentado, e só nos bots do Cortex quando possível. | [S13 §11](S13-patches-gerais-utilitarios.md) | defeito |
| S13-C2 | Patch que pula o original para todos por um `return` fora do lugar. | Revisão: todo prefixo com "pula" precisa testar "é meu bot?" no mesmo ramo (AP do repositório). | [S13 §11](S13-patches-gerais-utilitarios.md) | realismo, defeito |
| S13-C3 | Posição na malha mal calculada. | Usar o ponto **achado** (`hit.position`) como posição na malha e medir a distância real; tratar "fora da malha" com destravamento (S8-C2). | [S13 §11](S13-patches-gerais-utilitarios.md) | desempenho, defeito |
| S13-C4 | Dados por par de jogadores alocados e sem uso. | Dados por par só sob demanda e por proximidade (raio de interesse). | [S13 §11](S13-patches-gerais-utilitarios.md) | desempenho, defeito, morto |
| S13-C5 | Bloqueio dos pedidos entre bots. | O Cortex tem a coordenação própria (S9-C2, S11-C3); manter o bloqueio, mas expor um caminho de pedido para outros mods. | [S13 §11](S13-patches-gerais-utilitarios.md) | mods |
| S14a-C1 | 24 opções globais sem efeito, algumas com nome importante (agressividade global, atraso de reação). | Toda opção do Cortex precisa ter leitor; um teste automático (como o deste bloco) roda no build. | [S14a §10](S14a-config-global.md) | defeito, morto |
| S14a-C2 | A agressividade fica espalhada (dificuldade em quatro níveis, personalidade, supressão, alcance de arma). | **Um** eixo de agressividade documentado, com efeito previsível em cada decisão. | [S14a §10](S14a-config-global.md) | tática |
| S14a-C3 | Poder do equipamento reescrito para todos, decide a "busca na hora". | Avaliar a ameaça por percepção (o que o bot viu do inimigo), não por um número global do equipamento. | [S14a §10](S14a-config-global.md) | tática, realismo |
| S14a-C4 | Cópia rasa dos padrões. | Padrões imutáveis e cópia profunda no editor. | [S14a §10](S14a-config-global.md) | geral |
| S14a-C5 | Supressão em níveis com efeito em precisão, visão e audição. | **Copiar** a ideia, com o limite que trava a agressividade como valor da doutrina (e não fixo). | [S14a §10](S14a-config-global.md) | tática, realismo |
| S14b-C1 | Quatro "agressividades" no editor, uma funciona. | Um eixo só, testado: o editor mostra o efeito esperado (por exemplo "busca em X s") ao lado do valor. | [S14b §9](S14b-config-bot-personalidades.md) | tática |
| S14b-C2 | Personalidades decidem quase toda a agressividade (busca, paralisia, avanço), sem ligação com o grupo. | Personalidade do bot + doutrina do grupo; tempos de contato coerentes (S11-C2). | [S14b §9](S14b-config-bot-personalidades.md) | tática |
| S14b-C3 | Dificuldade em quatro níveis que se multiplicam. | Mostrar o valor **final** por bot (o produto) na depuração e no BotMeter. | [S14b §9](S14b-config-bot-personalidades.md) | geral |
| S14b-C4 | Categorias vazias e opções sem leitor. | Teste de "opção sem leitor" no build (S14a-C1). | [S14b §9](S14b-config-bot-personalidades.md) | defeito, morto |
| S14b-C5 | Personalidade e papel por arma (perguntas §5) são independentes. | A personalidade modula **como** o bot cumpre o papel (Rat atirador espera mais, GigaChad ponta entra primeiro). | [S14b §9](S14b-config-bot-personalidades.md) | geral |
| S15-C1 | Copiar a ideia | configuração descrita por atributos, com a interface gerada a partir deles. Uma opção nova não exige tela nova. | [S15 §5](S15-editor-presets.md) | geral |
| S15-C2 | Corrigir o defeito dela | cada opção visível precisa de um leitor real. Vale um teste automático que reprove opção sem uso, para não repetir as 24 opções mortas do S14. | [S15 §5](S15-editor-presets.md) | defeito, morto |
| S15-C3 | Manter editar em memória e aplicar com um botão | A aplicação é explícita e o aviso aos bots é um evento só. | [S15 §5](S15-editor-presets.md) | geral |
| S15-C4 | Avisar uma vez por salvamento | , não três. | [S15 §5](S15-editor-presets.md) | geral |
| S15-C5 | Manter um painel de depuração | de forçar decisão e fala: é barato e acelera muito o teste de comportamento. | [S15 §5](S15-editor-presets.md) | geral |
| S15-C6 | Editar em raid pede cuidado | ou pausa, ou deixa claro que o jogador fica parado. | [S15 §5](S15-editor-presets.md) | geral |
