# 006 · Review técnica 01 (independente)

**Mod:** TRL-Mobility
**Data:** 2026-12-14
**Revisor:** subagente independente, só leitura, sobre os itens 006 e 007 juntos (código 0.11.0); correções no 0.11.1

**Contadores deste item:** 🔴 0 · 🟡 1 · 🟢 2

| ID | Sev. | Evidência | Problema | Tratamento |
|---|---|---|---|---|
| R-13 | 🟡 | `Features/InertiaFeature.cs` | Recalcular a inércia de um personagem morto gerava erro no log: uma linha em toda raid terminada em morte, e uma por bot morto | ✅ Personagem morto é ignorado; bots mortos saem da lista antes de cada recálculo geral |
| R-15 | 🟢 | `Features/InertiaFeature.cs` | Cada recálculo regrava a curva de aceleração que o jogo usa para todos. Recalcular os bots por último deixava o jogador com a curva de um bot | ✅ O próprio personagem é recalculado por último. O jogo tem o mesmo comportamento quando nasce um bot; isso não mudou |
| R-20 | 🟢 | `Core/MobilityConfig.cs` | O texto do F12 dizia que o efeito é maior com muito peso. É o contrário: quem está leve sente mais, e no peso máximo do jogo nada muda | ✅ Texto corrigido. A conta não mudou; o Guilherme precisa saber disto ao escolher o padrão |

Conferido certo pelo revisor: os sete valores do corpo são todos os que o jogo calcula e usam as fórmulas dele; a velocidade de virar a arma só é calculada antes do ajuste; jogador remoto do FIKA não é atingido; recalcular com o mesmo peso não mostra aviso de sobrepeso.

As correções não passaram por nova revisão independente e não foram testadas em jogo.

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Review criada e correções aplicadas (0.11.1) |
