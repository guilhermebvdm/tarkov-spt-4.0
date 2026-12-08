using System;
using System.Runtime.CompilerServices;
using EFT;
using SAIN;
using SAIN.Components;
using UnityEngine;

namespace TRL_SpeakFromTarkov.Audio
{
    /// <summary>
    /// Ponte direta tipada (zero Reflection) para o SAIN.
    /// Isolada em classe separada + NoInlining para que o JIT do Mono/Unity NUNCA tente
    /// resolver SAIN.dll quando o SAIN não estiver instalado (SoftDependency).
    /// Só deve ser chamada após confirmar BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey("me.sol.sain").
    /// ref: backlog/022-auditoria-bot-nao-ouve-voz-jogador/ (v1.12.3)
    /// </summary>
    internal static class SainHearingBridge
    {
        public const string SainPluginGuid = "me.sol.sain";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool TryPlayConversationSound(Player player, Vector3 soundPos, float rangeMeters, EPhraseTrigger trigger)
        {
            if (player == null || string.IsNullOrEmpty(player.ProfileId))
                return false;

            try
            {
                var manager = BotManagerComponent.Instance;
                var botHearing = manager?.BotHearing;
                if (botHearing == null)
                    return false;

                // Dispara PlayerTalked diretamente no SAIN (sem chamar Player.Say -> PMC 100% mudo para jogadores,
                // mas bots do SAIN ouvem, reagem verbalmente via PlayerTalk e investigam via AddPointToSearch).
                ETagStatus mask = trigger == EPhraseTrigger.OnFight ? ETagStatus.Combat : ETagStatus.Unaware;
                botHearing.PlayerTalked(trigger, mask, player);

                // Também alimenta PlayAISound com o alcance exato calculado pelo volume do microfone (3-60m)
                botHearing.PlayAISound(player.ProfileId, SAINSoundType.Conversation, soundPos, rangeMeters, 1.0f);
                return true;
            }
            catch (Exception ex)
            {
                Network.SftNetwork.LogErrorThrottled("SainHearingBridge.TryPlayConversationSound", ex);
                return false;
            }
        }
    }
}
