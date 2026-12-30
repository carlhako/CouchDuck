using CouchDuck.Core;
using CouchDuck.Game.Boot;
using CouchDuck.Game.World;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>What you see and hear of a boss that honks: the breath and the honk, bullets that get stuck in feathers, hits in the beak, and the lightning that ends it.</summary>
    public sealed class GooseEffects : MonoBehaviour
    {
        // How many feathers, and how fast the fastest one flies.
        static readonly (int count, float speed) Stuck = (3, 4f), Hurt = (12, 8f), Beaten = (45, 11f), Struck = (90, 13f);
        // Rings that come out of the beak, so you see the honk as well.
        const float SecondsPerRing = 0.4f, RingSeconds = 0.7f, RingReach = 2.6f;
        static readonly Color Ring = new Color(1f, 0.75f, 0.45f, 0.3f);

        [SerializeField] HuntRunner runner;
        [SerializeField] DuckFlock flock;
        [SerializeField] Feathers feathers;
        [SerializeField] Weather weather;
        [SerializeField] Bolt bolt;
        [SerializeField] Shockwaves waves;
        [SerializeField] AudioSource[] speakers;
        [SerializeField] AudioClip breath;
        [SerializeField] AudioClip honk;
        [SerializeField] AudioClip pomf;
        [SerializeField] AudioClip ouch;
        [SerializeField] AudioClip flee;
        [SerializeField] AudioClip strike;
        [SerializeField] AudioClip crash;

        EventBus events;
        int next, lastPomf = -1, lastOuch = -1;
        float ringIn;
        // In this level.
        bool beaten;

        public AudioClip[] Clips => new[] { breath, honk, pomf, ouch, flee, strike, crash };
        public Bolt Bolt => bolt;

        public void Configure(HuntRunner huntRunner, DuckFlock duckFlock, Feathers duckFeathers, Weather sky, Bolt lightning, Shockwaves shockwaves)
        {
            runner = huntRunner;
            flock = duckFlock;
            feathers = duckFeathers;
            weather = sky;
            bolt = lightning;
            waves = shockwaves;
        }

        public void SetSounds(AudioSource[] sources, AudioClip breathClip, AudioClip honkClip, AudioClip pomfClip, AudioClip ouchClip, AudioClip fleeClip, AudioClip strikeClip, AudioClip crashClip)
        {
            speakers = sources;
            breath = breathClip;
            honk = honkClip;
            pomf = pomfClip;
            ouch = ouchClip;
            flee = fleeClip;
            strike = strikeClip;
            crash = crashClip;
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
            events.Subscribe<BossHonk>(OnHonk);
            events.Subscribe<ShotBounced>(OnBounced);
            events.Subscribe<DuckHit>(OnHit);
            events.Subscribe<BossDrivenOff>(OnDrivenOff);
            events.Subscribe<DucksFled>(OnFled);
        }

        void OnDestroy()
        {
            if (events == null) return;
            events.Unsubscribe<LevelStarted>(OnLevelStarted);
            events.Unsubscribe<BossHonk>(OnHonk);
            events.Unsubscribe<ShotBounced>(OnBounced);
            events.Unsubscribe<DuckHit>(OnHit);
            events.Unsubscribe<BossDrivenOff>(OnDrivenOff);
            events.Unsubscribe<DucksFled>(OnFled);
        }

        void OnLevelStarted(LevelStarted _) => beaten = false;

        void OnLaunched(DuckView duck)
        {
            if (duck.TryGetComponent<Goose>(out var goose)) goose.Arrive(beaten);
        }

        void OnHonk(BossHonk now)
        {
            if (!IsGoose(now.Duck, out var duck, out var goose)) return;
            goose.Begin(now.Phase, now.Phase == HonkPhase.Breath ? breath : now.Phase == HonkPhase.Honk ? honk : null);
            // One voice at a time.
            if (now.Phase != HonkPhase.Quiet) duck.Hush(now.Seconds);
            ringIn = 0f;
        }

        void OnBounced(ShotBounced shot)
        {
            if (!IsGoose(shot.Duck, out var duck, out _)) return;
            Shed(duck, duck.HitAt, Stuck);
            // All pellets of one shot land in the same frame. Together they make one sound.
            if (lastPomf == Time.frameCount) return;
            lastPomf = Time.frameCount;
            Play(pomf, duck.HitAt);
        }

        void OnHit(DuckHit hit)
        {
            if (!IsGoose(hit.Duck, out var duck, out _)) return;
            Shed(duck, duck.HitAt, Hurt);
            if (lastOuch == Time.frameCount) return;
            lastOuch = Time.frameCount;
            Play(ouch, duck.HitAt);
        }

        void OnDrivenOff(BossDrivenOff off)
        {
            if (!IsGoose(off.Duck, out var duck, out var goose)) return;
            beaten = true;
            // On her own speaker, so the sound flies away with her.
            goose.Begin(HonkPhase.Quiet, flee);
            Shed(duck, duck.transform.position, Beaten);
        }

        // Without a round left nobody has to know when to shoot.
        void OnFled(DucksFled _)
        {
            foreach (var duck in flock.Flying)
                if (duck.TryGetComponent<Goose>(out var goose)) goose.Begin(HonkPhase.Quiet, null);
        }

        void OnDropped(DuckView duck)
        {
            if (!duck.TryGetComponent<Goose>(out var goose)) return;
            goose.Begin(HonkPhase.Quiet, null);
            var at = duck.transform.position;
            bolt.Strike(at);
            weather.StrikeAt(at);
            // Core has no say in this fire, there is nothing left to hurt.
            duck.Burning = true;
            Shed(duck, at, Struck);
            Play(strike, at);
        }

        void OnLanded(DuckView duck)
        {
            if (duck.TryGetComponent<Goose>(out _)) Play(crash, duck.transform.position);
        }

        void Update()
        {
            ringIn -= Time.deltaTime;
            if (ringIn > 0f) return;
            ringIn = SecondsPerRing;
            foreach (var duck in flock.Flying)
                if (duck.TryGetComponent<Goose>(out var goose) && goose.Honking) waves.Show(goose.Mouth, RingReach, RingSeconds, Ring);
        }

        bool IsGoose(int number, out DuckView duck, out Goose goose)
        {
            duck = flock.Find(number);
            goose = null;
            return duck != null && duck.TryGetComponent(out goose);
        }

        void Shed(DuckView duck, Vector3 at, (int count, float speed) amount) =>
            feathers.Throw(duck.Type, at, duck.transform.forward, amount.count, amount.speed);

        // Takes turns, so quick shots do not drag each other's sound across the sky.
        void Play(AudioClip clip, Vector3 at)
        {
            var speaker = speakers[next];
            next = (next + 1) % speakers.Length;
            speaker.transform.position = at;
            speaker.pitch = Random.Range(0.92f, 1.1f);
            speaker.PlayOneShot(clip);
        }
    }
}
