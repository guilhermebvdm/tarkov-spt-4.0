---
title: "Relatório — Quedas de FPS perto de AI (capturas do SPT Runtime Profiler de 2026-10-03)"
date: 2026-10-03
status: 🟢 Vivo
authors: Claude (investigação de performance 2026-10-03, com três revisões independentes por agentes)
---

# Relatório — Quedas de FPS perto de AI

Análise das duas capturas de 30 s feitas em 2026-10-03 com o **SPT Runtime Profiler 0.1.1** em `D:\SPT` (raid em Customs, hospedada nesta máquina, servidor `100.106.152.7`). Objetivo: explicar por que o jogo cai de ~120 FPS para 30–40 FPS perto de AI e ordenar as ações de melhoria.

Termos usados no texto todo:

- **Frame lento**: frame de 33,3 ms ou mais (30 FPS ou menos).
- **Cadeia**: sequência de frames lentos separados por ~0,2 s.
- **Bot ativo**: bot vivo cujo cérebro roda no frame. Conta-se pelas chamadas por frame de `BotStandBy.Update`.
- **Medido**: há número nas capturas. **Lido**: está no código. **Inferência**: conclusão minha sem medida direta. **Estimado**: conta sobre poucos pontos.

---

# Parte 1 — Gerencial

## O que acontece

O frame tem três parcelas de custo, com causas diferentes.

| # | Parcela | Tamanho | O que se sabe |
|---|---|---|---|
| P1 | **Cadeias de frames lentos.** Depois que uma bala ou granada atinge o cenário, o jogo perde 22 a 61 ms a cada 0,2 s, durante ~7,6 s. | 23,2% do tempo da captura `214722` e 12,5% da `215021`. O pior 1% dos frames fica em 78 e 55 ms (13 e 18 FPS). | Ritmo, duração e gatilho **medidos**. Rotina responsável **lida** no VisceralCombat 3.13.1 instalado. O tempo da rotina ainda **não foi medido** diretamente. |
| P2 | **Custo fixo que cresce com bots ativos**, pago por quem hospeda a raid. | Frame normal de 14,8 ms com 17 bots ativos e 12,3 ms com 12 (68 e 81 FPS). | **Estimado** em ~0,5 ms por bot ativo, com só dois pontos. Só 0,12 ms por bot está em métodos medidos. |
| P3 | **Custo fixo que não depende de bot.** | `StanceManager.Update` do TRL-StancesAndMobility: 0,50 ms por frame (0,002 ms em agosto). Passo de física ligado: frame normal de 18,4 ms contra 13,9 ms desligado. | **Medido.** A linha de código responsável pelos 0,50 ms é **inferência**. |

O profiler, no modo `UpdateOnly`, mediu 25% a 28% do tempo de frame. Num frame normal ficam ~4 ms medidos e ~9 ms não medidos (renderização, animação, física nativa, corrotinas, métodos com patch).

## Por que "perto de AI"

Perto de AI há tiro. Cada tiro que termina em cenário inicia uma cadeia (P1). As quedas para 30–40 FPS são as cadeias. A queda de 120 para 60–80 FPS é o custo fixo (P2 e P3).

## Quanto se ganha

| Se… | Captura `214722` | Captura `215021` |
|---|---|---|
| Hoje | 52,4 FPS médio; pior 1% em 77,8 ms (13 FPS) | 69,9 FPS médio; pior 1% em 55,1 ms (18 FPS) |
| As cadeias deixam de existir (medido por substituição dos frames de cadeia pelo frame mediano) | 63,2 FPS médio; pior 1% em 29,4 ms (34 FPS) | 77,2 FPS médio; pior 1% em 20,8 ms (48 FPS) |

## O que fazer, em ordem

