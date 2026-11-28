---
title: EFT núcleo — N10 — Briefing para o Gemini (catálogo dos nós)
date: 2026-10-29
authors: [Saraiva, Claude]
status: 🟢 Vivo
---

# Briefing N10 — Catálogo dos 92 nós do EFT (executores de decisão)

> Para: Gemini 3.8 Flash (Antigravity). Escrito por: Claude (maestro e revisor). Segundo bloco de catálogo. O N09 (cérebros) foi aprovado depois de **três rodadas de correção**; este briefing já traz as regras que nasceram desses erros. Siga-as desde a primeira linha para não repetir as rodadas.

## 1. Contexto (leia antes de tudo)
- **Projeto:** TRL-Cortex, IA de bots que vai substituir o SAIN no Escape From Tarkov (SPT 4.0), com **desempenho** como meta principal.
- **O que é um nó:** a camada escolhe uma **decisão** (`BotLogicDecision`); o agente pega o **nó** dessa decisão e chama `UpdateNodeByBrain(data)` **todo frame, para cada bot**, enquanto a decisão vale. O nó é quem anda, mira, atira, abre porta, cura. Por isso o custo de cada nó é custo por frame.
- **Leituras obrigatórias, nesta ordem:**
  1. `mods/TRL-Cortex/docs/procedimento-reanalise-mods.md`: §5 (fluxo) e **§6 (formato obrigatório)**.
  2. `mods/TRL-Cortex/docs/EFT-NUCLEO/N01-arquitetura-do-cerebro.md`: §2 (o frame do cérebro, passo 7 = chamada do nó), a tabela de tipos (linhas `Nó (base)`, `Fábrica de nós`, `Parâmetros`) e a seção da fábrica `BotActionNodesClass`.
  3. `mods/TRL-Cortex/docs/EFT-NUCLEO/N02-classes-mae.md`: as classes-mãe dos nós (`GClass176<T>`, `GClass177<T>`, `GClass200<T>`, `GClass178`).
  4. `mods/TRL-Cortex/docs/EFT-NUCLEO/N09-cerebros.md`: **modelo de formato aprovado** (seções por tipo, autoconferência).
  5. Para contexto do que os nós chamam: `N04b-mira-e-tiro.md` (mira e tiro), `N05a-movimento-giro-portas.md` (movimento e portas), `N06c-caminhos.md` §8 (nota sobre bots que atravessam ou enroscam em portas).

## 2. Escopo
- **95 arquivos** listados em `mods/TRL-Cortex/docs/EFT-NUCLEO/N10-lista-arquivos.txt` (dentro de `references/eft-decompiled/Assembly-CSharp/`):
  - os **92 nós** criados pela fábrica `BotActionNodesClass` (grupo D);
  - os parâmetros de decisão **`GClass29`, `GClass30`, `GClass31`** (dados que uma camada passa ao nó).
- Inventário do bloco (o que precisa ser coberto): `mods/TRL-Cortex/docs/EFT-NUCLEO/N10-inventario-membros.md` (101 tipos, ~720 itens).
- Pode e deve ler, **sem documentar em detalhe**: `BotActionNodesClass.cs` (decisão → nó), as classes-mãe do N02, e qualquer sistema que um nó chame (`BotMover`, `BotSteering`, `ShootData`, `BotDoorOpener`…).

## 3. Saída: **um único arquivo**
- Escreva **somente** `mods/TRL-Cortex/docs/EFT-NUCLEO/N10-nos.md`.
- **Não crie, edite, mova nem apague nenhum outro arquivo** do repositório: nem o inventário, nem a lista, nem outros docs, **nem arquivos de outros mods**. Se achar um erro em outro doc, **relate** no final do seu doc.
- Scripts temporários, se precisar, ficam **fora do repositório**.
- Não faça commit.

