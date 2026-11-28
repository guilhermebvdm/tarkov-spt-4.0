# 024 — Item vira "desconhecido" ao mover dentro de corpo compartilhado · As-Built

**Mod:** FIKA
**Spec funcional:** [024-item-desconhecido-apos-mover-corpo-01-spec.md](024-item-desconhecido-apos-mover-corpo-01-spec.md)
**Spec técnica:** [024-item-desconhecido-apos-mover-corpo-02-spec-tech.md](024-item-desconhecido-apos-mover-corpo-02-spec-tech.md)
**Última review técnica:** [024-item-desconhecido-apos-mover-corpo-03-spec-tech-review-01.md](024-item-desconhecido-apos-mover-corpo-03-spec-tech-review-01.md)
**Build inicial:** 2026-10-12

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod` e atualizado por `/apply-code-review`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `mods/FIKA/modded/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/StaleSearchKnowledgePatch.cs` | Harmony Postfix em `PlayerSearchControllerClass.IsItemKnown` — relaxa o match de endereço: item já presente em `Dictionary_0` (descoberto antes, em qualquer endereço) conta como conhecido mesmo se o endereço atual não bater com o gravado, corrigindo o cache ficar stale quando outro jogador move o item num corpo compartilhado. |
| MODIFICADO | `mods/FIKA/modded/Fika-Plugin/Fika.Core/FikaPlugin.cs` | Bump `FikaVersion`: `2.3.26` → `2.3.27`. |
| MODIFICADO | `mods/FIKA/modded/Fika-Plugin/Fika.Core/Fika.Core.csproj` | `<Version>` sincronizada: `2.3.26` → `2.3.27`. |

## PA-NN-MM resolvidos durante o build

N/A — os 3 achados da review técnica 01 (`PA-01-01`, `PA-01-02`, `PA-01-03`) foram todos resolvidos diretamente na spec técnica (correções de documentação em §6/§7/§9) **antes** deste `/code-mod` rodar, não durante a implementação em si. O código escrito já nasceu refletindo o stub pós-review (idêntico ao de §5, sem mudanças). Ver [03-spec-tech-review-01.md](024-item-desconhecido-apos-mover-corpo-03-spec-tech-review-01.md).

## Mudanças posteriores

(vazio inicialmente — preenchido por `/apply-code-review`)

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-12 | Build concluído via `/code-mod`. Causa raiz confirmada por leitura direta do Assembly (sem necessidade de log real — ver spec técnica §1.1/§1.3). Pendente: `/compile-mod`, `/code-review`, validação in-game (ver checklist §8 da spec técnica). |
