using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>The light around a duck that you should shoot first: one that leads a swarm, until there is nothing left to lead, or an egg.</summary>
    [RequireComponent(typeof(DuckView))]
    public sealed class LeaderGlow : MonoBehaviour
    {
        const float PulsesPerSecond = 1.4f, Pulse = 0.12f;
        // Seen from the couch, which is in the middle of the world. Around the duck it would hide its colours.
        const float Behind = 1.1f;

        [SerializeField] Renderer glow;
        [SerializeField] float size;
        [SerializeField] bool always;

        DuckView duck;

        public Renderer Glow => glow;

        /// <param name="scale">Of the ball.</param>
        /// <param name="alone">It shines without a swarm too.</param>
        public void Configure(Renderer ball, float scale, bool alone = false) => (glow, size, always) = (ball, scale, alone);

        void Awake() => duck = GetComponent<DuckView>();

        void LateUpdate()
        {
            glow.enabled = always || duck.Follows;
            glow.transform.position = transform.position + transform.position.normalized * (Behind * transform.localScale.x);
            glow.transform.localScale = Vector3.one * (size * (1f + Pulse * Mathf.Sin(Time.time * PulsesPerSecond * 2f * Mathf.PI)));
        }
    }
}
