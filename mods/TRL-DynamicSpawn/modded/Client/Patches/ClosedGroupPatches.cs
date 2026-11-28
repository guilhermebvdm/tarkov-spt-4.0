using System;
using System.Reflection;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;
using TRLDynamicSpawn.Components;
using TRLDynamicSpawn.Helpers;

namespace TRLDynamicSpawn.Patches
{
    /// <summary>
    /// ref: 031 — grupo fechado. O jogo decide o grupo de cada bot novo numa só chamada,
    /// BotSpawner.GetGroupAndSetEnemies (Assembly-CSharp/EFT/BotSpawner.cs:318, entregue como groupAction em :973 e usado em
    /// BotCreatorClass.cs:203). Para bots do mod:
    ///  - o grupo do ticket já existe e tem bot vivo (ou ainda não ativado) → entra nele, mesmo travado e de outra facção;
    ///  - senão (primeiro membro, bot sozinho, grupo sem vivos) → o jogo cria um grupo novo (busca da zona vetada) e o mod o trava.
    /// Bots do jogo seguem o fluxo normal; grupos travados do mod não aparecem na busca deles (BotZoneGroupsDictionary.cs:66).
    /// </summary>
    public class ModGroupAssignPatch : ModulePatch
    {
        public static readonly MethodBase Target = AccessTools.Method(typeof(BotSpawner), nameof(BotSpawner.GetGroupAndSetEnemies));

        [ThreadStatic] internal static bool ForceNewGroup;
        [ThreadStatic] private static string _pendingProfileId;
        [ThreadStatic] private static BotOwner _pendingBot;
        [ThreadStatic] private static BotZone _pendingZone;
        [ThreadStatic] private static BotsGroup _previousRegistered;   // PA-01-02 — grupo de Scav registrado antes da chamada
        [ThreadStatic] private static WildSpawnType _pendingRole;

        protected override MethodBase GetTargetMethod() => Target;

        [PatchPrefix]
        private static bool Prefix(BotSpawner __instance, BotOwner bot, BotZone zone, ref BotsGroup __result)
        {
            // Zera o estado da chamada anterior mesmo que ela tenha lançado antes do Finalizer
            ForceNewGroup = false;
            _pendingProfileId = null; _pendingBot = null; _pendingZone = null; _previousRegistered = null;
            try
            {
                if (FikaHelper.IsClient()) return true;
                var id = bot?.Profile?.Id;
                var dsm = DynamicSpawnManager.Instance;
                if (id == null || dsm == null) return true;
                if (!dsm.TryGetModGroup(id, out BotsGroup group, out bool hasAliveBot)) return true;   // bot do jogo: fluxo normal

                if (group != null && hasAliveBot)
                {
                    __instance.method_4(bot);   // ref: BotSpawner.cs:861 — a mesma preparação de inimigos/aliados que o jogo faz ao juntar
                    __result = group;
                    dsm.OnModGroupAssigned(id, bot, group, false);
                    return false;
                }

                // Grupo novo: veta a busca da zona e deixa o jogo criar/registrar o grupo como sempre (BotSpawner.cs:332-343 / :350-362)
                ForceNewGroup = true;
                _pendingProfileId = id;
                _pendingBot = bot;
                _pendingZone = zone;
                _pendingRole = bot.Profile.Info.Settings.Role;

                // PA-01-02 — papel comum (Scav): o registro da zona é por papel e o grupo novo SUBSTITUIRIA o anterior
                // (GClass575.Set :118-122; GClass575 = BotZoneGroups no 4.1). Guarda o anterior para devolvê-lo no Postfix.
                if (!BotSettingsRepoClass.IsBoss(_pendingRole) && !BotSettingsRepoClass.IsFollower(_pendingRole)
                    && zone != null && __instance.Groups.TryGetValue(zone, out var zoneGroups) && zoneGroups?.Data != null
                    && zoneGroups.Data.TryGetValue(_pendingRole, out var prev))
                {
                    _previousRegistered = prev;
                }
                return true;
            }
            catch (Exception ex)
            {
                ForceNewGroup = false;
                Plugin.LogSource.LogError($"[TRL-DynamicSpawn] ModGroupAssignPatch: {ex}");
                return true;
            }
        }

        [PatchPostfix]
        private static void Postfix(BotSpawner __instance, BotsGroup __result)
        {
            if (!ForceNewGroup) return;
            try
            {
                if (__result == null) return;

                // PA-01-02 — devolve o grupo anterior ao registro e registra o novo sem chave (GetGroups percorre os dois)
                if (_previousRegistered != null && _previousRegistered != __result && _pendingZone != null
                    && __instance.Groups.TryGetValue(_pendingZone, out var zoneGroups) && zoneGroups?.Data != null
                    && zoneGroups.Data.TryGetValue(_pendingRole, out var nowRegistered) && nowRegistered == __result)
                {
                    zoneGroups.Data[_pendingRole] = _previousRegistered;
                    zoneGroups.AddNoKey(__result);   // ref: GClass575.cs:192
                }

                DynamicSpawnManager.Instance?.OnModGroupAssigned(_pendingProfileId, _pendingBot, __result, true);   // grava e trava
            }
            catch (Exception ex)
            {
                Plugin.LogSource.LogError($"[TRL-DynamicSpawn] ModGroupAssignPatch postfix: {ex}");
            }
        }

        [PatchFinalizer]
        private static void Finalizer()
        {
            ForceNewGroup = false;
            _pendingProfileId = null; _pendingBot = null; _pendingZone = null; _previousRegistered = null;
        }
    }

    /// <summary>
    /// ref: 031 — com ForceNewGroup ligado (só durante GetGroupAndSetEnemies de um bot do mod), a busca "grupo existente na
    /// zona" falha e o jogo cria um grupo novo. ref: Assembly-CSharp/BotZoneGroupsDictionary.cs:57
    /// </summary>
    public class ForceNewGroupLookupPatch : ModulePatch
    {
        public static readonly MethodBase Target = AccessTools.Method(typeof(BotZoneGroupsDictionary), nameof(BotZoneGroupsDictionary.TryGetValue),
            new[] { typeof(BotZone), typeof(EPlayerSide), typeof(WildSpawnType), typeof(BotsGroup).MakeByRefType(), typeof(bool) });

        protected override MethodBase GetTargetMethod() => Target;

        [PatchPrefix]
        private static bool Prefix(ref BotsGroup group, ref bool __result)
        {
            if (!ModGroupAssignPatch.ForceNewGroup) return true;
            group = null;
            __result = false;
            return false;
        }
    }
}
