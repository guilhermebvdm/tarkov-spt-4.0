using System;
using TarkovRedLine.Handling.Core;
using TarkovRedLine.Handling.Features;

namespace TarkovRedLine.Handling;

/// <summary>Motivo de uma troca de postura, do mais forte para o mais fraco (H-002).</summary>
public enum PostureChangeReason
{
    Off = 0,      // a mecânica desligou (F12, chave geral, fim da sessão)
    Lock = 1,     // deitar, apoiar, bipé, arma fixa, escada
    Action = 2,   // reservado: postura de ação (H-008)
    Fire = 3,     // reservado: tiro a partir de postura (H-008)
    Key = 4,      // teclas e roda do mouse
    Start = 5,    // postura inicial da raid
}

/// <summary>
/// Ponto público do TRL-Handling (H-002, reanálise §4.8 e §5.1 item 7). Outros mods (CustomClasses, futuros) leem a
/// postura do jogador LOCAL e assinam a troca por dependência passiva: referência à DLL, uso só depois de conferir que
/// o plugin com.trl.handling carregou. Tudo na thread principal.
/// </summary>
public static class HandlingApi
{
    /// <summary>Sobe quando algo deste ponto público muda de forma incompatível.</summary>
    public static int ApiVersion => 1;   // propriedade, não const: o consumidor lê o valor da DLL instalada (R-03)

    /// <summary>Postura atual do jogador local, 0 a 3. 0 quando a mecânica está desligada ou fora da raid e do hideout.</summary>
    public static int Posture => StancesFeature.CurrentOwner?.Current ?? 0;

    /// <summary>Troca de postura do jogador local: (anterior, nova, motivo). Assinante que lança erro não afeta os outros.</summary>
    public static event Action<int, int, PostureChangeReason>? PostureChanged;

    internal static void RaisePostureChanged(int old, int now, PostureChangeReason reason)
    {
        Action<int, int, PostureChangeReason>? handlers = PostureChanged;
        if (handlers == null) return;
        Delegate[] list = handlers.GetInvocationList();   // só na troca de postura, nunca por quadro
        for (int i = 0; i < list.Length; i++)
        {
            try { ((Action<int, int, PostureChangeReason>)list[i])(old, now, reason); }
            catch (Exception ex) { ThrottledLog.Error(ItemLog.Stances, "assinante do evento de troca de postura (" + list[i].Method.DeclaringType?.FullName + ")", ex); }
        }
    }
}
