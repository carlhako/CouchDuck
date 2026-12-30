using System;
using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;

namespace CouchDuck.Game.Tv
{
    /// <summary>Follows the level and writes the page you see while shooting. Lives exactly as long as its Hunt.</summary>
    public sealed class TvScoreboard
    {
        readonly GameContent content;
        string level = "";
        WaveStarted wave;
        int killed;
        // Of the boss, if there is one in this wave.
        int bossHealthLeft;
        int points;
        bool resting;

        public int WaveNumber => wave.Wave;
        public WaveEnded LastWave { get; private set; }
        public event Action Changed;

        public TvScoreboard(EventBus events, GameContent content)
        {
            this.content = content;
            events.Subscribe<LevelStarted>(OnLevel);
            events.Subscribe<WaveStarted>(OnWave);
            events.Subscribe<DuckHit>(OnHit);
            events.Subscribe<DuckKilled>(OnKill);
            events.Subscribe<BossDrivenOff>(OnDrivenOff);
            events.Subscribe<WaveEnded>(OnWaveEnded);
        }

        public TvPage Page()
        {
            var page = new TvPage { Title = content.Level(level).name, Corner = $"Wave {wave.Wave} of {wave.WaveCount}" };
            var total = $"{points:N0} points";
            if (resting)
            {
                // Nothing comes after the last wave, and the TV asks for this page once before it shows the result.
                var boss = content.Level(level).waves.ElementAtOrDefault(wave.Wave)?.boss;
                page.Headline = string.IsNullOrEmpty(boss) ? $"Wave {wave.Wave} passed" : boss == LastWave.Boss ? "Boss again!" : "Boss!";
                page.Detail = (LastWave.Boss != null ? "It got away, and it is angry now" : LastWave.PerfectBonus > 0 ? $"Perfect! +{LastWave.PerfectBonus:N0}" : $"{LastWave.Killed} of {LastWave.DuckCount} ducks")
                    + $"\n{total}, get ready for wave {wave.Wave + 1}";
                return page;
            }

            if (wave.Boss != null)
            {
                var health = content.Duck(wave.Boss).health;
                page.Headline = $"{health - bossHealthLeft} / {health}";
                page.HugeHeadline = true;
                page.Detail = (bossHealthLeft > 0 ? "Hit the targets on it!" : "You got it!") + $"\n{total}";
                return page;
            }

            var missing = wave.PassMark - killed;
            page.Headline = $"{killed} / {wave.PassMark}";
            page.HugeHeadline = true;
            var bossWave = Array.FindIndex(content.Level(level).waves, wave.Wave, w => w.HasBoss) + 1;
            page.Detail = (missing > 0 ? $"{missing} more to pass" : "Passed! Keep going") + $"\n{total}" + (bossWave > 0 ? $", boss in wave {bossWave}" : "");
            return page;
        }

        void OnLevel(LevelStarted started) => (level, points) = (started.Level, 0);

        void OnWave(WaveStarted started)
        {
            (wave, killed, resting) = (started, 0, false);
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
