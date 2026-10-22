---
title: "Relatório — Quedas de FPS perto de AI (capturas do SPT Runtime Profiler de 2026-10-03)"
date: 2026-10-03
status: 🟢 Vivo
authors: Claude (investigação de performance 2026-10-03, com cinco revisões independentes por agentes)
---

# Relatório — Quedas de FPS perto de AI

Análise de duas capturas de 30 s feitas em 2026-10-03 com o **SPT Runtime Profiler 0.1.1** em `D:\SPT`, numa raid em Customs hospedada nesta máquina (servidor `100.106.152.7`).

Para continuar a investigação, começar pelo [handoff](./handoff-quedas-fps-perto-de-ai-2026-10.md). Dados das gravações e scripts: [anexos-profiling-2026-10-03/](./anexos-profiling-2026-10-03/); a página também está em [pagina-relatorio.html](./anexos-profiling-2026-10-03/pagina-relatorio.html).

Página com os gráficos frame a frame: <https://claude.ai/artifact/HbXhgMqjyzFyA9ThcZnJxC> (aberta a quem tem o link).

**Relato que motivou o trabalho:** o jogo fica em ~120 FPS em momentos normais e cai para 30–40 FPS perto de AI. **Medido nas capturas:** 52,4 e 69,9 FPS médios. Nenhuma captura mostra os 120.

## Termos

Todo termo usado neste relatório está definido aqui. A página com os gráficos traz o mesmo glossário.

### Medida de desempenho

| Termo | Significado |
|---|---|
| **Frame** | Uma imagem desenhada pelo jogo. Quanto menos tempo cada uma leva, mais fluido. |
| **FPS** (frames por segundo) | Quantos frames o jogo desenha por segundo. 120 FPS = 8,3 ms por frame; 60 FPS = 16,7 ms; 30 FPS = 33,3 ms. |
| **ms** (milissegundo) | Milésimo de segundo; unidade de duração de um frame. |
| **Frame mediano** | A duração do frame do meio, quando todos os frames de uma captura são ordenados do mais rápido ao mais lento. Representa o frame típico. |
| **Frame normal** | Frame abaixo de 33,3 ms. |
| **Frame lento** | Frame de 33,3 ms ou mais (30 FPS ou menos). O jogador percebe como travada. |
| **Pior 1% dos frames** (p99) | A duração que só 1 em cada 100 frames ultrapassa. |
| **p95** | A duração que só 5 em cada 100 frames ultrapassam. |

### Termos desta investigação

| Termo | Significado |
|---|---|
| **Captura A** | `2026-10-03_214722`, iniciada às 21:44:40. 17 bots ativos. Impacto de bala em 45 das 120 janelas de 250 ms (tiroteio contínuo). |
| **Captura B** | `2026-10-03_215021`, iniciada às 21:47:46, na mesma raid. 12 bots ativos. Impacto de bala em 5 das 120 janelas (dois tiroteios curtos). |
| **Janela de 250 ms** | O profiler soma o custo de cada rotina em fatias de 250 ms. Uma captura de 30 s tem 120 janelas. |
| **Cadeia** | Sequência de frames de cadeia a cada 0,2 s, por cerca de 7,7 s. |
| **Frame de cadeia** | Frame pelo menos 12 ms mais longo que o frame mediano da captura e que cai 0,2 s depois de outro igual. Cada cadeia completa tem 38. |
| **Sondagem** | A rotina `SleepCorpseWhenAtRest` do mod VisceralCombat, que espera um corpo parar para desligar a física dele. |
| **Conferência** | Cada passo de 0,2 s da sondagem. |
| **Pélvis** | O osso da bacia do personagem. A sondagem procura a pélvis para saber se o corpo está deitado. |
| **Raiz do objeto atingido** | O objeto que contém todas as peças daquilo que a bala acertou. Num corpo é o personagem; numa parede, o prédio inteiro. |
| **P1 a P4** | As parcelas do custo: P1 cadeias; P2 custo por bot ativo; P3 rotina de postura; P4 física do jogo ligada. |
| **A1 a A11** | As ações da matriz (seção 8). |
| **T1 a T4** | Os testes em jogo da sessão 1 do protocolo (seção 9.3). |
| **R1 a R10, V1 a V6, B1 a B8, M1 a M8, H1 a H5, D1 a D7, U1 a U6** | Identificadores das linhas das tabelas técnicas: medidas do ritmo (R), leitura do VisceralCombat (V), afirmações sobre custo fixo (B), métodos medidos (M), host × cliente (H), hipóteses descartadas (D), trabalho não medido (U). |

### Jogo, servidor e ferramentas

| Termo | Significado |
|---|---|
| **Raid** | Uma partida num mapa do Tarkov. Customs é o mapa das duas capturas. |
| **Bot ativo** | Bot vivo para o qual o jogo calcula decisões em todo frame. Contei pelo número de chamadas por frame de `BotStandBy.Update`, a rotina do jogo que confere se cada bot vivo entra em espera por distância. |
| **Objeto `Player`** | Todo personagem na raid, vivo ou morto. Um corpo continua sendo um objeto `Player`. |
| **Host** | O processo que hospeda a raid: executa a inteligência dos bots, calcula as balas de todos e envia o estado aos outros. |
| **Cliente** | Jogador que entra na raid de outro. Recebe a posição dos bots pela rede. |
| **Headless** | Processo do jogo sem tela que hospeda a raid no lugar de um jogador. |
| **Ragdoll** | O corpo mole que cai e reage a impacto depois da morte. **Ragdoll ativo** é a versão do VisceralCombat (`PuppetMaster`), em que o corpo ainda tenta se equilibrar. |
| **Corpo rígido** (`Rigidbody`) | Peça que a física do jogo move. Um corpo morto tem um por osso. `isKinematic = true` congela a peça; `false` a deixa livre. |
| **Física do jogo ligada** (passo de física) | O cálculo que move os corpos rígidos. O jogo só o executa quando há algum corpo rígido em movimento à vista. |
| **SPT Runtime Profiler** | Mod de diagnóstico que mede quanto tempo cada rotina gasta em cada frame. Modos: `UpdateOnly` (usado nas capturas; só rotinas chamadas a cada frame), `Focused` (só as rotinas de um filtro), `ModAttribution` (todas as rotinas de mods). |
| **Rotina** (método) | Trecho de código com nome próprio que o jogo ou um mod executa. **Tempo próprio** é o tempo gasto na rotina sem contar as que ela chama. |
| **DLL / decompilar** | A DLL é o arquivo do mod instalado. Decompilar é recuperar o código legível a partir dela. |
| **F8, F11, F12** | F8 inicia uma captura de 30 s; F11 exporta; F12 abre a configuração dos mods no jogo. |

### Grau de certeza

| Marca | Significado |
|---|---|
| **Medido** | Há número nas capturas. |
| **Lido** | Está escrito no código do mod ou do jogo. |
| **Inferência** | Conclusão tirada das medidas e do código, sem medida direta. |
| **Estimado** | Conta sobre poucos pontos de medida. |
| **Calculado** | Conta sobre os dados medidos, por exemplo trocando cada frame de cadeia pelo frame mediano. |

