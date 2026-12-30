using CouchDuck.Core;
using CouchDuck.Game.Boot;
using UnityEngine;

namespace CouchDuck.Game.Audio
{
    /// <summary>Bells and coins when you get the rare duck that came on top of the wave.</summary>
    public sealed class BonusSounds : MonoBehaviour
    {
        [SerializeField] HuntRunner runner;
        [SerializeField] AudioSource source;
        [SerializeField] AudioClip hit;

        EventBus events;

        public AudioClip Hit => hit;

        public void Configure(HuntRunner huntRunner, AudioSource speaker, AudioClip hitClip)
        {
            runner = huntRunner;
            source = speaker;
            hit = hitClip;
        }

        void Start()
        {
            events = runner.Hunt.Events;
            events.Subscribe<DuckKilled>(OnKilled);
        }

        void OnDestroy() => events?.Unsubscribe<DuckKilled>(OnKilled);

        void OnKilled(DuckKilled kill)
        {
            if (kill.Bonus) source.PlayOneShot(hit);
        }
    }
}
