using CouchDuck.Core;
using UnityEngine;

namespace CouchDuck.Game.Boot
{
    /// <summary>Until the TV arrives: pulling the trigger at the empty sky starts a level. Passing moves on to the next one, failing repeats it, and so does the last.</summary>
    public sealed class LevelStarter : MonoBehaviour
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
        void OnEnded(LevelEnded level)
        {
            restedAt = Time.time + runner.Content.Level(level.Level).restSeconds;
            if (level.Passed && next < runner.Content.Levels.Count - 1) next++;
        }

        void Update()
        {
            if (!wanted) return;
            wanted = false;
            runner.Hunt.StartLevel(runner.Content.Levels[next], seeds.Next());
        }
    }
}