---|---|
| **Captura A** | `2026-10-03_214722`, iniciada às 21:44:40. 17 bots ativos. Impacto de bala em 45 das 120 janelas de 250 ms (tiroteio contínuo). |
| **Captura B** | `2026-10-03_215021`, iniciada às 21:47:46, na mesma raid. 12 bots ativos. Impacto de bala em 5 das 120 janelas (dois tiroteios curtos). |
| **Frame lento** | Frame de 33,3 ms ou mais (30 FPS ou menos). |
| **Frame normal** | Frame abaixo de 33,3 ms. |
| **Frame de cadeia** | Frame pelo menos 12 ms mais longo que o frame mediano da captura e que cai 0,2 s depois de outro igual. |
| **Cadeia** | Sequência de frames de cadeia. |
| **Sondagem** | A rotina `SleepCorpseWhenAtRest` do mod VisceralCombat, que espera um corpo parar para desligar a física dele. **Conferência** é cada passo de 0,2 s dela. |
| **Bot ativo** | Bot vivo para o qual o jogo calcula decisões em todo frame. Contei pelo número de chamadas por frame de `BotStandBy.Update`, a rotina do jogo que confere se cada bot vivo entra em espera por distância. |
| **Headless** | Processo do jogo sem tela que hospeda a raid no lugar de um jogador. |
| **Medido / Lido / Inferência / Estimado** | Medido: há número nas capturas. Lido: está no código. Inferência: conclusão sem medida direta. Estimado: conta sobre poucos pontos. |

---

# Parte 1 — Gerencial

## O que o jogador vê

Em combate, depois de certos tiros, **um frame a cada 0,2 s dura 22 a 61 ms a mais**, durante ~7,7 s. Nos piores segundos da captura A o jogo entrega 35 frames. Fora desses trechos o jogo fica em 58 FPS (captura A) e 74 FPS (captura B).

O tiro não precisa ser do jogador nem estar perto: quem hospeda a raid calcula as balas de todos os bots do mapa, e o cliente recebe e recalcula as balas dos outros (lido no código do Fika; não medido em cliente).

## Decisão sua

> **Depois do teste da ação 1**, escolher o que fazer até a correção sair:
>
> - **Opção A — todos desligam.** Cada jogador desmarca `Visceral Combat Enabled` no F12 do próprio jogo, e o headless recebe `Visceral Combat Enabled = false` no arquivo `com.servph.VisceralCombat.cfg` dele (o headless não tem F12; exige reiniciá-lo). Perde o desmembramento, o sangue e o ragdoll do mod. A queda de arma e de capacete na morte continua.
> - **Opção B — cada jogador decide.** As cadeias são de cada processo: quem desliga deixa de ter as próprias. Quem tira ragdoll e desmembramento dos bots para todos é quem hospeda. Com uns ligados e outros desligados, quem desligou ainda aplica o ragdoll e o desmembramento que recebe pela rede; esse estado misto não foi testado.
> - **Opção C — manter ligado** e esperar a correção.
>
> A opção só vale se o teste confirmar que o interruptor do F12 impede a cadeia. Cadeias em curso terminam sozinhas em até 10 s depois de desligar.

**Se nada for feito:** todo tiroteio continua produzindo cadeias. Os frames lentos de cadeia ocuparam 23,2% do tempo da captura A e 12,5% da captura B. O tempo a mais que eles custaram, comparado ao frame mediano, foi 17,1% e 9,5%.

## As parcelas do custo

| # | Parcela | Tamanho | O que se sabe |
|---|---|---|---|
| P1 | **Cadeias.** Começam ~2,5 s depois que uma bala atinge certos objetos de cenário. Para granada o código faz o mesmo (lido, não medido). | 23,2% (A) e 12,5% (B) do tempo dentro de frames lentos de cadeia; o tempo a mais sobre o frame mediano é 17,1% e 9,5%. 1 em cada 100 frames dura 77,8 ms ou mais (A) e 55,1 ms ou mais (B). | Ritmo, duração e gatilho **medidos**. A rotina foi **lida** no VisceralCombat 3.13.1 instalado: `SleepCorpseWhenAtRest` é iniciada também para objetos de cenário e os confere a cada 0,2 s até 10 s. O tempo de cada conferência é **inferência**. |
| P2 | **Custo que cresce com bots ativos**, pago por quem hospeda a raid (lido; não há captura de cliente). | Frame normal mediano de 14,8 ms com 17 bots ativos (A) e 12,3 ms com 12 (B). | **Estimado** em 0,3 a 0,5 ms por bot ativo, com dois pontos (0,51 com todos os frames normais; 0,32 só com os de física desligada). Desses, 0,17 ms estão em métodos medidos; o resto está na parte que o profiler não mede. |
| P3 | **Custo fixo da rotina de postura.** `StanceManager.Update`, rotina do TRL-StancesAndMobility que lê as teclas de postura e troca a postura do jogador. | 0,50 ms em todo frame. Em agosto custava 0,002 ms. | Valores **medidos**. A linha de código responsável é **inferência**. |
| P4 | **Física do jogo ligada.** Enquanto há corpo ou objeto com física ligada à vista. | Ligada em 35 das 120 janelas da captura A, em dois trechos de combate: frame normal de 18,4 ms contra 13,9 ms. O passo de física em si mede ~2 ms; o resto da diferença é do combate nesses trechos. Desligada na captura B inteira. | Valores **medidos**. Quanto da diferença é da física é **inferência**. |

O profiler mediu 25% a 28% do tempo de cada frame. Os outros 72% a 75% não aparecem nas capturas. Por isso a causa de P1 foi lida no código e ainda não foi medida.

## Por que "perto de AI"

- Perto de AI há tiro. Parte dos tiros que atingem cenário inicia uma cadeia: 4 inícios em 45 janelas com impacto na captura A. Não sei quais objetos foram atingidos.
- Quem hospeda calcula as balas de todos os bots, sem filtro de distância (lido). Um tiroteio entre bots longe do jogador também inicia cadeias em quem hospeda.
- Dentro dos trechos com cadeia o FPS médio é 50,0 (A) e 65,8 (B). A pior janela de 1 s tem 35 frames (A) e 47 (B). O "30–40 FPS" do relato corresponde a esses piores segundos.
- Atribuir a P2, P3 e P4 a diferença entre os ~120 FPS do relato e os 58–74 FPS medidos fora das cadeias é **inferência**. A sessão 2 do protocolo mede.

## Quanto se ganha

| Situação | Captura A | Captura B | Base |
|---|---|---|---|
| Hoje | 52,4 FPS médio; pior 1% em 77,8 ms (13 FPS) | 69,9 FPS médio; pior 1% em 55,1 ms (18 FPS) | medido |
| Sem as cadeias (P1) | 63,2 FPS médio; pior 1% em 29,4 ms (34 FPS) | 77,2 FPS médio; pior 1% em 20,8 ms (48 FPS) | calculado: troquei a duração de cada frame lento de cadeia pela do frame mediano. A sessão 5 mede em jogo |
| Rotina de postura corrigida (P3) | 0,5 ms a menos em 14,8 ms: cerca de 2 FPS em 68 | o mesmo | calculado |
| Menos custo por bot (P2) | sem número até a sessão 2 | | — |

