using EFT;
using EFT.Animations;
using UnityEngine;

namespace TarkovRedLine.Handling.Core;

/// <summary>
/// Motor de pose do jogador local (H-003). Soma à pose que o jogo montou no quadro a diferença da postura (camada de
/// postura e mira; a reação é o H-006). Escrita relativa: nunca parte dos campos internos do jogo. Uma instância por
/// ligação do recurso; descartada no fim da sessão. Só a thread principal, uma vez por quadro. Não aloca.
/// </summary>
internal sealed class PoseEngine
{
    private const float MaxStep = 0.1f;   // travada longa (alt-tab): a transição não dá um pulo de segundos

    private struct Channels
    {
        internal Vector3 Move;
        internal Vector3 Angles;
        internal Vector3 Pivot;     // do osso da arma ao ponto de giro, no espaço do osso; congelado por transição
        internal Vector3 ElbowL;
        internal Vector3 ElbowR;
    }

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
    private readonly Transform _camera;

    private Channels _cur;      // diferença visível agora
    private Channels _from;
    private Channels _to;
    private float _elapsed;
    private float _seconds;
    private bool _moving;
    private int _stance;        // postura que a diferença mostra ou para a qual está indo (0 = jogo base)
    private bool _wasAiming;
    private bool _stockPivot;   // a postura atual gira na coronha
    private bool _closer;       // valor do jogo usado no ponto de giro da coronha (arma compacta sem coronha aberta)
    private bool _invalidWarned;
    private ElbowSlot _elbowL;
    private ElbowSlot _elbowR;

    private static ItemLog Log => ItemLog.Pose;

    internal PoseEngine(Player player, PostureOwner owner, PoseTable table)
    {
        _player = player;
        _owner = owner;
        _table = table;
        Pwa = player.ProceduralWeaponAnimation;
        // Mesma rotação da raiz das mãos, sem olhar livre, inclinação nem recuo (ref: Assembly-CSharp/EFT/MovementContext.cs:554-562).
        _camera = Pwa.CameraContainer.transform;
    }

    /// <summary>Arma nova nas mãos: parte da diferença zero, sem herdar a da anterior.</summary>
    internal void ResetForWeapon()
    {
        _cur = default;
        _moving = false;
        _stance = 0;
    }

    /// <summary>O recurso desligou: devolve os campos de cotovelo. A pose o próprio jogo refaz no quadro seguinte.</summary>
    internal void Dispose()
    {
        ResetForWeapon();
        ApplyElbows();
    }

