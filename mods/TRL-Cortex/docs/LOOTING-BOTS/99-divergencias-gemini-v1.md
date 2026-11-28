---
title: LootingBots — Divergências com a análise Gemini v1
date: 2026-11-04
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-04)
executor: Claude
---

# LootingBots — Divergências com a análise Gemini v1

> Compara [`_gemini-v1/LOOTING-BOTS/analise-mod-looting-bots.md`](../_gemini-v1/LOOTING-BOTS/analise-mod-looting-bots.md) com a reanálise.

## Resumo

A estrutura geral está certa, e o documento antigo é legível. Mas ele elogia sem conferir: chama o mod de "zero alloc" e diz que a ordenação é fatiada, e nenhum dos dois é verdade por inteiro. Além disso, deixou de fora os defeitos e o que há de mais útil no inventário, e propôs usar o LootingBots dentro do Cortex, o que hoje vai contra a decisão de código próprio.

## 1. Erros factuais

| # | Gemini v1 disse | O código mostra | Ref |
|---|---|---|---|
| E1 | Excelentes práticas contra alocação, "Zero-Alloc" | `IsBoss` cria lista nova por chamada (`LootingBots/Utilities/BotTypes.cs:146`), e isso roda a cada frame para quem não é PMC | L02 §5.1 |
| E2 | `Task.Yield` fatia o trabalho de ordenação | `Array.Sort` roda num frame só (`LootingBots/Components/LootFinder.cs:208`), entre duas pausas | L02 §4.1 |
| E3 | A 6 metros do alvo desliga o sprint | O valor é distância ao quadrado: `DistanceToLoot` (`LootingBots/Logic/LootingLogic.cs:57`) dá cerca de 2,4 m | L02 §6 |
| E4 | Decide armadura com `CurrentTorsoArmorClass` e `CurrentHeadArmorClass` | Essas propriedades não têm chamador. Quem decide é `GetArmorDifference` (`LootingBots/Components/LootingInventoryController.cs:988`) | L03 §4.2 |
| E5 | Os 3 PMCs correm para o mesmo corpo | A reserva impede: `IsLootInUse` (`LootingBots/Utilities/LootCache.cs:51`) | L02 §7 |
| E6 | O mod de servidor esvazia as bolsas no nascimento | Só com a opção desligada, e o padrão é ligada (`LootingBotsServerMod/Models/ConfigModel.cs:5`) | L01 §8 |
| E7 | `TryForceBotToScanLoot` faz varredura instantânea | Varre na próxima chance; o comando só agenda (`ForceBotToScanLoot`, `LootingBots/External.cs:16`) | L01 §5 |
| E8 | Cancelar o saque levanta a arma a 0 ms | O token cancela a tarefa, mas a transação pedida segue | L03 §5.2 |

## 2. Omissões que importam

| # | O que faltou | Ref |
|---|---|---|
| O1 | Trocar antes de transferir, a maior lição do mod | L03 §4.3 |
| O2 | Reconhecer plate carrier por slot de placa e testar bloqueio | L03 §4.3 |
| O3 | Esperas sem saída no inventário | L03 §5.2 |
| O4 | `GetItemPrice` do interop com tipo errado, e o próprio comando ficou fora da lista | L01 §5 |
| O5 | Desligar o limite de descarte para o jogo todo | L01 §8 |
| O6 | Desligar o saque do jogo para todos e mudar a troca de arma | L01 §6 |
| O7 | Bot parado durante a varredura e loot conhecido através da parede | L02 §3.2, §4.3 |
| O8 | Unidades misturadas, lista de ignorados sem limpeza e fila de prioridades sem descarte | L02 |
| O9 | Sucesso devolvido mesmo sem pegar nada | L03 §4.5 |
| O10 | Preço sem proteção para headless | L03 §6 |

## 3. Proposta que não vale mais

A seção 5 propõe usar o LootingBots como executor subordinado ao Cortex. Hoje o mod não está instalado, e a regra é código próprio. As ideias de token de saque, vigia e revezamento continuam boas como desenho do Cortex.

## 4. O que estava certo

| Afirmação | Conferido em |
|---|---|
| Prioridades 4, 5, 11 e 13 | `AddCustomLayer` (`LootingBots/LootingBots.cs:469`) |
| Condição de ativação da camada | `IsActive` (`LootingBots/LootingLayer.cs:33`) |
| Fichas de varredura | `ScanScheduler` (`LootingBots/Utilities/ScanScheduler.cs:3`) |
| Vetor de 3000 colisores por pool | `Rent` (`LootingBots/Components/LootFinder.cs:169`) |
| Tirar acessórios e largar carregadores | `StripWeaponAsync` (`LootingBots/Components/LootingInventoryController.cs:1180`) |
