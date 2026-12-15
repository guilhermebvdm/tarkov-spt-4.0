using System;
using System.Collections.Generic;
using AnimationEventSystem;
using Comfort.Common;
using EFT;
using EFT.AssetsManager;
using UnityEngine;

namespace TRL_SpeakFromTarkov.Radio
{
    /// <summary>
    /// Controla a animação nativa da mão esquerda no EFT 0.16.9 via PlayerAnimator.SetUseLeftHand,
    /// sincroniza aparição/ocultação do R-12 3D via LeftHandInteractionEvents (OnTakeEvent/OnRemoveEvent)
    /// e aplica offset aditivo de posição do braço/pulso (2-Bone Analytical IK) e flexão dos dedos
    /// após Player.VisualPass() (v1.8.6) para calibração completa no F12.
    /// ref: 006-walkie-talkie-radio-hideout-02-spec-tech.md §5.1, §6 (PA-02-01, PA-03-01, PA-03-02, AP-01, AP-04)
    /// </summary>
    public class WalkieTalkieHandController : MonoBehaviour
    {
        private const float HideFallbackTimeoutSec = 1.25f;
        private const float RaiseTransitionLockSec = 0.55f; // Item 038: evita cancelar no meio do saque (mão vazia "pegando no ar")
        private const float PoseSmoothTimeSec = 0.09f; // Transição orgânica (SmoothDamp) da pose geral ao sacar/guardar
        private const float DefaultTxSmoothTimeSec = 0.14f; // Amortecimento crítico humano do braço/pulso no PTT
        private const float HalfPowerAnimDurationSec = 0.90f; // Tempo máximo de descida até a cintura para ligar/desligar o R-12 (v1.16.3)

        // PA-03-01: guarda ultra-rápida estática lida pelo Postfix em Player.VisualPass()
        public static bool HasActivePoseBlend { get; private set; }
        // Lida pelos patches RadioBlockFirePatch / RadioBlockAimPatch / LeftHandControllerNullItemPatch
        public static bool IsLocalRadioInHand { get; private set; }
        public static bool IsHalfPowerAnimActive { get; private set; }

        private GameObject? _radioPropInstance;
        private Collider[]? _disabledColliders;
        private Player? _boundPlayer;
        private ILeftHandInteractionEvents? _boundEvents;
        private bool _isRaised;
        private bool _isTxPose;
        private byte _lastSyncedRadioState = Network.SftRadioStatePacket.StateStowed;
        private float _txArmBlend;
        private float _txArmVel;
        private float _txFingerBlend;
        private float _txFingerVel;
        private bool _awaitingRemoveEvent;
        private float _removeFallbackTimer;
        private float _raiseLockUntil;
        private float _poseBlend;
        private float _poseBlendVel;

        /// <summary>
        /// Item 038: true enquanto o R-12 ainda está na fase inicial de saque (antes do prop aparecer na mão),
        /// impedindo cancelamento prematuro que faria a mão vazia subir/fechar no ar.
        /// </summary>
        public bool IsInRaiseTransition =>
            _isRaised && (Time.unscaledTime < _raiseLockUntil || _radioPropInstance == null || !_radioPropInstance.activeSelf);

        // Estado de meia-animação para Ctrl+CapsLock (Ligar/Desligar rádio no peito/bolso — v1.9.0)
        private bool _halfPowerAnimActive;
        private float _halfPowerAnimTimer;
        private Action? _halfPowerCancelCallback;

        // Cache de ossos do braço esquerdo e dos 5 dedos individualmente (populado 1x por MainPlayer, PA-03-02)
        private Transform? _leftUpperArm;
        private Transform? _leftForearm;
        private Transform? _leftPalm;
        private Transform[]? _thumbBones;  // LDigit1*
        private Transform[]? _indexBones;  // LDigit2*
        private Transform[]? _middleBones; // LDigit3*
        private Transform[]? _ringBones;   // LDigit4*
        private Transform[]? _pinkyBones;  // LDigit5*

        // Auto-descoberta do BodyAnimator + layer/estado neutro da mão esquerda para CrossFade imediato (v1.8.11, PA-06-01)
        private Animator? _bodyUnityAnimator;
        private int _leftHandLayerIndex = -1;
        private int _leftHandIdleStateHash = 0;
        private int[]? _preRaiseLayerHashes;
        private bool _detectingLeftHandLayer;

        // Item 033 (v1.16.1): estado do balanço vertical contido (apenas leve sobe-e-desce ao caminhar + respiração sutil)
        private float _walkBobPhase;
        private float _idleBreathPhase;
        private float _walkBobWeight;

        /// <summary>
        /// Item 031 (Nível 1): retorna o Transform de âncora 3D do R-12 do jogador local:
        /// prop 3D na mão esquerda quando sacado, ou cintura (Pelvis / Spine1 / Ribcage) quando guardado.
        /// </summary>
        public Transform? GetLocalRadioAudioAnchor(Player? player)
        {
            if (_isRaised && _radioPropInstance != null && _radioPropInstance.activeSelf)
                return _radioPropInstance.transform;

            if (player?.PlayerBones != null)
            {
                if (player.PlayerBones.Pelvis != null)
                    return player.PlayerBones.Pelvis.Original;
                if (player.PlayerBones.Spine1 != null)
                    return player.PlayerBones.Spine1;
                if (player.PlayerBones.Ribcage != null)
                    return player.PlayerBones.Ribcage.Original;
            }
            return player?.Transform?.Original;
        }

