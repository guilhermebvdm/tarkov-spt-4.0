---
title: SAIN — Conclusão
mod: SAIN 4.4.3 (original) + fork multithread como delta
date: 2026-11-04
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-04)
executor: Claude
---

# SAIN — Conclusão

> Fecha a reanálise do SAIN: 413 arquivos, cerca de 61 mil linhas, em 16 blocos aprovados (S01 a S15, com o S14 dividido em dois). Provas nos blocos e no [índice de achados](91-indice-achados.md). As linhas de comportamento foram para a [matriz de paridade](../matriz-de-paridade.md).

## Decisão: **o Cortex substitui o SAIN, sem reaproveitar o código**

O SAIN é a referência de comportamento, e várias ideias dele valem a cópia. O código não: ele custa 8 a 10 FPS a mais que o vanilla, há sistemas inteiros desligados ou invertidos, e a configuração promete mais do que entrega. O fork multithread entra como delta: o LOD é bom, e o esquecimento aos 20 s é um defeito.

## Por que os bots do SAIN parecem passivos

A pergunta original da reanálise tem resposta. São quatro causas que se somam:

1. **Não existe decisão de avançar.** A função que a escolheria, `shallMoveToEngage`, existe e nada a chama (`SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:408`). Sem contato, o padrão é cobertura (S09 §4).
2. **Supressão trava a agressão.** Uns 7 tiros de fuzil perto bastam para o nível "pesado", que proíbe avanço, granada e busca (S14a §1).
3. **Só uma das quatro agressividades do editor funciona**, o `AggressionCoef` da dificuldade. As outras três não têm efeito (S14b §1). Quem as subiu não mudou nada.
4. **No fork, o bot esquece antes de buscar.** O corte aos 20 s vem antes do tempo de busca da maioria das personalidades (S11 §2.1, errata do S06). Coward nunca busca, Timmy não busca por som e Rat fica parado dentro de prédio (S14b §4.2).

**O que a medição em jogo disse (sessão 03):** com a configuração padrão, o fork se comportou como o original, e a passividade forte vinha da configuração personalizada. Os quatro pontos acima vêm da leitura do código. O ponto 4 ainda não foi confirmado em jogo.

**Saída sem código para o fork:** subir o `DisengageWithoutContactTime` de cada personalidade para acima do tempo de busca dela, no F6. Ainda não testado em jogo.

## O que levar para o Cortex

O Cortex não copia código: estudamos a lógica e escrevemos a nossa (decisão do usuário, 2026-11-04). Nos blocos, "copiar" quer dizer isso.

### Aproveitar a lógica, com código próprio

| Ideia | Bloco |
|---|---|
| Pilotar a visão do jogo em vez de reescrever, com fatores ricos de percepção | S04 |
| Som com fila, tempo de viagem e posição estimada com erro | S05 |
| Ficha por inimigo: lugares vistos, ouvidos e do grupo | S06 |
| Cobertura gerada da geometria, com teste do colisor entre o ponto e o inimigo | S07 |
| Motor próprio por esquinas e olhar por fila de prioridades | S08 |
| Regras de recarga e cura seguras, como dados do preset | S09 |
| Queda da bala, tempo de mira por curvas e supressão por ponto visível | S10 |
| Extração com caminho completo e carro coordenado | S12 |
| LOD com despertar imediato (do fork), estendido às peças de combate | S02 |

### Refazer de outro jeito

| O que no SAIN | Como no Cortex | Bloco |
|---|---|---|
| Peças sem intervalo, todo frame | Todo sistema declara frequência e orçamento, em agendador central | S02 |
| Busca de caminho síncrona por bot e por inimigo | Um serviço de caminho com orçamento por frame, por grupo | S02, S06, S07 |
| Decisão por bot, sem avançar | O grupo decide a manobra; avançar é saída normal | S09 |
| Busca = ir à última posição e parar | Busca por área, cômodo a cômodo, repartida no grupo | S11 |
| Tempos de esquecer e buscar desencontrados | Uma máquina de estados do contato | S11 |
| Agressividade espalhada | Um eixo só, com efeito previsível | S14 |
| Só proteção | Separar cobertura de ocultação | S07 |
| Destravamento só andando | Destravar por estado, incluindo bot preso em moita | S08 |

### Não aproveitar

- Cirurgia que restaura de graça: a cura passa pelo ICM, com item e tempo (S12).
- Bloqueio de "inimigo mirando em mim": é informação tática legítima (S04).
- Explosão que revela o lançador (S10).
- Parar de atirar da cobertura contra ameaça não vista, do fork, sem medir antes (S03).
- Painel cheio de opções: para o usuário final, algo simples ou nenhum painel (S15, perguntas §7).

## Obrigações do Cortex decorrentes

| # | Obrigação | Origem |
|---|---|---|
| SO1 | Todo sistema declara frequência e orçamento. | S2-C2 |
| SO2 | Toda busca de caminho passa por um serviço único com orçamento. | S2-C5 |
| SO3 | Só criar estado para bots que o Cortex comanda, com registro gerado e testado. | S1-C1, S2-C7 |
| SO4 | IA só no host no FIKA. | S1-C5 |
| SO5 | Toda opção de configuração tem leitor; um teste no build reprova opção sem uso. | S14a-C1 |
| SO6 | Mudança global só nos bots do Cortex, como opção com padrão documentado. | S13-C1, S8-C5 |
| SO7 | Oferecer a API que outros mods usam hoje: `ExtractBot`, `TrySetExfilForBot`, `IgnoreHearing`, `Bots` e `Personality`. | S1-C3 |
| SO8 | Exceção de um bot não derruba o tick dos outros. | S6-C4 |
| SO9 | Zerar o estado no fim da raid e cancelar assinaturas na remoção do bot, sem tocar placar, dogtag e quests. | S2-C8, S6-C5 |
| SO10 | Se trocar o gatilho do jogo, disparar os mesmos eventos. | S10-C2 |

## Pendências levadas adiante

1. **Medir por dentro.** O custo **total** já foi medido (BotMeter 0.1.4, Customs, `protocolo-teste-ab-sain.md` §8 a §13): 8 a 10 FPS a mais que o vanilla, 16 a 23%, cerca de 0,4 ms por bot acordado. Falta saber **onde** esse custo está, porque os ganchos do BotMeter não pegam o SAIN (S02 §10, perguntas §3). Sem prioridade: o foco é desmontar e planejar (usuário, 2026-11-04). O orçamento do Cortex pode partir do total já medido.
2. **Testes em jogo:** o laço de abrir e fechar porta, a posição fora da malha (`PlayerNavData`), a saída do `DisengageWithoutContactTime` e os raios em lote de alcance 1 (S2-C6).
3. **Perguntas para depois, §1 a §7:** stances nos bots, Waypoints, moita, papel por arma, voz e gesto, painel do usuário.
4. **Próximos mods:** LootingBots, ORBIT e QuestingBots, por completo, e depois a base (FIKA, SPT server, EFT).
5. **Fases da matriz:** as fases A, B e C ainda não têm definição, então a coluna ficou "a definir".
