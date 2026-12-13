using System;
using BepInEx.Configuration;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

namespace BodyCamera
{
    // Item 003: the camera turns to where each weapon action happens.
    // The mag check keeps its own look in BodyCamMagCheck; this class covers the other actions.
    // No Harmony patch: the current firearm operation is read every frame from the local player.
    internal static class BodyCamActionLook
    {
        internal enum Action { None, Reload, ChamberCheck, UnloadChamber, Malfunction, Inspect, AmmoLoad }

        private enum Target { None, Fixed, Follow, WeaponCenter }

        internal static ConfigEntry<float> CfgReload;
        internal static ConfigEntry<float> CfgChamber;
        internal static ConfigEntry<float> CfgUnload;
        internal static ConfigEntry<float> CfgMalfunction;
        internal static ConfigEntry<float> CfgInspect;

        // Same timing and limit as the mag check look (BodyCamMagCheck.cs:18-20).
        private const float LookIn = 0.3f;
        private const float LookOut = 0.4f;
        private const float LookMaxDeg = 60f;
        private const float AimSmooth = 0.08f;
        private const float MaxPartSize = 1.5f;   // ref: PA-01-02 — drops laser/flashlight beams and effects

        private static Action _action;
        private static object _source;            // operation (or hands) the point was resolved for (AP-08)
        private static Target _target;
        private static Transform _root;           // anchor: Weapon_root, or the followed transform
        private static Vector3 _local;            // ref: PA-01-01 — point fixed in weapon space
        private static Renderer[] _renderers;
        private static float _look;
        private static float _k;
        private static Vector2 _angles;
        private static int _missLogged;           // one bit per Action, cleared per raid

        // ref: PA-01-03 — hands type checked once per type change, not every frame.
        private static Type _handsType;
        private static bool _handsIsLoadAmmo;

        internal static bool HoldsRaidObjects
        {
            get { return _root != null || _renderers != null || _source != null; }
        }

        internal static void BindConfig()
        {
            CfgReload = ConfigMigration.Bind(
                Plugin.SecWeapon, "Reload Look", 0.50f,
                "On a reload the camera turns to the mag well (ejection port if the gun has no detachable mag); also when loading a magazine with Load Ammo Anim (0 = off, 1 = centred).",
                new AcceptableValueRange<float>(0f, 1f), 74, null, null);
            CfgChamber = ConfigMigration.Bind(
                Plugin.SecWeapon, "Chamber Check Look", 0.50f,
                "On a chamber check the camera turns to the ejection port, or the weapon centre without one (0 = off, 1 = centred).",
                new AcceptableValueRange<float>(0f, 1f), 74, null, null);
            CfgUnload = ConfigMigration.Bind(
                Plugin.SecWeapon, "Unload Chamber Look", 0.50f,
                "When unloading the chamber the camera turns to the ejection port, or the weapon centre without one (0 = off, 1 = centred).",
                new AcceptableValueRange<float>(0f, 1f), 74, null, null);
            CfgMalfunction = ConfigMigration.Bind(
                Plugin.SecWeapon, "Malfunction Look", 0.50f,
                "When examining or clearing a malfunction the camera turns to the ejection port, or the weapon centre without one (0 = off, 1 = centred).",
                new AcceptableValueRange<float>(0f, 1f), 74, null, null);
            CfgInspect = ConfigMigration.Bind(
                Plugin.SecWeapon, "Inspect Look", 0.50f,
                "While inspecting the camera follows the centre of the weapon (0 = off, 1 = centred).",
                new AcceptableValueRange<float>(0f, 1f), 74, null, null);
        }

        internal static void Reset()
        {
            _action = Action.None;
            _source = null;
            _target = Target.None;
            _root = null;
            _local = Vector3.zero;
            _renderers = null;
            _look = 0f;
            _k = 0f;
            _angles = Vector2.zero;
            _missLogged = 0;
            _handsType = null;
            _handsIsLoadAmmo = false;
        }

