using EFT;
using RootMotion.FinalIK;
using UnityEngine;

namespace ScopeHandjob
{
    /// <summary>
    /// 1.3.0 (2026-11-28, after a player's feedback that the regrips while scrolling were too slow).
    ///
    /// Hardcore Mode off (default): the first scroll puts the hand on the zoom ring and it keeps holding it (aiming or
    /// not). While it holds, the ring's whole range (MinFov..MaxFov) is one wrist turn (the pose's twist lower .. upper
    /// limit), like the zoom key's quick twist, so the mouse wheel never needs a regrip. The ring itself turns as usual
    /// (its pose's Ring Turn Scale): the fingers slide on it a little, as in the quick twist. The zoom key: one quick twist.
    /// Hardcore Mode on: the ring turns as far as the real one, the hand regrips at the end of its wrist turn (with the
    /// Smarter Regrip below), the zoom key turns stroke by stroke.
    ///
    /// The hand lets go of a zoom ring (both modes): after Let Go After No Zoom seconds without zoom; a zoom-key twist
    /// alone and Short Stock right away; when you stop aiming (if it aimed meanwhile); when you fire; on a double tap of
    /// the Release Hand From Ring Key; when someone waits for the hand; when the game needs it.
    ///
    /// Smarter Regrip (Hardcore Mode, mouse wheel): regrip during a pause when the wrist is near its end, a faster regrip
    /// while scrolls wait, and no more than one stroke of scrolling kept during a regrip.
    /// </summary>
    internal static partial class HandDriver
    {
        private const float ZoomKeyLetGo = 0.15f;    // a zoom-key twist alone: back right after it
        private const float ShortStockLetGo = 0.3f;  // Short Stock: the gun is lowered for the change, back soon
        private const float DoubleTapWindow = 0.3f;

        private static bool mwok;             // the hand holds the ring with the whole range in one wrist turn
        private static bool gripRelease;      // the release key asked to let go (done in Step, while on the ring)
        private static bool gripAimed;        // aimed at some point while on the ring (lets go when that ends)
        private static bool scrolledThisMove; // the mouse wheel was used in this move (else a zoom-key twist alone)
        private static bool firingLogged;
        private static bool wroteTarget;      // our target has been put in LeftHandInteractionTarget this move
        private static float mwokSavedTotal;  // knobTotal before holding (put back when it ends)
        private static float lastZoomInput;   // last scroll / zoom key / knob movement
        private static bool turnedThisGrip;   // Smarter Regrip: the knob turned since the hand last gripped
        private static float lastKnobTurn;
        private static float lastTap = -10f;

        private static bool EditingNow => false;
        private static bool TuningHold => false;

        // ---------------------------------------------------------------- the release key (Plugin.Update)

        internal static void TickReleaseKey()
        {
            KeyCode key = Settings.ReleaseKey.Value;
            if (key == KeyCode.None || !Settings.Active || !Input.GetKeyDown(key)) return;
            float now = Time.unscaledTime;
            if (now - lastTap > DoubleTapWindow)
            {
                lastTap = now;
                return;
            }
            lastTap = -10f;
            if (EditingNow) return;
            if (phase == Phase.Hold && target != null && target.Kind == PartKind.Knob)
            {
                gripRelease = true; // Step lets go
                return;
            }
            Log("release key: the hand is not on a zoom ring, nothing to do");
        }

        // ---------------------------------------------------------------- holding the ring (Hardcore Mode off)

        /// <summary>Hand twist for knob position t (0..1) while holding: the whole range in one wrist turn.</summary>
        private static float GripTwist(float t) => (knobTotal > 0f ? plan.TwistMin : plan.TwistMax) + t * knobTotal;

        /// <summary>Start holding the ring (the hand reaching, on it, or on its way home). False: not possible now.</summary>
        private static bool EnterGrip()
        {
            if (mwok) return true;
            if (Settings.Hardcore || EditingNow || !strokes || target == null || target.Kind != PartKind.Knob || target.Zoom == null || plan == null) return false;
            if (regrip || fastTwist || fastPending || sweeping) return false;
            if (phase != Phase.Reach && phase != Phase.Hold && phase != Phase.Return) return false;
            float range = plan.TwistMax - plan.TwistMin;
            if (range < 5f || Mathf.Abs(knobTotal) < 1f) return false;

            ScopeZoomHandler z = target.Zoom;
            mwok = true;
            gripRelease = false;
            mwokSavedTotal = knobTotal;
            knobTotal = Mathf.Sign(knobTotal) * range;
            lastZoomInput = Time.time;
            float t = KnobT(z, ZoomFov(z));
            float want = GripTwist(t);
            switch (phase)
            {
                case Phase.Reach when weight < 0.01f:
                    knobTwist = want; // a new move: arrive straight there
                    break;
                case Phase.Hold:
                    if (Mathf.Abs(knobTwist - want) < 0.5f) NewStroke(z);
                    else StartRegrip(want, false);
                    break;
                case Phase.Return:
                    phase = Phase.Reach; // back onto the ring from where the hand is (Arrive puts the wrist right)
                    knobGrabbed = false;
                    break;
            }
            Log($"holding the zoom ring: whole range in one wrist turn {plan.TwistMin:0}..{plan.TwistMax:0} deg, hand at {want:0}");
            return true;
        }

