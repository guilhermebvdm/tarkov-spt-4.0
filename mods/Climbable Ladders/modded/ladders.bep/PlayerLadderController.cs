using System;
using System.Collections;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

using UnityEngine;
using EFT;
using EFT.Interactive;

using tarkin.ladders.shared;
using Comfort.Common;

namespace tarkin.ladders.bep
{
    [DefaultExecutionOrder(100)] // after Player
    public class PlayerLadderController : MonoBehaviour
    {
        public Player Player => player;
        public Ladder Ladder => ladder;

        Player player;
        Ladder ladder;

        private const float BaseClimbSpeed = 1.2f;
        private const float BaseArmSpace = 0.49f;
        private const float XOffset = 0f;
        private const float CharacterControllerRadius = 0.25f;

        private const float RungSpeedVariation = 0.25f;
        private const float SideSwayAmount = 0.01f;
        private const float LeanSwayAmount = 0.3f;

        private const float ClimbStaminaDrainRate = 2f;
        private const float HoldStaminaDrainRate = 0.1f; // small drain to prevent regeneration while idle

        private float distanceSinceLastPainCheck = 0f;
        private const float PainDistanceThreshold = 0.5f; // Apply damage every 0.5 meters climbed
        private const float BrokenArmClimbDamage = 2f;

        private readonly CancellationTokenSource _destroyCts = new CancellationTokenSource();
        private bool isTransitioning = true;
        private Vector3? transitionAnchorPos;

        private float originalCapsuleColliderRadius;

        ProceduralLadderBody proceduralBody;

        private float ladderArmSpace;

        private Vector2 inputAxes;

        private float rollAngle = 0f;
        private float rollVelocity = 0f;
        private const float RollSpeed = 333f;
        private const float RollDeceleration = 0.35f;
        private float cachedInventoryWeightFactor = 0f;

        // ref: 002 — diagnóstico [Hands-Diag:Ladders]: primeiro motivo de saída vence
        private string diagExitReason;
        private float diagEntryHeight;

        private void MarkExit(string reason)
        {
            if (diagExitReason == null)
                diagExitReason = reason;
        }

        private bool IsBarMode => ladder.RungCount == 1;

        public static event Action<PlayerLadderController> OnPlayerLadderControllerInit;
        public event Action OnProceduralBodyCreate;
        public event Action OnProceduralBodyDestroy;
        public event Action<float> OnBarAngleChanged;

        static float CalculateArmSpace(Ladder ladder)
        {
            float tiltY = ladder.transform.forward.y;
            float sensitivity = 1.5f;
            float slopeFactor = 1.0f - (tiltY * sensitivity);
            slopeFactor = Mathf.Clamp(slopeFactor, 0.2f, 3.0f);

            return slopeFactor * BaseArmSpace;
        }

        public void Init(Ladder ladder)
        {
            this.ladder = ladder;
            this.ladderArmSpace = CalculateArmSpace(ladder);

            player = GetComponent<Player>();

            diagEntryHeight = GetHeightOnLadder(player.Position); // ref: 002

            player.MovementContext.IsAxesIgnored = true;

            (player.HandsController as IFirearmHandsController)?.SetTriggerPressed(false);

            // Se houver interação prévia em andamento (ex: cura, recarga), avança antes de iniciar a transição
            if (player.HandsController != null && player.HandsController.IsInInteraction())
            {
                try { player.FastForwardCurrentOperations(); } catch { }
            }

            player.MovementContext.SetPoseLevel(1f);

            _ = Transition(_destroyCts.Token);

            player.RestoreRibcageScale();

            if (player.CharacterController.GetCollider() is CapsuleCollider capsuleCollider)
            {
                originalCapsuleColliderRadius = capsuleCollider.radius;
                capsuleCollider.radius = CharacterControllerRadius;
            }

            Patch_Physical_CanClimb.OverrideCanClimb = true;
            Patch_Physical_CanVault.OverrideCanVault = true;
            cachedInventoryWeightFactor = Mathf.Clamp01(Mathf.InverseLerp(20, 60, player.InventoryController?.TotalWeight() ?? 0f));

            player.OnPlayerDead += OnPlayerDead;

            Patch_MoveInputTranslator_TranslateAxes.Subscribe(player, OnPlayerInput);

            OnPlayerLadderControllerInit?.Invoke(this);
        }