| Ordem | Ação | Quem | Prazo de esforço |
|---|---|---|---|
| 1 | **Teste de 10 minutos** (seção 9, sessão 1): um tiro numa parede, com o VisceralCombat ligado e desligado no F12. Confirma ou refuta a causa de P1. | Guilherme, em jogo | minutos |
| 2 | **Decidir a mitigação**: desligar `Visceral Combat Enabled` no F12 para todos os jogadores até a correção sair. Remove o gatilho de P1 e também o desmembramento e os demais efeitos do mod. | Guilherme (decisão de produto) | minutos |
| 3 | **Correção no VisceralCombat** ([item 010](../../mods/VisceralCombat/backlog/010-tiro-cenario-inicia-sondagem/010-tiro-cenario-inicia-sondagem-00-evidencia.md)). O fonte da versão 3.13.1 instalada não está no repositório; é preciso localizá-lo. | Autor do mod | pequeno |
| 4 | **Correção no TRL-StancesAndMobility** ([item 024](../../mods/stancesAndCameraPositionSPT4.0.11/backlog/024-custo-fixo-stancemanager-update/024-custo-fixo-stancemanager-update-00-evidencia.md)): 0,50 ms por frame em toda máquina. | Time TRL | pequeno |
| 5 | **Medir o custo fixo** (seção 9, sessões 2 e 4): raid sem bots, perto × longe de AI, e uma captura como cliente de raid do headless. | Guilherme, em jogo | uma sessão |
| 6 | **Ajustes de AI e de hospedagem** (matriz, A6 a A9), depois de medidos na sessão 2. | Guilherme | configuração |

## Meta proposta (assunção minha, a confirmar)

Em combate perto de AI, como host: nenhum frame lento periódico, pior 1% dos frames em até 25 ms (40 FPS) e frame mediano em até 16,7 ms (60 FPS).

---

# Parte 2 — Técnica

## 1. Dados e método

| Captura | Início (local) | Frames | FPS médio | Mediana | p95 | p99 | Bots ativos | Objetos `Player` |
|---|---|---|---|---|---|---|---|---|
| `2026-10-03_214722` | 21:44:40 | 1.572 | 52,4 | 15,1 ms | 45,6 ms | 77,8 ms | 17 | 21 |
| `2026-10-03_215021` | 21:47:46 | 2.095 | 69,9 | 12,4 ms | 19,8 ms | 55,1 ms | 12 | 21 |

- **Modo `UpdateOnly`**: o profiler instrumenta só métodos chamados `Update`, `LateUpdate`, `FixedUpdate` e `GameUpdate`. O tempo de um método medido inclui o que ele chama e que não é instrumentado.
- **Os 21 objetos `Player` incluem corpos.** A morte acrescenta um componente `Corpse` ao mesmo objeto (`Player.cs:30707`, lido). Entre as duas capturas os bots ativos passam de 17 para 12 e os objetos `Player` ficam em 21 (medido).
- **Papel**: host. A captura contém `FikaHostWorld.FixedUpdate` e `BotStateManager.Update`, que só existem no host.
- **Limite do jogo**: 144 FPS, VSync desligado, NVIDIA Reflex ligado, 3440×1440, TAA High, sem DLSS/FSR (`Graphics.ini`).
- **Perda de detalhe**: a captura `214722` reteve 100 frames com detalhe completo e descartou 39.691 registros (`droppedEntries`). As estatísticas por frame (`frames.csv`) estão completas.
- **Agosto**: as 10 pastas de 22 e 23/08 são 4 capturas distintas (conferido por MD5 do `frames.csv`). Não há registro do que o jogador fazia nelas.
- **Scripts**: [anexos-profiling-2026-10-03/](./anexos-profiling-2026-10-03/). Cada número deste relatório sai de um deles.
- **Revisões independentes**: três agentes, cada um com premissa diferente e sem receber a minha hipótese (seção 7). Reescrevi os achados deles; as tabelas completas estão em [tabelas-de-apoio.md](./anexos-profiling-2026-10-03/tabelas-de-apoio.md).

## 2. Decomposição do frame

Tempo medido e não medido, por faixa de duração do frame (`whatif_calc.py`):

| Faixa | `214722`: frames | % do tempo | Medido | Não medido | `215021`: frames | % do tempo | Medido | Não medido |
|---|---|---|---|---|---|---|---|---|
| até 16,7 ms | 1.014 | 46,5% | 4,4 ms | 9,3 ms | 1.853 | 75,9% | 3,4 ms | 8,9 ms |
| 16,7–33,3 ms | 432 | 29,2% | 6,9 ms | 13,4 ms | 166 | 10,2% | 4,6 ms | 13,9 ms |
| 33,3–50 ms | 56 | 7,4% | 5,2 ms | 34,3 ms | 28 | 4,5% | 4,2 ms | 43,5 ms |
| 50–100 ms | 67 | 15,4% | 6,4 ms | 62,4 ms | 47 | 8,8% | 6,8 ms | 49,7 ms |
| 100 ms ou mais | 3 | 1,6% | 32,0 ms | 124,9 ms | 1 | 0,6% | 5,8 ms | 177,4 ms |