## 4. Estrutura obrigatória do `N10-nos.md`
```
---
title: EFT núcleo — N10 — Catálogo dos nós
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: <data>
authors: [Saraiva, Gemini]
status: rascunho-gemini
executor: Gemini
---
```
1. **Resumo em linguagem simples:** o que são os nós, padrões comuns e os 3 a 5 achados mais relevantes para o Cortex.
2. **Padrões comuns**, com `arquivo:linha`: o que toda classe-mãe faz antes do `UpdateNodeByBrain` do filho (por exemplo, `GClass200` cuida de minas, perigo e porta), e como o nó recebe o parâmetro (`as`).
3. **Tabela decisão → nó**, conferida contra a fábrica: `BotLogicDecision` | tipo do nó | linha do `case` em `BotActionNodesClass.cs` | criado no spawn (`ActionsList`) ou só sob pedido (`CreateNode`). Esta é a **única** tabela permitida no doc (ver §5).
4. **Uma seção por nó**, com o título **exatamente** neste formato (o script de cobertura depende disso):
   `## \`GClassNNN\` — <alias do comentário na linha 1> — decisão \`<BotLogicDecision>\``
   Se a mesma classe atende mais de uma decisão, cite todas no título. Tipos aninhados (`ClassNNN` dentro de um nó) ganham subseção `### \`ClassNNN\`` dentro da seção do pai.
   Dentro de cada seção:
   - **Classe-mãe** e o que herda dela de útil.
   - **`UpdateNodeByBrain`, passo a passo:** o que faz **a cada frame**, com a linha de código citada. Diga explicitamente se há: laço sobre bots/inimigos/pontos, raycast ou `Physics`, cálculo de caminho (`NavMesh`, `GoToPoint`), alocação (`new`, LINQ, `string`, lambda), `GetComponent`, `Debug.*`.
   - **Parâmetro:** que `GClass26`-filha recebe e o que faz se vier `null`.
   - **Estado interno:** cada campo, quem lê e escreve, e se é zerado quando o nó volta a ser usado.
   - **Eventos e temporizadores:** toda inscrição (`+=`) com a desinscrição correspondente (`-=`) e a linha das duas, ou "não há desinscrição".
   - **Todos os outros membros** (campos, propriedades, métodos, `Awake`, `Dispose`), **cada um nomeado por extenso**, com o que faz, linha, **quando roda** e custo.
   - **Para o Cortex:** uma linha (relevante / ignorável / risco), com o porquê.
5. **Seção dos parâmetros** `GClass29`, `GClass30`, `GClass31`: o que guardam, **qual camada os cria** e **qual nó os lê** (com linhas dos dois lados).
6. **Respostas às perguntas da §6** deste briefing.
7. **Divergências** com outros docs (só relatar).
8. **Hipóteses abertas** (marcadas ⚠️ HIPÓTESE).
9. **Autoconferência** (§7, regra 6).
10. **Checklist de cobertura:** a saída completa do script (§8).

## 5. Regras de formato (valem para cada linha)
1. **Toda afirmação com `arquivo:linha`**, conferida no arquivo. Faixa de linha nunca maior que o arquivo.
2. **Cada membro por extenso.** Proibido "`Float_1`…`Float_9`", "demais campos", "métodos auxiliares".
3. **Descrições de membros em lista (`-`), nunca em tabela.** No N09, a tabela gerada por script saiu com a coluna de detalhes cortada em todas as linhas. A única tabela permitida é a decisão → nó (§4.3).
4. **Hipótese marcada `⚠️ HIPÓTESE`.** Nunca escreva suposição como fato.
5. Números de desempenho só como **estimativa explícita** (`⚠️ ESTIMATIVA`).
6. Português nas explicações; nomes de código como estão no código.
7. Se não entender algo, escreva "não entendi: <o quê>" em vez de inventar.
8. **Campo é campo, método é método.** No N09, `Bool_1` foi descrito como método. Confira o tipo do membro no inventário.

## 6. Perguntas que o bloco precisa responder
1. **Custo por frame:** quais nós fazem trabalho caro todo frame (laço por bots ou pontos, raycast, cálculo de caminho, alocação)? Liste do mais caro ao mais barato, com a linha que prova cada um.
2. **Eventos:** quais nós se inscrevem em eventos? Para cada um, onde se desinscreve. Confira em especial:
   - `GClass191.cs:38` / `:68` (`BeingHitAction`);
   - `GClass192.cs:118` / `:130` (`OnItemDrop`);
   - `GClass241.cs:17` / `:65` (`OnInCoverChange`);
   - `GClass287.cs:55` (`OnGrenadeThrowComplete += delegate`): **existe desinscrição?** Se não existe, diga o que acontece a cada arremesso (o delegado se acumula?).