        /// <summary>FilterZoom: a scroll for the knob the hand is on / going to (also the one that started the move).</summary>
        private static void OnScrollDuringMove(ScopeZoomHandler handler)
        {
            if (zoomHandler != handler) return;
            scrolledThisMove = true;
            lastZoomInput = Time.time;
            if (!mwok && !Settings.Hardcore) EnterGrip();
        }

        /// <summary>Arrive on a knob with strokes, after NewStroke: the timer starts; holding puts the wrist right.</summary>
        private static void AfterKnobArrive()
        {
            turnedThisGrip = false;
            lastZoomInput = Time.time;
            if (!mwok || target?.Zoom == null) return;
            if (fastPending)
            {
                fastFrom = knobTwist; // the zoom key's twist starts from where the hand is
                return;
            }
            float want = GripTwist(KnobT(target.Zoom, ZoomFov(target.Zoom)));
            if (Mathf.Abs(knobTwist - want) > 0.5f) StartRegrip(want, false);
        }

        /// <summary>Zoom key on the knob: counts as zoom input; holding, the twist starts from where the hand is.</summary>
        private static void GripModeKey(ref float start)
        {
            lastZoomInput = Time.time;
            if (!mwok) return;
            start = knobTwist;
            fastFrom = knobTwist;
        }

        /// <summary>How long without zoom before the hand lets go of the ring now.</summary>
        private static float LetGoAfter()
        {
            if (StanceSupport.Lowered) return ShortStockLetGo;
            if (!scrolledThisMove && !mwok) return ZoomKeyLetGo;
            return Settings.HoldSeconds;
        }

        /// <summary>Step, Hold phase on a zoom ring: true = this decides (it may have just let go: phase Return).</summary>
        private static bool KnobHold()
        {
            if (EditingNow || TuningHold || target == null || target.Kind != PartKind.Knob) return false;
            ScopeZoomHandler z = target.Zoom;
            float now = Time.time;
            bool turning = regrip || fastTwist || fastPending || sweeping;
            if (turning || (z != null && Mathf.Abs(ZoomFov(z) - ZoomTarget(z)) > 1e-3f)) lastZoomInput = now; // still turning
            bool aiming = controller != null && controller.IsAiming;
            if (aiming) gripAimed = true;
            string why = null;
            if (gripRelease) why = "release key";
            else if (turning) { }
            else if (!releaseZoom && !NobodyBehind()) why = "someone waits for the hand";
            else if (gripAimed && !aiming) why = "not aiming any more";
            else if (now - lastZoomInput > LetGoAfter()) why = $"no zoom for {LetGoAfter():0.##} s";
            if (why == null)
            {
                holdTimer = 0f;
                return true;
            }
            LetGo(why);
            return true;
        }

        private static void LetGo(string why)
        {
            Log($"letting go of the zoom ring: {why}");
            if (mwok) knobTotal = mwokSavedTotal;
            mwok = gripRelease = false;
            ScopeZoomHandler z = target?.Zoom;
            if (z != null)
            {
                if (fastTwist) SetKnob(z, ZoomFov(z)); // a twist cut short stops where the knob is
                frozenFov = ZoomFov(z);
            }
            if (fastPending) pendingStates = null; // its twist never started: that press is dropped
            fastTwist = fastPending = regrip = fastAfterRegrip = sweeping = false;
            lift = 0f;
            phase = Phase.Return;
        }

        /// <summary>ShouldStop: firing while the hand is on (or going to) a zoom ring sends it back to the handguard.</summary>
        private static bool FiringOnRing()
        {
            if (target == null || target.Kind != PartKind.Knob || controller == null || !controller.IsTriggerPressed) return false;
            if (!firingLogged && phase != Phase.Return) Log("firing: the hand goes back to the handguard");
            firingLogged = true;
            return true;
        }

        // ---------------------------------------------------------------- the game's left-hand actions wait (0.9.46 / 0.9.47)

