# 001 — Bloquear punições ClientLog · Review Técnica 01

**Mod:** TRL-InsuranceControl
**Spec técnica:** [001-bloquear-punicoes-clientlog-02-spec-tech.md](001-bloquear-punicoes-clientlog-02-spec-tech.md)
**Data:** 2026-11-17T23:52:00Z

## Veredito

**Aprovada com observações (0 🔴 · 2 🟡 · 1 🟢)** — pronta para implementação.

## Achados

### 🟡 Risco 1 — Falta de observabilidade quando o bloqueio é acionado em runtime
- **Descrição:** O stub de `HandleClientLogPatch.Prefix()` apenas retorna `false` silenciosamente. Se `/singleplayer/log` receber `"-1"` in-game, não há registro no log confirmando que o bloqueio interceptou a chamada (o usuário só verá que o `InsuranceDiagnostic` não emitiu `CHANGED`).
- **Recomendação:** Opcionalmente manter simples (sem depender de DI estática no `Prefix`, evitando estado global desnecessário), ou registrar uma única vez via flag estática/`Interlocked.Exchange` ou `Console.WriteLine`? Melhor evitar `Console.WriteLine` solto e manter o `Prefix()` puro (`return false`), deixando o `OnLoad()` logar claramente via `ISptLogger` que o patch foi aplicado. O `InsuranceDiagnostic` já comprova em runtime se houve alteração no `InsuranceConfig`.

### 🟡 Risco 2 — Assinatura / nome do método no fork `SP-Tushonka`
- **Descrição:** A spec foi validada contra `references/spt-source` (`sp-tarkov/server-csharp` 4.0.13). Como o clone de `SP-Tushonka/server-csharp` falhou no `add-mod.sh`, há risco de o fork usar nome de método diferente ou ter outra chamada de punição.
- **Mitigação na spec:** `OnLoad()` envolve `Enable()` em `try/catch` e loga erro explícito caso `TargetMethod` seja `null`, e `InsuranceDiagnostic` permanece ativo para detectar qualquer alteração residual no `InsuranceConfig`.

### 🟢 Conformidade com `AbstractPatch`
- `AbstractPatch` está em `SPTarkov.Reflection.Patching` (`AbstractPatch.cs:12`), usa `[PatchPrefix]` (`Attributes.cs:7`) e é habilitado por `Enable()` (`AbstractPatch.cs:100`). Assinatura e referência estão exatas.

