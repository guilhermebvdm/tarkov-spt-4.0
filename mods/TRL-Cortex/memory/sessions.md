# Memória de Sessões — TRL-Cortex

## Estado atual (snapshot ao fim da Sessão 02 — 2026-10-27 22:11)

- O TRL-Cortex será um **substituto completo do SAIN**, com otimização como meta principal. Ainda não há código (`modded/` vazio, backlog vazio).
- A engenharia reversa do Gemini (Sessão 01) foi **arquivada** em [`docs/_gemini-v1/`](../docs/_gemini-v1/) e está sendo **refeita do zero** pelo [procedimento de reanálise](../docs/procedimento-reanalise-mods.md): inventário mecânico → leitura por blocos → prova de cobertura → validação do usuário. Claude é maestro/revisor; o Gemini fará o volume a partir do LootingBots.
- Ordem aprovada: BigBrain ✅ → EFT núcleo do cérebro → Waypoints → LootingBots → ORBIT → QuestingBots → SAIN → Fika plugin+headless → SPT server (bots) → EFT catálogo raso → PoC Jobs/Burst.
- **BigBrain fechado:** fica como dependência, usado no mínimo (uma camada hospedeira do Cortex por cérebro, gestor próprio dentro dela). Ver [`docs/BIGBRAIN/90-conclusao.md`](../docs/BIGBRAIN/90-conclusao.md).
- Docs de design (arquitetura, doutrina CQB, emboscadas, escalonamento, quests, diretrizes de desempenho, mapa de tópicos) continuam válidos como ideias do usuário; são ajustados conforme a reanálise.

## 2026-11-06 (GMT-3) — Sessão 07: bloco 6a (spawn e equipamento) e 6b (cinto)

**Entregas:** D01 (TRL-DynamicSpawn), B01 (ABPS), P01 (APBS) e 90 do bloco 6a aprovados. Matriz com 42 linhas novas (367 no total). C01 (cinto) aprovado, bloco 6b fechado. Próximo: FIKA (plugin e headless).
**Decisões do usuário:** API "este bot pode ser movido?", mais detecção de salto (perguntas §18). Hostilidade no Cortex: BEAR e USEC inimigos por padrão, grupo acima da facção, opção "facção não ataca a mesma facção" (perguntas §19).
**Fora do Cortex:** defeitos do DynamicSpawn anotados no item 023 do mod, para sessão separada.
**Lição:** versão do mod vem do `Plugin.cs`, não do README (o D01 saiu com 3.1.2 e a real é 3.7.31).

## 2026-11-06 (GMT-3) — Sessão 06: QuestingBots desmontado

**Entregas:** Q01 a Q09, 90, 91 e 99 aprovados. Matriz com as linhas do QuestingBots. `simulacao-quests-e-objetivos-raid.md` corrigido.
**Decisões do usuário:** motor de movimento próprio, único para paz e combate, usando o corpo do jogo, com saída no passo 1 (perguntas §15); salto até a malha conta como teleporte por enquanto; bot só sabe da armadilha que viu; campo minado conhecido, mas pisado por descuido ao recuar; porta sem energia ensina e vira requisito; animação de porta no host e no convidado; sem quests na ilha do Lightkeeper no começo (perguntas §16).
**Licença:** Cortex livre; pontos gerados do mapa mais catálogo próprio pequeno, sem os dados do QuestingBots (perguntas §14).
**Próximo passo:** 6a (APBS, ABPS, TRL-DynamicSpawn), 6b (BeltSlot), Fika e headless, servidor SPT e catálogo raso do EFT.

## 2026-11-05 (GMT-3) — Sessão 05: LootingBots e ORBIT fechados

**Entregas:** LootingBots (L01 a L03, 90, 91, 99) e ORBIT (O01 a O07, 90, 91, 99) aprovados. `matriz-de-paridade.md` com 201 linhas (100 SAIN, 24 LootingBots, 77 ORBIT). Itens 001, 004 e 005 no backlog do ORBIT, só anotação.
**Decisões do usuário:** saque dentro do Cortex; unificar a decisão da IA, com API pública (resto em formação); convergência fica no DynamicSpawn, via API; sem teleporte de resgate, e último recurso validado vai a outro ponto de spawn; porta trancada abre por chance, só para saquear, moderada em sala marcada; bot usa V-Ex com as regras do jogador; alvo impossível tem limite de tentativas. Ver `perguntas-para-depois.md` §9 a §13.
**Próximo passo:** QuestingBots, por completo, quando o usuário retomar. Depois 6a (APBS, ABPS, TRL-DynamicSpawn), 6b (BeltSlot), Fika e headless, servidor SPT e catálogo raso do EFT.

## 2026-11-04 (GMT-3) — Sessão 04: SAIN fechado

**Entregas:** blocos S01 a S15 aprovados; `SAIN/90-conclusao.md`, `91-indice-achados.md` e `99-divergencias-gemini-v1.md` aprovados; `matriz-de-paridade.md` criada com 100 linhas do SAIN. Waypoints também fechado nesse intervalo.
**Decisões do usuário:** painel do usuário final simples ou nenhum (perguntas §7); BotMeter sem prioridade; desmontar tudo, inclusive a base, porque serve a outros mods; nada de copiar código, só estudar a lógica e escrever a nossa.
**LootingBots fechado (2026-11-04):** L01 a L03, 90, 91 e 99 aprovados; 24 linhas na matriz.
**Pendências:** [P-4.1] 🔴 próximo da ordem: ORBIT e QuestingBots, por completo. [P-4.2] 🟡 base completa depois deles (Fika, SPT server, catálogo raso), com Claude como executor; Jobs/Burst a decidir. [P-4.3] 🟡 definir as fases A, B e C e revisar a coluna de decisão da matriz (classificada por script). [P-3.4] segue aberta: o orçamento pode partir do custo total já medido.

---

## 2026-11-01 (GMT-3) — Sessão 03: Medições do BotMeter, virada de rumo e fechamento do EFT núcleo

**Decisões do usuário:** (1) a passividade da IA vinha da **config personalizada** do SAIN, não do código do fork (fork 4.8.0 com config padrão se comporta como o original); (2) mesmo assim, **seguir com a reanálise completa e criar o mod de IA**, usando os dados já medidos e sem mais testes por ora; (3) formato **enxuto** nos blocos de catálogo de baixo valor.
**Dados (BotMeter 0.1.4, host Ryzen 7 3800X, Customs):** a IA medida custa 1 a 2,5% do frame, mas o SAIN custa 8 a 10 FPS (16 a 23%) com o mesmo número de bots acordados contra o vanilla (~0,4 ms por bot acordado), fora dos métodos medidos; rede do FIKA com 1 convidado = 0,6% do frame no host. Detalhes: `docs/protocolo-teste-ab-sain.md` §8 a §13.
**Entregas:** N13–N16 (91 camadas de boss/evento/zumbi, formato enxuto, cobertura 100%, citações sem divergência); índice de achados até N16 (seção 9, IDs `Z-`); tabela `00a` corrigida (411 ocorrências: `Owner` maiúsculo e janela de 13 linhas); `EFT-NUCLEO/90-conclusao.md` (rascunho, aguarda ok).
**Pendências:** [P-3.1] 🔴 ok do usuário para N13–N16 e o fechamento do EFT núcleo. [P-3.2] 🔴 próximo mod da ordem: Waypoints (Claude). [P-3.3] 🟡 lista estática `GClass628.List_0` é correção independente do Cortex. [P-3.4] 🟡 definir o orçamento de CPU do Cortex contra o custo medido do SAIN.