Nos frames lentos o tempo medido é o de um frame normal. O excesso está inteiro fora dos métodos instrumentados.

## 3. Parcela P1 — cadeias de frames lentos

### 3.1 O que foi medido

| ID | Medida | Valor | Script |
|---|---|---|---|
| R1 | Intervalo entre frames lentos | Mediana 0,2041 s (`214722`) e 0,2062 s (`215021`). Na `215021`, 68 de 75 intervalos ficam entre 0,195 e 0,225 s. | `rhythm_calc.py` |
| R2 | O intervalo nunca é menor que 0,199 s dentro de uma cadeia, e o próximo frame lento é o primeiro frame que começa 0,2 s depois do anterior | Acerto do frame exato em 66 de 67 pares (`215021`) | `rhythm_calc.py` |
| R3 | Tamanho das cadeias completas | As três cadeias com início e fim dentro da captura têm 38 frames lentos em 7,66 a 7,79 s. A primeira da `214722` tem 36 ou 37 visíveis, conforme o limiar; o início dela fica perto do começo da captura. | `chains_calc.py`, e contagem dos agentes com limiar de 12 ms |
| R4 | Custo por frame lento é constante dentro da cadeia e diferente entre cadeias | Excesso mediano de 22, 25, 37, 40, 40, 43 e 61 ms | `chains_calc.py` |
| R5 | Cadeias simultâneas | Na `214722`, de 16,33 s a 20,62 s há duas cadeias fora de fase | `chains_calc.py` |
| R6 | O último frame da cadeia custa mais | 100,4 contra 61,0 ms; 66,0 contra 39,9; 66,7 contra 41,0 (razão ~1,65) | agentes 1 e 2 |
| R7 | A cadeia começa ~2,7 s depois de um impacto de bala | `215021`: impactos em 9,25–9,50 s e 20,75 s; cadeias em 12,21 s e 23,58 s. `214722`: os 4 inícios caem 2,7 s depois de janelas com impacto | `impacts_calc.py` |
| R8 | O passo de física do jogo não cresce nos frames lentos | `SyncTransformsClass.Update`: mediana 0,000 ms nos frames lentos; 0 de 76 acima de 0,001 ms na `215021` | agente 2 |
| R9 | O ritmo não existe em agosto | 0, 0, 0 e 1 intervalo de ~0,2 s nas 4 capturas distintas | `rhythm_calc.py` |

### 3.2 O que o código faz (lido na DLL instalada, decompilada)

A DLL instalada é **VisceralCombat 3.13.1**, de 2026-09-28. O fonte no repositório ([mods/VisceralCombat/modded/](../../mods/VisceralCombat/modded/)) é **3.12.9** e não contém a função `IsPelvisCloseToGround`. Tudo abaixo foi lido na decompilação da DLL instalada.

| ID | O que o código faz | Onde (DLL 3.13.1 decompilada) |
|---|---|---|
| V1 | `BodiesImpulsePatch.ProcessImpulse`, que aplica o empurrão da bala em corpos, roda para toda bala que termina num colisor. Ele só retorna cedo para item largado, para jogador vivo e quando `Visceral Combat Enabled` está desligado. Para parede, chão e objeto ele chama `WakeCorpse`. | `BodiesImpulsePatch.cs:46-71` |
| V2 | `GrenadeDeadBodiesPatch.Postfix` chama `WakeCorpse` para cada raiz de objeto dentro do raio de uma granada, com espera inicial de 3,0 s. | `GrenadeDeadBodiesPatch.cs:23-43` |
| V3 | `RagdollHelperClass.WakeCorpse`, que liga a física de um corpo, não confere se o colisor pertence a um corpo. Sem `Player` acima do colisor, ele pega a raiz da hierarquia do objeto atingido, lê todos os `Rigidbody` abaixo dela, grava `isKinematic = false` nos que eram cinemáticos e inicia a corrotina `SleepCorpseWhenAtRest`, uma por raiz. | `RagdollHelperClass.cs:835-886` |
| V4 | `SleepCorpseWhenAtRest`, que espera o corpo parar para desligar a física dele, aguarda 2,5 s e depois confere a cada 0,2 s, até 10 s. Em cada conferência chama `IsPelvisCloseToGround`. | `RagdollHelperClass.cs:759-833` |
| V5 | `IsPelvisCloseToGround`, que confere se a pélvis do corpo está perto do chão, quando não há `Player`, percorre **todos** os objetos abaixo da raiz lendo o nome de cada um à procura de "pelvis". Numa raiz de cenário não há pélvis, então percorre tudo, toda vez. | `RagdollHelperClass.cs:690-757`, `Utils.cs:13-33` |
| V6 | Depois do laço, `IsPelvisCloseToGround` é chamada mais uma vez. Se o resultado é "longe do chão", o código grava `isKinematic = false` em todos os `Rigidbody` da raiz. | `RagdollHelperClass.cs:816-831` |

