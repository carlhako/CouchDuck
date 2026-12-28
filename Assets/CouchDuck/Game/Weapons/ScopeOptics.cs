using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>The maths of looking through a scope.</summary>
    public static class ScopeOptics
    {
        // Closer than this your nose is in the way, and the picture would only get wider.
        const float ClosestEye = 0.05f;
        // Seen more from the side than this it is just dark glass.
        const float WidestAngle = 40f;

        /// <summary>
        /// How wide the scope camera has to look, in degrees, so that things look exactly zoom times bigger.
        /// Like a real one, you see more of the sky with your eye close to the glass.
        /// </summary>
        public static float FieldOfView(float glassRadius, float eyeDistance, float zoom) =>
            2f * Mathf.Rad2Deg * Mathf.Atan(glassRadius / Mathf.Max(ClosestEye, eyeDistance) / zoom);

        /// <summary>Someone has an eye behind the glass and looks along the barrel.</summary>
        /// <param name="glass">Where the glass is, turned like the barrel.</param>
        /// <param name="reach">The farthest the eye may be from it.</param>
        public static bool InUse(Pose glass, Vector3 eye, float reach)
        {
            var sight = glass.position - eye;
            return sight.magnitude < reach && Vector3.Angle(sight, glass.forward) < WidestAngle;
        }
    }
}