---
title: EFT núcleo — N11 e N12 — Briefing para o Gemini (catálogo dos demais subsistemas do bot)
date: 2026-10-29
authors: [Saraiva, Claude]
status: 🟢 Vivo
---

# Briefing N11 e N12 — Demais subsistemas do `BotOwner`

> Para: Gemini 3.8 Flash (Antigravity). Escrito por: Claude (maestro e revisor). Terceiro e quarto blocos de catálogo, no mesmo modelo do N09 e do N10 (ambos aprovados). **Faça um bloco por vez:** primeiro o N11; o N12 só quando o usuário pedir, depois da revisão do N11.
> As regras abaixo nasceram dos erros das rodadas anteriores. No N10, o catálogo membro a membro ficou ótimo; os erros estavam nas **respostas às perguntas**: temporizadores com valor e linha inventados, linhas caindo em chave `{`, nomes de decisão trocados. **Trate as respostas com o mesmo rigor do catálogo.**

## 1. Contexto (leia antes de tudo)
- **Projeto:** TRL-Cortex, IA de bots que vai substituir o SAIN no Escape From Tarkov (SPT 4.0), com **desempenho** como meta principal.
- **O que são estes subsistemas:** objetos que o `BotOwner` cria para cada bot (granada de luz, minas, chamar ajuda, comer e beber, loot de corpos, seguir o chefe…). **Não** são atualizados pelo `BotOwner.UpdateManual` (esses já foram cobertos nos blocos N04–N06). Eles rodam quando **um nó ou uma camada chama**. Por isso a pergunta central de cada um é: **quem chama, e com que frequência?**
- **Leituras obrigatórias, nesta ordem:**
  1. `mods/TRL-Cortex/docs/procedimento-reanalise-mods.md`: §5 (fluxo) e **§6 (formato obrigatório)**.
  2. `mods/TRL-Cortex/docs/EFT-NUCLEO/N03-ciclo-de-vida.md`: §2.2 (matriz de ciclo de vida dos subsistemas: onde cada um é criado, ativado e descartado) e C5 (o `Dispose` do bot retorna cedo se ele está `PreActive`).
  3. `mods/TRL-Cortex/docs/EFT-NUCLEO/N10-nos.md`: **modelo de formato aprovado**, e a tabela §3 (decisão → nó), que diz qual decisão roda cada nó.
  4. `mods/TRL-Cortex/docs/EFT-NUCLEO/91-indice-achados.md`: o que já se sabe (não repita como novidade).

## 2. Escopo e saídas
| Bloco | Arquivos | Linhas | Inventário | Saída (único arquivo que você escreve) |
|---|---|---|---|---|
| **N11 — combate e reações** | `N11-lista-arquivos.txt` (27) | ~3,8 mil | `N11-inventario-membros.md` (33 tipos, 420 itens) | `N11-subsistemas-combate.md` |
| **N12 — paz, itens e grupo** | `N12-lista-arquivos.txt` (26) | ~4,2 mil | `N12-inventario-membros.md` (35 tipos, 517 itens) | `N12-subsistemas-paz-itens-grupo.md` |

Todos em `mods/TRL-Cortex/docs/EFT-NUCLEO/`; o código em `references/eft-decompiled/Assembly-CSharp/`.
- **Escreva somente o arquivo de saída do bloco da vez.** Não crie, edite, mova nem apague nenhum outro arquivo do repositório (nem de outros mods). Erro em outro doc: **relate** no seu doc. Scripts temporários ficam fora do repositório. Sem commit.

