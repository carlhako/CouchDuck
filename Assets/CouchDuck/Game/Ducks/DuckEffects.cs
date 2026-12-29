using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>The feathers and the noise when a duck blows up, gets dropped, or hits the ground or the water.</summary>
    public sealed class DuckEffects : MonoBehaviour
    {
        // How many feathers, and how fast the fastest one flies.
        static readonly (int count, float speed) Pop = (22, 9f), Drop = (4, 4f), Land = (2, 1.5f), Shed = (1, 1f);
        // A dropped duck loses one this often, all the way down.
        const float ShedSeconds = 0.26f;

        [SerializeField] DuckFlock flock;
        [SerializeField] Feathers feathers;
        [SerializeField] AudioSource[] speakers;
        [SerializeField] AudioClip pop;
        [SerializeField] AudioClip drop;
        [SerializeField] AudioClip thud;
        [SerializeField] AudioClip splash;

        int next;
        float shedIn;

        public AudioClip[] Clips => new[] { pop, drop, thud, splash };

        public void Configure(DuckFlock duckFlock, Feathers duckFeathers, AudioSource[] sources,
            AudioClip popClip, AudioClip dropClip, AudioClip thudClip, AudioClip splashClip)
        {
            flock = duckFlock;
            feathers = duckFeathers;
            speakers = sources;
            pop = popClip;
            drop = dropClip;
            thud = thudClip;
            splash = splashClip;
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

        void OnPopped(DuckView duck) => Show(duck, Pop, pop);
        void OnDropped(DuckView duck) => Show(duck, Drop, drop);
        void OnLanded(DuckView duck) => Show(duck, Land, duck.InWater ? splash : thud);

        void Update()
        {
            shedIn -= Time.deltaTime;
            if (shedIn > 0f) return;
            shedIn = ShedSeconds;
            foreach (var duck in flock.Tumbling) feathers.Throw(duck, Shed.count, Shed.speed);
        }

        void Show(DuckView duck, (int count, float speed) amount, AudioClip clip)
        {
            feathers.Throw(duck, amount.count, amount.speed);

            // Takes turns, so quick kills do not drag each other's sound across the sky.
            var speaker = speakers[next];
            next = (next + 1) % speakers.Length;
            speaker.transform.position = duck.transform.position;
            speaker.pitch = Random.Range(0.92f, 1.1f);
            speaker.PlayOneShot(clip);
        }
    }
}
