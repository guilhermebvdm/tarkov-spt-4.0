using System;
using AnimationEventSystem;
using Comfort.Common;
using EFT;
using EFT.AssetsManager;
using Fika.Core.Main.Players;
using TRL_SpeakFromTarkov.Network;
using UnityEngine;

namespace TRL_SpeakFromTarkov.Radio
{
    /// <summary>
    /// Controlador por jogador OBSERVADO (3ª pessoa no FIKA) que sincroniza:
    /// 1. Animação nativa de mão esquerda via PlayerAnimator.SetUseLeftHand(bool)
    ///    (ObservedPlayer.ObservedVisualPass lê LEFT_HAND_WEIGHT automaticamente e solta a mão da arma — ObservedPlayer.cs:1962-1979).
    /// 2. Instanciação/exibição do modelo 3D do R-12 em PlayerBones.LeftPalm sincronizado com OnTakeEvent/OnRemoveEvent (+ fallback).
    /// 3. Movimento orgânico (SmoothDamp + 2-Bone Analytical IK) levando o rádio ao rosto do ObservedPlayer durante TX (State == 2).
    /// </summary>
    public class ObservedRadioHandController : MonoBehaviour
    {
        private const float ShowFallbackTimeoutSec = 0.45f;
        private const float HideFallbackTimeoutSec = 1.25f;
        private const float TxSmoothTimeInSec = 0.14f;
        private const float TxSmoothTimeOutSec = 0.18f;

        private static int _activeObservedCount;
        public static bool HasAnyActiveObservedRadio => _activeObservedCount > 0;
        // AUD-04-05.2: blindagem contra drift de contador entre raids caso algum ObservedPlayer não execute OnDestroy normalmente
        internal static void ResetStaticCounters() => _activeObservedCount = 0;

        private ObservedPlayer? _observedPlayer;
        private ILeftHandInteractionEvents? _boundEvents;
        private GameObject? _radioPropInstance;
        private Collider[]? _disabledColliders;

        private Transform? _leftUpperArm;
        private Transform? _leftForearm;
        private Transform? _leftPalm;
        private Transform? _headTransform;

        private byte _state = SftRadioStatePacket.StateStowed;
        private bool _isRaised;
        private bool _countedAsActive;
        private bool _awaitingShowEvent;
        private float _showFallbackTimer;
        private bool _awaitingHideEvent;
        private float _hideFallbackTimer;

        private float _txBlend;
        private float _txBlendVel;

        public void Init(ObservedPlayer player)
        {
            if (ReferenceEquals(_observedPlayer, player)) return;

            Cleanup();
            _observedPlayer = player;
            CacheBones(player);
            SubscribeEvents(player);
        }

        public bool HasPoweredRadio => _state != SftRadioStatePacket.StateStowed;

        public void SetRadioState(byte newState)
        {
            if (newState > SftRadioStatePacket.StatePoweredOnStowed)
                newState = SftRadioStatePacket.StateStowed;

            if (_observedPlayer == null || _observedPlayer.HealthController == null || !_observedPlayer.HealthController.IsAlive)
            {
                newState = SftRadioStatePacket.StateStowed;
            }

            _state = newState;
            bool shouldRaise = newState == SftRadioStatePacket.StateRaised || newState == SftRadioStatePacket.StateTransmitting;

            if (shouldRaise && !_isRaised)
            {
                RaiseRemoteLeftHand();
            }
            else if (!shouldRaise && _isRaised)
            {
                LowerRemoteLeftHand(immediateHide: false);
            }

            UpdateActiveCounter();
        }

