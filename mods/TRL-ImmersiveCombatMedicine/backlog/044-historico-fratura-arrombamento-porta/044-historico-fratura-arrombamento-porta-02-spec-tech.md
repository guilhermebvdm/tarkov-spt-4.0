# 044 — Histórico de Fratura por Raid e Re-fratura ao Arrombar Porta — Spec Técnica

- **Item:** `044-historico-fratura-arrombamento-porta`
- **Mod:** `TRL-ImmersiveCombatMedicine`
- **Target / Fork:** `modded-V6`
- **Data:** 2026-12-08
- **Status:** 🔵 Em andamento
- **Spec funcional:** [044-historico-fratura-arrombamento-porta-01-spec.md](./044-historico-fratura-arrombamento-porta-01-spec.md)

---

## 1. Evidências do Assembly EFT e Fika.Core

Todas as afirmações abaixo seguem o padrão de prova (`.agents/conventions.md`):

### 1.1 Aplicação de fratura no EFT
- ✅ **Provado** (`references/eft-decompiled/Assembly-CSharp/EFT.HealthSystem/ActiveHealthController.cs:4135-4141`):
  ```csharp
  public void DoFracture(EBodyPart bodyPart)
  {
      if (base.IsAlive && base.DamageCoeff > 0f && (bodyPart == EBodyPart.LeftArm || bodyPart == EBodyPart.RightArm || bodyPart == EBodyPart.LeftLeg || bodyPart == EBodyPart.RightLeg) && !base.Dictionary_0[bodyPart].IsDestroyed)
      {
          AddEffect<Fracture>(bodyPart, 0f);
      }
  }
  ```
- ✅ **Provado** (`references/eft-decompiled/Assembly-CSharp/EFT.HealthSystem/ActiveHealthController.cs:3369`):
  `public Player Player;` expõe o dono diretamente sem reflexão.
- ✅ **Provado** (`references/eft-decompiled/Assembly-CSharp/EFT.HealthSystem/ActiveHealthController.cs:1440`):
  `protected class Fracture : GClass3008, GInterface342, ...` — a interface pública já utilizada pelo `TraumaEngine` (`TraumaEngine.cs:488`) para identificar fraturas em `EffectStartedEvent` é `GInterface342`.
- ✅ **Provado** (grep completo em `ActiveHealthController.cs` por `<Fracture>`): apenas 2 ocorrências no arquivo inteiro — linha `1886` (`method_16<Fracture>`, remoção médica) e linha `4139` (`AddEffect<Fracture>(bodyPart, 0f)` dentro de `DoFracture`). Logo, `DoFracture` é o entry point canônico de criação de fraturas em runtime (AP-04).

### 1.2 Ciclo de arrombamento de porta (Breach) no EFT e Fika
- ✅ **Provado** (`references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs:3058-3068`):
  ```csharp
  public void InteractWith(WorldInteractiveObject interactiveObject, InteractionResult interactionResult, Action callback)
  {
      if (interactionResult.InteractionType == EInteractionType.Breach)
      {
          method_18(interactiveObject, interactionResult, callback);
      }
      else
      {
          StartInteraction(interactiveObject, interactionResult, callback);
      }
  }
  ```
  Método **público, não-virtual e não-ofuscado** (evita `method_18`, atendendo AP-03 e AP-09).
- ✅ **Provado** (`references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs:1167,732,735`):
  - `public bool IsSprintEnabled => _player.Physical.Sprinting;`
  - `public BaseMovementState CurrentState { get; set; }`
  - `public BaseMovementState PreviousState { get; set; }`
- ✅ **Provado** (`references/eft-decompiled/Assembly-CSharp/SprintStateClass.cs:37-48`):
  Ao sair de `SprintStateClass` para iniciar outro estado (`BreachDoor` ou `Approach`), `Exit(toSameState: false)` chama `MovementContext.EnableSprint(enable: false)`. Portanto, no momento do impacto (`OnBreach`), `IsSprintEnabled` já é `false` — é obrigatório capturar o estado de sprint na entrada (`InteractWith`).
