using CouchDuck.Core;
using CouchDuck.Game.Boot;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>
    /// The blood: a puff and some drops for every hit, more when a duck bursts, and a big splat with flying bits for a headshot
    /// or for a falling duck that is shot again.
    /// Nothing else knows about it, so switching this off gives a game without blood.
    /// </summary>
    public sealed class Gore : MonoBehaviour
    {
        // How many clouds and drops, and how many times faster than for a normal hit the drops fly.
        static readonly (int clouds, int drops, float speed) Hit = (5, 12, 1f), Burst = (9, 24, 1.4f), Splat = (22, 60, 2.2f);
        /// <summary>The fastest drop of a normal hit, in metres per second.</summary>
        public const float DropSpeed = 4.5f;

        [SerializeField] HuntRunner runner;
        [SerializeField] DuckFlock flock;
        [SerializeField] ParticleSystem clouds;
        [SerializeField] ParticleSystem drops;
        [SerializeField] FlyingBits bits;
        [SerializeField] AudioSource[] speakers;
        [SerializeField] AudioClip splat;

        EventBus events;
        int next;

        public AudioClip SplatSound => splat;

        public void Configure(HuntRunner huntRunner, DuckFlock duckFlock, AudioSource[] sources, AudioClip splatClip)
        {
            runner = huntRunner;
            flock = duckFlock;
            speakers = sources;
            splat = splatClip;
        }

        public void SetLooks(ParticleSystem cloudBurst, ParticleSystem dropBurst, FlyingBits flyingBits)
        {
            clouds = cloudBurst;
            drops = dropBurst;
            bits = flyingBits;
        }

        void Start()
        {
            events = runner.Hunt.Events;
            events.Subscribe<DuckHit>(OnHit);
            events.Subscribe<DuckKilled>(OnKilled);
            events.Subscribe<DuckBlownUp>(OnBlownUp);
        }

        void OnDestroy()
        {
            if (events == null) return;
            events.Unsubscribe<DuckHit>(OnHit);
            events.Unsubscribe<DuckKilled>(OnKilled);
            events.Unsubscribe<DuckBlownUp>(OnBlownUp);
        }

        void OnHit(DuckHit hit)
        {
            var duck = isActiveAndEnabled ? flock.Find(hit.Duck) : null;
            if (duck != null) Bleed(hit.Head ? duck.Head : duck.transform.position, Hit);
        }

        // Comes on top of the hit.
        void OnKilled(DuckKilled killed)
        {
            var duck = isActiveAndEnabled && killed.Burst ? flock.Find(killed.Duck) : null;
            if (duck == null) return;
            if (killed.Headshot) TearApart(duck);
            else Bleed(duck.transform.position, Burst);
        }

        void OnBlownUp(DuckBlownUp blown)
        {
            var duck = isActiveAndEnabled ? flock.Find(blown.Duck) : null;
            if (duck != null) TearApart(duck);
        }

        void TearApart(DuckView duck)
        {
            Bleed(duck.Head, Splat);
            bits.Explode(duck.Head, duck.transform.forward);
            Play(splat, duck.Head);
        }

        void Bleed(Vector3 at, (int clouds, int drops, float speed) amount)
        {
            var from = new ParticleSystem.EmitParams { position = at, applyShapeToPosition = true };
            clouds.Emit(from, amount.clouds);
            var main = drops.main;
            main.startSpeedMultiplier = DropSpeed * amount.speed;
            drops.Emit(from, amount.drops);
        }

        // Takes turns, so quick headshots do not drag each other's sound across the sky.
        void Play(AudioClip clip, Vector3 at)
        {
            var speaker = speakers[next];
            next = (next + 1) % speakers.Length;
            speaker.transform.position = at;
            speaker.pitch = Random.Range(0.9f, 1.12f);
            speaker.PlayOneShot(clip);
        }
    }
}