---

## Pendências / próximos passos conhecidos

- [P-2.1] (aberta 2026-10-27) 🔴 Próximo item da reanálise: **EFT — núcleo do cérebro** (inventário + divisão em blocos para validação). Perguntas de entrada em [`BIGBRAIN/02-bloco-integracao-eft.md`](../docs/BIGBRAIN/02-bloco-integracao-eft.md) §9.
- [P-2.2] (aberta 2026-10-27) 🟡 Medir o vazamento `BrainManager.ExcludedLayers` do BigBrain por raid antes de decidir a correção (obrigação O6 da conclusão).
- [P-2.3] (aberta 2026-10-27) 🟡 Decidir loot embutido vs. LootingBots ao fechar a análise do LootingBots (critérios em `BIGBRAIN/90-conclusao.md`).
- [P-2.4] (aberta 2026-10-27) 🟡 Definir a prioridade da camada hospedeira do Cortex em relação ao ICM (`TraumaDownedLayer` 90), SAIN, UNTAR e vanilla.
- [P-2.5] (aberta 2026-10-27) 🟢 Propor ao DrakiaXYZ a correção dos vazamentos P1/P2 do BigBrain.

---

> **Snapshot anterior (Sessão 01, preservado como histórico) — Delta 2026-10-27 13:48 (Sessão 01):** Revisão profunda e expansão técnica concluídas com sucesso (Exit 0) na **Parte 6: Sistema Médico, Comportamentos Físicos de Ambiente e Extração de Raid** (`docs/SAIN/analise-sain-parte-6-medicina-fisica-e-extracao.md`). O inventário foi ampliado de 22 para 29 elementos e patches, dissecando: supressão dos cheats nativos da BSG (`DoPainKiller` e `DoScavRegeneration`) em `BotOwnerActivatePatch`, interceptação de sons de cirurgia vs cura em `SetInHands_Meds_Patch`, parâmetros de coice balístico em `HitEffectSettings.cs` (baseline 50, multiplicadores 0.2x a 3.0x), desativação de snap de maçaneta em `CanBeSnappedPatch`, inércia atrelada à Força (`Skills.Strength`) e limites de sobrepeso de 9.000 kg para não travar sprint em `EncumberedPatch`, supressão da flag de IA em `MovementContextIsAIPatch`, escalonamento temporal do unstuck em `MoveSettings.cs` (0.5s vault, 1.0s jump, 3.0s recalc, ângulo de quina $25^\circ$), integração com `NavMeshObstacles` de portas trancadas do Waypoints em `ExtractFinderComponent.cs`, geração de malha volumétrica 3D adaptativa (até 25 pontos) dentro de `BoxCollider` com penalidade vertical de desnível ($\times 2$) em `ExtractPositionFinder.cs`, e limiares exatos de patrimônio para extração em `LootingBotsSettings.cs` (PMC 500k, Scav 200k, e gatilho de fortuna de 1.5M rublos). Todo o ciclo de 6 partes da engenharia reversa do SAIN está finalizado e revisado. Próximo passo: Especificação do TRL-Cortex no backlog (`backlog/001-arquitetura-cortex/`).

---

## 2026-10-26 20:40 (GMT-3) — Sessão 01: Fundação do Projeto e Definição Arquitetural

**Tema central:** Concepção do novo mod de inteligência artificial `TRL-Cortex`, investigando os limites arquiteturais do SAIN e do EFT base para desenhar uma IA tática de alto desempenho baseada em Hierarchical AI / Squad Director / Blackboard System.

**Decisões-chave:**
- [Arquitetura Hierárquica de 3 Camadas]: Central Global/Blackboard (1-2 Hz, LKP, mapa de influência) $\rightarrow$ Squad Coordinator (5-10 Hz, papéis táticos, tokens, cobertura compartilhada) $\rightarrow$ Bot Executor Local (30-60 Hz, mira reflexa, flinch, disparo imediato).
- [Anti-Wallhack por Separação de Alvo]: A comunicação tática transmite conhecimento de área com ruído/dispersão (LKP volumétrica), mas NUNCA acopla a mira do bot ao inimigo sem linha de visão direta (`InLineOfSight == true`). O bot que navega fora de visão mira no caminho, portas ou vértices de quina (*corner slicing*).
- [Centralização de Cobertura]: O esquadrão ou a zona mapeia a geometria da sala uma única vez, distribuindo slots de abrigo aos membros, eliminando centenas de chamadas desnecessárias de `OverlapBox` e Raycasts.
- [Tokens de Arbitragem de Ação]: Prevenção de gargalos físicos e colisões na geometria (1 bot atravessa a porta por vez; 1 bot arremessa granada/flash por vez; 1 bot fatia o vértice do canto).
- [Diferenciação Estrita de Facções]: PMCs e Bosses utilizam árvore tática militar (*bounding overwatch*, pre-aim, utilitários antes de invasão); Scavs utilizam árvore de sobrevivência (*hesitação, pânico, disparos em rajada desordenada, dispersão sem cobertura mútua*).
- [Estruturação dos 8 Eixos de Planejamento]: Documentado em `docs/mapa-topicos-e-funcionalidades.md` o plano expandido de especificações.
- [Mapeamento de Funcionalidades Expandidas]:
  1. Abertura de portas: breach agressivo com atordoamento vs abertura furtiva/tática lenta.
  2. Transição de postura: 4 estados orgânicos (Patrulha, Busca Furtiva/Ghost, Alerta Tático e Assalto em Combate).
  3. POIs de Missão e Simulação de Raid: Quest hotspots, loot hotspots, atração por som de tiro e extração gradual simulada (estilo QuestingBots/Orbit).
  4. Compatibilidade com `TRL-DynamicSpawn`: Método `OnBotTeleported()` com reset limpo e sem alocação do Blackboard pessoal, cobertura e caminhos do NavMesh.
  5. Extensibilidade para IAs Externas: Interface `ICortexBrainProvider` para permitir que mods como UNTAR ou Cultistas injetem seus próprios cérebros sem desativar o Cortex.
  6. Moral e Colapso de Esquadrão: Sucessão por morte do líder, pânico e fuga desorganizada de Scavs, protocolo *Break Contact* de PMCs com fumaça.
  7. Linha de Fogo Segura (*Safe Cone*): Prevenção geométrica de fogo amigo quando aliados cruzam a mira.
  8. Iluminação Adaptativa: Strobing tático de lanterna e lasers IR/NVG em PMCs vs lanternas contínuas ou penumbra em Scavs.
  9. Cobertura Mútua para Cura (*Buddy Overwatch*): Aliado assume ângulo de perigo e dá supressão enquanto bot ferido se cura.