        void Update()
        {
            // Meia-animação de Ligar/Desligar (Ctrl + CapsLock): inicia descida da mão e, ao cancelar
            // de volta para a arma, dispara o som de clique mecânico no instante exato do cancelamento.
            if (_halfPowerAnimActive)
            {
                if (_detectingLeftHandLayer && _bodyUnityAnimator != null && _preRaiseLayerHashes != null)
                {
                    TryDetectLeftHandLayerFromTransition();
                }

                _halfPowerAnimTimer -= Time.unscaledDeltaTime;
                if (_halfPowerAnimTimer <= 0f)
                {
                    CompleteHalfPowerToggle();
                }
                return;
            }

            if (_isRaised)
            {
                if (_boundPlayer == null || !CanRaiseLeftHand(_boundPlayer))
                {
                    LowerLeftHand(_boundPlayer, immediateHide: true, playStowSound: false);
                    return;
                }

                // Auto-descoberta da layer da mão esquerda no frame seguinte ao SetUseLeftHand(true) (PA-06-01)
                if (_detectingLeftHandLayer && _bodyUnityAnimator != null && _preRaiseLayerHashes != null)
                {
                    TryDetectLeftHandLayerFromTransition();
                }
            }
            else if (_awaitingRemoveEvent)
            {
                _removeFallbackTimer -= Time.deltaTime;
                if (_removeFallbackTimer <= 0f)
                {
                    _awaitingRemoveEvent = false;
                    HidePropImmediate();
                }
            }

            // Atualiza blend orgânico via SmoothDamp (aceleração/desaceleração contínua, sem parada robótica)
            bool propVisible = _radioPropInstance != null && _radioPropInstance.activeSelf;
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            float targetBlend = (_isRaised && propVisible) ? 1f : 0f;
            _poseBlend = Mathf.SmoothDamp(_poseBlend, targetBlend, ref _poseBlendVel, PoseSmoothTimeSec, Mathf.Infinity, dt);
            if (Mathf.Abs(_poseBlend - targetBlend) < 0.0005f && Mathf.Abs(_poseBlendVel) < 0.001f)
            {
                _poseBlend = targetBlend;
                _poseBlendVel = 0f;
            }
            HasActivePoseBlend = _poseBlend > 0.001f;

            // Braço/pulso têm inércia humana mais cadenciada (e retorno levemente mais relaxado ao soltar);
            // dedo indicador aperta o botão de PTT de forma mais ágil que o antebraço.
            float targetTxBlend = (_isRaised && propVisible && _isTxPose) ? 1f : 0f;
            float baseTxSmooth = VoIPPlugin.RadioTxSmoothTime != null
                ? Mathf.Clamp(VoIPPlugin.RadioTxSmoothTime.Value, 0.03f, 0.40f)
                : DefaultTxSmoothTimeSec;
            float armSmooth = targetTxBlend > 0.5f ? baseTxSmooth : baseTxSmooth * 1.25f;
            float fingerSmooth = Mathf.Max(0.04f, armSmooth * 0.42f);

            _txArmBlend = Mathf.SmoothDamp(_txArmBlend, targetTxBlend, ref _txArmVel, armSmooth, Mathf.Infinity, dt);
            if (Mathf.Abs(_txArmBlend - targetTxBlend) < 0.0005f && Mathf.Abs(_txArmVel) < 0.001f)
            {
                _txArmBlend = targetTxBlend;
                _txArmVel = 0f;
            }

            _txFingerBlend = Mathf.SmoothDamp(_txFingerBlend, targetTxBlend, ref _txFingerVel, fingerSmooth, Mathf.Infinity, dt);
            if (Mathf.Abs(_txFingerBlend - targetTxBlend) < 0.0005f && Mathf.Abs(_txFingerVel) < 0.001f)
            {
                _txFingerBlend = targetTxBlend;
                _txFingerVel = 0f;
            }

            if (propVisible)
            {
                UpdatePropTransform();
                UpdateProceduralArmSway(dt);
            }
            else
            {
                _walkBobWeight = Mathf.Lerp(_walkBobWeight, 0f, dt * 8f);
            }

            IsLocalRadioInHand = _isRaised;
            SyncLocalRadioStateToNetwork();
        }

        /// <summary>
        /// Item 033 (v1.16.1): calcula apenas o ritmo suave de passo (sobe-e-desce vertical contido)
        /// e respiração idle mínima, sem jogar o braço para os lados nem exagerar o movimento.
        /// </summary>
        private void UpdateProceduralArmSway(float dt)
        {
            if (_boundPlayer == null || dt <= 0.0001f) return;

            _idleBreathPhase += dt * 1.35f;
            if (_idleBreathPhase > Mathf.PI * 200f) _idleBreathPhase -= Mathf.PI * 200f;

            Vector3 vel = _boundPlayer.Velocity;
            float horizSpeed = Mathf.Min(5.0f, Mathf.Sqrt(vel.x * vel.x + vel.z * vel.z));
            if (horizSpeed > 0.12f)
            {
                _walkBobPhase += dt * (4.0f + horizSpeed * 1.45f);
                if (_walkBobPhase > Mathf.PI * 200f) _walkBobPhase -= Mathf.PI * 200f;
                float targetWeight = Mathf.Clamp01(horizSpeed / 2.8f);
                _walkBobWeight = Mathf.Lerp(_walkBobWeight, targetWeight, dt * 7f);
            }
            else
            {
                _walkBobWeight = Mathf.Lerp(_walkBobWeight, 0f, dt * 6f);
            }
        }

        private void SyncLocalRadioStateToNetwork()
        {
            byte desiredState;
            if (_isRaised)
            {
                desiredState = _isTxPose ? Network.SftRadioStatePacket.StateTransmitting : Network.SftRadioStatePacket.StateRaised;
            }
            else if (RadioEquipmentManager.LocalCarriesRadioCached && RadioEquipmentManager.IsRadioPoweredOn)
            {
                desiredState = Network.SftRadioStatePacket.StatePoweredOnStowed;
            }
            else
            {
                desiredState = Network.SftRadioStatePacket.StateStowed;
            }

            if (desiredState == _lastSyncedRadioState) return;
            _lastSyncedRadioState = desiredState;

            var player = _boundPlayer ?? (Singleton<GameWorld>.Instantiated ? Singleton<GameWorld>.Instance.MainPlayer : null);
            if (player != null && !string.IsNullOrEmpty(player.ProfileId))
            {
                Network.SftNetwork.BroadcastRadioState(player.ProfileId, desiredState);
            }
        }

