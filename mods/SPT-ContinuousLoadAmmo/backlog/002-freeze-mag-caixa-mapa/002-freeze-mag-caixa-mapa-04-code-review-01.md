# 002 — Freeze ao mexer em mag de caixa do mapa · Code Review 01

**Mod:** SPT-ContinuousLoadAmmo
**Spec funcional:** [002-freeze-mag-caixa-mapa-01-spec.md](002-freeze-mag-caixa-mapa-01-spec.md)
**Spec técnica:** [002-freeze-mag-caixa-mapa-02-spec-tech.md](002-freeze-mag-caixa-mapa-02-spec-tech.md)
**Asbuild:** [002-freeze-mag-caixa-mapa-05-asbuild.md](002-freeze-mag-caixa-mapa-05-asbuild.md)
**Data:** 2026-11-13

> Análise crítica do código implementado por `/code-mod`. Cada achado recebe um ID `CR-01-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

**Memória consultada:** snapshot de 2026-10-28 (Sessão 6) · pendências que afetam: 🟡 item 001 sem validação in-raid (a subida corrigida aqui veio dele). Sem 🔴. Lição da Sessão 6 que reaparece: "otimização O(1) sem recursão" trocou uma varredura por um laço sem prova de término — é a raiz deste defeito.
**Contexto técnico lido:** `spt-antipatterns.md` (sempre) — AP-01/02/04/08 conferidos contra o diff (nenhum estado de raid, sem patch, método puro); `spt4-items-inventory-hideout.md` (gatilho contêiner/grade) — só servidor, nada aplicável.
**Escopo revisado:** `modded-V2/Controllers/LoadAmmoController.cs:635-717` (único trecho de lógica alterado), `ContinuousLoadAmmo.cs` e `.csproj` (só versão). Diff por `git` **indisponível**: `modded-V2/` inteiro está não rastreado (`?? modded-V2/`), então a revisão foi feita lendo o arquivo atual contra o 1.2.1 registrado na spec e no `05-asbuild`.
**Grafo:** `graphify affected "IsAtReachablePlace"` cobre só o V1; callers do V2 por Grep = `LoadingStart` (:494, :501) e a sobrecarga de dois itens (:721) — todos recebem a correção sem mudança de contrato (retorno `bool`, sem exceção nova).
**Compilação:** **não verificada** (o usuário pediu para não compilar sem avisar). Conferência manual: `IItemOwner`/`Slot`/`IAmmoContainer`/`SearchableItemItemClass` já estavam em escopo; `ReferenceEquals` e interpolação com `item.TemplateId` seguem o uso do arquivo.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 5 (2 aplicados em código · 3 registrados/aceitos como dívida ou ação do usuário) · Total: 5

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-01-01 | B — Bug latente | 🟡 Médio | Linha de confirmação "uma vez por sessão" some nos testes seguintes | ✅ Resolvido |
| CR-01-02 | D — Arquitetura | 🟡 Médio | `modded-V2/` inteiro não está versionado no git | ⏭️ Registrado (ação do usuário) |
| CR-01-03 | E — Legibilidade | 🟢 Menor | `// ref: 002` entre o XML-doc e o método | ✅ Resolvido |
| CR-01-04 | C — Gap vs. spec | 🟢 Menor | Verificação do teto de profundidade sem teste dedicado | ⏭️ Aceito como dívida |
| CR-01-05 | F — Melhoria opcional | 🟢 Menor | Ramos mortos `IAmmoContainer`/`SearchableItemItemClass` mantidos | ⏭️ Registrado |

## Categorias

- **A — Crítico** — bug grave, crash garantido, corrupção de estado, security issue.
- **B — Bug latente** — comportamento errado em cenário plausível, não acionado pelo caminho golden.
- **C — Gap vs. spec** — código não implementa critério de aceite, corner case, ou AC da spec.
- **D — Arquitetura** — viola padrões do repo, duplica código, leak de estado, abuso de reflection.
- **E — Legibilidade/manutenção** — nomes ruins, comentário "porquê" ausente, código morto, complexidade desnecessária.
- **F — Melhoria opcional** — refactor de qualidade, micro-otimização, simplificação.

## Impacto

- 🔴 **Bloqueador** — fix obrigatório antes de fechar o item.
- 🟠 **Forte** — fix recomendado; pode ser deferido para `06-fix-NN.md` futuro.
- 🟡 **Médio** — anotar, decidir caso a caso.
- 🟢 **Menor** — opcional.

## O que foi conferido e está correto (sem achado)

