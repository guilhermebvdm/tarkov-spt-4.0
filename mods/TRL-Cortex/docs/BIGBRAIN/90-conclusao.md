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
2. **O BigBrain continua instalado de qualquer forma.** No modpack do usuário (`E:\Tarkov Red Line\BepInEx\plugins`, conferido em 2026-10-27), dependem dele: SAIN e ORBIT (serão substituídos), **UNTAR** (`tacticaltoaster-untargohome`, que o Cortex quer suportar), **MoreBotsAPI** e o próprio **TRL-ImmersiveCombatMedicine** (camada `TraumaDownedLayer`, prioridade 90 — `mods/TRL-ImmersiveCombatMedicine/modded-V1/Patches/Trauma/TraumaBotFall.cs:90-91`; igual no `modded-V5`, versão 1.15.6, conferido em 2026-11-01). O LootingBots **não** está instalado hoje.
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

## Revisão de 2026-11-01 (ferramentas novas da reanálise do EFT)

Bateria aplicada aos blocos 01 e 02, com as fontes do BigBrain e do EFT juntas (os checadores agora aceitam várias fontes, em ordem de prioridade, porque `Utils.cs` existe nos dois):

| Teste | Resultado |
|---|---|
| Cobertura de membros (`checar_cobertura`) | 01 e 02: 0 itens sem cobertura, 0 frases-padrão, 0 marcadores. |
| Citações completas, identificadores e referências curtas | 136 referências curtas (73 + 63), todas apontando para linhas que existem; os 17 sinais restantes foram lidos um a um e são do formato (tabelas com várias linhas, identificador que descreve outro arquivo). `BigBrainHandler.cs` é do SAIN (citado de propósito) e `TraumaBotFall.cs`, do ICM. |
| Afirmações de maior peso | P1 (`ExcludedLayers` só tem `Add` em `BrainHelpers.cs:84` e `Remove` na restauração, `:142`), P2 (`CreateLogSource` por wrapper, `CustomLayerWrapper.cs:26`, logger só em código comentado), P3 (nenhum wrapper sobrescreve `Dispose`), P4 (`Start()` só quando a decisão muda, `BotAgentUpdatePatch.cs:52-56`) e P5 (cast em `CustomLogicWrapper.cs:20`, antes de gravar a decisão, `BotAgentUpdatePatch.cs:58-61`): **todos confirmados**. |
| Amostra aleatória | 12 afirmações dos blocos 01 e 02 conferidas no código, todas corretas. |
| Atualizações | P5 deixou de ser hipótese e ganhou a lista de camadas vanilla que entregam `Data` não nulo (linha P5+ do Bloco 02); o caminho do ICM ganhou a versão atual. |

**Pendências desta conclusão já respondidas pelo EFT núcleo:** `ShortName()` e camadas de cada cérebro → tabela [`00a`](../EFT-NUCLEO/00a-tabela-cerebros-camadas.md) (411 ocorrências, corrigida); decisões vanilla com `Data` não nulo → linha P5+ acima; `AICoreControllerClass.HashSet_1` → [I-01](../EFT-NUCLEO/91-indice-achados.md) (nunca esvaziado, percorrido todo frame); custo do `BotOwner.UpdateManual` → N03 e medição do BotMeter (`brain` 0,23–0,26 ms/frame no host). Camadas vanilla com `Dispose()` próprio: **34 das 113** (levantamento por `override void Dispose()` nos arquivos das camadas da tabela `00a`, 2026-11-01): `Class101`, `Class102`, `GClass46`, `GClass56`, `GClass58`, `GClass62`, `GClass66`, `GClass67`, `GClass77`, `GClass78`, `GClass80`, `GClass82`, `GClass87`, `GClass94`, `GClass104`, `GClass105`, `GClass110`, `GClass111`, `GClass112`, `GClass115`, `GClass116`, `GClass129`, `GClass130`, `GClass131`, `GClass144`, `GClass147`, `GClass151`, `GClass153`, `GClass154`, `GClass155`, `GClass163`, `GClass169`, `GClass170`, `GClass171` (camadas que herdam o `Dispose` de uma classe-mãe não entram na conta). **Continuam abertas** (dependem de mods ainda não analisados ou de medição): quantas camadas o SAIN remove e se há perda de regra com sobreposição cruzada (análises do SAIN e do QuestingBots), e o tamanho real do vazamento P1 por raid.

**Rodadas seguintes (2026-11-01, até passar limpo):**
- **Rodada 2:** uma marcação vencida no `99` (os `ShortName` `PMC`, `Assault` e `BossBully` existem; o Gemini acertou).
- **Rodada 3:** mais seis marcações que já tinham resposta:
  - IDs 9000+ sem colisão: `BotLogicDecision` tem 93 membros, de 0 a 92.
  - Lista de cérebros: tabela `00a`.
  - Frequência de `GetNextAction` e de `Update`.
  - Instância por bot, confirmada no Bloco 02.
  - `HashSet_1`: confirmado pelo I-01, e segura o grafo do bot morto até o fim da raid.
  - P5: deixou de ser hipótese.
  - Também respondida a pendência das camadas vanilla com `Dispose()` (34 de 113, lista acima).
- **Rodada 4:** citação deslocada em uma linha (`AICoreControllerClass.cs:27-49`) e três citações do índice do EFT que começavam numa chave (`BotMover.cs:555`, `BotMemoryClass.cs:614`, `BotWeaponManager.cs:399`). O índice e as conclusões não estavam na bateria; agora estão (`rodada_checagem.py` cobre 29 docs, incluindo os quatro do BigBrain com as duas fontes).
- **Rodada 5: limpa.** Nenhuma ocorrência nova contra a linha de base de 152 (todas lidas).

**O que continua aberto, e por quê:** depende de mods ainda não analisados (SAIN, QuestingBots, LootingBots) ou de medição em jogo (tamanho do vazamento P1 por raid).
