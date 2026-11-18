# 002 — ReturnTime 120s e log do sorteio · Code Review 01

**Mod:** TRL-InsuranceControl
**As-Built:** [002-return-time-e-log-sorteio-05-asbuild.md](002-return-time-e-log-sorteio-05-asbuild.md)
**Data:** 2026-11-18T00:31:30Z

## Veredito

**Aprovado (0 🔴 · 0 🟡 · 2 🟢)**.

## Achados

### 🟢 CR-01-01 — Proteção contra `KeyNotFoundException` e `NullReferenceException`
- `RollForDeletePatch.Prefix` usa `TryGetValue` em `ReturnChancePercent`, trata `insuredItem == null` (`"(null)"`), e faz fallback (`return true`) caso `Configure` não tenha sido chamado.

### 🟢 CR-01-02 — Ordem de `ReturnTimeOverrideSeconds` no `OnLoad()`
- `cfg.ReturnTimeOverrideSeconds = 120` é aplicado antes de `Report("startup")`, garantindo que o log inicial já reflita `returnTimeOverride=120s`.

