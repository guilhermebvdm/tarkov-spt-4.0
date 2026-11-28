---
title: FIKA — Proposta de divisão em blocos
date: 2026-11-06
authors: [Saraiva, Claude]
status: 🟢 aprovada pelo usuário (2026-11-06)
---

# FIKA — Proposta de divisão em blocos

> Fonte: `mods/FIKA/original`, com Fika.Core **2.3.9** e Fika.Headless **1.4.15**, versões tiradas do `FikaPlugin.cs` e do `FikaHeadlessPlugin.cs`. Inventário: [`00-inventario.md`](00-inventario.md), com 637 arquivos, 65448 linhas, 763 tipos e 543 ocorrências de patch.

Executor: Claude, no formato **profundo**, com a mesma bateria de checagem dos blocos anteriores. Objetivo: saber o que o Cortex pode e não pode fazer no coop, para escrever código próprio.

## Referência e fork

**Base da leitura: o `original`.** É o FIKA que qualquer usuário do Cortex tem instalado.

**Delta anotado: o `modded-V4` (2.8.2 e headless 1.5.0).** É o que roda no SERVER TEST. São 56 arquivos diferentes no plugin e 2 no headless. Cada bloco ganha uma seção "Fork V4" com o que muda para os bots.

**Correção (2026-11-06, no F01):** o instalado é o `modded-V4-teste-sync` 2.10.6, em `E:\Tarkov Red Line`. O SERVER TEST tem uma 2.3.21 antiga. O delta passa a ser contra o `teste-sync`, que é o V4 com 16 arquivos a mais.

**Docs antigos do FIKA** (`mods/FIKA/docs/original/`, 7 artigos): servem só como lista de afirmações a conferir, como os docs do Gemini nos outros mods. A comparação entra no `99-divergencias`.

## O que fica fora

| Parte | Tamanho | Por quê |
|---|---|---|
| LZ4, LiteNetLib e Open.Nat | 112 arquivos, 26277 linhas | São bibliotecas genéricas de compressão, rede e roteador, não código do FIKA. Entram só onde o FIKA depende de um comportamento delas. Exemplo: a rede descarta os eventos do frame inteiro se um pacote der erro (AP-11). |
| Fika-Server-CSharp | 258 arquivos, 24886 linhas | Vai para o bloco do SPT server, por busca pontual. A lista está em [`SERVIDOR-lista-arquivos.txt`](SERVIDOR-lista-arquivos.txt). |

## Blocos

| Bloco | Tema | Arquivos | Linhas |
|---|---|---|---|
| **F01** | Entrada, configuração, API para outros mods e utilitários | 22 | 2901 |
| **F02** | Partida e raid: jogo coop, host, cliente, mundo e trânsito | 24 | 5307 |
| **F03** | Bots no host: `FikaBot`, inventário de bot, `BotStateManager` e `CoopHandler` | 17 | 2604 |
| **F04** | Jogador no host (`FikaPlayer`), envio de pacotes e patches do jogador | 35 | 4757 |
| **F05a** | O que o outro computador vê: `ObservedPlayer`, ponte e estados de movimento | 15 | 3352 |
| **F05b** | O que o outro computador vê: mãos, inventário e demais classes observadas | 17 | 2807 |
| **F06** | Convidado: classes do cliente e controladores de mão | 25 | 3408 |
| **F07** | Rede: servidor, cliente, chamadas de volta, snapshots e pools | 25 | 5607 |
| **F08** | Pacotes do jogador e da arma: o que é sincronizado | 60 | 4859 |
| **F09** | Pacotes do mundo, genéricos, de comunicação e de backend | 66 | 3861 |
| **F10** | Mundo: saídas, itens, corpos, BTR, farol, minas, armadilhas e patches do mundo | 44 | 2230 |
| **F11** | Serialização e modelos de requisição (**enxuto**) | 45 | 7933 |
| **F12a** | Interface (**enxuto**) | 58 | 5505 |
| **F12b** | Câmera livre, voz, comandos de console, ping e depuração (**enxuto**) | 29 | 4212 |
| **F13** | Headless | 155 | 6105 |

Os 637 arquivos estão em exatamente um bloco. A divisão foi gerada por script, com listas em `F*-lista-arquivos.txt`.

**Enxuto** (§8.1 do procedimento): descrição por tipo e membros só com a declaração. Vale para F11, F12a e F12b, que quase não tocam os bots. Os outros 12 blocos, com cerca de 47 mil linhas, são profundos.

## Perguntas por bloco

As perguntas marcadas com ← vêm de blocos anteriores.

**F01**
1. Como o FIKA entra no jogo, e o que exige ou recusa?
2. Que API ele oferece a outros mods, e quais eventos o Cortex pode escutar?
3. Como um mod sabe se está no host, no convidado ou no headless? ← S1-C5 (o SAIN testa isso por reflexão todo frame)

**F02**
1. Onde a IA roda, e quem cria os bots?
2. O host comum espera a geração dos bots antes de começar? ← Q05
3. De quem é o nível da raid que o APBS usa, com vários jogadores ou com o headless? ← P1-C10
4. Como a raid termina e limpa o estado?

**F03**
1. O que o `FikaBot` muda no bot do jogo?
2. O `BotStateManager` liga e desliga bots por distância. Como isso conversa com o LOD do Cortex?
3. Como o inventário do bot chega aos convidados? ← N04a-C8 (NVG guardada, itens jogados)
4. O que o convidado vê quando um bot é apagado no host? ← B01 (ABPS) e D01 (corpo trocado por mochila)

**F04**
1. Quais ações do jogador e do bot o host manda pela rede?
2. Patch em método virtual deixa de ver o convidado? ← O3-C5
3. Como a interação com porta é enviada, com o id da chave? ← Q05

**F05a e F05b**
1. Como o convidado desenha um bot que ele não controla?
2. O que o convidado vê quando o bot é teleportado? ← D01
3. Inclinar, postura, lanterna, laser e posição da arma aparecem no convidado? ← perguntas §1 (stances)

**F06**
1. O que muda para o convidado, que não roda IA?
2. A chave usada por um bot existe no convidado? ← Q05

**F07**
1. Quanto custa a rede no host, por bot?
2. Como os snapshots de posição são enviados, e com que frequência?
3. O que derruba a fila de eventos do frame? ← AP-11

**F08**
1. Lista completa do que é sincronizado para o jogador e para a arma.
2. Fala e gesto de bot chegam ao convidado? ← perguntas §6
3. O que o Cortex precisa enviar por conta própria?

**F09**
1. Lista completa do que é sincronizado no mundo.
2. Como porta, alavanca e fechadura chegam ao convidado, com a animação? ← ORBIT 90, perguntas §17
3. O conteúdo do cinto de um bot aparece certo ao lootar o corpo? ← T1-C8

**F10**
1. Mina, arame e campo minado atingem bot? Quem calcula? ← perguntas §16
2. Como o FIKA sincroniza corpos e itens jogados?
3. O que muda no farol do Lightkeeper?

**F11, F12a e F12b**
1. Algo aqui toca os bots, ou custa no host?

**F13**
1. O que muda num cliente sem câmera e sem gráfico? A visão do bot depende disso?
2. Que perfil o headless usa, e com quais quests ativas? ← Q04
3. O que faz a opção de bots dormirem no headless?

## Fechamento

Igual aos blocos anteriores: `90-conclusao.md` com as restrições do coop para o Cortex, `91-indice-achados.md`, `99-divergencias` contra os docs antigos do FIKA, e linhas na matriz.
