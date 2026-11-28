---
title: SAIN — Divergências com a análise Gemini v1
date: 2026-11-04
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-04)
executor: Claude
---

# SAIN — Divergências com a análise Gemini v1

> Compara as 6 partes de [`_gemini-v1/SAIN`](../_gemini-v1/SAIN/) com a reanálise. A conferência foi por amostra das afirmações checáveis, não linha a linha.

## Resumo

A análise do Gemini descreve bem a **estrutura** do SAIN: frequências, constantes e fórmulas conferidas batem. O problema é que ela lê o que o código **parece** fazer e descreve como funcionando sistemas que estão desligados, invertidos ou nunca são chamados. Por isso, ela não explica a passividade, que era a pergunta principal.

## 1. Fonte analisada

| Gemini v1 | Reanálise |
|---|---|
| `mods/SAIN/modded` (182 citações), que difere do original em 66 arquivos `.cs` | `mods/SAIN/original` 4.4.3 como referência, com o `modded-multithread` como delta |

## 2. Erros factuais

| # | Parte | Gemini v1 disse | O código mostra | Ref |
|---|---|---|---|---|
| E1 | 2 §6.2 | O ensurdecimento por tiro funciona e permite flanquear sob o barulho | Lógica invertida em `IsBotDeafened` (`SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:29`): o primeiro teste depois do tiro desliga o efeito | S05 |
| E2 | 6 §6.2 | Teleporte com "cerca" de 100 m e 125 m protege a imersão | A corrotina de destravamento está comentada e só faz `yield return null` (S08 §7.2). O teleporte nunca roda | S08 |
| E3 | 6 §3 e 3 §4.5 | Cirurgia com 4 garantias, aborto a 0 ms e `RestoreFullHealth` aos 30 s | `AreaClearForSurgery` nunca é escrito (`SAIN/Classes/Bot/Medical/BotSurgery.cs:34`), então esse ramo não acontece. A cura grátis real vem do `Stop` da ação | S12 §2.2 |
| E4 | 1 §8.1 | O limite de IA reduz raios, caminhos e busca de cobertura, e suspende bots longe | `SAINAILimit` só calcula a faixa e reduz alcance de visão e audição (`SAIN/Classes/Bot/SAINAILimit.cs:26`). Nenhuma peça deixa de rodar | S02 §6.4 |
| E5 | 4 §2.2 | `shallShiftCover` age depois de 3 s sem contato | `ShiftCoverChangeDecisionTime` = 6 s (`SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs:13`) e `ShiftCoverTimeSinceSeen` = 30 s (`SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs:17`) | S14a |
| E6 | 6 §4.4 | `InvertDoors` força a folha a abrir para a frente | Opção sem efeito | S14a §7 |
| E7 | 5 §2.3 | O poder do bot vem do jogo, somando proteção e arma | O SAIN substitui a conta do jogo por uma própria, para todos os jogadores: `ReCalcPowerOfEquipment` (`SAIN/Classes/Player/Equipment/EquipmentClass.cs:73`) | S14a §1 |

## 3. Omissões que importam

| # | O que faltou | Ref |
|---|---|---|
| O1 | **Não existe decisão de avançar:** `shallMoveToEngage` nunca é chamada (`SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:408`) | S09 §4 |
| O2 | Das decisões listadas, `RunAway`, `CreepOnEnemy` e `AvoidGrenade` nunca são produzidas | S09, errata do S03 |
| O3 | Só uma das quatro agressividades funciona; `GlobalAggression` (`SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:61`) é uma das mortas | S14 |
| O4 | 24 opções globais sem efeito, mais a fala de grupo inteira | S14a §7 |
| O5 | O alvo do jogo é apagado depois de 2 minutos de raid | S09 |
| O6 | A pontuação de tiros na cobertura vem 40 a 120, não 1 a 3, e um tiro médio já "descobre" a cobertura | S07 |
| O7 | Folhagem bloqueia a visão por completo, e o bot dentro da moita fica cego | Errata do S04 |
| O8 | Bots vanilla ficam surdos e os do SAIN têm duas audições ao mesmo tempo | S05 |
| O9 | 16 cérebros sem camada do SAIN | S01 |
| O10 | Tudo que é do fork: LOD e esquecimento aos 20 s | S02, S11 |

## 4. O que estava certo

| Afirmação | Conferido em |
|---|---|
| Visão a 30 Hz | `VISION_JOB_INTERVAL` (`SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:20`) |
| Defeito de digitação do `weaponDist` | `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:163` |
| Modificador de dificuldade 0,5 / 1 / 1,5 / 1,75 | `DifficultyModifier` (`SAIN/Classes/Bot/Info/BotProfile.cs:30`) |
| Recuar sem bala ou recarregando | `Retreat` (`SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:51`) |
| Fórmula do tempo de busca | `AggressionMultiplier` (`SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:73`) |
| Patch que tira regeneração e analgésico dos chefes | `BotOwnerActivatePatch` (`SAIN/Patches/GenericPatches.cs:246`) |
| Mochila: largar e pegar desligados | S12 §5 |

## 5. Como usar a análise antiga

Serve como mapa de arquivos e lista de constantes. Não serve para dizer o que **acontece** em jogo: qualquer afirmação de que um sistema funciona precisa de prova de que ele é chamado.
