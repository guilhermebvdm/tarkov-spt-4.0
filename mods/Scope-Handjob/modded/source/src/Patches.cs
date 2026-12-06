using System;
using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using HarmonyLib;

namespace ScopeHandjob
{
    internal static class Patches
    {
        private static Harmony harmonyInstance;

        internal static void Install(Harmony harmony)
        {
            harmonyInstance = harmony;
            Patch(harmony, AccessTools.Method(typeof(ScopeZoomHandler), "method_3"),
                postfix: nameof(ZoomInputPostfix));
            Patch(harmony, AccessTools.Method(typeof(ScopeZoomHandler), "method_4"),
                postfix: nameof(ZoomStepPostfix));
            Patch(harmony, AccessTools.Method(typeof(ScopeZoomHandler), "method_11"),
                postfix: nameof(KnobRotatePostfix)); // the ring's own turn (Knob: Ring Turn Scale)
            Patch(harmony, AccessTools.Method(typeof(Player.FirearmController), "SetScopeMode", new[] { typeof(FirearmScopeStateStruct[]) }),
                prefix: nameof(SetScopeModePrefix), postfix: nameof(SetScopeModePostfix));
            Patch(harmony, AccessTools.Method(typeof(SightModVisualControllers), "ForceChangeScopeState"),
                prefix: nameof(ForceChangeScopeStatePrefix));
            // Guard for mod sights with fewer Zooms than modes (Eukyre RMR HD). Optional: a missing method only loses it.
            MethodBase opticZoom = AccessTools.Method(typeof(SightComponent), "GetCurrentOpticZoom", Type.EmptyTypes);
            if (opticZoom != null) harmony.Patch(opticZoom, prefix: new HarmonyMethod(typeof(Patches), nameof(OpticZoomPrefix)));
            else Plugin.Log.LogWarning(Plugin.LogTag + " SightComponent.GetCurrentOpticZoom not found, short zoom list guard off");
            // Elbow smoothing: after every other AdjustElbows postfix (Stance Overhaul moves the elbow goal there too).
            MethodBase adjustElbows = AccessTools.Method(typeof(Player), "method_24", new[] { typeof(float) });
            if (adjustElbows == null) throw new MissingMethodException("game method not found for AdjustElbowsPostfix");
            harmony.Patch(adjustElbows, postfix: new HarmonyMethod(typeof(Patches), nameof(AdjustElbowsPostfix)) { priority = Priority.Last });
            ScopeScreens.Install(harmony); // thermal / night vision screens on when not aiming (optional: a missing method only loses it)
            // The hand target is set after every other IkProcess prefix: Stance Overhaul's HandIKPatch moves the gun to the
            // eye there while aiming, and a target set before that misses the moved gun. Without Priority.Last this only
            // worked because our GUID sorts after Stance Overhaul's (found 2026-11-26).
            MethodBase ikProcess = AccessTools.Method(typeof(Player), "method_20", new[] { typeof(float) });
            if (ikProcess == null) throw new MissingMethodException("game method not found for IkProcessPrefix");
            harmony.Patch(ikProcess, prefix: new HarmonyMethod(typeof(Patches), nameof(IkProcessPrefix)) { priority = Priority.Last });
            // Reload / magazine check / chamber check wait while the hand is out (1.3.0; doors etc.: InstallInteractionHolds).
            MethodBase translate = AccessTools.Method(typeof(GamePlayerOwner), "TranslateCommand", new[] { typeof(EFT.InputSystem.ECommand) });
            if (translate != null) harmony.Patch(translate, prefix: new HarmonyMethod(typeof(Patches), nameof(TranslateCommandPrefix)));
            else Plugin.Log.LogWarning(Plugin.LogTag + " GamePlayerOwner.TranslateCommand not found: reload / check commands will not wait for the hand");
        }

