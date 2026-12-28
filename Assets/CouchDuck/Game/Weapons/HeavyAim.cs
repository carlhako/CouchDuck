using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>How a heavy gun drifts around in one hand, firing or not. Turns only the gun, never the view.</summary>
    public sealed class HeavyAim
    {
        // How long your arm keeps it up before it really starts to drift.
        const float TireSeconds = 0.6f;
        const float DriftsPerSecond = 0.7f;

        readonly float swayDegrees;
        float tired;
        float time;

        public HeavyAim(float swayDegrees) => this.swayDegrees = swayDegrees;

        /// <summary>A second hand carries the weight.</summary>
        public void Steady() => tired = 0f;

        /// <summary>How far the gun is turned away from where the hand points.</summary>
        public Quaternion Step(float seconds)
        {
            time += seconds * DriftsPerSecond;
            tired = Mathf.Min(1f, tired + seconds / TireSeconds);
            var off = Vector2.ClampMagnitude(new Vector2(Drift(0f), Drift(50f)), 1f) * (tired * swayDegrees);
            return Quaternion.Euler(off.y, off.x, 0f);
        }

        // Smooth, and never the same twice in a row. From -1 to 1.
        float Drift(float row) => Mathf.PerlinNoise(time, row + 0.5f) * 2f - 1f;
    }
}