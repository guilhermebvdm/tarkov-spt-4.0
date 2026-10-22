using System;
using System.Collections.Concurrent;

namespace Fika.Core.Main.Utils;

/// <summary>
/// Item 023, Fix 03 — fecha a janela residual do Fix 01/02 (aviso otimista via rede, "Opção 1"):
/// se os dois jogadores começarem a mexer no MESMO carregador compartilhado antes de qualquer
/// aviso de rede chegar no outro, os dois passam pelo gate de <see cref="RemoteItemLockRegistry"/>
/// sem ver nada (ainda vazio) e começam a operação localmente. Esta classe resolve esse empate
/// DEPOIS que os dois avisos se cruzam na rede, sem round-trip a nenhum host: cada tentativa local
/// carrega um token aleatório (<see cref="GenerateToken"/>); quando o aviso de rede do OUTRO
/// jogador chega pro MESMO item, os dois lados comparam os tokens com a MESMA regra determinística
/// ("menor token vence") e chegam à mesma conclusão de forma independente — só o lado perdedor
/// cancela a própria operação (<see cref="Register"/> recebe o callback de cancelamento).
/// Token aleatório por tentativa (em vez de comparar o Id do jogador) evita que o mesmo jogador
/// sempre perca contra o outro em desempates repetidos.
/// </summary>
public static class LocalLockAttemptTracker
{
    private sealed class Attempt
    {
        public uint Token;
        public Action OnLost;
    }

    private static readonly ConcurrentDictionary<string, Attempt> _attempts = new();

    public static uint GenerateToken()
    {
        return (uint)Guid.NewGuid().GetHashCode();
    }

    /// <summary>
    /// Registra a tentativa local de usar <paramref name="itemId"/> com o token gerado por
    /// <see cref="GenerateToken"/>. <paramref name="onLost"/> é chamado (no máximo uma vez) se um
    /// aviso de rede concorrente pro mesmo item chegar com um token "vencedor" pela regra de
    /// desempate — ver <see cref="ResolveIncoming"/>.
    /// </summary>
    public static void Register(string itemId, uint token, Action onLost)
    {
        if (string.IsNullOrEmpty(itemId) || onLost == null)
        {
            return;
        }

        _attempts[itemId] = new Attempt { Token = token, OnLost = onLost };
    }

    public static void Unregister(string itemId)
    {
        if (string.IsNullOrEmpty(itemId))
        {
            return;
        }

        _attempts.TryRemove(itemId, out _);
    }

    /// <summary>
    /// Chamado ao receber um <c>ItemLockNotifyPacket</c> com <c>Locked == true</c>. Se eu também
    /// tiver uma tentativa local pendente pro MESMO item, compara os tokens — menor vence. Se eu
    /// perder, meu callback de cancelamento dispara e minha tentativa é removida (idempotente: só
    /// dispara uma vez, mesmo que dois avisos cheguem em sequência).
    /// </summary>
    public static void ResolveIncoming(string itemId, uint incomingToken)
    {
        if (string.IsNullOrEmpty(itemId))
        {
            return;
        }

        if (!_attempts.TryGetValue(itemId, out var attempt))
        {
            return;
        }

        if (incomingToken >= attempt.Token)
        {
            // Meu token vence (ou é o mesmo aviso que eu mesmo mandei, refletido de volta por
            // algum caminho de broadcast — não fazer nada em qualquer um dos dois casos).
            return;
        }

        if (_attempts.TryRemove(itemId, out var removed))
        {
            removed.OnLost();
        }
    }
}
