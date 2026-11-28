---
title: EFT núcleo — N12 — Revisão 02 (fechamento pelo revisor)
date: 2026-10-29
authors: [Saraiva, Claude]
status: 🟢 Vivo
---

# N12 — Revisão 02 (Claude) — **aprovado**

> O usuário dispensou o Gemini depois da [Revisão 01](N12-subsistemas-paz-itens-grupo.review.md), e o revisor fez a correção e a finalização do bloco. Níveis: ✅ provado, 🔶 inferido, ❓ suposição.

## 1. O que foi feito
- **`BotPersonalStats`, `BotPlanDropItem` e `Class266`:** as descrições de todos os campos e métodos foram refeitas lendo o código (`BotPersonalStats.cs` inteiro, `BotPlanDropItem.cs` inteiro).
- **27 constantes:** descritas uma a uma. O compilador troca cada `const` pelo valor, então nenhuma aparece pelo nome; o uso foi procurado pelo literal. Onde o literal não aparece no arquivo, a descrição diz "uso não localizado" (❓).
- **§2, última coluna:** 6 linhas corrigidas contra o código (ver §3).
- **Segunda amostra** das descrições do Gemini, nas seções que ele manteve (ver §2).
- **Aprovação:** `--marcar` no inventário, índice (I-17 a I-20, D-23, B-18, R-12 e o código sem uso), tabela de andamento do procedimento.

## 2. Verificações finais
| Checagem | Resultado |
|---|---|
| `checar_cobertura.py --sem-const` | ✅ 517 itens, 0 faltando, 0 frases-padrão, 0 marcadores |
| `checar_citacoes.py --prova` | ✅ 959 citações, 0 divergências (inclui descrição × tipo e membro sem descrição) |
| 1ª amostra (1 em 25, 18 membros, Revisão 01) | 11 certas, 5 incompletas, 2 erradas |
| 2ª amostra (1 em 16 fora das seções reescritas, 22 membros) | 16 certas, 4 incompletas, 2 enganosas: `BotItemTaker.NextRefreshTime` ("escanear itens no cenário", mas percorre só `ThrownItems`) e `BotGiftData.IsGood` (acrescentava um "não hostil" que o código não tem). Todas corrigidas, junto com as incompletas |
| Erro estimado do Gemini nas seções que ele manteve | cerca de 10% (limite do briefing: 20%) |

## 3. Valores da §2 (última coluna) que estavam errados
- `BotGiftData`: compassa a cada **2 s** (`BotGiftData.cs:92`), não 60 s.
- `BotGoToPointData`: o recálculo do caminho espera **3 s, ou 20 s** quando o destino andou mais de 3 m (`BotGoToPointData.cs:77`). O "0,1 s" do Gemini é só um reset (`BotGoToPointData.cs:49`).
- `BotPeaceLook` e `BotPeaceHardAim`: `AimEndTime` usa `GreateRandom(3f)` e `GreateRandom(7f)`, não "+7 s" nos dois.
- `BotPlayerFollowData`: ordem de ir ao ponto e sprint a cada **4 s**; o "5,5 s" não existe.
- `BotLeaveData`: a distância é de jogadores **neutros**, não "inimigos"; checa a cada 10 s. **Erro meu, achado na 2ª amostra:** eu tinha posto "300 m", mas o `Activate` troca esse padrão pelo valor da zona (`DistToCanLeave = leaveDist;`, `BotLeaveData.cs:45`).
- `BotFollower`, `BotPlanDropItem`, `BotPriorityAxeTarget`: já corrigidos na Revisão 01.

## 4. Errata do revisor (a mais importante)
**Eu afirmei, e o Gemini também, que o `BotPersonalStats` ficava inerte e podia ser descartado.** Isso estava errado pela metade, e só apareceu quando li a classe inteira para reescrever as descrições:
- ✅ A **telemetria** realmente não roda no jogo normal: `IsEnable` é sempre falso.
- ✅ Mas `ShootToTarget` (`BotPersonalStats.cs:196`) **não tem essa trava**: a cada tiro soma o total por alvo em `targetStats` (`value.AddDistShot(magnitude);`, `BotPersonalStats.cs:204`).
- ✅ A mira lê esse total (`BotAimingClass.cs:646`) e, enquanto ele é menor que o limite, aplica o desvio de tiro ruim `BAD_SHOOTS_OFFSET` (`BotAimingClass.cs:696-699`). O N04b já descrevia isso; faltava ligar com a origem do contador.
- 🔶 Um Cortex que descarte o `BotPersonalStats` precisa **substituir o contador de tiros por alvo**, senão perde os primeiros tiros ruins. Correções feitas na §1 (achado 2), na §2, na §4 (pergunta 3), na §6.3 e na descrição do tipo.
- O `MarkAsAggressor` que o `ShootToTarget` chama tem corpo vazio (`PlayerLoyaltyData.cs:85`); não muda nada.

## 5. Achados do N12 (já no [índice](91-indice-achados.md))
I-17 (lista estática que retém o `BotOwner`, candidato ao OOM do headless), I-18 e I-19 (inscrições sem remoção em `BotFollower` e `BotPlayerFollowData`), I-20 (fechado: `DeadBodyData` e `BotItemTaker` não vazam), D-23 (custos do loot vanilla), B-18 (sprint oscilante, 🔶), R-12 (tiros ruins dependem do contador do `BotPersonalStats`) e o código sem uso.

## 6. O que não foi provado
- ❓ Peso, em memória, de cada bot retido na lista estática (sugestão: contar `GClass628.List_0` no headless depois de várias raids).
- ❓ Duração real da retenção em `BotFollower` e `BotPlayerFollowData` (depende de quando o `Player` do chefe e o `BotsClass` são destruídos).
- ❓ Uso das 4 constantes do `BotLootOpener` e de 3 do `BotGiftData` (não aparecem como literal nos arquivos).
- ❓ Como `BotBoss` e `AIBossPlayer` tratam os seguidores quando o chefe morre (não lidos).
- ❓ O sprint oscilante em jogo.

## 7. Veredito
Aprovado. Os dois scripts passam, o erro estimado nas seções mantidas está em torno de 10%, e o achado que mais pesa (a lista estática) e a correção do `BotPersonalStats` estão provados no código.