        private void OnPlayerInput(Player player, ref float[] axes)
        {
            if (axes == null || axes.Length < 2) // not sure if this can actually happen
                return;
            inputAxes = new Vector2(axes[0], axes[1]);

            // ref: 006 — Libera o movimento livre da cabeça (free look) na escada com o mouse
            // sem precisar segurar o botão do scroll
            if (!isTransitioning && axes.Length >= 6)
            {
                if (Mathf.Approximately(axes[4], 0f) && Mathf.Approximately(axes[5], 0f))
                {
                    axes[4] = axes[2];
                    axes[5] = axes[3];

                    // Garante que ambos sejam não-nulos para a FSM do Player ativar _mouseLookControl
                    if (Mathf.Abs(axes[4]) > 0.0001f && Mathf.Abs(axes[5]) < 0.0001f)
                    {
                        axes[5] = 0.0001f;
                    }
                    else if (Mathf.Abs(axes[5]) > 0.0001f && Mathf.Abs(axes[4]) < 0.0001f)
                    {
                        axes[4] = 0.0001f;
                    }
                }
            }
        }

        private void OnPlayerDead(Player player, IPlayer lastAggressor, DamageInfo damageInfo, EBodyPart part)
        {
            MarkExit("morte");
            Destroy(this);
        }

        void UpdateBarRoll()
        {
            float input = inputAxes.x;

            Transform centerOfMass = player.PlayerBones.Pelvis.Original;
            Transform pivotPoint = ladder.transform;
            Vector3 rotationAxis = ladder.transform.right;

            Vector3 currentComDirection = centerOfMass.position - pivotPoint.position;
            float currentMassAngle = Vector3.SignedAngle(Vector3.down, currentComDirection, rotationAxis);
            float leverArmDistance = currentComDirection.magnitude;

            float gravityAcceleration = Mathf.Sin(currentMassAngle * Mathf.Deg2Rad) * (Physics.gravity.y * 130f * leverArmDistance);

            float inputAcceleration = input * RollSpeed;

            rollVelocity += (gravityAcceleration + inputAcceleration) * Time.deltaTime;

            float friction = 0.8f;
            rollVelocity = Mathf.Lerp(rollVelocity, 0f, Time.deltaTime * friction);

            rollAngle += rollVelocity * Time.deltaTime;

            OnBarAngleChanged?.Invoke(rollAngle);
        }

        void LateUpdate()
        {
            if (!player.HandsIsEmpty)
                return;

            if (proceduralBody == null)
            {
                proceduralBody = new ProceduralLadderBody(player, ladder);
                OnProceduralBodyCreate?.Invoke();
            }

            proceduralBody.Update(rollAngle);
        }