        public void SetTransmittingPose(bool transmitting)
        {
            _isTxPose = transmitting;
        }

        /// <summary>
        /// Dispara a meia-animação de ligar/desligar o rádio no bolso/peito:
        /// solta a mão esquerda da arma por ~0.28s e, no momento exato em que cancela a animação
        /// voltando para a arma, invoca onCancelClick (som de clique mecânico).
        /// </summary>
        public void PlayHalfPowerToggleAnimation(Action? onCancelClick)
        {
            if (!Singleton<GameWorld>.Instantiated || Singleton<GameWorld>.Instance.MainPlayer == null)
            {
                onCancelClick?.Invoke();
                return;
            }

            var player = Singleton<GameWorld>.Instance.MainPlayer;
            if (_isRaised || !CanRaiseLeftHand(player))
            {
                // Se já está com o rádio na mão (ou em sprint/ADS/recarga), toca o clique direto
                onCancelClick?.Invoke();
                return;
            }

            try
            {
                if (!ReferenceEquals(_boundPlayer, player))
                {
                    UnsubscribeLeftHandEvents();
                    _boundPlayer = player;
                    SubscribeLeftHandEvents(player);
                    CacheLeftArmAndFingerBones(player);
                }

                CapturePreRaiseLayerState();
                player.MovementContext.PlayerAnimator.SetUseLeftHand(true);

                _halfPowerAnimActive = true;
                IsHalfPowerAnimActive = true;
                _halfPowerAnimTimer = HalfPowerAnimDurationSec;
                _halfPowerCancelCallback = onCancelClick;
            }
            catch (Exception ex)
            {
                Network.SftNetwork.LogErrorThrottled("Erro ao executar meia-animação de power do Walkie-Talkie", ex);
                _halfPowerAnimActive = false;
                IsHalfPowerAnimActive = false;
                _halfPowerCancelCallback = null;
                onCancelClick?.Invoke();
            }
        }

        private void CompleteHalfPowerToggle()
        {
            _halfPowerAnimActive = false;
            IsHalfPowerAnimActive = false;
            var cb = _halfPowerCancelCallback;
            _halfPowerCancelCallback = null;

            cb?.Invoke();

            if (_boundPlayer != null)
            {
                // Retorno suave para a arma (v1.16.3: 1.5f em vez de 3.0f)
                CancelLeftHandToWeapon(_boundPlayer, speed: 1.5f);
            }
        }

        private void CancelLeftHandToWeapon(Player player, float speed)
        {
            _detectingLeftHandLayer = false;
            try
            {
                if (_bodyUnityAnimator != null && _bodyUnityAnimator.isInitialized)
                {
                    _bodyUnityAnimator.SetFloat(PlayerAnimator.REMOVE_LEFT_HAND_SPEED_FLOAT_HASH, speed);
                }

                player.MovementContext?.PlayerAnimator?.SetUseLeftHand(false);

                if (_bodyUnityAnimator != null
                    && _bodyUnityAnimator.isInitialized
                    && _leftHandLayerIndex > 1
                    && _leftHandLayerIndex < _bodyUnityAnimator.layerCount
                    && _leftHandIdleStateHash != 0)
                {
                    _bodyUnityAnimator.CrossFade(_leftHandIdleStateHash, 0.15f, _leftHandLayerIndex, 0f);
                }
            }
            catch { }
        }

