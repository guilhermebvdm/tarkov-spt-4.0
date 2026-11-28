---
title: FIKA — Conclusão
mod: Fika.Core 2.3.9 + Fika.Headless 1.4.15 (fork em uso: modded-V4 2.10.6)
date: 2026-11-18
authors: [Saraiva, Claude]
status: escrito pelo Claude (aguarda ok do usuário)
executor: Claude
---

# FIKA — Conclusão

> Fecha a análise do FIKA, blocos [F01](F01-entrada-config-api.md) a [F13](F13-headless.md). Provas nos blocos. Índice dos achados em [`91-indice-achados.md`](91-indice-achados.md). Não há análise anterior do Gemini para o FIKA, então não existe documento 99.
> Os defeitos do FIKA ficaram no item 034 do backlog do FIKA, §1 a §13, para o fork.

## Veredito

O FIKA é a plataforma onde o Cortex roda, não um mod a substituir. **O Cortex vive só no host** (ou no headless), age pelos caminhos do jogo e deixa o FIKA replicar. Assim ele funciona com o FIKA original, sem pacote de rede próprio, e o seu fork é só um extra (§9 do procedimento).

## O que o FIKA faz pelos bots

| Tema | Como funciona | Blocos |
|---|---|---|
| Onde a IA roda | Só no host. O convidado tem cópias sem cérebro que repetem o host. | F02, F03, F05a |
| Posição | Lote de 40 bytes por bot, 10, 20 ou 30 vezes por segundo, limitado ao FPS do host. O convidado vê 50 a 250 ms atrás. | F03, F07 |
| Mão e corpo | Tiro, mira, luzes, recarga, granada, faca, porta, fala, gesto pelo corpo, apoio e arma fixa vão por pacote. | F06, F08 |
| Inventário | Operação do bot vai aos convidados; o perfil inteiro vai no nascimento e o equipamento inteiro na morte. | F03, F06, F09 |
| Dano | Bala de bot decidida no host, contra a cópia atrasada do convidado. Bala de convidado decidida no convidado. Estilhaço segue a bala; onda de choque, no computador da vítima. | F04, F05a, F10 |
| Mundo | Lâmpadas, janelas, minas, arames, BTR, avião, trânsito e Lightkeeper rodam no host e vão aos convidados. A queda do corpo não é sincronizada. | F09, F10 |
| Headless | Visão dos bots não depende de gráfico; luz das lâmpadas não existe; bots nunca dormem por padrão; 60 quadros por segundo. | F13 |

## Regras do Cortex decorrentes

| # | Regra | Origem |
|---|---|---|
| R1 | IA só onde o FIKA diz que é host, lido uma vez no início. Nada de IA no convidado. | F1-C1, F2-C1, F5-C1 |
| R2 | LOD nunca desliga o objeto do bot. Só reduz o trabalho do cérebro. | F3-C1 |
| R3 | Agir pelas mãos e pelos caminhos do jogo que o FIKA escuta. Estado mexido direto não chega ao convidado. | F6-C1, F8-C1, F8-C8, F5b-C1 |
| R4 | Nada de pacote de rede próprio. Se um dia precisar: canal 0, padrão do TRL-SpeakFromTarkov, só para quem tem o Cortex. | F7-C5, F7-C10 |
| R5 | Cérebro e ação na thread principal; jobs para raios e contas em lote. | F7-C11 |
| R6 | Orçamento de CPU sem picos: travada no host piora a imagem de todos os convidados. | F7-C2 |
| R7 | Gesto sempre pelo corpo; visão noturna pelo inventário. | F8-C2, F8-C4 |
| R8 | Não patchear os 46 métodos de personagem que o FIKA substitui sem chamar o jogo. Ouvir pelos avisos do jogo. | F4-C1, F4-C2 |
| R9 | Simular operação de inventário antes de pedir; nada de operação de tipo novo; não mexer no inventário no instante do nascimento. | F3-C4, F5b-C5, F11-C2, F7-C8 |
| R10 | Recarga com prazo próprio. | F6-C4 |
| R11 | Teleporte só fora da vista de humanos. | F5-C5 |
| R12 | Porta só pelo caminho de interação do personagem, com motivo. | F4-C4, F9-C3 |
| R13 | Escuridão pelos dados do mapa, não pelas luzes acesas. | F9-C6, F13-C2 |
| R14 | Não usar o fator de dano para deixar de atirar; proteção de caído ou desmaiado só por pedido de outro mod pela API. | F10-C9, F12b-C2, perguntas §26 |
| R15 | Limpeza de fim de raid nunca lança erro; código dentro de tratador de pacote nunca lança erro. | F2-C4, F7-C6 |

## Decisões do usuário nesta análise

| Data | Decisão | Onde |
|---|---|---|
| 2026-11-07 | O Cortex mira os mods originais; forks são extra. | §9 do procedimento |
| 2026-11-08 | Nada de pacote próprio; canal separado descartado. | F7-C10, perguntas §24 |
| 2026-11-08 | Cérebro na thread principal; jobs e thread de fundo só com medição. | F7-C11, perguntas §24 |
| 2026-11-08 | Nível dos bots deve ser a média da sala (host e convidados; no headless, só convidados). | item 034 §10 |
| 2026-11-08 | O Cortex não protege caído nem desmaiado; proteção vem do ICM pela API. | F4-C8, perguntas §26 |
| 2026-11-09 | Adaptação a alvo duro (contador de acertos, tiro de susto sem escolher zona, perna esporádica). | perguntas §26 |

## Pendências levadas adiante

- **Bloco do SPT server:** dificuldade dos bots baixada do servidor (F10-C5, F11-C4), nível pela média da sala (034 §10), servidor do FIKA (258 arquivos, `SERVIDOR-lista-arquivos.txt`).
- **Decidir depois:** 24 linhas da matriz marcadas assim.
- **Migração para o SPT 4.1:** nomes do jogo citados aqui são do 4.0; a lógica vale.

## Vale fora do Cortex

Os defeitos do FIKA no item 034 (§1 a §13), para o fork. Os de maior efeito: campo minado (§12a–c), Lightkeeper sem agressor por dano em Rogue (§12e), cache de armadura na troca de placa (§5a), erro de pacote que derruba o frame no original (§8a) e perfil comprimido com o buffer inteiro (§13a).
