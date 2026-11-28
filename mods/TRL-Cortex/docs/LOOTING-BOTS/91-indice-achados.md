---
title: LootingBots — Índice de achados
date: 2026-11-04
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-04)
---

# LootingBots — Índice de achados

> Uma linha por conclusão ou achado dos blocos aprovados, para consultar sem reler.
> - **Temas:** nas conclusões, foram marcados por script a partir do texto. Servem para busca, não como classificação fina.
> - Tudo aqui é **descoberta**: nenhum item vira backlog antes do fim da reanálise.

## Achados de maior peso

| # | Achado | Código | Bloco | Temas |
|---|---|---|---|---|
| A-01 | Trocar primeiro e transferir depois evita perda de item | `LootNestedItemsAsync` (`LootingBots/Components/LootingInventoryController.cs:1043`) | [L03](L03-inventario.md) | inventário, mods |
| A-02 | Colete blindado reconhecido por slot de placa | `IsArmoredRig` (`LootingBots/Utilities/EquipmentTypes.cs:203`) | [L03](L03-inventario.md) | inventário |
| A-03 | Teste de bloqueio de slot antes da troca | `HasBlockingItem` (`LootingBots/Utilities/LootUtils.cs:303`) | [L03](L03-inventario.md) | inventário |
| A-04 | Esperas sem saída podem prender a tarefa do bot | `TryRunNetworkTransactionWithTimeoutAsync` (`LootingBots/Components/LootingTransactionController.cs:372`) | [L03](L03-inventario.md) | inventário, defeito |
| A-05 | A rotina principal devolve sucesso mesmo sem pegar nada | `TryAddItemsToBotAsync` (`LootingBots/Components/LootingInventoryController.cs:310`) | [L03](L03-inventario.md) | inventário, defeito |
| A-06 | Lista nova por frame para quem não é PMC | `IsBoss` (`LootingBots/Utilities/BotTypes.cs:146`) | [L02](L02-decidir-procurar.md) | desempenho, defeito |
| A-07 | Unidades misturadas no teste de bot preso | `DistanceToLoot` (`LootingBots/Logic/LootingLogic.cs:229`) | [L02](L02-decidir-procurar.md) | defeito |
| A-08 | Ordenação da varredura num frame só | `Array.Sort` (`LootingBots/Components/LootFinder.cs:208`) | [L02](L02-decidir-procurar.md) | desempenho |
| A-09 | Fila de prioridades sem descarte, com caminho síncrono | `FindPrioritizedLoot` (`LootingBots/Components/LootFinder.cs:382`) | [L02](L02-decidir-procurar.md) | desempenho, defeito |
| A-10 | `GetItemPrice` do interop recebe o tipo errado | `GetItemPrice` (`LootingBots/LootingBotsInterop.cs:145`) | [L01](L01-entrada-integracao.md) | mods, defeito |
| A-11 | Mod de servidor desliga o limite de descarte para o jogo todo | `OnLoad` (`LootingBotsServerMod/PostDBLoad.cs:29`) | [L01](L01-entrada-integracao.md) | mods |
| A-12 | Saque do jogo desligado para todos os bots | `Transpile` (`LootingBots/Patches/LootDataHaveActionsPatch.cs:20`) | [L01](L01-entrada-integracao.md) | mods |
| A-13 | Preço sem proteção para headless | `UpdatePricesAsync` (`LootingBots/Components/ItemAppraiser.cs:20`) | [L03](L03-inventario.md) | Fika, defeito |

## Conclusões dos blocos