        /// <summary>
        /// Chamado pelo WalkieTalkieHandPosePatch logo após Player.VisualPass() (Player.cs:26369).
        /// Aplica offset de posição do braço esquerdo (2-Bone IK) + rotação aditiva do pulso +
        /// flexão aditiva dos dedos (polegar e 4 dedos) em 1ª pessoa.
        /// </summary>
        public void ApplyLeftHandPoseOverride(Player player)
        {
            if (_poseBlend <= 0.001f || !ReferenceEquals(player, _boundPlayer))
                return;

            if (!player.FirstPersonPointOfView || _leftPalm == null)
                return;

            float blend = _poseBlend;
            float txArmBlend = _txArmBlend;
            float txFingerBlend = _txFingerBlend;

            // 1. Offset da posição da mão esquerda relativo à câmera via 2-Bone Analytical IK
            // Item 033 (v1.16.1): balanço vertical contido (somente leve sobe-e-desce ao caminhar, sem jogar pros lados)
            float swayIntensity = VoIPPlugin.RadioArmSwayIntensity != null ? VoIPPlugin.RadioArmSwayIntensity.Value : 1.0f;
            float txSwayDamp = Mathf.Lerp(1.0f, 0.30f, txArmBlend);
            float swayMult = swayIntensity * txSwayDamp;

            float doubleArc = Mathf.Sin(_walkBobPhase * 2f); // 1 leve subida/descida por passo
            float idleY = Mathf.Sin(_idleBreathPhase) * 0.002f * (1f - _walkBobWeight * 0.8f);
            float bobY = (doubleArc * 0.009f * _walkBobWeight + idleY) * swayMult;

            float ox = (VoIPPlugin.RadioArmOffsetX != null ? VoIPPlugin.RadioArmOffsetX.Value : -0.05f)
                     + (VoIPPlugin.RadioTxTalkOffsetX != null ? VoIPPlugin.RadioTxTalkOffsetX.Value * txArmBlend : 0.05f * txArmBlend);
            float oy = (VoIPPlugin.RadioArmOffsetY != null ? VoIPPlugin.RadioArmOffsetY.Value : 0.05f)
                     + (VoIPPlugin.RadioTxTalkOffsetY != null ? VoIPPlugin.RadioTxTalkOffsetY.Value * txArmBlend : -0.05f * txArmBlend)
                     + bobY;
            float oz = (VoIPPlugin.RadioArmOffsetZ != null ? VoIPPlugin.RadioArmOffsetZ.Value : 0f)
                     + (VoIPPlugin.RadioTxTalkOffsetZ != null ? VoIPPlugin.RadioTxTalkOffsetZ.Value * txArmBlend : 0.05f * txArmBlend);

            if ((Mathf.Abs(ox) > 0.0005f || Mathf.Abs(oy) > 0.0005f || Mathf.Abs(oz) > 0.0005f)
                && _leftUpperArm != null && _leftForearm != null)
            {
                Transform? cam = Camera.main != null ? Camera.main.transform : null;
                if (cam != null)
                {
                    Vector3 worldOffset = (cam.right * ox + cam.up * oy + cam.forward * oz) * blend;
                    Vector3 targetPalmPos = _leftPalm.position + worldOffset;
                    Quaternion savedPalmWorldRot = _leftPalm.rotation;

                    SolveTwoBoneIK(_leftUpperArm, _leftForearm, _leftPalm, targetPalmPos);

                    // Preserva a orientação da palma antes de aplicar a rotação aditiva do pulso
                    _leftPalm.rotation = savedPalmWorldRot;
                }
            }

            // 2. Rotação aditiva do pulso / palma esquerda (+ delta orgânico de TX + leve pitch contido na pisada)
            float wrx = (VoIPPlugin.RadioWristRotX != null ? VoIPPlugin.RadioWristRotX.Value : 0f)
                      + (VoIPPlugin.RadioTxWristRotX != null ? VoIPPlugin.RadioTxWristRotX.Value * txArmBlend : 0f)
                      + (doubleArc * 1.4f * _walkBobWeight) * swayMult;
            float wry = (VoIPPlugin.RadioWristRotY != null ? VoIPPlugin.RadioWristRotY.Value : 41f)
                      + (VoIPPlugin.RadioTxWristRotY != null ? VoIPPlugin.RadioTxWristRotY.Value * txArmBlend : 0f);
            float wrz = (VoIPPlugin.RadioWristRotZ != null ? VoIPPlugin.RadioWristRotZ.Value : 46f)
                      + (VoIPPlugin.RadioTxWristRotZ != null ? VoIPPlugin.RadioTxWristRotZ.Value * txArmBlend : 0f);

            if (Mathf.Abs(wrx) > 0.05f || Mathf.Abs(wry) > 0.05f || Mathf.Abs(wrz) > 0.05f)
            {
                _leftPalm.localRotation *= Quaternion.Euler(wrx * blend, wry * blend, wrz * blend);
            }

            // 3. Articulação individual (X/Y/Z) de cada um dos 5 dedos da mão esquerda (v1.8.12)
            float allCurl = VoIPPlugin.RadioFingersCurl != null ? VoIPPlugin.RadioFingersCurl.Value : 0f;

            ApplyFingerBonesRotation(
                _thumbBones,
                VoIPPlugin.RadioThumbRotX != null ? VoIPPlugin.RadioThumbRotX.Value : 0f,
                VoIPPlugin.RadioThumbSpread != null ? VoIPPlugin.RadioThumbSpread.Value : 0f,
                -(VoIPPlugin.RadioThumbCurl != null ? VoIPPlugin.RadioThumbCurl.Value : 0f),
                blend);

            float txIndexExtra = VoIPPlugin.RadioTxIndexPress != null ? VoIPPlugin.RadioTxIndexPress.Value * txFingerBlend : -5.0f * txFingerBlend;

            ApplyFingerBonesRotation(
                _indexBones,
                VoIPPlugin.RadioIndexRotX != null ? VoIPPlugin.RadioIndexRotX.Value : 0f,
                VoIPPlugin.RadioIndexRotY != null ? VoIPPlugin.RadioIndexRotY.Value : 0f,
                -(allCurl + (VoIPPlugin.RadioIndexRotZ != null ? VoIPPlugin.RadioIndexRotZ.Value : 0f) + txIndexExtra),
                blend);

            ApplyFingerBonesRotation(
                _middleBones,
                VoIPPlugin.RadioMiddleRotX != null ? VoIPPlugin.RadioMiddleRotX.Value : 0f,
                VoIPPlugin.RadioMiddleRotY != null ? VoIPPlugin.RadioMiddleRotY.Value : 0f,
                -(allCurl + (VoIPPlugin.RadioMiddleRotZ != null ? VoIPPlugin.RadioMiddleRotZ.Value : 0f)),
                blend);

            ApplyFingerBonesRotation(
                _ringBones,
                VoIPPlugin.RadioRingRotX != null ? VoIPPlugin.RadioRingRotX.Value : 0f,
                VoIPPlugin.RadioRingRotY != null ? VoIPPlugin.RadioRingRotY.Value : 0f,
                -(allCurl + (VoIPPlugin.RadioRingRotZ != null ? VoIPPlugin.RadioRingRotZ.Value : 0f)),
                blend);

            ApplyFingerBonesRotation(
                _pinkyBones,
                VoIPPlugin.RadioPinkyRotX != null ? VoIPPlugin.RadioPinkyRotX.Value : 0f,
                VoIPPlugin.RadioPinkyRotY != null ? VoIPPlugin.RadioPinkyRotY.Value : 0f,
                -(allCurl + (VoIPPlugin.RadioPinkyRotZ != null ? VoIPPlugin.RadioPinkyRotZ.Value : 0f)),
                blend);
        }

        private static void ApplyFingerBonesRotation(Transform[]? bones, float rx, float ry, float rz, float blend)
        {
            if (bones == null) return;
            if (Mathf.Abs(rx) <= 0.05f && Mathf.Abs(ry) <= 0.05f && Mathf.Abs(rz) <= 0.05f) return;

            Quaternion rot = Quaternion.Euler(rx * blend, ry * blend, rz * blend);
            for (int i = 0; i < bones.Length; i++)
            {
                var bone = bones[i];
                if (bone != null)
                {
                    bone.localRotation *= rot;
                }
            }
        }