## 3. Estrutura obrigatória do doc
```
---
title: EFT núcleo — N11 — Subsistemas de combate e reações   (ou N12 — Subsistemas de paz, itens e grupo)
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: <data>
authors: [Saraiva, Gemini]
status: rascunho-gemini
executor: Gemini
---
```
1. **Resumo em linguagem simples** e os 3 a 5 achados mais relevantes para o Cortex.
2. **Tabela "quem chama"** (a única tabela permitida além da autoconferência): subsistema | método de entrada | quem chama (nó, camada ou outro subsistema, com `arquivo:linha` da chamada) | frequência (todo frame enquanto a decisão X vale, a cada N s, uma vez, sem chamador). Use `bash scripts/il-index.sh callers '<Tipo>::<método>' --asm eft`.
3. **Uma seção por tipo**, título **exatamente** `## `<Tipo>` — <alias do comentário da linha 1>` (o script de cobertura depende disso). Tipos aninhados: `### `ClassNNN`` dentro da seção do pai. Dentro de cada seção:
   - **Criação e descarte:** onde o `BotOwner` cria, ativa e descarta (linha), conferindo com a matriz do N03 §2.2.
   - **Estado:** cada campo, quem lê e escreve (`il-index field`).
   - **Métodos:** cada um por extenso, com o que faz, linha, **quem chama** e custo (laço, raio, caminho, alocação, `LINQ`, `string`).
   - **Eventos:** toda inscrição (`+=`/`Delegate.Combine`) com a desinscrição correspondente e a linha das duas, ou "não há desinscrição", e **em que objeto** é o evento (do próprio bot, de outro jogador, global).
   - **Para o Cortex:** uma linha (relevante / ignorável / risco), com o porquê.
4. **Respostas às perguntas da §5.**
5. **Divergências** com os docs do repositório (só relatar; nada de "documentação da comunidade").
6. **Hipóteses abertas** (`⚠️ HIPÓTESE`).
7. **Autoconferência** (§6, regra 6).
8. **Checklist de cobertura:** a saída completa do script.

## 4. Regras de formato
1. **Toda afirmação com `arquivo:linha`**, conferida no arquivo. Faixa nunca maior que o arquivo.
2. **Cada membro por extenso.** Proibido "`Float_1`…`Float_9`", "demais campos".
3. **Descrições em lista (`-`), não em tabela.**
4. `⚠️ HIPÓTESE` para suposição; `⚠️ ESTIMATIVA` para número de desempenho.
5. Campo é campo, método é método (confira no inventário).
6. "Não entendi: <o quê>" em vez de inventar.

## 5. Perguntas que cada bloco precisa responder
### N11 (combate e reações)
1. **Frequência:** para cada subsistema, quem chama e com que frequência. Confira em especial: `BotBewarePlantedMine.Update` ← `GClass200.method_1` (classe-mãe dos nós de movimento: roda **todo frame em todo nó de movimento**? O que faz por frame?); `BotFriendlyTilt.ManualUpdate` ← `GClass262`; `BotSecondWeaponData.ManualUpdate` ← `GClass271`; `BotTurnAwayLight.Update` ← `GClass288`; `BotMinesData.ManualUpdate` ← `GClass122.EndPlantMine`; `BotNeutralsCheskData.ManualUpdate` (sem chamador no il-index: confirme).
2. **Eventos de outros objetos** (risco de prender bot morto): `BotCalledData` (`:140-143` no grupo do **chamador**; `-=` em `:179-183` só em alguns caminhos?); `BotFriendlyTilt` (`OnPlayerDeadOrUnspawn` de outro jogador, `:67`/`:176`); `BotSuppressStationary` (`-= BeingHitAction` em `:77`: **onde está o `+=`?**); `BotNeutralsCheskData` (`:57-76`); `BotReceiver` (4 eventos **globais** do `BotEventHandler`, `:64-67`/`:317-320`: o `Dispose` roda se o bot morre `PreActive`? Ver N03 C5).
3. **Estáticos** em `BotMinesData`, `LookData`, `BotReceiver`: o que guardam, se crescem na raid.
4. **`BotNavMeshCutterController`** (recorte do NavMesh): o que recorta, quando, e se tem relação com o recorte das portas (`NavMeshDoorLink`, índice P-04). Só relate com linha; não tente explicar o bug das portas.
5. **`BotAttackManager.TryPointGetting`** e **`BotAssaultDangerArea`** (pendência do N07a): o que fazem e quem chama.
6. **`LookData`** e **`DecisionQueue`**: o que são, quem usa, e se `DecisionQueue` é uma fila de decisões viva ou código morto.

