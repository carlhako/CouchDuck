using CouchDuck.Core;
using UnityEngine;

namespace CouchDuck.Game.Boot
{
    /// <summary>Until the TV arrives in M2: a shot into the empty sky starts the next wave of the first level. A failed wave repeats, and so does the last.</summary>
    public sealed class WaveStarter : MonoBehaviour
    {
        [SerializeField] HuntRunner runner;

        readonly System.Random seeds = new System.Random();
        EventBus events;
        float restedAt;
        int next;
        bool wanted;

        public void Configure(HuntRunner huntRunner) => runner = huntRunner;

        void Start()
        {
            events = runner.Hunt.Events;
            events.Subscribe<ShotFired>(OnShot);
            events.Subscribe<WaveEnded>(OnEnded);
        }

        void OnDestroy()
        {
            if (events == null) return;
            events.Unsubscribe<ShotFired>(OnShot);
            events.Unsubscribe<WaveEnded>(OnEnded);
        }

        void OnShot(ShotFired _) => wanted = !runner.Hunt.InWave && Time.time >= restedAt;

        void OnEnded(WaveEnded wave)
        {
            var level = runner.Content.Levels[0];
            restedAt = Time.time + level.restSeconds;
            if (wave.Passed && next < level.waves.Length - 1) next++;
        }

        void Update()
        {
            if (!wanted) return;
            wanted = false;
            runner.Hunt.StartWave(runner.Content.Levels[0].waves[next], seeds.Next());
        }
    }
}