        /// <summary>
        /// 2-Bone Analytical IK clássico (lei dos cossenos) sobre ombro -> cotovelo -> palma,
        /// preservando o plano natural do cotovelo e limitando o alcance a 98% do comprimento total.
        /// </summary>
        internal static void SolveTwoBoneIK(Transform upper, Transform mid, Transform end, Vector3 targetPos)
        {
            Vector3 aPos = upper.position;
            Vector3 bPos = mid.position;
            Vector3 cPos = end.position;

            Vector3 ab = bPos - aPos;
            Vector3 bc = cPos - bPos;
            Vector3 ac = cPos - aPos;
            Vector3 at = targetPos - aPos;

            float abLen = ab.magnitude;
            float bcLen = bc.magnitude;
            float acLen = ac.magnitude;
            if (abLen < 0.001f || bcLen < 0.001f || acLen < 0.001f) return;

            float maxReach = (abLen + bcLen) * 0.985f;
            float minReach = Mathf.Abs(abLen - bcLen) + 0.01f;
            float atLen = Mathf.Clamp(at.magnitude, minReach, maxReach);

            // 1. Ângulo atual vs desejado no ombro (A) e cotovelo (B) pela lei dos cossenos
            float oldAngleA = Mathf.Acos(Mathf.Clamp((abLen * abLen + acLen * acLen - bcLen * bcLen) / (2f * abLen * acLen), -1f, 1f));
            float newAngleA = Mathf.Acos(Mathf.Clamp((abLen * abLen + atLen * atLen - bcLen * bcLen) / (2f * abLen * atLen), -1f, 1f));

            float oldAngleB = Mathf.Acos(Mathf.Clamp((abLen * abLen + bcLen * bcLen - acLen * acLen) / (2f * abLen * bcLen), -1f, 1f));
            float newAngleB = Mathf.Acos(Mathf.Clamp((abLen * abLen + bcLen * bcLen - atLen * atLen) / (2f * abLen * bcLen), -1f, 1f));

            // Eixo de dobra natural definido pelo plano (ombro, cotovelo, pulso)
            Vector3 bendAxis = Vector3.Cross(ac, ab);
            if (bendAxis.sqrMagnitude < 1e-6f)
            {
                bendAxis = upper.right;
            }
            bendAxis.Normalize();

            // Ajusta flexão no ombro e cotovelo no plano natural
            float deltaA = (newAngleA - oldAngleA) * Mathf.Rad2Deg;
            float deltaB = (oldAngleB - newAngleB) * Mathf.Rad2Deg;

            upper.rotation = Quaternion.AngleAxis(deltaA, bendAxis) * upper.rotation;
            mid.rotation = Quaternion.AngleAxis(deltaB, bendAxis) * mid.rotation;

            // Alinha o vetor ombro->pulso resultante com o vetor ombro->alvo
            Vector3 newAC = end.position - upper.position;
            if (newAC.sqrMagnitude > 1e-6f && at.sqrMagnitude > 1e-6f)
            {
                Quaternion aimRot = Quaternion.FromToRotation(newAC.normalized, at.normalized);
                upper.rotation = aimRot * upper.rotation;
            }
        }

        public void SetRadioRaised(bool raise)
        {
            if (!Singleton<GameWorld>.Instantiated || Singleton<GameWorld>.Instance.MainPlayer == null)
            {
                ForceReset();
                return;
            }

            var player = Singleton<GameWorld>.Instance.MainPlayer;
            bool isAlive = player.HealthController != null && player.HealthController.IsAlive;
            if (!isAlive)
            {
                ForceReset();
                return;
            }

            if (raise == _isRaised && ReferenceEquals(player, _boundPlayer))
                return;

            try
            {
                if (raise)
                {
                    if (!CanRaiseLeftHand(player))
                        return;

                    if (!ReferenceEquals(_boundPlayer, player))
                    {
                        UnsubscribeLeftHandEvents();
                        _boundPlayer = player;
                        SubscribeLeftHandEvents(player);
                        CacheLeftArmAndFingerBones(player);
                    }

                    EnsurePropInstantiated(player);

                    _awaitingRemoveEvent = false;
                    _removeFallbackTimer = 0f;
                    _isRaised = true;
                    IsLocalRadioInHand = true;
                    _raiseLockUntil = Time.unscaledTime + RaiseTransitionLockSec;

                    CapturePreRaiseLayerState();
                    player.MovementContext.PlayerAnimator.SetUseLeftHand(true);

                    if (_boundEvents == null && _radioPropInstance != null)
                    {
                        UpdatePropTransform();
                        _radioPropInstance.SetActive(true);
                    }
                }
                else
                {
                    LowerLeftHand(player, immediateHide: false);
                }
            }
            catch (Exception ex)
            {
                Network.SftNetwork.LogErrorThrottled("Erro ao alternar animação de mão do Walkie-Talkie", ex);
                _isRaised = false;
            }
        }