## O que fazer, em ordem

Horas são estimativa minha. Autoria dos mods conferida por `git log`: os commits do VisceralCombat e do TRL-StancesAndMobility são de Umbigo Preto.

| Ordem | Ação | Quem | Esforço |
|---|---|---|---|
| 1 | **Teste em uma raid** (seção 9, sessão 1): um tiro em três objetos de cenário, com o VisceralCombat ligado e desligado no F12. 7 capturas de 30 s. | Guilherme, em jogo | ~0,5 h |
| 2 | **Tomar a decisão do bloco acima.** | Guilherme | — |
| 3 | **Localizar o fonte do VisceralCombat 3.13.1** e trazer ao repositório. A DLL instalada é a 3.13.1; o repositório tem a 3.12.9. | Umbigo Preto | ~0,5 h |
| 4 | **Corrigir o VisceralCombat** ([item 010](../../mods/VisceralCombat/backlog/010-tiro-cenario-inicia-sondagem/010-tiro-cenario-inicia-sondagem-00-evidencia.md)): a rotina que liga a física do alvo retorna quando o alvo não é um corpo; a pélvis é procurada uma vez só. | Umbigo Preto | ~3 h com teste |
| 5 | **Corrigir o TRL-StancesAndMobility** ([item 024](../../mods/stancesAndCameraPositionSPT4.0.11/backlog/024-custo-fixo-stancemanager-update/024-custo-fixo-stancemanager-update-00-evidencia.md)). | Umbigo Preto | ~2 h com teste |
| 6 | **Medir o custo fixo** (seção 9, sessões 2 e 4): raid sem bots, capturas com e sem bot à vista, e uma captura jogando como cliente numa raid hospedada pelo headless. | Guilherme, em jogo | ~1,5 h |
| 7 | **Ajustes de AI e de hospedagem**, depois de medidos: hospedar no headless, `Customs Max Bots` de 15 para 12, intervalos do SAIN para bots distantes, despawn por distância. Hospedar no headless não remove as cadeias: o headless e cada cliente rodam a mesma rotina. O headless tem um caso de falta de memória em aberto. | Guilherme | ~1 h por ajuste, com captura |

## Meta proposta (assunção minha, a confirmar)

- **Etapa 1 (P1):** nenhuma cadeia em combate, e pior 1% dos frames em até 33,3 ms (30 FPS). Sem as cadeias, a captura A ficaria em 29,4 ms.
- **Etapa 2 (P2, P3, P4):** definir a meta do frame normal depois da sessão 2. O frame mediano de hoje (15,1 e 12,4 ms) já está abaixo de 16,7 ms (60 FPS).

---

# Parte 2 — Técnica

## 1. Dados e método

| Captura | Frames | FPS médio | Mediana | p95 | p99 | Bots ativos | Objetos `Player` |
|---|---|---|---|---|---|---|---|
| A (`214722`) | 1.572 | 52,4 | 15,1 ms | 45,6 ms | 77,8 ms | 17 | 21 |
| B (`215021`) | 2.095 | 69,9 | 12,4 ms | 19,8 ms | 55,1 ms | 12 | 21 |

- **Modo `UpdateOnly`**: o profiler instrumenta só métodos chamados `Update`, `LateUpdate`, `FixedUpdate` e `GameUpdate`. O tempo de um método medido inclui o que ele chama e que não é instrumentado.
- **Os 21 objetos `Player` incluem corpos.** A morte acrescenta um componente `Corpse` ao mesmo objeto (`Player.cs:30707`, lido). Entre as duas capturas os bots ativos passam de 17 para 12 e os objetos `Player` ficam em 21 (medido).
- **Papel**: host. A captura contém `FikaHostWorld.FixedUpdate` e `BotStateManager.Update`, que só existem em quem hospeda.
- **Limite do jogo**: 144 FPS, VSync desligado, NVIDIA Reflex ligado, 3440×1440, TAA High, sem DLSS/FSR (`Graphics.ini`).
- **Perda de detalhe**: a captura A reteve 100 frames com detalhe completo e descartou 39.691 registros (`droppedEntries`). As estatísticas por frame (`frames.csv`) estão completas.
- **Agosto**: as 10 pastas de 22 e 23/08 são 4 capturas distintas (conferido por MD5 do `frames.csv`). Não há registro do que o jogador fazia nelas.
- **Scripts**: [anexos-profiling-2026-10-03/](./anexos-profiling-2026-10-03/). Os números deste relatório saem deles. Os marcados "agente 2" e "agente 3" saem de scripts de um agente, não incluídos no anexo.
- **Revisões independentes**: cinco agentes, descritos em [tabelas-de-apoio.md](./anexos-profiling-2026-10-03/tabelas-de-apoio.md).

## 2. Decomposição do frame

Tempo medido e não medido, por faixa de duração do frame (`whatif_calc.py`):

| Faixa | A: frames | % do tempo | Medido | Não medido | B: frames | % do tempo | Medido | Não medido |
|---|---|---|---|---|---|---|---|---|
| até 16,7 ms | 1.014 | 46,5% | 4,4 ms | 9,3 ms | 1.853 | 75,9% | 3,4 ms | 8,9 ms |
| 16,7–33,3 ms | 432 | 29,2% | 6,9 ms | 13,4 ms | 166 | 10,2% | 4,6 ms | 13,9 ms |
| 33,3–50 ms | 56 | 7,4% | 5,2 ms | 34,3 ms | 28 | 4,5% | 4,2 ms | 43,5 ms |
| 50–100 ms | 67 | 15,4% | 6,4 ms | 62,4 ms | 47 | 8,8% | 6,8 ms | 49,7 ms |
| 100 ms ou mais | 3 | 1,6% | 32,0 ms | 124,9 ms | 1 | 0,6% | 5,8 ms | 177,4 ms |

- Nas faixas de 33,3 a 100 ms o tempo medido é o de um frame normal. O excesso está fora dos métodos instrumentados. Na faixa de 100 ms ou mais da captura A, um frame tem 74 ms em `InputManager.Update` e não pertence a nenhuma cadeia.
- Os frames lentos somam 24,3% (A) e 13,9% (B) do tempo. Desses, 23,2% e 12,5% são frames lentos de cadeia.

## 3. Parcela P1 — cadeias

### 3.1 O que foi medido

