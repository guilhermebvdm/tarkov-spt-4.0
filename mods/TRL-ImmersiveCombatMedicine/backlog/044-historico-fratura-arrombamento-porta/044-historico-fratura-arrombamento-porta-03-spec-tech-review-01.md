# 044 — Revisão Técnica (Round 01)

- **Item:** `044-historico-fratura-arrombamento-porta`
- **Mod:** `TRL-ImmersiveCombatMedicine`
- **Target / Fork:** `modded-V6`
- **Data:** 2026-12-08
- **Spec revisada:** [044-historico-fratura-arrombamento-porta-02-spec-tech.md](./044-historico-fratura-arrombamento-porta-02-spec-tech.md)
- **Veredito:** ✅ Aprovado para implementação com 3 refinamentos não-bloqueadores (0 🔴).

---

## Achados

### PA-01-01 (🟡 Médio) — Filtrar `interactiveObject is Door` no Prefix de `MovementContext.InteractWith`
- **Evidência:** ✅ Provado (`references/eft-decompiled/Assembly-CSharp/EFT.Interactive/Trunk.cs:38`, `LootableContainer.cs:58`, `Switch.cs:110`): outros `WorldInteractiveObject` além de `Door` possuem `case EInteractionType.Breach`, mas apenas `Door` entra em `BreachDoorStateClass` e chama `MovementContext.OnBreach()`.
- **Risco:** Gravar `_pendingBreachByProfileId` para um objeto que não é `Door` deixaria uma entrada pendente até o TTL de 4s expirar.
- **Resolução:** No Prefix de `MovementContext.InteractWith`, adicionar `if (!(interactiveObject is EFT.Interactive.Door)) return;`.

### PA-01-02 (🟡 Médio) — Spawn já fraturado quando `ConfigTrauma2Enabled == false`
- **Evidência:** ✅ Provado (`mods/TRL-ImmersiveCombatMedicine/modded-V6/Patches/Trauma/TraumaEngine.cs:195`): `TraumaEngine.OnRaidStarted()` só chama `ActivateTracking` (e `TrackPlayer`) se `IsEngineEnabled()` for `true` (`ConfigMasterEnabled && ConfigTrauma2Enabled`).
- **Risco:** Se o jogador desligar `Enable Trauma 2.0` mas mantiver `Breach Re-Fracture` ligado e entrar na raid já com perna/braço direito fraturado, o histórico não capturaria a fratura inicial de spawn.
- **Resolução:** Adicionar `FractureBreachHistory.EnsureInitialScan(Player localPlayer)` com guarda booleana `_initialScanDone` (1× por raid, custo O(1), resetada em `ResetAll()`), chamado no `TRLImmersiveCombatMedicinePlugin.Update()` logo onde `meLocal` já é resolvido (`TRLImmersiveCombatMedicinePlugin.cs:901`).

### PA-01-03 (🟢 Baixo) — Guarda de `ProfileId` nulo/vazio e trade-off da detecção de sprint breach
- **Evidência:** `Dictionary<string, ...>` lança `ArgumentNullException` se `player.ProfileId` for `null`.
- **Trade-off explícito (Sprint Breach):** Se o jogador soltar a tecla de sprint antes de apertar a interação `Breach`, `IsSprintEnabled` já será `false` em `InteractWith` e o jogo executará a animação de chute (perna direita), casando com o membro `RightLeg`. Se apertar `Breach` enquanto corre (`IsSprintEnabled == true` ou `CurrentState.Name == EPlayerState.Sprint`), o jogo executa a ombrada (braço direito), casando com `RightArm`.
- **Resolução:** Validar `string.IsNullOrEmpty(profileId)` em todos os métodos públicos/internos de `FractureBreachHistory`.

---

## Resumo de Severidade

| Severidade | Quantidade |
|---|---|
| 🔴 Bloqueador | 0 |
| 🟡 Médio | 2 (PA-01-01, PA-01-02 — incorporados na implementação) |
| 🟢 Baixo | 1 (PA-01-03 — incorporado na implementação) |