        async Task Transition(CancellationToken cToken)
        {
            try
            {
                isTransitioning = true;
                player.MovementContext.SetCharacterMovementSpeed(0, true);

                Vector3 targetWorldPos = GetWorldPositionAtHeight(GetHeightOnLadder(player.Position));

                targetWorldPos.y = Mathf.Min(player.Position.y, ladder.transform.position.y + ladder.MaxHeight - 1.5f);

                // ref: 006 — Inicia o desarmamento IMEDIATAMENTE no início da transição,
                // permitindo que o personagem guarde a arma enquanto gira 180° e se posiciona na escada
                player.HideWeapon();

                InteractionParameters interactionParameters = new InteractionParameters
                {
                    InteractionPosition = targetWorldPos,
                    Grip = null,
                    AnimationId = 0,
                    ViewTarget = targetWorldPos - ladder.transform.forward,
                    Snap = true,
                    RotationMode = WorldInteractiveObject.ERotationInterpolationMode.ViewTargetWithZeroPitch,
                    BlockChangePosLevel = true
                };
                player.MovementContext.InteractionParameters = interactionParameters;


                // ref: CR-01-01 Garante que desarmamento anterior foi completado antes de assumir o ApproachState
                if (player.HandsController != null && player.HandsController.IsInInteraction())
                {
                    try { player.FastForwardCurrentOperations(); } catch { }
                }

                ApproachState approachStateClass = null;
                IPlayerStateContainerBehaviour[] getInitedMovementState = player.MovementContext.GetInitedMovementState;
                for (int i = 0; i < getInitedMovementState.Length; i++)
                {
                    if (getInitedMovementState[i].EncapsulatedState is ApproachState approachStateClass2)
                    {
                        approachStateClass = approachStateClass2;
                        player.MovementContext.OverrideState(approachStateClass);
                        // Garante que o inventário/mãos não fiquem bloqueados pelo ApproachState durante o giro
                        player.MovementContext.StateLocksInventory = false;
                        break;
                    }
                }

                if (approachStateClass == null)
                    return;

                while (!approachStateClass.ApproachDone)
                {
                    cToken.ThrowIfCancellationRequested();
                    await Task.Yield();
                }

                player.MovementContext.ExitOverridenState();

                // ref: 006 — Ancoragem ativa no ponto de entrada da escada para evitar slide/queda livre enquanto a arma é guardada
                transitionAnchorPos = targetWorldPos;
                player.Position = targetWorldPos;
                player.MovementContext.ResetFlying();
                player.MovementContext.IsGrounded = true;
                player.MovementContext.SetCharacterMovementSpeed(0, true);
                player.MovementContext.InputMotionBeforeLimit = Vector2.zero;
                player.MovementContext.InputMotion = Vector2.zero;

                if (!player.HandsIsEmpty && (player.HandsController == null || !player.HandsController.IsInInteraction()))
                {
                    player.HideWeapon();
                }

                float waitEmptyTimer = 0f;
                while (!player.HandsIsEmpty)
                {
                    cToken.ThrowIfCancellationRequested();
                    player.Position = targetWorldPos;
                    player.MovementContext.ResetFlying();
                    player.MovementContext.IsGrounded = true;

                    waitEmptyTimer += Time.deltaTime;
                    if (waitEmptyTimer > 1.2f)
                    {
                        try { player.FastForwardCurrentOperations(); } catch { }
                    }
                    if (waitEmptyTimer > 2.5f)
                    {
                        Plugin.Logger.LogWarning("[PlayerLadderController] Desarmamento excedeu 2.5s, acionando ForceResetToEmptyHands defensivo...");
                        ForceResetToEmptyHands(player);
                        break;
                    }
                    await Task.Yield();
                }

                if (player.Position.y < ladder.transform.position.y - 2f)
                {
                    player.MovementContext.InputMotionBeforeLimit = Vector2.zero;
                    player.MovementContext.InputMotion = Vector2.zero;
                    player.Jump();
                    await Task.Yield();
                }

                player.ChangeSpeed(1000);
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError($"Error during Transition: {ex}");
                MarkExit("erro-transicao");
                Destroy(this);
            }
            finally
            {
                transitionAnchorPos = null;
                isTransitioning = false;

                if (player.MovementContext.OverridenState is ApproachState)
                    player.MovementContext.ExitOverridenState();
            }
        }

        private float GetHeightOnLadder(Vector3 referencePosition)
        {
            Vector3 vectorFromBase = referencePosition - ladder.transform.position;
            return Vector3.Dot(vectorFromBase, ladder.transform.up);
        }

        private Vector3 GetWorldPositionAtHeight(float height)
        {
            float clampedHeight = Mathf.Min(height, ladder.MaxHeight - 1f);

            float sway = Mathf.Sin(clampedHeight / ladder.RungSpacing * Mathf.PI) * SideSwayAmount;

            Vector3 result = ladder.transform.position
                 + (ladder.transform.right * (XOffset + sway))
                 + (ladder.transform.up * clampedHeight)
                 + (ladder.transform.forward * ladderArmSpace);

            result.y = Mathf.Max(ladder.transform.position.y - 1.8f, result.y);

            return result;
        }

