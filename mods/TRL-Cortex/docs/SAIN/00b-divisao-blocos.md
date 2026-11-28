---
title: SAIN — Proposta de divisão em blocos
date: 2026-11-01
authors: [Saraiva, Claude]
status: 🟢 aprovada pelo usuário (2026-11-01)
---

# SAIN — Proposta de divisão em blocos

> Fonte de referência: [`mods/SAIN/original`](../../../SAIN/original), **4.4.3** (`SAINVersion` em `SAIN/Plugin/AssemblyInfoClass.cs:27`), cliente + mod de servidor. Inventário: [`00-inventario.md`](00-inventario.md). São 413 arquivos, 61 mil linhas, 632 tipos, 237 ocorrências de patch, 60 chamadas BigBrain e 2 `.Bind`; a configuração real fica nos presets JSON.
> Divisão gerada e provada por [`scripts/divisao_sain.py`](../../scripts/divisao_sain.py): **413 de 413 arquivos com bloco, 0 sem bloco**. Listas por bloco em `S<nn>-lista-arquivos.txt`.

Executor: Claude, em formato **profundo** (procedimento §5), exceto no S15 (editor de presets, interface), que usa o formato enxuto (§8.1). O SAIN é a referência de comportamento que o Cortex precisa superar.

## Delta do fork multithread (4.8.0, o instalado)
Fica **dentro de cada bloco**, não num bloco separado (procedimento §3.1). Cada bloco termina com uma seção **"Diferenças do fork multithread"**: uma linha por arquivo diferente, com o que o original faz, o que o fork faz (`arquivo:linha` dos dois lados), a auditoria de origem (`AUD-NN-MM`, quando o comentário estiver no código) e um veredito:

| Veredito | Quando | O que o Cortex faz |
|---|---|---|
| ✅ Otimização melhor | Mesmo comportamento, custa menos | Copia a técnica |
| 🔧 Correção de comportamento | Conserta um defeito do original | Já nasce corrigido; o original continua a referência do resto |
| ➖ Sem ganho | Mudança cosmética ou neutra | Ignora |
| ⚠️ Arriscado | Pode funcionar, mas com risco: API da Unity fora da thread principal, estado compartilhado sem trava, efeito no comportamento não medido | Evita ou só usa depois de medir; registra o porquê |
| ❌ Descartar | Não faz sentido ou é pior que o original: perde comportamento, custa mais, introduz defeito, ou a premissa da mudança está errada | Fica com o original; registra o porquê, para não repetir o erro |

O `90-conclusao` junta as linhas de todos os blocos numa lista só. Contagem com `diff` sem diferença de fim de linha:

| Bloco | Arquivos diferentes | Linhas diferentes |
|---|---|---|
| S02 (ciclo de vida, LOD, jobs) | 14 | 1162 |
| S10, S04, S09, S08, S06, S11, S14, S07, S15, S03, S01 | 2 a 10 cada | 51 a 224 cada |
| S05, S12, S13 | 1 a 2 cada | 10 a 18 cada |

Quase todo o trabalho do fork está no S02.

## Blocos (ordem de leitura)

