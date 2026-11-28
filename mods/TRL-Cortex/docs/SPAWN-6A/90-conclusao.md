---
title: Bloco 6a — Conclusão
mod: TRL-DynamicSpawn 3.7.31, ABPS 2.0.19 e APBS 2.2.1
date: 2026-11-06
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-06)
executor: Claude
---

# Bloco 6a — Conclusão

> Fecha o bloco curto de aprendizado sobre spawn e equipamento, em três partes aprovadas: [D01](D01-dynamicspawn.md), [B01](B01-abps.md) e [P01](P01-apbs.md). Provas nos blocos.

## Veredito

O Cortex não spawna e não gera equipamento, mas recebe o resultado dos dois. Os três mods mostram que ele **não pode confiar em nada que não conferiu**: grupo, zona, nível, cor da braçadeira e até a presença do bot podem mudar sem aviso.

**Resumo em uma frase:** o DynamicSpawn ensina a escolher um destino seguro, o ABPS ensina a cuidar de grupo e hostilidade, e o APBS ensina a ler o bot pelo que ele carrega.

## Os três lado a lado

| Tema | DynamicSpawn | ABPS | APBS |
|---|---|---|---|
| Papel | Spawn em ondas, em bolha | Plano antes da raid, longe de todos | Nível e equipamento |
| Onde roda | Cliente e servidor | Cliente e servidor | Só servidor |
| Grupo | Do jogo, aberto | Próprio, fechado | Não mexe |
| PMC do mesmo lado | Não se atacam | Se atacam | Não mexe |
| Mexe no bot vivo | Teleporta | Apaga, se ligado | Não |

## Obrigações do Cortex decorrentes

Somam-se às obrigações OO1 a OO10 do ORBIT e OQ1 a OQ6 do QuestingBots.

| # | Obrigação | Origem |
|---|---|---|
| OS1 | Detectar salto de posição e refazer o plano, venha de qualquer mod. | D1-C10 |
| OS2 | Toda saída do bot, com ou sem morte, passa pelo mesmo caminho, e o esquadrão refaz o plano. | B1-C7 |
| OS3 | Decidir pela posição real, nunca pela zona do jogo. | B1-C8 |
| OS4 | Espelhar o grupo sem confiar que ele é fechado, e eleger líder quando o do jogo falha. | D1-C13, D1-C14 |
| OS5 | Bot pronto para combate desde o primeiro instante. | D1-C16 |
| OS6 | Lista de humanos por evento, porque há entrada no meio da raid. | B1-C9 |
| OS7 | Ficha do bot lida do inventário real, ao nascer e quando mudar. | P1-C1, P1-C2 |
| OS8 | Conferir corpo e chave antes de agir: corpo pode sumir, e chave pode já estar na mochila. | D1-C12, P1-C6 |

## Decisões do usuário neste bloco

| Assunto | Decisão | Onde |
|---|---|---|
| Teleporte de outro mod | API "este bot pode ser movido?", mais detecção de salto | perguntas §18 |
| Hostilidade | O Cortex cuida: BEAR e USEC inimigos, grupo acima da facção, opção "facção não ataca a mesma facção" | perguntas §19 |

## Último recurso de bot preso (perguntas §11)

O estudo pedido foi feito. A receita reúne losango com altura, raio e visão como regras absolutas, histórico de destinos, distância de bots inimigos, reserva do destino, um grupo por frame e preparo antes de mover. Falta decidir na spec se o bot movido precisa de novo ponto de referência (B1-C5).

## Vale fora do Cortex

- **TRL-DynamicSpawn:** defeitos anotados no [item 023](../../../TRL-DynamicSpawn/backlog/023-defeitos-reanalise-cortex/023-defeitos-reanalise-cortex-00-notas.md), para sessão separada.
- **ABPS e APBS:** são de terceiros. Os defeitos ficam nos blocos.

## Pendências levadas adiante

1. Bloco 6b: cinto nos bots pelo slot de braçadeira (P1-C9).
2. Bloco do FIKA: o que o convidado vê no teleporte, na troca de corpo por mochila e na remoção de bot, e de quem é o nível da raid no APBS.
3. Bloco do SPT: scav de jogador e hostilidade definida no servidor.
4. Conferir em jogo: dois chefes, guardas sem chefe e o efeito do teleporte no ponto de referência.
5. Custo: nada deste bloco foi medido.
