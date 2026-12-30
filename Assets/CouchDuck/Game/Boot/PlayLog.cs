using CouchDuck.Core;
using UnityEngine;

namespace CouchDuck.Game.Boot
{
    /// <summary>Writes down which level was played and how it went, so the log of the game can tell what a player saw. Lives as long as its Hunt.</summary>
    public static class PlayLog
    {
        public static void Follow(EventBus events)
        {
            string boss = null;
            events.Subscribe<LevelStarted>(level => Write($"level {level.Level} started"));
            events.Subscribe<WaveStarted>(wave =>
            {
                boss = wave.Boss;
                Write($"wave {wave.Wave} of {wave.WaveCount} started, {(boss == null ? $"{wave.DuckCount} ducks" : $"boss {boss}")}");
            });
            events.Subscribe<DuckSpawned>(duck =>
            {
                if (duck.DuckType == boss) Write($"boss {boss} is up");
            });
            events.Subscribe<SwarmFormed>(swarm => Write($"the flock is a {swarm.Shape}"));
            events.Subscribe<SwarmBroke>(_ => Write("the flock broke apart"));
            events.Subscribe<WaveEnded>(wave => Write($"wave {(wave.Passed ? "passed" : "failed")}, {wave.Killed} of {wave.PassMark}"));
            events.Subscribe<LevelEnded>(level => Write($"level {level.Level} {(level.Passed ? "passed" : "failed")}, {level.Points} points"));
        }

        // Without the list of who called it, which is long and takes time.
        static void Write(string what) => Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, null, "CouchDuck: {0}", what);
    }
}
