using UnityEngine;

namespace CouchDuck.Game.Rig
{
    /// <summary>Acts out a second hand pulling the pump back and pushing it forward, so the mouse goes through the same gesture.</summary>
    public sealed class MousePump
    {
        const float Seconds = 0.35f;
        const float Pull = 0.09f;

        float time = Seconds;

        public void Start() => time = 0f;

        /// <summary>Metres the pump should be back now.</summary>
        public float Step(float seconds)
        {
            time = Mathf.Min(Seconds, time + seconds);
            return Pull * Mathf.Sin(Mathf.PI * time / Seconds);
        }
    }
}