- ✅ **Provado** (`references/eft-decompiled/Assembly-CSharp/BreachDoorStateClass.cs:40-59`):
  ```csharp
  public override void ManualAnimatorMoveUpdate(float deltaTime)
  {
      ...
      if (!(NormalizedTime < KickTime) && !Bool_0)
      {
          Bool_0 = true;
          if (MovementContext.NextBreachResult)
          {
              MovementContext.ExecuteInteraction(Door_0, MovementContext.InteractionInfo.Result);
          }
          else
          {
              Door_0.FailBreach(MovementContext.TransformPosition);
          }
          MovementContext.OnBreach();
      }
  }
  ```
  `MovementContext.OnBreach()` (`MovementContext.cs:1633-1637`) é **público, não-virtual e não-ofuscado**, disparado exatamente 1 vez no instante do impacto (`NormalizedTime >= 0.45f`), tanto em sucesso quanto em falha.
- ✅ **Provado** (`references/fika-plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedBreachDoorState.cs:32`):
  `ObservedBreachDoorState` (espelhos remotos Fika) **também** chama `MovementContext.OnBreach()`. Logo, o filtro de autoridade local (`player.HealthController is ActiveHealthController` e `!player.IsAI`) é **obrigatório** (AP-02).

### 1.3 Ciclo de vida de raid e purga no `modded-V6`
- ✅ **Provado** (`mods/TRL-ImmersiveCombatMedicine/modded-V6/TRLImmersiveCombatMedicinePlugin.cs:856-892`):
  `OnRaidStartCleanup()` (prefix de `GameWorld.OnGameStarted`) executa `TraumaPurge.Audit(PhaseBefore)` → `TraumaState.ResetAll()` → `TraumaEngine.OnRaidStarted()` → `TraumaPurge.Audit(PhaseAfter)`.
- ✅ **Provado** (`mods/TRL-ImmersiveCombatMedicine/modded-V6/Patches/Medical/BandAidController.cs:1550`):
  Fim de raid (`GameWorld == null`) chama `TraumaState.ResetAll()`.
- ✅ **Provado** (`mods/TRL-ImmersiveCombatMedicine/modded-V6/Patches/Trauma/TraumaEngine.cs:205-214`):
  `ResetForNewRaidInternal()` limpa estado de raid quando `GameWorld == null` ou troca de mundo (transit).

---

## 2. Arquitetura da Solução

Novo arquivo: `mods/TRL-ImmersiveCombatMedicine/modded-V6/Patches/Trauma/FractureBreachHistory.cs`

### 2.1 Estrutura de Dados (leve, zero alocação no hot path)

```csharp
[Flags]
internal enum BreachFractureMask : byte
{
    None     = 0,
    RightLeg = 1 << 0,
    RightArm = 1 << 1
}
```

- `Dictionary<string, BreachFractureMask> _historyByProfileId`: guarda, por `ProfileId`, quais dos dois membros (`RightLeg`, `RightArm`) já sofreram fratura na raid atual.
- `Dictionary<string, PendingBreach> _pendingBreachByProfileId`: guarda `{ bool IsSprint; float ExpiresAt; }` capturado em `MovementContext.InteractWith` quando `InteractionType == EInteractionType.Breach`, com TTL curto (`4.0f` segundos) para evitar estado stale caso a animação seja interrompida antes de `OnBreach()` (AP-08).
- Propriedades de auditoria:
  - `internal static int ResidualHistoryCount => _historyByProfileId.Count;`
  - `internal static int ResidualPendingCount => _pendingBreachByProfileId.Count;`

### 2.2 Pontos de Registro do Histórico

