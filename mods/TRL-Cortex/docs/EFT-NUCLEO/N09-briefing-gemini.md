---
title: EFT núcleo — N09 — Briefing para o Gemini (catálogo dos cérebros)
date: 2026-10-28
authors: [Saraiva, Claude]
status: 🟢 Vivo
---

# Briefing N09 — Catálogo dos 50 cérebros do EFT

> Para: Gemini (Antigravity). Escrito por: Claude (maestro e revisor). Este é o **primeiro bloco de calibração**: a revisão vai ser rigorosa. Se passar, os próximos blocos de catálogo (N10–N16) seguem o mesmo modelo.

## 1. Contexto (leia antes de tudo)
- **Projeto:** TRL-Cortex, IA de bots que vai substituir o SAIN no Escape From Tarkov (SPT 4.0), com **desempenho** como meta principal.
- **Por que esta reanálise existe:** a primeira análise (feita por você em 2026-10-26/27, arquivada em `mods/TRL-Cortex/docs/_gemini-v1/`) teve ~28% de afirmações erradas ou imprecisas no BigBrain: alvos de patch com nome errado, faixas de linha maiores que o arquivo, "sem reflection no loop" quando havia, e nenhum dos achados de memória. Desta vez, **cada afirmação é conferida no código**. Afirmação sem `arquivo:linha` é tratada como inexistente.
- **Leituras obrigatórias, nesta ordem:**
  1. `mods/TRL-Cortex/docs/procedimento-reanalise-mods.md` — §5 (fluxo) e **§6 (formato obrigatório)**.
  2. `mods/TRL-Cortex/docs/EFT-NUCLEO/N01-arquitetura-do-cerebro.md` — como o cérebro funciona (agente, estratégia, camadas, nós, custo por frame). **É o modelo de qualidade.**
  3. `mods/TRL-Cortex/docs/EFT-NUCLEO/N02-classes-mae.md` — outro modelo, mais curto.
  4. `mods/TRL-Cortex/docs/EFT-NUCLEO/00a-tabela-cerebros-camadas.md` — tabela **gerada por script**: cérebro → papéis → camadas (ID, nome, prioridade, condicional).

## 2. Escopo
- **Os 50 arquivos de cérebro** listados na seção `# B cérebros` de `mods/TRL-Cortex/docs/EFT-NUCLEO/00-lista-arquivos.txt`, dentro de `references/eft-decompiled/Assembly-CSharp/`.
- Inventário do bloco (o que precisa ser coberto): `mods/TRL-Cortex/docs/EFT-NUCLEO/N09-inventario-membros.md`.
  - As constantes `public const int Int_N` (IDs de camada) **não** precisam ser descritas uma a uma: já estão na tabela `00a`. A checagem usa `--sem-const`.
- Contexto que pode e deve ser lido (sem documentar em detalhe): `StandartBotBrain.cs` (mapa papel → cérebro), `BaseBrain.cs` (base comum), `AICoreStrategyAbstractClass-1.cs`, e qualquer classe que um cérebro chame.

## 3. Saída — **um único arquivo**
- Escreva **somente** `mods/TRL-Cortex/docs/EFT-NUCLEO/N09-cerebros.md`.
- **Não crie, edite, mova nem apague nenhum outro arquivo** do repositório (nem o inventário, nem a tabela, nem docs antigos). Se achar um erro em outro doc, **relate** no final do seu doc.
- Não faça commit.