        void Update()
        {
            if (_observedPlayer == null || _observedPlayer.HealthController == null || !_observedPlayer.HealthController.IsAlive)
            {
                if (_isRaised || _txBlend > 0.001f)
                {
                    _state = SftRadioStatePacket.StateStowed;
                    LowerRemoteLeftHand(immediateHide: true);
                    _txBlend = 0f;
                    _txBlendVel = 0f;
                    UpdateActiveCounter();
                }
                return;
            }

            float dt = Mathf.Min(Time.deltaTime, 0.05f);

            if (_awaitingShowEvent)
            {
                _showFallbackTimer -= dt;
                if (_showFallbackTimer <= 0f)
                {
                    _awaitingShowEvent = false;
                    ShowProp();
                }
            }
            else if (_awaitingHideEvent)
            {
                _hideFallbackTimer -= dt;
                if (_hideFallbackTimer <= 0f)
                {
                    _awaitingHideEvent = false;
                    HideProp();
                }
            }

            bool propVisible = _radioPropInstance != null && _radioPropInstance.activeSelf;
            float targetTx = (_state == SftRadioStatePacket.StateTransmitting && _isRaised && propVisible) ? 1f : 0f;
            float smoothTime = targetTx > 0.5f ? TxSmoothTimeInSec : TxSmoothTimeOutSec;

            _txBlend = Mathf.SmoothDamp(_txBlend, targetTx, ref _txBlendVel, smoothTime, Mathf.Infinity, dt);
            if (Mathf.Abs(_txBlend - targetTx) < 0.0005f && Mathf.Abs(_txBlendVel) < 0.001f)
            {
                _txBlend = targetTx;
                _txBlendVel = 0f;
            }

            UpdateActiveCounter();
        }

        /// <summary>
        /// Item 031 (Nível 2): retorna o Transform de âncora 3D do rádio deste ObservedPlayer
        /// (prop na mão esquerda se estiver sacado, ou cintura Pelvis / Spine1 se guardado).
        /// </summary>
        public Transform? GetRadioAudioAnchor()
        {
            if (_radioPropInstance != null && _radioPropInstance.activeSelf)
                return _radioPropInstance.transform;
            if (_observedPlayer?.PlayerBones != null)
            {
                if (_observedPlayer.PlayerBones.Pelvis != null)
                    return _observedPlayer.PlayerBones.Pelvis.Original;
                if (_observedPlayer.PlayerBones.Spine1 != null)
                    return _observedPlayer.PlayerBones.Spine1;
                if (_observedPlayer.PlayerBones.Ribcage != null)
                    return _observedPlayer.PlayerBones.Ribcage.Original;
            }
            return _observedPlayer?.Transform?.Original;
        }

        /// <summary>
        /// Chamado pelo Postfix de ObservedPlayer.ObservedVisualPass (ObservedPlayer.cs:1936).
        /// Move suavemente a mão esquerda segurando o R-12 em direção à boca do jogador observado durante TX.
        /// Item 034: usa vetores de mundo (LookDirection + Vector3.up + Cross) em vez dos eixos locais rotacionados
        /// do osso Biped Head, e lê exclusivamente os sliders 3P do F12 (zero impacto na 1ª pessoa).
        /// </summary>
        public void ApplyThirdPersonPose()
        {
            if (_radioPropInstance != null && _radioPropInstance.activeSelf)
            {
                // Permite ajuste ao vivo do prop em 3P no F12 sem afetar a 1ª pessoa
                ApplyPropLocalTransform();
            }

            if (_txBlend <= 0.001f) return;
            if (_observedPlayer == null || _leftPalm == null || _leftUpperArm == null || _leftForearm == null) return;
            if (_headTransform == null) return;

            Vector3 lookForward = _observedPlayer.LookDirection;
            if (lookForward.sqrMagnitude < 0.001f)
            {
                lookForward = _observedPlayer.Transform != null ? _observedPlayer.Transform.Original.forward : Vector3.forward;
            }
            else
            {
                lookForward.Normalize();
            }

            Vector3 worldUp = Vector3.up;
            Vector3 lookRight = Vector3.Cross(worldUp, lookForward);
            if (lookRight.sqrMagnitude < 0.001f)
            {
                lookRight = _observedPlayer.Transform != null ? _observedPlayer.Transform.Original.right : Vector3.right;
            }
            else
            {
                lookRight.Normalize();
            }

            float fwd = VoIPPlugin.Radio3PTxForwardOffset != null ? VoIPPlugin.Radio3PTxForwardOffset.Value : 0.32f;
            float up = VoIPPlugin.Radio3PTxUpOffset != null ? VoIPPlugin.Radio3PTxUpOffset.Value : -0.20f;
            float right = VoIPPlugin.Radio3PTxRightOffset != null ? VoIPPlugin.Radio3PTxRightOffset.Value : -0.08f;

            Vector3 mouthTarget = _headTransform.position
                + lookForward * fwd
                + worldUp * up
                + lookRight * right;

            Vector3 targetPalmPos = Vector3.Lerp(_leftPalm.position, mouthTarget, _txBlend);
            Quaternion savedPalmRot = _leftPalm.rotation;

            WalkieTalkieHandController.SolveTwoBoneIK(_leftUpperArm, _leftForearm, _leftPalm, targetPalmPos);

            float wrx = VoIPPlugin.Radio3PTxWristRotX != null ? VoIPPlugin.Radio3PTxWristRotX.Value : 0f;
            float wry = VoIPPlugin.Radio3PTxWristRotY != null ? VoIPPlugin.Radio3PTxWristRotY.Value : -36f;
            float wrz = VoIPPlugin.Radio3PTxWristRotZ != null ? VoIPPlugin.Radio3PTxWristRotZ.Value : 70f;

            // Preserva orientação natural da palma e aplica rotação aditiva exclusiva de 3P
            _leftPalm.rotation = savedPalmRot;
            _leftPalm.localRotation *= Quaternion.Euler(wrx * _txBlend, wry * _txBlend, wrz * _txBlend);
        }