        // User 2026-11-28 (after 0.9.43 - 0.9.45 tried to hand the hand to the game's animation mid-way: a door still had no
        // push and the hand went back onto the scope; the magazine flew to a hand waiting in the air): a reload, magazine
        // check or chamber check (input commands), a door (StartInteraction), a switch or other world object
        // (ExecuteInteraction) or loot (Interact) asked for while the hand is out WAITS. The hand lets go at once (the Let Go
        // After No Zoom time left does not count), goes back to the handguard at the normal Return Time, then the request is
        // given to the game again, as if made just then. 0.9.46 only caught the input commands: doors never pass there (the
        // interaction menu calls Player.StartInteraction / ExecuteInteraction), so the hand kept holding the ring for 3 s.
        // Hold-to-interact keys (Begin / EndInteracting) are not held any more: holding them would replay a press and its
        // release one frame apart.
        private static readonly EFT.InputSystem.ECommand[] WaitingKinds =
        {
            EFT.InputSystem.ECommand.ReloadWeapon, EFT.InputSystem.ECommand.QuickReloadWeapon,
            EFT.InputSystem.ECommand.CheckAmmo, EFT.InputSystem.ECommand.CheckChamber,
        };

        private const float HeldWaitMax = 3f;
        private const int HeldMax = 6;

        private sealed class HeldRequest
        {
            internal string What;
            internal System.Action Replay;
        }

        private static readonly System.Collections.Generic.List<HeldRequest> held = new System.Collections.Generic.List<HeldRequest>();
        private static float heldSince;
        private static bool replayingHeld;

        /// <summary>Game requests are waiting for the hand to be back: nothing else may take the hand first.</summary>
        internal static bool CommandsWaiting => held.Count > 0;

        /// <summary>The hand is out on our own player (left hand): a game request now has to wait for it.</summary>
        private static bool MustWait(Player p) =>
            !replayingHeld && Settings.Active && phase != Phase.Idle && player != null && p == player && side == HandSide.Left;

        private static bool Hold(string what, System.Action replay)
        {
            if (held.Count >= HeldMax) return false;
            if (held.Count == 0)
            {
                heldSince = Time.time;
                SendHandHome($"{what} waits for the hand");
            }
            held.Add(new HeldRequest { What = what, Replay = replay });
            return true;
        }

        /// <summary>GamePlayerOwner.TranslateCommand prefix: false = held until the hand is back on the handguard.</summary>
        internal static bool HoldGameCommand(GamePlayerOwner owner, EFT.InputSystem.ECommand command)
        {
            if (owner == null || System.Array.IndexOf(WaitingKinds, command) < 0 || !MustWait(owner.Player)) return true;
            return !Hold(command.ToString(), () => owner.TranslateCommand(command));
        }

        /// <summary>Player.StartInteraction / ExecuteInteraction / Interact prefix (and their overrides): false = held.</summary>
        internal static bool HoldInteraction(Player p, System.Reflection.MethodBase method, object[] args)
        {
            if (method == null || args == null || !MustWait(p)) return true;
            if (method.Name == "vmethod_1") // SPT 4.0 name of Player.ExecuteInteraction // ref: CR-01-01
            {
                // The second stage of a door the game already started: never in the way.
                EPlayerState state = p.CurrentStateName;
                if (state == EPlayerState.DoorInteraction || state == EPlayerState.BreachDoor || state == EPlayerState.DoorInteractionZombieState) return true;
            }
            object[] copy = (object[])args.Clone();
            // SPT 4.0 obfuscated names → the 4.1 names, only for the log text // ref: CR-01-04
            string name = method.Name == "vmethod_0" ? "StartInteraction" : method.Name == "vmethod_1" ? "ExecuteInteraction" : method.Name;
            string what = name + (copy.Length > 0 && copy[0] != null ? " (" + copy[0].GetType().Name + ")" : "");
            return !Hold(what, () => method.Invoke(p, copy));
        }

        /// <summary>The hand goes back to the handguard at the normal Return Time; whatever it was doing is dropped.</summary>
        private static void SendHandHome(string why)
        {
            Log($"{why}: hand going back to the handguard first");
            if (phase == Phase.Return) return;
            EndSwing();
            if (strokes)
            {
                if (fastTwist && target?.Zoom != null) SetKnob(target.Zoom, ZoomFov(target.Zoom)); // stops where the knob is
                fastTwist = fastPending = regrip = fastAfterRegrip = sweeping = false;
                lift = 0f;
                if (target?.Zoom != null) frozenFov = ZoomFov(target.Zoom);
            }
            pendingStates = null;
            pendingZoom = 0f;
            ClearQueuedPresses();
            GripInterrupted();
            LetGoOfKnob();
            phase = Phase.Return;
        }

