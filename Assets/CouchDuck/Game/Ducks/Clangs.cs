using CouchDuck.Core;
using CouchDuck.Game.Boot;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>The clang and the sparks when a shot lands on something hard that a duck wears on its head.</summary>
    public sealed class Clangs : MonoBehaviour
    {
        const int Sparks = 14;

        [SerializeField] HuntRunner runner;
        [SerializeField] DuckFlock flock;
        [SerializeField] ParticleSystem sparks;
        [SerializeField] AudioSource[] speakers;
        [SerializeField] AudioClip clang;

        EventBus events;
        int next;
        (int duck, int frame) last = (-1, -1);

        public AudioClip Sound => clang;

        public void Configure(HuntRunner huntRunner, DuckFlock duckFlock, ParticleSystem flyingSparks, AudioSource[] sources, AudioClip clip)
        {
            runner = huntRunner;
            flock = duckFlock;
            sparks = flyingSparks;
            speakers = sources;
            clang = clip;
        }

        void Start()
        {
            events = runner.Hunt.Events;
            events.Subscribe<DuckHit>(OnHit);
        }

        void OnDestroy() => events?.Unsubscribe<DuckHit>(OnHit);

        void OnHit(DuckHit hit)
        {
            // All pellets of one shot land in the same frame. Together they clang once, or it would be far too loud.
            if (!hit.Clang || last == (hit.Duck, Time.frameCount)) return;
            last = (hit.Duck, Time.frameCount);
            var duck = flock.Find(hit.Duck);
            if (duck == null) return;

            sparks.Throw(Sparks, duck.Head, 0.1f, 3f, 10f, duck.Speed);
            // Takes turns, so quick hits do not drag each other's sound across the sky.
            var speaker = speakers[next];
            next = (next + 1) % speakers.Length;
            speaker.transform.position = duck.Head;
            speaker.pitch = Random.Range(0.92f, 1.12f);
            speaker.PlayOneShot(clang);
        }
    }
}
