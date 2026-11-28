# Backlog — LoadAmmoAnim

> Índice de itens de backlog. Cada linha aponta para uma pasta `NNN-<slug>/` com a spec funcional, técnica e revisões.

| # | Título | Resumo | Pasta | Status |
|---|---|---|---|---|
| 003 | v2-compatibilidade-e-otimizacoes | Otimizações de reflexão, compatibilidade com ContinuousLoadAmmo V2, segurança de ciclo de vida das mãos no AnimLoop e fork modded-V2. | [003-v2-compatibilidade-e-otimizacoes/](./003-v2-compatibilidade-e-otimizacoes/) | 🟡 |
| 002 | diagnostico-maos-vazias-carregador | Só diagnóstico: log [Hands-Diag:LoadAmmo] (LoadAmmoAnim + ContinuousLoadAmmo) para descobrir qual trava de mãos do EFT fica presa depois de encher um carregador. | [002-diagnostico-maos-vazias-carregador/](./002-diagnostico-maos-vazias-carregador/) | 🟡 |
| 001 | sync-animacao-recarga-invasao-raid | Animação de carregar munição em andamento não sincroniza pra quem invade a raid — pacotes só disparam nas bordas da própria ação, sem resync ao conectar. | [001-sync-animacao-recarga-invasao-raid/](./001-sync-animacao-recarga-invasao-raid/) | ⚪ |

## Legenda

- ⚪ Backlog · 🟡 Em progresso · 🟢 Entregue · 🔴 Cancelado

## Fluxo

1. `/add-backlog-item <mod> <descrição>` → cria entrada + invoca `/create-spec`
2. `/create-spec <ref>` → spec funcional (critérios de aceite + corner cases)
3. `/review-spec <ref>` → editor crítico da spec funcional
4. `/create-technical-spec <ref>` → pré-código com refs ao Assembly
5. `/review-technical-spec <ref>` → cria review-NN.md (incremental); resolver até zerar
6. `/code-mod <ref>` → implementa em `modded/`