| Bloco | Tema | O que entra | Arquivos | Linhas |
|---|---|---|---|---|
| **S01** | Entrada, registro e interop | `SAINPlugin`, `Plugin/` (`BigBrainHandler`: camadas adicionadas e removidas por cérebro; `SAINEnableClass`, `ModDetection`, `PresetHandler`, `SAINDifficultyClass`), `Interop/` (API pública para outros mods), `Interfaces.cs`, mod de servidor | 20 | 3147 |
| **S02** | Ciclo de vida e custo | `Components/` (bot, jogador, mundo, gerente), `BotBase`, ativação, `SAINAILimit` (limite por distância), `SAINNotLooking`, `BotManager/Jobs` e `Types/Jobs` (raycasts em lote), `PlayerManager` (menos portas), `Patches/GameWorld` (criação e tick dos componentes), `PlayerTransformClass` | 40 | 5306 |
| **S03** | Camadas BigBrain | `Layers/`: combate solo e de grupo, extração, paz, debug, flashbang; prioridades e condições de entrada | 33 | 3666 |
| **S04** | Visão e luz | `Bot/Sense/` (menos audição), `Bot/EnemyClasses/Vision/` (ganho de visão, distância, ângulos e partes do inimigo), `VisionPatches`, `Patches/Aim`, partes do corpo, detecção de luz e lanterna, equipamento (modificadores de visibilidade) | 23 | 3608 |
| **S05** | Audição e som | `Bot/Sense/Hearing/`, `EnemyClasses/Other/EnemyHearing`, `BotHearingClass`, `HearingPatches`, `Patches/BotHearing/`, som do jogador, `SoundEvent`, `AISoundData` | 19 | 2400 |
| **S06** | Estado por inimigo | `Bot/EnemyClasses/` (menos visão e audição) e `Bot/EnemyControllers/`: o que o bot sabe de cada inimigo (última posição, caminho até ele, status, mira) | 13 | 3774 |
| **S07** | Cobertura | `SAINCoverClass`, `Coverfinder/`, `CoverFinderComponent` | 10 | 2119 |
| **S08** | Movimento | `Bot/Mover/`, `Bot/Steering/` (para onde olha), `Bot/Doors/` e `PlayerManager/Doors`, `SAINBotUnstuckClass` (destravamento; usa a escalada do jogo, `TryVault`, e teleporta como último recurso), `MovementPatches`, `NavMeshHelpers` | 28 | 5603 |
| **S09** | Decisão de combate | `Bot/Decision/` (solo, grupo, autocuidado), `Bot/Info/` (personalidade e papel em uso), `CurrentTargetClass` | 13 | 3204 |
| **S10** | Armas, tiro e granadas | `Bot/WeaponFunction/` (mira, rajada, recarga, supressão), `Patches/Shoot/`, granadas, mãos ocupadas | 22 | 3976 |
| **S11** | Grupo, busca e fala | `Squad`, `BotSquads`, `MemberInfo`, personalidade de grupo, `Bot/Search/`, `Bot/Talk/`, `TalkPatches` | 13 | 4482 |
| **S12** | Medicina, extração, memória e ambiente | `Bot/Medical/`, `Bot/Memory/`, mochila e peso, extração (`BotExtractManager`, `ExtractFinderComponent`, `ExtractPositionFinder`), clima e hora | 21 | 2487 |
| **S13** | Patches gerais, utilitários e modelos | `GenericPatches`, `FixPatches`, `Patches/Fixes`, `Patches/Event`, `Patches/UI`, `Helpers/`, `Extensions/`, `Models/`, dados de jogador, `Logger`, `SAINEnum` | 59 | 4155 |
| **S14** | Presets: valores e personalidades | `Preset/GlobalSettings/` (35 categorias), `Preset/BotSettings/`, `Preset/Personalities/`, `GearStealthValues`, classes de preset da raiz | 71 | 7248 |
| **S15** | Editor de presets (F6) | `Preset/Editor/`, só interface. **Formato enxuto** | 28 | 5882 |

S02, S08, S14 e S15 passam de 5 mil linhas. Se algum ficar grande demais na leitura, divide-se em `a`/`b`, como no EFT núcleo, e aviso antes.

## Perguntas que cada bloco precisa responder

**S01**
1. Quais camadas o SAIN adiciona e quais vanilla ele remove em cada cérebro? Isso responde a pendência do EFT núcleo sobre "quantas camadas o SAIN remove" e o caso de perda de regra por sobreposição.
2. O que a API de interop expõe e quem a usa (QuestingBots, LootingBots, ORBIT)? Isso decide o que o Cortex precisa imitar para não quebrar esses mods.
3. Quando o SAIN se desliga para um tipo de bot e o que fica com o vanilla?

**S02**
1. O que roda por frame, por bot e por intervalo, e onde está o custo de 8 a 10 fps que o BotMeter não achou nos métodos medidos (componentes, jobs, `sain_cover`)?
2. Como funciona o limite por distância (`SAINAILimit`) e o que o fork multithread mudou nele?
3. Alocações e vazamentos entre raids: o que é criado por bot e como é liberado.

**S03**
1. Prioridade e condição de entrada de cada camada; como convivem com as do vanilla e de outros mods (LootingBots, QuestingBots).
2. Onde o fork com config personalizada pode ter ficado passivo: qual valor de preset bloqueia a entrada em combate.

**S04, S05**
1. Como o SAIN muda a visão e a audição do vanilla (D-07, D-08 do EFT núcleo) e quanto isso custa.
2. Luz, lanterna, vegetação e equipamento: quais fatores mudam a chance de ver ou ouvir.

**S06**
1. Que estado o bot guarda por inimigo, com que frequência atualiza e quanto custa com muitos inimigos.
2. Como o bot decide que perdeu o inimigo e quando procura.