1. **Postfix em `ActiveHealthController.DoFracture(EBodyPart bodyPart)`:**
   - Guard: `__instance?.Player != null`, `!__instance.Player.IsAI`, `GameWorld` ativo e não `HideoutGameWorld`.
   - Verifica se `bodyPart` é `EBodyPart.RightLeg` ou `EBodyPart.RightArm` e se a fratura realmente existe (`__instance.IsBodyPartBroken(bodyPart)` — garante que não registra se `DoFracture` deu no-op por membro destruído ou `DamageCoeff <= 0`).
   - Chama `FractureBreachHistory.RecordFracture(__instance.Player, bodyPart)`.
   - **Nota:** funciona independentemente de `ConfigTrauma2Enabled` estar ligado ou desligado.
2. **Spawn já fraturado / Reconciliação (`TraumaEngine.cs`):**
   - Em `TraumaEngine.TrackPlayer(Player p, bool establishing)` (`TraumaEngine.cs:403`): chama `FractureBreachHistory.RecordActiveFractures(p)` para humanos (`!p.IsAI`), cobrindo o corner case de spawn já fraturado vindo de raid anterior.
   - Em `TraumaEngine.OnEffectEvent`: quando `e is GInterface342 && e.State == EEffectState.Started` e `!rec.Player.IsAI`, chama `FractureBreachHistory.RecordFracture(rec.Player, e.BodyPart)` (idempotente com o postfix de `DoFracture`).

### 2.3 Detecção do Arrombamento e Re-fratura

1. **Prefix em `MovementContext.InteractWith(WorldInteractiveObject interactiveObject, InteractionResult interactionResult, Action callback)`:**
   - Guard: `interactionResult != null && interactionResult.InteractionType == EInteractionType.Breach`.
   - Resolve `Player` via `TraumaState.PlayerRef` (fallback `TraumaState.PlayerField`).
   - Guard: `player != null && !player.IsAI && TraumaEngine.IsOwnedHere(player)`.
   - Captura `bool isSprint = __instance.IsSprintEnabled || (__instance.CurrentState != null && __instance.CurrentState.Name == EPlayerState.Sprint);`
   - Grava `_pendingBreachByProfileId[player.ProfileId] = new PendingBreach { IsSprint = isSprint, ExpiresAt = Time.time + 4f };`.
2. **Postfix em `MovementContext.OnBreach()`:**
   - Guard de config: `ConfigMasterEnabled.Value && ConfigBreachRefractureEnabled.Value`.
   - Resolve `Player` via `TraumaState.PlayerRef` (fallback `TraumaState.PlayerField`).
   - Guard de autoridade / Fika / humano (AP-02):
     `if (player == null || player.IsAI || !(player.HealthController is ActiveHealthController ahc)) return;`
   - Guard de Hideout: `if (Singleton<GameWorld>.Instance is HideoutGameWorld) return;`
   - Determina se o breach foi correndo:
     - Tenta ler e **remover** (`Remove`) de `_pendingBreachByProfileId[player.ProfileId]`.
     - Se encontrado e `Time.time <= pending.ExpiresAt`, usa `pending.IsSprint`.
     - Fallback defensivo: `(__instance.PreviousState != null && __instance.PreviousState.Name == EPlayerState.Sprint)`.
   - Membro alvo: `EBodyPart targetPart = isSprint ? EBodyPart.RightArm : EBodyPart.RightLeg;`.
   - Verifica `FractureBreachHistory.HasFractureHistory(player.ProfileId, targetPart)`:
     - Se `true` e `ahc.IsAlive` e `!ahc.IsBodyPartBroken(targetPart)` e `!ahc.IsBodyPartDestroyed(targetPart)`:
       - Chama `ahc.DoFracture(targetPart);` (API canônica — AP-04).
       - Loga `ModLogger.LogInfo($"[FractureHistory] Re-fractured {targetPart} on door breach (sprint={isSprint}) for {player.ProfileId}");`.

### 2.4 Limpeza e Auditoria (AP-01 + Item 020)