3. **Estáticos:** `GClass188`, `GClass192`, `GClass205` e `GClass308` têm membros `static`. O que guardam? São compartilhados entre todos os bots? Crescem durante a raid?
4. **`Awake` e `Dispose`:** o que fazem os `Awake` de `GClass295`, `GClass298`, `GClass305` e o `Dispose` de `GClass241`?
5. **Portas:** quais nós lidam com porta (`WithDoor`, `UpdateDoorInteractionStatus`, `BotDoorOpener`, o nó `GClass259` de `doorOpen`)? Descreva o fluxo de abrir porta pelo lado do nó. **Não tente explicar o bug** do bot que atravessa ou enrosca na porta; só registre com linha o que o código faz. Isso alimenta o `N06c` §8.
6. **Nós de movimento e tiro citados por blocos aprovados**, com descrição completa e prova:
   - mira e tiro: `GClass178` (e filhos), `GClass190`, `GClass191`, `GClass203`, `GClass220`;
   - movimento: `GClass191`, `GClass200`, `GClass236` (sorteio de corrida por canto), `GClass259` (porta), `GClass281`, `GClass286`, `GClass287`, `GClass304`.
7. **Estado que vaza entre usos:** quais nós guardam estado (alvo, ponto, temporizador) que **não** é zerado quando a decisão volta depois de outra? Pode causar comportamento estranho (andar até um ponto velho).
8. **Fábrica:** quais decisões não têm nó (caem no `default` com `Debug.LogError`)? Quais nós são criados no spawn (`ActionsList`) e quais só quando pedidos?

## 7. Regras de trabalho para o Gemini 3.8 Flash (lições do N09)
1. **Trabalhe em lotes de 10 nós**, na ordem da `N10-lista-arquivos.txt`. Termine um lote (ler, escrever, rodar o script de cobertura) antes de começar o próximo. Entregue o arquivo inteiro só no fim.
2. **Prova no texto para o alto impacto.** Para cada afirmação sobre `UpdateNodeByBrain`, `Awake`, `Dispose`, inscrição em evento (`+=`/`-=`), estático, temporizador, laço, raycast, caminho ou custo, cite a **linha de código exata** entre crases, junto com `arquivo:linha`. Exemplo: `` `GClass191.cs:38` — `BotOwner_0.GetPlayer.BeingHitAction += method_0;` ``. Sem a linha de código, a afirmação não vale.
3. **Leia antes de escrever, um membro por vez:** `bash scripts/il-index.sh source '<Tipo>::<membro>'`. Se o código não mostra o que você ia escrever, **não escreva**: use "não entendi: <o quê>".
4. **Palavras proibidas** nas descrições (indicam texto genérico): "sob demanda", "baixo", "lógica interna", "auxiliar", "suporte", "gatilho interno", "execução localizada", "tratamento de callbacks", "reconferido e corrigido conforme código real". Diga o que acontece de fato: "chamado por X a cada Y", "percorre Z", "aloca W".
5. **Proibido gerar descrições por script ou por modelo de frase.** Script só pode montar títulos e o esqueleto. A mesma frase repetida 5+ vezes é acusada pelo script e o bloco volta.
6. **Autoconferência antes de entregar:** reabra o código de **todos** os `Awake` (3), `Dispose` (1), todas as inscrições em evento (§6 pergunta 2) e todos os membros `static` (§6 pergunta 3), e confirme que o texto bate linha por linha. Liste-os no fim do doc, numa seção "Autoconferência", cada um com "conferido" e a linha de código citada.
7. **Nunca copie citações de memória.** No N09, três erros foram citações "de cabeça" (condição que não existia, `<=` no lugar de `<`, chamada com nome errado). Copie a linha do resultado do `il-index source`.
8. Se faltar contexto ou tokens no meio, **pare no fim do lote atual**, rode o script de cobertura e entregue o que fez, dizendo em que lote parou. Entrega parcial honesta é melhor que lote inventado.

## 8. Ferramentas (use-as)
Rode a partir da raiz do repositório (`d:/Projetos/GITHUB TARKOV/tarkov-spt-4.0`):
- **il-index** (quem chama quem, exato, lido do IL do jogo instalado):
  - ``bash scripts/il-index.sh overrides 'GClass176`1::UpdateNodeByBrain' --asm eft`` → os 111 nós que sobrescrevem o método por frame (alguns estão fora da lista; só relate quais).
  - ``bash scripts/il-index.sh overrides 'GClass176`1::Awake' --asm eft`` e `bash scripts/il-index.sh overrides 'BotNodeAbstractClass::Dispose' --asm eft`.
  - `bash scripts/il-index.sh source 'GClass191::UpdateNodeByBrain'` → o trecho do código com `arquivo:linha`.
  - `bash scripts/il-index.sh callees 'GClass191::UpdateNodeByBrain' --asm eft` → o que o nó chama por frame.
  - `bash scripts/il-index.sh field 'GClass191::<campo>' --asm eft` → quem lê e escreve um campo.
  - `bash scripts/il-index.sh callers 'GClass30::.ctor' --asm eft` → que camada cria o parâmetro.
  - `bash scripts/il-index.sh events '<Tipo>::<Evento>' --asm eft` para inscrições.
  - Manual: `scripts/il-index/README.md`.
