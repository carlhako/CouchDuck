using CouchDuck.Core;
using CouchDuck.Game.Boot;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>An egg that hatches: the shell flies apart, with a crack. The ducks that were in it are not its business.</summary>
    public sealed class EggEffects : MonoBehaviour
    {
        const int Shells = 14;
        const float ShellSpeed = 5f;

        [SerializeField] HuntRunner runner;
        [SerializeField] DuckFlock flock;
        [SerializeField] Feathers feathers;
        [SerializeField] AudioSource[] speakers;
        [SerializeField] AudioClip hatch;

        EventBus events;
        int next;

        public AudioClip Sound => hatch;

        public void Configure(HuntRunner huntRunner, DuckFlock duckFlock, Feathers duckFeathers, AudioSource[] sources, AudioClip clip)
        {
            runner = huntRunner;
            flock = duckFlock;
            feathers = duckFeathers;
            speakers = sources;
            hatch = clip;
        }

        void Start()
        {
            events = runner.Hunt.Events;
            events.Subscribe<EggHatched>(OnHatched);
        }

        void OnDestroy() => events?.Unsubscribe<EggHatched>(OnHatched);

        void OnHatched(EggHatched hatched)
        {
            var egg = flock.Find(hatched.Duck);
            if (egg == null) return;
            feathers.Throw(egg, Shells, ShellSpeed);
            var speaker = speakers[next];
            next = (next + 1) % speakers.Length;
            speaker.transform.position = egg.transform.position;
            speaker.pitch = Random.Range(0.92f, 1.1f);
            speaker.PlayOneShot(hatch);
        }
    }
}