- `FractureBreachHistory.ResetAll()` limpa `_historyByProfileId` e `_pendingBreachByProfileId`.
- Chamado em:
  1. `TraumaState.ResetAll()` (`TraumaState.cs`) — cobre início (`OnRaidStartCleanup`) e fim de raid (`BandAidController`).
  2. `TraumaEngine.ResetForNewRaidInternal()` (`TraumaEngine.cs`) — cobre fim de raid e transit pelo ciclo do `TraumaEngine`.
- `TraumaPurge.Audit(string phase)` (`TraumaPurge.cs`):
  - `ResidualPendingCount` entra no bloco **transitório** (sempre 0 em `before` e `after`).
  - `ResidualHistoryCount` entra no bloco `includeInjuryDerived` (deve ser 0 em `before`; em `after`, pode ser > 0 legitimamente apenas se o jogador spawnou já fraturado).

### 2.5 Configuração F12

Em `TRLImmersiveCombatMedicinePlugin.cs`:
- `public static ConfigEntry<bool> ConfigBreachRefractureEnabled;`
- Seção `"6. Trauma 2.0 (Consumidores)"`, key `"Breach Re-Fracture"`, default `true`.
- Descrição clara em PT-BR explicando o histórico por raid para perna direita (chute) e braço direito (breach correndo).

---

## 3. §9 — Conformidade com Skills e Antipatterns

| Check | Regra / AP | Status | Evidência / Mitigação |
|---|---|---|---|
| 1 | **AP-01** Raid lifecycle hooks | ✅ Atendido | `FractureBreachHistory.ResetAll()` chamado em `TraumaState.ResetAll()` (início e fim de raid) e `TraumaEngine.ResetForNewRaidInternal()` (saída/transit), + auditoria em `TraumaPurge.Audit`. |
| 2 | **AP-02** Filtro MainPlayer / Fika | ✅ Atendido | `ObservedBreachDoorState` chama `OnBreach()`; o patch valida `!player.IsAI && player.HealthController is ActiveHealthController`, bloqueando 100% os espelhos remotos Fika e bots. |
| 3 | **AP-03** Alvos virtuais/ofuscados | ✅ Atendido | Todos os 3 alvos Harmony (`ActiveHealthController.DoFracture`, `MovementContext.InteractWith`, `MovementContext.OnBreach`) são métodos **públicos, não-virtuais e não-ofuscados**. Nenhum `method_##` patcheado. |
| 4 | **AP-04** API canônica | ✅ Atendido | Re-fratura aplicada exclusivamente via `ActiveHealthController.DoFracture(EBodyPart)` (`ActiveHealthController.cs:4135`), disparando eventos nativos, HUD, áudio e sync Fika. |
| 5 | **AP-05** Semântica/defaults | ✅ Atendido | `ConfigBreachRefractureEnabled` (bool, default `true`), governado por `ConfigMasterEnabled`. Semântica de `RightLeg` (chute) vs `RightArm` (sprint breach) explicitada. |
| 6 | **AP-06** Validação | ⏳ Pendente pós-build | Build local com 0 erros/warnings + validação in-game listada no as-built. |
| 7 | **AP-07** Self-reentry | ✅ Atendido | `OnBreach` chama `DoFracture`, cujo postfix apenas grava um bit idempotente no `Dictionary` (nunca chama `DoFracture` ou `OnBreach`). Zero risco de recursão. |
| 8 | **AP-08** Estado stale em troca de contexto | ✅ Atendido | `_pendingBreachByProfileId` tem TTL de `4.0f` segundos e é consumido (`Remove`) no `OnBreach()`, além de limpo em `ResetAll()`. |
| 9 | **AP-09** Verificação no Assembly | ✅ Atendido | Todas as assinaturas copiadas diretamente de `references/eft-decompiled/` e `references/fika-plugin/`. |
| 10 | **AP-11** Pacotes Fika | ✅ N/A | Nenhum pacote de rede novo criado; `ActiveHealthController.DoFracture` usa o pipeline nativo do Fika. |
