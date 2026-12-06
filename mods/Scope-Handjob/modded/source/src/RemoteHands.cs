using System.Collections.Generic;
using Comfort.Common;
using EFT;
using RootMotion.FinalIK;
using UnityEngine;

namespace ScopeHandjob
{
    /// <summary>Another player's hand move, drawn on their body as this PC sees it (backlog 002). No Fika type here:
    /// FikaHands resolves the player and calls in. One per player, so two players can work their scopes at the same time.</summary>
    internal sealed class RemoteHand
    {
        internal Player Owner;
        internal Player.FirearmController Controller; // the hands the move started on: anything else = drop
        internal ushort Move;
        internal ScopeTarget Target;
        internal GripPlan Plan;
        internal HandRig Rig;
        internal HandVisual Now, Wanted;
        internal float WeightVelocity, TurnVelocity, LiftVelocity;
        internal float LastPacket, Patience;      // drop after Patience s without a packet (lost "end")
        internal bool Ended, Drawn;
        internal Vector3 BonePos;
        internal Quaternion BoneRot;
    }

    internal static class RemoteHands
    {
        private const float Smooth = 0.08f;          // Climbable Ladders' ObservedPlayerLadderController.SmoothTime
        private const float EndedReturn = 0.15f;     // "end" arrived before the last poses: back quickly
        private const string LadderController = "ObservedPlayerLadderController"; // Climbable Ladders owns both hands then
        private static readonly Dictionary<Player, RemoteHand> Hands = new Dictionary<Player, RemoteHand>();
        private static readonly List<Player> gone = new List<Player>();
        private static readonly List<string> goneWhy = new List<string>();
        private static GameWorld world;              // entries belong to this raid only

        internal static int Count => Hands.Count;

        internal static void Start(Player who, ushort move, string sightItemId, string key, bool viaRing, float letGoSeconds)
        {
            // The raid this entry belongs to, before the first insert (PA-01-03: Tick must not clear it the next frame).
            world = Singleton<GameWorld>.Instantiated ? Singleton<GameWorld>.Instance : null;
            Hands.TryGetValue(who, out RemoteHand old);
            if (who.GetComponent(LadderController) != null || !(who.HandsController is Player.FirearmController fc)
                || !HandDriver.PlanForRemote(who, fc, sightItemId, key, viaRing, old?.Rig, out ScopeTarget t, out GripPlan plan, out HandRig rig))
            {
                HandDriver.Log($"net: {Name(who)} move {move} on {key}: no hand here (ladder, no gun, other part or no pose)");
                Drop(who, "new move without a hand here");
                return;
            }
            if (old != null && !ReferenceEquals(old.Rig, rig)) HandDriver.ReleaseRemote(who, old); // rig rebuilt: free the old one
            // A new move picks up where the last one left the hand (no jump back to the grip first).
            var h = old != null && ReferenceEquals(old.Rig, rig) ? old : new RemoteHand();
            h.Owner = who;
            h.Controller = fc;
            h.Move = move;
            h.Target = t;
            h.Plan = plan;
            h.Rig = rig;
            h.Wanted = default;
            h.Ended = false;
            h.LastPacket = Time.time;
            h.Patience = Mathf.Max(3f, letGoSeconds + 2f);
            if (!ReferenceEquals(h, old))
            {
                h.Now = default;
                h.Drawn = false;
            }
            else h.Now.Turn = 0f; // other part / other plan: the turn starts over from the pose
            Hands[who] = h;
            HandDriver.Log($"net: {Name(who)} move {move} started on {key} ({(viaRing ? "ring" : "mode key")})");
        }

        internal static void Pose(Player who, ushort move, in HandVisual v)
        {
            if (!Hands.TryGetValue(who, out RemoteHand h) || h.Move != move || h.Ended) return; // late join / old move: ignore
            h.Wanted = v;
            h.LastPacket = Time.time;
        }

        internal static void Shake(Player who, ushort move, byte moment, float strength)
        {
            if (!Hands.TryGetValue(who, out RemoteHand h) || h.Move != move) return;
            HandDriver.Kick(who, moment, HandSide.Left, strength);
        }