| ID | Medida | Valor | Script |
|---|---|---|---|
| R1 | Intervalo entre frames lentos | Mediana 0,2041 s (A) e 0,2062 s (B). Na B, 68 de 75 intervalos ficam entre 0,195 e 0,225 s. | `rhythm_calc.py` |
| R2 | O próximo frame lento é o primeiro frame que começa 0,2 s depois do anterior | Acerto do frame exato em 66 de 67 pares (B) | `rhythm_calc.py` |
| R3 | Tamanho das cadeias | As três cadeias com início e fim dentro da captura têm 38 conferências em 7,66 a 7,79 s. Na B, um frame mais longo vem 0,2 s antes da primeira conferência (39 frames no total). A primeira cadeia da A tem 37 frames visíveis; o início dela fica perto do começo da captura. Os 37 também são compatíveis com 1 frame de retomada mais 36 conferências, que é a previsão para granada; não sei qual das duas leituras vale. | `chains_calc.py` |
| R4 | O custo é constante dentro da cadeia e diferente entre cadeias | Excesso mediano por cadeia: 61,0 · 22,1 · 41,0 · 21,5 ms (A) e 39,9 · 39,7 ms (B) | `chains_calc.py` |
| R5 | Cadeias simultâneas | Na A, de 16,33 s a 20,62 s há duas cadeias fora de fase | `chains_calc.py` |
| R6 | O último frame da cadeia custa mais | 1,65 · 1,63 · 1,66 vez a mediana da cadeia nas três que terminam sozinhas; 3,28 na que termina com outra em andamento. O código prevê 2,0 vezes (duas chamadas). | `chains_calc.py` |
| R7 | A cadeia começa ~2,5 s depois de um impacto de bala | B: frame isolado mais longo em 9,510 s e em 20,878 s, dentro das únicas janelas com impacto; retomada 2,49 s depois (12,002 s); primeira conferência 2,70 s depois (12,206 s e 23,581 s). A: os 4 inícios caem 2,7 s depois de janelas com impacto, mas na A há impacto em 45 das 120 janelas, então essa coincidência é fraca. A evidência forte é a da B (2 casos em 2). A janela de impacto tem 250 ms de largura. | `impacts_calc.py`, `chains_calc.py`, `check_chain.py` |
| R8 | O passo de física do jogo não cresce nos frames lentos | `SyncTransformsClass.Update`: mediana 0,000 ms nos frames lentos; 0 de 76 acima de 0,001 ms na B | agente 2 |
| R9 | O ritmo não existe em agosto | Nenhuma cadeia de 8 ou mais frames nas 4 capturas distintas. Em 2 delas há uma sequência de 3 frames, o que acontece por acaso em captura com combate. | `check_chain.py --all` |
| R10 | Depois de um frame de mais de 83 ms, o intervalo seguinte estica pelo excedente | 0,306 s depois do frame de 183 ms; 0,286 s depois do de 160 ms. Com essa regra as cadeias fecham em 38. A espera conta tempo de jogo, que avança no máximo 83 ms por frame (o limite é inferência: nunca há mais de 5 passos de física por frame). | `chains_calc.py` |

### 3.2 O que o código faz (lido na DLL instalada, decompilada)

A DLL instalada é **VisceralCombat 3.13.1**, de 2026-09-28. O fonte no repositório ([mods/VisceralCombat/modded/](../../mods/VisceralCombat/modded/)) é **3.12.9** e não contém a função `IsPelvisCloseToGround`. Tudo abaixo foi lido na decompilação da DLL instalada.

| ID | O que o código faz | Onde (DLL 3.13.1 decompilada) |
|---|---|---|
| V1 | `BodiesImpulsePatch.ProcessImpulse`, que aplica o empurrão da bala em corpos, roda para toda bala que termina num colisor. Ele só retorna cedo para item largado, para jogador vivo e quando `Visceral Combat Enabled` está desligado. Para parede, chão e objeto ele chama `WakeCorpse`. | `BodiesImpulsePatch.cs:46-71` |
| V2 | `GrenadeDeadBodiesPatch.Postfix` chama `WakeCorpse` para cada raiz de objeto dentro do raio de uma granada, com espera inicial de 3,0 s. | `GrenadeDeadBodiesPatch.cs:23-43` |
| V3 | `RagdollHelperClass.WakeCorpse`, que liga a física de um corpo, não confere se o colisor pertence a um corpo. Sem `Player` acima do colisor, ele pega a raiz da hierarquia do objeto atingido e lê todos os `Rigidbody` abaixo dela. Se não há nenhum, retorna. Se há, grava `isKinematic = false` nos que eram cinemáticos e inicia a sondagem, uma por raiz. | `RagdollHelperClass.cs:835-886` |
| V4 | A sondagem (`SleepCorpseWhenAtRest`) aguarda 2,5 s, procura um componente na raiz e depois confere a cada 0,2 s, até 10 s. Em cada conferência, se `IsCorpseAtRest` diz que todos os `Rigidbody` estão parados, chama `IsPelvisCloseToGround`. Três respostas "perto do chão" seguidas encerram o laço. | `RagdollHelperClass.cs:759-833` |
| V5 | `IsPelvisCloseToGround`, que confere se a pélvis do corpo está perto do chão, quando não há `Player`, percorre **todos** os objetos abaixo da raiz lendo o nome de cada um à procura de "pelvis". Numa raiz de cenário não há pélvis, então percorre tudo, toda vez. | `RagdollHelperClass.cs:690-757`, `Utils.cs:13-33` |
| V6 | Depois do laço, `IsPelvisCloseToGround` é chamada mais uma vez. Se o resultado é "longe do chão", o código grava `isKinematic = false` em todos os `Rigidbody` da raiz. | `RagdollHelperClass.cs:816-831` |

A conta do laço de V4 em precisão simples dá **38 conferências** com espera de 2,5 s (bala) e **36** com 3,0 s (granada).

#### Diagrama de sequência — tiro em cenário inicia a sondagem

Quem participa:

- **Bala**: o cálculo de balística do jogo, quando uma bala termina num colisor.
- **ProcessImpulse**: `BodiesImpulsePatch.ProcessImpulse`, do VisceralCombat, que aplica o empurrão da bala em corpos.
- **WakeCorpse**: `RagdollHelperClass.WakeCorpse`, que liga a física do alvo.
- **Sondagem**: a corrotina `RagdollHelperClass.SleepCorpseWhenAtRest`, que espera o alvo parar para desligar a física dele.
- **Pélvis**: `RagdollHelperClass.IsPelvisCloseToGround`, que confere se a pélvis do alvo está perto do chão.
- **Raiz**: o objeto no topo da hierarquia do que a bala atingiu. Para um corpo, é o personagem. Para parede, chão ou objeto, é uma raiz de cenário.

```mermaid
sequenceDiagram
    autonumber
    participant B as Bala
    participant P as ProcessImpulse
    participant W as WakeCorpse
    participant S as Sondagem
    participant G as Pélvis
    participant C as Raiz

    B->>P: colisor atingido
    alt jogador vivo, item largado ou mod desligado no F12
        P-->>B: retorna sem fazer nada
    else parede, chão, objeto ou corpo
        P->>W: liga a física do alvo, espera inicial de 2,5 s
        W->>C: lê todos os Rigidbody abaixo da raiz
        alt raiz sem Rigidbody
            W-->>P: retorna, sem corrotina
        else raiz com Rigidbody
            W->>C: grava isKinematic = false nos cinemáticos
            W->>S: inicia a corrotina, uma por raiz
        end
    end
    rect rgba(154, 160, 166, 0.10)
        Note over S: aguarda 2,5 s (3,0 s quando o gatilho é granada)
    end
    rect rgba(242, 139, 130, 0.12)
        loop a cada 0,2 s até 10 s, 38 vezes (36 com granada)
            S->>G: a pélvis está perto do chão?
            alt o alvo é corpo de personagem
                G-->>S: lê a pélvis do personagem, sem percorrer nada
            else o alvo é cenário
                G->>C: lê o nome de cada objeto abaixo da raiz, procurando pelvis
                C-->>G: nenhum encontrado
                G-->>S: longe do chão, depois de 22 a 61 ms
            end
        end
    end
    rect rgba(253, 214, 99, 0.12)
        S->>G: confere mais uma vez, por isso o último frame custa cerca de 1,65 vez
        S->>C: se longe do chão, grava isKinematic = false em todos os Rigidbody
    end
```