    /// <summary>Chamado depois que o jogo montou a pose da arma (ProceduralWeaponAnimation.ApplyComplexRotation).</summary>
    internal void Apply(Quaternion scopeRotation)
    {
        bool aiming = Pwa.IsAiming;
        UpdateTarget(aiming);
        if (_moving) Advance();
        ApplyElbows();

        // MOV-08: o tombamento da mira lateral é aplicado pelo jogo à direita da rotação (ProceduralWeaponAnimation.cs:1775).
        // Desfeito só na escrita; o campo do jogo fica como está, porque ele interpola a partir dele.
        bool straighten = Plugin.Cfg.StraightenCantedSights.Value && Mathf.Abs(scopeRotation.y) > 1e-4f;
        bool hasPose = _moving || _stance != 0;
        if (!hasPose && !straighten) return;

        Transform root = Pwa.HandsContainer.WeaponRootAnim;
        Vector3 pos = root.position;
        Quaternion rot = root.rotation;
        if (straighten) rot *= Quaternion.Inverse(scopeRotation);

        if (hasPose)
        {
            Quaternion cam = _camera.rotation;
            // Ordem: aponta, depois sobe, depois tomba, em eixos da câmera (Unity: +X abaixa o cano, +Z tomba anti-horário).
            Quaternion local = Quaternion.AngleAxis(-_cur.Angles.z, Vector3.forward)
                             * Quaternion.AngleAxis(-_cur.Angles.x, Vector3.right)
                             * Quaternion.AngleAxis(_cur.Angles.y, Vector3.up);
            Quaternion turn = cam * local * Quaternion.Inverse(cam);
            Vector3 toPivot = rot * _cur.Pivot;
            pos += cam * _cur.Move + toPivot - turn * toPivot;   // girar em volta do ponto: ele só se desloca por Move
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
    }

    private void UpdateTarget(bool aiming)
    {
        int wanted = 0;
        if (!aiming && Pwa.BlindfireBlender.Target == 0f   // tiro às cegas: vale a pose do jogo (PA-01-06)
            && _player.HandsController is Player.FirearmController
            && _player.HealthController != null && _player.HealthController.IsAlive)
            wanted = _owner.Current;

        bool aimChanged = aiming != _wasAiming;
        _wasAiming = aiming;
        // Coronha dobrada ou aberta em postura: o ponto de giro do jogo mudou, refaz a transição para a mesma postura (PA-01-01).
        bool stockChanged = wanted != 0 && _stockPivot && Pwa._shouldMoveWeaponCloser != _closer;
        if (wanted == _stance && !stockChanged) return;

        PoseTarget t = _table.Stances[wanted];
        bool fromZero = !_moving && _stance == 0;
        _from = _cur;
        _to = new Channels { Move = t.Move, Angles = t.Angles, ElbowL = t.ElbowL, ElbowR = t.ElbowR };
        // Ponto de giro congelado por transição: o do jogo muda ao mirar (ProceduralWeaponAnimation.cs:1221-1250).
        // Indo para a Stance 0, mantém o atual; saindo de diferença zero, já começa no novo (sem giro, tanto faz).
        if (wanted == 0)
        {
            _to.Pivot = _cur.Pivot;
            _stockPivot = false;
        }
        else
        {
            _stockPivot = t.Pivot == PivotKind.Stock;
            // Saindo da mira por corrida, pulo ou inventário, o jogo não refaz esta conta (só ao soltar a tecla,
            // Player.cs:13732) e o ponto ficaria o da arma com coronha (PA-01-01). Uma vez por transição.
            if (_stockPivot) Pwa.CheckShouldMoveWeaponCloser();
            _closer = Pwa._shouldMoveWeaponCloser;
            _to.Pivot = PivotOf(t.Pivot);
        }
        if (fromZero) _from.Pivot = _to.Pivot;
        _elapsed = 0f;
        _seconds = aimChanged ? _table.AimSeconds : t.Seconds;
        _moving = true;
        if (Log.On) Log.Debug($"Pose: Stance {_stance} → {wanted}{(aiming ? " (mira)" : "")} em {_seconds:0.00} s, giro em {t.Pivot} {_to.Pivot:F3}.");
        _stance = wanted;
    }

    private void Advance()
    {
        // O tempo que o jogo passa ao método não é o do quadro (Player.cs:26255): usar o da Unity.
        _elapsed += Mathf.Min(Time.deltaTime, MaxStep);
        float u = _elapsed / _seconds;
        if (u >= 1f)
        {
            _cur = _to;        // exato: na mira e na Stance 0, diferença zero de verdade
            _moving = false;
            return;
        }
        float s = u * u * (3f - 2f * u);   // provisório até as curvas por canal do H-004
        _cur.Move = Vector3.LerpUnclamped(_from.Move, _to.Move, s);
        _cur.Angles = Vector3.LerpUnclamped(_from.Angles, _to.Angles, s);
        _cur.Pivot = Vector3.LerpUnclamped(_from.Pivot, _to.Pivot, s);
        _cur.ElbowL = Vector3.LerpUnclamped(_from.ElbowL, _to.ElbowL, s);
        _cur.ElbowR = Vector3.LerpUnclamped(_from.ElbowR, _to.ElbowR, s);
    }

    /// <summary>
    /// Cotovelos: o jogo soma estes campos ao alvo de cada cotovelo antes de resolver o braço, em direita/cima/frente do
    /// corpo, com 65% da inclinação do olhar (ref: Assembly-CSharp/EFT/Player.cs:27116-27133).
    /// </summary>
    private void ApplyElbows()
    {
        TurnAwayEffector ta = Pwa.TurnAway;
        if (ta == null) return;
        _elbowL.Apply(ref ta.LElbowShift_1, _cur.ElbowL);
        _elbowR.Apply(ref ta.RElbowShift_1, _cur.ElbowR);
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

    private static bool IsFinite(Vector3 p, Quaternion r)
    {
        float sum = p.x + p.y + p.z + r.x + r.y + r.z + r.w;
        return !float.IsNaN(sum) && !float.IsInfinity(sum);
    }
}
