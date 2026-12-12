using System;
using System.Collections.Generic;
using UnityEngine;

namespace BodyCamera
{
    // ref: AUD-01-10, AUD-01-23 — rate-limited error log for per-frame catches,
    // and a once-per-reason line (behind Debug Logging) for catches that used to be empty.
    internal static class BodyCamLogThrottle
    {
        private const float Interval = 1f; // functional spec: at most 1 line per second per key

        private static readonly Dictionary<string, float> Next = new Dictionary<string, float>();
        private static readonly Dictionary<string, int> Skipped = new Dictionary<string, int>();
        private static readonly HashSet<string> Once = new HashSet<string>();

        internal static void Error(string key, string message)
        {
            float now = Time.unscaledTime;

            if (Next.TryGetValue(key, out float t) && now < t)
            {
                Skipped.TryGetValue(key, out int n);
                Skipped[key] = n + 1;
                return;
            }

            Next[key] = now + Interval;

            if (Skipped.TryGetValue(key, out int skipped) && skipped > 0)
            {
                Skipped[key] = 0;
                message += " (" + skipped + " similar errors suppressed in the last second)";
            }

            Plugin.Log.LogError(message);
        }

        internal static void DebugOnce(string key, Exception ex)
        {
            if (Plugin.DebugLogging == null || !Plugin.DebugLogging.Value || !Once.Add(key))
                return;

            Plugin.Log.LogWarning(
                "[BodyCamera] " + key + ": " + (ex != null ? ex.GetType().Name + ": " + ex.Message : "unknown error"));
        }
    }
}