- **Término garantido:** `for` com teto 32; cada volta ou retorna, ou avança para um `ParentItem` diferente do atual (`ReferenceEquals` barra o ciclo de um passo) — [LoadAmmoController.cs:652](modded-V2/Controllers/LoadAmmoController.cs#L652). O ciclo de dois ou mais itens, se existisse, cai no teto.
- **Caixa do mapa / item solto:** o dono é `IItemOwner` ([:667](modded-V2/Controllers/LoadAmmoController.cs#L667)) — retorna `false` na segunda volta (grade → caixa → dono). Mesma condição de parada que o EFT usa em `GetRootItem`/`IsChildOf` ([GClass3380.cs:416,429](../../../../references/eft-decompiled/Assembly-CSharp/GClass3380.cs#L416)).
- **Regressão do inventário do jogador/corpo:** o `Slot` aparece antes do dono em toda cadeia de equipamento (colete/bolsos/seguro/braçadeira/mochila → `Slot` do `Equipment`), e a ordem relativa dos testes antigos (`IAmmoContainer`, `SearchableItemItemClass`, `Slot`) não mudou — nenhum caminho que retornava `true`/`false` por `Slot` passa a cair no ramo novo. Inventário de corpo: `Slot` de outro `Equipment` → `false` como antes ([:686](modded-V2/Controllers/LoadAmmoController.cs#L686)).
- **Sem exceção nova:** lê `CurrentAddress` (não `Parent`, que lança — [Item.cs:481](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/Item.cs#L481)); ancestral sem endereço agora dá `false` em vez de exceção dentro do evento.
- **AP-01/02/04/08:** nenhum estado de raid novo (duas flags estáticas só de log); método privado chamado só pelo controlador do jogador local; só leitura; sem cache de contexto.
- **Hot path:** 1 chamada por evento de carga/descarga, ≤ 32 iterações, sem alocação (a string de log só é montada na 1ª vez).

---

## Pontos

### CR-01-01 · B — Bug latente · 🟡 Médio

**Linha de confirmação "uma vez por sessão" some nos testes seguintes**

**Local:** [`mods/SPT-ContinuousLoadAmmo/modded-V2/Controllers/LoadAmmoController.cs:638`](modded-V2/Controllers/LoadAmmoController.cs#L638) e [`:669-675`](modded-V2/Controllers/LoadAmmoController.cs#L669-L675)

**Problema:**
```csharp
private static bool _ownerRootLogged;   // same: one confirmation line per session
...
if (depth > 0 && !_ownerRootLogged) { _ownerRootLogged = true; LogInfo(...); }
```
A flag é estática e só rearma ao reiniciar o jogo. O objetivo da linha (PA-01-03) é ser a **prova de mecanismo** no `LogOutput.log` do teste in-raid. Se o primeiro contato com uma caixa do mapa acontecer antes do teste "valendo" (ex.: o usuário tenta uma vez só para ver, ou testa em duas raids seguidas), a linha aparece uma única vez na sessão e, no teste seguinte, não há mais nada para conferir.

**Por que importa:** a causa foi confirmada só por leitura; sem a linha no log do teste que importa, "não travou" continua sendo a única evidência (AP-06).

**Sugestão:** tornar `_ownerRootLogged` um campo **de instância** (`private bool _ownerRootLogged;`). O `LoadAmmoController` é criado uma vez por raid (`RegisterPlayerPatch`), então a linha sai **uma vez por raid** — no mínimo uma por teste. Não vaza nada (um `bool` no objeto que já é descartado no fim da raid, `Dispose` em [:438](modded-V2/Controllers/LoadAmmoController.cs#L438)). Manter `_ascentLimitWarned` estático (aviso de anomalia, uma vez por sessão basta). Ajustar o comentário da spec técnica §5 se aplicado.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução (✅ Aplicado em 2026-11-13):** `_ownerRootLogged` virou campo de instância ([LoadAmmoController.cs:638](modded-V2/Controllers/LoadAmmoController.cs#L638)) e a mensagem passou a dizer "logged once per raid". `_ascentLimitWarned` continua estático. Spec técnica §5 e §1 camada 4 ajustadas.

---

### CR-01-02 · D — Arquitetura · 🟡 Médio

**`modded-V2/` inteiro não está versionado no git**

**Local:** `mods/SPT-ContinuousLoadAmmo/modded-V2/` (`git status --short` → `?? modded-V2/`)

**Problema:** o fork V2 inteiro (item 001 — plugin 1.2.0 — e agora este fix) existe só no disco; nunca foi adicionado ao git. `.gitignore` já ignora `bin/` e `obj/` (linhas 2-3), então não há ruído de build a excluir.

**Por que importa:** este fix e o 001 não têm histórico nem diff revisável, e um `git clean`/troca de branch/falha de disco perde o trabalho. A própria dificuldade desta review (sem diff) vem daí.

**Sugestão:** o usuário decide quando e como commitar (não será feito automaticamente). Sugestão de commit separado e antes de qualquer outro trabalho no V2: `feat(continuousloadammo): add modded-V2 fork (1.2.0)` e depois `fix(continuousloadammo): stop endless container walk for map stash items (1.2.2)`, para que o segundo apareça como diff real.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução (⏭️ Registrado, ação do usuário):** aprovado em 2026-11-13, mas o commit **não** foi feito por mim (a sugestão já dizia que o usuário decide quando e como commitar). Fica como pendência na memória do mod.

---

### CR-01-03 · E — Legibilidade/manutenção · 🟢 Menor

**`// ref: 002` entre o XML-doc e o método**

**Local:** [`LoadAmmoController.cs:640-646`](modded-V2/Controllers/LoadAmmoController.cs#L640-L646)

**Problema:** o comentário de rastreabilidade ficou entre o bloco `/// <summary>` e a declaração. Compila e o doc continua associado, mas algumas ferramentas de documentação tratam comentário intermediário como quebra, e o padrão do arquivo é doc colado ao método.

**Por que importa:** só estilo; evita confusão em quem procura o doc do método.

**Sugestão:** mover `// ref: 002 / PA-01-01..05 — ...` para a linha acima do `/// <summary>` (junto das constantes) ou para dentro do `<remarks>`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução (✅ Aplicado em 2026-11-13):** o `// ref: 002 / PA-01-01..05, CR-01-01` ficou acima do `/// <summary>`.

---

### CR-01-04 · C — Gap vs. spec · 🟢 Menor

**Verificação do teto de profundidade sem teste dedicado**

**Local:** [`LoadAmmoController.cs:709-715`](modded-V2/Controllers/LoadAmmoController.cs#L709-L715) · spec funcional (critério "excede o limite → aviso único") · spec técnica §8

**Problema:** o critério da spec funcional pede verificar o teto por teste que force a estrutura circular. O código implementa o teto, mas o §8 deixou o build de verificação (`MaxAscentDepth = 1`) como **opcional**, e o ramo do teto, na prática, não é alcançável por nenhuma estrutura real do EFT (o `ReferenceEquals` e o ramo `IItemOwner` cobrem os ciclos conhecidos).

**Por que importa:** o ramo fica sem execução comprovada. Risco baixo: é uma saída `false` + log, sem lógica de negócio.

**Sugestão:** aceitar como dívida registrada. Se o usuário quiser a prova, fazer o build de verificação 1.2.2 (teto = 1) e, depois, o final 1.2.3 — custo: uma versão e uma ida ao jogo.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução (⏭️ Aceito como dívida, 2026-11-13):** sem build de verificação do teto; o build final será 1.2.2. O ramo do teto fica sem execução comprovada (saída `false` + um aviso).

---

### CR-01-05 · F — Melhoria opcional · 🟢 Menor

**Ramos mortos `IAmmoContainer`/`SearchableItemItemClass` mantidos**

**Local:** [`LoadAmmoController.cs:678-683`](modded-V2/Controllers/LoadAmmoController.cs#L678-L683)

**Problema:** `container is IAmmoContainer` e `container is SearchableItemItemClass` nunca são verdadeiros (`container` é um `IContainer`; `IAmmoContainer` é implementado por itens e `Item` não é `IContainer`, [Item.cs:12](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/Item.cs#L12), [MagazineItemClass.cs:13](../../../../references/eft-decompiled/Assembly-CSharp/MagazineItemClass.cs#L13)). Foram preservados de propósito (spec §5/§7: não mudar comportamento nos casos que funcionam).

**Por que importa:** a intenção original ("só contêiner pesquisado", "não puxar munição de dentro de carregador/caixa de munição") não está sendo aplicada; e a regra de pesquisa só é efetiva hoje porque o jogador não consegue ver o conteúdo de uma caixa não pesquisada.

**Sugestão:** não alterar agora. Abrir um item de backlog próprio se o usuário quiser que essas regras passem a valer (muda comportamento — precisa de spec e teste). Fica registrado como observação.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução (⏭️ Registrado, sem mudança de código, 2026-11-13):** ramos mortos mantidos; vira pendência 🟢 na memória do mod.

---

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-13 | Code review 01 criada via `/code-review` — 0 🔴 · 0 🟠 · 2 🟡 · 3 🟢 |