        internal static float StrengthFor(Action a)
        {
            ConfigEntry<float> e;

            switch (a)
            {
                case Action.Reload:
                case Action.AmmoLoad: e = CfgReload; break;
                case Action.ChamberCheck: e = CfgChamber; break;
                case Action.UnloadChamber: e = CfgUnload; break;
                case Action.Malfunction: e = CfgMalfunction; break;
                case Action.Inspect: e = CfgInspect; break;
                default: return 0f;
            }

            return e != null ? Mathf.Clamp01(e.Value) : 0f;
        }

        // Called every frame from Plugin.cs, right after BodyCamMagCheck.LookOffset.
        // camRot is the camera rotation before the added offsets, so the look has no feedback loop.
        internal static Vector3 Evaluate(Quaternion camRot, Vector3 camPos)
        {
            float dt = Mathf.Clamp(Time.unscaledDeltaTime, 0f, 0.1f);
            bool on = false;
            Vector3 aim = Vector3.zero;

            try
            {
                Player player = Singleton<GameWorld>.Instance?.MainPlayer;
                object source;
                Action now = CurrentAction(player, out source);

                if (now != _action || !ReferenceEquals(source, _source))
                    Resolve(now, source, player);

                float k = StrengthFor(_action);
                on = _action != Action.None && k > 0.001f && TryAim(out aim);

                if (on)
                    _k = k;   // keep the strength of the last action while fading out
            }
            catch (Exception ex)
            {
                // ref: CR-01-02 — repeated errors: at most 1 line per second, with the suppressed count.
                BodyCamLogThrottle.Error("action look", "[BodyCamera] Action look: " + ex.Message);

                _action = Action.None;
                _source = null;
                _target = Target.None;
                _root = null;
                _renderers = null;
                on = false;
            }

            _look = Mathf.MoveTowards(_look, on ? 1f : 0f, dt / (on ? LookIn : LookOut));

            if (on)
            {
                Vector3 local = Quaternion.Inverse(camRot) * (aim - camPos);

                if (local.z > 0.02f)
                {
                    float yaw = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
                    float pitch = -Mathf.Atan2(local.y, new Vector2(local.x, local.z).magnitude) * Mathf.Rad2Deg;
                    var goal = new Vector2(
                        Mathf.Clamp(pitch, -LookMaxDeg, LookMaxDeg),
                        Mathf.Clamp(yaw, -LookMaxDeg, LookMaxDeg));

                    _angles = _look <= dt / LookIn + 0.0001f
                        ? goal
                        : Vector2.Lerp(_angles, goal, 1f - Mathf.Exp(-dt / AimSmooth));
                }
            }

            if (_look <= 0f)
            {
                _angles = Vector2.zero;
                return Vector3.zero;
            }

            float w = Mathf.SmoothStep(0f, 1f, _look) * _k;
            return new Vector3(_angles.x * w, _angles.y * w, 0f);
        }

        internal static Action CurrentAction(Player player, out object source)
        {
            source = null;

            if (player == null || BodyCamMagCheck.Checking)
                return Action.None;   // the mag check has its own look (BodyCamMagCheck)

            var fc = player.HandsController as Player.FirearmController;

            if (fc != null)
            {
                // ref: Assembly-CSharp/EFT/Player.cs:12118 — FirearmController.CurrentOperation
                var op = fc.CurrentOperation;

                if (op != null)
                {
                    Action a = ActionFor(op);

                    if (a != Action.None)
                    {
                        source = op;
                        return a;
                    }
                }
            }

            // ref: CR-01-03 — with the gun in the hands (plain game) the magazine is not visible,
            // so loading ammo is not an action at all (accepted 2026-12-13: no look there).
            if (fc == null && IsLoadingMagazine(player))
            {
                source = player.HandsController;
                return Action.AmmoLoad;
            }

            return Action.None;
        }