        internal static void End(Player who, ushort move)
        {
            if (!Hands.TryGetValue(who, out RemoteHand h) || h.Move != move) return;
            h.Ended = true;
            h.Wanted.Weight = 0f; // back to the grip; turn and lift stay where they were, as the sender's last frames
            h.LastPacket = Time.time;
        }

        /// <summary>Plugin.Update: raid changed, player gone or dead, other hands, part gone, patience over.</summary>
        internal static void Tick()
        {
            if (Hands.Count == 0) return;
            GameWorld now = Singleton<GameWorld>.Instantiated ? Singleton<GameWorld>.Instance : null;
            if (now != world)
            {
                world = now;
                Clear();
                return;
            }
            gone.Clear();
            goneWhy.Clear();
            foreach (KeyValuePair<Player, RemoteHand> kv in Hands)
            {
                string why = Why(kv.Key, kv.Value);
                if (why == null) continue;
                gone.Add(kv.Key);
                goneWhy.Add(why);
            }
            for (int i = 0; i < gone.Count; i++) Drop(gone[i], goneWhy[i]);
        }

        private static string Why(Player p, RemoteHand h)
        {
            if (p == null || h.Owner == null) return "player gone";
            if (h.Owner.HealthController == null || !h.Owner.HealthController.IsAlive) return "player dead";
            if (!ReferenceEquals(h.Owner.HandsController, h.Controller)) return "other item in hands";
            if (h.Target == null || !h.Target.Alive || h.Plan == null || h.Plan.Anchor == null) return "scope part gone";
            if (h.Rig == null || !h.Rig.Alive) return "hand copy gone";
            if (h.Owner.GetComponent(LadderController) != null) return "on a ladder";
            if (!h.Ended && Time.time - h.LastPacket > h.Patience) return "no packet for " + h.Patience.ToString("0.0") + " s";
            return null;
        }

        /// <summary>Player.IkProcess prefix (Patches.IkProcessPrefix), for players other than mine.</summary>
        internal static void BeforeIk(Player p, float distance2Camera)
        {
            if (!Hands.TryGetValue(p, out RemoteHand h)) return;
            try
            {
                h.Now.Weight = Mathf.SmoothDamp(h.Now.Weight, h.Wanted.Weight, ref h.WeightVelocity, h.Ended ? EndedReturn : Smooth);
                h.Now.Turn = Mathf.SmoothDamp(h.Now.Turn, h.Wanted.Turn, ref h.TurnVelocity, Smooth);
                h.Now.Lift = Mathf.SmoothDamp(h.Now.Lift, h.Wanted.Lift, ref h.LiftVelocity, Smooth);
                if (h.Ended && h.Now.Weight < 0.005f)
                {
                    Drop(p, "move ended, hand back on the grip");
                    return;
                }
                HandDriver.DrawRemote(p, h, distance2Camera);
            }
            catch (System.Exception error)
            {
                Plugin.Log.LogError(Plugin.LogTag + " other player's hand failed, hand released: " + error);
                Drop(p, "error");
            }
        }

        internal static void Drop(Player p, string why)
        {
            if (p == null || !Hands.TryGetValue(p, out RemoteHand h)) return;
            Hands.Remove(p);
            HandDriver.ReleaseRemote(p, h);
            HandDriver.Log($"net: {Name(p)} move {h.Move} hand released: {why}");
        }

        private static string Name(Player p) => p != null && p.Profile != null ? p.Profile.Nickname : "?";

        private static void Clear()
        {
            foreach (RemoteHand h in Hands.Values) HandDriver.ReleaseRemote(h.Owner, h);
            Hands.Clear();
        }
    }

