# 044 — Histórico de Fratura por Raid e Re-fratura ao Arrombar Porta — As-Built

- **Item:** `044-historico-fratura-arrombamento-porta`
- **Mod:** `TRL-ImmersiveCombatMedicine`
- **Target / Fork:** `modded-V6`
- **Versão:** `1.31.0` (bump SemVer sincronizado em `TRLImmersiveCombatMedicinePlugin.cs` e `TRL-ImmersiveCombatMedicine.csproj`)
- **Data:** 2026-12-08
- **Status:** 🟡 Compilado (validação in-game pendente)

---

## 1. Arquivos Criados e Modificados

| Arquivo | Tipo | Resumo |
|---|---|---|
| `modded-V6/Patches/Trauma/FractureBreachHistory.cs` | Novo | Estado por raid (`_historyByProfileId`, `_pendingBreachByProfileId`), 3 patches Harmony (`ActiveHealthController.DoFracture`, `MovementContext.InteractWith`, `MovementContext.OnBreach`), guarda Fika/humanos/Hideout e reset idempotente. |
| `modded-V6/TRLImmersiveCombatMedicinePlugin.cs` | Editado | Bump `1.30.41` → `1.31.0`, nova config F12 `Breach Re-Fracture` (default `true`, seção `6. Trauma 2.0 (Consumidores)`) e chamada `FractureBreachHistory.EnsureInitialScan(meLocal)` no `Update()`. |
| `modded-V6/TRL-ImmersiveCombatMedicine.csproj` | Editado | Bump `<Version>1.30.15</Version>` → `<Version>1.31.0</Version>` (sincronizado com `Plugin.cs`). |
| `modded-V6/Patches/Trauma/TraumaState.cs` | Editado | Adicionado `FractureBreachHistory.ResetAll()` em `TraumaState.ResetAll()`. |
| `modded-V6/Patches/Trauma/TraumaEngine.cs` | Editado | Adicionado `FractureBreachHistory.ResetAll()` em `ResetForNewRaidInternal()`, `RecordActiveFractures(p)` em `TrackPlayer(...)` e `RecordFracture(...)` em `OnEffectEvent(...)`. |
| `modded-V6/Patches/Trauma/TraumaPurge.cs` | Editado | Auditoria de resíduo para `breachPending` (transitório) e `fractureHistory` (derivado de ferimento). |

---

## 2. Build Local

- **Comando:** `dotnet build mods/TRL-ImmersiveCombatMedicine/modded-V6/TRL-ImmersiveCombatMedicine.csproj -c Release --nologo`
- **Resultado:** ✅ Sucesso — **0 Erros**, 0 Warnings nos arquivos tocados (5 warnings pré-existentes em outros arquivos).
- **Artefato local:** `mods/TRL-ImmersiveCombatMedicine/builds/V6-1.31.0/TRLImmersiveCombatMedicine.dll` (pasta do jogo não modificada).

---

## 3. Roteiro de Validação In-Game (AP-06)

- [ ] **V1 — Perna direita + tala + chute:** Quebrar perna direita, usar tala, chutar porta (aberta ou trancada) → confirma nova fratura na perna direita no momento do chute e log `[FractureHistory] Re-fractured RightLeg on door breach (sprint=False)`.
- [ ] **V2 — Braço direito + tala + breach correndo:** Quebrar braço direito, usar tala, arrombar porta correndo (sprint) → confirma nova fratura no braço direito no impacto e log `[FractureHistory] Re-fractured RightArm on door breach (sprint=True)`.
- [ ] **V3 — Isolamento:** Quebrar perna/braço esquerdo → arrombar porta não quebra nada. Quebrar apenas braço direito → chute parado não quebra nada. Quebrar apenas perna direita → breach correndo não quebra nada.
- [ ] **V4 — Limpeza entre raids:** Sair da raid e iniciar a próxima → log `[Trauma2] purge raid-start-before: clean` e arrombar porta sem nova fratura não quebra osso.
- [ ] **V5 — Fika coop:** Outro jogador arrombando porta não afeta o jogador local.