        void Update()
        {
            if (ladder == null)
            {
                MarkExit("ladder-nula");
                Destroy(this);
                return;
            }

            if (Input.GetKeyUp(KeyCode.Space))
            {
                MarkExit("space");
                player.Move(inputAxes);
                Destroy(this);
                return;
            }

            if (isTransitioning)
            {
                // ref: 006 — Durante a transição pós-ApproachDone, mantém o boneco fixo no ponto de entrada enquanto a arma é guardada
                if (transitionAnchorPos.HasValue)
                {
                    player.Position = transitionAnchorPos.Value;
                    player.MovementContext.IsGrounded = true;
                    player.MovementContext.ResetFlying();
                    player.MovementContext.SetCharacterMovementSpeed(0, true);
                    player.MovementContext.InputMotionBeforeLimit = Vector2.zero;
                    player.MovementContext.InputMotion = Vector2.zero;
                }
                return;
            } 
            
            if (IsBarMode)
                UpdateBarRoll();
            else
                rollAngle = 0f;

            player.MovementContext.IsGrounded = true;

            if (player.MovementContext.CurrentState is JumpStateClass jumpState)
                jumpState.Float_10 = 999f;
            else
                player.MovementContext.ResetFlying();

            player.MovementContext.SetPoseLevel(1f);

            float currentHeight = GetHeightOnLadder(player.Position);

            float inputDir = inputAxes.y;

            if (TryExit(currentHeight, inputDir))
            {
                MarkExit(inputDir > 0f ? "topo" : "base");
                Destroy(this);
                return;
            }

            float rungPhase = (currentHeight % ladder.RungSpacing) / ladder.RungSpacing;
            float rungSpeedFactor = 1f - RungSpeedVariation * Mathf.Cos(rungPhase * Mathf.PI * 2f);

            float inventoryWeightFactor = cachedInventoryWeightFactor;

            bool isMoving = Mathf.Abs(inputDir) > 0.05f;
            float drainRate = isMoving ? ClimbStaminaDrainRate * Mathf.Lerp(1f, 2f, inventoryWeightFactor) : HoldStaminaDrainRate;
            player.Physical.ConsumeAsMelee(drainRate * Time.deltaTime);

            float currentSpeed = BaseClimbSpeed * Mathf.Lerp(1f, 0.5f, inventoryWeightFactor);

            if (Input.GetKey(KeyCode.LeftShift))
            {
                player.ChangeSpeed(1000);
#if DEBUG
                currentSpeed *= 3f;
#endif
            }

            if (player.Physical.Exhausted)
            {
                currentSpeed *= 0.5f;
            }

            currentSpeed *= inputDir;

            if (!IsBarMode)
                currentSpeed *= rungSpeedFactor;

            float scrollSpeedFactor = Mathf.Lerp(0.2f, 1f, player.MovementContext.RelativeSpeed);
            currentSpeed *= scrollSpeedFactor;

            float moveDelta = currentSpeed * Time.deltaTime;

            float desiredHeight = currentHeight + moveDelta;

            player.Position = GetWorldPositionAtHeight(desiredHeight);

            if (isMoving)
            {
                distanceSinceLastPainCheck += Mathf.Abs(moveDelta);
                if (distanceSinceLastPainCheck >= PainDistanceThreshold)
                {
                    ApplyBrokenArmPenalty();
                    distanceSinceLastPainCheck = 0f;
                }

                float targetTilt = -Mathf.Sin((desiredHeight / ladder.RungSpacing) * Mathf.PI + ladder.RungSpacing * 0.3f) * LeanSwayAmount;
                player.MovementContext.SetTilt(Mathf.MoveTowards(player.MovementContext.SmoothedTilt, targetTilt, Time.deltaTime * 5f), true);
            }
        }

