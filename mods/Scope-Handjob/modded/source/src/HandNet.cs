using UnityEngine;

namespace ScopeHandjob
{
    /// <summary>What another player's PC needs to draw this hand this frame; the rest comes from the same poses in the DLL
    /// (backlog 002).</summary>
    internal struct HandVisual
    {
        internal float Weight; // 0 = on the grip, 1 = on the part
        internal float Turn;   // TurnNow: knob / lever / button twist in degrees, button press in metres, magnifier 0..1
        internal float Lift;   // knob only: 0..1, hand lifted off the knob to grip again
    }

    /// <summary>Network side, without any Fika type: FikaHands fills HandNet.Sink when Fika is installed; otherwise every
    /// call below is a no-op.</summary>
    internal interface IHandSink
    {
        void Start(ushort move, string sightItemId, string targetKey, bool viaRing, float letGoSeconds);
        void Pose(ushort move, in HandVisual v);
        void Shake(ushort move, byte moment, float strength);
        void End(ushort move);
    }

    internal static class HandNet
    {
        internal static IHandSink Sink; // null = solo / no Fika
        internal const float SendInterval = 0.05f; // at most 20 pose packets a second (Climbable Ladders: 0.05 s)
        internal const float WeightStep = 0.01f, TurnStep = 0.25f, LiftStep = 0.01f;
    }

    internal static partial class HandDriver
    {
        private static ushort netMove;        // id of the move sent now; 0 = none sent
        private static ushort netNextMove = 1;
        private static float netLastSend, netStartTime;
        private static int netPoses;          // pose packets sent this move (log at the end: packets per second)
        private static HandVisual netLast;

        /// <summary>After Begin succeeded for my player. viaRing: found by the zoom ring (mouse wheel) path, not the mode key's
        /// (the other PC looks the part up the same way; a quick twist by the mode key is a ring found by the mode path).</summary>
        private static void NetStart(string sightItemId, bool viaRing)
        {
            if (HandNet.Sink == null || target == null || string.IsNullOrEmpty(sightItemId)) return;
            if (netMove != 0) NetEnd(); // a move that never stopped (should not happen): close it first
            netMove = netNextMove++;
            if (netNextMove == 0) netNextMove = 1;
            netLast = default;
            netLastSend = -1f;
            netStartTime = Time.time;
            netPoses = 0;
            // The longest the hand may stay still on the part with nothing sent: the other PC waits this long + 2 s.
            float letGo = Mathf.Max(Settings.HoldSeconds, Mathf.Max(ShortStockLetGo, ZoomKeyLetGo));
            HandNet.Sink.Start(netMove, sightItemId, target.Key, viaRing, letGo);
        }

        /// <summary>End of Step: only when something moved enough, at most every SendInterval.</summary>
        private static void NetPose(HandVisual v)
        {
            if (HandNet.Sink == null || netMove == 0) return;
            bool moved = Mathf.Abs(v.Weight - netLast.Weight) > HandNet.WeightStep
                         || Mathf.Abs(v.Turn - netLast.Turn) > HandNet.TurnStep
                         || Mathf.Abs(v.Lift - netLast.Lift) > HandNet.LiftStep
                         || (v.Weight >= 1f && netLast.Weight < 1f); // arrived: send the exact end value
            if (!moved || Time.time - netLastSend < HandNet.SendInterval) return;
            netLast = v;
            netLastSend = Time.time;
            netPoses++;
            HandNet.Sink.Pose(netMove, v);
        }

        private static void NetShake(int moment, float strength)
        {
            if (HandNet.Sink == null || netMove == 0) return;
            HandNet.Sink.Shake(netMove, (byte)moment, strength);
        }

        /// <summary>From Stop(): the move is over (or was dropped).</summary>
        private static void NetEnd()
        {
            if (HandNet.Sink == null || netMove == 0) return;
            HandNet.Sink.End(netMove);
            float seconds = Time.time - netStartTime;
            Log($"net: move {netMove} sent {netPoses} pose packets in {seconds:0.0} s ({(seconds > 0.01f ? netPoses / seconds : 0f):0.#}/s)");
            netMove = 0;
        }
    }
}