- [Doutrina de CQB e Fatiamento de Cantos]: Documentado em `docs/doutrina-tatica-cqb.md` (Buttonhook, Crisscross, High-Low, Points of Domination, Rolling T e Compressed Ready).
- [Escalonamento por Tamanho de Grupo e Campos Abertos]: Documentado em `docs/escalonamento-grupo-e-campos-abertos.md`:
  1. Escalonamento dinâmico de 1 bot (Solo/100% Limited Penetration), 2 bots (Buddy Team/High-Low), 3 bots (Cunha/Segurança de Retaguarda), 4 bots (Fireteam Padrão), 5 bots (Reforçado com Âncora/Atirador Pesado).
  2. Grupos de 6+ bots (Bosses com escolta pesada): Divisão automática em duas células táticas (Célula de Assalto de 3-4 bots + Célula de Cerco/Perímetro externo de 2-4 bots) para evitar entupimento de NavMesh em salas.
  3. Ruas Urbanas: Aderência a fachadas (*Wall Hugging*) e saltos entre carcaças de veículos com cortina de fumaça.
  4. Florestas: Dispersão aberta de 10 a 15 metros entre bots, postura deitada (*Prone*) em micro-relevo e tiro semiautomático a média/longa distância.
  5. Construções Destruídas: Escaneamento vertical escalonado (*Sector Stacking*) contra buracos de laje e passarelas.
  6. Armas Montadas (*Stationary Weapons*): Ativo tático coordenado pelo Squad (1 bot guarnece metralhadora pesada ou lança-granadas para supressão em massa enquanto os demais flanqueiam; abandono de emergência sob fogo de sniper).
- [Emboscadas, Ocultamento e "Ratting"]: Documentado em `docs/emboscadas-e-pontos-de-interesse.md`:
  1. Room Camping (*Ratting*): Bot entra em quarto escuro, fecha a porta, apaga lanternas/lasers e aguarda silenciosamente mirado na maçaneta sem girar o corpo (evitando áudio de *footstep shuffle*).
  2. Moitas e Vegetação (*Bush Camping*): Camuflagem visual e de silhueta no relevo vegetal, gatilho de emboscada quando o alvo entra no cone letal de 5 a 10m.
  3. Ângulo Reverso (*Corner Trapping*): Espera atrás do batente de abertura da porta forçando o jogador a expor as costas ao entrar.
  4. Manobra da Isca (*Bait & Switch*): Bot 1 dispara e corre para chamar atenção; Bot 2 espera oculto no flanco para eliminar o jogador que persegue a isca.
  5. Armadilhas de Loot e Falso Recuo: Mochilas de isca jogadas no chão e recuo fingido para atrair jogadores para um corredor com linha de tiro montada.
- [Simulação de Quests, Objetivos de Raid e Dinâmica de Trânsito]: Documentado em `docs/simulacao-quests-e-objetivos-raid.md`:
  1. Benchmarking do ORBIT: Análise de `WaypointGatherer.cs:33-59` (`TriggerWithId` scraping), `MainObjectiveBuilder.cs:23-250` (sorteio de `Quest`, `Kills` e `LootValue`) e `GotoObjectiveStrategy.cs` (`guard wait` e `ExtractRequested`).
  2. Superação das limitações do ORBIT/QuestingBots: O TRL-Cortex introduz divisão de funções em esquadrão na quest (1 Operador de Quest entra no cubículo/veículo + N Sentinelas montam cordão de segurança em *Overwatch* nos corredores e escadarias com *Compressed Ready*).
  3. Tocaia de Quest (*Quest Ambush*): Bots com personalidade furtiva deixam portas de salas de quest entreabertas ou fechadas e montam campana na sala para emboscar jogadores fazendo a mesma missão.
  4. Microcomportamento Físico: Postura de agachamento total (`SetPose(0f)`), simulação da contagem de plantio de marcadores MS2000 / Wi-Fi cameras (15 a 25s) com cancelamento imediato a 0ms sob perigo, e simulação de chaveiro/destrancar portas.
  5. Ciclo de Fim de Raid e Extração Conectada: Transição orgânica para marcha com *Bounding Overwatch* até o `ExfiltrationPoint`, contagem regressiva de 7 segundos e saída limpa da raid.
- [Mandato Primário: Desempenho, Orçamento de CPU e Zero-Stutter]: Documentado em `docs/diretrizes-de-desempenho-e-orcamento-cpu.md`:
  1. A Regra de Ouro: Desempenho e proteção de FPS são o requisito prioritário absoluto. Nenhuma rotina tática pode degradar a taxa de quadros.
  2. Frame Budget Rígido: Teto de $\le 1.0\text{ms}$ a $1.2\text{ms}$ na Main Thread para todo o subsistema de IA com 25 a 35 bots.
  3. Política Zero-GC: Proibição estrita de LINQ, closures que capturem variáveis e instanciações dinâmicas (`new List<T>`) no loop principal de combate. Uso exclusivo de buffers estáticos reusáveis, `ArrayPool<T>` e structs.
  4. Interleaved Time-Slicing: Distribuição desfasada de tomada de decisão (bots divididos em 4-5 baldes temporais, alternando frames).
  5. AI Distance-LOD: 4 níveis de fidelidade (LOD 0 a 3) decrescendo conforme a distância do jogador humano.
  6. Raycasting com Frustum Culling Prévio: Elimina raios inúteis no Unity Jobs com filtro prévio por produto escalar (dot product).
  7. Watchdog de Frame Time: Disjuntor que monitora o tempo de execução e posterga tarefas secundárias se o orçamento de 1.2ms for atingido.
- [Pastas de Análise e Benchmarking de Mods em `docs/`]: Criada a estrutura de pastas dedicada para análise aprofundada de engenharia reversa e estudos comparativos:
  1. `docs/SAIN/`: Análise da árvore de decisão, visão, audição e custos de CPU do SAIN.
  2. `docs/ORBIT/`: Análise de atribuição de objetivos principais, waypoints e estratégias de extração.
  3. `docs/QUESTING-BOTS/`: Análise da integração com a base de dados de quests do SPT e gatilhos de mapa.
  4. `docs/LOOTING-BOTS/`: Análise da varredura de contêineres, corpos e inventário dinâmico.
  5. `docs/BIGBRAIN/`: Análise da biblioteca fundamental de injeção de Brain Layers e lógica de prioridade de camadas.
  6. `docs/WAYPOINTS/`: Análise da expansão de NavMesh do DrakiaXYZ e nós de trânsito em áreas sem cobertura vanilla.
- [Estudo Concluído: DrakiaXYZ-Waypoints]: Documentado em `docs/WAYPOINTS/analise-mod-waypoints.md`:
  1. Descompilação completa do assembly `DrakiaXYZ-Waypoints.dll` e inspeção de todos os métodos e patches.
  2. `WaypointPatch`: Injeta no `Init` da raid a NavMesh unificada pré-bakeada de 11 mapas (`*.bundle`), limpando a malha deficiente da BSG com 0ms de custo contínuo em combate.
  3. `FindPathPatch`: Desativa o verificador restritivo de zonas da BSG (`BotPathFinderClass.FindPath`) e conecta diretamente no `NavMesh.CalculatePath` nativo da Unity, liberando trânsito global pelo mapa.
  4. `DoorLinkPatch` & `DoorLinkStateChangePatch`: Cria dinamicamente links de portas no `NavMeshDoorLink` e atualiza `Carver_Closed.carving` quando portas trancadas são destrancadas.
  5. `ExfilDoorBlockerPatch` & `SwitchDoorBlockerPatch`: Bloqueia o NavMesh em portas de extração/alavancas fechadas e libera apenas quando acionadas.
  6. Decisão Estratégica: O TRL-Cortex deve manter o DrakiaXYZ-Waypoints como dependência externa recomendada/obrigatória (camada física/estradas), focando os esforços do Cortex exclusivamente na camada tática, cognitiva e de governança militar de alto desempenho.
