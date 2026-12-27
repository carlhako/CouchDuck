using CouchDuck.Core;
using CouchDuck.Game.Boot;
using UnityEngine;

namespace CouchDuck.Game.Audio
{
    /// <summary>Tells you by ear when a wave starts, whether you passed it, and when the whole level is done.</summary>
    public sealed class WaveSounds : MonoBehaviour
    {
        [SerializeField] HuntRunner runner;
        [SerializeField] AudioSource source;
        [SerializeField] AudioClip start;
        [SerializeField] AudioClip pass;
        [SerializeField] AudioClip fail;
        [SerializeField] AudioClip levelPass;

        EventBus events;

        public AudioClip[] Clips => new[] { start, pass, fail, levelPass };

        public void Configure(HuntRunner huntRunner, AudioSource speaker, AudioClip startClip,
            AudioClip passClip, AudioClip failClip, AudioClip levelPassClip)
        {
            runner = huntRunner;
            source = speaker;
            start = startClip;
            pass = passClip;
            fail = failClip;
            levelPass = levelPassClip;
        }

        void Start()
        {
            events = runner.Hunt.Events;
            events.Subscribe<WaveStarted>(OnStarted);
            events.Subscribe<WaveEnded>(OnEnded);
            events.Subscribe<LevelEnded>(OnLevelEnded);
        }

        void OnDestroy()
        {
            if (events == null) return;
            events.Unsubscribe<WaveStarted>(OnStarted);
            events.Unsubscribe<WaveEnded>(OnEnded);
            events.Unsubscribe<LevelEnded>(OnLevelEnded);
        }

        void OnStarted(WaveStarted _) => source.PlayOneShot(start);
        void OnEnded(WaveEnded wave) => source.PlayOneShot(wave.Passed ? pass : fail);

        // Comes right behind the last wave's own tune, so it takes over. A failed level was already said by the wave.
        void OnLevelEnded(LevelEnded level)
        {
            if (!level.Passed) return;
            source.Stop();
            source.PlayOneShot(levelPass);
        }
    }
}