> O tempo de 22 a 61 ms por conferência não foi medido dentro da função. Foram medidos o intervalo de 0,2 s, as 38 conferências, o início ~2,5 s depois do impacto e o último frame maior.

### 3.3 O que casa e o que falta

| Previsão do código | Medida | Status |
|---|---|---|
| 38 conferências por bala | Três cadeias completas de 38 | casa |
| Retomada 2,5 s depois do tiro; primeira conferência 0,2 s depois | 2,49 s e 2,70 s | casa |
| Última conferência chama a função cara duas vezes (previsão: 2,0 vezes o custo) | Último frame ~1,65 vez o custo | casa em parte: cerca de um terço do custo por conferência estaria fora de `IsPelvisCloseToGround` (inferência; `IsCorpseAtRest` lê cada `Rigidbody` da raiz) |
| Uma sondagem por raiz, com custo próprio | Cadeias simultâneas com custos diferentes | casa |
| A cadeia só começa se a raiz atingida tem algum `Rigidbody` | Na captura A há impacto em 45 de 120 janelas e 4 inícios de cadeia | coerente; não sei quais objetos foram atingidos |
| Só existe com a versão nova do mod | Ausente em agosto (VisceralCombat 3.8.2 na época) | casa |
| Cada conferência custa 22 a 61 ms | **Não medido.** `UpdateOnly` não instrumenta a função. | inferência |
| A conferência vai até 10 s porque o resultado é sempre "longe do chão" | **Não medido.** | inferência |
| 36 conferências por granada | Nenhuma cadeia de 36 identificada | não medido |

**Conclusão:** a atribuição das cadeias à sondagem é sustentada por cinco medidas independentes e pela leitura do código. O que falta é medir o tempo de `IsPelvisCloseToGround`, o que a sessão 3 da seção 9 faz.

### 3.4 Efeitos além do FPS (lidos, não observados em jogo)

- **Cenário com física ligada.** V3 e V6 gravam `isKinematic = false` em `Rigidbody` de objetos de cenário atingidos por bala.
- **Memória.** Ler o nome de cada objeto cria um texto novo por objeto, e a coleta de memória fica desligada durante a raid. É inferência que isso contribui para o crescimento de memória registrado em agosto.
- **Colisão desligada em cenário.** `WakeCorpse` trata como parte desmembrada todo `Rigidbody` que tem acima dele um objeto com escala (0,1; 0,1; 0,1), e grava `isKinematic = true` e `detectCollisions = false` nele (`RagdollHelperClass.cs:498-516`, `:867-872`). Num objeto de cenário com essa escala, o tiro desligaria a colisão dele.
- **Coop.** O patch roda em todo processo em que o cálculo de balística é chamado, sem conferir se é host, cliente ou headless. Ver seção 5.

## 4. Parcelas P2, P3 e P4 — custo fora das cadeias

### 4.1 Métodos medidos, com o que fazem (lido no código)

Tempo próprio por frame, thread principal.

| ID | Método | O que faz | A · B (ms por frame) |
|---|---|---|---|
| M1 | `GameWorldUnityTickListener.Update` (EFT) | Avança o mundo da raid uma vez por frame: movimento, saúde, mãos e animador de cada personagem vivo, e a balística. No host, o SAIN acrescenta aqui a atualização dos bots dele. | 1,12 · 0,65 |
| M2 | `BotStateManager.Update` (Fika, só no host) | Executa as decisões de todos os bots (`BotsController.method_0`) e, 20 vezes por segundo, envia o estado deles aos clientes. | 0,30 · 0,24 |
| M3 | `StanceManager.Update` (TRL-StancesAndMobility 2.25.3) | Lê o estado do jogador local e as teclas de postura; troca a postura. Não percorre bots. | 0,50 · 0,49 |
| M4 | `EnemyPartsClass.Update` (SAIN) | Para cada par bot × inimigo conhecido, responde se há linha de visão para alguma parte do corpo. | 0,14 · 0,07 |
| M5 | `EnemyPartDataClass.Update` (SAIN) | Para cada parte do corpo de cada par, marca "visível" se o último raio bem-sucedido tem até 0,25 s. | 0,20 · 0,10 |
| M6 | `RaycastResult.Update` (SAIN) | Grava o resultado de cada raio de visão. | 0,04 · 0,02 |
| M7 | `SyncTransformsClass.Update` (EFT) | Executa um passo da simulação de física quando há corpo ou objeto registrado e visível. | 0,50 · 0,0004 |
| M8 | `PlayerDataExtensions.Update` (SAIN, 4 variantes) | Atualiza os dados que o SAIN guarda de cada personagem vivo. | 0,10 · 0,06 |
| — | Total medido na thread principal | | 5,30 · 3,56 |

### 4.2 O que os dados permitem dizer

