using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>The puff of feathers and the noise when a duck is shot.</summary>
    public sealed class DuckPop : MonoBehaviour
    {
        const int Feathers = 26;

        [SerializeField] DuckFlock flock;
        [SerializeField] ParticleSystem feathers;
        [SerializeField] AudioSource[] speakers;
        [SerializeField] AudioClip pop;

        int next;

        public AudioClip Pop => pop;

        public void Configure(DuckFlock duckFlock, ParticleSystem featherBurst, AudioSource[] sources, AudioClip popClip)
        {
            flock = duckFlock;
            feathers = featherBurst;
            speakers = sources;
            pop = popClip;
        }

        void OnEnable() => flock.Popped += Burst;
        void OnDisable() => flock.Popped -= Burst;

        void Burst(Vector3 position)
        {
            feathers.Emit(new ParticleSystem.EmitParams { position = position, applyShapeToPosition = true }, Feathers);

            // Takes turns, so quick kills do not drag each other's sound across the sky.
            var speaker = speakers[next];
            next = (next + 1) % speakers.Length;
            speaker.transform.position = position;
            speaker.pitch = Random.Range(0.92f, 1.1f);
            speaker.PlayOneShot(pop);
        }
    }
}