## 4. Estrutura obrigatória do `N09-cerebros.md`
```
---
title: EFT núcleo — N09 — Catálogo dos cérebros
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: <data>
authors: [Saraiva, Gemini]
status: rascunho-gemini
executor: Gemini
---
```
1. **Resumo em linguagem simples** (o que são os cérebros, padrões comuns, os 3–5 achados mais relevantes para o Cortex).
2. **Padrões comuns** a todos os cérebros (o que o construtor sempre faz; o que `ShortName`/`EventsPriority` sempre fazem), com `arquivo:linha`.
3. **Uma seção por cérebro**, com o título **exatamente** neste formato (o script de cobertura depende disso):
   `## \`GClassNNN\` — <alias do comentário na linha 1> — ShortName \`<valor>\``
   Dentro de cada seção:
   - **Papéis** que usam este cérebro (do `switch` em `StandartBotBrain.cs`, com a linha do `case`).
   - **Construtor:** parâmetros (ex.: `withPursuit`, `closePatrol`) e o que mudam.
   - **Camadas:** **não copie** a tabela `00a`. Confira-a contra o código e escreva só: (a) "confere com a tabela" ou a divergência exata; (b) para cada camada **condicional**, a condição exata, com linha.
   - **`EventsPriority()`:** o que devolve (valores de `Khorovod`, `ForceAttack`, `ForcePersuit`, `FollowPlayer`, `HalloweenHide`, `GoToGenerator`) e, portanto, quais camadas de evento (IDs 501–507, `BaseBrain.cs:82-118`) o cérebro ganha.
   - **`ShortName()`:** valor.
   - **Todos os outros membros** do tipo (campos, propriedades, métodos, sobrescritas como `ManualUpdate`, `Dispose`), **cada um nomeado por extenso**, com o que faz, linha, **quando roda** e custo. Atenção: `ManualUpdate` da estratégia roda **todo frame, todo bot** (N01 §2, passo 1). Qualquer cérebro que o sobrescreva tem custo por frame: diga exatamente o que ele faz.
   - **Para o Cortex:** uma linha (relevante / ignorável / risco), com o porquê.
4. **Respostas às perguntas da §6** deste briefing.
5. **Divergências** encontradas na tabela `00a` ou em outros docs (só relatar).
6. **Hipóteses abertas** (marcadas ⚠️ HIPÓTESE).
7. **Checklist de cobertura:** a saída do script (§7).

## 5. Regras de formato (iguais ao §6 do procedimento)
- **Toda afirmação com `arquivo:linha`**, conferida no arquivo. Faixa de linha nunca maior que o arquivo.
- **Cada membro por extenso.** Proibido "`Float_1`…`Float_9`", "demais campos", "métodos auxiliares".
- **Hipótese marcada `⚠️ HIPÓTESE`.** Nunca escreva suposição como fato.
- Números de desempenho só como **estimativa explícita** (⚠️ ESTIMATIVA).
- Português nas explicações; nomes de código como estão no código.
- Se não entender algo, escreva "não entendi: <o quê>" em vez de inventar.

## 6. Perguntas que o bloco precisa responder
1. Quais cérebros sobrescrevem `ManualUpdate`? O que cada um faz **por frame** e qual o custo?
2. Quais sobrescrevem `Dispose`? O que liberam? Algum se inscreve em evento (`+=`) e **não** se desinscreve?
3. Quais camadas são **condicionais** e sob que condição? (A tabela marca "Condicional: sim" de forma heurística; confirme cada caso.)
4. `EventsPriority` de cada cérebro: quais ganham camadas de evento, e de quais tipos?
5. Por que existem dois cérebros com `ShortName` `None` e dois com `PMC`? Quais são e para quais papéis?
6. Algum cérebro tem lógica fora do padrão (campos estáticos, eventos, temporizadores, chamadas a sistemas externos)? Descreva.

## 7. Ferramentas (use-as)
Rode a partir da raiz do repositório (`d:/Projetos/GITHUB TARKOV/tarkov-spt-4.0`):
- **il-index** (quem chama quem, exato, lido do IL do jogo instalado):
  - `bash scripts/il-index.sh overrides 'AICoreStrategyAbstractClass::ManualUpdate' --asm eft` → quais cérebros sobrescrevem `ManualUpdate` (pergunta 1).
  - `bash scripts/il-index.sh overrides 'AICoreStrategyAbstractClass::Dispose' --asm eft` (pergunta 2).
  - `bash scripts/il-index.sh callers 'GClass350::.ctor' --asm eft` → quem cria um cérebro (deve ser `StandartBotBrain::Activate`).
  - `bash scripts/il-index.sh callees 'GClass350::.ctor' --asm eft` → o que o construtor cria.
  - `bash scripts/il-index.sh source 'GClass350::.ctor'` → o trecho do código com `arquivo:linha`.
  - `bash scripts/il-index.sh events '<Tipo>::<Evento>' --asm eft` e `field '<Tipo>::<campo>'` para inscrições e estado compartilhado.
  - Manual: `scripts/il-index/README.md`.
