---
title: EFT núcleo — N11 — Revisão 02 (catálogo refeito sobre esqueleto)
date: 2026-10-29
authors: [Saraiva, Claude]
status: 🟢 Vivo
---

# N11 — Revisão 02 (Claude) — **recomendado aprovar** (com ajustes feitos pelo revisor)

> Revisa `N11-subsistemas-combate.md` refeito pelo Gemini sobre o esqueleto do `gerar_esqueleto.py` (gravado em 2026-10-29 19:54). Anterior: [Revisão 01](N11-subsistemas-combate.review.md). As §1, §2 e §4 foram escritas pelo revisor, como define o novo fluxo ([briefing §10](N11-N12-briefing-gemini.md)).

## 1. Verificações
| Checagem | Resultado |
|---|---|
| `checar_cobertura.py --sem-const` | ✅ 420 itens, 0 faltando, 0 frases-padrão, 0 marcadores ✍️ |
| `checar_citacoes.py` | ✅ 610 citações, 0 divergências (depois das §1, §2 e §4 do revisor) |
| Partes geradas intactas (comparação com esqueleto novo) | ✅ todas as linhas geradas presentes e iguais; só o aviso do cabeçalho foi reescrito |
| Escopo (arquivos mais novos que o briefing) | ✅ só o doc. Também mudaram `mods/TRL-ImmersiveCombatMedicine/docs/relatorio-auditoria-codigo-01.md` (19:58) e um cache do il-index do ICM (19:44): horários e assunto de outra frente, não tocados |
| Amostra das descrições (1 em 12, 32 itens, contra o código) | ✅ 28 certas, 2 incompletas, **2 erradas (6%)** |

## 2. Erros encontrados e corrigidos pelo revisor
1. `BotMinesData.method_0`: ordena por `Priority`, não por proximidade.
2. `BotMinesData.PlacedMinesInfo`: apesar do nome, guarda os pontos **ainda a minar** do cache, não os já minados.
3. **Duas afirmações refutadas voltaram:**
   - o `BotReceiver` "retém memória se descartado antes da fase ativa" (descrição do tipo e "Para o Cortex");
   - o `BotCalledData` "se desfaz quando o chamador morre" (descrição do tipo e do `method_1`).

   Parte da causa é do revisor: a pergunta 2 do briefing sugeria a hipótese do `PreActive`.
4. §5 "Divergências": a divergência citada (o `NeutralsCheskData` "documentado como rotina a cada 5 s") não existe nos nossos docs. Foi trocada por "nenhuma".
5. §6: a hipótese do `method_2` ganhou o efeito confirmado. A da `DecisionQueue` foi reescrita (ver §3).

As 2 descrições incompletas da amostra (`BotFlashGrenade.ShallShoot` e `LookData.SetLookPointByHearing`) ficaram como estão, com o complemento na §4 do doc.

## 3. Errata da Revisão 01 (erro do revisor)
A Revisão 01 §3 dizia que a `DecisionQueue` "cresce sem consumo". **Errado:** o `GClass459.EndOneMeleeAttack` chama `Clear` antes de `Enqueue` (`GClass459.cs:257-258`), então a fila tem no máximo 1 item. Além disso, ela é lida pelo `Peek` do `GClass160.GetDecision` (`GClass160.cs:105-107`, `BossTagillaAmbushLayer`). O problema real é outro: sem `Dequeue`, essa camada do Tagilla devolve `attackMoving` para sempre depois da primeira vez. O revisor não tinha conferido os chamadores de `Peek` e `Clear`; os do esqueleto (il-index) mostraram.

## 4. Achados do N11 que vão para o índice (doc §1)
1. `OnBotStateChange` nunca entrega `Disposed`. Afeta o `BotCalledData` (ajudante preso ao chamador morto) e o `GClass431` (`BossBoarSniper`).
2. A supressão com metralhadora fixa para sempre em 3 s com `"noHit"`, porque o `method_2` não está inscrito.
3. A checagem de minas roda por frame, com alocação e sorteio repetido, quando há mina no voxel.
4. A camada de emboscada do Tagilla trava em `attackMoving` (a confirmar em jogo).
5. O `TryPointGetting` ignora a trava de 1 s sem cobertura: possível busca de cobertura por frame a partir de nós (a medir).
6. Código sem uso: `BotNeutralsCheskData.ManualUpdate`, `BotFlashGrenade.ShallShoot`, `BotSuppressGrenade.Init(Vector3, …)`.
7. Fechado: o `BotReceiver` não vaza.

## 5. Veredito
O novo fluxo funcionou. A qualidade do catálogo subiu de 37% de assinaturas inventadas para 0, e de erro de conteúdo não medido para 6% na amostra. Recomendo aprovar o N11 com os ajustes acima.
