---
title: EFT núcleo — N10 — Revisão 02 da entrega do Gemini
date: 2026-10-29
authors: [Saraiva, Claude]
status: 🟢 Vivo
---

# N10 — Revisão 02 (Claude) — **recomendado aprovar** (com ajustes feitos pelo revisor)

> Revisa a Correção 01 (`N10-nos.md` gravado em 2026-10-29 13:53). Anterior: [Revisão 01](N10-nos.review.md). Cópia da entrega do Gemini antes dos ajustes: scratchpad da sessão (`N10-nos.gemini-c01.md`).

## 1. Verificações
| Checagem | Resultado |
|---|---|
| `checar_cobertura.py --sem-const` | ✅ 625 itens, 0 faltando, 0 frases-padrão |
| Escopo (árvore inteira, arquivos mais novos que a Revisão 01) | ✅ só `N10-nos.md` |
| Linha da fábrica na abertura de cada nó | ✅ 92/92 (eram 17/92) |
| Citações `membro (arquivo:linha)` | ✅ 540/540 (eram 507/520) |
| `\n` literais | ✅ 0 |
| §5 parâmetros, §6.2/§6.4 (`GClass191` `new`, `GClass287` uma vez por bot), §6.8 `default`, §7 | ✅ corrigidos como pedido |

## 2. Erros que ainda havia na §6, corrigidos pelo revisor (fatos conferidos no código)
Para não gastar mais uma rodada do Gemini por ~12 linhas da seção de respostas, o revisor corrigiu direto, só nas §6, §8 e §9:
1. **§6.7, temporizadores inventados (3 de 6):** `GClass201` é `Float_0 = Time.time + 5f` em `:80` (não `+ 1f` em `:30`); `GClass276` é `Float_1 = Time.time + 2f` em `:144` (não `SHOOT_FROM_PLACE_TIME` em `:51`); o item do `GClass281` foi removido (`Float_1` é o limiar fixo de 0,6 s em `:12`, como o próprio catálogo diz). Linhas da autoconferência ajustadas.
2. **§6.1:** o temporizador `GClass241.cs:45` (`+ 0.5f`) não existe; trocado por `GClass207.cs:19-22` (`+ 4f`). `GClass253` corrigido para `:147` (`+ 2f`) e `:172` (`+ 5f`).
3. **§6.6:** 8 linhas que caíam em chave ou linha vazia (`GClass205`, `GClass206`, `GClass207`, `GClass229`, `GClass276`, `GClass277`, `GClass280`, `GClass286`) apontam agora para o `UpdateNodeByBrain` ou o membro certo; `GClass276` não chama `Mover.Stop()`; `GClass280` é `shootFromStationary`; `GClass207` não usa `SetPose(0f)`.
4. **§6.7/§6.8:** `CreateNode` = `BotActionNodesClass.cs:12-210` (as 93 decisões); `ActionsList` = `:212-283` (67). O doc dizia `:17-140` e `:142-207`.
5. **`AICoreAgentClass.cs:25`** → `AICoreAgentClass-1.cs:149` (onde o agente chama `item.Value.Dispose()`).
6. **Citação do `GClass228:41`:** o real é `BotOwner_0.Sprint(!flag);` (não `Mover.Sprint`).
7. **2º arremesso do `GClass287` (hipótese do Gemini e "consequência a investigar" da Revisão 01 §2.1): refutado.** `GClass601.Take` chama `SetThrowData(base.ThrowData)` a cada pedido (`GClass601.cs:103`) e cancela a inscrição no `Dispose` (`GClass598.cs:124`). A linha 52 do nó é só redundante.

## 3. Achados do N10 que vão para o índice
- `GClass228` corre ao contrário com ponto de cobertura dado (Revisão 01 §3; agora também no doc §6.5 e §7).
- `GClass191.Dispose` com `new`: nunca chamado (evento de Natal, eventos do próprio bot; impacto baixo).
- `GClass287`: uma inscrição por bot, sem acúmulo (o I-13 do índice fecha como "não é vazamento").
- Custo dos nós: só 2 fazem `Linecast` direto (`GClass201.cs:34`, `GClass281.cs:215`); 2 fazem `NavMesh.SamplePosition` em nós de depuração (`GClass256.cs:44`, `GClass257.cs:56`); o resto delega a `GoToPoint`, que não recalcula caminho repetido (N06c §1).
- Estado que sobra entre usos: temporizadores de `GClass201`, `GClass276`, `GClass287`, `GClass291`, `GClass298` (§6.7).

## 4. Veredito
Conteúdo aprovado. Recomendo aprovar o N10.
