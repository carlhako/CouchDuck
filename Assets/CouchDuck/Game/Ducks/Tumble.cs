using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>How a shot duck falls: tumbling, one small bounce, then flat on its back. The ground is at height 0.</summary>
    public readonly struct Tumble
    {
        /// <summary>For a duck: how far its middle stays above the ground when it lies there.</summary>
        public const float LyingHeight = 0.2f;
        const float Gravity = 9.81f;
        // A little jolt upwards from the shot, so you see the hit before it falls.
        const float Jolt = 1.5f;
        // How quickly the air stops its forward speed. It comes down close to where you hit it.
        const float Drag = 1.6f;
        const float BounceSpeed = 2f;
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
        /// <param name="lyingHeight">How far its middle stays above the ground when it lies there.</param>
        public Tumble(Vector3 start, Quaternion facing, Vector3 velocity, Vector3 spin, float lyingHeight = LyingHeight)
        {
            this.start = start;
            this.facing = facing;
            this.lyingHeight = lyingHeight;
            this.velocity = velocity + Vector3.up * Jolt;
            spinAxis = spin.normalized;
            spinDegrees = spin.magnitude;
            var rise = this.velocity.y;
            var drop = Mathf.Max(0f, start.y - lyingHeight);
            LandsAfter = (rise + Mathf.Sqrt(rise * rise + 2f * Gravity * drop)) / Gravity;
        }

        public Pose At(float seconds)
        {
            var inAir = Mathf.Min(seconds, LandsAfter);
            var onGround = Mathf.Clamp(seconds - LandsAfter, 0f, BounceSeconds);

            var drift = (1f - Mathf.Exp(-Drag * (inAir + onGround))) / Drag;
            var position = start + new Vector3(velocity.x, 0f, velocity.z) * drift;
            position.y = seconds < LandsAfter
                ? start.y + velocity.y * inAir - Gravity / 2f * inAir * inAir
                : lyingHeight + BounceSpeed * onGround - Gravity / 2f * onGround * onGround;

            var tumbling = facing * Quaternion.AngleAxis(spinDegrees * inAir, spinAxis);
            var onItsBack = Quaternion.Euler(0f, facing.eulerAngles.y, 180f);
            return new Pose(position, Quaternion.Slerp(tumbling, onItsBack, onGround / BounceSeconds));
        }
    }
}
