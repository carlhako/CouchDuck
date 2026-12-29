using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>How hot the barrel is. Every shot heats it up, and once you stop firing it smokes until it is cold again.</summary>
    public sealed class BarrelHeat
    {
        /// <summary>From as hot as it gets to cold.</summary>
        public const float CoolSeconds = 2.2f;
        // Longer than between two shots of the rifle. While it fires there is smoke enough.
        const float QuietSeconds = 0.15f;
        const float WispsPerSecond = 40f;

        readonly float perShot;
        float sinceShot;
        float due;

        /// <summary>From 0, cold, to 1.</summary>
        public float Heat { get; private set; }

        /// <param name="heatPerShot">1 is as hot as it gets after a single shot.</param>
        public BarrelHeat(float heatPerShot) => perShot = heatPerShot;

        public void Shoot()
        {
            Heat = Mathf.Min(1f, Heat + perShot);
            sinceShot = 0f;
        }

        public void Cool() => Heat = 0f;

        /// <summary>Lets time pass.</summary>
        /// <returns>How many wisps of smoke come out now.</returns>
        public int Step(float seconds)
        {
            sinceShot += seconds;
            if (Heat <= 0f || sinceShot < QuietSeconds) return 0;
            Heat = Mathf.Max(0f, Heat - seconds / CoolSeconds);
            due += WispsPerSecond * seconds;
            var wisps = (int)due;
            due -= wisps;
            return wisps;
        }
    }
}
