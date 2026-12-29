using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>How big the fire at the barrel is after a shot: all there at once, then it shrinks back into the barrel.</summary>
    public static class FlashMotion
    {
        const float LongestSeconds = 0.06f;

        /// <summary>How long it takes. At least half of the time between two shots stays dark, so you can still see what you shoot at.</summary>
        public static float Seconds(float shotsPerSecond) => Mathf.Min(LongestSeconds, 0.5f / shotsPerSecond);

        /// <summary>Its width and its length, from 0 to 1. The length goes first.</summary>
        public static (float wide, float far) Size(float secondsSinceShot, float shotsPerSecond)
        {
            var done = Mathf.Clamp01(secondsSinceShot / Seconds(shotsPerSecond));
            return (1f - done * done * done, 1f - done * done);
        }
    }
}
