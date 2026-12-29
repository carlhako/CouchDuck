using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>One turn around the trigger finger: starts as fast as the flick that caused it and settles gently in the hand.</summary>
    public static class SpinMotion
    {
        public const float Seconds = 0.4f;

        /// <summary>Degrees turned so far, barrel up and over towards the player. From 0 to 360.</summary>
        public static float Degrees(float secondsSinceReload)
        {
            var left = 1f - Mathf.Clamp01(secondsSinceReload / Seconds);
            return 360f * (1f - left * left);
        }

        /// <summary>Where something ends up when it is turned that far around the finger.</summary>
        public static Pose Around(Vector3 finger, Pose rest, float degrees)
        {
            var turn = Quaternion.Euler(-degrees, 0f, 0f);
            return new Pose(finger + turn * (rest.position - finger), turn * rest.rotation);
        }
    }
}