- [Estudo Concluído: DrakiaXYZ-BigBrain]: Documentado em `docs/BIGBRAIN/analise-mod-bigbrain.md`:
  1. Descompilação completa do assembly `DrakiaXYZ-BigBrain.dll` e mapeamento de todos os módulos.
  2. Bloco de API Pública: `BrainManager`, `CustomLayer`, `CustomLogic`. Permite que mods registrem camadas com prioridades numéricas (IDs $\ge 9000$).
  3. Bloco de Adaptadores: `CustomLayerWrapper` (herda de `BaseLogicLayerSimpleAbstractClass`) e `CustomLogicWrapper` (herda de `GClass200<GClass26>`), integrando de forma transparente com os tipos internos da BSG.
  4. Bloco de Patches Harmony: 6 patches que orquestram a injeção (`BotBaseBrainActivatePatch`), ordenação estrita por prioridade decrescente (`BotBaseBrainActivateLayerPatch`), interceptação de factory de lógica (`BotBrainCreateLogicNodePatch`), e ciclo de atualização com ganchos `Start()`/`Stop()` (`BotBaseBrainUpdatePatch` e `BotAgentUpdatePatch`).
  5. Avaliação de Performance: Overhead mínimo ($< 0.05\text{ms}$) e política de Zero-GC em runtime (apenas despacho de ponteiros e structs).
  6. Decisão Estratégica: O TRL-Cortex deve utilizar o BigBrain para injeção de suas camadas de combate/comportamento, garantindo compatibilidade pacífica com mods como LootingBots e QuestingBots. O diferencial de desempenho será que o `CustomLayer` do Cortex não fará cálculos pesados locais; apenas lerá o estado pré-calculado pelo Blackboard/Squad Coordinator.
- [Estudo Concluído: Mod ORBIT]: Documentado em `docs/ORBIT/analise-mod-orbit.md`:
  1. Análise estrutural em 4 blocos: Integração BigBrain (Prioridade 19 / IdleAction no-op), Entidades (`Agent.cs` / `Squad.cs`), Sistema Espacial (`WaypointSystem.cs`) e Despacho (`GotoObjectiveStrategy.cs`).
  2. Inovação do ORBIT: Grid celular 2D (`Cell[,]`) com campos vetoriais de advecção e convergência, gerando tráfego orgânico de bots pelo mapa sem que andem em círculos burros.
  3. Desacoplamento de Movimento: O ORBIT ignora o `Mover` da BSG fora de combate, implementando aceleração suave e verificações de quinas.
  4. Cooperação e Rally: `CombatCaller` converge aliados para apoiar membros sob fogo, e watchdog impede bots de ficarem travados em corpos ou portas trancadas.
  5. Limitação Crítica: O ORBIT opera apenas em marcha pacífica (Prioridade 19). Quando o combate começa, ele cede 100% para o SAIN (Prioridade 20), perdendo a formação tática de esquadrão.
  6. Decisão Estratégica para o TRL-Cortex: O Cortex absorve os conceitos de grid celular e convergência de raid do ORBIT em seu **Raid Director**, mas unifica o trânsito com o **Squad Coordinator**, eliminando a dependência do SAIN e mantendo a doutrina militar ativa tanto em paz quanto em combate intenso.
- [Estudo Concluído: Mod SPTQuestingBots e Comparativo com ORBIT]: Documentado em `docs/QUESTING-BOTS/analise-mod-questing-bots.md`:
  1. Análise da arquitetura híbrida: Servidor SPT em C# (rotas HTTP para templates de quests oficiais) e Cliente BepInEx em 4 camadas de BigBrain (Sleeping 99, Regroup 26, Follower 19, Objective 18).
  2. Ações Físicas Realistas: `PlantItemAction` (deita em `lay`/`Prone` para plantar e vigia a retaguarda com `TryLookToLastCorner`), `UnlockDoorAction` (destranca portas com chaves do inventário), `ToggleSwitchAction` (aciona disjuntores ZB-013, Labs, D-2), e `AmbushAction` (desativa audição com `TrySetIgnoreHearing` para evitar que o SAIN quebre a tocaia).
  3. Diagnóstico de Gargalo de CPU: O `SleepingLayer.IsActive()` e o `BotJobAssignmentFactory` usam LINQ pesadamente a cada 250ms (`.Where()`, `.Any()`, `.Count()`), gerando alocações contínuas de iteradores no Heap que disparam pausas de Garbage Collector (GC Stutters) durante tiroteios. Loop síncrono com `Stopwatch` na seleção de quests pode gerar congelamento temporário de frame na Main Thread.
  4. Comparativo Direto QuestingBots vs ORBIT: Incompatibilidade explícita declarada em `QuestingBotsPlugin.cs:20` (`[BepInIncompatibility("com.chazut.orbit")]`). O ORBIT foca em macro-tráfego de mapa, grid celular 2D e desacoplamento do `Mover` da BSG (Prioridade 19 no BigBrain com `IdleAction` vazia), mas suas ações no objetivo são rudimentares (`guard wait` em pé). O QuestingBots foca no cumprimento humano de missões dos traders com poses físicas complexas (deitar, destrancar, acionar switches), mas usa o `Mover` engessado da BSG e sofre com GC Stutter.
  5. Decisão de Projeto para o TRL-Cortex: O Cortex une o melhor dos dois mundos em uma arquitetura única: adota a navegação suave por campos vetoriais e grid celular do ORBIT com as ações corporais realistas de missão e tocaia do QuestingBots, eliminando 100% das alocações de LINQ no Game Loop e sem depender do SAIN em combate.
- [Estudo Concluído: Mod SPT-LootingBots]: Documentado em `docs/LOOTING-BOTS/analise-mod-looting-bots.md`:
  1. Análise da arquitetura em 4 blocos: Injeção no BigBrain (Prioridade 4 para Scavs, 5 para PMCs, 11 para Obdolbs, 13 para Cultistas; remove `LootPatrol` e `Utility peace`), Varredura (`LootFinder.cs` com `Physics.OverlapSphereNonAlloc`, `ArrayPool<Collider>` e `ScanScheduler` baseado em tickets de `MaxConcurrentScans`), Economia/Inventário (`ItemAppraiser.cs`, `LootingInventoryController.cs` com upgrades de `ArmorClass`, desmonte de armas `StripWeaponAsync` e descarte de carregadores `ThrowUselessMagsAsync`), e Controle Físico (`LootingLogic.cs` com agachamento `SetPose(0f)` a 4m e delay de exame baseado em `AttentionExamineValue`).
  2. Boas práticas de Zero-GC identificadas: O LootingBots usa `ArrayPool`, `NonAlloc` e distribui trabalho com `await Task.Yield()`, evitando picos na Main Thread.
  3. Falha tática no modelo vanilla: Bots saqueiam de forma individualista e vulnerável (membros do mesmo squad correm simultaneamente para o mesmo corpo e agacham juntos de costas para o perigo).
  4. Decisão de Projeto para o TRL-Cortex: O Cortex não reescreverá a manipulação de slots e inventário da BSG; usará o LootingBots através de sua API de interoperabilidade (`LootingBotsInterop.cs`). O Cortex atuará como o cérebro militar: distribui **Tokens de Saque** (apenas 1 bot saqueia por vez enquanto os parceiros mantêm cobertura de perímetro em **Buddy Overwatch**), cancela o saque instantaneamente a 0ms (`TryPreventBotFromLooting`) caso surja perigo, e dispara a transição para extração quando o valor total de loot (`GetNetLootValue`) ou inventário esgotar.