- **Cobertura (rode antes de entregar; precisa dar 0):**
  `python -I mods/TRL-Cortex/scripts/checar_cobertura.py mods/TRL-Cortex/docs/EFT-NUCLEO/N09-cerebros.md mods/TRL-Cortex/docs/EFT-NUCLEO/N09-inventario-membros.md N09 --sem-const`
  - **Não use `--marcar`** (quem marca é o revisor).
  - O script exige que cada membro apareça **dentro da seção do próprio cérebro** (por isso o título da §4.3 precisa citar o tipo entre crases).

## 8. Entrega
Ao terminar, responda ao usuário com:
1. um resumo de 5–10 linhas dos achados;
2. a **saída completa** do script de cobertura;
3. a saída de `git status --short` da **árvore inteira** (para provar que só `N09-cerebros.md` foi criado);
4. a lista de dúvidas ou hipóteses que ficaram abertas.

## 10. Correção 01 (depois da Revisão 01) — **leia `N09-cerebros.review.md` inteiro antes**
A entrega 1 foi **devolvida**: ~710 linhas de texto-padrão e 2 de 8 afirmações de alto impacto inventadas. Para a correção:
1. Edite **somente** `N09-cerebros.md` (mesmas regras da §3).
2. **Remova** as descrições das constantes `public const int Int_N`.
3. **Cada `method_N`, campo e propriedade** ganha descrição **própria**, lida no código:
   - método: `bash scripts/il-index.sh source '<Tipo>::<método>'` (o que faz) + `callers` (quem chama e com que frequência);
   - campo: `bash scripts/il-index.sh field '<Tipo>::<campo>' --asm eft` (quem lê e escreve) → o que guarda e para quê.
4. **Corrija** os `ManualUpdate` do `ExUsecBrainClass` e do `GClass315` (§2 da revisão) e **reconfira** os demais `ManualUpdate` e `Dispose`.
5. Nada de "sob demanda", "baixo", "lógica interna de suporte" genéricos: "quando roda" e "custo" específicos por item.
6. **Não gere descrições por regra genérica em script.** Pode usar script para montar o arquivo, mas cada descrição tem de vir da leitura do código daquele membro.
7. O script de cobertura agora também acusa **frases-padrão** (a mesma frase repetida 5+ vezes). Precisa dar **0 faltando e 0 frases-padrão**:
   `python -I mods/TRL-Cortex/scripts/checar_cobertura.py mods/TRL-Cortex/docs/EFT-NUCLEO/N09-cerebros.md mods/TRL-Cortex/docs/EFT-NUCLEO/N09-inventario-membros.md N09 --sem-const`
8. Entrega igual à §8.

