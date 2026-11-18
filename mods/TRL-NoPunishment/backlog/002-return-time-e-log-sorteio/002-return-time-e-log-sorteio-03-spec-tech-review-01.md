# 002 — ReturnTime 120s e log do sorteio · Review Técnica 01

**Mod:** TRL-InsuranceControl
**Spec técnica:** [002-return-time-e-log-sorteio-02-spec-tech.md](002-return-time-e-log-sorteio-02-spec-tech.md)
**Data:** 2026-11-18T00:30:00Z

## Veredito

**Aprovada com observações (0 🔴 · 1 🟡 · 1 🟢)** — pronta para implementação.

## Achados

### 🟡 Risco 1 — `ReturnChancePercent` sem chave para um trader customizado
- **Descrição:** O código original faz `InsuranceConfig.ReturnChancePercent[traderId]` diretamente (`InsuranceController.cs:702`), o que lançaria `KeyNotFoundException` se um trader não estiver no dicionário.
- **Mitigação:** Usar `TryGetValue(traderId, out var traderReturnChance)` no patch e, se ausente, logar aviso e retornar `null` (ou `false`), evitando falha no `ProcessReturn()`.

### 🟢 Fidelidade ao RNG original
- `randomUtil.GetInt(0, 9999) / 100` e `returnChance >= traderReturnChance` preservam exatamente a semântica original de `InsuranceController.cs:698-703`.

