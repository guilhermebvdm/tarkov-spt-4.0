# Backlog — SPT-ContinuousLoadAmmo

> Índice de itens de backlog. Cada linha aponta para uma pasta `NNN-<slug>/` com a spec funcional, técnica, revisões e as-built.

| # | Título | Resumo | Fork/Target | Pasta | Status |
|---|---|---|---|---|---|
| 002 | Freeze ao mexer em mag de caixa do mapa | O jogo congela por completo ao carregar/descarregar um carregador que está numa caixa do mapa (stash fixo): o laço de `IsAtReachablePlace` sobe até a raiz `OwnerItself` e nunca termina. | modded-V2 | [002-freeze-mag-caixa-mapa/](./002-freeze-mag-caixa-mapa/) | 🟡 Em andamento |
| 001 | v2-otimizacoes-estabilidade | Refatoração arquitetural para o fork V2: eliminação de varredura reflexiva por frame em `IsLoadAmmoAnimActiveOrPending`, proteção contra soft-lock em `ScreensPatches`, tratamento defensivo em patches assíncronos e otimização zero-alloc na checagem de containers. | modded-V2 | [001-v2-otimizacoes-estabilidade/](./001-v2-otimizacoes-estabilidade/) | 🟡 Em andamento |

## Legenda

- ⚪ Backlog · 🟡 Em andamento (aguardando implementação / validação in-game) · 🟢 Entregue (apenas após validação e aprovação do usuário) · 🔴 Cancelado

## Regras Obrigatórias do Workflow

1. **Validação in-game mandatória:** Nenhum item pode ser marcado como `🟢 Entregue` / `Concluído` sem confirmação e aprovação explícita do usuário após teste in-raid.
2. **Isolamento de Fork:** Todas as modificações deste item miram estritamente o fork `modded-V2/`.
3. **Ciclo de Artefatos:** `01-spec.md` $\rightarrow$ `02-spec-tech.md` $\rightarrow$ `03-spec-tech-review-01.md` $\rightarrow$ Código em `modded-V2/` $\rightarrow$ `04-code-review-01.md` $\rightarrow$ `05-asbuild.md`.

