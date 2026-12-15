using System;

namespace TarkovRedLine.Handling.Core;

/// <summary>Travas que obrigam a Stance 0 enquanto duram (H-002). Bits: várias podem valer ao mesmo tempo.</summary>
[Flags]
internal enum PostureLock
{
    None = 0,
    Prone = 1,        // deitado
    Mount = 2,        // apoio ativo numa superfície
    Bipod = 4,        // bipé aberto (mesmo significado do StancesAndMobility)
    Stationary = 8,   // arma fixa do cenário
    Ladder = 16,      // escada do Climbable Ladders
}

/// <summary>
/// Dono da postura do jogador local (H-002, reanálise §5.1 item 2). Uma instância por ligação da mecânica de
/// posturas, descartada quando ela desliga (fim da sessão, F12, chave geral). Só a thread principal mexe aqui.
/// </summary>
internal sealed class PostureOwner
{
    internal const int Stance0 = 0;
    internal const int LowReady = 2;

    private PostureLock _locks;

    internal int Current { get; private set; }
    internal bool Locked => _locks != PostureLock.None;
    internal PostureLock Locks => _locks;

    private static ItemLog Log => ItemLog.Stances;

    /// <summary>
    /// Pedido de troca. Desligar e trava sempre passam; com trava ativa, os outros motivos são recusados.
    /// Ação e tiro (H-008) já têm prioridade reservada acima da tecla.
    /// </summary>
    internal bool Request(int target, PostureChangeReason reason)
    {
        if (target < 0 || target > 3) return false;
        if (Locked && reason != PostureChangeReason.Off && reason != PostureChangeReason.Lock)
        {
            if (Log.On) Log.Debug($"Pedido recusado: Stance {target} ({ReasonName(reason)}), trava ativa: {_locks}.");
            return false;
        }
        Set(target, reason);
        return true;
    }

    internal void SetLock(PostureLock kind, bool on)
    {
        PostureLock before = _locks;
        _locks = on ? (_locks | kind) : (_locks & ~kind);
        if (_locks == before) return;
        if (Log.On) Log.Debug($"Trava {kind} {(on ? "ligou" : "desligou")}; travas ativas: {_locks}.");
        if (Locked && Current != Stance0) Set(Stance0, PostureChangeReason.Lock);
    }

    /// <summary>A mecânica desligou: volta à Stance 0 com evento, sem recusa possível.</summary>
    internal void TurnOff()
    {
        _locks = PostureLock.None;
        Set(Stance0, PostureChangeReason.Off);
    }

    private void Set(int target, PostureChangeReason reason)
    {
        if (target == Current) return;
        int old = Current;
        Current = target;
        if (Log.On) Log.Debug($"Postura {old} → {target} ({ReasonName(reason)}).");
        HandlingApi.RaisePostureChanged(old, target, reason);
    }

    internal static string ReasonName(PostureChangeReason r) => r switch
    {
        PostureChangeReason.Off => "desligar",
        PostureChangeReason.Lock => "trava",
        PostureChangeReason.Action => "ação",
        PostureChangeReason.Fire => "tiro",
        PostureChangeReason.Key => "tecla",
        PostureChangeReason.Start => "início",
        _ => r.ToString(),
    };
}
