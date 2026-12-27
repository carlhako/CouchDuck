using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>The feathers and the noise when a duck blows up, gets dropped, or hits the ground.</summary>
    public sealed class DuckEffects : MonoBehaviour
    {
        const int PopFeathers = 26;
        const int DropFeathers = 6;
        const int LandFeathers = 3;

        [SerializeField] DuckFlock flock;
        [SerializeField] ParticleSystem feathers;
        [SerializeField] AudioSource[] speakers;
        [SerializeField] AudioClip pop;
        [SerializeField] AudioClip drop;
        [SerializeField] AudioClip thud;

        int next;

        public AudioClip[] Clips => new[] { pop, drop, thud };

        public void Configure(DuckFlock duckFlock, ParticleSystem featherBurst, AudioSource[] sources,
            AudioClip popClip, AudioClip dropClip, AudioClip thudClip)
        {
            flock = duckFlock;
            feathers = featherBurst;
            speakers = sources;
            pop = popClip;
            drop = dropClip;
            thud = thudClip;
        }

        void OnEnable()
        {
            flock.Popped += OnPopped;
            flock.Dropped += OnDropped;
            flock.Landed += OnLanded;
        }

        void OnDisable()
        {
            flock.Popped -= OnPopped;
            flock.Dropped -= OnDropped;
            flock.Landed -= OnLanded;
        }

        void OnPopped(Vector3 position) => Show(position, PopFeathers, pop);
        void OnDropped(Vector3 position) => Show(position, DropFeathers, drop);
        void OnLanded(Vector3 position) => Show(position, LandFeathers, thud);

        void Show(Vector3 position, int count, AudioClip clip)
        {
            feathers.Emit(new ParticleSystem.EmitParams { position = position, applyShapeToPosition = true }, count);

            // Takes turns, so quick kills do not drag each other's sound across the sky.
            var speaker = speakers[next];
            next = (next + 1) % speakers.Length;
            speaker.transform.position = position;
            speaker.pitch = Random.Range(0.92f, 1.1f);
            speaker.PlayOneShot(clip);
        }
    }
}
