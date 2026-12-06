using EFT;
using RootMotion.FinalIK;
using UnityEngine;

namespace ScopeHandjob
{
    /// <summary>
    /// The drawing of a hand move from a few numbers (weight, turn, lift), shared by this PC's own hand (HandDriver.Step) and
    /// other players' hands seen here (RemoteHands, backlog 002). Moved out of HandDriver.Step / TargetPose / Begin without
    /// changing what they draw: every input that used to be a HandDriver static is a parameter here.
    /// </summary>
    internal static partial class HandDriver
    {
        /// <summary>The planned hand-copy root pose for this turn on the part: knob twist / lever turn / button press /
        /// magnifier swing. `turn` and `lift` as TurnNow gives them.</summary>
        internal static void TargetPoseFrom(ScopeTarget t, GripPlan gp, float turn, float knobLift,
            out Vector3 pos, out Quaternion rot, out Vector3 approach, out FlipMover fingerMode, out float flip)
        {
            Transform anchor = gp.Anchor;
            pos = anchor.TransformPoint(gp.RootPos);
            rot = anchor.rotation * gp.RootRot;
            approach = anchor.TransformVector(gp.ApproachLocal);
            fingerMode = FlipMover.WholeHand;
            flip = 0f;
            Quaternion spin = Quaternion.identity;
            Vector3 centre = gp.Centre;

            switch (t.Kind)
            {
                case PartKind.Knob:
                    spin = Quaternion.AngleAxis(turn, gp.Axis);
                    if (knobLift > 0f)
                    {
                        // Letting go to grip again: lift the hand off the knob a little on the way back.
                        pos = centre + spin * (pos - centre) + (spin * approach).normalized * (LiftMetres * knobLift);
                        rot = spin * rot;
                        approach = spin * approach;
                        return;
                    }
                    break;
                case PartKind.Lever:
                    if (gp.LeverPush && gp.PushAxisLocal.sqrMagnitude > 0.5f)
                    {
                        // Push: the hand rides the lever about the lever's own pivot (Specter DR / PS-320: an upright
                        // pivot, so the lever sweeps forward / back), towards the lever's other position.
                        Vector3 pivot = gp.Anchor.TransformPoint(gp.PushPivotLocal);
                        Vector3 pushAxis = gp.Anchor.TransformDirection(gp.PushAxisLocal).normalized;
                        spin = Quaternion.AngleAxis(turn, pushAxis);
                        pos = pivot + spin * (pos - pivot);
                        rot = spin * rot;
                        approach = spin * approach;
                        return;
                    }
                    spin = Quaternion.AngleAxis(turn, gp.Axis); // twist: about the scope's line (left / right)
                    break;
                case PartKind.Button when gp.Twists:
                    {
                        // Knob twist (MARS, Tasco): like the Vudu knob, about the chosen line (Button: Twist Axis).
                        Vector3 pivot = anchor.TransformPoint(gp.TwistPivotLocal);
                        spin = Quaternion.AngleAxis(turn, anchor.TransformDirection(gp.TwistAxisLocal).normalized);
                        pos = pivot + spin * (pos - pivot);
                        rot = spin * rot;
                        approach = spin * approach;
                        return;
                    }
                case PartKind.Button:
                    {
                        Vector3 dir = gp.PressDirLocal.sqrMagnitude > 0.5f ? anchor.TransformDirection(gp.PressDirLocal).normalized : Vector3.zero;
                        pos += dir * turn;
                        return;
                    }
                case PartKind.Magnifier:
                    if (gp.Flip != null)
                    {
                        if (gp.FlipMover != FlipMover.WholeHand)
                        {
                            // Thumb / index flick: the hand stays where it was posed, only that finger moves with the part.
                            float posed = gp.CloseFlip ? 1f : 0f;
                            gp.Flip.Pose(ref pos, ref rot, posed);
                            approach = gp.Flip.Rotation(posed) * approach;
                            flip = turn - posed;
                            fingerMode = gp.FlipMover;
                            return;
                        }
                        gp.Flip.Pose(ref pos, ref rot, turn);
                        approach = gp.Flip.Rotation(turn) * approach;
                    }
                    return;
            }
            pos = centre + spin * (pos - centre);
            rot = spin * rot;
            approach = spin * approach;
        }

