using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>How the top of a gun moves with a shot: slams back, stays there for a moment so you can see it, and runs forward again.</summary>
    public static class SlideMotion
    {
        // Parts of the whole movement.
        const float BackAt = 0.2f;
        const float ForwardFrom = 0.45f;
        const float LongestSeconds = 0.16f;

        /// <summary>How long it takes. A fast gun has to be closed again before its next shot.</summary>
        public static float Seconds(float shotsPerSecond) => Mathf.Min(LongestSeconds, 0.9f / shotsPerSecond);

        /// <summary>Seconds after the shot when it is all the way back. That is when the empty shell flies out.</summary>
        public static float BackAfter(float shotsPerSecond) => BackAt * Seconds(shotsPerSecond);

        /// <summary>From 0, closed, to 1, all the way back.</summary>
        /// <param name="staysOpen">The magazine is empty, so it does not come forward again.</param>
        public static float Open(float secondsSinceShot, float shotsPerSecond, bool staysOpen)
        {
            var done = secondsSinceShot / Seconds(shotsPerSecond);
            if (done < BackAt) return Mathf.Clamp01(done / BackAt);
            return staysOpen ? 1f : 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(ForwardFrom, 1f, done));
        }
    }
}
