using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>One turn around the trigger finger: starts as fast as the flick that caused it and settles gently in the hand.</summary>
    public static class SpinMotion
    {
        public const float Seconds = 0.4f;

        /// <summary>Degrees turned so far, up to a full turn.</summary>
        /// <param name="forward">Barrel down and away from the player, below 0. Otherwise up and over towards them, above 0.</param>
        public static float Degrees(float secondsSinceReload, bool forward)
        {
            var left = 1f - Mathf.Clamp01(secondsSinceReload / Seconds);
            return (forward ? -360f : 360f) * (1f - left * left);
        }

        /// <summary>Where something ends up when it is turned that far around the finger. Above 0 lifts the barrel.</summary>
        public static Pose Around(Vector3 finger, Pose rest, float degrees)
        {
            var turn = Quaternion.Euler(-degrees, 0f, 0f);
            return new Pose(finger + turn * (rest.position - finger), turn * rest.rotation);
        }
    }
}
