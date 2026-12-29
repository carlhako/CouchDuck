using UnityEngine;

namespace CouchDuck.Game.World
{
    /// <summary>How bright lightning is after it strikes. It comes on softly and flickers only once more, because fast flashing can make people ill.</summary>
    public static class FlashMotion
    {
        public const float Seconds = 1.1f;
        const float Rise = 0.07f, SecondAt = 0.42f;

        public static float At(float age)
        {
            if (age <= 0f || age >= Seconds) return 0f;
            return Mathf.Clamp01(Mathf.Max(Pulse(age), 0.55f * Pulse(age - SecondAt))) * Mathf.Clamp01((Seconds - age) / 0.25f);
        }

        static float Pulse(float age) => age <= 0f ? 0f : Mathf.Clamp01(age / Rise) * Mathf.Exp(-Mathf.Max(0f, age - Rise) * 7f);
    }
}
