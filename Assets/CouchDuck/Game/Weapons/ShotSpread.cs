using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>Which way each pellet of a shot flies. Spread evenly, so there is never a hole a duck fits through by bad luck.</summary>
    public static class ShotSpread
    {
        // Pellets take turns on an inner and an outer ring around the first one.
        const float InnerRing = 0.5f;

        /// <param name="pellet">Counts from 0, which always flies exactly where you aim.</param>
        /// <param name="turn">Degrees the whole pattern is turned, so no two shots look the same.</param>
        public static Vector3 Direction(Quaternion aim, int pellet, int pellets, float spreadDegrees, float turn)
        {
            if (pellet == 0) return aim * Vector3.forward;
            var around = turn + 360f * (pellet - 1) / (pellets - 1);
            var off = spreadDegrees * (pellet % 2 == 0 ? InnerRing : 1f);
            return aim * Quaternion.AngleAxis(around, Vector3.forward) * Quaternion.Euler(off, 0f, 0f) * Vector3.forward;
        }
    }
}
