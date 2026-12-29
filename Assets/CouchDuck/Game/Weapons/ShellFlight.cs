using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>How an empty shell flies: up and over, spinning, one small bounce, then it lies on its side. The ground is at height 0.</summary>
    public readonly struct ShellFlight
    {
        const float Gravity = 9.81f;
        const float BounceSpeed = 1.1f;
        const float BounceSeconds = 2f * BounceSpeed / Gravity;

        readonly Vector3 start;
        readonly Quaternion facing;
        readonly Vector3 velocity;
        readonly Vector3 spinAxis;
        readonly float spinDegrees;
        readonly float lyingHeight;

        /// <summary>Seconds until it first touches the ground.</summary>
        public float LandsAfter { get; }

        /// <param name="spin">Degrees per second around its own axes.</param>
        /// <param name="thickness">Half of it: how far its middle stays above the ground when it lies there.</param>
        public ShellFlight(Vector3 start, Quaternion facing, Vector3 velocity, Vector3 spin, float thickness)
        {
            lyingHeight = thickness;
            this.start = start;
            this.facing = facing;
            this.velocity = velocity;
            spinAxis = spin.normalized;
            spinDegrees = spin.magnitude;
            var drop = Mathf.Max(0f, start.y - lyingHeight);
            LandsAfter = Mathf.Max(0f, (velocity.y + Mathf.Sqrt(velocity.y * velocity.y + 2f * Gravity * drop)) / Gravity);
        }

        public Pose At(float seconds)
        {
            var inAir = Mathf.Min(seconds, LandsAfter);
            var onGround = Mathf.Clamp(seconds - LandsAfter, 0f, BounceSeconds);

            // The bounce takes half of its speed.
            var position = start + new Vector3(velocity.x, 0f, velocity.z) * (inAir + onGround / 2f);
            position.y = seconds < LandsAfter
                ? start.y + velocity.y * inAir - Gravity / 2f * inAir * inAir
                : lyingHeight + BounceSpeed * onGround - Gravity / 2f * onGround * onGround;

            var spinning = facing * Quaternion.AngleAxis(spinDegrees * inAir, spinAxis);
            var onItsSide = Quaternion.Euler(0f, spinning.eulerAngles.y, 0f);
            return new Pose(position, Quaternion.Slerp(spinning, onItsSide, onGround / BounceSeconds));
        }
    }
}