### N12 (paz, itens e grupo)
1. **Frequência:** `BotDeadBodyWork.ManualUpdate` ← `GClass202`; `BotItemTaker.ManualUpdate` ← `GClass265`/`GClass292`; `BotPeaceLook.ManualUpdate` ← `GClass268`; e os demais `ManualUpdate`/`Update` (`BotEatDrinkData`, `BotHealAnotherTarget`, `BotHealingBySomebody`, `BotMagazineChecker`, `BotPeaceHardAim`, `BotPlanDropItem`, `BotPriorityAxeTarget`, `BotFollower.Update`).
2. **Eventos de outros objetos:** `BotFollower.cs:171` (`OnPlayerDead` do **chefe**: existe `-=`?); `DeadBodyData.cs:20` (`OnTriggerPressed`: existe `-=`?); `BotPlayerFollowData.cs:129-132` (eventos do jogador seguido e `BotsController.Bots.OnPlayerRemove`: todos têm `-=`?); `BotItemTaker.cs:155-156`/`:459-460` (`Delegate.Remove` com instância nova: remove de fato?).
3. **`BotPersonalStats`:** o que guarda e quem lê. **Atenção:** relate se ele lê ou escreve `EftStats`, `LastAggressor`, abates ou dano: o placar de fim de raid, as dogtags e as quests dependem disso e **não podem ser tocados** pelo Cortex (índice I-02).
4. **Estáticos** em `BotDeadBodyWork`, `BotFollower`, `BotPersonalStats`, `BotPlanDropItem`, `BotRandomPlanItemDropper`.
5. **Loot:** `BotDeadBodyWork`, `BotItemTaker` e `BotLootOpener`: o que o bot vanilla faz com corpos e itens, e com que custo. Isso vai ser comparado com o LootingBots.
6. **Seguir o chefe:** `BotFollower` e `BotPlayerFollowData`: como o seguidor escolhe a posição e o que acontece quando o chefe morre.

## 6. Regras de trabalho (lições do N09 e do N10)
1. **Lotes de 10 tipos**, na ordem da lista. Termine um lote (ler, escrever, rodar o script de cobertura) antes do próximo.
2. **Prova no texto para o alto impacto:** toda afirmação sobre frequência, evento (`+=`/`-=`), estático, temporizador, laço, raio, caminho ou custo cita a **linha de código exata** entre crases, junto com `arquivo:linha`, **copiada do resultado do `il-index source`**.
3. **Temporizador: copie o valor do código.** No N10, três respostas tinham `Time.time + 1f`, `+ 10f` e `+ 0.5f` que não existiam. Antes de escrever "a cada N s", rode `grep -n "Time.time +" <arquivo>` e cite a linha que aparecer.
4. **Linha citada tem de conter o que você diz.** Se a linha é `{`, `}` ou vazia, está errada. Antes de entregar, reabra cada linha citada nas **respostas** (§5), não só no catálogo.
5. **Nome de decisão:** sempre pela tabela §3 do `N10-nos.md`. Classe fora da lista só aparece como "classe-mãe de X" ou "chamador".
6. **Autoconferência** (seção própria, em tabela): todos os `ManualUpdate`/`Update`/`Dispose`, todas as inscrições em evento e todos os estáticos do bloco, cada um com "conferido" e a linha de código copiada.
7. **Palavras proibidas** nas descrições: "sob demanda", "baixo", "lógica interna", "auxiliar", "suporte", "gatilho interno", "reconferido e corrigido".
8. **Proibido gerar descrições por script ou modelo de frase.** Script só monta títulos e esqueleto.
9. Sem contexto ou tokens: pare no fim do lote, rode o script e entregue o parcial, dizendo onde parou.

## 7. Ferramentas
Da raiz do repositório (`d:/Projetos/GITHUB TARKOV/tarkov-spt-4.0`):
- `bash scripts/il-index.sh source '<Tipo>::<membro>'`: o trecho do código com `arquivo:linha`.
- `bash scripts/il-index.sh callers '<Tipo>::<método>' --asm eft`: quem chama (frequência).
- `bash scripts/il-index.sh field '<Tipo>::<campo>' --asm eft`: quem lê e escreve.
- `bash scripts/il-index.sh events '<Tipo>::<Evento>' --asm eft`: inscrições.
- Manual: `scripts/il-index/README.md`.
- **Cobertura (a cada lote e antes de entregar; 0 faltando e 0 frases-padrão):**
  - N11: `python -I mods/TRL-Cortex/scripts/checar_cobertura.py mods/TRL-Cortex/docs/EFT-NUCLEO/N11-subsistemas-combate.md mods/TRL-Cortex/docs/EFT-NUCLEO/N11-inventario-membros.md N11 --sem-const`
  - N12: `python -I mods/TRL-Cortex/scripts/checar_cobertura.py mods/TRL-Cortex/docs/EFT-NUCLEO/N12-subsistemas-paz-itens-grupo.md mods/TRL-Cortex/docs/EFT-NUCLEO/N12-inventario-membros.md N12 --sem-const`
  - **Não use `--marcar`.**
