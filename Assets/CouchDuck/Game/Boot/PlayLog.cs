using System.Collections.Generic;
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
            var left = 0;
            var leaders = new HashSet<int>();
            events.Subscribe<LevelStarted>(level => Write($"level {level.Level} started"));
            events.Subscribe<WaveStarted>(wave =>
            {
                (boss, left) = (wave.Boss, 0);
                leaders.Clear();
                Write($"wave {wave.Wave} of {wave.WaveCount} started, {(boss == null ? $"{wave.DuckCount} ducks" : $"boss {boss}")}");
            });
            events.Subscribe<DuckSpawned>(duck =>
            {
                if (duck.DuckType == boss) Write($"boss {boss} is up");
                if (duck.Leads) leaders.Add(duck.Duck);
            });
            events.Subscribe<SwarmFormed>(swarm => Write($"the flock is a {swarm.Shape}{(left > 0 ? $", {left} left" : "")}"));
            events.Subscribe<DuckHit>(hit =>
            {
                if (hit.DuckType == boss) left = hit.HealthLeft;
            });
            events.Subscribe<DuckKilled>(kill =>
            {
                if (leaders.Remove(kill.Duck)) Write($"a leader is shot{(kill.Burst ? " and blew up" : "")}");
            });
            events.Subscribe<DuckEscaped>(gone =>
            {
                if (leaders.Remove(gone.Duck)) Write("a leader flew away");
            });
            events.Subscribe<SwarmBroke>(_ => Write("the flock broke apart"));
            events.Subscribe<BossHonk>(honk =>
            {
                if (honk.Phase == HonkPhase.Honk) Write($"{boss} honks{(left > 0 ? $", {left} health left" : "")}");
            });
            events.Subscribe<EggHatched>(_ => Write("an egg hatched"));
            events.Subscribe<WaveEnded>(wave => Write($"wave {(wave.Passed ? "passed" : "failed")}, {wave.Killed} of {wave.PassMark}"));
            events.Subscribe<LevelEnded>(level => Write($"level {level.Level} {(level.Passed ? "passed" : "failed")}, {level.Points} points"));
        }

        // Without the list of who called it, which is long and takes time.
        static void Write(string what) => Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, null, "CouchDuck: {0}", what);
    }
}