        private void RaiseRemoteLeftHand()
        {
            if (_observedPlayer == null) return;

            EnsurePropInstantiated(_observedPlayer);

            try
            {
                _observedPlayer.MovementContext?.PlayerAnimator?.SetUseLeftHand(true);
                _isRaised = true;
                _awaitingHideEvent = false;
                _hideFallbackTimer = 0f;
                _awaitingShowEvent = true;
                _showFallbackTimer = ShowFallbackTimeoutSec;
            }
            catch (Exception ex)
            {
                SftNetwork.LogErrorThrottled("ObservedRadioHandController.RaiseRemoteLeftHand", ex);
            }
        }

        private void LowerRemoteLeftHand(bool immediateHide)
        {
            if (_isRaised && _observedPlayer != null)
            {
                try
                {
                    _observedPlayer.MovementContext?.PlayerAnimator?.SetUseLeftHand(false);
                }
                catch { }
            }

            _isRaised = false;
            _awaitingShowEvent = false;
            _showFallbackTimer = 0f;

            if (immediateHide || _boundEvents == null)
            {
                _awaitingHideEvent = false;
                _hideFallbackTimer = 0f;
                HideProp();
            }
            else
            {
                _awaitingHideEvent = true;
                _hideFallbackTimer = HideFallbackTimeoutSec;
            }
        }

        private void CacheBones(ObservedPlayer player)
        {
            _leftPalm = player.PlayerBones?.LeftPalm;
            _headTransform = player.PlayerBones?.Head?.Original;
            _leftUpperArm = null;
            _leftForearm = null;

            if (_leftPalm == null) return;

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
        }

        private void SubscribeEvents(ObservedPlayer player)
        {
            try
            {
                var events = player.MovementContext?.PlayerAnimator?.EventsDispatcher?.PlayerAnimatorEvents?.LeftHandInteractionEvents;
                if (events == null) return;

                _boundEvents = events;
                _boundEvents.OnTakeEvent += OnRemoteLeftHandTake;
                _boundEvents.OnRemoveEvent += OnRemoteLeftHandRemove;
            }
            catch (Exception ex)
            {
                SftNetwork.LogErrorThrottled("ObservedRadioHandController.SubscribeEvents", ex);
                _boundEvents = null;
            }
        }

        private void UnsubscribeEvents()
        {
            if (_boundEvents == null) return;
            try
            {
                _boundEvents.OnTakeEvent -= OnRemoteLeftHandTake;
                _boundEvents.OnRemoveEvent -= OnRemoteLeftHandRemove;
            }
            catch { }
            _boundEvents = null;
        }

