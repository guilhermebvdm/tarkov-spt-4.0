# 009 — Agachar e inclinar · Review técnica 01

**Mod:** TRL-Mobility
**Spec técnica revisada:** [009-agachar-inclinar-02-spec-tech.md](009-agachar-inclinar-02-spec-tech.md)
**Data:** 2026-12-14
**Revisor:** Claude (sem subagente; ver pendência abaixo)

**Contadores:** 🔴 0 · 🟡 1 · 🟢 2

| ID | Sev. | Evidência | Problema | Tratamento |
|---|---|---|---|---|
| PA-01-01 | 🟡 | `PlayerPhysicalClass.cs:573-574` | Devolver a fórmula a um personagem já descartado ressuscitaria uma fórmula sobre dados descartados | ✅ Só devolve se `Func_0` ainda for a nossa |
| PA-01-02 | 🟢 | `PoseSpeedFeature.cs` | Mudar a chave de agachar ou de inclinar com o recurso ligado não mudaria o que já foi aplicado | ✅ As duas chaves reiniciam os dois recursos |
| PA-01-03 | 🟢 | `Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:261-274` | Quem assiste suaviza a postura com a velocidade do jogo dele | 📝 Registrado na spec funcional; sem pacote próprio (o 009 não precisa) |

Revisão independente: [review 02](009-agachar-inclinar-03-spec-tech-review-02.md).

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Review criada |
