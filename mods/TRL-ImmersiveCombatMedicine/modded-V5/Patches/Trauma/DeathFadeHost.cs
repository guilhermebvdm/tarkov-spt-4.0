using Comfort.Common;
using EFT;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// v1.20.11 — o DeathFade da câmera fica DESLIGADO em jogo normal (o FIKA o liga ao cair). A piscada e o efeito de imagem da concussão (gancho no
    /// desenho do DeathFade) precisam dele ligado; sem este contador, a piscada o desligava no fim e o efeito de imagem parava depois de ~1 s (relato real,
    /// FSR). Quem precisa chama Acquire; quando o último solta, volta ao estado original — exceto se o jogador está desmaiado/caído (o FIKA mantém ligado).
    /// Estado LIMPO por ResetAll (AP-01).
    /// </summary>
    internal static class DeathFadeHost
    {
        private static int _users;
        private static bool _orig;

        internal static void Acquire(DeathFade df)
        {
            if (df == null) return;
            if (_users == 0) _orig = df.enabled;
            _users++;
            df.enabled = true;
        }

        internal static void Release(DeathFade df)
        {
            if (_users <= 0) return;
            _users--;
            if (_users > 0 || df == null) return;
            Player me = Singleton<GameWorld>.Instance != null ? Singleton<GameWorld>.Instance.MainPlayer : null;
            bool keep = TraumaState.IsFainted || TraumaState.DownedPendingAt >= 0f || (me != null && PlayerGate.IsDowned(me));
            if (!keep) df.enabled = _orig;
        }

        internal static void ResetAll() { _users = 0; }
    }
}