        private static Action ActionFor(Player.FirearmController.GClass2013 op)
        {
            // ref: Player.cs:11399 — GClass2038 = UtilityOperation (4.1 label; resolve in the table, do not pin — AP-09)
            var util = op as Player.FirearmController.GClass2038;

            if (util != null)
            {
                switch (util.EutilityType_0)   // ref: Player.cs:11420
                {
                    case Player.FirearmController.GClass2038.EUtilityType.ExamineWeapon: return Action.Inspect;
                    case Player.FirearmController.GClass2038.EUtilityType.CheckChamber: return Action.ChamberCheck;
                    default: return Action.None;   // CheckMagazine is the mag check look
                }
            }

            // ref: Player.cs:3039 — GClass2015 = BaseReloadOperation (covers GClass2016 = ReloadExternalMagOperation
            //      and the client subclasses in ClientFirearmController.cs:80-137);
            //      Player.cs:6209 — GClass2039 = InsertMagOperation
            if (op is Player.FirearmController.GClass2015 || op is Player.FirearmController.GClass2039)
                return Action.Reload;

            // ref: Player.cs:7879 RechamberOperationClass; 3383 GClass2024 = DischargeOperation;
            //      3233 GClass2023 = DischargeAmmoFromCamoraOperation; 10390 GClass2054 = RollCylinderOperation
            if (op is Player.FirearmController.RechamberOperationClass ||
                op is Player.FirearmController.GClass2024 ||
                op is Player.FirearmController.GClass2023 ||
                op is Player.FirearmController.GClass2054)
                return Action.UnloadChamber;

            // ref: Player.cs:10200 FixMalfunctionOperationClass; 3555 GClass2047 = ExamineMalfunctionTypeOperation
            if (op is Player.FirearmController.FixMalfunctionOperationClass ||
                op is Player.FirearmController.GClass2047)
                return Action.Malfunction;

            return Action.None;
        }

        // Reload of internal ammo -> mag works through the profile's load process; Load Ammo Anim swaps the hands.
        // ref: PA-01-03 — reads at most one field and one cached type test per frame.
        private static bool IsLoadingMagazine(Player player)
        {
            var hands = player.HandsController;
            Type type = hands != null ? hands.GetType() : null;

            if (!ReferenceEquals(type, _handsType))
            {
                _handsType = type;
                _handsIsLoadAmmo = type != null && type.Name == "LoadAmmoBundleController";   // no assembly reference
            }

            if (_handsIsLoadAmmo)
                return true;

            // ref: Player.cs:853 Interface19_0; Player.cs:1270 — Class1204 = LoadMagazineProcess
            var inv = player.InventoryController as Player.PlayerInventoryController;
            return inv != null && inv.Interface19_0 is Player.PlayerInventoryController.Class1204;
        }

        private static void Resolve(Action action, object source, Player player)
        {
            _action = action;
            _source = source;
            _target = Target.None;
            _root = null;
            _renderers = null;

            if (action == Action.None || player == null || player.HandsController == null)
                return;

            GameObject go = player.HandsController.ControllerGameObject;   // ref: Player.cs:20006

            if (go == null)
            {
                LogMissOnce(action);
                return;
            }

            Transform root = go.transform;
            var fc = player.HandsController as Player.FirearmController;
            Weapon weapon = fc != null ? fc.Weapon : null;                  // ref: Player.cs:12092

            switch (action)
            {
                case Action.Reload:
                    // ref: CR-01-01 — only a magazine reload looks at the mag well. Loading rounds into the
                    // fitted magazine (AmmoPackReloadOperationClass, Player.cs:5686-5694) goes through the
                    // ejection port. GClass2016 = ReloadExternalMagOperation, GClass2039 = InsertMagOperation.
                    bool byMag = source is Player.FirearmController.GClass2016 ||
                                 source is Player.FirearmController.GClass2039;

                    if (byMag && weapon != null && HasDetachableMag(weapon) &&
                        SetFixed(root, BodyCamMagCheck.FindByName(root, "mod_magazine")))
                        break;

                    SetEjectionPortOrCenter(root, weapon);   // ref: PA-01-05
                    break;

                case Action.ChamberCheck:
                case Action.UnloadChamber:
                case Action.Malfunction:
                    SetEjectionPortOrCenter(root, weapon);
                    break;

                case Action.Inspect:
                    SetCenter(root);
                    break;

                case Action.AmmoLoad:
                    // Only Load Ammo Anim shows the magazine in the hands (socket "Magazine").
                    SetFollow(BodyCamMagCheck.FindByName(root, "Magazine"));
                    break;
            }

            if (_target == Target.None)
                LogMissOnce(action);
        }

