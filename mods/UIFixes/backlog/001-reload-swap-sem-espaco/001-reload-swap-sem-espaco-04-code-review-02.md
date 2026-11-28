# 001 — Recarga/troca sem espaço — Code Review 02

**Mod:** UIFixes  
**Target:** `modded-V2` (v5.3.34, instalado no jogo em 2026-10-28 20:35)  
**Revisor:** Claude  
**Status:** ✅ Aprovado para teste em raid (dependência: ver item 003)  
**Data:** 2026-10-29  

## Revisado
- `SwapIfNoSpacePatch.Prefix` (`modded-V2/src/Patches/ReloadInPlacePatches.cs:149`): removidos os logs `[UIFixes-Diag]` e o `InsertMagDebugPatch` (diagnóstico temporário).
- Troca do teste `candidateAddress.Equals(magAddress)` por `LocationsOverlap(...)` (`:219`, função em `:248`): devolve verdadeiro se a vaga achada para o carregador antigo intersecta qualquer célula do carregador novo, no mesmo grid, usando o tamanho girado de cada item (`CalculateRotatedSize` pela rotação de cada endereço). A conta de interseção de retângulos está correta; fora de grid, cai na igualdade de endereço. Cobre o caso "bolso 1x3 meio vazio".
- Removida a guarda do convidado no Fika neste ramo (ver review do item 003).

## Teste em raid
- Rig 100% cheio + R: troca no mesmo lugar, com animação.
- Bolso 1x3/2x2 com carregador ocupando parte: troca sem derrubar no chão.
- Vaga livre sem interseção: recarga nativa com animação completa.
- Solo, host e convidado (este só com o Fika do item 030).