        private void OnRemoteLeftHandTake(IAnimatorEventParameter param)
        {
            if (!_isRaised) return;
            _awaitingShowEvent = false;
            _showFallbackTimer = 0f;
            ShowProp();
        }

        private void OnRemoteLeftHandRemove(IAnimatorEventParameter param)
        {
            if (_isRaised) return;
            _awaitingHideEvent = false;
            _hideFallbackTimer = 0f;
            HideProp();
        }

        private void ShowProp()
        {
            if (_radioPropInstance == null) return;
            ApplyPropLocalTransform();
            if (!_radioPropInstance.activeSelf)
            {
                _radioPropInstance.SetActive(true);
            }
        }

        private void HideProp()
        {
            if (_radioPropInstance != null && _radioPropInstance.activeSelf)
            {
                _radioPropInstance.SetActive(false);
            }
        }

        private void EnsurePropInstantiated(ObservedPlayer player)
        {
            if (_radioPropInstance != null) return;

            Transform? leftPalm = _leftPalm ?? player.PlayerBones?.LeftPalm;
            if (leftPalm == null) return;

            try
            {
                if (Singleton<PoolManagerClass>.Instantiated)
                {
                    var fromPool = Singleton<PoolManagerClass>.Instance.CreateFromPool<Transform>(new ResourceKey
                    {
                        path = RadioEquipmentManager.WalkieTalkieBundlePath
                    });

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
                        ApplyPropLocalTransform();
                        _radioPropInstance.SetActive(false);
                    }
                }
            }
            catch (Exception ex)
            {
                SftNetwork.LogErrorThrottled("ObservedRadioHandController.EnsurePropInstantiated", ex);
            }
        }

        private void ApplyPropLocalTransform()
        {
            if (_radioPropInstance == null) return;

            // Item 034: usa exclusivamente os sliders 3P (nunca afeta nem é afetado por ajustes 1P)
            float px = VoIPPlugin.Radio3PPropPosX != null ? VoIPPlugin.Radio3PPropPosX.Value : -0.13f;
            float py = VoIPPlugin.Radio3PPropPosY != null ? VoIPPlugin.Radio3PPropPosY.Value : -0.05f;
            float pz = VoIPPlugin.Radio3PPropPosZ != null ? VoIPPlugin.Radio3PPropPosZ.Value : 0.06f;

            float rx = VoIPPlugin.Radio3PPropRotX != null ? VoIPPlugin.Radio3PPropRotX.Value : 80f;
            float ry = VoIPPlugin.Radio3PPropRotY != null ? VoIPPlugin.Radio3PPropRotY.Value : -125f;
            float rz = VoIPPlugin.Radio3PPropRotZ != null ? VoIPPlugin.Radio3PPropRotZ.Value : -90f;

            float sc = VoIPPlugin.RadioHandScale != null ? VoIPPlugin.RadioHandScale.Value : 1.0f;

            _radioPropInstance.transform.localPosition = new Vector3(px, py, pz);
            _radioPropInstance.transform.localRotation = Quaternion.Euler(rx, ry, rz);
            _radioPropInstance.transform.localScale = new Vector3(sc, sc, sc);
        }

        private void UpdateActiveCounter()
        {
            bool shouldCount = _isRaised || _txBlend > 0.001f;
            if (shouldCount && !_countedAsActive)
            {
                _countedAsActive = true;
                _activeObservedCount++;
            }
            else if (!shouldCount && _countedAsActive)
            {
                _countedAsActive = false;
                if (_activeObservedCount > 0) _activeObservedCount--;
            }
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

        private void Cleanup()
        {
            _state = SftRadioStatePacket.StateStowed;
            _txBlend = 0f;
            _txBlendVel = 0f;
            LowerRemoteLeftHand(immediateHide: true);
            UnsubscribeEvents();
            ReleaseProp();
            _leftUpperArm = null;
            _leftForearm = null;
            _leftPalm = null;
            _headTransform = null;
            _observedPlayer = null;
            UpdateActiveCounter();
        }

        void OnDestroy()
        {
            Cleanup();
        }
    }
}