- [Alinhamento de Design: Rotas Macro e Simulação de Quests vs Lista Real]: Formalizado em `docs/simulacao-quests-e-objetivos-raid.md`:
  1. Escolha de Rotas Macro: Rejeitado o confinamento perto do bot (mapa morto) e rejeitada a mira na cabeça do player (radar de zumbi). Adotado o modelo de **Vetor Atravessador** ($\text{Spawn} \rightarrow \text{POI Secundário} \rightarrow \text{Hotspot Central} \rightarrow \text{Exfil Oposto}$) com convergência indireta em zonas quentes e atração acústica de tiros.
  2. Decisão de Missões: Rejeitada a lista pesada de 300 quests da BSG (como faz o QuestingBots, que causa picos de GC por LINQ e loops síncronos). Adotada a **Simulação Inteligente por Hotspots Semânticos** via struct estática `QuestHotspot` ($\le 0.01\text{ms}$ de CPU e zero alocação de memória), entregando 100% da ilusão visual (deitar em `Prone` para plantar, destrancar portas com chave, acionar disjuntores, tocaia em quartos com luz apagada e cordão de sentinelas cobrindo corredores).
  3. Doutrina Militar de Sentinela em Cobertura (Anti-Fatal Funnel): Proibição estrita de sentinela exposto no meio do corredor. O bot abriga-se obrigatoriamente atrás de batentes de portas vizinhas ou colunas e utiliza ativamente a física nativa de inclinação de Tarkov (`Player.MovementContext.SetTilt`, teclas Q e E) em 3 modos táticos: Modo A (Cravado no Ângulo com mira pre-aiming na cabeça/peito), Modo B (Espiadinha Periódica / Jiggle Peek a cada 3-5s para não tomar tiro estático), e Modo C (Emboscada Acústica, disparando o lean no milissegundo em que escuta passos cruzando a soleira da porta).
  4. Emprego de Granadas Utilitárias (Fumaça, Flashbang e Concussão): Formalizado na Seção 5 de `docs/doutrina-tatica-cqb.md`. Proibição de lançar fumaça no pé do inimigo; implementados os 3 vetores táticos (Cortina de Travessia a 45% do vetor, Cortina de Auto-Preservação a 3-5m do abrigo, e Desengajamento/Fuga Break Contact). Oclusão volumétrica de visão da IA cortando 100% dos raycasts de visão dos bots na fumaça (exceto com miras térmicas FLIR/Reap-IR/T-7). Invasão com Flashbang (*Breach & Bang*) com proibição de mira laser sob cegueira total (`FlashedNode`). Mecânica de Concussão Pura (`Contusion` via RGN/RGO de impacto e Zarya fora de visada direta), provocando surdez temporária por zumbido (8 a 15s sem ouvir passos/pinos) e reação lenta de mira (+200% no tempo de disparo), abrindo janela tática de flanco para o jogador.