- **Citações (a cada lote e antes de entregar; meta: 0 divergências):** `python -I mods/TRL-Cortex/scripts/checar_citacoes.py <doc>`. Confere cada `Arquivo.cs:N` contra o código: assinatura e trecho citados têm de estar na linha; nome citado tem de estar na linha ou ser o método que contém a linha; linha vazia, `{`, `}` ou atributo é erro. Divergência que você considera falso alarme: justifique uma a uma na entrega.

## 8. Entrega
1. Resumo de 5 a 10 linhas dos achados.
2. Saída completa do script de cobertura **e do `checar_citacoes.py`**.
3. `git status --short` da **árvore inteira**.
4. Dúvidas e hipóteses abertas.

## 9. Como será revisado
- Cobertura mecânica, `git status` da árvore inteira e **conferência automática de todas as citações** `membro (arquivo:linha)`.
- **100%** das respostas da §5 conferidas no código, linha por linha.
- Amostra de 1 em 5 das descrições do catálogo.
- Mais de ~20% de erro na amostra, valor de temporizador inventado ou escrita fora do arquivo de saída → **o bloco volta**.

## 10. Fluxo atual (N12 em diante; o N11 foi aprovado assim)
Divisão do trabalho: **o Gemini faz o volume**, os scripts conferem, **o Claude confere os achados** e escreve as §1 e §4. O esqueleto já está gravado no arquivo de saída (`N12-subsistemas-paz-itens-grupo.md`, 618 marcadores ✍️). Ele traz, copiado do código e do il-index:
- cada tipo, cada membro com a declaração real, os chamadores de cada método, quem cria o tipo e os "Fatos copiados" (temporizadores, eventos, laços, física e navegação, alocações);
- a tabela da §2 "quem chama", já gerada.

**O que você faz:** substituir **cada** `✍️ DESCREVER…` por texto em português.
1. **Apelido do tipo** (no título): 2 a 5 palavras.
2. **Descrição do tipo:** 2 a 4 frases sobre o que o código faz.
3. **Cada membro:** o que ele é e faz. **Descreva o que o código faz agora, não o que o nome sugere.** No N11, `PlacedMinesInfo` guardava os pontos **ainda não** minados, e `method_0` ordenava por `Priority`, não por distância. Leia o método inteiro antes de escrever.
4. **Prova obrigatória:** todo método com corpo de 6 linhas ou mais leva, na descrição, ao menos um trecho de código copiado no formato `` `trecho` (`Arquivo.cs:N`) ``. O script `--prova` lista quais são (146 no N12).
5. **Última coluna da §2** ("Frequência real e trava interna"): para cada tipo, diga com que frequência ele roda de fato e qual trava ele tem, citando a linha (os temporizadores já estão nos "Fatos copiados"). Tipo marcado "só ciclo de vida" que entra por evento: diga qual evento, com a linha do `+=`.
6. **§6 Achados candidatos e hipóteses:** responda **aqui** as 6 perguntas do N12 (§5 deste briefing), uma por item, e acrescente o que mais achar. Formato de cada item:
   - afirmação;
   - trecho(s) de código com `Arquivo.cs:N`;
   - saída do `il-index` que sustenta (colada);
   - o que falta para confirmar, marcando ⚠️ HIPÓTESE se não estiver provado.

   Padrões que renderam achados no N11, para procurar:
   - método sem chamador;
   - `-=` sem nenhum `+=` no jogo;
   - alocação ou física dentro de método chamado por nó (roda a cada frame);
   - limpeza que espera `OnBotStateChange` com `Disposed` (nunca chega: `BotOwner.cs:723` zera o evento antes de `:729`);
   - temporizador que é pulado por alguma condição;
   - campo cujo nome engana.
7. **§5 Divergências:** só com os docs do repositório (`mods/TRL-Cortex/docs/`); se não houver, "nenhuma".