        /// <summary>
        /// Plugin.Start (1.3.0): doors (StartInteraction: open / close / breach / unlock), other world objects
        /// (ExecuteInteraction: switches...) and loot (Interact) wait while the hand is out. Hooked on EFT.Player and on every
        /// subclass that overrides them, so the outermost one waits: Fika's FikaPlayer sends its packet after base, so the
        /// whole call, packet included, waits and the other players stay in step.
        /// </summary>
        internal static void InstallInteractionHolds()
        {
            if (harmonyInstance == null) return;
            Type baseType = typeof(Player);
            var signatures = new (string Name, Type[] Args)[]
            {
                ("vmethod_0", new[] { typeof(EFT.Interactive.WorldInteractiveObject), typeof(EFT.Interactive.InteractionResult), typeof(Action) }),
                ("vmethod_1", new[] { typeof(EFT.Interactive.WorldInteractiveObject), typeof(EFT.Interactive.InteractionResult) }),
                ("Interact", new[] { typeof(EFT.InventoryLogic.IItemOwner), typeof(Comfort.Common.Callback) }),
            };
            string gameAssembly = baseType.Assembly.GetName().Name;
            foreach (Assembly asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                try
                {
                    if (asm.IsDynamic) continue;
                    if (asm != baseType.Assembly && !Array.Exists(asm.GetReferencedAssemblies(), n => n.Name == gameAssembly)) continue;
                    Type[] types;
                    try
                    {
                        types = asm.GetTypes();
                    }
                    catch (ReflectionTypeLoadException partial)
                    {
                        types = partial.Types;
                    }
                    foreach (Type t in types)
                    {
                        if (t == null || (t != baseType && !t.IsSubclassOf(baseType))) continue;
                        foreach ((string name, Type[] args) in signatures)
                        {
                            MethodInfo m = t.GetMethod(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly,
                                null, args, null);
                            if (m == null || m.IsAbstract) continue;
                            harmonyInstance.Patch(m, prefix: new HarmonyMethod(typeof(Patches), nameof(InteractionPrefix)));
                            if (t != baseType) Plugin.Log.LogInfo(Plugin.LogTag + " interactions wait for the hand also in " + t.FullName + "." + name + " (" + asm.GetName().Name + ")");
                        }
                    }
                }
                catch (Exception error)
                {
                    Plugin.Log.LogWarning(Plugin.LogTag + " could not look at " + asm.GetName().Name + " for interaction overrides: " + error.Message);
                }
            }
        }

        private static bool InteractionPrefix(Player __instance, MethodBase __originalMethod, object[] __args) =>
            HandDriver.HoldInteraction(__instance, __originalMethod, __args);

        private static bool TranslateCommandPrefix(GamePlayerOwner __instance, EFT.InputSystem.ECommand command,
            ref EFT.InputSystem.InputNode.ETranslateResult __result)
        {
            if (HandDriver.HoldGameCommand(__instance, command)) return true;
            __result = EFT.InputSystem.InputNode.ETranslateResult.Block; // taken: given to the game again once the hand is back
            return false;
        }

        private static void Patch(Harmony harmony, MethodBase target, string prefix = null, string postfix = null)
        {
            if (target == null) throw new MissingMethodException("game method not found for " + (prefix ?? postfix));
            harmony.Patch(target,
                prefix: prefix == null ? null : new HarmonyMethod(typeof(Patches), prefix),
                postfix: postfix == null ? null : new HarmonyMethod(typeof(Patches), postfix));
        }

        private static void ZoomInputPostfix(ScopeZoomHandler __instance, ref float __result)
        {
            __result = HandDriver.FilterZoom(__instance, __result);
            HandDriver.PlaceKnobOnce(__instance);
        }

        /// <summary>Only steps in when the sight's Zooms list is too short for its mode; otherwise the game's own code runs.</summary>
        private static bool OpticZoomPrefix(SightComponent __instance, ref float __result)
        {
            try
            {
                if (!ScopeTargets.ShortZoomList(__instance, out float zoom)) return true;
                __result = zoom;
                return false;
            }
            catch
            {
                return true;
            }
        }

        private static void KnobRotatePostfix(ScopeZoomHandler __instance)
        {
            HandDriver.AfterKnobRotate(__instance);
        }

        private static void ZoomStepPostfix(ScopeZoomHandler __instance)
        {
            HandDriver.AfterZoomStep(__instance);
        }

        private static bool SetScopeModePrefix(Player.FirearmController __instance, FirearmScopeStateStruct[] scopeStates)
        {
            if (overrideDepth > 0) return true; // already decided in a subclass override (Fika) that is calling base now
            bool go = HandDriver.InterceptMode(__instance, scopeStates);
            if (go) HandDriver.BeginModeRequest(__instance, scopeStates); // which sights this change really switches
            return go;
        }