    internal static partial class HandDriver
    {
        /// <summary>The same target and plan the sender found, built on this PC's copy of their gun. False = no pose here,
        /// or the part found is not the one they work (other mode, other version of the mod): no hand. `reuse` = the hand
        /// copy of this player's last move, kept when it still fits.</summary>
        internal static bool PlanForRemote(Player p, Player.FirearmController fc, string sightItemId, string key, bool viaRing,
            HandRig reuse, out ScopeTarget t, out GripPlan found, out HandRig remoteRig)
        {
            t = null;
            found = null;
            remoteRig = null;
            WeaponManagerClass firearms = FirearmsOf(fc);
            if (firearms == null || WeaponRoot(fc, firearms) == null) return false;
            SightModVisualControllers vc = ScopeTargets.ForSight(firearms, sightItemId);
            if (vc == null) return false;
            ScopeZoomHandler zoom = viaRing ? ScopeTargets.ZoomOf(vc) : null;
            t = viaRing ? (zoom != null ? ScopeTargets.ForKnob(zoom, vc) : null) : ScopeTargets.ForMode(vc);
            if (t == null || !t.Alive || t.Key != key) return false;
            LimbIK[] limbs = Limbs(p);
            if (limbs == null || limbs.Length == 0 || limbs[0] == null) return false;

            remoteRig = reuse != null && reuse.Alive && reuse.Owner == p && reuse.Side == HandSide.Left ? reuse : HandRig.Build(p, HandSide.Left);
            if (remoteRig == null) return false;
            // Their view, not this PC's camera: left / right of the gun as they hold it.
            Transform view = p.CameraContainer != null ? p.CameraContainer.transform : p.gameObject.transform;
            if (remoteRig.FingersTakenByOther
                || !PoseInputs(remoteRig, limbs[0].solver, fc, t, view, HandSide.Left, out SavedPose saved, out bool closeFlip, out _, out PoseFrame frame))
            {
                if (!ReferenceEquals(remoteRig, reuse)) remoteRig.Destroy();
                remoteRig = null;
                return false;
            }
            found = PlanFrom(remoteRig, frame, saved, closeFlip);
            remoteRig.LoadFingers(found.Fingers);
            remoteRig.HoldFingers();
            return true;
        }

        /// <summary>Same drawing as Step's end, from the received numbers instead of this PC's own (HandDraw.cs).</summary>
        internal static void DrawRemote(Player p, RemoteHand h, float distance2Camera)
        {
            if (h.Plan == null || h.Plan.Anchor == null || h.Rig == null || !h.Rig.Alive) return;
            // First frame: no hand drawn yet, so "last place" is where EFT holds it now.
            if (!h.Drawn) BasePose(p, 0, distance2Camera, null, p.gameObject.transform.position, p.gameObject.transform.rotation, out h.BonePos, out h.BoneRot);
            BasePose(p, 0, distance2Camera, null, h.BonePos, h.BoneRot, out Vector3 basePos, out Quaternion baseRot);
            Transform view = p.CameraContainer != null ? p.CameraContainer.transform : p.gameObject.transform;
            TargetPoseFrom(h.Target, h.Plan, h.Now.Turn, h.Now.Lift, out Vector3 rootPos, out Quaternion rootRot, out Vector3 approach,
                out FlipMover fingerMode, out float flip);
            DrawHand(p, h.Rig, h.Plan, h.Controller, HandSide.Left, view, false, h.Now.Weight, basePos, baseRot,
                rootPos, rootRot, approach, fingerMode, flip, out h.BonePos, out h.BoneRot);
            h.Drawn = true;
            h.Rig.IkTarget.transform.SetPositionAndRotation(h.BonePos, h.BoneRot);
            LeftTarget(p) = h.Rig.IkTarget;  // ref: Assembly-CSharp/EFT/Player.cs:27039-27042 (i == 0 blend)
            ThirdIkWeight(p).Value = 1f;
        }

        internal static void ReleaseRemote(Player p, RemoteHand h)
        {
            if (p != null && h.Rig != null && h.Rig.IkTarget != null && LeftTarget(p) == h.Rig.IkTarget)
            {
                LeftTarget(p) = null;
                ThirdIkWeight(p).Value = 0f;
            }
            h.Rig?.Destroy();
            h.Rig = null;
        }
    }
}
