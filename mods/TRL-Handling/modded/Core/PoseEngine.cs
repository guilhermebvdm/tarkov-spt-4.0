using EFT;
using EFT.Animations;
using UnityEngine;

namespace TarkovRedLine.Handling.Core;

/// <summary>
/// Motor de pose do jogador local (H-003). Soma à pose que o jogo montou no quadro a diferença da postura (camada de
/// postura e mira; a reação é o H-006), com uma curva por canal em cada transição (H-004). Escrita relativa: nunca
/// parte dos campos internos do jogo. Uma instância por ligação do recurso; descartada no fim da sessão. Só a thread
/// principal, uma vez por quadro. Não aloca.
/// </summary>
internal sealed class PoseEngine
{
    private const float MaxStep = 0.1f;   // travada longa (alt-tab): a transição não dá um pulo de segundos

    /// <summary>
    /// Desvio somado a um campo do jogo que ele só zera em quadro com passo de física
    /// (ref: Assembly-CSharp/TurnAwayEffector.cs:253). Se o campo ainda tem o que escrevemos, parte do valor do jogo
    /// guardado; assim o desvio nunca se acumula.
    /// </summary>
    private struct ElbowSlot
    {
        private Vector3 _game;
        private Vector3 _written;
        private bool _active;

        internal void Apply(ref Vector3 field, Vector3 add)
        {
            if (_active && field.Equals(_written)) field = _game;
            _active = false;
            if (add.Equals(Vector3.zero)) return;
            _game = field;
            field += add;
            _written = field;
            _active = true;
        }
    }

    internal readonly ProceduralWeaponAnimation Pwa;
    private readonly Player _player;
    private readonly PostureOwner _owner;
    private readonly PoseTable _table;
    private readonly CurveTable _curves;
    private readonly Transform _camera;
    private readonly TransitionRuler _ruler = new TransitionRuler();

    private readonly PoseMotion _motion = new PoseMotion();

    private int _stance;        // postura que a diferença mostra ou para a qual está indo (0 = jogo base)
    private bool _wasAiming;
    private bool _stockPivot;   // a postura atual gira na coronha
    private bool _closer;       // valor do jogo usado no ponto de giro da coronha (arma compacta sem coronha aberta)
    private bool _invalidWarned;
    private float _clockRatio = 1f;   // tempo que o jogo passa às mãos ÷ tempo real (Player.cs:26255), suavizado
    private ElbowSlot _elbowL;
    private ElbowSlot _elbowR;

    // Câmera ao mirar (PA-01-02 do H-003): como desfazer a postura no osso da arma, no espaço do pai dele.
    private int _undoFrame = -1;     // quadro em que os valores abaixo foram medidos
    private bool _undone;
    private Vector3 _gamePos;        // posição local do osso sem a postura
    private Vector3 _posePos;        // posição local do osso com a postura
    private Quaternion _undoTurn;
    private Vector3 _savedPos;
    private Quaternion _savedRot;

    private static ItemLog Log => ItemLog.Pose;

    internal PoseEngine(Player player, PostureOwner owner, PoseTable table, CurveTable curves)
    {
        _player = player;
        _owner = owner;
        _table = table;
        _curves = curves;
        Pwa = player.ProceduralWeaponAnimation;
        // Mesma rotação da raiz das mãos, sem olhar livre, inclinação nem recuo (ref: Assembly-CSharp/EFT/MovementContext.cs:554-562).
        _camera = Pwa.CameraContainer.transform;
    }

    /// <summary>Arma nova nas mãos: parte da diferença zero, sem herdar a da anterior.</summary>
    internal void ResetForWeapon()
    {
        _motion.Reset();
        _stance = 0;
        _undoFrame = -1;
        _ruler.Cancel();
    }

    /// <summary>O recurso desligou: devolve os campos de cotovelo. A pose o próprio jogo refaz no quadro seguinte.</summary>
    internal void Dispose()
    {
        EndCamera();
        ResetForWeapon();
        ApplyElbows();
    }

