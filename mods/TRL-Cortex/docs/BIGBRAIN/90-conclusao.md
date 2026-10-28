---
title: BigBrain — Conclusão de dependência
mod: DrakiaXYZ-BigBrain 1.4.0
date: 2026-10-27
authors: [Saraiva, Claude]
status: aprovado
executor: Claude
---

# BigBrain — Conclusão de dependência

> Fecha a análise do BigBrain. Detalhes e evidências em [`01-bloco-api-publica.md`](01-bloco-api-publica.md) e [`02-bloco-integracao-eft.md`](02-bloco-integracao-eft.md). Inventário 100% coberto em [`00-inventario.md`](00-inventario.md).

## Decisão: **manter o BigBrain como dependência, usado no mínimo (opção C)**

O TRL-Cortex registra **uma única camada "hospedeira" por cérebro** no BigBrain. Dentro dela roda o **gestor próprio do Cortex** (coordenação de esquadrão, time-slicing, LOD, máquina de estados, tokens). As camadas vanilla de combate são removidas uma vez no boot via `RemoveLayers`.

### Por quê
1. O custo extra do BigBrain é de **microssegundos por bot por frame** (Bloco 02 §3.1). O custo real do cérebro é o **pipeline da BSG atualizar todos os bots em todo frame, sem LOD** (Bloco 02 §1.1) mais os `IsActive()` de cada mod (§1.3). Um gestor próprio no mesmo pipeline não muda isso.
2. **O BigBrain continua instalado de qualquer forma.** No modpack do usuário (`E:\Tarkov Red Line\BepInEx\plugins`, conferido em 2026-10-27), dependem dele: SAIN e ORBIT (serão substituídos), **UNTAR** (`tacticaltoaster-untargohome`, que o Cortex quer suportar), **MoreBotsAPI** e o próprio **TRL-ImmersiveCombatMedicine** (camada `TraumaDownedLayer`, prioridade 90 — `mods/TRL-ImmersiveCombatMedicine/modded-V1/Patches/Trauma/TraumaBotFall.cs:90-91`). O LootingBots **não** está instalado hoje.
3. Os patches de update do BigBrain **substituem** os métodos originais da BSG (Bloco 02 §3.1/§3.2). Um gestor próprio patchearia os mesmos métodos, e os dois brigariam. Evitar isso exigiria manter um fork do BigBrain.
4. Os problemas do BigBrain (P1–P5 do Bloco 02 §6) são contornáveis do lado do Cortex.

### Obrigações do Cortex decorrentes (entram na spec técnica)
| # | Obrigação | Origem |
|---|---|---|
| O1 | A camada hospedeira tem `IsActive()` **O(1)**: só lê o estado já calculado pelo gestor. | Bloco 02 §1.3 |
| O2 | Prioridade exclusiva (sem empate com nenhum mod). **Atenção:** o ICM usa 90 para segurar o bot caído; o Cortex deve ficar **abaixo** dele, para o ciclo de trauma prevalecer, ou integrar via interop. Valor final na spec, depois do levantamento de prioridades de SAIN, UNTAR e vanilla. | Bloco 02 §3.3, P6; ICM `TraumaBotFall.cs:90-91` |
| O3 | Poucas lógicas reutilizáveis; `Action`/`ActionData` pré-alocados por bot. | Bloco 01 C6; Bloco 02 §2.3 |
| O4 | Lógicas com `Start`/`Stop` **idempotentes**, sem depender deles para estado crítico. | Bloco 02 P4 |
| O5 | Registro próprio de bots + `OnPlayerDeadOrUnspawn` para liberar estado (o BigBrain não avisa a morte). | Bloco 02 P3 |
| O6 | Correção do vazamento `ExcludedLayers` (limpar entradas de bots mortos no fim da raid ou na morte) e proposta da correção ao autor (DrakiaXYZ). **Medir o vazamento antes.** | Bloco 02 P1/P2 |
| O7 | `try/catch` com log limitado por taxa dentro da hospedeira (a BSG engole exceções do cérebro). | Bloco 02 §1.1, P8 |
| O8 | Nada de `GetActiveLayer`/`IsCustomLayerActive`/`*ReadOnly` no loop. | Bloco 01 C5 |
| O9 | Checagem de versão do EFT e localização de campos ofuscados por tipo. | Bloco 01 C7, §5 |
| O10 | Registrar tudo no boot (`AddCustomLayer` não é retroativo nem tem desfazer); ligar/desligar pelo `IsActive()`. | Bloco 01 C3 |

### O que reabriria a decisão
- Se a medição mostrar que o pipeline da BSG precisa ser **pulado** para bots distantes, o Cortex intercepta **antes** dele (`AICoreControllerClass.Update` / `BotsClass.UpdateByUnity`). Isso fica acima do BigBrain e é compatível com a opção C.
- Se UNTAR, MoreBotsAPI e ICM deixarem de depender do BigBrain, ou forem substituídos, um gestor próprio sem BigBrain volta a ser discutível.

## Decisão separada, em aberto: loot embutido ou via LootingBots
Não depende do BigBrain (ver acima). Será decidida **depois da análise do LootingBots**, pelos critérios: custo por frame, o que a interop permite controlar, tempo de resposta ao cancelamento e qualidade do código de inventário. Até lá, a arquitetura prevê uma interface interna de loot (`ICortexLootProvider`, nome provisório) com adaptador para o LootingBots e possibilidade de implementação nativa.

## Pendências levadas adiante
- **EFT núcleo:** `ShortName()` e camadas (nome, ID, prioridade) de cada cérebro; decisões vanilla com `Data` não nulo (P5); camadas vanilla com `Dispose()`; custo do `BotOwner.UpdateManual`; `AICoreControllerClass.HashSet_1` (Bloco 02 §9).
- **SAIN:** quantas camadas vanilla remove; possível perda de regra com sobreposição cruzada entre mods (Bloco 01 C8); prioridades usadas.
- **Medição:** tamanho real do vazamento P1 por raid (`spt-memory-leak-analysis`).
