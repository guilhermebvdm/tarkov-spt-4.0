using EFT;
using EFT.HealthSystem;
using Fika.Core.Main.Utils;
using UnityEngine;

namespace Fika.Core.Main.Components;

/// <summary>
/// ref: item 026 — proteção temporária contra dano ao spawnar (invasão, reconexão ou início
/// normal de raid — os três passam por CoopGame.CreateLocalPlayer, ver spec técnica §0).
/// Fica ativa até o jogador se deslocar de verdade (input + velocidade real, não só tecla
/// pressionada), depois disso conta mais um período curto e desliga sozinha.
/// ref: Fix 02 — nunca "restaura" um valor capturado: escritas de terceiros em DamageCoeff
/// durante a proteção são adiadas e a última intenção é aplicada ao terminar
/// (ver ActiveHealthController_SetDamageCoeff_Patch).
/// </summary>
public class SpawnProtectionController : MonoBehaviour
{
    private const float GracePeriodSeconds = 5f;

    // ref: Fix 02 — rede de segurança caso Activate() nunca seja chamado (início de jogo sem
    // OnGameStarted, exceção no caminho de criação).
    private const float ActivationFallbackSeconds = 15f;

    // ref: Assembly-CSharp/EFT/MovementContext.cs:1110 (Velocity = ICharacterController.velocity,
    // interface própria do EFT que espelha a API do CharacterController nativo da Unity --
    // EFT/ICharacterController.cs) -- 0.01 = raiz de ~0.1 m/s, filtra jitter de ponto flutuante
    // sem atrasar percepção real.
    private const float MovementVelocitySqrEpsilon = 0.01f;

    private enum EState
    {
        PendingActivation,
        WaitingForMovement,
        GracePeriod,
        Done
    }

    /// <summary>
    /// Instância do jogador local nesta raid. Limpa em <see cref="OnDestroy"/> (sem vazar entre raids).
    /// </summary>
    public static SpawnProtectionController Current { get; private set; }

    private Player _player;
    private EState _state = EState.PendingActivation;
    private float _graceTimeLeft;
    private float _initTime;
    private float _intendedDamageCoeff;

    public void Init(Player player)
    {
        _player = player;

        if (_player?.ActiveHealthController == null)
        {
            Destroy(this);
            return;
        }

        // ref: Fix 02 — Init() não toca em saúde. Escrever 0 aqui (antes de GameWorld.OnGameStarted)
        // fazia o MegaMod capturar o nosso 0 como "valor normal" no Awake dele.
        _initTime = Time.unscaledTime;
        Current = this;
    }

    /// <summary>
    /// Chamado logo depois de <c>gameWorld.OnGameStarted()</c> (TarkovApplication_LocalGameCreator_Patch),
    /// quando outros mods já leram o DamageCoeff real e aplicaram o estado atual deles.
    /// </summary>
    public void Activate()
    {
        if (_state != EState.PendingActivation)
        {
            return;
        }

        var healthController = _player?.ActiveHealthController;
        if (healthController == null)
        {
            _state = EState.Done;
            return;
        }

        // Ainda em PendingActivation: a escrita abaixo não é interceptada pelo patch.
        _intendedDamageCoeff = healthController.DamageCoeff;
        healthController.SetDamageCoeff(0f);
        _state = EState.WaitingForMovement;

        FikaGlobals.LogInfo(
            $"[SpawnProtectionController] Proteção ativada (DamageCoeff anterior: {_intendedDamageCoeff}, " +
            $"{Time.unscaledTime - _initTime:F1}s após o Init).");
    }

    /// <summary>
    /// Chamado pelo patch de SetDamageCoeff. Retorna true se a escrita foi de um terceiro, durante a
    /// proteção, no controlador do jogador protegido — nesse caso só anotamos a intenção e a escrita
    /// real é adiada até o fim da proteção.
    /// </summary>
    public bool TryInterceptExternalWrite(ActiveHealthController instance, float value)
    {
        if (_state != EState.WaitingForMovement && _state != EState.GracePeriod)
        {
            return false;
        }

        if (!ReferenceEquals(instance, _player?.ActiveHealthController))
        {
            return false;
        }

        _intendedDamageCoeff = value;
        return true;
    }

    private void Update()
    {
        if (_state == EState.Done || _player == null)
        {
            return;
        }

        if (_state == EState.PendingActivation)
        {
            if (Time.unscaledTime - _initTime >= ActivationFallbackSeconds)
            {
                FikaGlobals.LogWarning(
                    "[SpawnProtectionController] Activate() não foi chamado a tempo -- ativando pelo fallback.");
                Activate();
            }
            return;
        }

        if (_state == EState.WaitingForMovement)
        {
            var movementContext = _player.MovementContext;
            if (movementContext != null && movementContext.MovementDirection != Vector2.zero)
            {
                // ref: CR-01-01 — só o componente HORIZONTAL da velocidade conta (zera o eixo Y).
                // O vetor completo de Velocity inclui queda/assentamento vertical no spawn (pontos
                // de spawn costumam ficar levemente acima do chão); sem isso, segurar uma tecla de
                // movimento enquanto o personagem ainda está caindo até o chão (gravidade, não
                // andar de verdade) dispararia a contagem de 5s cedo demais.
                var horizontalVelocity = movementContext.Velocity;
                horizontalVelocity.y = 0f;
                if (horizontalVelocity.sqrMagnitude > MovementVelocitySqrEpsilon)
                {
                    _state = EState.GracePeriod;
                    _graceTimeLeft = GracePeriodSeconds;
                }
            }
            return;
        }

        if (_state == EState.GracePeriod)
        {
            _graceTimeLeft -= Time.deltaTime;
            if (_graceTimeLeft <= 0f)
            {
                EndProtection();
            }
        }
    }

    private void EndProtection()
    {
        if (_state == EState.Done)
        {
            return;
        }

        var wasActive = _state != EState.PendingActivation;
        // Done antes da escrita: a escrita abaixo não pode ser interceptada pelo patch.
        _state = EState.Done;

        if (!wasActive)
        {
            return;
        }

        var healthController = _player?.ActiveHealthController;
        if (healthController == null)
        {
            return;
        }

        // ref: Fix 02 — aplica a última intenção conhecida (valor original ou o último pedido por
        // outro mod durante a proteção), em vez de "restaurar" um valor capturado.
        healthController.SetDamageCoeff(_intendedDamageCoeff);
        FikaGlobals.LogInfo(
            $"[SpawnProtectionController] Proteção encerrada, DamageCoeff = {_intendedDamageCoeff}.");
    }

    // ref: item 026 — rede de segurança universal: Unity chama OnDestroy quando o GameObject do
    // jogador é destruído (morte, extração, fim de raid, desconexão) -- cobre todos os corner
    // cases da spec funcional sem precisar assinar eventos separados pra cada um.
    private void OnDestroy()
    {
        EndProtection();
        if (Current == this)
        {
            Current = null;
        }
    }
}
