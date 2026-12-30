using System.Collections.Generic;
using CouchDuck.Core;
using CouchDuck.Game.Boot;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>What you see and hear when you shoot at an airship: bullets that bounce off, targets that leak, the smoke when it flees, and the crash.</summary>
    public sealed class AirshipEffects : MonoBehaviour
    {
        const float LeaksPerSecond = 13f, LeakSpeed = 5.5f, SmokePerSecond = 26f, BangReach = 5f;
        // The one that goes down blows up piece by piece: after how many seconds, and where along the hull.
        static readonly (float after, float along)[] LastBangs = { (0.05f, 0.05f), (0.4f, -0.28f), (0.75f, 0.25f), (1.15f, -0.05f) };

        [SerializeField] HuntRunner runner;
        [SerializeField] DuckFlock flock;
        [SerializeField] BlastEffect blast;
        [SerializeField] ParticleSystem air;
        [SerializeField] ParticleSystem smoke;
        [SerializeField] ParticleSystem scraps;
        [SerializeField] AudioSource[] speakers;
        [SerializeField] AudioClip boing;
        [SerializeField] AudioClip hiss;
        [SerializeField] AudioClip flee;
        [SerializeField] AudioClip crash;
        [SerializeField] AudioClip bang;

        readonly List<(DuckView duck, float at, Vector3 place)> bangs = new List<(DuckView, float, Vector3)>();
        EventBus events;
        int next, lastBoing = -1, lastHiss = -1;
        float leaksDue, smokeDue;
        // Of the boss in this level.
        bool beaten;

        public AudioClip[] Clips => new[] { boing, hiss, flee, crash, bang };

        public void Configure(HuntRunner huntRunner, DuckFlock duckFlock, AudioSource[] sources, AudioClip boingClip, AudioClip hissClip, AudioClip fleeClip, AudioClip crashClip, AudioClip bangClip)
        {
            runner = huntRunner;
            flock = duckFlock;
            speakers = sources;
            boing = boingClip;
            hiss = hissClip;
            flee = fleeClip;
            crash = crashClip;
            bang = bangClip;
        }

        public void SetLooks(BlastEffect bang, ParticleSystem whiteAir, ParticleSystem darkSmoke, ParticleSystem rubberScraps)
        {
            blast = bang;
            air = whiteAir;
            smoke = darkSmoke;
            scraps = rubberScraps;
        }

        void OnEnable()
        {
            flock.Launched += OnLaunched;
            flock.Dropped += OnDropped;
            flock.Landed += OnLanded;
        }

        void OnDisable()
        {
            flock.Launched -= OnLaunched;
            flock.Dropped -= OnDropped;
            flock.Landed -= OnLanded;
        }

        void Start()
        {
            events = runner.Hunt.Events;
            events.Subscribe<LevelStarted>(OnLevelStarted);
            events.Subscribe<ShotBounced>(OnBounced);
            events.Subscribe<DuckHit>(OnHit);
            events.Subscribe<BossDrivenOff>(OnDrivenOff);
        }

        void OnDestroy()
        {
            if (events == null) return;
            events.Unsubscribe<LevelStarted>(OnLevelStarted);
            events.Unsubscribe<ShotBounced>(OnBounced);
            events.Unsubscribe<DuckHit>(OnHit);
            events.Unsubscribe<BossDrivenOff>(OnDrivenOff);
        }

        void OnLevelStarted(LevelStarted _)
        {
            beaten = false;
            bangs.Clear();
        }

        void OnLaunched(DuckView duck)
        {
            if (duck.TryGetComponent<Airship>(out var ship)) ship.Arrive(beaten);
        }

        void OnBounced(ShotBounced shot)
        {
            if (!runner.Content.Duck(shot.DuckType).airship) return;
            var duck = flock.Find(shot.Duck);
            if (duck == null) return;
            air.Throw(2, duck.HitAt, 0.1f, 0.5f, 2f, duck.Speed);
            // All pellets of one shot land in the same frame. Together they make one sound.
            if (lastBoing == Time.frameCount) return;
            lastBoing = Time.frameCount;
            Play(boing, duck.HitAt);
        }

        void OnHit(DuckHit hit)
        {
            if (!runner.Content.Duck(hit.DuckType).airship) return;
            var duck = flock.Find(hit.Duck);
            if (duck == null || !duck.TryGetComponent<Airship>(out var ship)) return;
            ship.AddHole(duck.HitAt);
            air.Throw(7, duck.HitAt, 0.15f, 1f, 4f, duck.Speed);
            scraps.Throw(5, duck.HitAt, 0.1f, 2f, 7f, duck.Speed);
            if (lastHiss == Time.frameCount) return;
            lastHiss = Time.frameCount;
            Play(hiss, duck.HitAt);
        }

        void OnDrivenOff(BossDrivenOff off)
        {
            beaten = true;
            var duck = flock.Find(off.Duck);
            if (duck == null || !duck.TryGetComponent<Airship>(out var ship)) return;
            ship.Hurry();
            // On its own speaker, so the sound flies away with it.
            ship.Engine.PlayOneShot(flee);
            blast.Boom(duck.HitAt, BangReach);
        }

        void OnDropped(DuckView duck)
        {
            if (!duck.TryGetComponent<Airship>(out var ship)) return;
            ship.Stall();
            // Core has no say in this fire, there is nothing left to hurt.
            duck.Burning = true;
            // On the side where the last shot came from, or nobody would see them.
            var side = duck.transform.InverseTransformPoint(duck.HitAt);
            foreach (var (after, along) in LastBangs) bangs.Add((duck, Time.time + after, new Vector3(side.x, side.y, along * duck.Bulk)));
        }

        void OnLanded(DuckView duck)
        {
            if (duck.TryGetComponent<Airship>(out _)) Play(crash, duck.transform.position);
        }

        void Update()
        {
            var leaks = Due(ref leaksDue, LeaksPerSecond);
            var puffs = Due(ref smokeDue, SmokePerSecond);
            if (leaks > 0)
            {
                foreach (var duck in flock.Flying) Leak(duck, leaks);
                foreach (var duck in flock.Retreating) Leak(duck, leaks);
            }

            if (puffs > 0)
            {
                foreach (var duck in flock.Retreating)
                    if (duck.TryGetComponent<Airship>(out _)) Smoke(duck, puffs, -0.3f);
                foreach (var duck in flock.Tumbling)
                    if (duck.TryGetComponent<Airship>(out _)) Smoke(duck, puffs, Random.Range(-0.3f, 0.3f));
            }

            if (bangs.Count == 0) return;
            foreach (var (duck, _, place) in bangs.FindAll(next => next.at <= Time.time))
            {
                var at = duck.transform.TransformPoint(place);
                blast.Boom(at, BangReach);
                Play(bang, at);
            }

            bangs.RemoveAll(next => next.at <= Time.time);
        }

        void Smoke(DuckView duck, int puffs, float along) =>
            smoke.Throw(puffs, duck.transform.TransformPoint(new Vector3(0f, 0.05f, along) * duck.Bulk), 0.1f * duck.Bulk, 0f, 1f, duck.Speed * 0.35f);

        void Leak(DuckView duck, int puffs)
        {
            if (!duck.TryGetComponent<Airship>(out var ship)) return;
            foreach (var hole in ship.Holes)
            {
                var way = duck.transform.TransformDirection(hole.x, hole.y, 0f).normalized;
                air.Throw(puffs, duck.transform.TransformPoint(hole), 0.05f, 0f, 0.7f, duck.Speed * 0.6f + way * LeakSpeed);
            }
        }

        // Takes turns, so quick shots do not drag each other's sound across the sky.
        void Play(AudioClip clip, Vector3 at)
        {
            var speaker = speakers[next];
            next = (next + 1) % speakers.Length;
            speaker.transform.position = at;
            speaker.pitch = Random.Range(0.9f, 1.12f);
            speaker.PlayOneShot(clip);
        }

        static int Due(ref float due, float perSecond)
        {
            due += perSecond * Time.deltaTime;
            var now = (int)due;
            due -= now;
            return now;
        }
    }
}
