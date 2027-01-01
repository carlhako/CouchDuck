using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Stars;

namespace CouchDuck.Game.Tv
{
    /// <summary>Follows the level and writes the page you see while shooting. Lives exactly as long as its Hunt.</summary>
    public sealed class TvScoreboard
    {
        readonly Hunt hunt;
        readonly GameContent content;
        readonly List<string> earned = new List<string>();
        readonly List<Star> stars = new List<Star>();
        string level = "";
        WaveStarted wave;
        int killed;
        // Of the boss, if there is one in this wave.
        int bossHealthLeft;
        // A boss that is a swarm has just lost a leader.
        bool apart;
        // What the beak of a boss that honks is doing.
        HonkPhase honk;
        int points;
        bool resting;

        public int WaveNumber => wave.Wave;
        public WaveEnded LastWave { get; private set; }
        /// <summary>New achievements since the level began.</summary>
        public IReadOnlyList<string> Earned => earned;
        /// <summary>New stars since the level began, without the one for passing. They only come at the end.</summary>
        public IReadOnlyList<Star> Stars => stars;
        public event Action Changed;

        public TvScoreboard(Hunt hunt, GameContent content)
        {
            (this.hunt, this.content) = (hunt, content);
            var events = hunt.Events;
            events.Subscribe<LevelStarted>(OnLevel);
            events.Subscribe<WaveStarted>(OnWave);
            events.Subscribe<DuckHit>(OnHit);
            events.Subscribe<SwarmBroke>(_ => SwarmIs(true));
            events.Subscribe<SwarmFormed>(_ => SwarmIs(false));
            events.Subscribe<BossHonk>(OnHonk);
            events.Subscribe<DuckKilled>(OnKill);
            events.Subscribe<BossDrivenOff>(OnDrivenOff);
            events.Subscribe<WaveEnded>(OnWaveEnded);
            // Shown in the next rest. A new line in the middle of a wave would only take your eyes off the ducks.
            events.Subscribe<AchievementEarned>(e => earned.Add(e.Achievement));
            events.Subscribe<StarEarned>(e => stars.Add(e.Star));
        }

        public TvPage Page()
        {
            var page = new TvPage { Title = content.Level(level).name, Nightmare = content.Level(level).IsNightmare, Corner = $"Wave {wave.Wave} of {wave.WaveCount}" };
            var total = $"{points:N0} points";
            if (resting)
            {
                // Nothing comes after the last wave, and the TV asks for this page once before it shows the result.
                var boss = content.Level(level).waves.ElementAtOrDefault(wave.Wave)?.boss;
                var aim = TvRecords.Line(hunt.Shots.Wave, ducks: false);
                page.Footer = TvRecords.News(content, earned);
                page.Headline = string.IsNullOrEmpty(boss) ? $"Wave {wave.Wave} passed" : boss == LastWave.Boss ? "Boss again!" : "Boss!";
                page.Detail = (LastWave.Boss != null ? "It got away, and it is angry now" : LastWave.PerfectBonus > 0 ? $"Perfect! +{LastWave.PerfectBonus:N0}" : $"{LastWave.Killed} of {LastWave.DuckCount} ducks")
                    + (aim != "" ? $"\n{aim}" : "") + $"\n{total}, get ready for wave {wave.Wave + 1}";
                return page;
            }

            if (wave.Boss != null)
            {
                var health = content.Duck(wave.Boss).health;
                // Hundreds of birds twice do not fit on the screen.
                page.Headline = content.Duck(wave.Boss).IsSwarm ? $"{bossHealthLeft}" : $"{health - bossHealthLeft} / {health}";
                page.HugeHeadline = true;
                page.Detail = (bossHealthLeft > 0 ? WhatToHit() : "You got it!") + $"\n{total}";
                return page;
            }

            var missing = wave.PassMark - killed;
            page.Headline = $"{killed} / {wave.PassMark}";
            page.HugeHeadline = true;
            var bossWave = Array.FindIndex(content.Level(level).waves, wave.Wave, w => w.HasBoss) + 1;
            page.Detail = (missing > 0 ? $"{missing} more to pass" : "Passed! Keep going") + $"\n{total}" + (bossWave > 0 ? $", boss in wave {bossWave}" : "");
            return page;
        }

        string WhatToHit()
        {
            var boss = content.Duck(wave.Boss);
            if (boss.Honks) return honk == HonkPhase.Honk ? "Now! Into the beak!" : honk == HonkPhase.Breath ? "Get ready..." : "Wait for the honk";
            return !boss.IsSwarm ? "Hit the targets on it!" : "birds left\n" + (apart ? "Now shoot into the flock!" : "Shoot a glowing leader!");
        }

        void OnHonk(BossHonk now)
        {
            honk = now.Phase;
            Changed?.Invoke();
        }

        void SwarmIs(bool brokenApart)
        {
            apart = brokenApart;
            Changed?.Invoke();
        }

        void OnLevel(LevelStarted started)
        {
            (level, points) = (started.Level, 0);
            earned.Clear();
            stars.Clear();
        }

        void OnWave(WaveStarted started)
        {
            (wave, killed, resting, honk) = (started, 0, false, HonkPhase.Quiet);
            if (started.Boss != null) bossHealthLeft = content.Duck(started.Boss).health;
            Changed?.Invoke();
        }

        void OnHit(DuckHit hit)
        {
            if (hit.DuckType != wave.Boss) return;
            bossHealthLeft = hit.HealthLeft;
            Changed?.Invoke();
        }

        void OnDrivenOff(BossDrivenOff off)
        {
            points += off.Points;
            Changed?.Invoke();
        }

        void OnKill(DuckKilled kill)
        {
            if (kill.Counts) killed++;
            points += kill.Points;
            Changed?.Invoke();
        }

        void OnWaveEnded(WaveEnded ended)
        {
            LastWave = ended;
            points += ended.PerfectBonus;
            resting = true;
            Changed?.Invoke();
        }
    }
}