    /// <summary>Chamado depois que o jogo montou a pose da arma (ProceduralWeaponAnimation.ApplyComplexRotation).</summary>
    /// <param name="gameDt">Tempo que o jogo passou ao método: não é o do quadro (Player.cs:26255).</param>
    /// <param name="leftShoulder">0 a 1: quanto a arma já está no ombro esquerdo.</param>
    internal void Apply(Quaternion scopeRotation, float gameDt, float overweightAim, float leftShoulder)
    {
        float real = Time.deltaTime;
        if (real > 1e-4f) _clockRatio += (Mathf.Clamp(gameDt / real, 0.25f, 4f) - _clockRatio) * 0.05f;
        _undoFrame = -1;
        bool aiming = Pwa.IsAiming;
        // No ombro esquerdo o jogo move a câmera com o tempo real (Player.cs:26347), não com o das mãos.
        UpdateTarget(aiming, overweightAim * (leftShoulder > 0f ? 1f : _clockRatio));
        if (_motion.Moving)
        {
            // O tempo que o jogo passa ao método não é o do quadro (Player.cs:26255): usar o da Unity.
            float dt = Mathf.Min(real, MaxStep);
            bool done = _motion.Advance(dt);
            if (_ruler.Active)
            {
                _ruler.Sample(dt, _motion, CameraLocal(), Pwa.VCameraTarget);
                if (done) _ruler.End(true);
            }
        }
        ApplyElbows();

        // MOV-08: o tombamento da mira lateral é aplicado pelo jogo à direita da rotação (ProceduralWeaponAnimation.cs:1775).
        // Desfeito só na escrita; o campo do jogo fica como está, porque ele interpola a partir dele.
        bool straighten = Plugin.Cfg.StraightenCantedSights.Value && Mathf.Abs(scopeRotation.y) > 1e-4f;
        bool hasPose = _motion.Moving || _stance != 0;
        if (!hasPose && !straighten) return;

        Transform root = Pwa.HandsContainer.WeaponRootAnim;
        Vector3 pos = root.position;
        Quaternion rot = root.rotation;
        Quaternion fix = straighten ? Quaternion.Inverse(scopeRotation) : Quaternion.identity;
        if (straighten) rot *= fix;
        bool undo = hasPose && aiming;
        Quaternion gameRot = Quaternion.identity;
        if (undo)
        {
            _gamePos = root.localPosition;
            gameRot = root.localRotation * fix;   // a mira endireitada faz parte da mira final: não é desfeita
        }

        if (hasPose)
        {
            Quaternion cam = _camera.rotation;
            // Ordem: aponta, depois sobe, depois tomba, em eixos da câmera (Unity: +X abaixa o cano, +Z tomba anti-horário).
            float[] cur = _motion.Cur;
            Quaternion local = Quaternion.AngleAxis(-cur[PoseChannel.RollCw], Vector3.forward)
                             * Quaternion.AngleAxis(-cur[PoseChannel.MuzzleUp], Vector3.right)
                             * Quaternion.AngleAxis(cur[PoseChannel.MuzzleRight], Vector3.up);
            Quaternion turn = cam * local * Quaternion.Inverse(cam);
            Vector3 toPivot = rot * _motion.Get(PoseChannel.Pivot);
            // Girar em volta do ponto: ele só se desloca pelos três primeiros canais.
            pos += cam * _motion.Get(PoseChannel.Side) + toPivot - turn * toPivot;
            rot = turn * rot;
        }

        if (!IsFinite(pos, rot))
        {
            ResetForWeapon();
            if (!_invalidWarned)
            {
                _invalidWarned = true;
                Log.Warn("Valor inválido na pose da arma; quadro ignorado e diferença zerada (aviso único por sessão).");
            }
            return;
        }
        root.SetPositionAndRotation(pos, rot);
        if (undo)
        {
            _posePos = root.localPosition;
            _undoTurn = gameRot * Quaternion.Inverse(root.localRotation);
            _undoFrame = Time.frameCount;
        }
    }

    /// <summary>
    /// Antes de o jogo calcular a câmera da mira: põe o osso da arma onde ele estaria sem a postura. A câmera vai direto
    /// ao ponto final da mira, em vez de seguir a mira ainda deslocada (ref: ProceduralWeaponAnimation.cs:2002-2046).
    /// Mantém o que o jogo somou ao osso depois do motor:
    /// no ombro direito, o recolhimento na parede (ref: ProceduralWeaponAnimation.cs:1824-1836);
    /// no ombro esquerdo, a posição própria dele (ref: PlayerBones.cs:346-356), que com a troca de ombro completa já não
    /// traz a postura: lá só o giro é desfeito.
    /// </summary>
    internal void BeginCamera(float leftShoulder)
    {
        if (_undone || _undoFrame != Time.frameCount) return;
        Transform root = Pwa.HandsContainer.WeaponRootAnim;
        if (root == null) return;
        _savedPos = root.localPosition;
        _savedRot = root.localRotation;
        _undone = true;
        if (leftShoulder > 0f)
            root.localPosition = _savedPos - (_posePos - _gamePos) * (1f - Mathf.Clamp01(leftShoulder));
        else
        {
            Vector3 wall = Pwa.TurnAway != null && Pwa.TurnAway.IsDirty ? Pwa.TurnAway.Position : Vector3.zero;
            root.localPosition = _gamePos + wall + _undoTurn * (_savedPos - _posePos - wall);
        }
        root.localRotation = _undoTurn * _savedRot;
    }

    /// <summary>Devolve o osso da arma logo depois do cálculo do jogo; repetir não faz nada.</summary>
    internal void EndCamera()
    {
        if (!_undone) return;
        _undone = false;
        Transform root = Pwa.HandsContainer.WeaponRootAnim;
        if (root == null) return;
        root.localPosition = _savedPos;
        root.localRotation = _savedRot;
    }

