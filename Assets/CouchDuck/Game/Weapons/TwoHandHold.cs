using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>Works out how a gun lies in two hands: the grip stays in one, the front of the gun follows the other.</summary>
    public static class TwoHandHold
    {
        // With the hands almost on top of each other the direction between them means nothing.
        const float ClosestHands = 0.08f;

        /// <param name="grip">The hand on the grip. Its twist rolls the gun.</param>
        /// <param name="support">Where the other hand is.</param>
        /// <param name="foregrip">Where on the gun the other hand holds, seen from the grip.</param>
        /// <returns>World rotation of the gun.</returns>
        public static Quaternion Rotation(Pose grip, Vector3 support, Vector3 foregrip)
        {
            var between = support - grip.position;
            if (between.magnitude < ClosestHands) return grip.rotation;
            // The smallest turn that does it, so the gun never flips or rolls by itself.
            return Quaternion.FromToRotation(grip.rotation * foregrip, between) * grip.rotation;
        }
    }
}