- **Cobertura (rode a cada lote e antes de entregar; precisa dar 0 faltando e 0 frases-padrão):**
  `python -I mods/TRL-Cortex/scripts/checar_cobertura.py mods/TRL-Cortex/docs/EFT-NUCLEO/N10-nos.md mods/TRL-Cortex/docs/EFT-NUCLEO/N10-inventario-membros.md N10 --sem-const`
  - **Não use `--marcar`** (quem marca é o revisor).
  - O script exige que cada membro apareça **dentro da seção do próprio tipo** (por isso o título da §4.4 precisa citar o tipo entre crases).

## 9. Entrega
Ao terminar, responda ao usuário com:
1. um resumo de 5 a 10 linhas dos achados;
2. a **saída completa** do script de cobertura;
3. a saída de `git status --short` da **árvore inteira** (para provar que só `N10-nos.md` foi criado);
4. a lista de dúvidas ou hipóteses que ficaram abertas.

## 10. Como será revisado
- Cobertura mecânica (o script) e `git status` da árvore inteira.
- **100%** das afirmações de alto impacto conferidas no código: tudo da §6 perguntas 1 a 4 e 7, e toda afirmação de custo.
- Amostra de pelo menos 1 em 5 das demais.
- Mais de ~20% de erro na amostra, citação sem linha, citação que não bate com o código, ou escrita fora do arquivo de saída → **o bloco volta**.

## 11. Correção 01 (depois da Revisão 01, 2026-10-29) — **leia `N10-nos.review.md` antes**
O catálogo membro a membro foi aprovado no conteúdo. **Não reescreva o catálogo.** Edite **somente** `N10-nos.md` (mesmas regras da §3) e corrija só o que está abaixo:
1. **Linha da fábrica no parágrafo de abertura de cada nó** (75 de 92 erradas): troque pelo número da coluna "Localização do `case`" da tabela da §3 do próprio doc (que está certa), ou apague a citação.
2. **13 citações erradas no 1º lote** (`GClass188`, `GClass191`, `GClass192`, `GClass193`): reconfira a linha de **cada membro** dessas 4 seções com `bash scripts/il-index.sh source '<Tipo>::<membro>'`.
3. **§5 parâmetros:** reescreva os consumidores com os fatos da Revisão 01 §2.4 (confira cada um no código antes).
4. **§6.2 e §6.4:** corrija `GClass287` (inscrição **uma vez por bot**; `Bool_1` nunca é zerado) e `GClass191` (`Dispose` declarado com `new`, nunca chamado pelo agente). Para o `GClass287`, abra `BotGrenadeController.DoThrow` e `SetThrowData` (ou a classe que o il-index indicar) e responda: **o 2º arremesso usa dados de arremesso velhos?** Com a linha de código, ou "não entendi".
5. **§6.6:** reescreva usando **só nós da lista** e a decisão certa (tabela §3). Classes fora do escopo (`GClass190`, `GClass200`, `GClass220`, `GClass236`) só podem aparecer como "classe-mãe de X".
6. **§6.7:** troque o texto genérico por uma lista de nós concretos que guardam estado entre usos, cada um com o campo e a linha onde é escrito e onde (não) é zerado. Remova `GClass287.int_0` (não existe).
7. **§6.8:** `default:` em `BotActionNodesClass.cs:16-22`. **§6.1:** remova a frase sobre `GClass236` ou prove com linha.
8. **§7:** apague as "documentações da comunidade". Só divergências com os docs do repositório.
9. Troque as 8 quebras `\n` literais por quebras de linha reais (linhas `:165`, `:701`, `:723`, `:731`, `:744`, `:755`, `:771`, `:1078`).
10. Acrescente à §9 (Autoconferência) os itens 3, 4 e 6, com a linha de código copiada do il-index.
11. Rode o script de cobertura (0/0) e entregue como na §9: resumo, saída do script, `git status --short` da árvore inteira.