        /// <summary>Fingers on the part, then the IK bone pose between the grip (weight 0) and the part (weight 1), by way of
        /// the in-between point and round the gun's side.</summary>
        internal static void DrawHand(Player p, HandRig hr, GripPlan gp, Player.FirearmController fc, HandSide hs, Transform view,
            bool straightOnly, float handWeight, Vector3 basePos, Quaternion baseRot, Vector3 rootPos, Quaternion rootRot,
            Vector3 approach, FlipMover fingerMode, float flip, out Vector3 bonePos, out Quaternion boneRot)
        {
            hr.Root.SetPositionAndRotation(rootPos, rootRot); // fingers: EFT blends them in as the hand gets close
            if (fingerMode != FlipMover.WholeHand && hr.FingersFound)
            {
                hr.LoadFingers(gp.Fingers);
                if (fingerMode == FlipMover.ThumbOnly)
                {
                    // Thumb flick (a sideways thumbs-up): from the posed finger shape, the tip goes where the part carries it
                    // and the whole thumb swings at its base to get there, the shortest way, so it lifts instead of spinning.
                    Transform thumbBase = hr.Thumb.Joints[0];
                    Vector3 tip = hr.Thumb.Tip;
                    Vector3 carried = gp.Flip.Point(tip, flip);
                    Vector3 from = tip - thumbBase.position, to = carried - thumbBase.position;
                    if (from.sqrMagnitude > 1e-8f && to.sqrMagnitude > 1e-8f)
                        thumbBase.rotation = Quaternion.FromToRotation(from, to) * thumbBase.rotation;
                }
                else
                {
                    // "Come here" flick: the index tip goes where the part carries it; Base Up / Down drops twice as fast
                    // as Tip Bend, by as much as follows it most closely.
                    Vector3 tip = hr.Index.Tip;
                    hr.IndexBeckon(gp.Flip.Point(tip, flip), IndexCurlMin, IndexCurlMax);
                }
            }
            hr.IkBonePose(rootPos, rootRot, out Vector3 endPos, out Quaternion endRot);

            float e = Mathf.Clamp01(handWeight);
            Vector3 via = endPos + approach;
            bonePos = e < 0.5f
                ? RoundTheGun(p, fc, gp, hs, view, straightOnly, basePos, via, Ease(e / 0.5f)) // grip <-> in-between point
                : Vector3.Lerp(via, endPos, Ease((e - 0.5f) / 0.5f));
            boneRot = Quaternion.Slerp(baseRot, endRot, Ease(Mathf.Min(1f, e * 1.4f)));
        }

        /// <summary>
        /// Begin's pose lookup for a part (backlog 002, PA-01-04: one copy for this PC and for other players' hands): the saved
        /// pose (or its closing pose for a flip part that is open now), the lever it was made on, the finger copy synced to it
        /// and the pose frame measured on the part. False = no pose for this part (vanilla change, no hand).
        /// </summary>
        internal static bool PoseInputs(HandRig hr, IKSolverLimb solver, Player.FirearmController fc, ScopeTarget t, Transform view,
            HandSide hs, out SavedPose saved, out bool closeFlip, out Transform poseLever, out PoseFrame frame)
        {
            closeFlip = false;
            poseLever = null;
            frame = null;
            saved = PoseStore.Find(t, hs, out _);
            // A flip part that is open now (lens cover up): its closing pose, if it has one.
            if (t.Kind == PartKind.Magnifier && t.Reverse)
            {
                SavedPose closing = PoseStore.FindClose(t, hs, out _);
                if (closing != null)
                {
                    saved = closing;
                    closeFlip = true;
                }
            }
            if (saved == null) return false;

            hr.Sync(solver.bone3.transform, PoseStore.BaseFor(saved, hr));

            // Lever: the pose belongs to the lever position it was made on; from the other position the move runs backwards.
            if (t.Kind == PartKind.Lever)
            {
                poseLever = t.Part;
                if (t.Levers != null)
                    foreach (Transform l in t.Levers)
                        if (l != null && l.name == saved.Part) poseLever = l;
            }
            frame = PoseFrame.Create(t, fc, view, hs, poseLever);
            return true;
        }

        /// <summary>The grip plan from PoseInputs' results.</summary>
        internal static GripPlan PlanFrom(HandRig hr, PoseFrame frame, SavedPose saved, bool closeFlip)
        {
            GripPlan gp = PoseBuilder.Build(hr, frame, saved.Values, saved.LeverPush, saved.Face, saved.ButtonTwist, saved.Axis, saved.Follow, saved.Mover);
            gp.CloseFlip = closeFlip;
            gp.TwistBack = saved.TwistBack;
            return gp;
        }
    }
}
