using CouchDuck.Game.World;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>How a feather flies: a quick puff that the air stops, then it rocks from side to side all the way down, and lies flat, on the land or on the water.</summary>
    public readonly struct FeatherFall
    {
        /// <summary>Above the ground, or the waves would go over it.</summary>
        public const float LyingHeight = 0.02f;
        // How quickly the air stops the puff.
        const float Drag = 3.5f;
        // Metres per second to the right, the same way the smoke of the guns goes.
        const float Breeze = 0.25f;
        const float SwayWide = 0.4f, SwayLift = 0.14f, SwaysPerSecond = 0.5f;
        const float TiltDegrees = 50f, TurnDegrees = 45f, SpinDegrees = 700f;
        // It stops rocking just before it lands, or it would snap flat.
        const float SettleSeconds = 0.5f;
        const int MostSteps = 12;

        readonly Vector3 start;
        readonly Vector3 velocity;
        readonly float fallSpeed;
        readonly float phase;
        readonly float yaw;
        readonly float restHeight;

        /// <summary>Seconds until it lies on the ground.</summary>
        public float LandsAfter { get; }

        /// <param name="velocity">Of the puff, in metres per second.</param>
        /// <param name="fallSpeed">How fast it comes down after that.</param>
        /// <param name="phase">Where in its rocking it starts, from 0 to 1.</param>
        /// <param name="yaw">Which way it rocks, in degrees.</param>
        /// <param name="surface">What it lands on.</param>
        public FeatherFall(Vector3 start, Vector3 velocity, float fallSpeed, float phase, float yaw, Surface surface = default)
        {
            restHeight = surface.Height + LyingHeight;
            start.y = Mathf.Max(start.y, restHeight);
            this.start = start;
            this.velocity = velocity;
            this.fallSpeed = fallSpeed;
            this.phase = phase;
            this.yaw = yaw;

            // There is no formula for it, so start too late and follow the slope back to the ground. The path only ever bends one way,
            // so that cannot miss. It is there after three or four steps. A big blast throws hundreds of feathers at once, so this has to be quick.
            var lands = (start.y - restHeight + LyingHeight + Mathf.Max(0f, velocity.y) / Drag) / fallSpeed + 1f / Drag;
            for (var i = 0; i < MostSteps; i++)
            {
                var slowed = Mathf.Exp(-Drag * lands);
                var above = Height(start.y, velocity.y, fallSpeed, lands) - restHeight;
                var step = above / ((velocity.y + fallSpeed) * slowed - fallSpeed);
                lands = Mathf.Max(0f, lands - step);
                if (Mathf.Abs(step) < 0.0005f) break;
            }

            LandsAfter = lands;
        }

        /// <summary>The same fall, with whatever there is under it.</summary>
        public static FeatherFall Onto(Lake lake, Vector3 start, Vector3 velocity, float fallSpeed, float phase, float yaw)
        {
            // Mostly it is the same height every time, and then it is the same fall.
            var fall = default(FeatherFall);
            var height = float.NaN;
            FeatherFall On(Surface surface)
            {
                if (surface.Height == height) return fall;
                height = surface.Height;
                return fall = new FeatherFall(start, velocity, fallSpeed, phase, yaw, surface);
            }

            return On(lake.Under(surface =>
            {
                var there = On(surface);
                return there.At(there.LandsAfter).position;
            }));
        }

        public Pose At(float seconds)
        {
            var inAir = Mathf.Clamp(seconds, 0f, LandsAfter);
            var puffed = Puffed(inAir);
            var settle = Mathf.Clamp01((LandsAfter - inAir) / SettleSeconds);
            // The puff comes first, the rocking takes over.
            var calm = 1f - Mathf.Exp(-1.5f * inAir);
            var angle = 2f * Mathf.PI * (SwaysPerSecond * inAir + phase);
            var way = Quaternion.Euler(0f, yaw, 0f) * Vector3.right;

            var position = start + velocity * puffed + Vector3.right * (Breeze * (inAir - puffed)) + way * (SwayWide * calm * Mathf.Sin(angle));
            // Highest at both ends of a swing, like a leaf.
            var lift = SwayLift * calm * settle * Mathf.Sin(angle) * Mathf.Sin(angle);
            position.y = Mathf.Max(restHeight, Height(start.y, velocity.y, fallSpeed, inAir) + lift);

            var tilt = Quaternion.AngleAxis(TiltDegrees * calm * settle * Mathf.Cos(angle), Vector3.Cross(way, Vector3.up));
            var spin = Quaternion.AngleAxis(SpinDegrees * (1f - calm) * settle, (way + Vector3.up).normalized);
            return new Pose(position, spin * tilt * Quaternion.Euler(0f, yaw + TurnDegrees * inAir, 0f));
        }

        static float Height(float from, float up, float fallSpeed, float seconds) =>
            from + up * Puffed(seconds) - fallSpeed * (seconds - Puffed(seconds));

        /// <summary>How far the puff has got, in metres for every metre per second it started with.</summary>
        static float Puffed(float seconds) => (1f - Mathf.Exp(-Drag * seconds)) / Drag;
    }
}
