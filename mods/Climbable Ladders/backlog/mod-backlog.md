# Backlog — Climbable Ladders

> Índice de itens de backlog. Cada linha aponta para uma pasta `NNN-<slug>/` com a spec funcional, técnica e revisões.

| # | Título | Resumo | Pasta | Status |
|---|---|---|---|---|
| 006 | fix-slide-entrada-escada | Personagem sofre queda livre/slide ao entrar na escada: ancoragem ativa no degrau de entrada, desarmamento imediato no giro de 180° com desbloqueio de inventário (`StateLocksInventory = false`) e free look automático com mouse na escada. | [006-fix-slide-entrada-escada/](./006-fix-slide-entrada-escada/) | 🟢 |
| 005 | headless-sync-escada | Headless não deve gastar CPU com o corpo procedural da escada, mas o sync entre jogadores (Enter/Exit/ângulo) precisa continuar intacto; auditar a classe de sync (FikaHandler/pacotes) contra o headless e o guia de pacotes FIKA (AP-11). | [005-headless-sync-escada/](./005-headless-sync-escada/) | ⚪ |
| 004 | diag-etapa-pedido-maos-travado | Só diagnóstico: logar em qual etapa do pedido de arma (dispensar controle de mãos vazio ou criar controle da arma) o ProcessStatus fica Scheduled sem callback. Sem mudar comportamento. | [004-diag-etapa-pedido-maos-travado/](./004-diag-etapa-pedido-maos-travado/) | 🟢 |
| 003 | reequip-apos-vault-saida-escada | Arma não volta ao sair da escada: (1) `ObservedPlayerLadderController` enviava `DropPacket` reverso ao chamar `HideWeapon`/`RevealWeapon` em `ObservedPlayer`, matando o `EmptyHandsController` do escalador (`Class1262/Finished`); (2) `RestoreWeaponWhenReady` checava vault antes do Animator entrar em `ClimbUp`. | [003-reequip-apos-vault-saida-escada/](./003-reequip-apos-vault-saida-escada/) | 🟢 |
| 002 | diag-maos-travadas-escada | Só diagnóstico: logar [Hands-Diag:Ladders] (estado das mãos/EFT no fim da ação, resultado do reequip, mão vazia) para descobrir qual trava prende a arma ao sair da escada. Sem mudar comportamento. | [002-diag-maos-travadas-escada/](./002-diag-maos-travadas-escada/) | 🟢 |
| 001 | sync-escada-invasao-raid | Estado de escada (subindo/descendo) só é sincronizado nas bordas da ação e nunca reenviado; jogador que invade uma raid em andamento enquanto outro já está numa escada não recebe esse estado. | [001-sync-escada-invasao-raid/](./001-sync-escada-invasao-raid/) | ⚪ |

## Legenda

- ⚪ Backlog · 🟡 Em progresso · 🟢 Entregue · 🔴 Cancelado

## Fluxo

1. `/add-backlog-item <mod> <descrição>` → cria entrada + invoca `/create-spec`
2. `/create-spec <ref>` → spec funcional (critérios de aceite + corner cases)
3. `/review-spec <ref>` → editor crítico da spec funcional
4. `/create-technical-spec <ref>` → pré-código com refs ao Assembly
5. `/review-technical-spec <ref>` → cria review-NN.md (incremental); resolver até zerar
6. `/code-mod <ref>` → implementa em `modded/`