- [Estudo Concluído: Mod SAIN — Parte 1: Arquitetura, Componentes, Patches e Camadas]: Documentado e revisado exaustivamente em `docs/SAIN/analise-sain-parte-1-arquitetura-e-camadas.md`:
  1. Remoção Ativa de Camadas Vanilla (`BrainManager.RemoveLayers`): O SAIN desativa cirurgicamente 11 camadas de combate nativas da BSG (`Help`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Hit`, `Simple Target`, `Pmc`, `AssaultHaveEnemy`, `Assault Building`, `Enemy Building`, `PushAndSup`, `Pursuit`), mais camadas específicas de PMCs (`KnightFight`, `PmcBear`, `PmcUsec`, `Request`) para evitar que a IA padrão interfira nos bots.
  2. Mapeamento de Camadas e Prioridades no BigBrain: `DebugLayer` (99), `SAINAvoidThreatLayer` (80), `ExtractLayer` (24), `CombatSquadLayer` (22) e `CombatSoloLayer` (20). Explica por que o SAIN cessa qualquer mod de quest (ORBIT 19 e QuestingBots 18) assim que o combate inicia.
  3. Descoberta Crítica em Combate de Esquadrão: Arquivos como `AssaultAction.cs`, `HuntAction.cs`, `FlankAction.cs` e `ShootAction.cs` possuem **zero bytes (stubs vazios)**. O `CombatSquadLayer` apenas comuta para ações genéricas solo (`SearchAction`, `RushEnemyAction`). Os bots do SAIN atuam como atiradores solitários que apenas compartilham alertas por rádio.
  4. Lista de Exclusão Estrita (`StrictExclusionList`): O SAIN recusa-se terminantemente a rodar em 11 perfis de IA da BSG (`bossZryachiy`, `followerZryachiy`, `shooterBTR`, `marksman`, e os zumbis infectados), prevenindo travamentos graves de pathfinding em locais sem malha de fuga.
  5. Infraestrutura Dual no GameWorld: Desacoplamento entre `GameWorldComponent` (física, balística, portas, Jobs e rastreio de fly-by balístico `TrackBullet`) e `BotManagerComponent` (cérebro de IA, visão de clima/sol e gerenciamento de bots).
  6. Abstração Universal (`PlayerComponent.cs`): Anexado a todos os jogadores vivos (humanos e bots), espelhando itens nas mãos, estado de miras e eventos de tiro.
  7. Interoperabilidade Compilada Zero-Reflection (`ModDetection.cs`): Detecção de Project Fika (`FikaInterop`) com compilação de delegates em runtime para `IsServer` e `IsClient`, ajuste de coeficientes de blindagem com Realism Mod (`UpdateArmorClassCoef(3.5f)`) e declaração de incompatibilidade com mods antigos de ESP (`BushNoESP`, `NoGrenadeESP`).
  8. Patches Profundos de Motor e Física:
     - `MovementContextIsAIPatch`: Força `MovementContext.IsAI = false` para que o EFT destrave inércia e mecânicas corporais de player humano na IA.
     - `EnableVaultPatch`: Ativa vaulting (salto sobre obstáculos) para bots setando `aiControlled = false` em `Player.InitVaultingComponent`.
     - `SprintLookDirPatch`: Bloqueia sprint de costas/lado se o ângulo entre destino e olhar for superior a 20°.
     - `EncumberedPatch`: Ajusta limites de sobrepeso para que bots com mochilas e armaduras pesadas não fiquem imóveis.
     - `BotOwnerActivatePatch`: Remove o cheat vanilla da BSG de analgésico infinito e regeneração passiva de HP em Bosses (`DoPainKiller`, `DoScavRegeneration`), mantendo apenas a desativação de metabolismo.
     - `RotateClampPatch` e `StopSetToNavMeshPatch`: Remove travas de rotação de tronco em sprint e impede teleporte/snap forçado na NavMesh durante combate.
- [Estudo Concluído: Mod SAIN — Parte 2: Sistema de Percepção (Visão, Audição, 5 Raycast Jobs, Anti-ESP e Custos de CPU)]: Documentado e revisado exaustivamente em `docs/SAIN/analise-sain-parte-2-visao-e-audicao.md`:
  1. A Matriz dos 5 Jobs de Raycast Concorrentes no Unity Job System:
     - `VisionRaycastJob.cs` (30 Hz): ~1.050 raios/tick para 7 partes anatômicas de cada inimigo. Ausência de culling cônico pré-job (dispara raios para as costas). Bug de digitação em `weaponDist` (`eyeMag` em vez de `weaponMag`).
     - `EnemyPathVisibilityRaycastJob.cs` (20 Hz): Dispara raycasts para todos os nós de rota no NavMesh até o inimigo para encontrar a última quina visível (*pre-aiming*).
     - `FlashlightRaycastJob.cs` (10 Hz): Lança 48 a 60 raios cônicos por lanterna ativa e agenda um segundo job para detectar se bots veem o reflexo da luz na parede/chão.
     - `EnemyPlaceRaycastJob.cs` (Contínuo): Dispara raycasts para todas as posições memorizadas de visão/áudio (`LastSeenPlace`, `LastHeardPlace`) para validar obstruções.
     - `DirectionDataJob.cs` (Contínuo): Executa o `PlayerTickJob (IJobFor)` calculando vetores de direção e produtos escalares cruzados entre todos os jogadores vivos, alocando novos `NativeArray<PlayerDirectionData>` no Heap a cada ciclo.
     - Custo Agregado: Mais de 2.000 raycasts por segundo, todos alocando `NativeArray` temporários em Coroutines com `yield return null`.
  2. Supressão de Cheats da BSG e Balística Real:
     - `NoAIESPPatch`: Bloqueia o cheat nativo `BotOwner.IsEnemyLookingAtMe`, impedindo que os bots saibam por telepatia quando o jogador mira neles.
     - `GlobalLookSettingsPatch`: Seta `SHOOT_FROM_EYES = false` para que os disparos da IA saiam do cano da arma (`WeaponFirePort`) e não dos olhos.
     - `SAINFriendlyFireClass.cs`: Executa `Physics.SphereCastNonAlloc` de 0.2m ao longo da linha de tiro; se um aliado estiver no caminho, aciona `FriendlyBlock` e corta o tiro imediatamente (`BotOwner.ShootData.EndShoot()`).
  3. Cálculo de Ganho de Visão (*Time to See* - `EnemyGainSightClass.cs`): Interceptação de `EnemyInfo.method_9` via `VisionSpeedPatch` com 13 modificadores físicos (foco foveal $< 3^\circ$ acelera detecção em 0.66x, elevação $> 5^\circ$, camuflagem de coletes, fumaça, neblina, chuva, postura agachada/deitada e efeito *Dazzle* de lanternas/lasers com dispersão triplicada e forte penalidade com óculos NVG). Persistência de re-aparecimento (`CalcRepeatSeenCoef`) reduzindo tempo para $0.01\text{x}$ a $0.2\text{x}$ se o alvo reaparece no mesmo local.
  4. Escuta Acústica Completa e Ensurdecimento Temporário:
     - Biblioteca de sons: Pinos de granada (`Pin`), sacar granada (`Draw`), espoleta armada a 60m (`SndFuse`), colisão de granada (`GrenadeCollisionPatch`), curas/cirurgias (`Heal`/`Surgery`), recargas (`Reload`/`Mag`), clique de arma travada sem munição (`DryShot`), ligar/desligar lanterna/laser a 10m (`TogglableSetPatch`), levantar arma para mirar (`AimSoundPatch`), abrir caixas de loot (`LootingSoundPatch`), passos (`Single_0`), voicelines ("Say" a 40-70m), galhos/arbustos (até 50m) e impactos de bala na parede (`BulletImpactPatch`).
     - Ensurdecimento Dinâmico (`HearingInputClass.cs`): Disparos próximos ativam `IsBotDeafened` por 0.75s, reduzindo a audição de passos/curas para 30% e voicelines para 40%, permitindo flancos táticos durante tiroteios.
  5. Desastre de Performance na Dispersão Acústica: `HearingDispersionClass` executa até 20 chamadas completas de pathfinding síncrono (`NavMesh.CalculatePath`) e instancia múltiplos `new NavMeshPath()` com alocação no Heap para cada som ouvido.
  6. Engenharia Superior para o TRL-Cortex: Culling Cônico prévio por Produto Escalar ($\vec{D}_{\text{bot}} \cdot \vec{D}_{\text{enemy}} < \cos(\theta_{\text{FOV}})$ elimina o alvo antes do Job; zero raycast de costas); Job unificado com Buffers estáticos `Allocator.Persistent` sem alocações por tick; Filtro de Esfera Oclusora para cancelar raios que cruzam fumaça antes da PhysX; Dispersão acústica polar instantânea com única chamada estática de `NavMesh.SamplePosition` (custo $< 0.005\text{ms}$ e Zero-GC); e Fila circular estática (`AudioEventRingBuffer`) sem coroutines.
- [Estudo Concluído: Mod SAIN — Parte 3: Buscador de Cobertura (CoverFinder, CoverAnalyzer, Estados e Doutrina sob Fogo)]: Documentado e revisado exaustivamente em `docs/SAIN/analise-sain-parte-3-cobertura-e-cover-finder.md`:
  1. Varredura Espacial por Força Bruta (`CoverFinderComponent.cs` e `SainBotCoverData.cs`): Loop contínuo a 10 Hz com `OverlapBox` 35x5x35m a cada 4s. Cada bot aloca um buffer estático de 500 colisores (`Collider[500]`), instancia centenas de objetos `SainBotColliderData` no Heap e executa ordenações lambda a cada 100ms.
  2. Algoritmo de Validação Geométrica (`CoverAnalyzer.cs`):
     - Face Oposta: Projeta vetor reverso ao alvo com offset da largura do colisor (`FindNavMesh`), com raycast descendente de recuperação para caixas/muretas flutuantes.
     - Jitter Raycasts de Linha de Visada: Dispara até 5 iterações de `collider.Raycast` com jitter esférico de 0.25m (`CheckLineOfSightToTarget`); se qualquer raio vazar, o abrigo é descartado.
     - Validação de Rota Segura e Anti-Suicídio: Chama `NavMesh.CalculatePath` síncrono e usa projeção ortogonal (`IsPositionNearLineSegment`) para descartar abrigos cuja corrida passe a menos de 0.7m do inimigo.
     - Desconflito Local: `OverlapSphereNonAlloc` e iteração sobre `Bot.Squad.Members` para impedir sobreposição.
  3. Máquina de Estados e Doutrina Tática no Abrigo:
     - Máquina de Estados `ECoverSeekingState` (`None`, `NoCover`, `MoveTo`, `Shift`, `HoldInCover`).
     - **Reação a Falha de Abrigo (`NoCover`):** Se o bot não encontra nenhuma cobertura válida em campo aberto, ativa `DogFightMove(AGGRESSIVE_NO_COVER = true)`, disparando em avanço agressivo em vez de congelar.
     - Postura adaptativa proporcional à altura do muro (`SetPoseToCover`).
     - Recarga em `Prone` automático caso o inimigo esteja visível e o bot precise recarregar.
     - Cirurgia de Emergência (`DoSurgeryAction.cs`): O bot deita em cobertura profunda para aplicar CMS/Surv12; se o inimigo avançar, cancela a cirurgia instantaneamente a 0ms e entra em tiro de desespero (`DogFightMove`).
     - Fuga de Granada (`SAINAvoidThreatLayer.cs`): Prioridade 80 no BigBrain sobrepõe o combate solo para forçar o abandono imediato de cobertura caso uma granada caia aos pés do bot.
     - *Jiggle Peek* e Lean (Q/E) com raycast anti-colisão na parede de 0.5m (`checkLeanIntoObject`).
     - **Invalidação e Relocalização Tática (`ShiftCoverAction.cs`):** 3 tiros no total, 1 tiro de flanco/terceiro ou dano > 120 HP forçam abandono imediato (`Spotted = true`, expira em 2s); o bot busca obrigatoriamente um abrigo que seja **mais alto** que o atual e a mais de 5 metros de distância, mantendo fogo de supressão durante a corrida.
  4. O Grande Gargalo do SAIN: Trabalho duplicado violento. Cada bot da mesma equipe escaneia e recalcula a mesma sala de forma isolada e redundante, executando dezenas de `NavMesh.CalculatePath` síncronos por segundo na Main Thread e usando critério simplista de seleção baseado apenas na menor distância de corrida (`PathLength`).

- [Estudo Concluído: Mod SAIN — Parte 6: Sistema Médico, Comportamentos Físicos de Ambiente e Extração de Raid]: Documentado exaustivamente em `docs/SAIN/analise-sain-parte-6-medicina-fisica-e-extracao.md`:
  1. Sistema Médico e Triagem de Ferimentos (`SAINBotMedicalClass.cs`):
     - Varredura de itens médicos com cache amortizado de 30s nos slots `Pockets`, `TacticalVest`, `Backpack`, `SecuredContainer`.
     - Ordem estrita de triagem clínica: 1º Sangramento Pesado (`HeavyBleedEffect`) $\rightarrow$ 2º Sangramento Leve (`LightBleedEffect`) $\rightarrow$ 3º Analgésicos (`PainEffect`).
     - Despacho direto contornando a árvore nativa do EFT: `FirstAid.CurUsingMeds = item`, `Nullable_0 = EBodyPart.Chest`, `method_3()`.
     - Perturbação balística de mira (`AimHitEffectClass.cs`): Deflexão vetorial baseada no ponto de impacto em relação ao centro de massa do corpo com decaimento temporal proporcional a `BASE_HIT_AFFECTION_DELAY_SEC`.
  2. Cirurgia em Cobertura e Desengajamento Emergencial (`BotSurgery.cs` e `DoSurgeryAction.cs`):
     - 4 garantias simultâneas para iniciar cirurgia (CMS/Surv12): sem sangramento ativo, 0 inimigos visíveis, 60s sem avistamento/escuta de inimigos conhecidos e distância NavMesh de todos os inimigos $\ge 80\text{m}$.
     - Execução em cobertura na postura deitada (`Cover.TrySetProneConditional`).
     - Aborto a 0ms se a segurança for rompida: levanta o bot (`SetTargetPose(1)`), cancela a cura (`TryCancelHeal()`) e entra em manobra imediata de dogfight (`DogFightMove`).
     - Fail-safe de 30s que restaura full health para contornar travamentos de animações nativas do EFT.
  3. Interação com o Ambiente Físico e Manipulação de Colisão (`DoorOpener.cs` e `DoorData.cs`):
     - Busca espacial indexada ao Voxel do NavMesh (`AIData.SetPosToVoxel` e `CurVoxel.DoorLinks`) a cada 0.5s.
     - Raycasts esféricos (`SphereCast` de raio 0.15m e alcance 1.5m) nas máscaras `PlayerStaticDoorMask` e `DoorLayer`.
     - Hack físico: desativação temporária da colisão física entre o colisor da porta e a cápsula do bot via `MovementContext.IgnoreInteractionCollision(collider, true)` para evitar bots presos na rotação da folha. Reativação no encerramento ou `Dispose`.
     - Detecção de portas de puxar (`IsDoorPullOpen` via produto escalar $\vec{D}_{\text{open}} \cdot \vec{D}_{\text{bot}} > 0$) concedendo 1.25s de recuo vs 1.0s.
     - Chute de portas (`Breach` via `Player.vmethod_0`) para personalidades agressivas (`KickOpenAllDoors`), estado sob fogo (`IsUnderFire`) ou proximidade visual do alvo ($<3\text{s}$).
  4. Inércia Corporal Real e Descarte de Mochila (`BotWeightManagement.cs` e `BotBackpackDropClass.cs`):
     - Ativação de sobrepeso e inércia do jogador nos bots via `EncumberDisabled = false` e delegate `TotalWeight` calculando a massa real de armaduras, armas e mochilas. Identificado risco no `_slots.Clear()` prematuro.
     - Análise do descarte de mochila em combate (`BotBackpackDropClass`): neutralizado no SAIN (`return false`) devido à perda espacial da mochila e incapacidade de reaquisição tática (`RetreiveBackpack`).
  5. Desatolamento Furtivo com Proteção de Imersão (`SAINBotUnstuckClass.cs`):
     - Monitoramento de deslocamento a cada 0.5s ($<0.1\text{m}$ = travado).
     - Tentativa física primária: salto automático de obstáculo (`TryAutoVault`) alinhado à rota ($\vec{D}_{\text{look}} \cdot \vec{D}_{\text{target}} > 0.85$).
     - Teletransporte de emergência com trava estrita de imersão: bloqueado se qualquer humano vivo estiver a $<100\text{m}$ ou tiver distância de caminho de NavMesh $<125\text{m}$.
  6. Ciclo de Vida e Extração de Raid (`ExtractLayer.cs`, `BotExtractManager.cs` e `ExtractAction.cs`):
     - 4 critérios de extração: Tempo de Raid (desativado se QuestingBots presente), Ferimento Crítico Irreversível sem cura (emite voicelines `NeedMedkit` e `OnYourOwn`), Inventário Cheio de Loot (via reflexão `LootingBotsInterop`) e Chamada Externa.
     - Filtros de exfiltração: rejeita extrações coop Scav, trens sem obstacle e elevadores complexos. Suporte a carros V-Ex com delay de +0.2s e simulação de pagamento.
     - Sincronização de esquadrão: líder sorteia o exfil e distribui para os membros com espalhamento estocástico de 2m.
     - Despawn seguro via `healthController.IsAlive = false` e `BotOwner.LeaveData.RemoveFromMap()`.
  7. Engenharia Superior para o TRL-Cortex: Portas tratadas como `OffMeshLinks` dinâmicos sem adulteração de colisores de física, triagem médica determinística sem polling contínuo no Unity Update, desatolamento geométrico por projeção normal de colisão (zero teletransporte) e extrações orientadas a missões táticas militares de esquadrão (*Squad-First Extraction*).

---

## 2026-10-27 22:11 (GMT-3) — Sessão 02: Reanálise cirúrgica — procedimento + BigBrain fechado

**Tema central:** Revisão crítica do trabalho do Gemini (Sessão 01), definição de um procedimento de reanálise "lento e cirúrgico" e análise completa do BigBrain como mod-modelo.

**Decisões-chave:**
- [Cortex substitui o SAIN]: confirmado pelo usuário: precisa cobrir todos os comportamentos do SAIN e criar novos, com otimização como meta principal.
- [Refazer a engenharia reversa do zero]: os docs do Gemini documentavam antes de conferir (cada revisão achava coisas novas). Foram arquivados em `docs/_gemini-v1/` e passam a servir só como lista de afirmações a conferir. Os docs de design ficam. Ref: [`docs/procedimento-reanalise-mods.md`](../docs/procedimento-reanalise-mods.md) §4, §9.
- [Procedimento com prova de cobertura]: inventário mecânico ([`scripts/inventario_mod.py`](../scripts/inventario_mod.py)) → blocos validados pelo usuário → doc com `arquivo:linha` em toda afirmação → checklist de cobertura conferido por script → resumo em linguagem simples → fechamento com `90-conclusao` e `99-divergencias`. Claude faz BigBrain e Waypoints como modelo; o Gemini faz o volume (LootingBots, ORBIT, QuestingBots, SAIN não crítico) com revisão do Claude.
- [Fontes de base com profundidade definida]: EFT decompilado em 3 níveis (núcleo lido inteiro; guiado pelos alvos de patch dos mods; catálogo raso), Fika plugin médio (restrições de sincronização e `BotStateManager`), SPT server raso-médio (geração de bots/dificuldade), Fika headless raso, Fika server dispensável, mais uma PoC de Jobs/Burst (o EFT tem `Unity.Burst.dll`; ⚠️ hipótese de que um mod não consiga compilar Burst próprio). Ref: procedimento §3.0.
- [BigBrain = dependência mínima (opção C)]: o overhead dele é de µs/bot; o custo real é o pipeline da BSG atualizar **todos os bots em todo frame, sem LOD** (`references/eft-decompiled/Assembly-CSharp/AICoreControllerClass.cs:37-65`, chamado por `EFT/BotsController.cs:304-312`). Um gestor próprio brigaria com os prefixes que substituem `AICoreStrategyAbstractClass.Update`/`AICoreAgentClass.Update`. E o BigBrain fica no jogo de qualquer forma por UNTAR, MoreBotsAPI e o próprio ICM (`mods/TRL-ImmersiveCombatMedicine/modded-V1/Patches/Trauma/TraumaBotFall.cs:90-91`, prioridade 90). Ref: [`docs/BIGBRAIN/90-conclusao.md`](../docs/BIGBRAIN/90-conclusao.md).
- [Loot: decisão adiada]: a informação sobre o BigBrain **não** justifica embutir o loot, porque são decisões independentes. Decide-se ao analisar o LootingBots (que nem está instalado hoje); a arquitetura prevê uma interface interna de loot.

**Lições / hipóteses descartadas:**
- Hipótese "abandonar o BigBrain e ter um gestor próprio libera o Cortex" — descartada: o BigBrain continua no jogo por outros mods, e dois prefixes `return false` no mesmo método do EFT se anulam.
- Hipótese "o loot all-in-one evita o BigBrain" — descartada pelo mesmo motivo (UNTAR/MoreBotsAPI/ICM).
- A análise Gemini v1 do BigBrain chegou ao veredito certo por motivos incompletos: ~7 de ~25 afirmações checáveis erradas (3 alvos de patch, "sem reflection no loop", faixas de linha) e nenhum dos achados de memória. Ref: [`docs/BIGBRAIN/99-divergencias-gemini-v1.md`](../docs/BIGBRAIN/99-divergencias-gemini-v1.md).
- O próprio checklist de cobertura pegou 17 membros que Claude resumiu como "todos os membros" sem nomear: a conferência mecânica por script é necessária, não opcional.

**Atividade cronológica:**
1. Leitura do transcript do Gemini e opinião sobre o projeto; o usuário confirmou o objetivo de substituir o SAIN.
2. Plano e procedimento escritos ([`procedimento-reanalise-mods.md`](../docs/procedimento-reanalise-mods.md)) e aprovados; docs de engenharia reversa movidos para `_gemini-v1/`; links do README atualizados.
3. Conferência de versões: fonte em `references/` = jogo instalado (BigBrain 1.4.0, Waypoints 1.8.2). O Gemini tinha usado DLLs descompiladas.
4. Script de inventário criado (com rastreamento de escopo de tipos aninhados); [`BIGBRAIN/00-inventario.md`](../docs/BIGBRAIN/00-inventario.md) gerado e 100% coberto.
5. [`BIGBRAIN/01-bloco-api-publica.md`](../docs/BIGBRAIN/01-bloco-api-publica.md): `CustomBrain` vazio (`references/spt-bigbrain/Brains/CustomBrain.cs:7-12`), filtros só por cérebro/papel, `AddCustomLayer` não retroativo, consultas com reflection/alocação.
6. [`BIGBRAIN/02-bloco-integracao-eft.md`](../docs/BIGBRAIN/02-bloco-integracao-eft.md): pipeline do cérebro da BSG mapeado; achados P1 (vazamento `ExcludedLayers`, `references/spt-bigbrain/Internal/BrainHelpers.cs:84`), P2 (`ManualLogSource` por camada por bot, `Internal/CustomLayerWrapper.cs:26`, conferido no `BepInEx.dll`), P3 (sem `Dispose`), P4/P5 (armadilhas, hipóteses).
7. Fechamento: [`90-conclusao.md`](../docs/BIGBRAIN/90-conclusao.md) com obrigações O1–O10 para a spec técnica e [`99-divergencias-gemini-v1.md`](../docs/BIGBRAIN/99-divergencias-gemini-v1.md).

**Pendências abertas nesta sessão:**
- [P-2.1] (aberta 2026-10-27) Próximo item: EFT núcleo do cérebro. Categoria: 🔴 bloqueador (do fluxo).
- [P-2.2] (aberta 2026-10-27) Medir o vazamento `ExcludedLayers` por raid. Categoria: 🟡 débito.
- [P-2.3] (aberta 2026-10-27) Loot embutido vs. LootingBots (decidir ao fechar o LootingBots). Categoria: 🟡 débito.
- [P-2.4] (aberta 2026-10-27) Prioridade da camada hospedeira vs. ICM 90 / SAIN / UNTAR / vanilla. Categoria: 🟡 débito.
- [P-2.5] (aberta 2026-10-27) Propor ao DrakiaXYZ a correção de P1/P2. Categoria: 🟢 ideia.

**Revisão de fato anterior:** a Sessão 01 registrava a análise do BigBrain como "estudo concluído" com "overhead mínimo (< 0.05 ms) e política de Zero-GC". A reanálise mostra reflection por frame em `BotBaseBrainUpdatePatch` (`references/spt-bigbrain/Patches/BotBaseBrainUpdatePatch.cs:51-52`) e dois vazamentos por bot. Detalhes em `99-divergencias-gemini-v1.md`. Histórico preservado.

**Cross-refs:**
- Trabalho paralelo neste dia em outro mod: nenhum (o ICM foi só consultado, sem mudança).
