# 001 — Fix 02 · Swap atômico em colisão parcial ("meio espaço vazio") e remoção de logs temporários

**Mod:** UIFixes
**Fork:** `modded-V2`
**Item raiz:** [001-reload-swap-sem-espaco-01-spec.md](001-reload-swap-sem-espaco-01-spec.md)
**Asbuild:** [001-reload-swap-sem-espaco-05-asbuild.md](001-reload-swap-sem-espaco-05-asbuild.md)
**Criado:** 2026-10-28
**Disparado por:** Análise estrutural (`il-index` + revisão de `ReloadInPlacePatches.cs`) e relato in-raid de falha de swap com rig cheio.

## Contexto

O [Fix 01](001-reload-swap-sem-espaco-06-fix-01.md) introduziu o uso de `InteractionsHandlerClass.Swap` atômico quando `candidateAddress.Equals(magAddress)`, mantendo o retorno `true` (que delega ao `ReloadMag` nativo via `ref ItemAddress itemAddress`) quando `candidateAddress` diferia de `magAddress`. Além disso, os logs temporários `[UIFixes-Diag]` (pendência `P-9.1`) permaneciam ativos em `SwapIfNoSpacePatch.Prefix`.

## Causa raiz

Em [`ReloadInPlacePatches.cs:259`](../../modded-V2/src/Patches/ReloadInPlacePatches.cs#L259), a condição `if (candidateAddress.Equals(magAddress))` assume que a colisão consigo mesmo no `ReloadMag` nativo (`GClass2006.Run`) só ocorre quando a coordenada inicial `(X, Y)` de `candidateAddress` é 100% idêntica à de `magAddress`.

Isso refuta parcialmente a premissa do Fix 01 em bolsos com **espaço parcial livre ("meio espaço vazio")**:
- Exemplo: num bolso `1x3` onde a célula `(0,0)` está vazia (insuficiente para um carregador `1x2`) e o carregador novo (`magazine`, `1x2`) ocupa `(0,1)` e `(0,2)`, o jogo nativo ([`Class1730.cs:1231`](../../../../references/eft-decompiled/Assembly-CSharp/Class1730.cs#L1231)) não encontra vaga (`itemAddress == null`).
- Quando `SwapIfNoSpacePatch.Prefix` remove temporariamente `magazine`, o bolso `1x3` inteiro fica livre e `grid.FindLocationForItem(currentMagazine)` retorna `candidateAddress` em `(0,0)` (ocupando `(0,0)` e `(0,1)`).
- Após `operation.Value.RollBack()`, `magazine` volta a ocupar `(0,1)` e `(0,2)`.
- Como `candidateAddress` `(0,0)` != `magAddress` `(0,1)`, `candidateAddress.Equals(magAddress)` retorna `false`. O patch cai no caminho nativo (`itemAddress = candidateAddress; return true;`), e `GClass2006.Run` falha com `GridSpaceTakenError` na célula sobreposta `(0,1)` ao tentar mover `currentMagazine` antes de remover `magazine`.

Qualquer vaga encontrada após a remoção temporária de `magazine` que colida total ou parcialmente (`LocationsOverlap`) com `magAddress` deve executar o `InteractionsHandlerClass.Swap` atômico, enquanto vagas livres sem interseção (ex.: vaga livre separada na mochila ou bolso `2x2` livre quando `AlwaysSwapMags` está ativo) preservam o retorno `true` com animação nativa completa (`CR-01-02`).

## Mudanças planejadas / aplicadas

| Arquivo | Mudança |
|---|---|
| `modded-V2/src/Patches/ReloadInPlacePatches.cs` | `SwapIfNoSpacePatch.Prefix`: substituir `candidateAddress.Equals(magAddress)` por `LocationsOverlap(currentMagazine, candidateAddress, magazine, magAddress)` para usar `InteractionsHandlerClass.Swap` atômico tanto em slot idêntico quanto em sobreposição parcial ("meio espaço vazio"), e remover os logs temporários `[UIFixes-Diag]` (fecha `P-9.1`) e a classe de debug `InsertMagDebugPatch` (`C-04`). |

## Checklist de validação (obrigatório antes de marcar o fix como entregue)

- [ ] Compila via `/compile-mod` sem erros
- [ ] **In-raid:** recarregar com `R` em rig com bolso `1x3`/`2x2` parcialmente ocupado (1 célula livre + carregador `1x2`) faz o swap sem derrubar o carregador no chão
- [ ] **Fika/multiplayer:** sem regressão para host e convidado
- [ ] **raid1 → exit → raid2:** sem estado vazado entre raids
- [ ] **alt-F4 / morte / MIA:** teardown idempotente, sem exceção no `LogOutput.log`
- [ ] Memória do mod atualizada (`/update-memory`) com a lição do fix

## Histórico

| Data | Evento |
|---|---|
| 2026-10-28 | Fix 02 criado (aguardando execução de `/code-mod` no fork `modded-V2`) |
| 2026-10-28 | Implementado no fork `modded-V2` via `/code-mod` e refinado com `LocationsOverlap` via `/apply-code-review` (`CR-01-02`) |
