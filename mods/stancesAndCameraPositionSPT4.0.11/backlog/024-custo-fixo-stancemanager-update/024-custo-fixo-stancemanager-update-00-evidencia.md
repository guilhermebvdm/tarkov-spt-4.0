# 024 — `StanceManager.Update` custa 0,50 ms por frame (0,002 ms em agosto)

> **Data:** 2026-10-03
> **Tipo:** evidência + correção proposta (não aplicada)
> **Relatório completo:** [docs/performance/relatorio-quedas-fps-perto-de-ai-2026-10-03.md](../../../../docs/performance/relatorio-quedas-fps-perto-de-ai-2026-10-03.md), seção 4

## Medido

`CameraRotationMod.StanceManager.Update`, que lê o estado do jogador local e as teclas de postura para trocar a postura, medido pelo SPT Runtime Profiler (modo `UpdateOnly`, tempo próprio por frame):

| Captura | Versão do mod | ms por frame | Máximo |
|---|---|---|---|
| 2026-08-22 `204741` | 2.17.1 | 0,0020 | 0,02 ms |
| 2026-08-22 `205433` | 2.17.1 | 0,0019 | 0,03 ms |
| 2026-08-22 `205604` | 2.17.1 | 0,0022 | 0,66 ms |
| 2026-08-23 `191655` | 2.17.1 | 0,0021 | 0,03 ms |
| 2026-10-03 `214722` | 2.25.3 | 0,5034 | 1,49 ms |
| 2026-10-03 `215021` | 2.25.3 | 0,4885 | 1,52 ms |

O custo é fixo: não muda com o número de bots (17 e 12 bots ativos nas duas capturas de outubro). É o segundo maior tempo próprio medido na thread principal. Roda em toda máquina, host ou cliente, porque atua sobre o jogador local.

Script: `docs/performance/anexos-profiling-2026-10-03/verify_calc.py`.

## Causa provável (inferência, não medida)

[StanceManager.cs:162](../../modded-testchannel/StanceManager.cs#L162):

```csharp
bool isOnLadder = gameWorld?.MainPlayer?.gameObject?.GetComponent("PlayerLadderController") != null;
```

A linha procura um componente **pelo nome**, em texto, a cada frame. Entrou no commit `38c9bad6` (2026-09-07), entre a versão 2.17.1 e a 2.25.3. É a única chamada cara encontrada na leitura da função inteira. A relação com os 0,50 ms não foi medida.

## Correção proposta

Guardar a referência do componente (ou o resultado da busca) e reconferir só quando o jogador muda, ou a intervalos de alguns décimos de segundo, em vez de procurar pelo nome a cada frame.

## Critério de aceite

1. Duas capturas de 30 s no mesmo ponto, uma com a DLL atual e outra com a correção: `StanceManager.Update` volta a menos de 0,01 ms por frame.
2. Subir e descer uma escada (mod Climbable Ladders) continua forçando a postura padrão, como hoje.
3. Reverter a correção faz o custo voltar a ~0,5 ms.
