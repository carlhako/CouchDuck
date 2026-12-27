using CouchDuck.Core;
using CouchDuck.Game.Boot;
using UnityEngine;

namespace CouchDuck.Game.Audio
{
    /// <summary>A bell that climbs one note with every step of a combo.</summary>
    public sealed class ComboSounds : MonoBehaviour
    {
        // Semitones above the first bell, for a combo of 2, 3, 4 and so on. These notes sound good in any order.
        static readonly int[] Notes = { 0, 2, 4, 7, 9, 12 };

        [SerializeField] HuntRunner runner;
        [SerializeField] AudioSource source;
        [SerializeField] AudioClip bell;

        EventBus events;

        public AudioClip Bell => bell;

        public void Configure(HuntRunner huntRunner, AudioSource speaker, AudioClip bellClip)
        {
            runner = huntRunner;
            source = speaker;
            bell = bellClip;
        }

        void Start()
        {
            events = runner.Hunt.Events;
            events.Subscribe<DuckKilled>(OnKilled);
        }

        void OnDestroy() => events?.Unsubscribe<DuckKilled>(OnKilled);

        void OnKilled(DuckKilled kill)
        {
            if (kill.Combo < 2) return;
            source.pitch = Mathf.Pow(2f, Notes[Mathf.Min(kill.Combo - 2, Notes.Length - 1)] / 12f);
            source.PlayOneShot(bell);
        }
    }
}
