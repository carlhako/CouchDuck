using CouchDuck.Core;
using CouchDuck.Game.Boot;
using UnityEngine;

namespace CouchDuck.Game.Critters
{
    /// <summary>The squeak and the coins when a little animal is shot, and the thud or splash when it comes down.</summary>
    public sealed class CritterSounds : MonoBehaviour
    {
        [SerializeField] HuntRunner runner;
        [SerializeField] CritterPack pack;
        [SerializeField] AudioSource[] speakers;
        [SerializeField] AudioClip hit;
        [SerializeField] AudioClip thud;
        [SerializeField] AudioClip splash;

        EventBus events;
        int next;

        public AudioClip[] Clips => new[] { hit, thud, splash };

        public void Configure(HuntRunner huntRunner, CritterPack critterPack, AudioSource[] sources, AudioClip hitClip, AudioClip thudClip, AudioClip splashClip)
        {
            runner = huntRunner;
            pack = critterPack;
            speakers = sources;
            hit = hitClip;
            thud = thudClip;
            splash = splashClip;
        }

        void Start()
        {
            events = runner.Hunt.Events;
            events.Subscribe<CritterKilled>(OnKilled);
            pack.Landed += OnLanded;
        }

        void OnDestroy()
        {
            events?.Unsubscribe<CritterKilled>(OnKilled);
            pack.Landed -= OnLanded;
        }

        void OnKilled(CritterKilled killed)
        {
            var critter = pack.Find(killed.Critter);
            if (critter != null) Play(hit, critter.Middle, 1f);
        }

        // Much lighter than a duck.
        void OnLanded(CritterView critter) => Play(critter.InWater ? splash : thud, critter.Middle, 1.35f);

        void Play(AudioClip clip, Vector3 at, float pitch)
        {
            var speaker = speakers[next];
            next = (next + 1) % speakers.Length;
            speaker.transform.position = at;
            speaker.pitch = pitch * Random.Range(0.93f, 1.08f);
            speaker.PlayOneShot(clip);
        }
    }
}