| ID | Afirmação | Status |
|---|---|---|
| B1 | M1 e M2, com tudo o que chamam (1,63 e 0,44 ms na A; 0,92 e 0,33 na B), mais M6, somam 2,11 ms por frame com 17 bots ativos e 1,26 ms com 12. A diferença, 0,85 ms para 5 bots, dá 0,17 ms por bot em métodos medidos. | medido (`verify_calc.py`) |
| B2 | Pares bot × inimigo do SAIN: 187 com 17 bots e 94 com 12. Isso é 0,65 × N². O custo de M4 e M5 cresce com o quadrado do número de bots. | medido, dois pontos |
| B3 | O frame normal mediano é 14,80 ms com 17 bots e 12,27 ms com 12: 0,51 ms por bot ativo. As duas capturas diferem também em combate e em física. Só com os frames de física desligada a diferença é (13,9 − 12,3) ÷ 5 = 0,32 ms por bot. A reta dos dois pontos, levada a zero bots, dá 6,2 ms (161 FPS), acima do limite de 144 do jogo: ela não serve para extrapolar. | estimado; correlação |
| B4 | Com o passo de física ligado (35 de 120 janelas na A, em dois trechos contínuos: 0,0–3,7 s e 7,4–12,5 s), o frame normal mediano é 18,4 ms contra 13,9 ms. O método do passo de física mede ~2 ms por frame nesses trechos; os dois trechos são de combate. O passo fica desligado depois do fim das cadeias. | medido; a parte da diferença que é da física é inferência |
| B5 | `StanceManager.Update` custava 0,002 ms por frame na versão 2.17.1 (agosto) e custa 0,49–0,50 ms na 2.25.3. | medido |
| B6 | A origem de B5 é a linha que procura um componente pelo nome a cada frame, `GetComponent("PlayerLadderController")`, que entrou no commit `38c9bad6` de 2026-09-07 ([StanceManager.cs:162](../../mods/stancesAndCameraPositionSPT4.0.11/modded-testchannel/StanceManager.cs#L162)). | inferência |
| B7 | O ORBIT inteiro custa 0,07 ms por frame. | medido |
| B8 | A proximidade dos bots não explica o tempo de frame dentro de cada captura (R² de 0,00 a 0,07, por indicador indireto). O que pesa é quantos bots estão ativos no mapa. | medido por agente 3, indicador indireto |

### 4.3 O que não foi medido

| ID | Trabalho | Como medir |
|---|---|---|
| U1 | Animação e pose de cada personagem (`Player.LateUpdate`, 21 vezes por frame) | Profiler em `Focused` com `TypeContains = Player` |
| U2 | Subsistemas de cada bot (sensores, mira, movimento) | `Focused` com `MethodContains = ManualUpdate` |
| U3 | Decisão do SAIN por bot e montagem dos lotes de raios | `ModAttribution` |
| U4 | Renderização, sombras, animadores e física nativos | Nenhum modo deste profiler. CapFrameX separa processador de placa de vídeo; teste gráfico A/B |
| U5 | Custos em um cliente (personagem observado, interpolação) | Captura como cliente numa raid hospedada pelo headless |
| U6 | Frame com zero bots | `No AI = true` em `com.fika.core.cfg` |

`Focused` mede só as rotinas que casam com o filtro indicado. `ModAttribution` mede as rotinas de todos os mods e tem custo próprio alto.

## 5. Host × cliente

As duas capturas são de host. Lido no código do Fika e do SAIN:

| ID | Custo | Host | Cliente |
|---|---|---|---|
| H1 | Decisões dos bots, SAIN e envio de estado (M2, M4, M5, M6) | paga | não paga |
| H2 | Interpolação e atualização leve de cada bot observado | não (só para humanos) | paga |
| H3 | Animação e renderização dos personagens | paga | paga |
| H4 | `StanceManager.Update` (M3) | paga (medido) | paga (lido) |
| H5 | Cadeias do VisceralCombat (P1) | paga (medido), para as balas de todos os bots do mapa | paga (lido, não medido): o cliente recalcula as balas dos personagens observados |

Quando o headless hospeda a raid, o jogador não paga H1. **Não há nenhuma captura de cliente**; o custo por bot num cliente é desconhecido.

**Como o cliente chega a H5 (lido):** `ObservedFirearmController`, a rotina do Fika que reproduz no cliente o tiro de um personagem observado, chama `InitiateShot` ao receber o pacote de tiro (`ObservedFirearmController.cs:551` e `:611`). O `InitiateShot` do jogo chama `BallisticsCalculator.Shoot` (`Player.cs:14366`), que é o alvo do patch do VisceralCombat (`BodiesImpulsePatch.cs:22`). Nem o patch nem `WakeCorpse` conferem se o processo é host, cliente ou headless. O headless roda as mesmas cadeias; o efeito esperado nos jogadores é bots que avançam aos saltos (inferência).

## 6. Hipóteses descartadas ou rebaixadas

| ID | Hipótese | Resultado | Evidência |
|---|---|---|---|
| D1 | A rotina de contato `PlayerContactPushPatch.PeriodicCheckLoop` do VisceralCombat, que empurra corpos quando o jogador anda, causa os frames lentos (hipótese da análise prévia) | Rebaixada | Ela é uma rotina única: não produz cadeias de 38, nem cadeias simultâneas, nem último frame maior. Com a configuração instalada (`Player Body Collision = false`, `Item Physics = false`) ela faz só uma consulta de 0,6 m. Fora das cadeias não há ritmo de 0,2 s. |
| D2 | "Andar × parado" liga e desliga as cadeias | Descartada | As cadeias têm tamanho fixo e começam depois de um impacto. A minha pergunta sobre movimento induzia a resposta. |
| D3 | Coleta de memória | Descartada | Toda troca de modo passa por `MemoryControllerClass.cs:99`, que grava no log; a última linha gravada é "Disabled", às 21:40:39, antes da raid. |
| D4 | Exceção gravada em log a cada 0,2 s | Descartada | `errors.log` do jogo: 1 linha por janela. `Player.log`, que contém as linhas do BepInEx: nenhuma exceção periódica. |
| D5 | Física nativa (PhysX) | Refutada | R8. O frame de cadeia custa o mesmo com o passo de física ligado e desligado. |
| D6 | TRL-DynamicSpawn | Descartada para P1 | A DLL instalada não tem espera de 0,2 s; o trecho do repositório não existe nela. |
| D7 | SAIN, Fika, ORBIT, EFT | Descartadas para P1 | Em 121 das 124 DLLs instaladas, decompiladas, só existem dois `WaitForSeconds(0.2f)`, os dois no VisceralCombat. |

## 7. Correções à análise prévia

A tabela com os 18 itens da revisão do plano e o que foi feito com cada um está em [tabelas-de-apoio.md](./anexos-profiling-2026-10-03/tabelas-de-apoio.md), seção E.

## 8. Matriz de ações

Ordenada por ganho ÷ esforço. "Ganho" separa a cadeia (P1) do frame normal (P2, P3 e P4).

| ID | Ação | Tipo | Ganho | Base do ganho | Esforço | Risco de jogo | Risco de coop | Confiança | Depende de |
|---|---|---|---|---|---|---|---|---|---|
| A1 | Desmarcar `Visceral Combat Enabled` no F12 | Configuração | Sem cadeias: pior 1% de 78 → 29 ms (A) e de 55 → 21 ms (B) | Calculado; causa lida | Minutos | Perde desmembramento, sangue e ragdoll do mod. Queda de arma e de capacete continua. Cadeias em curso terminam sozinhas em até 10 s | As cadeias são por processo: cada jogador desliga a sua, e o headless desliga no arquivo de configuração dele, com reinício. Quem tira ragdoll e desmembramento dos bots para todos é quem hospeda. Quem desligou ainda aplica o que recebe pela rede; estado misto não testado | Alta após a sessão 1 | Decisão de produto |
| A2 | `WakeCorpse` retorna quando o colisor não pertence a um corpo | Correção pequena | O mesmo de A1, sem perder o mod. Também deixa de ligar a física de objetos de cenário | Lido; estimado | ~3 h | A guarda precisa aceitar o colisor do ragdoll ativo do corpo (`PuppetMaster`), que fica num ramo irmão do `Player` e não tem `Player` nem `Corpse` acima; sem isso o corpo em ragdoll ativo deixa de reagir a tiro. Corpos colocados no mapa: conferir um em jogo | A correção só vale no processo que recebe a DLL nova: todos os jogadores e o headless | Alta após a sessão 1 | Fonte da 3.13.1 |
| A3 | Procurar a pélvis uma vez, antes do laço, na sondagem | Correção pequena | Tira a parte do custo por conferência que é a busca da pélvis (estimo dois terços); o resto pode estar em `IsCorpseAtRest` | Lido; estimado | Junto com A2 | Só depois de A2: sem A2, "sem pélvis = perto do chão" faria o código gravar `isKinematic = true` nos `Rigidbody` do cenário atingido. Conferir objeto destruído a cada uso da pélvis guardada | Igual a A2 | Média até a sessão 3 | A2; fonte da 3.13.1 |
| A4 | `StanceManager.Update`: não procurar componente pelo nome a cada frame | Correção pequena | 0,5 ms por frame normal (~2 FPS em 68), em toda máquina | Regressão medida; linha é inferência | ~2 h | O componente de escada entra quando o jogador sobe e é destruído quando sai: não dá para guardar o resultado da busca. Caminho seguro: guardar o tipo e buscar por tipo, ou usar o evento do mod de escadas | Há uma segunda busca por nome, por humano observado, em `ObservedStanceAnimator.cs:53`; corrigir as duas | Média | A/B da correção |
| A5 | Fim da sondagem: não deixar corpo com física ligada sem prazo | Correção pequena | Não observado nestas capturas: o passo de física fica desligado depois do fim das cadeias | Lido; sem medida | Junto com A2 | Ao desregistrar o corpo é preciso gravar `isKinematic = true` junto; senão ele volta a se mover quando outro corpo ligar a simulação. Corpo apoiado em móvel pára onde está | Igual a A2 | Baixa | Sessão 3 |
| A6 | Hospedar raids no headless (`Auto Use Headless`) | Mudança estrutural | Tira H1 do processo do jogador: até ~2 ms medidos mais a parte não medida | Lido; estimado | ~1 h, mais a operação do headless | Não remove P1: o headless e cada cliente rodam as cadeias; exige A1 ou A2 também no headless | Passam a valer as configurações do headless (teto de bots, preset do SAIN, VisceralCombat, limpeza de corpos). Depende da saúde do headless (há um caso de falta de memória em aberto) | Média | Sessão 4 |
| A7 | `Customs Max Bots` de 15 para 12 | Ajuste de AI | ~0,5 ms por bot ativo no host | Estimado, dois pontos | Minutos | Mapa mais vazio | O teto vale no processo que hospeda, aplicado no início da raid | Baixa | Sessão 2. Havia 17 ativos com teto 15 (não explicado) |
| A8 | Intervalos de atualização do SAIN para bots distantes (`LODMidIntervalSeconds`, `LODFarIntervalSeconds`) | Ajuste de AI | Reduz a parte do SAIN em M1 para bots a mais de 50 m | Estimado | Minutos | Bot distante reage mais devagar. Sem efeito em bot em combate, com tiro recebido ou a menos de 50 m de um humano | Só host | Baixa | Sessão 2. Os campos existem na 4.8.0 e os valores estão dentro das faixas (lido) |
| A9 | Despawn por distância do TRL-DynamicSpawn (`Enable Spawn Bubble` + `enableDespawn` no servidor) | Mudança estrutural | Menos bots ativos longe dos jogadores | Estimado | ~1 dia | Bots somem; precisa considerar todos os humanos | Alto | Baixa | Mod em revisão por terceiros: só proposta |
| A10 | Teste gráfico: DLSS Quality, sombras 2, SSR Medium | Diagnóstico | Diz se o frame normal é limitado pela placa de vídeo | — | Minutos | Só visual | Nenhum | — | Sessão 2 |
| A11 | Tempo de vida do corpo de 5 para 3 min (`Corpse Lifetime`) | Ajuste de AI | Pequeno: corpo custa 0,001 ms em `Update`; renderização não medida | Medido (parte) | Minutos | Loot do corpo vira mochila mais cedo | A conversão roda só em quem hospeda e o mod não envia nada pela rede: quem hospeda vê mochila, o cliente vê o corpo. A diferença já existe hoje; fica mais cedo. Sem efeito para jogadores quando o headless hospeda | Baixa | — |

Chaves que hoje não têm efeito (lido): `Enable AoI Culling` e `Enable Network Threading` do Fika (a 2.3.21 instalada não tem esse código) e `Enable Despawn System` do TRL-DynamicSpawn (a 3.7.25 não registra a chave).

## 9. Protocolo de capturas

### 9.1 Antes, com o jogo fechado

| # | Arquivo em `D:\SPT\BepInEx\config\` | Linha | De | Para | Para quê |
|---|---|---|---|---|---|
| 1 | `com.fika.core.cfg`, seção `[Advanced]` | 19 | `No AI = false` | `No AI = true` | Raid sem bots. Tiro de bot em cenário também inicia cadeia e estragaria os testes T2 e T3. |
| 2 | `com.spt.runtimeprofiler.cfg`, seção `[Advanced limits]` | 58 | `MaxDeepFrames = 100` | `MaxDeepFrames = 500` | A captura A atingiu o limite de 100. Também dá para mudar pelo F12 com o jogo aberto; mudar o arquivo com o jogo aberto não tem efeito. |
| 3 | `BepInEx.cfg`, seção `[Logging.Disk]` (não a `[Logging.Console]` da linha 48) | 92 | `Enabled = false` | `Enabled = true` | Faz o BepInEx gravar o log dos mods em arquivo. Você não lê; quem analisa as capturas usa. |

Manter `Mode = UpdateOnly` (linha 114) e `Auto Use Headless = false` (hoje já é): é você quem hospeda a raid, solo.

### 9.2 Como capturar e como ler o resultado

- **F8** inicia a captura. Ela termina sozinha em 30 s. **F11** exporta para uma pasta nova em `D:\SPT\BepInEx\profiling\`. Apertar F11 depois de cada captura, antes do próximo F8.
- Depois de cada F11, rodar na pasta do repositório:

  ```
  python docs/performance/anexos-profiling-2026-10-03/check_chain.py
  ```

  O script lê a captura mais nova e responde `CADEIA: SIM`, `CADEIA CURTA` ou `CADEIA: NAO`. Mostra o início, o número de frames e o custo de cada cadeia, quanto tempo depois da bala ela começou, se o passo de física ficou ligado, e o diagnóstico do profiler. **30 ou mais frames de cadeia confirmam a previsão.**
- Anotar a ficha a cada captura:

  | Pasta exportada | Teste | Alvo | O que foi feito | Resultado do script |
  |---|---|---|---|---|
  | | | | | |

### 9.3 Sessão 1 — confirma a causa de P1 (uma raid, sem fechar o jogo)

Arma em tiro único (pistola ou fuzil). Espingarda atinge vários objetos de uma vez.

| Teste | Como | Previsto se a causa estiver certa |
|---|---|---|
| T1 | Parado, sem tecla de movimento. Três capturas, uma por alvo, de tipos diferentes: uma parede de construção, um veículo, um contêiner (ou porta, ou cerca). Em cada: F8, contar 3 s, **um** tiro, esperar a captura acabar, F11, script. Um tiro por captura. | `CADEIA: SIM` em pelo menos um alvo: ~2,5 s depois do tiro, 38 conferências em ~7,7 s, a última maior. A cadeia de 38 só acontece se o objeto tem algum `Rigidbody` na hierarquia e a raiz dele fica a mais de 0,55 m do chão; por isso alvos de tipos diferentes. Paredes diferentes podem ser o mesmo objeto para o jogo. |
| T2 | Esperar 15 s depois do último tiro. F8; andar 30 s **sem nenhum tiro**; F11; script. | `CADEIA: NAO`. |
| T3 | Esperar 15 s depois do último tiro (uma cadeia em curso não confere o interruptor). F12 → Visceral Combat → seção `General` → desmarcar `Visceral Combat Enabled`. Repetir as três capturas de T1, nos mesmos alvos. Remarcar ao fim da sessão. | `CADEIA: NAO` nas três. |
| T4 (opcional) | F8; arremessar uma granada longe de corpos; F11; script. | Cadeias de 36 conferências começando ~3,2 s depois da explosão, possivelmente somadas a cadeias de 38 a ~2,7 s: a granada dispara até 30 estilhaços, e cada um conta como bala. |

### 9.4 Demais sessões

| Sessão | Preparação (jogo fechado) | Capturas | Responde |
|---|---|---|---|
| 2 — custo fixo | Primeira raid ainda com `No AI = true`. Segunda raid com `No AI = false` e `Visceral Combat Enabled` desmarcado no F12, para as cadeias dos tiros dos bots não entrarem na medida. | Sem bots: parado, sem tiro, 3 capturas. Com bots: parado sem bot à vista, e parado com bot à vista, sem tiro, 3 de cada. O script mostra o frame mediano de cada uma. Opcional: CapFrameX junto. | Frame com zero bots; efeito de ter bot à vista; processador × placa de vídeo |
| 3 — mede a rotina | `com.spt.runtimeprofiler.cfg`: linha 114 `Mode = Focused`; linha 119 `CaptureDescendants = true`; linha 126 `AssemblyContains = VisceralCombat` | Repetir T1 no alvo que deu cadeia | Tempo de `IsPelvisCloseToGround` e de `IsCorpseAtRest` por chamada, e quantos objetos há sob a raiz (eu leio o `methods.csv`). Neste modo o profiler mede também cada passo da busca, o que infla o tempo: o valor vale como proporção, e o `FrameMs` é comparado com o de T1 em `UpdateOnly` no mesmo alvo |
| 4 — cliente | Entrar como cliente numa raid hospedada pelo headless. `Mode = UpdateOnly`. | Parado e **sem atirar**: uma captura enquanto outro jogador atira numa parede, e uma com bots em combate. (O tiro do próprio cliente roda localmente em qualquer papel e não responde à pergunta.) | Se o cliente tem cadeias pelas balas dos outros; custo por bot no cliente. O FPS do cliente não mostra se o headless tem cadeias |
| 5 — validação | Com a ação aplicada (A1; depois A2 a A4) | Repetir T1 e uma captura em combate perto de AI | Ganho medido de cada ação |
| 6 — todos os mods | Linha 114 `Mode = ModAttribution` | Repetir T1 | Só se a sessão 3 não fechar: aponta qual mod custa |

### 9.5 Resultado → conclusão → próximo passo

| Resultado | Conclusão | Próximo passo |
|---|---|---|
| T1 dá cadeia em pelo menos um alvo; T2 não dá; T3 não dá | Confirmado: o tiro em cenário inicia a cadeia e o interruptor do F12 impede | Decisão da Parte 1; A2 e A3 para o autor; a sessão 3 mede quantos ms cada conferência custa |
| T1 dá cadeia em parte dos alvos | Confirmado, e depende do objeto | Anotar quais alvos deram cadeia |
| T1 dá `CADEIA CURTA` de 3 frames | O código prevê 3 conferências quando a raiz do objeto fica perto do chão: mecanismo confirmado para esse alvo | Anotar; tentar outro tipo de alvo |
| T1 não dá cadeia, mas o script mostra o passo de física ligado depois do tiro | A rotina que liga a física do alvo rodou sem iniciar cadeia longa | Anotar; tentar outro tipo de alvo |
| T1 dá cadeia; T3 também dá | Com o interruptor desligado ainda há outra chamada que inicia a sondagem | Sessão 3 |
| T1 não dá cadeia em nenhum alvo | O gatilho não é qualquer tiro em cenário | Repetir em outros objetos (chão, cerca, contêiner); sessão 6 |
| T2 dá cadeia sem tiro e sem bots | Há outro gatilho | Sessão 6 |
| Sessão 3: `IsPelvisCloseToGround` com dezenas de ms por chamada | Custo confirmado | A3 |
| Sessão 3: rotinas do VisceralCombat abaixo de 1 ms e cadeias continuam | O custo é de outro lugar | Sessão 6 |

### 9.6 Depois

Voltar, com o jogo fechado: `No AI = false`; `MaxDeepFrames = 100`; `[Logging.Disk] Enabled = false`; `Mode = UpdateOnly`; `CaptureDescendants = false`; `AssemblyContains` vazio. No F12: `Visceral Combat Enabled` marcado, salvo se a decisão for outra.

## 10. O que não foi verificado

- O tempo de `IsPelvisCloseToGround` por chamada, e quais objetos de cenário foram atingidos.
- Se as cadeias ocorrem com o profiler sem capturar (CapFrameX responde).
- Onde está o fonte do VisceralCombat 3.13.1.
- Se o cliente Fika tem cadeias em jogo. Pela leitura do código, tem (seção 5); falta medir.
- Se o headless de `100.106.152.7` tem o VisceralCombat instalado e ligado.
- Quais objetos de Customs têm `Rigidbody` sob a raiz.
- Se o frame normal é limitado por processador ou por placa de vídeo.
- Por que havia 17 bots ativos em Customs com `Customs Max Bots = 15`.
- A configuração que o servidor `100.106.152.7` entrega ao TRL-DynamicSpawn.
- Se `No AI` exige reiniciar o jogo (por isso o protocolo manda editar com o jogo fechado).
- Se os quatro filtros do modo `Focused` se combinam por "E" ou por "OU".
- O rótulo exato de `Visceral Combat Enabled` na tela do F12 (o nome vem do arquivo de configuração, seção `[General]`).
- Os frames de 72–74 ms em `InputManager.Update` aos ~2,2 s das duas capturas.

## Histórico

| Data | Autor | Descrição |
|---|---|---|
| 2026-10-03 | Guilherme | Criado: análise das duas capturas, causa provável das cadeias, matriz de ações e protocolo de capturas. |
| 2026-10-03 | Guilherme | Parte 1 e protocolo reescritos depois da revisão de clareza: termos definidos, decisão em destaque, roteiro com arquivo e linha, script `check_chain.py`. |
| 2026-10-03 | Guilherme | Revisão de riscos incorporada: cliente e headless também rodam as cadeias (lido), riscos de cada ação na matriz, falsos positivos do protocolo. |
| 2026-10-03 | Guilherme | docs(performance): FPS drops near AI report for the 2026-10-03 profiler captures |
| 2026-10-22 | Guilherme | docs(performance): apply the two final reviews to the FPS report and protocol |
| 2026-10-22 | Guilherme | docs(performance): handoff, starter prompt and capture data for the FPS-drop investigation |
