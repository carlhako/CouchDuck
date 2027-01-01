using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core.Achievements;
using CouchDuck.Core.Economy;
using CouchDuck.Core.Stars;
using CouchDuck.Core.Stats;

namespace CouchDuck.Core.Save
{
    /// <summary>Everything that outlives a level. Only Hunt changes it, anyone may read it.</summary>
    public sealed class Progress
    {
        readonly HashSet<string> passedLevels;
        readonly HashSet<string> ownedItems;
        readonly HashSet<string> specials;
        readonly Dictionary<(string weapon, string track), int> upgrades = new Dictionary<(string, string), int>();

        /// <summary>Points in the bank, ready to spend.</summary>
        public int Points { get; private set; }
        /// <summary>What you take into the next level.</summary>
        public Loadout Couch { get; } = new Loadout();
        /// <summary>How well everyone shot, with every kind of gun.</summary>
        public ShotStats Shots { get; }
        public AchievementBook Achievements { get; }
        public StarBook Stars { get; }

        internal Progress(SaveData save)
        {
            Points = save.points;
            passedLevels = new HashSet<string>(save.passedLevels ?? Array.Empty<string>());
            ownedItems = new HashSet<string>(save.ownedItems ?? Array.Empty<string>());
            specials = new HashSet<string>(save.specials ?? Array.Empty<string>());
            Shots = new ShotStats(save.shots);
            Achievements = new AchievementBook(save.achievements);
            Stars = new StarBook(save.stars, HasPassed);
            foreach (var saved in save.upgrades ?? Array.Empty<SavedUpgrade>())
                upgrades[(saved.weapon ?? "", saved.track ?? "")] = Math.Max(0, saved.steps);
        }

        public bool HasPassed(string level) => passedLevels.Contains(level);

        /// <summary>Only counts what was paid for. Ask Hunt.Owns, which knows the free items too.</summary>
        internal bool HasBought(string item) => ownedItems.Contains(item);

        /// <summary>True if that was the first time.</summary>
        internal bool PassLevel(string level, int points)
        {
            Points += points;
            return passedLevels.Add(level);
        }

        internal void Earn(int points) => Points += points;

        internal void Buy(string item, int price)
        {
            ownedItems.Add(item);
            Points -= price;
        }

        /// <summary>As bought. Ask Hunt.Upgrades, which knows how many there are.</summary>
        internal int UpgradeSteps(string weapon, string track) => upgrades.TryGetValue((weapon, track), out var steps) ? steps : 0;

        internal void Upgrade(string weapon, string track, int steps, int price)
        {
            upgrades[(weapon, track)] = steps;
            Points -= price;
        }

        internal bool HasSpecial(string weapon) => specials.Contains(weapon);

        /// <summary>False if it was already unlocked.</summary>
        internal bool UnlockSpecial(string weapon) => specials.Add(weapon);

        public SaveData ToSave() => new SaveData
        {
            points = Points, passedLevels = Sorted(passedLevels), ownedItems = Sorted(ownedItems), couch = Couch.ToSave(),
            upgrades = upgrades.OrderBy(u => u.Key.weapon, StringComparer.Ordinal).ThenBy(u => u.Key.track, StringComparer.Ordinal)
                .Select(u => new SavedUpgrade { weapon = u.Key.weapon, track = u.Key.track, steps = u.Value }).ToArray(),
            specials = Sorted(specials), shots = Shots.ToSave(), achievements = Achievements.ToSave(), stars = Stars.ToSave(),
        };

        static string[] Sorted(IEnumerable<string> ids) => ids.OrderBy(id => id, StringComparer.Ordinal).ToArray();
    }
}