    private void UpdateTarget(bool aiming, float aimRateFactor)
    {
        int wanted = 0;
        if (!aiming && Pwa.BlindfireBlender.Target == 0f   // tiro às cegas: vale a pose do jogo (PA-01-06)
            && _player.HandsController is Player.FirearmController
            && _player.HealthController != null && _player.HealthController.IsAlive)
            wanted = _owner.Current;

        bool aimStarted = aiming && !_wasAiming;
        _wasAiming = aiming;
        // Coronha dobrada ou aberta em postura: o ponto de giro do jogo mudou, refaz a transição para a mesma postura (PA-01-01).
        bool stockChanged = wanted != 0 && _stockPivot && Pwa._shouldMoveWeaponCloser != _closer;
        // Mirou no meio da volta à frente: a pose passa a sair no tempo da mira.
        bool aimTakesOver = aimStarted && _motion.Moving && wanted == 0;
        if (wanted == _stance && !stockChanged && !aimTakesOver) return;

        bool toAim = wanted == 0 && aiming;
        CurveSet set = toAim ? _curves.Aim : wanted != 0 ? _curves.In[wanted] : _curves.Out[_stance];
        // Taxa da câmera do jogo ao mirar (ref: ProceduralWeaponAnimation.cs:2070), convertida para tempo real.
        float scale = toAim ? _curves.AimSeconds(Pwa.AimingSpeed * Pwa.CameraSmoothSteady * aimRateFactor) : 1f;

        PoseTarget t = _table.Stances[wanted];
        // Ponto de giro congelado por transição: o do jogo muda ao mirar (ProceduralWeaponAnimation.cs:1221-1250).
        // Indo para a Stance 0, mantém o atual; saindo de diferença zero, já começa no novo (sem giro, tanto faz).
        Vector3 pivot;
        if (wanted == 0)
        {
            pivot = _motion.Get(PoseChannel.Pivot);
            _stockPivot = false;
        }
        else
        {
            _stockPivot = t.Pivot == PivotKind.Stock;
            // Saindo da mira por corrida, pulo ou inventário, o jogo não refaz esta conta (só ao soltar a tecla,
            // Player.cs:13732) e o ponto ficaria o da arma com coronha (PA-01-01). Uma vez por transição.
            if (_stockPivot) Pwa.CheckShouldMoveWeaponCloser();
            _closer = Pwa._shouldMoveWeaponCloser;
            pivot = PivotOf(t.Pivot);
            if (!_motion.Moving && _stance == 0) _motion.SetPivot(pivot);
        }

        _motion.Start(set, scale, t.Move, t.Angles, t.ElbowL, t.ElbowR, pivot);

        if (ItemLog.Curves.On)
            _ruler.Begin($"Stance {_stance} → {(toAim ? "mira" : "Stance " + wanted)}", _motion.Seconds, CameraLocal());
        if (Log.On) Log.Debug($"Pose: Stance {_stance} → {wanted}{(aiming ? " (mira)" : "")} em {_motion.Seconds:0.00} s, giro em {t.Pivot} {pivot:F3}.");
        _stance = wanted;
    }

    /// <summary>
    /// Cotovelos: o jogo soma estes campos ao alvo de cada cotovelo antes de resolver o braço, em direita/cima/frente do
    /// corpo, com 65% da inclinação do olhar (ref: Assembly-CSharp/EFT/Player.cs:27116-27133).
    /// </summary>
    private void ApplyElbows()
    {
        TurnAwayEffector ta = Pwa.TurnAway;
        if (ta == null) return;
        _elbowL.Apply(ref ta.LElbowShift_1, _motion.Get(PoseChannel.ElbowL));
        _elbowR.Apply(ref ta.RElbowShift_1, _motion.Get(PoseChannel.ElbowR));
    }

    private Vector3 PivotOf(PivotKind kind)
    {
        PlayerSpring hands = Pwa.HandsContainer;
        Transform? point = null;
        if (kind == PivotKind.Muzzle) point = hands.Fireport;
        else if (kind == PivotKind.RightHand)
        {
            TransformLinks? links = _player.HandsController != null ? _player.HandsController.HandsHierarchy : null;
            if (links != null) point = links.GetTransformOutOfRangeSafe(ECharacterWeaponBones.weapon_R_IK_marker);   // onde a mão se prende à arma
        }
        // Coronha: ponto de giro do próprio jogo, com ou sem coronha (ref: ProceduralWeaponAnimation.cs:1755-1756).
        if (point == null) return Pwa._shouldMoveWeaponCloser ? hands.RotationCenterWoStock : hands.RotationCenter;
        Transform root = hands.WeaponRootAnim;
        return Quaternion.Inverse(root.rotation) * (point.position - root.position);
    }

    private Vector3 CameraLocal()
    {
        Transform cam = Pwa.HandsContainer.CameraTransform;
        return cam != null ? cam.localPosition : Vector3.zero;
    }

    private static bool IsFinite(Vector3 p, Quaternion r)
    {
        float sum = p.x + p.y + p.z + r.x + r.y + r.z + r.w;
        return !float.IsNaN(sum) && !float.IsInfinity(sum);
    }
}