        private static void SetScopeModePostfix()
        {
            if (overrideDepth > 0) return; // the subclass override's finalizer ends the request
            HandDriver.EndModeRequest();
        }

        // ---------------------------------------------------------------- subclass overrides (Fika)

        // Fika's own-player controller overrides SetScopeMode: it sends the change to the other players, THEN calls base.
        // Holding the change only at base let the others see it at the key press (and kept it when we dropped the press).
        // So every override of SetScopeMode gets the same decision first; when it goes ahead, the base hook stands aside.
        private static int overrideDepth;
        private static readonly System.Collections.Generic.Stack<bool> overrideWent = new System.Collections.Generic.Stack<bool>();

        /// <summary>Plugin.Start (every mod loaded): hook SetScopeMode in every subclass that overrides it.</summary>
        internal static void InstallOverrides()
        {
            if (harmonyInstance == null) return;
            Type baseType = typeof(Player.FirearmController);
            string gameAssembly = baseType.Assembly.GetName().Name;
            foreach (Assembly asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                try
                {
                    if (asm.IsDynamic) continue;
                    if (asm != baseType.Assembly && !Array.Exists(asm.GetReferencedAssemblies(), n => n.Name == gameAssembly)) continue;
                    Type[] types;
                    try
                    {
                        types = asm.GetTypes();
                    }
                    catch (ReflectionTypeLoadException partial)
                    {
                        types = partial.Types;
                    }
                    foreach (Type t in types)
                    {
                        if (t == null || t == baseType || !t.IsSubclassOf(baseType)) continue;
                        MethodInfo m = t.GetMethod("SetScopeMode", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly,
                            null, new[] { typeof(FirearmScopeStateStruct[]) }, null);
                        if (m == null || m.IsAbstract) continue;
                        harmonyInstance.Patch(m,
                            prefix: new HarmonyMethod(typeof(Patches), nameof(OverridePrefix)),
                            finalizer: new HarmonyMethod(typeof(Patches), nameof(OverrideFinalizer)));
                        Plugin.Log.LogInfo(Plugin.LogTag + " also hooked " + t.FullName + ".SetScopeMode (" + asm.GetName().Name + ")");
                    }
                }
                catch (Exception error)
                {
                    Plugin.Log.LogWarning(Plugin.LogTag + " could not look at " + asm.GetName().Name + " for SetScopeMode overrides: " + error.Message);
                }
            }
        }

        private static bool OverridePrefix(Player.FirearmController __instance, FirearmScopeStateStruct[] scopeStates)
        {
            bool go = false;
            try
            {
                go = HandDriver.InterceptMode(__instance, scopeStates);
                if (go)
                {
                    overrideDepth++;
                    HandDriver.BeginModeRequest(__instance, scopeStates);
                }
            }
            finally
            {
                overrideWent.Push(go); // the finalizer always runs, even if this prefix throws
            }
            return go; // false = the override (and its network send) does not run now; the replay goes through later
        }

        private static void OverrideFinalizer()
        {
            if (overrideWent.Count == 0) return;
            if (!overrideWent.Pop()) return;
            overrideDepth--;
            if (overrideDepth == 0) HandDriver.EndModeRequest();
        }

        /// <summary>Vanilla snaps every variable scope on the gun on any mode change: only the switched one may snap.</summary>
        private static bool ForceChangeScopeStatePrefix(SightModVisualControllers __instance)
        {
            return !HandDriver.SkipZoomSnap(__instance);
        }

        private static bool elbowErrorLogged;

        private static void AdjustElbowsPostfix(Player __instance)
        {
            try
            {
                HandDriver.AfterAdjustElbows(__instance);
            }
            catch (Exception error)
            {
                if (!elbowErrorLogged) Plugin.Log.LogError(Plugin.LogTag + " elbow smoothing failed, elbow left to the game: " + error.Message);
                elbowErrorLogged = true;
            }
        }

        private static void IkProcessPrefix(Player __instance, float distance2Camera)
        {
            HandDriver.BeforeIk(__instance, distance2Camera);
            // backlog 002: another player's hand move, received over Fika (ref: Assembly-CSharp/EFT/ObservedPlayer.cs:1981)
            if (RemoteHands.Count > 0 && !__instance.IsYourPlayer) RemoteHands.BeforeIk(__instance, distance2Camera);
        }
    }
}
