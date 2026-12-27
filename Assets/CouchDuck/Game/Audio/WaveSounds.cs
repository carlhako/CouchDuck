using CouchDuck.Core;
using CouchDuck.Game.Boot;
using UnityEngine;

namespace CouchDuck.Game.Audio
{
    /// <summary>Tells you by ear when a wave starts, and whether you passed it.</summary>
    public sealed class WaveSounds : MonoBehaviour
    {
        [SerializeField] HuntRunner runner;
        [SerializeField] AudioSource source;
        [SerializeField] AudioClip start;
        [SerializeField] AudioClip pass;
        [SerializeField] AudioClip fail;

        EventBus events;

        public AudioClip[] Clips => new[] { start, pass, fail };

        public void Configure(HuntRunner huntRunner, AudioSource speaker, AudioClip startClip, AudioClip passClip, AudioClip failClip)
        {
            runner = huntRunner;
            source = speaker;
            start = startClip;
            pass = passClip;
            fail = failClip;
        }

        void Start()
        {
            events = runner.Hunt.Events;
            events.Subscribe<WaveStarted>(OnStarted);
            events.Subscribe<WaveEnded>(OnEnded);
        }

        void OnDestroy()
        {
            if (events == null) return;
            events.Unsubscribe<WaveStarted>(OnStarted);
            events.Unsubscribe<WaveEnded>(OnEnded);
        }

        void OnStarted(WaveStarted _) => source.PlayOneShot(start);
        void OnEnded(WaveEnded wave) => source.PlayOneShot(wave.Passed ? pass : fail);
    }
}
