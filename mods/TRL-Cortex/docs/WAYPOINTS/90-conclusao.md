---
title: Waypoints — Conclusão de dependência
mod: DrakiaXYZ-Waypoints 1.8.2
date: 2026-11-01
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-01)
executor: Claude
---

# Waypoints — Conclusão de dependência

> Fecha a análise do Waypoints. Detalhes e provas em [`W01-malha-caminho-ativacao.md`](W01-malha-caminho-ativacao.md) e [`W02-portas-bloqueios-depuracao.md`](W02-portas-bloqueios-depuracao.md). Inventários 100% cobertos e marcados ([W01](W01-inventario-membros.md), [W02](W02-inventario-membros.md), [mestre](00-inventario.md)). Achados em [`91-indice-achados.md`](91-indice-achados.md).

## Decisão: **manter o Waypoints como dependência, usado como está**

O Cortex roda sobre a malha e as portas do Waypoints, sem reimplementar nada disso.

### Por quê
1. **É infraestrutura, não comportamento.** O mod troca a malha de navegação dos 11 mapas (W01 §3), aceita caminho parcial no `FindPath` (W01 §4) e corrige portas trancadas, de extração e de interruptor (W02). Nada disso é decisão tática.
2. **Custo desprezível em jogo.** Nada por frame além de um teste de flag por ligação de porta (W02 §2.4). O custo é por raid, no início, no host (W01 §3.4).
3. **Já está no modpack e outros dependem dele.** QuestingBots (`[BepInDependency("xyz.drakia.waypoints", "1.8.2")]`, `mods/SPTQuestingBots/original/Client/QuestingBotsPlugin.cs:21`) e ORBIT (`mods/ORBIT/original/Orbit/Plugin.cs:33`) exigem o mod. SAIN e LootingBots não o declaram no código.
4. **Refazer as malhas** exigiria assar a navegação dos 11 mapas fora do jogo. O ganho não justifica.

### Obrigações do Cortex decorrentes (entram na spec técnica)
| # | Obrigação | Origem |
|---|---|---|
| WO1 | Tratar **caminho parcial**: o `FindPath` devolve sucesso para caminho que termina antes do destino; o Cortex confere a distância do fim do caminho ao destino e decide (recalcular do fim, escolher outro ponto, aceitar). | W01 §4 |
| WO2 | Não confiar que todo ponto de cobertura está sobre a malha: os pontos vêm da cena e a malha é do mod. Testar o ponto na malha (`SamplePosition` barato, uma vez por ponto, em cache) antes de usá-lo como destino. | W01 §3.2, §3.4 |
| WO3 | Portas: confiar que a trancada bloqueia; **assumir o resto** (lado de abertura, espera pelo ângulo da folha, quem passa primeiro), porque o abridor vanilla continua com P-03 a P-05 (o P-02 só melhora: mais portas ficam visíveis ao abridor). | W02 §6 |
| WO4 | Declarar dependência de `xyz.drakia.waypoints` e checar na inicialização com a técnica do `DependencyChecker`. | W01 §6.2 |
| WO5 | Medir, antes de concluir, quanto a carga síncrona da malha pesa no travamento de início da raid (ligar e desligar `EnableCustomNavmesh` com o BotMeter). | W01 §3.4 |

### O que reabriria a decisão
- Se a medição WO5 mostrar que a carga da malha é a maior parte do travamento de início, o Cortex pode propor a carga assíncrona ao autor (DrakiaXYZ), sem trocar de mod.
- Se um mapa novo sair sem malha do Waypoints, o Cortex funciona na malha do jogo (W01 §3.3); conferir as diferenças nesse mapa.

## Perguntas em aberto para pensar depois (do usuário, 2026-11-01)

Anotadas a pedido do usuário. Não são respondidas aqui; o que já se sabe e onde procurar vai junto.

1. **Os bots podem pular obstáculos como o jogador faz (pular, escalar)? Existe rota para eles seguirem onde isso é possível?**
   - O que se sabe:
     - o Waypoints não cria ligações de salto no código: os patches só tratam portas e obstáculos (W01, W02);
     - se as malhas dele trazem ligações de salto ou degrau (`OffMeshLink`/`NavMeshLink`), não foi conferido, porque os bundles são binários;
     - o vanilla tem um sistema de "links" no caminho (`LinkWays`, `IAICorePointLink`, `EBotLinkResult` em `BotMover`, N05a e N06c).
   - Onde procurar:
     - abrir um bundle com UnityPy e procurar ligações;
     - na análise do SAIN, o "destravar" com pulo ou escalada (o Gemini v1 citava salto em 1 s e escalada em 0,5 s, a conferir);
     - no EFT, se o bot consegue usar a escalada do jogador.
2. **O Waypoints dá uma área maior e mais segura para o bot andar sem enroscar no cenário?**
   - O que se sabe: ele **substitui** a malha inteira em 11 mapas (W01 §3). A afirmação do Gemini v1 de que a malha da BSG é "fatiada em bolhas em volta das zonas" **não foi conferida**.
   - Como medir: somar a área da triangulação (`NavMesh.CalculateTriangulation`, o mesmo que o `NavMeshDebugComponent` usa) com e sem `EnableCustomNavmesh`, por mapa. O BotMeter ou um script de depuração podem fazer isso uma vez por mapa. Para "enroscar", contar os teleportes de destravamento (`superFail`) por raid com e sem a malha.
3. **Essa área maior ajuda o bot a procurar cobertura, avançar, achar rota de flanco, ser furtivo e usar outras técnicas?**
   - O que se sabe: os **pontos de cobertura não vêm da malha**, vêm da cena (W01 §3.2). Mais área andável não cria pontos de cobertura novos, mas abre **caminhos** entre os existentes, e a busca de flanco e de avanço depende de caminho.
   - Pergunta de desenho para o Cortex: gerar pontos táticos próprios sobre a malha do Waypoints (amostragem da malha, testes de linha de visão em lote), em vez de depender só dos pontos da cena. Liga aos docs de design (doutrina CQB, emboscadas, escalonamento em campo aberto).

## Pendências levadas adiante
- **Medição:** WO5 (carga da malha) e a área de malha por mapa (pergunta 2).
- **Em jogo:** pontos de cobertura fora da malha (WO2); bots e portas fora da grade (W02 §2.3).
- **SAIN:** como ele lida com caminho parcial e destravamento (pergunta 1).
