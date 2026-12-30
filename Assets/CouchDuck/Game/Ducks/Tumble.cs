using CouchDuck.Game.World;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>
    /// How a shot duck falls. On land it tumbles, bounces once and lies flat on its back. In water it goes under, pops up again,
    /// and floats there on its back.
    /// </summary>
    public readonly struct Tumble
    {
        /// <summary>For a duck: how far its middle stays above the ground when it lies there.</summary>
        public const float LyingHeight = 0.2f;
        /// <summary>Metres per second, every second.</summary>
        public const float Gravity = 9.81f;
        // A little jolt upwards from the shot, so you see the hit before it falls.
        const float Jolt = 1.5f;
        // How quickly the air stops its forward speed. It comes down close to where you hit it.
        const float Drag = 1.6f;
        const float BounceSpeed = 2f;

        // The rest is about water. The lengths are shares of the lying height, so small things go under less deep and bob less.
        const float FloatHeight = 0.3f, PlungeDepth = 2.6f, BobHeight = 0.11f;
        const float PlungesPerSecond = 0.7f, PlungeCalm = 1.5f;
        const float BobsPerSecond = 0.35f, RockDegrees = 5f, TurnDegreesPerSecond = 5f;
        const float RollOverSeconds = 1.1f, WaterSeconds = 3.5f;

        readonly Vector3 start;
        readonly Quaternion facing;
        readonly Vector3 velocity;
        readonly Vector3 spinAxis;
        readonly float spinDegrees;
        readonly float lyingHeight;
        readonly Surface surface;
        readonly float gravity;

        /// <summary>Seconds until it first touches the ground or the water.</summary>
        public float LandsAfter { get; }
        /// <summary>Seconds until it lies still. In water it only bobs a little from then on.</summary>
        public float SettlesAfter => LandsAfter + (surface.Water ? WaterSeconds : BounceSeconds);

        public bool InWater => surface.Water;

        float BounceSeconds => 2f * BounceSpeed / gravity;

        // Of its middle.
        float RestHeight => surface.Height + lyingHeight * (surface.Water ? FloatHeight : 1f);

        /// <param name="spin">Degrees per second around its own axes.</param>
        /// <param name="lyingHeight">How far its middle stays above the ground when it lies there.</param>
        /// <param name="surface">What it lands on.</param>
        /// <param name="gravity">Less for something that sinks more than it falls.</param>
        public Tumble(Vector3 start, Quaternion facing, Vector3 velocity, Vector3 spin, float lyingHeight = LyingHeight, Surface surface = default, float gravity = Gravity)
        {
            this.gravity = gravity;
            this.start = start;
            this.facing = facing;
            this.lyingHeight = lyingHeight;
            this.surface = surface;
            this.velocity = velocity + Vector3.up * Jolt;
            spinAxis = spin.normalized;
            spinDegrees = spin.magnitude;
            LandsAfter = 0f;
            var rise = this.velocity.y;
            var drop = Mathf.Max(0f, start.y - RestHeight);
            LandsAfter = (rise + Mathf.Sqrt(rise * rise + 2f * gravity * drop)) / gravity;
        }

        /// <summary>The same fall, with whatever there is under it.</summary>
        public static Tumble Onto(Lake lake, Vector3 start, Quaternion facing, Vector3 velocity, Vector3 spin, float lyingHeight = LyingHeight, float gravity = Gravity)
        {
            Tumble On(Surface surface) => new Tumble(start, facing, velocity, spin, lyingHeight, surface, gravity);
            return On(lake.Under(surface =>
            {
                var fall = On(surface);
                return fall.At(fall.SettlesAfter).position;
            }));
        }

        public Pose At(float seconds)
        {
            var inAir = Mathf.Min(seconds, LandsAfter);
            var landed = Mathf.Max(0f, seconds - LandsAfter);
            if (!surface.Water) landed = Mathf.Min(landed, BounceSeconds);

            var drift = (1f - Mathf.Exp(-Drag * (inAir + landed))) / Drag;
            var position = start + new Vector3(velocity.x, 0f, velocity.z) * drift;
            position.y = seconds < LandsAfter ? start.y + velocity.y * inAir - gravity / 2f * inAir * inAir
                : surface.Water ? RestHeight + Swim(landed)
                : RestHeight + BounceSpeed * landed - gravity / 2f * landed * landed;

            var tumbling = facing * Quaternion.AngleAxis(spinDegrees * inAir, spinAxis);
            var onItsBack = Quaternion.Euler(0f, facing.eulerAngles.y, 180f);
            if (surface.Water) onItsBack = Rock(landed) * onItsBack;
            return new Pose(position, Quaternion.Slerp(tumbling, onItsBack, landed / (surface.Water ? RollOverSeconds : BounceSeconds)));
        }

        // How far it is above the height where it floats: under, up, a bit too far, and then up and down with the waves.
        float Swim(float seconds)
        {
            var depth = Mathf.Min(lyingHeight * PlungeDepth, surface.Depth);
            var plunge = -depth * Mathf.Exp(-PlungeCalm * seconds) * Mathf.Sin(2f * Mathf.PI * PlungesPerSecond * seconds);
            return plunge + lyingHeight * BobHeight * Calm(seconds) * Mathf.Sin(Wave(seconds));
        }

        Quaternion Rock(float seconds) => Quaternion.Euler(RockDegrees * Calm(seconds) * Mathf.Cos(Wave(seconds)),
            TurnDegreesPerSecond * seconds * Mathf.Sign(velocity.x), RockDegrees * Calm(seconds) * Mathf.Sin(Wave(seconds) * 0.8f));

        static float Calm(float seconds) => 1f - Mathf.Exp(-seconds);

        // Not two of them go up and down together.
        float Wave(float seconds) => 2f * Mathf.PI * BobsPerSecond * seconds + start.x * 3f + start.z;
    }
}