## 12. Correção 02 (pré-revisão, 2026-10-28) — erros já achados na amostra
A Correção 01 foi entregue (arquivo reescrito às 16:29): cobertura 0/0, os itens 7 e 8 da Revisão 01 corrigidos, dois achados novos confirmados (camada ID 3 do `GClass315` ausente na tabela `00a`; `AICoreStrategyAbstractClass.method_4` não confere duplicata, então `ExUsecBrainClass.method_15` pode inserir a camada 17 várias vezes). Mas a amostra de detalhes achou 5 erros (o 5º achado durante o N07b):
1. `ExUsecBrainClass.method_20` (`:317-331`): o doc diz que confere `!Owner.SuppressStationary.IsInProcess`; **essa checagem não existe** no código. A condição é `Bool_3 && Float_8 < Time.time` (não `<=`).
2. `GClass315` (`:56`, `:67`): a citação de código está errada. O real é `GClass135 gClass = new GClass135(owner, 0, tryFinGreenFirst: false);` e há `gClass.SetCorePosition(Vector3_0);` antes do registro.
3. `ExUsecBrainClass.method_15` (`:236-252`): a chamada real é `Owner.CalledData.TryCall(trg, Owner)` com `trg = new CallEnemyTargetInfo(obj.Position, obj.AIData.EnvironmentId)`; há **um** `Debug.DrawRay`, não dois; a ordem real é `Bool_4 = false`, `HashSet_1.Add`, `method_1(17)`, `TryCall`, `DrawRay`, `Bool_5 = true`, `SetVisible`.
4. `GClass310.method_6` (`:72-87`): percorre `Singleton<GameWorld>.Instance.AllAlivePlayersList` (não `BotsController.Players`), só sai cedo se não é chefe ou o morto não é ele, e chama `Owner.BotsGroup.SetAggressiveToAllNewPlayers(state: true)` antes de se desinscrever.
5. `ExUsecBrainClass` (construtor, `:156-161`): a camada ID 10 é **`GClass81`** (`StationaryWS`), prioridade **75**, `activeOnStart: Bool_0`; a camada ID 17 é **`GClass88`** (`GroupForce`), prioridade **95**, `activeOnStart: false`. O doc diz `GClass56` (70) e `GClass58` (76). Confira também os demais IDs, classes e prioridades das camadas desse cérebro contra o construtor.
Tarefa: corrigir esses 5 e fazer a **autoconferência** da §11.6 (todos os 10 `ManualUpdate` e 13 `Dispose`, com a linha de código citada). A Revisão 02 completa vem depois.

## 11. Regras extras para o executor Gemini 3.8 Flash (a partir de 2026-10-28)
O executor mudou (o Argon ficou sem cota). Estas regras **somam-se** às §3, §5 e §10 e valem para todos os blocos de catálogo daqui em diante.
1. **Trabalhe em lotes de 10 cérebros**, na ordem da tabela `00a`. Termine um lote (ler, escrever, rodar o script de cobertura) antes de começar o próximo. Entregue o arquivo inteiro só no fim.
2. **Prova no texto para o alto impacto.** Para cada afirmação sobre `ManualUpdate`, `Dispose`, inscrição em evento (`+=`/`-=`), temporizador, laço por bots/inimigos ou custo, cite a **linha de código exata** entre crases, junto com `arquivo:linha`. Exemplo: `` `GClass315.cs:43` — `Gclass25_0 = new GClass25(10f, method_6);` ``. Sem a linha de código, a afirmação não vale.
3. **Leia antes de escrever, um membro por vez:** `bash scripts/il-index.sh source '<Tipo>::<membro>'`. Se o código não mostra o que você ia escrever, **não escreva**: use "não entendi: <o quê>".
4. **Palavras proibidas** nas descrições (indicam texto genérico): "sob demanda", "baixo", "lógica interna", "auxiliar", "suporte", "gatilho interno", "execução localizada", "tratamento de callbacks", "configuração de camadas" (sem dizer qual). Diga o que acontece de fato: "chamado por X a cada Y", "percorre Z", "aloca W".
5. **Proibido gerar descrições por script ou por modelo de frase.** Script só pode montar títulos e o esqueleto.
6. **Autoconferência antes de entregar:** reabra o código de **todos** os `ManualUpdate` (10) e `Dispose` (13) e confirme que o texto bate linha por linha. Liste no fim do doc, numa seção "Autoconferência", cada um com "conferido" e a linha de código citada.
7. Se faltar contexto ou tokens no meio, **pare no fim do lote atual**, rode o script de cobertura e entregue o que fez, dizendo em que lote parou. Entrega parcial honesta é melhor que lote inventado.

## 9. Como será revisado
- Cobertura mecânica (o script) e `git status` da árvore inteira.
- **100%** das afirmações de alto impacto conferidas no código: tudo sobre `ManualUpdate`/`Dispose`, eventos, camadas condicionais e qualquer custo.
- Amostra de pelo menos 1 em 5 das demais.
- Mais de ~20% de erro na amostra, citação sem linha ou escrita fora do arquivo de saída → **o bloco volta**.
