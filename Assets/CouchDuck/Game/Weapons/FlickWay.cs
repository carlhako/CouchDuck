using System.Collections.Generic;
using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>Tells a reload with a hard flick down from one with a hard flick up. Every reload has both, so the faster one counts.</summary>
    public sealed class FlickWay
    {
        // Long enough for the whole gesture. What the gun did before that has nothing to do with it.
        const float MemorySeconds = 0.6f;
        // Speeds are measured over at least this long, or one shaky picture would decide.
        const float MeasureSeconds = 0.04f;

        readonly List<(float time, float pitch)> past = new List<(float, float)>();
        float now;

        public void Reset() => past.Clear();

        /// <param name="pitch">Barrel angle above the horizon, in degrees.</param>
        public void Step(float pitch, float seconds)
        {
            now += seconds;
            past.Add((now, pitch));
            past.RemoveAll(moment => now - moment.time > MemorySeconds);
        }

        /// <summary>The gun went down at least as fast as it came up.</summary>
        public bool IsDown()
        {
            float down = 0f, up = 0f;
            var from = 0;
            for (var to = 1; to < past.Count; to++)
            {
                // The shortest stretch up to here that is long enough.
                while (from + 1 < to && past[to].time - past[from + 1].time >= MeasureSeconds) from++;
                var seconds = past[to].time - past[from].time;
                if (seconds < MeasureSeconds) continue;
                var speed = (past[to].pitch - past[from].pitch) / seconds;
                up = Mathf.Max(up, speed);
                down = Mathf.Max(down, -speed);
            }

            return down >= up;
        }
    }
}