        /// <summary>Plugin.Update (before the hand queue): the hand is back, give the held requests to the game, one per frame.</summary>
        internal static void TickHeldCommands()
        {
            if (held.Count == 0) return;
            if (player == null || Time.time - heldSince > HeldWaitMax)
            {
                Log($"{held.Count} held game request(s) dropped (the hand did not come back in {HeldWaitMax:0} s)");
                held.Clear();
                return;
            }
            if (phase != Phase.Idle) return;
            HeldRequest next = held[0];
            held.RemoveAt(0);
            Log($"hand back on the handguard: {next.What} goes to the game now (waited {Time.time - heldSince:0.00} s)");
            replayingHeld = true;
            try
            {
                next.Replay();
            }
            catch (System.Exception error)
            {
                Log($"{next.What} could not be given to the game: {(error.InnerException ?? error).Message}");
            }
            finally
            {
                replayingHeld = false;
            }
        }
        /// <summary>ShouldStop sent the hand home (reload, door, firing...): holding ends.</summary>
        private static void GripInterrupted()
        {
            if (mwok) knobTotal = mwokSavedTotal;
            mwok = gripRelease = false;
        }

        private static void ResetGrip()
        {
            mwok = gripRelease = gripAimed = scrolledThisMove = firingLogged = false;
            wroteTarget = false;
            turnedThisGrip = false;
            lastZoomInput = Time.time;
        }

        // ---------------------------------------------------------------- Smarter Regrip (Hardcore Mode, mouse wheel)

        // Mouse-wheel regrips only: not the zoom key's turn in strokes (sweeping / fastAfterRegrip), whose regrips must leave
        // the game's zoom target at the far end (0.9.41: the cap pulled it back to one stroke, so after the last stroke the
        // knob wanted to turn back, the hand regripped and never went home).
        private static bool Smarter => Settings.Hardcore && !mwok && !sweeping && !fastAfterRegrip && !fastTwist && !fastPending;

        /// <summary>Regrip speed-up while scrolls wait for the hand.</summary>
        private static float RegripBoost(ScopeZoomHandler z) => Smarter && Mathf.Abs(ZoomTarget(z) - frozenFov) > 1e-3f ? 1.6f : 1f;

        /// <summary>During a regrip: the zoom target may run at most one stroke (a whole wrist turn) past the waiting knob.</summary>
        private static void CapScrollDuringRegrip(ScopeZoomHandler z)
        {
            if (!Smarter || Mathf.Abs(knobTotal) < 1f) return;
            float span = Mathf.Abs(z.Single_1 - z.Single_0);
            float stroke = (plan.TwistMax - plan.TwistMin) / Mathf.Abs(knobTotal) * span;
            float lo = Mathf.Max(Mathf.Min(z.Single_0, z.Single_1), frozenFov - stroke);
            float hi = Mathf.Min(Mathf.Max(z.Single_0, z.Single_1), frozenFov + stroke);
            float target = ZoomTarget(z), input = ZoomInputAt(z);
            float capped = Mathf.Clamp(target, lo, hi);
            if (Mathf.Abs(capped - target) > 1e-5f) ZoomTarget(z) = capped;
            float cappedInput = Mathf.Clamp(input, lo, hi);
            if (Mathf.Abs(cappedInput - input) > 1e-5f) ZoomInputAt(z) = cappedInput;
        }

        /// <summary>
        /// Hold, following the knob: a short pause with the wrist near the end of its turn, and the knob can still go further
        /// that way: grip again at the middle of the wrist's range now, so the next scroll does not have to wait.
        /// </summary>
        private static void PreRegrip(ScopeZoomHandler z)
        {
            if (!Smarter || regrip || fastTwist || fastPending || EditingNow) return;
            float fov = ZoomFov(z);
            if (Mathf.Abs(fov - ZoomTarget(z)) > 1e-3f)
            {
                lastKnobTurn = Time.time;
                turnedThisGrip = true;
                return;
            }
            if (!turnedThisGrip || Time.time - lastKnobTurn < 0.15f) return;
            float range = plan.TwistMax - plan.TwistMin;
            if (range < 5f) return;
            float t = KnobT(z, fov);
            float margin = Mathf.Max(5f, range * 0.2f);
            bool nearMax = knobTwist >= plan.TwistMax - margin, nearMin = knobTwist <= plan.TwistMin + margin;
            // The hand's twist grows with t when knobTotal > 0.
            bool moreUp = knobTotal > 0f ? t < 0.999f : t > 0.001f;
            bool moreDown = knobTotal > 0f ? t > 0.001f : t < 0.999f;
            if (!(nearMax && moreUp) && !(nearMin && moreDown)) return;
            float middle = (plan.TwistMin + plan.TwistMax) * 0.5f;
            if (Mathf.Abs(knobTwist - middle) < 1f) return;
            Log($"smarter regrip: a pause with the wrist near its end ({knobTwist:0} deg), gripping again at the middle ({middle:0} deg)");
            turnedThisGrip = false;
            StartRegrip(middle, false);
        }
    }
}
