using UnityEngine;

namespace CouchDuck.Game.Rig
{
    /// <summary>Works out where the tracking space must sit so the player's head lands on the couch.</summary>
    public static class SeatAlignment
    {
        /// <param name="head">Head pose inside the tracking space.</param>
        /// <param name="seat">Wanted head pose in the world. Only its position and heading are used.</param>
        /// <returns>World pose for the tracking space. Never tilted, so the horizon stays level.</returns>
        public static Pose TrackingSpaceFor(Pose head, Pose seat)
        {
            var turn = Quaternion.Inverse(Heading(head.rotation)) * Heading(seat.rotation);
            return new Pose(seat.position - turn * head.position, turn);
        }

        static Quaternion Heading(Quaternion rotation)
        {
            var forward = Vector3.ProjectOnPlane(rotation * Vector3.forward, Vector3.up);
            // Looking almost straight up or down: the top of the head shows the heading instead.
            if (forward.sqrMagnitude < 0.01f)
            {
                var lookingDown = (rotation * Vector3.forward).y < 0f;
                forward = Vector3.ProjectOnPlane(rotation * (lookingDown ? Vector3.up : Vector3.down), Vector3.up);
            }
            return Quaternion.LookRotation(forward, Vector3.up);
        }
    }
}
