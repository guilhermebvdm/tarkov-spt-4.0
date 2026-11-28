# 002 — Painéis de container se empilham ao saquear corpos, vaza pro stash · Code Review 01

**Mod:** UIFixes
**Spec funcional:** [002-paineis-container-empilham-saque-01-spec.md](002-paineis-container-empilham-saque-01-spec.md)
**Spec técnica:** [002-paineis-container-empilham-saque-02-spec-tech.md](002-paineis-container-empilham-saque-02-spec-tech.md)
**Asbuild:** [002-paineis-container-empilham-saque-05-asbuild.md](002-paineis-container-empilham-saque-05-asbuild.md)
**Data:** 2026-09-26

> Análise crítica do código implementado por `/code-mod`. Cada achado recebe um ID `CR-01-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

**Memória consultada:** snapshot de 2026-09-08 (Sessão 9b) — sem pendências que afetem este item; nenhuma entrada de memória menciona o item `002` ainda (esperado — `/update-memory` não rodou nesta sessão).
**Docs técnicos lidos (gatilho disparado):** `spt-antipatterns.md` (sempre) · `spt4-vs-spt41-gclass-deobfuscation.md` (código cita `GClass3829`/`GClass3831` em comentário).

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 0 · Total: 0

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |

*(sem achados nesta rodada — ver verificações abaixo)*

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

---

## Verificações realizadas

Diff revisado: [`WindowPatches.cs`](../../modded/src/Patches/WindowPatches.cs#L55-L91), [`WindowManager.cs:64`](../../modded/src/WindowManager.cs#L64), `Shared.props`, `mod.json` (bump `5.3.26` → `5.3.27`).

1. **Compilação real.** Rodei `dotnet build UIFixes.csproj -c Release` (fora do escopo formal do `/code-review`, mas os dois checklists da `02-spec-tech.md` e do `05-asbuild.md` ainda marcavam a compilação como pendente — verifiquei diretamente em vez de deixar em aberto). Resultado: **Build succeeded, 0 Warning(s), 0 Error(s)**, `Tyfon.UIFixes.dll` v5.3.27 gerado em `mods/UIFixes/builds/` (pasta de build local do próprio repo — `Shared.props` aponta `DeployTarget` pra lá, não pra instalação do jogo). Marquei o item correspondente do checklist como concluído (ver §"Atualizações neste review" abaixo).

2. **Auditoria de overrides (AP-03), reconfirmada além do que a review técnica 01 já cobriu.** A review técnica já havia auditado `GridWindow.Close()` (`GridWindow.cs:193-210`) e `InfoWindow.Close()` (`InfoWindow.cs:138-153`) chamando `base.Close()` incondicionalmente. Fui além nesta rodada: busquei no Assembly inteiro (`references/eft-decompiled/Assembly-CSharp/**/*.cs`) por qualquer subclasse de `GridWindow` ou `InfoWindow` (`: GridWindow`, `: InfoWindow`) — **zero resultados**. Não existe nenhum terceiro nível de override que pudesse pular a cadeia até `UIInputNode.Close()`. A cobertura é definitivamente completa para os dois tipos rastreados.

3. **Conflito de patch entre mods, com FIKA validado explicitamente contra `modded-V2` (fork ativo de validação, não `modded/` nem `original/`).** Busquei `UIInputNode` em `**/modded*/**/*.cs` de todo o repositório (todos os mods, não só UIFixes) — só apareceu dentro do próprio UIFixes (`WindowManager.cs`, `WindowPatches.cs`, `DrawMultiSelect.cs`, `SyncScrollPositionPatches.cs`, `R.cs`); nenhum outro mod referencia esse tipo, e nenhum outro patch (dentro ou fora do UIFixes) toca `UIInputNode.Close()`. Repeti a busca **especificamente** em `mods/FIKA/modded-V2/**/*.cs` (o fork que o mod está sendo validado contra hoje) por `UIInputNode|GridWindow|WindowManager` — **zero ocorrências**. A única aparição de um tipo relacionado é `ItemUiContext` (não afetado por este fix), em dois pontos sem relação com o `Close()`/`WindowManager` que este item toca:
   - [`FikaUIGlobals.cs:134`](../../../FIKA/modded-V2/Fika-Plugin/Fika.Core/UI/FikaUIGlobals.cs#L134) — `ItemUiContext.Instance.CloseAllWindows()`, chamado só na tela de erro/reconexão do Fika (método nativo do jogo, não passa pelo `WindowManager` do UIFixes).
   - [`FreeCameraController.cs:56-58`](../../../FIKA/modded-V2/Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs#L56) — só busca o componente `EftBattleUIScreen` no GameObject de `ItemUiContext.Instance`, sem tocar em janelas/`Close()`.

   Conclusão: **sem sobreposição de patch nem de comportamento entre este fix e o FIKA `modded-V2`** — o fix é inteiramente contido no lado de UI local do UIFixes; nenhuma validação cruzada adicional com FIKA é necessária além desta checagem de ausência de conflito.

4. **Convenção de `try/catch` em Postfix.** O padrão `catch (Exception ex) { Logger.LogError(ex); }` adicionado no `Postfix` bate exatamente com o já usado em `AssortUnlocksPatch.cs:46-48`, `InspectWindowStatsPatches.cs:228-230/255-257` e `TradingAutoSwitchPatches.cs:116-118` deste mesmo mod — não é um padrão novo, é reuso de convenção existente (`csharp-mod-best-practices` checklist item 6 satisfeito; captura de `Exception` genérica é a exceção documentada de `spt-mod-best-practices` §5 pra corpo de patch Harmony, não uma violação do princípio geral de "não engolir Exception" de `csharp-mod-best-practices` §4, que se aplica a lógica de negócio interna, não à casca de um patch).

5. **Gap vs. spec funcional/técnica.** Os critérios de aceite (spec funcional) e os itens de validação manual (checklist §8 da spec técnica) que dependem de teste em raid real (host+convidado, saque repetido de corpo, retorno ao stash) **continuam corretamente marcados como pendentes** — não é um gap de código, é verificação que só acontece em jogo. Nenhum critério tem cobertura de código incompleta: a correção é estrutural (ponto de patch certo) e se aplica igualmente a `GridWindow` (corpos, baús, containers do jogador) e `InfoWindow`, cobrindo tanto o cenário relatado (saque de corpo) quanto os corner cases de hideout/mesa de modificação e painel de inventário próprio simultâneo já levantados na spec funcional — nenhum desses exige um caminho de código separado, já que o fix atua no ponto de roteamento comum.

## Conclusão

Nenhum achado 🔴/🟠/🟡/🟢 nesta rodada. O diff é mínimo (2 arquivos de lógica + bump de versão), a causa raiz documentada na spec técnica bate exatamente com o código implementado, a auditoria de overrides está definitivamente completa (nenhuma subclasse de `GridWindow`/`InfoWindow` existe no Assembly), não há conflito de patch com outro mod, e a compilação foi confirmada com 0 erros/warnings. **Item pronto para fechar** assim que a validação in-game (já listada na spec técnica e no asbuild) for feita.

## Atualizações neste review

- `002-spec-tech.md` §8: item "Compilar (`/compile-mod`) e confirmar 0 erros" marcado `[x]` — confirmado via `dotnet build UIFixes.csproj -c Release` nesta rodada (Build succeeded, 0 erros, 0 warnings).

## Histórico

| Data | Evento |
| --- | --- |
| 2026-09-26 | Code review 01 criada via `/code-review` — sem achados; compilação verificada e confirmada nesta rodada |
