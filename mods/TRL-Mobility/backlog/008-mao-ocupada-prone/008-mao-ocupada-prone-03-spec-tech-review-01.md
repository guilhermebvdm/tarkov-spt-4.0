# 008 — Mão ocupada em prone · Review técnica 01

**Mod:** TRL-Mobility
**Spec técnica revisada:** [008-mao-ocupada-prone-02-spec-tech.md](008-mao-ocupada-prone-02-spec-tech.md)
**Data:** 2026-12-14
**Revisor:** Claude (item pequeno, porte direto de um comportamento conhecido; sem subagente)

**Contadores:** 🔴 0 · 🟡 0 · 🟢 2

| ID | Sev. | Evidência | Problema | Tratamento |
|---|---|---|---|---|
| PA-01-01 | 🟢 | `Features/ProneHandsBusyFeature.cs` | Faltava `using SPT.Reflection.Patching` (erro de compilação na primeira tentativa) | ✅ Corrigido; compila |
| PA-01-02 | 🟢 | `EFT/MovementState.cs:164-172` | O prefix zera o vetor antes de `BlendMotion`, gravidade e limites; deitado não há queda, como já registrava o mod antigo | 📝 Mantido |

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Review criada |
