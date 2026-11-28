using System;
using System.Linq;
using System.Reflection;
using Comfort.Common;
using EFT;
using HarmonyLib;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 033 — concussão de explosão em 3 zonas. Prefix/Finalizer/Postfix no método ESTÁTICO de extensão Explosion(this IExplosiveItem, …)
    /// (classe ofuscada = EFT.ExplosionSharedMethods; resolvido por VARREDURA: nome + 1º parâmetro IExplosiveItem — AP-09).
    /// Vale para todo IExplosiveItem com concussão (granada, claymore, armadilha de mapa, artilharia): ref GClass2085.cs:299, chamadores
    /// Grenade.cs:411 / MineDirectional.cs:259 / HandlerExplosion.cs:56. O Postfix roda no MESMO método do vanilla, então herda o mesmo local de
    /// execução da chamada nativa de DoContusion (GClass2085.cs:262) — cada máquina aplica ao SEU jogador local; o host trata os bots.
    /// </summary>
    [HarmonyPatch]
    internal static class ConcussionExplosionPatch
    {
        internal static bool InVanillaExplosion;

        static MethodBase TargetMethod()
        {
            MethodBase found = AccessTools.GetTypesFromAssembly(typeof(Player).Assembly)
                .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Static))
                .FirstOrDefault(m =>
                {
                    if (m.Name != "Explosion") return false;
                    ParameterInfo[] p = m.GetParameters();
                    return p.Length >= 5 && p[0].ParameterType == typeof(IExplosiveItem) && p[1].ParameterType == typeof(Vector3);
                });
            if (found == null) TRLImmersiveCombatMedicinePlugin.ModLogger.LogError("[Choque] Explosion(IExplosiveItem, Vector3, …) não encontrado: concussão de explosão ICM indisponível (vale a nativa).");
            return found;
        }

        [HarmonyPrefix]
        static void Prefix(IExplosiveItem grenadeItem)
        {
            InVanillaExplosion = ConcussionTriggerCfg.Enabled && ConcussionTriggerCfg.GrenadeEnabled && grenadeItem != null && !grenadeItem.IsDummy;
        }

        [HarmonyFinalizer]
        static void Finalizer() { InVanillaExplosion = false; } // sempre limpa (AP-07/08), mesmo com exceção

        [HarmonyPostfix]
        static void Postfix(IExplosiveItem grenadeItem, Vector3 explosionPosition)
        {
            if (!ConcussionTriggerCfg.Enabled || !ConcussionTriggerCfg.GrenadeEnabled || grenadeItem == null || grenadeItem.IsDummy) return; // GClass2085.cs:301
            try
            {
                Vector3 c = grenadeItem.Contusion; // x = raio forte, y = raio onde o vanilla zera, z = duração máxima — GClass2085.cs:250
                float x = c.x, y = c.y, z = c.z;
                if (z <= 0f || y <= 0f) return;
                // ContusionDistance existe no servidor mas NÃO chega ao cliente: alcance da zona fraca aproximado (spec §7)
                float reach = Mathf.Max(y * ConcussionTriggerCfg.WeakReach, grenadeItem.MaxExplosionDistance * 1.4f);
                GameWorld gw = Singleton<GameWorld>.Instance;
                if (gw == null) return;
                // granada de luz e som (flashbang): sem fragmentos, sem raio de explosão e com cegueira — só cega e dá concussão, NUNCA desmaia
                // (nem pelo apagão da 3ª concussão nem pelo esforço enquanto ela durar)
                // ref: CR-01-05 — o jogo lê Blindness.y (raio) e Blindness.z (duração): ThrowWeapItemClass.cs:88, GClass2085.cs:306, GClass2080.cs:44,57
                EShockKind kindOfBlast = grenadeItem.FragmentsCount <= 0 && grenadeItem.MaxExplosionDistance <= 0f && (grenadeItem.Blindness.y > 0f || grenadeItem.Blindness.z > 0f)
                    ? EShockKind.Flash : EShockKind.Acoustic;
                var list = gw.AllAlivePlayersList; // ref: GameWorld.cs:556 (membro de instância)
                for (int i = list.Count - 1; i >= 0; i--)
                {
                    Player p = list[i];
                    if (p == null || !(p.IsYourPlayer || p.IsAI)) continue;
                    float d = Vector3.Distance(p.Position, explosionPosition);
                    float I = Zone(d, x, y, reach);
                    if (I <= 0.05f) continue;
                    float zoneI = I;
                    I *= WallFactor(p, explosionPosition, d, y);
                    // item 035: o empurrão segue a ZONA (forte/média/fraca); parede entre a explosão e o alvo derruba um nível
                    if (ImpactReactionCfg.Enabled && ImpactReactionCfg.ExplosionsEnabled && I > 0.05f && (p.IsYourPlayer || (p.IsAI && ConcussionTriggerCfg.BotsEnabled && !IgnoresGrenade(p))))
                    {
                        EImpactLevel lvl = d <= Mathf.Max(ConcussionTriggerCfg.StrongZone, 1.33f * x) ? EImpactLevel.Strong : d <= y ? EImpactLevel.Medium : EImpactLevel.Weak;
                        if (I < zoneI - 0.01f && lvl > EImpactLevel.Weak) lvl--;
                        ImpactReaction.OnExplosion(p, explosionPosition, lvl);
                    }
                    float dur = z * I;
                    if (dur < 1.5f) continue;
                    if (p.IsYourPlayer)
                    {
                        if (TraumaState.IsFainted || PlayerGate.IsDowned(p)) continue;
                        TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Choque] explosao d={d:0.0}m zona->intensidade={I:0.00} dur={dur:0.#}s tipo={kindOfBlast}"); // ref: CR-01-05
                        ConcussionTriggers.ApplyNative(p.ActiveHealthController, dur, I, kindOfBlast);
                    }
                    else if (p.IsAI && ConcussionTriggerCfg.BotsEnabled && !IgnoresGrenade(p))
                        ConcussionBotShock.Apply(p, I, dur, kindOfBlast);
                }
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogError($"[Choque] explosão: {ex.Message}");
            }
        }

        /// <summary>forte=1,0 até dForte=max(Strong Zone, 1,33·x); média 1,0→mid até y (onde o jogo zera); fraca mid→0 em [y, alcance].</summary>
        internal static float Zone(float d, float x, float y, float reach)
        {
            float dStrong = Mathf.Max(ConcussionTriggerCfg.StrongZone, 1.33f * x);
            float mid = ConcussionTriggerCfg.MediumEnd;
            if (d <= dStrong) return 1f;
            if (d <= y) return Mathf.Lerp(1f, mid, (d - dStrong) / Mathf.Max(0.01f, y - dStrong));
            if (d <= reach) return mid * (1f - (d - y) / Mathf.Max(0.01f, reach - y));
            return 0f;
        }

        /// <summary>1 Linecast por jogador (máscara de obstáculos de granada do vanilla — GClass2080.cs:28): forte/média × Wall Factor; fraca sem visão = 0.</summary>
        private static float WallFactor(Player p, Vector3 pos, float d, float y)
        {
            bool weak = d > y;
            if (weak && !ConcussionTriggerCfg.WeakNeedsLos) return 1f;
            bool blocked;
            try { blocked = Physics.Linecast(pos, p.PlayerBones.Head.position, LayerMaskClass.GrenadeObstaclesColliderMask); }
            catch { return 1f; }
            if (!blocked) return 1f;
            return weak ? 0f : ConcussionTriggerCfg.WallFactor;
        }

        /// <summary>O vanilla ignora bots com GRENADE_DAMAGE_IGNORE (GClass2085.cs:314).</summary>
        private static bool IgnoresGrenade(Player bot)
        {
            try { return bot.AIData?.BotOwner?.Settings?.FileSettings?.Mind?.GRENADE_DAMAGE_IGNORE == true; }
            catch { return false; }
        }
    }
}