| # | Conclusão | Ação | Bloco | Temas |
|---|---|---|---|---|
| L1-C1 | Camada fina, de prioridade baixa, que cede ao combate sem testar nada. | **Aproveitar a lógica** com código próprio: o saque é uma tarefa de baixa prioridade do gestor do Cortex. | [L01 §10](L01-entrada-integracao.md) | tática |
| L1-C2 | Limites simples de custo: bots saqueando e varreduras simultâneas. | **Aproveitar a lógica**, ligada ao orçamento do agendador. | [L01 §10](L01-entrada-integracao.md) | desempenho |
| L1-C3 | Desliga o saque do jogo para todos os bots. | Decidir se o Cortex faz o mesmo, e só nos bots dele. | [L01 §10](L01-entrada-integracao.md) | geral |
| L1-C4 | Mudanças globais: troca de arma e limite de descarte. | Só nos bots do Cortex quando possível. O limite de descarte precisa de estudo próprio (S13-C1). | [L01 §10](L01-entrada-integracao.md) | desempenho, inventário, defeito |
| L1-C5 | Interop sem dependência, com defeito de tipo. | Oferecer o equivalente, com teste de assinatura. | [L01 §10](L01-entrada-integracao.md) | mods, defeito |
| L1-C6 | Limpeza por bot e por raid bem feita. | **Aproveitar a lógica** (SO9). | [L01 §10](L01-entrada-integracao.md) | memória |
| L1-C7 | Funções de mods ficam sem saque, porque a lista de tipos é fixa. | Decidir por capacidade do bot, não por lista de funções. | [L01 §10](L01-entrada-integracao.md) | geral |
| L2-C1 | Fichas limitam varreduras, com recuo em região vazia. | **Aproveitar a lógica** no agendador, com código próprio. | [L02 §10](L02-decidir-procurar.md) | desempenho |
| L2-C2 | Varredura dividida em frames, mas com ordenação e prioridades num frame só. | Dividir tudo, e usar índice de loot por região em vez de varrer por bot. | [L02 §10](L02-decidir-procurar.md) | desempenho, tática |
| L2-C3 | Varredura é estado do bot, que fica parado. | Procurar em segundo plano, sem parar o bot. | [L02 §10](L02-decidir-procurar.md) | desempenho, defeito |
| L2-C4 | Loot conhecido através da parede por padrão. | Ligar o saque à percepção: o bot só vai ao que viu, ouviu ou conhece. | [L02 §10](L02-decidir-procurar.md) | tática |
| L2-C5 | Prioridade para quem o bot matou e airdrop. | **Aproveitar a lógica**, com descarte do que ficou longe. | [L02 §10](L02-decidir-procurar.md) | tática |
| L2-C6 | Reserva de alvo entre bots. | **Aproveitar a lógica**, no nível do grupo. | [L02 §10](L02-decidir-procurar.md) | tática |
| L2-C7 | Cancelamento por token e `finally` que sempre limpa. | **Aproveitar a lógica**: toda tarefa longa do bot termina limpa. | [L02 §10](L02-decidir-procurar.md) | geral |
| L2-C8 | Lista nova por frame e unidades misturadas. | Evitar: nada de alocação no caminho quente, e unidade no nome do campo. | [L02 §10](L02-decidir-procurar.md) | desempenho, defeito |
| L2-C9 | Alvo sem rota ignorado para sempre. | Esquecer depois de um tempo, porque a rota pode abrir. | [L02 §10](L02-decidir-procurar.md) | defeito |
| L3-C1 | Trocar antes de transferir evita perda de item. | **Aproveitar a lógica** com código próprio. Vale também como correção do ORBIT. | [L03 §10](L03-inventario.md) | inventário, mods |
| L3-C2 | Reconhecer plate carrier por slot de placa e testar bloqueio de slot. | **Aproveitar a lógica**. | [L03 §10](L03-inventario.md) | inventário |
| L3-C3 | Esperas sem saída prendem a tarefa do bot. | Toda espera tem limite e token, com vigia que libera o bot. | [L03 §10](L03-inventario.md) | desempenho, defeito |
| L3-C4 | Sucesso mesmo sem pegar nada. | Devolver o resultado real, para a decisão seguinte saber o que aconteceu. | [L03 §10](L03-inventario.md) | defeito |
| L3-C5 | Preço depende do manual do jogo. | Fonte de preço que funcione em headless (ver ORBIT). | [L03 §10](L03-inventario.md) | inventário, Fika, mods |
| L3-C6 | Decisão de equipamento por armadura, tamanho e valor. | **Aproveitar a lógica**, somando o papel por arma (perguntas §5). | [L03 §10](L03-inventario.md) | tática, inventário |
| L3-C7 | Tempo de jogador simulado. | **Aproveitar a lógica**, ajustável por personalidade. | [L03 §10](L03-inventario.md) | tática |
| L3-C8 | Saque embutido ou por mod separado segue em aberto. | Decidir depois do ORBIT, com esta comparação. | [L03 §10](L03-inventario.md) | mods, defeito |
