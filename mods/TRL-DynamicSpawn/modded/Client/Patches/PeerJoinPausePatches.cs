using System;
using System.Reflection;
using HarmonyLib;
using SPT.Reflection.Patching;
using TRLDynamicSpawn.Components;
using TRLDynamicSpawn.Helpers;

namespace TRLDynamicSpawn.Patches
{
    /// <summary>
    /// ref: 022 — mesmo padrão de soft-dependency por nome de CoopGameStopPatch (RaidLifecyclePatches.cs:82):
    /// resolvido por AccessTools.TypeByName pra não exigir referência de compilação a Fika.Core.dll nem a
    /// LiteNetLib (NetPeer/DisconnectInfo não estão nas referências do mod). Alvo:
    /// Fika.Core.Networking.FikaServer.OnPeerConnected(NetPeer) — assinatura única (sem overload), é o
    /// próprio método que despacha PeerConnectedEvent.
    /// </summary>
    public class PeerConnectedPausePatch : ModulePatch
    {
        public static readonly Type TargetType = AccessTools.TypeByName("Fika.Core.Networking.FikaServer");

        protected override MethodBase GetTargetMethod()
            => AccessTools.Method(TargetType, "OnPeerConnected");

        [PatchPostfix]
        private static void Postfix()
        {
            try
            {
                if (!FikaHelper.IsHostOrSolo()) return; // defensivo — FikaServer só deveria existir no host
                DynamicSpawnManager.OnPeerJoinStarted();
            }
            catch (Exception ex)
            {
                Plugin.LogSource?.LogError($"[TRL-DynamicSpawn] PeerConnectedPausePatch: {ex}");
            }
        }
    }

    /// <summary>
    /// ref: 022 — mesmo padrão do patch de conexão. Alvo: FikaServer.OnPeerDisconnected(NetPeer, DisconnectInfo).
    /// </summary>
    public class PeerDisconnectedPausePatch : ModulePatch
    {
        public static readonly Type TargetType = AccessTools.TypeByName("Fika.Core.Networking.FikaServer");

        protected override MethodBase GetTargetMethod()
            => AccessTools.Method(TargetType, "OnPeerDisconnected");

        [PatchPostfix]
        private static void Postfix()
        {
            try
            {
                if (!FikaHelper.IsHostOrSolo()) return;
                DynamicSpawnManager.OnPeerJoinEnded("peer-disconnected");
            }
            catch (Exception ex)
            {
                Plugin.LogSource?.LogError($"[TRL-DynamicSpawn] PeerDisconnectedPausePatch: {ex}");
            }
        }
    }
}