A conta do laço de V4 em precisão simples dá **38 conferências** com espera de 2,5 s (bala) e **36** com 3,0 s (granada). São os tamanhos medidos em R3.

O diagrama de sequência está em [.diagramas.md](../../.diagramas.md), seção "Tiro em cenário inicia sondagem de 0,2 s".

### 3.3 O que casa e o que falta

| Previsão do código | Medida | Status |
|---|---|---|
| 38 conferências por bala, 36 por granada | Três cadeias completas de 38; uma de 36 ou 37 (não sei se foi granada) | casa nas três completas |
| A cadeia só começa se a raiz atingida tem algum `Rigidbody` | Na `214722` há impacto em 45 de 120 janelas e só 4 inícios de cadeia | coerente; não sei quais objetos foram atingidos |
| Primeira conferência 2,5 + 0,2 s depois do tiro | 2,70 s e 2,71 s | casa |
| Última conferência chama a função cara duas vezes | Último frame ~1,65 vez o custo | casa |
| Uma corrotina por raiz, com custo próprio | Cadeias simultâneas com custos diferentes | casa |
| Só existe com a versão nova do mod | Ausente em agosto (VisceralCombat 3.8.2 na época) | casa |
| Cada conferência custa 22 a 61 ms | **Não medido.** `UpdateOnly` não instrumenta a função. | inferência |
| A conferência vai até 10 s porque o resultado é sempre "longe do chão" | **Não medido.** | inferência |

**Conclusão:** a atribuição das cadeias a `SleepCorpseWhenAtRest` é sustentada por cinco medidas independentes e pela leitura do código. O que falta é medir o tempo de `IsPelvisCloseToGround`, o que o teste da seção 9 faz.

### 3.4 Efeitos além do FPS (lidos, não observados em jogo)

- **Cenário com física ligada.** V3 e V6 gravam `isKinematic = false` em `Rigidbody` de objetos de cenário atingidos por bala. Não observei o efeito em jogo.
- **Memória.** Ler o nome de cada objeto cria um texto novo por objeto, e a coleta de memória fica desligada durante a raid. É inferência que isso contribui para o crescimento de memória registrado em agosto.
- **Coop.** O patch roda em todo processo em que o cálculo de balística é chamado. Não verifiquei se o Fika o chama no cliente para balas de outros jogadores e de bots.

## 4. Parcelas P2 e P3 — custo fixo

### 4.1 Métodos medidos, com o que fazem (lido no código)

| ID | Método | O que faz | ms por frame (`214722` · `215021`) |
|---|---|---|---|
| M1 | `GameWorldUnityTickListener.Update` (EFT) | Avança o mundo da raid uma vez por frame: movimento, saúde, mãos e animador de cada personagem vivo, e a balística. No host, o SAIN acrescenta aqui a atualização dos bots dele. | 1,12 · 0,65 |
| M2 | `BotStateManager.Update` (Fika, só no host) | Executa o cérebro de todos os bots (`BotsController.method_0`) e, 20 vezes por segundo, envia o estado deles aos clientes. | 0,30 · 0,24 |
| M3 | `StanceManager.Update` (TRL-StancesAndMobility 2.25.3) | Lê o estado do jogador local e as teclas de postura; troca a postura. Não percorre bots. | 0,50 · 0,49 |
| M4 | `EnemyPartsClass.Update` (SAIN) | Para cada par bot × inimigo conhecido, responde se há linha de visão para alguma parte do corpo. | 0,14 · 0,07 |
| M5 | `EnemyPartDataClass.Update` (SAIN) | Para cada parte do corpo de cada par, marca "visível" se o último raio bem-sucedido tem até 0,25 s. | 0,20 · 0,10 |
| M7 | `SyncTransformsClass.Update` (EFT) | Executa um passo da simulação de física quando há corpo ou objeto registrado e visível. | 0,50 · 0,0004 |
| — | Total medido na thread principal | | 5,30 · 3,56 |