        /// <summary>
        /// PA-03-02: resolve ombro (LUpperarm), cotovelo (LForearm1) e falanges dos dedos sob LeftPalm
        /// uma única vez por MainPlayer (zero alocação por frame).
        /// </summary>
        private void CacheLeftArmAndFingerBones(Player player)
        {
            ClearBoneCache();

            _leftPalm = player.PlayerBones?.LeftPalm;
            if (_leftPalm == null) return;

            // Sobe a cadeia de parents procurando LForearm1 (cotovelo real) e LUpperarm (ombro real)
            Transform? cur = _leftPalm.parent;
            while (cur != null)
            {
                string n = cur.name;
                if (_leftForearm == null && n.IndexOf("LForearm1", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    _leftForearm = cur;
                }
                else if (_leftUpperArm == null && n.IndexOf("LUpperarm", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    _leftUpperArm = cur;
                    break;
                }
                cur = cur.parent;
            }

            // Coleta ossos dos 5 dedos individualmente sob LeftPalm (LDigit1..LDigit5)
            var thumbList = new List<Transform>(3);
            var indexList = new List<Transform>(3);
            var middleList = new List<Transform>(3);
            var ringList = new List<Transform>(3);
            var pinkyList = new List<Transform>(3);
            var allChildren = _leftPalm.GetComponentsInChildren<Transform>(true);

            for (int i = 0; i < allChildren.Length; i++)
            {
                var t = allChildren[i];
                if (t == _leftPalm) continue;
                string name = t.name;

                if (name.IndexOf("LDigit1", StringComparison.OrdinalIgnoreCase) >= 0) thumbList.Add(t);
                else if (name.IndexOf("LDigit2", StringComparison.OrdinalIgnoreCase) >= 0) indexList.Add(t);
                else if (name.IndexOf("LDigit3", StringComparison.OrdinalIgnoreCase) >= 0) middleList.Add(t);
                else if (name.IndexOf("LDigit4", StringComparison.OrdinalIgnoreCase) >= 0) ringList.Add(t);
                else if (name.IndexOf("LDigit5", StringComparison.OrdinalIgnoreCase) >= 0) pinkyList.Add(t);
            }

            _thumbBones = thumbList.Count > 0 ? thumbList.ToArray() : null;
            _indexBones = indexList.Count > 0 ? indexList.ToArray() : null;
            _middleBones = middleList.Count > 0 ? middleList.ToArray() : null;
            _ringBones = ringList.Count > 0 ? ringList.ToArray() : null;
            _pinkyBones = pinkyList.Count > 0 ? pinkyList.ToArray() : null;

            CacheBodyUnityAnimator(player);
        }

        private void CacheBodyUnityAnimator(Player player)
        {
            _bodyUnityAnimator = null;
            _leftHandLayerIndex = -1;
            _leftHandIdleStateHash = 0;
            _preRaiseLayerHashes = null;
            _detectingLeftHandLayer = false;

            try
            {
                var animators = player.GetComponentsInChildren<Animator>(true);
                for (int i = 0; i < animators.Length; i++)
                {
                    var anim = animators[i];
                    if (anim == null || !anim.isInitialized) continue;

                    var parameters = anim.parameters;
                    for (int p = 0; p < parameters.Length; p++)
                    {
                        if (parameters[p].nameHash == PlayerAnimator.USE_LEFT_HAND_BOOL_HASH)
                        {
                            _bodyUnityAnimator = anim;
                            break;
                        }
                    }
                    if (_bodyUnityAnimator != null) break;
                }

                if (_bodyUnityAnimator == null) return;

                // Tenta identificar a layer da mão esquerda pelo nome primeiro (ignorando layers 0 e 1, PA-06-01)
                int count = _bodyUnityAnimator.layerCount;
                _preRaiseLayerHashes = new int[count];
                for (int l = 2; l < count; l++)
                {
                    string layerName = _bodyUnityAnimator.GetLayerName(l);
                    if (layerName.IndexOf("LeftHand", StringComparison.OrdinalIgnoreCase) >= 0
                        || layerName.IndexOf("Left_Hand", StringComparison.OrdinalIgnoreCase) >= 0
                        || layerName.IndexOf("LHand", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        _leftHandLayerIndex = l;
                        _leftHandIdleStateHash = _bodyUnityAnimator.GetCurrentAnimatorStateInfo(l).fullPathHash;
                        break;
                    }
                }
            }
            catch { }
        }

        private void CapturePreRaiseLayerState()
        {
            if (_bodyUnityAnimator == null || !_bodyUnityAnimator.isInitialized) return;

            int count = _bodyUnityAnimator.layerCount;
            if (_leftHandLayerIndex > 1 && _leftHandLayerIndex < count)
            {
                if (_leftHandIdleStateHash == 0)
                {
                    _leftHandIdleStateHash = _bodyUnityAnimator.GetCurrentAnimatorStateInfo(_leftHandLayerIndex).fullPathHash;
                }
                _detectingLeftHandLayer = false;
                return;
            }

            if (_preRaiseLayerHashes == null || _preRaiseLayerHashes.Length != count)
            {
                _preRaiseLayerHashes = new int[count];
            }
            for (int l = 2; l < count; l++)
            {
                _preRaiseLayerHashes[l] = _bodyUnityAnimator.GetCurrentAnimatorStateInfo(l).fullPathHash;
            }
            _detectingLeftHandLayer = true;
        }

        private void TryDetectLeftHandLayerFromTransition()
        {
            if (_bodyUnityAnimator == null || _preRaiseLayerHashes == null) return;

            int count = Mathf.Min(_bodyUnityAnimator.layerCount, _preRaiseLayerHashes.Length);
            for (int l = 2; l < count; l++)
            {
                int curHash = _bodyUnityAnimator.GetCurrentAnimatorStateInfo(l).fullPathHash;
                if (curHash != _preRaiseLayerHashes[l] || _bodyUnityAnimator.IsInTransition(l))
                {
                    _leftHandLayerIndex = l;
                    _leftHandIdleStateHash = _preRaiseLayerHashes[l];
                    _detectingLeftHandLayer = false;
                    return;
                }
            }
        }

        private void ClearBoneCache()
        {
            _leftUpperArm = null;
            _leftForearm = null;
            _leftPalm = null;
            _thumbBones = null;
            _indexBones = null;
            _middleBones = null;
            _ringBones = null;
            _pinkyBones = null;
            _bodyUnityAnimator = null;
            _leftHandLayerIndex = -1;
            _leftHandIdleStateHash = 0;
            _preRaiseLayerHashes = null;
            _detectingLeftHandLayer = false;
        }

        private void SubscribeLeftHandEvents(Player player)
        {
            try
            {
                var events = player.MovementContext?.PlayerAnimator?.EventsDispatcher?.PlayerAnimatorEvents?.LeftHandInteractionEvents;
                if (events == null) return;

                _boundEvents = events;
                _boundEvents.OnTakeEvent += OnLeftHandTake;
                _boundEvents.OnRemoveEvent += OnLeftHandRemove;
            }
            catch (Exception ex)
            {
                Network.SftNetwork.LogErrorThrottled("Erro ao assinar LeftHandInteractionEvents", ex);
                _boundEvents = null;
            }
        }

        private void UnsubscribeLeftHandEvents()
        {
            if (_boundEvents == null) return;
            try
            {
                _boundEvents.OnTakeEvent -= OnLeftHandTake;
                _boundEvents.OnRemoveEvent -= OnLeftHandRemove;
            }
            catch { }
            _boundEvents = null;
        }

        private void OnLeftHandTake(IAnimatorEventParameter param)
        {
            // Na meia-animação de power (Ctrl + CapsLock), OnTakeEvent marca o instante exato em que a mão
            // alcançou a cintura/bolso: segura ~0.22s para o toque no botão, toca o clique e volta para a arma.
            if (_halfPowerAnimActive)
            {
                if (_halfPowerAnimTimer > 0.22f)
                {
                    _halfPowerAnimTimer = 0.22f;
                }
                return;
            }
            if (!_isRaised || _radioPropInstance == null) return;
            UpdatePropTransform();
            _radioPropInstance.SetActive(true);
            PlayBackpackCloseSound();
        }

        private void OnLeftHandRemove(IAnimatorEventParameter param)
        {
            if (_isRaised) return;
            _awaitingRemoveEvent = false;
            _removeFallbackTimer = 0f;
            if (_radioPropInstance != null && _radioPropInstance.activeSelf)
            {
                PlayBackpackCloseSound();
            }
            HidePropImmediate();
            // Restaura velocidade padrão do Animator para não afetar animações nativas (ex.: bússola)
            if (_bodyUnityAnimator != null && _bodyUnityAnimator.isInitialized)
            {
                _bodyUnityAnimator.SetFloat(PlayerAnimator.REMOVE_LEFT_HAND_SPEED_FLOAT_HASH, 1.0f);
            }
        }

        private static void PlayBackpackCloseSound()
        {
            try
            {
                if (Singleton<EFT.UI.GUISounds>.Instantiated)
                {
                    Singleton<EFT.UI.GUISounds>.Instance.PlayUISound(EFT.UI.EUISoundType.BackpackClose);
                }
            }
            catch { }
        }

        private void HidePropImmediate()
        {
            if (_radioPropInstance != null && _radioPropInstance.activeSelf)
            {
                _radioPropInstance.SetActive(false);
            }
        }

        private static bool CanRaiseLeftHand(Player player) => CanUseWalkieTalkie(player);

        /// <summary>
        /// Medida protetiva unificada (Item 030): bloqueia sacar/manter/transmitir no Walkie-Talkie
        /// se QUALQUER ação de mãos ou estado incompatível estiver rodando (comer, curar, ADS,
        /// sprint, abrir/arrombar porta, loot, subir escada do mod Climbable Ladders, recarga,
        /// granada, vaulting, arma estacionária/montada, blind fire, left stance).
        /// </summary>
        public static bool CanUseWalkieTalkie(Player? player)
        {
            if (player == null || player.HealthController == null || !player.HealthController.IsAlive)
                return false;

            var mc = player.MovementContext;
            if (mc == null || mc.PlayerAnimator == null)
                return false;

            if (mc.LeftStanceEnabled
                || mc.IsSprintEnabled
                || mc.PlayerAnimatorGetIsVaulting()
                || mc.IsStationaryWeaponInHands
                || mc.IsInMountedState)
            {
                return false;
            }

            // Item 036: se a mão esquerda já está sendo usada por item nativo (ex.: bússola) sem ser o nosso R-12,
            // bloqueia sacar o rádio até o jogador guardar a bússola (evita sobreposição na mão esquerda).
            if (!IsLocalRadioInHand && !IsHalfPowerAnimActive)
            {
                try
                {
                    if (player.LeftHandController != null && player.LeftHandController.IsUsing)
                        return false;
                }
                catch { }
            }

            // Estados de movimento/interação incompatíveis (portas, loot, plantar, escalada, sprint, etc.)
            var state = mc.CurrentState;
            if (state != null)
            {
                switch (state.Name)
                {
                    case EPlayerState.Sprint:
                    case EPlayerState.BreachDoor:
                    case EPlayerState.DoorInteraction:
                    case EPlayerState.Open:
                    case EPlayerState.Close:
                    case EPlayerState.Unlock:
                    case EPlayerState.Approach:
                    case EPlayerState.Loot:
                    case EPlayerState.Pickup:
                    case EPlayerState.Plant:
                    case EPlayerState.Stationary:
                    case EPlayerState.IdleWeaponMounting:
                    case EPlayerState.BlindFire:
                    case EPlayerState.ClimbOver:
                    case EPlayerState.ClimbUp:
                    case EPlayerState.VaultingFallDown:
                    case EPlayerState.VaultingLanding:
                        return false;
                }
            }

            var hands = player.HandsController;
            if (hands == null || hands.IsAiming)
                return false;

            // Comer, beber, curar, uso rápido, granada ou qualquer interação ativa de mãos (abrir porta, switch, etc.)
            if (hands is Player.MedsController
                || hands is Player.QuickUseItemController
                || hands is Player.BaseGrenadeHandsController
                || hands.IsInInteractionStrictCheck())
            {
                return false;
            }

            if (hands.Item is MedsItemClass
                || hands.Item is FoodDrinkItemClass)
            {
                return false;
            }

            if (hands is Player.FirearmController fc)
            {
                if (fc.IsInReloadOperation() || fc.IsInRemoveOperation() || fc.IsInSpawnOperation())
                    return false;
            }

            // Mod Climbable Ladders (tarkin.ladders) — checado por último (PA-30-01)
            if (player.gameObject.GetComponent("PlayerLadderController") != null)
                return false;

            return true;
        }

        private void LowerLeftHand(Player? player, bool immediateHide, bool playStowSound = true)
        {
            bool propWasVisible = _radioPropInstance != null && _radioPropInstance.activeSelf;
            _detectingLeftHandLayer = false;

            if (_isRaised && player != null && player.MovementContext?.PlayerAnimator != null)
            {
                try
                {
                    if (_bodyUnityAnimator != null && _bodyUnityAnimator.isInitialized)
                    {
                        // Item 038: mantém velocidade natural (1.35f) sem puxão brusco 3.0f
                        _bodyUnityAnimator.SetFloat(PlayerAnimator.REMOVE_LEFT_HAND_SPEED_FLOAT_HASH, 1.35f);
                    }

                    player.MovementContext.PlayerAnimator.SetUseLeftHand(false);
                }
                catch { }
            }

            _isRaised = false;

            if (!propWasVisible)
            {
                _awaitingRemoveEvent = false;
                _removeFallbackTimer = 0f;
                return;
            }

            if (immediateHide || _boundEvents == null)
            {
                _awaitingRemoveEvent = false;
                _removeFallbackTimer = 0f;
                if (playStowSound)
                {
                    PlayBackpackCloseSound();
                }
                HidePropImmediate();
            }
            else
            {
                _awaitingRemoveEvent = true;
                _removeFallbackTimer = HideFallbackTimeoutSec;
            }
        }

        private void EnsurePropInstantiated(Player player)
        {
            if (_radioPropInstance != null && ReferenceEquals(_boundPlayer, player))
                return;

            ReleaseProp();

            Transform? leftPalm = player.PlayerBones?.LeftPalm;
            if (leftPalm == null)
            {
                LogPropFailure("osso LeftPalm do seu personagem ainda não existe");
                return;
            }

            try
            {
                if (!Singleton<PoolManagerClass>.Instantiated)
                    LogPropFailure("PoolManagerClass não está instanciado");
                if (Singleton<PoolManagerClass>.Instantiated)
                {
                    var fromPool = Singleton<PoolManagerClass>.Instance.CreateFromPool<Transform>(new ResourceKey
                    {
                        path = RadioEquipmentManager.WalkieTalkieBundlePath
                    });

                    if (fromPool == null)
                        LogPropFailure("o bundle item_r12_walkie_talkie.bundle não está no pool de recursos da raid (CreateFromPool retornou null)");

                    if (fromPool != null)
                    {
                        _radioPropInstance = fromPool.gameObject;
                        var colliders = _radioPropInstance.GetComponentsInChildren<Collider>(true);
                        _disabledColliders = colliders;
                        for (int i = 0; i < colliders.Length; i++)
                        {
                            colliders[i].enabled = false;
                        }

                        _radioPropInstance.transform.SetParent(leftPalm, false);
                        UpdatePropTransform();
                        _radioPropInstance.SetActive(false);
                    }
                }
            }
            catch (Exception ex)
            {
                Network.SftNetwork.LogErrorThrottled("Erro ao instanciar prefab 3D do R-12 na mão esquerda", ex);
            }
        }

        private static float _lastPropFailureLog = -100f;

        private static void LogPropFailure(string reason)
        {
            float now = Time.realtimeSinceStartup;
            if (now - _lastPropFailureLog < 10f) return;
            _lastPropFailureLog = now;
            VoIPPlugin.Log.LogWarning("[SFT][Radio3D] R-12 3D na sua mão não criado: " + reason);
        }

        private void UpdatePropTransform()
        {
            if (_radioPropInstance == null) return;

            float px = VoIPPlugin.RadioHandPosX != null ? VoIPPlugin.RadioHandPosX.Value : -0.13f;
            float py = VoIPPlugin.RadioHandPosY != null ? VoIPPlugin.RadioHandPosY.Value : -0.05f;
            float pz = VoIPPlugin.RadioHandPosZ != null ? VoIPPlugin.RadioHandPosZ.Value : 0.06f;

            float rx = VoIPPlugin.RadioHandRotX != null ? VoIPPlugin.RadioHandRotX.Value : 80f;
            float ry = VoIPPlugin.RadioHandRotY != null ? VoIPPlugin.RadioHandRotY.Value : -125f;
            float rz = VoIPPlugin.RadioHandRotZ != null ? VoIPPlugin.RadioHandRotZ.Value : -90f;

            float sc = VoIPPlugin.RadioHandScale != null ? VoIPPlugin.RadioHandScale.Value : 1.0f;

            _radioPropInstance.transform.localPosition = new Vector3(px, py, pz);
            _radioPropInstance.transform.localRotation = Quaternion.Euler(rx, ry, rz);
            _radioPropInstance.transform.localScale = new Vector3(sc, sc, sc);
        }

        public void ForceReset()
        {
            _halfPowerAnimActive = false;
            _halfPowerAnimTimer = 0f;
            _halfPowerCancelCallback = null;
            _isTxPose = false;
            IsLocalRadioInHand = false;
            if (_lastSyncedRadioState != Network.SftRadioStatePacket.StateStowed)
            {
                _lastSyncedRadioState = Network.SftRadioStatePacket.StateStowed;
                if (_boundPlayer != null && !string.IsNullOrEmpty(_boundPlayer.ProfileId))
                {
                    Network.SftNetwork.BroadcastRadioState(_boundPlayer.ProfileId, Network.SftRadioStatePacket.StateStowed);
                }
            }
            _txArmBlend = 0f;
            _txArmVel = 0f;
            _txFingerBlend = 0f;
            _txFingerVel = 0f;
            LowerLeftHand(_boundPlayer, immediateHide: true, playStowSound: false);
            UnsubscribeLeftHandEvents();
            _poseBlend = 0f;
            _poseBlendVel = 0f;
            HasActivePoseBlend = false;
            ClearBoneCache();
            _boundPlayer = null;
            ReleaseProp();
        }

        private void ReleaseProp()
        {
            if (_radioPropInstance == null) return;

            var prop = _radioPropInstance;
            _radioPropInstance = null;

            if (_disabledColliders != null)
            {
                for (int i = 0; i < _disabledColliders.Length; i++)
                {
                    if (_disabledColliders[i] != null)
                    {
                        _disabledColliders[i].enabled = true;
                    }
                }
                _disabledColliders = null;
            }

            prop.transform.SetParent(null, false);
            prop.transform.localScale = Vector3.one;

            if (prop.GetComponent<AssetPoolObject>() != null)
            {
                AssetPoolObject.ReturnToPool(prop);
            }
            else
            {
                Destroy(prop);
            }
        }

        void OnDestroy()
        {
            ForceReset();
        }
    }
}
