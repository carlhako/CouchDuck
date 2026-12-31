using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core.Content;
using CouchDuck.Core.Save;
using CouchDuck.Core.Stats;

namespace CouchDuck.Core.Achievements
{
    /// <summary>Watches the game and hands out achievements. Knows how to count every kind in AchievementDef, and nothing about a single one of them.</summary>
    sealed class Referee
    {
        readonly GameContent content;
        readonly Progress progress;
        readonly EventBus events;
        // Ducks killed since the last shot of each player, all by the gun that fired it.
        readonly Dictionary<PlayerId, (int weapon, int ducks)> lastShots = new Dictionary<PlayerId, (int, int)>();

        public Referee(GameContent content, Progress progress, ShotCounter shots, EventBus events)
        {
            this.content = content;
            this.progress = progress;
            this.events = events;

            events.Subscribe<ShotFired>(shot => lastShots[shot.Player] = (shot.Weapon, 0));
            events.Subscribe<ShotLanded>(shot => Best(AchievementDef.InARow, shot.InARow));
            events.Subscribe<DuckKilled>(kill =>
            {
                Add(AchievementDef.Kills, a => Fits(a.weapon, kill.WeaponType) && Fits(a.duck, kill.DuckType));
                if (kill.Headshot) Add(AchievementDef.Headshots);
                if (!lastShots.TryGetValue(kill.Player, out var last) || last.weapon != kill.Weapon) return;
                lastShots[kill.Player] = (last.weapon, last.ducks + 1);
                Best(AchievementDef.OneShot, last.ducks + 1);
            });
            events.Subscribe<DuckBlownUp>(_ => Add(AchievementDef.BlownUp));
            events.Subscribe<CritterKilled>(_ => Add(AchievementDef.Critters));
            events.Subscribe<WaveEnded>(wave =>
            {
                if (wave.PerfectBonus > 0) Add(AchievementDef.Perfect);
            });
            events.Subscribe<LevelEnded>(level =>
            {
                if (!level.Passed) return;
                foreach (var player in shots.Level.Players) Best(AchievementDef.Accuracy, shots.Level.Total(player).Percent);
                LookAtWhatYouHave();
            });
            events.Subscribe<ItemBought>(_ => LookAtWhatYouHave());
            events.Subscribe<SpecialUnlocked>(_ => LookAtWhatYouHave());
            // For whatever was done before the game had achievements.
            LookAtWhatYouHave();
        }

        void LookAtWhatYouHave()
        {
            Best(AchievementDef.Levels, content.Levels.Count(l => progress.HasPassed(l.id)));
            Best(AchievementDef.Guns, content.Shop.Count(i => i.price == 0 || progress.HasBought(i.id)));
            Best(AchievementDef.Specials, content.Specials.Count(s => progress.HasSpecial(s.weapon)));
        }

        static bool Fits(string wanted, string got) => string.IsNullOrEmpty(wanted) || wanted == got;

        void Add(string kind, Func<AchievementDef, bool> fits = null)
        {
            foreach (var a in content.Achievements)
                if (a.kind == kind && (fits == null || fits(a))) Set(a, progress.Achievements.Progress(a.id) + 1);
        }

        void Best(string kind, int value)
        {
            foreach (var a in content.Achievements)
                if (a.kind == kind && value > progress.Achievements.Progress(a.id)) Set(a, value);
        }

        void Set(AchievementDef a, int done)
        {
            progress.Achievements.Set(a.id, done);
            if (done >= a.goal && progress.Achievements.Earn(a.id)) events.Publish(new AchievementEarned(a.id));
        }
    }
}
