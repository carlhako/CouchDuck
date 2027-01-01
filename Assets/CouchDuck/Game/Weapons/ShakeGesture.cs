using CouchDuck.Core.Content;
using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>Spots a gun being shaken: back and forth a few times, in any direction, without a long pause.</summary>
    public sealed class ShakeGesture
    {
        // This much against the way it went before is another stroke. 0 would be straight to the side.
        const float Against = -0.3f;

        readonly ControlsDef controls;
        Vector3? last;
        Vector3 way;
        int strokes;
        float sinceStroke;

        public ShakeGesture(ControlsDef controls) => this.controls = controls;

        /// <summary>How much of the shaking is done, from 0 to 1.</summary>
        public float Done => (float)strokes / controls.shakeStrokes;
        /// <summary>The last step began another stroke.</summary>
        public bool Stroked { get; private set; }

        /// <summary>Forgets what was shaken so far.</summary>
        public void Reset()
        {
            last = null;
            strokes = 0;
            Stroked = false;
        }

        /// <param name="tip">The end of the barrel, in the world.</param>
        /// <returns>True once, when it was enough.</returns>
        public bool Step(Vector3 tip, float seconds)
        {
            Stroked = false;
            var speed = last.HasValue && seconds > 0f ? (tip - last.Value) / seconds : Vector3.zero;
            last = tip;
            sinceStroke += seconds;
            if (sinceStroke > controls.shakePauseSeconds) strokes = 0;
            if (speed.magnitude < controls.shakeSpeed) return false;
            if (strokes > 0 && Vector3.Dot(speed.normalized, way) > Against)
            {
                // Still the same stroke. It may bend a little.
                way = speed.normalized;
                return false;
            }

            way = speed.normalized;
            sinceStroke = 0f;
            strokes++;
            Stroked = true;
            if (strokes < controls.shakeStrokes) return false;
            Reset();
            return true;
        }
    }
}