**O que você NÃO faz:**
- Não edite nada que não seja marcador ✍️ (títulos exceto o apelido, linhas de membro até o `—`, chamadores, "Fatos copiados", colunas geradas da §2, cabeçalho).
- Não escreva as §1 e §4. Não crie seção de autoconferência.
- Não afirme nada sobre vazamento, frequência ou defeito sem a prova do item 6.

**Antes de entregar, os três precisam passar:**
- `python -I mods/TRL-Cortex/scripts/checar_cobertura.py mods/TRL-Cortex/docs/EFT-NUCLEO/N12-subsistemas-paz-itens-grupo.md mods/TRL-Cortex/docs/EFT-NUCLEO/N12-inventario-membros.md N12 --sem-const` → 0 faltando, 0 frases-padrão, **0 marcadores ✍️**.
- `python -I mods/TRL-Cortex/scripts/checar_citacoes.py mods/TRL-Cortex/docs/EFT-NUCLEO/N12-subsistemas-paz-itens-grupo.md --prova` → **0 divergências** (inclui as `[sem-prova]`).
- `git status --short` da árvore inteira → só o doc do N12 alterado.

**Entrega:**
- resumo de 5 a 10 linhas;
- a saída completa dos dois scripts;
- o `git status`;
- dúvidas abertas.

Sem contexto ou tokens: pare no fim de um tipo, rode os scripts e entregue o parcial, dizendo onde parou.

## 11. Correção 01 do N12 (pedida na [Revisão 01](N12-subsistemas-paz-itens-grupo.review.md))
> **Cancelada (2026-10-29):** o usuário dispensou o Gemini e o revisor fez a correção e a finalização do N12 ([Revisão 02](N12-subsistemas-paz-itens-grupo.review-02.md)). Mantida só como registro do que foi pedido.
Corrija **somente** `N12-subsistemas-paz-itens-grupo.md`, e **somente** as partes abaixo. Leia a Revisão 01 inteira antes. **Não toque nas §1, §2, §4 e §6**: foram reescritas pelo revisor.

1. **`BotPersonalStats`: refaça as descrições de todos os campos e métodos** (a seção do tipo `BotPersonalStats` no catálogo). As atuais estão **deslocadas**: o campo `LifeTime`, que é `float`, aparece como "Dicionário mapeando IDs"; `Owner` aparece como "Evento…". Abra `BotPersonalStats.cs` e descreva **campo a campo, na ordem da linha**, olhando o tipo e o uso. Já corrigidos pelo revisor (não mexa): a descrição do tipo, `IsEnable_1` e `Init`. Fatos que o revisor provou, para não contradizer: `IsEnable` é sempre falso no jogo normal; `Init` registra o objeto na lista estática `GClass628.List_0`.
2. **`BotPlanDropItem` e `Class266`:** `PeriodGo` está descrito como "Construtor…" e `Class266.method_0` como "Timestamp…". Releia a seção inteira e corrija qualquer descrição que esteja no membro errado.
3. **As 27 constantes (`public const …`) ficaram sem descrição.** Para cada uma, escreva depois do `` ` `` de fechamento a descrição no formato ` — <o que é, em uma frase, com a unidade (m, m², s)>`. **Não apague o ` — `.** Copie o valor da declaração; se for distância quadrática, diga "distância quadrática de X m".
4. **Descreva o que o código faz, não o que o nome sugere.** Um campo `float` não é "dicionário"; um `bool` não é "timestamp". O `--prova` agora reprova descrição de tipo incompatível.

**Antes de entregar, os dois precisam dar zero:**
- `python -I mods/TRL-Cortex/scripts/checar_cobertura.py mods/TRL-Cortex/docs/EFT-NUCLEO/N12-subsistemas-paz-itens-grupo.md mods/TRL-Cortex/docs/EFT-NUCLEO/N12-inventario-membros.md N12 --sem-const`
- `python -I mods/TRL-Cortex/scripts/checar_citacoes.py mods/TRL-Cortex/docs/EFT-NUCLEO/N12-subsistemas-paz-itens-grupo.md --prova` → hoje acusa 35 (8 `descricao-tipo` e 27 `sem-descricao`).

Entrega: resumo curto do que mudou, a saída dos dois scripts e o `git status --short` da árvore inteira. Escreva SOMENTE esse arquivo. Sem commit.
