using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Waves;
using UnityEngine;

namespace CouchDuck.Game.Boot
{
    /// <summary>Until the TV arrives: pulling the trigger at the empty sky starts the first level you have not passed yet, or the last one if you passed them all.</summary>
    public sealed class LevelStarter : MonoBehaviour
    {
        [SerializeField] HuntRunner runner;

        readonly System.Random seeds = new System.Random();
        EventBus events;
        float restedAt;
        bool wanted;

        public void Configure(HuntRunner huntRunner) => runner = huntRunner;

        void Start()
        {
            events = runner.Hunt.Events;
            events.Subscribe<ShotFired>(OnShot);
            events.Subscribe<DryFired>(OnDryShot);
            events.Subscribe<LevelEnded>(OnEnded);
        }

        void OnDestroy()
        {
            if (events == null) return;
            events.Unsubscribe<ShotFired>(OnShot);
            events.Unsubscribe<DryFired>(OnDryShot);
            events.Unsubscribe<LevelEnded>(OnEnded);
        }

        void OnShot(ShotFired _) => Want();
        // An empty gun counts too. Otherwise running dry would leave no way to try again.
        void OnDryShot(DryFired _) => Want();
        void Want() => wanted = !runner.Hunt.InLevel && Time.time >= restedAt;

        // The same breather as between waves, so the last few shots do not start the level again.
        void OnEnded(LevelEnded level) => restedAt = Time.time + runner.Content.Level(level.Level).restSeconds;

        void Update()
        {
            if (!wanted) return;
            wanted = false;
            runner.Hunt.StartLevel(Next(), seeds.Next());
        }

        LevelDef Next()
        {
            var levels = runner.Content.Levels;
            return levels.FirstOrDefault(level => !runner.Hunt.Progress.HasPassed(level.id)) ?? levels.Last();
        }
    }
}