        private static bool HasDetachableMag(Weapon weapon)
        {
            // ref: Assembly-CSharp/EFT.InventoryLogic/Weapon.cs:31-37, 551
            return weapon.ReloadMode == Weapon.EReloadMode.ExternalMagazine ||
                   weapon.ReloadMode == Weapon.EReloadMode.ExternalMagazineWithInternalReloadSupport;
        }

        private static void SetEjectionPortOrCenter(Transform root, Weapon weapon)
        {
            // Decision 2026-12-13: a weapon without an ejection port (revolver) looks at the weapon centre.
            if (!(weapon is RevolverItemClass))
            {
                // ref: WeaponManagerClass.cs:322 — same names and order the game uses
                Transform port = BodyCamMagCheck.FindByName(root, "shellport") ??
                                 BodyCamMagCheck.FindByName(root, "patron_in_weapon");

                if (SetFixed(root, port))
                    return;
            }

            SetCenter(root);
        }

        // ref: PA-01-01 — the point is stored in weapon space (Weapon_root, WeaponPrefab.cs:575), so an
        // animated bone (the magazine leaving with the hand) does not drag the look; the point moves
        // only with the weapon. Captured when the action starts, before the animation moves the bone.
        private static bool SetFixed(Transform root, Transform t)
        {
            if (t == null)
                return false;

            Transform anchor = BodyCamMagCheck.FindByName(root, "Weapon_root") ?? root;
            _root = anchor;
            _local = anchor.InverseTransformPoint(t.position);
            _target = Target.Fixed;
            return true;
        }

        // The magazine Load Ammo Anim holds is what the player looks at, so it is followed as it moves.
        private static bool SetFollow(Transform t)
        {
            if (t == null)
                return false;

            _root = t;
            _local = Vector3.zero;
            _target = Target.Follow;
            return true;
        }

        private static void SetCenter(Transform root)
        {
            Renderer[] all = root.GetComponentsInChildren<Renderer>(false);
            int n = 0;

            for (int i = 0; i < all.Length; i++)
                if (IsSolidPart(all[i]))
                    all[n++] = all[i];

            if (n == 0)
                return;

            Array.Resize(ref all, n);
            _renderers = all;
            _root = root;
            _target = Target.WeaponCenter;
        }

        // ref: PA-01-02 — only solid weapon parts; beams and effects are other renderer types or much larger.
        private static bool IsSolidPart(Renderer r)
        {
            return r != null && (r is MeshRenderer || r is SkinnedMeshRenderer) &&
                   r.bounds.size.magnitude < MaxPartSize;
        }

        private static bool TryAim(out Vector3 aim)
        {
            aim = Vector3.zero;

            if (_root == null)   // Unity null check also catches a destroyed weapon model
                return false;

            if (_target == Target.Fixed)
            {
                aim = _root.TransformPoint(_local);
                return true;
            }

            if (_target == Target.Follow)
            {
                aim = _root.position;
                return true;
            }

            if (_target == Target.WeaponCenter && _renderers != null)
            {
                bool any = false;
                Bounds b = default(Bounds);

                for (int i = 0; i < _renderers.Length; i++)
                {
                    Renderer r = _renderers[i];

                    if (r == null || !r.enabled)
                        continue;

                    if (!any)
                    {
                        b = r.bounds;
                        any = true;
                    }
                    else
                    {
                        b.Encapsulate(r.bounds);
                    }
                }

                aim = b.center;
                return any;
            }

            return false;
        }

        private static void LogMissOnce(Action action)
        {
            int bit = 1 << (int)action;

            if ((_missLogged & bit) != 0)
                return;

            _missLogged |= bit;

            if (Plugin.DebugLogging != null && Plugin.DebugLogging.Value)
                Plugin.Log.LogInfo("[BodyCamera] Action look: no point found for " + action +
                                   "; the camera keeps only the handling motion.");
        }
    }
}