        bool TryVaultingFakeForwardInput()
        {
            // bypass vaulting conditions of forward input
            player.InputDirection = new Vector2(0, 1f); // checked separately
            player.MovementContext.MovementDirection_1 = new Vector2(0, 1f); // checked separately (not using public setter because that does something to animator)

            try
            {
                Patch_ObstacleCalculatorModel_DistanceToMainObstacle.OverrideVaultObstacleDistance = true;
                return player.MovementContext.TryVaulting();
            }
            finally
            {
                Patch_ObstacleCalculatorModel_DistanceToMainObstacle.OverrideVaultObstacleDistance = false;
            }
        }

        bool TryExit(float currentHeight, float moveDir)
        {
            if (IsBarMode)
                return false;

            if (moveDir < -0.1f)
            {
                if (currentHeight + 0.5f < 0f)
                    return true;

                // ref: AUD-01-06 Gating de proximidade: só consulta a física se estiver próximo à base
                if (currentHeight < 1.0f && Physics.Raycast(player.Position + ladder.transform.forward * 0.35f, Vector3.down, 0.1f, LayerMaskController.TerrainLowPoly))
                {
                    return true;
                }
            }
            else if (moveDir > 0.1f)
            {
                if (currentHeight > ladder.MaxHeight - 1.2f)
                {
                    if (TryVaultingFakeForwardInput())
                        return true;
                }
            }

            return false;
        }

        private void ApplyBrokenArmPenalty()
        {
            bool leftArmDamaged = player.MovementContext.PhysicalConditionIs(EPhysicalCondition.LeftArmDamaged);
            bool rightArmDamaged = player.MovementContext.PhysicalConditionIs(EPhysicalCondition.RightArmDamaged);

            if (!leftArmDamaged && !rightArmDamaged)
                return;

            bool dealtDamage = false;

            if (leftArmDamaged)
            {
                player.ActiveHealthController.ApplyDamage(EBodyPart.LeftArm, BrokenArmClimbDamage, DamageHelper.FallDamage);
                player.ActiveHealthController?.DoWoundRelapse(PainDistanceThreshold, EBodyPart.LeftArm);
                dealtDamage = true;
            }

            if (rightArmDamaged)
            {
                player.ActiveHealthController.ApplyDamage(EBodyPart.RightArm, BrokenArmClimbDamage, DamageHelper.FallDamage);
                player.ActiveHealthController?.DoWoundRelapse(PainDistanceThreshold, EBodyPart.RightArm);
                dealtDamage = true;
            }

            if (dealtDamage && !player.MovementContext.PhysicalConditionIs(EPhysicalCondition.OnPainkillers))
            {
                player.Say(EPhraseTrigger.OnBeingHurt, demand: true);
            }
        }