**S07**
1. Como o SAIN acha cobertura: pontos do jogo, pontos gerados por raycast ou os dois? Isso liga com a obrigação WO2 do Waypoints (ponto fora da malha) e com a pergunta 3 do Waypoints (pontos táticos próprios).
2. Custo da busca de cobertura e quando ela roda.

**S08**
1. Como o SAIN anda, corre, se inclina e abre portas, comparado ao vanilla (P-02 a P-05).
2. **Destravamento:** o SAIN já chama a escalada do jogo (`Bot.Mover.TryVault`, ligada por `VAULT_UNSTUCK_TOGGLE`) quando o bot trava. Falta saber se é só para destravar ou também na rota, e se existe pulo. É a pergunta 1 do Waypoints.
3. Como trata caminho parcial (obrigação WO1 do Waypoints).

**S09**
1. A árvore de decisão de combate: entradas, saídas e quais valores de preset pesam em cada escolha (agressividade, recuo, avanço, flanco).
2. O que o Cortex precisa manter, melhorar ou cortar.

**S10**
1. Mira, rajada, supressão e recarga: o que muda em relação ao vanilla (N04b) e o que deixa o bot "perigoso".
2. Uso de granada: quando e como.

**S11**
1. Coordenação de grupo: papéis, comunicação e quem decide.
2. Busca: como o bot procura um inimigo perdido (T-09 do EFT núcleo: o vanilla só anda até a última posição).
3. Fala: custo e efeito tático (avisa o jogador?).

**S12**
1. Cura e extração: quando o bot sai do combate para se curar e como isso convive com o ICM.
2. Memória curta e itens: o que guarda e quanto custa.

**S13**
1. Cada patch geral: alvo, motivo e efeito colateral (inclui R-01 do EFT núcleo: o SAIN desliga o cancelamento de dano de bot em humano).
2. Utilitários que o Cortex pode copiar.

**S14**
1. Mapa dos valores que controlam agressividade, percepção e precisão, com o padrão de cada um. É a base para achar o que deixou a config personalizada passiva (protocolo de teste, §12).
2. Personalidades: o que cada uma muda.

**S15**
1. Só o que o editor muda em tempo de jogo (salvar, recarregar preset) e se há custo em raid.

## Fechamento
`90-conclusao`, `91-indice-achados` e `99-divergencias-gemini-v1`, este contra as 6 partes de [`_gemini-v1/SAIN`](../_gemini-v1/SAIN/). A bateria `rodada_checagem.py` passa a incluir cada bloco aprovado.

## Ajuste da divisão (2026-11-01, ao abrir o S04)
A regra de arquivos mandava `Bot/Sense/Hearing/` para o S04 (a regra da visão vinha antes) e deixava a visão por inimigo (`EnemyClasses/Vision/`) no S06. O ajuste junta cada tema no seu bloco: visão no S04 (23 arquivos), audição no S05 (19), e o S06 fica com o resto do estado por inimigo (13). S01 a S03, já aprovados, não mudam (mesmas listas). Contagem refeita pelo `divisao_sain.py`: 413 de 413 arquivos com bloco.

## Errata (2026-11-01, achado no S08)
A linha do S08 na tabela e a pergunta 2 do S08 diziam que o `SAINBotUnstuckClass` "teleporta como último recurso" e que a escalada é "ligada por `VAULT_UNSTUCK_TOGGLE`". A leitura mostrou o contrário: o teleporte e a escalada automática dessa classe são código morto (a corrotina está vazia), e a escalada que acontece de fato vem do seguidor de caminho, que ignora essa opção. Detalhe no [S08 §3.3 e §7.2](S08-movimento.md). A tabela fica como estava (é a previsão de antes da leitura).

## Ajuste da divisão (2026-11-01, ao abrir o S14)
O S14 (71 arquivos, 7248 linhas, 985 membros, quase todos campos de configuração) foi dividido em duas partes, como previsto acima para os blocos de mais de 5 mil linhas: **S14a** = `Preset/GlobalSettings/` (36 arquivos, 3884 linhas, configuração global) e **S14b** = o resto (35 arquivos, 3364 linhas: a raiz de `Preset/`, `BotSettings/`, `Personalities/` e `GearStealthValues/`, configuração por bot e personalidades). Listas `S14a-lista-arquivos.txt` e `S14b-lista-arquivos.txt`, cuja união é a `S14-lista-arquivos.txt`.
