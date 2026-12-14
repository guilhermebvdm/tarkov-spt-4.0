# 044 — Code Review (Round 01)

- **Item:** `044-historico-fratura-arrombamento-porta`
- **Mod:** `TRL-ImmersiveCombatMedicine`
- **Target / Fork:** `modded-V6`
- **Data:** 2026-12-08

---

## Achados

- [x] **CR-01-01 (🟡 Segurança / Null-safety)** — `TraumaEngine.cs` (`OnEffectEvent`): `rec.Player.IsAI` acessava `rec.Player` sem checar `rec.Player != null` (em caso de jogador destruído durante teardown de efeito).
  - **Status:** ✅ Aplicado (`rec.Player != null && !rec.Player.IsAI`).
- [x] **CR-01-02 (🟢 Observabilidade)** — `FractureBreachHistory.cs` (`MovementContextOnBreachPatch`): o log `"Re-fractured ..."` rodava incondicionalmente após `ahc.DoFracture(targetPart)`, mesmo se `DoFracture` fosse no-op (ex.: `DamageCoeff <= 0f`).
  - **Status:** ✅ Aplicado (loga apenas quando `ahc.IsBodyPartBroken(targetPart)` confirma aplicação).
- [x] **CR-01-03 (🟡 Inicialização)** — `FractureBreachHistory.cs` (`EnsureInitialScan`): `_initialScanDone` podia ser marcado `true` caso `MainPlayer` existisse com `ProfileId` ainda nulo/vazio no frame inicial.
  - **Status:** ✅ Aplicado (exige `!string.IsNullOrEmpty(localPlayer.ProfileId)` antes de setar `_initialScanDone = true`).

---

## Verificação das Categorias

- **Lifecycle / Leaks:** `ResetAll()` chamado em `TraumaState.ResetAll()` (início e fim de raid) e `TraumaEngine.ResetForNewRaidInternal()`, sem referências a `Player` armazenadas em coleções estáticas (chaves são `string ProfileId`). ✅
- **Fika / Autoridade:** `ObservedBreachDoorState` filtrado por `player.HealthController is ActiveHealthController` e `!player.IsAI`. ✅
- **Performance:** Zero alocação no `Update()` (`EnsureInitialScan` faz 1 check booleano após o primeiro frame da raid); zero patch em método por frame. ✅