        private static void ForceResetToEmptyHands(Player player)
        {
            if (player == null) return;
            try
            {
                if (player.HandsController != null && !(player.HandsController is Player.EmptyHandsController))
                {
                    try { player.ProceduralWeaponAnimation?.ClearPreviousWeapon(); } catch { }
                    player.DestroyController();
                }

                if (player.InventoryController is TraderControllerClass traderController && traderController.List_0 != null && traderController.List_0.Count > 0)
                {
                    var list = traderController.List_0;
                    for (int i = list.Count - 1; i >= 0; i--)
                    {
                        var evt = list[i];
                        if (evt is GEventArgs10 || evt is GEventArgs9)
                        {
                            try { traderController.RemoveActiveEvent(evt); } catch { }
                        }
                    }
                }

                player.ProcessStatus = Player.EProcessStatus.None;

                if (!player.HandsIsEmpty)
                {
                    try
                    {
                        player.SetEmptyHands(null);
                    }
                    catch (Exception ex)
                    {
                        Plugin.Logger.LogWarning($"[PlayerLadderController] SetEmptyHands on ForceReset: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogWarning($"[PlayerLadderController] ForceResetToEmptyHands: {ex.Message}");
            }
        }

        private static void EnsureHandsReadyForEquip(Player player)
        {
            if (player == null) return;

            try
            {
                // ref: 002 — estado de fila/status ANTES de qualquer normalização (para os avisos abaixo)
                string filaInicio = LadderHandsDiag.DescribeQueue(player);
                Player.EProcessStatus procInicio = player.ProcessStatus;

                // 1. Avança qualquer estado pendente do controller de mãos atual
                try { player.FastForwardCurrentOperations(); } catch { }

                // 1b. ref: 003 / 004 — Se EmptyHandsController já estiver encerrado (Destroyed == true ou Class1262/Finished),
                // chamar Drop(1f, callback) nele em TrySetLastEquippedWeapon travaria para sempre em M2 (Class1262.HideWeapon
                // apenas concatena o callback sem invocá-lo quando State == Finished, ref: Player.cs:1993-2004).
                // Destruir o controller zumbi zera player.HandsController = null (Player.cs:31676-31688), fazendo
                // Process<T, R>.Execute() (Player.cs:22514-22518) pular DropCurrentController e ir direto para CreateController (M4).
                if (player.HandsController is Player.EmptyHandsController emptyHands)
                {
                    var curOp = emptyHands.CurrentHandsOperation;
                    if (emptyHands.Destroyed || (curOp != null && curOp.State == Player.EOperationState.Finished))
                    {
                        Plugin.Logger.LogWarning($"[PlayerLadderController] Destruindo EmptyHandsController já encerrado antes de equipar (Destroyed={emptyHands.Destroyed}, Op={(curOp == null ? "null" : curOp.GetType().Name + "/" + curOp.State)}). [Hands-Diag:Ladders] fila={filaInicio}");
                        player.DestroyController();
                    }
                }

                // 2. Limpa quaisquer eventos travados de troca de arma na lista ativa do InventoryController (sem alocação LINQ)
                if (player.InventoryController is TraderControllerClass traderController && traderController.List_0 != null && traderController.List_0.Count > 0)
                {
                    var list = traderController.List_0;
                    int removedCount = 0;
                    for (int i = list.Count - 1; i >= 0; i--)
                    {
                        var evt = list[i];
                        if (evt is GEventArgs10 || evt is GEventArgs9)
                        {
                            try
                            {
                                traderController.RemoveActiveEvent(evt);
                                removedCount++;
                            }
                            catch { }
                        }
                    }
                    if (removedCount > 0)
                    {
                        Plugin.Logger.LogWarning($"[PlayerLadderController] Limpando {removedCount} evento(s) pendente(s) de inventário antes de equipar. [Hands-Diag:Ladders] fila={filaInicio}");
                    }
                }

                // 3. Normaliza o status de processo do jogador
                // Se o ProcessStatus estiver preso em Scheduled ou Internal, o EFT rejeita novos comandos de arma
                if (player.ProcessStatus != Player.EProcessStatus.None)
                {
                    Plugin.Logger.LogWarning($"[PlayerLadderController] Normalizando ProcessStatus ({player.ProcessStatus} -> None). [Hands-Diag:Ladders] inicio={procInicio} fila={filaInicio}");
                    player.ProcessStatus = Player.EProcessStatus.None;
                }
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogWarning($"[PlayerLadderController] EnsureHandsReadyForEquip: {ex.Message}");
            }
        }

        private static void SafeRestoreWeapon(Player player, LadderHandsDiag diag = null)
        {
            if (player == null || player.HealthController == null || !player.HealthController.IsAlive)
                return;

            player.StartCoroutine(RestoreWeaponWhenReady(player, diag));
        }

        private static IEnumerator RestoreWeaponWhenReady(Player player, LadderHandsDiag diag)
        {
            float timeout = 3.0f;
            float elapsed = 0f;

            // ref: 003 — Aguarda 1 frame ANTES do laço para dar tempo ao Animator/MovementContext
            // de entrar em ClimbUp/ClimbOver/Vault após TryVaulting() na saída pelo topo.
            yield return null;

            // Aguarda o término de qualquer vaulting/subida ou interação em andamento
            while (player != null && elapsed < timeout)
            {
                bool isVaulting = player.MovementContext != null &&
                    (player.MovementContext.PlayerAnimatorGetIsVaulting()
                     || player.CurrentStateName == EPlayerState.ClimbUp
                     || player.CurrentStateName == EPlayerState.ClimbOver);
                bool isHandsInteracting = player.HandsController != null && player.HandsController.IsInInteraction();

                if (!isVaulting && !isHandsInteracting)
                    break;

                elapsed += Time.deltaTime;
                yield return null;
            }

            if (elapsed > 0f)
            {
                // Respiro adicional de 1 frame após o término do vault/interação para estabilização
                yield return null;
            }

            if (player == null || player.HealthController == null || !player.HealthController.IsAlive)
                yield break;

            // ref: 003 — Cancela se o jogador reentrou em outra escada ou já equipou uma arma durante a espera
            if (player.GetComponent<PlayerLadderController>() != null)
                yield break;
            if (player.HandsController != null && !player.HandsIsEmpty)
            {
                // ref: 003 — a mão já foi preenchida por outro caminho; HideWeapon() deixou IsInBufferZone ligado
                // e isso bloquearia a troca de arma por tecla (Player.cs:31910-31919).
                player.IsInBufferZone = false;
                yield break;
            }

            // ref: 002 — snapshot ANTES das normalizações (IsInBufferZone / EnsureHandsReadyForEquip)
            diag?.Snapshot("pre-normalizacao", "espera=" + elapsed.ToString("F2", CultureInfo.InvariantCulture) + "s" + (elapsed >= timeout ? " timeout=SIM" : ""));

            player.IsInBufferZone = false;

            // Garante que o status do Player e os eventos do InventoryController estejam limpos antes de equipar
            EnsureHandsReadyForEquip(player);

            diag?.BeforeReequip();
            player.TrySetLastEquippedWeapon(true, result =>
            {
                diag?.OnReequipCallback(result.Failed, result.Error);

                if (result.Failed)
                {
                    Plugin.Logger.LogWarning($"[PlayerLadderController] Falha inicial ao equipar arma ({result.Error}). Tentando recuperação com SetFirstAvailableItem...");
                    if (player != null && player.HealthController != null && player.HealthController.IsAlive)
                    {
                        EnsureHandsReadyForEquip(player);
                        player.SetFirstAvailableItem(retry => diag?.OnFallbackResult(retry.Complete, retry.Error));
                    }
                }
            });
            diag?.AfterReequipRequested();
        }

        private LadderHandsDiag CreateHandsDiag()
        {
            float dh = float.NaN;
            try { dh = GetHeightOnLadder(player.Position) - diagEntryHeight; } catch { } // ladder pode já estar destruída
            return LadderHandsDiag.TryCreate(player, diagExitReason, dh);
        }

        void OnDestroy()
        {
            // ref: 002 — estado real no instante em que o controlador de escada some (antes de qualquer restauração)
            LadderHandsDiag diag = CreateHandsDiag();
            diag?.Snapshot("fim-acao");

            _destroyCts.Cancel();
            _destroyCts.Dispose();

            player.OnPlayerDead -= OnPlayerDead;
            Patch_MoveInputTranslator_TranslateAxes.Unsubscribe(player, OnPlayerInput);

            // ref: 006 — Recentraliza suavemente a visão livre da cabeça ao sair da escada
            player.ResetLookDirection();

            player.MovementContext.IsAxesIgnored = false;

            Patch_Physical_CanClimb.OverrideCanClimb = false;
            Patch_Physical_CanVault.OverrideCanVault = false;

            proceduralBody?.Dispose();

            try { OnProceduralBodyDestroy?.Invoke(); } catch (Exception ex){ Plugin.Logger.LogError(ex); }
            
            if (!player.HealthController.IsAlive)
                return;

            if (player.CharacterController.GetCollider() is CapsuleCollider capsuleCollider)
            {
                capsuleCollider.radius = originalCapsuleColliderRadius;
            }

            SafeRestoreWeapon(player, diag);
            player.SetCompensationScale();
        }
    }
}