### 4.2 O que os dados permitem dizer

| ID | Afirmação | Status |
|---|---|---|
| B1 | Os métodos que crescem com bots (M1 + M2 + raios do SAIN) somam 2,11 ms por frame com 17 bots ativos e 1,26 ms com 12. | medido |
| B2 | Pares bot × inimigo do SAIN: 187 com 17 bots e 94 com 12. Isso é 0,65 × N². O custo do SAIN em M4 e M5 cresce com o quadrado do número de bots. | medido, dois pontos |
| B3 | O frame normal mediano é 14,8 ms com 17 bots e 12,3 ms com 12: 0,51 ms por bot ativo. As duas capturas diferem também em combate e em física. | estimado; correlação |
| B4 | Com o passo de física ligado (35 de 120 janelas na `214722`), o frame normal mediano é 18,4 ms contra 13,9 ms. | medido |
| B5 | `StanceManager.Update` custava 0,002 ms por frame na versão 2.17.1 (agosto) e custa 0,49–0,50 ms na 2.25.3. | medido |
| B6 | A origem de B5 é a linha que procura um componente pelo nome a cada frame, `GetComponent("PlayerLadderController")`, que entrou no commit `38c9bad6` de 2026-09-07 ([StanceManager.cs:162](../../mods/stancesAndCameraPositionSPT4.0.11/modded-testchannel/StanceManager.cs#L162)). | inferência |
| B7 | O ORBIT inteiro custa 0,07 ms por frame. | medido |
| B8 | A proximidade dos bots não explica o tempo de frame dentro de cada captura (R² de 0,00 a 0,07, por indicador indireto). O que pesa é quantos bots estão ativos no mapa. | medido, indicador indireto |

### 4.3 O que não foi medido

| ID | Trabalho | Como medir |
|---|---|---|
| U1 | Animação e pose de cada personagem (`Player.LateUpdate`, 21 vezes por frame) | Profiler em `Focused` com `TypeContains = Player` |
| U2 | Subsistemas de cada bot (sensores, mira, movimento) | `Focused` com `MethodContains = ManualUpdate` |
| U3 | Decisão do SAIN por bot e montagem dos lotes de raios | `ModAttribution` |
| U4 | Renderização, sombras, animadores e física nativos | Nenhum modo deste profiler. CapFrameX separa CPU de GPU; teste gráfico A/B |
| U5 | Custos em um cliente (personagem observado, interpolação) | Captura como cliente de raid do headless |
| U6 | Frame com zero bots | `No AI = true` em `com.fika.core.cfg` |

## 5. Host × cliente

As duas capturas são de host. Lido no código do Fika e do SAIN:

| ID | Custo | Host | Cliente |
|---|---|---|---|
| H1 | Cérebro dos bots, SAIN e envio de estado (M2, M4, M5) | paga | não paga |
| H2 | Interpolação e atualização leve de cada bot observado | não (só para humanos) | paga |
| H3 | Animação e renderização dos personagens | paga | paga |
| H4 | `StanceManager.Update` (M3) | paga | paga |
| H5 | Cadeias do VisceralCombat (P1) | paga (medido) | não verificado |

Quando o headless hospeda a raid, o jogador não paga H1. **Não há nenhuma captura de cliente**; o custo por bot num cliente é desconhecido.

## 6. Hipóteses descartadas ou rebaixadas

| ID | Hipótese | Resultado | Evidência |
|---|---|---|---|
| D1 | A corrotina de contato `PlayerContactPushPatch.PeriodicCheckLoop` do VisceralCombat causa os frames lentos (hipótese da análise prévia) | Rebaixada | Ela é uma corrotina única: não produz cadeias de 38 frames, nem cadeias simultâneas, nem último frame maior. Com a configuração instalada (`Player Body Collision = false`, `Item Physics = false`) ela faz só uma consulta de 0,6 m. Fora das cadeias não há ritmo de 0,2 s. |
| D2 | "Andar × parado" liga e desliga as rajadas | Descartada | As cadeias têm tamanho fixo e começam 2,7 s depois de um impacto. A minha pergunta sobre movimento induzia a resposta. |
| D3 | Coleta de memória | Descartada | Toda troca de modo passa por `MemoryControllerClass.cs:99`, que grava no log; a última linha gravada é "Disabled", às 21:40:39, antes da raid. |
| D4 | Exceção gravada em log a cada 0,2 s | Descartada | `errors.log` do jogo: 1 linha por janela. `Player.log`, que contém as linhas do BepInEx: 0 ocorrências de `PlayerContactPush` e nenhuma exceção periódica. |
| D5 | Física nativa (PhysX) | Refutada | R8. O frame lento custa o mesmo com o passo de física ligado e desligado. |
| D6 | TRL-DynamicSpawn | Descartada para P1 | A DLL instalada não tem espera de 0,2 s; o trecho do repositório não existe nela. |
| D7 | SAIN, Fika, ORBIT, EFT | Descartadas para P1 | Em 121 das 124 DLLs instaladas, decompiladas, só existem dois `WaitForSeconds(0.2f)`, os dois no VisceralCombat. |

## 7. Como a análise prévia foi corrigida

Os 18 itens da revisão do plano, e o que foi feito com cada um:

| # | Item | O que foi feito |
|---|---|---|
| 1 | "21 vivos" contava corpos | Corrigido: 21 objetos `Player`; 17 e 12 bots ativos (seção 1) |
| 2 | "10 capturas de agosto" | Corrigido: 4 distintas, por MD5 |
| 3 | Métodos descritos pelo nome | Corrigido: lidos no código (seção 4.1) |
| 4 | Sintoma "perto de AI" × hipótese "andando" | Resolvido: o gatilho é impacto de bala (seção 3) |
| 5 | Nenhuma fase media a parte não medida | Seções 4.3 e 9 (sessões 2, 3 e 4) |
| 6 | Descartes largos demais | Refeitos com leitura de código e do `Player.log` (D3, D4) |
| 7 | Ordem das fases | Custo por bot marcado como estimado; medição na sessão 2 |
| 8 | Resposta induzida | Rebaixada (D2) |
| 9 | Agente recebia a conclusão e rodava tarde | Rodou antes das capturas e sem a hipótese; achou outra rotina |
| 10 | Troca de modo junto com os testes | Sessão 1 fica em `UpdateOnly`; `Focused` vai para a sessão 3 |
| 11 | "Sem Visceral" removia o mod inteiro | Trocado pelo interruptor `Visceral Combat Enabled` no F12, sem remover arquivo |
| 12 | Uma captura por condição | Três repetições e ficha de captura (seção 9) |
| 13 | Sem critério nem meta | Tabela resultado → conclusão (seção 9.4) e meta (Parte 1) |
| 14 | Medida de host generalizada | Seção 5 e sessão 4 |
| 15 | Busca de temporizadores incompleta | 121 DLLs decompiladas, 100 arquivos de configuração (D7) |
| 16 | Roteiro sem pré-requisitos nem desfazer | Seções 9.1 e 9.5 |
| 17 | Matriz sem separar medido de estimado | Coluna própria (seção 8) e sessão de validação |
| 18 | `.diagramas.md` com outro conteúdo | Seção nova acrescentada ao fim, sem alterar o que existia |

## 8. Matriz de ações

Ordenada por ganho ÷ esforço. "Ganho" separa o frame lento (P1) do frame normal (P2 e P3).

| ID | Ação | Tipo | Ganho | Base do ganho | Esforço | Risco de jogo | Risco de coop | Confiança | Depende de |
|---|---|---|---|---|---|---|---|---|---|
| A1 | Desligar `Visceral Combat Enabled` no F12 | Configuração | Remove as cadeias: pior 1% de 78 → 29 ms e de 55 → 21 ms | Medido por substituição; causa lida | Minutos | Perde desmembramento, sangue e ragdoll do mod | Cada jogador tem a própria configuração; todos precisam desligar | Alta após a sessão 1 | Decisão de produto |
| A2 | `WakeCorpse` retorna quando o colisor não pertence a um corpo | Correção pequena | O mesmo de A1, sem perder o mod. Também deixa de ligar a física de objetos de cenário | Lido; estimado | Pequeno | Corpos colocados no mapa sem `Player` precisam continuar funcionando (não verificado) | Só DLL de cliente; todos recebem a mesma | Alta após a sessão 1 | Fonte da 3.13.1 |
| A3 | Procurar a pélvis uma vez, antes do laço, em `SleepCorpseWhenAtRest` | Correção pequena | Tira o custo por conferência (22–61 ms → um raio) | Lido; estimado | Pequeno | Nenhum previsto | Igual a A2 | Alta após a sessão 3 | Fonte da 3.13.1 |
| A4 | `StanceManager.Update`: não procurar componente pelo nome a cada frame | Correção pequena | 0,5 ms por frame normal, em toda máquina | Regressão medida; linha é inferência | Pequeno | Postura em escada precisa continuar correta | Nenhum (só jogador local) | Média | A/B da correção |
| A5 | Ramo final de `SleepCorpseWhenAtRest`: não deixar corpo com física ligada sem prazo | Correção pequena | Até 4,5 ms por frame normal enquanto a física fica ligada | B4 medido; relação com este ramo é inferência | Pequeno | Corpo apoiado em móvel pára onde está | Igual a A2 | Baixa | Sessão 3 |
| A6 | Hospedar raids no headless (`Auto Use Headless`) | Mudança estrutural | Tira H1 do processo do jogador: até ~2 ms medidos mais a parte não medida | Lido; estimado | Médio | Nenhum | Depende da saúde do headless (há um caso de falta de memória em aberto) | Média | Sessão 4 |
| A7 | `Customs Max Bots` de 15 para 12 | Ajuste de AI | ~0,5 ms por bot ativo no host | Estimado, dois pontos | Minutos | Mapa mais vazio | Nenhum | Baixa | Sessão 2. Havia 17 ativos com teto 15 (não explicado) |
| A8 | Intervalos de atualização do SAIN para bots distantes (`LODMidIntervalSeconds`, `LODFarIntervalSeconds`) | Ajuste de AI | Reduz a parte do SAIN em M1 para bots a mais de 50 m | Estimado | Minutos | Bot distante reage mais devagar | Só host | Baixa | Conferir que a 4.8.0 tem os campos |
| A9 | Despawn por distância do TRL-DynamicSpawn (`Enable Spawn Bubble` + `enableDespawn` no servidor) | Mudança estrutural | Menos bots ativos longe dos jogadores | Estimado | Médio | Bots somem; precisa considerar todos os humanos | Alto | Baixa | Mod em revisão por terceiros: só proposta |
| A10 | Teste gráfico: DLSS Quality, sombras 2, SSR Medium | Diagnóstico | Diz se o frame normal é limitado por GPU | — | Minutos | Só visual | Nenhum | — | Sessão 2 |
| A11 | Tempo de vida do corpo de 5 para 3 min (`Corpse Lifetime`) | Ajuste de AI | Pequeno: corpo custa 0,001 ms em `Update`; renderização não medida | Medido (parte) | Minutos | Loot do corpo vira mochila mais cedo | Nenhum | Baixa | — |

Chaves que hoje não têm efeito (lido): `Enable AoI Culling` e `Enable Network Threading` do Fika (a 2.3.21 instalada não tem esse código) e `Enable Despawn System` do TRL-DynamicSpawn (a 3.7.25 não registra a chave).

## 9. Protocolo de capturas

### 9.1 Antes

1. Raid **solo**, como host, em Customs. Anotar a ficha: mapa, ponto, bots por perto, o que foi feito em cada captura.
2. Em `D:\SPT\BepInEx\config\BepInEx.cfg`, `[Logging.Disk] Enabled = true` (hoje `false`). Dá o log dos mods para datar eventos.
3. Em `D:\SPT\BepInEx\config\com.spt.runtimeprofiler.cfg`, `MaxDeepFrames = 500`. Manter `Mode = UpdateOnly`.
4. Depois de cada captura (F8 inicia, F11 exporta), conferir no `capture.json`: `droppedEntries = 0` e `stackMismatches = 0`.

### 9.2 Sessão 1 — confirma a causa de P1 (uma raid, sem reiniciar, sem mexer em arquivo)

| Teste | Como | Previsto se a causa estiver certa |
|---|---|---|
| T1 | Lugar quieto, parado, sem tecla de movimento. F8; aos ~3 s, **um** tiro numa parede ou construção; esperar a captura acabar. Repetir em 3 paredes diferentes. | 2,7 s sem nada; depois 38 frames lentos a cada ~0,2 s por ~7,6 s; o último maior. |
| T2 | Mesmo lugar. F8; andar 30 s **sem nenhum tiro**. | Nenhuma cadeia. |
| T3 | F12 → `Visceral Combat Enabled = false`. Repetir T1. Religar depois. | Nenhuma cadeia. |
| T4 (opcional) | Uma granada longe de corpos. | Cadeia de 36 frames lentos, começando 3,2 s depois. |

### 9.3 Demais sessões

| Sessão | Preparação | Capturas | Responde |
|---|---|---|---|
| 2 — custo fixo | `com.fika.core.cfg`, `[Advanced] No AI = true` para a referência sem bots; depois raid normal | Sem bots, parado. Com bots: parado longe de AI (mais de 150 m) e parado perto (menos de 40 m, visíveis), sem tiro. Três de cada. Opcional: CapFrameX junto. | Frame com zero bots; "perto" × "quantidade"; CPU × GPU |
| 3 — mede a rotina | Profiler em `Mode = Focused`, `AssemblyContains = VisceralCombat`, `CaptureDescendants = true`; reiniciar o jogo | Repetir T1 | Tempo de `IsPelvisCloseToGround` por chamada |
| 4 — cliente | Entrar como cliente numa raid hospedada pelo headless | T1 e uma captura perto de AI | Se o cliente paga P1; custo por bot no cliente |
| 5 — validação | Com a ação aplicada (A1, depois A2 a A4) | Repetir T1 e a captura perto de AI em combate | Ganho medido de cada ação |

### 9.4 Resultado → conclusão → próximo passo

| Resultado | Conclusão | Próximo passo |
|---|---|---|
| T1 dá cadeia de 38; T2 não dá; T3 não dá | Causa de P1 confirmada no gatilho | A1 como mitigação; A2 e A3 para o autor; sessão 3 só para dimensionar |
| T1 dá cadeia; T3 também dá | O interruptor do F12 não cobre o caminho | Ler de novo `ProcessImpulse`; sessão 3 |
| T1 não dá cadeia | O gatilho não é qualquer tiro em cenário | Repetir em outros tipos de objeto (porta, veículo, chão); sessão 3 com `ModAttribution` |
| T2 dá cadeia sem tiro | Há outro gatilho (contato ou outro mod) | Sessão 3 com `ModAttribution` |
| Sessão 3: `IsPelvisCloseToGround` com dezenas de ms por chamada | Custo confirmado | A3 |
| Sessão 3: métodos do VisceralCombat abaixo de 1 ms e frames lentos continuam | O custo é de outro lugar | `ModAttribution`; depois `Focused` com `TypeContains = Physics` |

### 9.5 Depois

Religar `Visceral Combat Enabled`, voltar `No AI = false`, `Mode = UpdateOnly` e `[Logging.Disk] Enabled = false`.

## 10. O que não foi verificado

- O tempo de `IsPelvisCloseToGround` por chamada, e quais objetos de cenário foram atingidos.
- Se as cadeias ocorrem com o profiler sem capturar (CapFrameX responde).
- Onde está o fonte do VisceralCombat 3.13.1.
- Se o cliente Fika paga as cadeias.
- Se o frame normal é limitado por CPU ou por GPU.
- Por que havia 17 bots ativos em Customs com `Customs Max Bots = 15`.
- A configuração que o servidor `100.106.152.7` entrega ao TRL-DynamicSpawn.
- Se os quatro filtros do modo `Focused` se combinam por "E" ou por "OU".
- O frame de 183 ms que abre a primeira cadeia da captura `215021`, e os frames de 72–74 ms em `InputManager.Update` aos ~2,2 s das duas capturas.

## Histórico

| Data | Autor | Descrição |
|---|---|---|
| 2026-10-03 | Guilherme | docs(harness): document --tag, --force and release URLs of add-mod.sh in the command |
