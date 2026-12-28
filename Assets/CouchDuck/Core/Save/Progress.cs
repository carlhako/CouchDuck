using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core.Economy;

namespace CouchDuck.Core.Save
{
    /// <summary>Everything that outlives a level. Only Hunt changes it, anyone may read it.</summary>
    public sealed class Progress
    {
        readonly HashSet<string> passedLevels;
        readonly HashSet<string> ownedItems;

        /// <summary>Points in the bank, ready to spend.</summary>
        public int Points { get; private set; }
        /// <summary>What you take into the next level.</summary>
        public Loadout Couch { get; } = new Loadout();

        internal Progress(SaveData save)
        {
            Points = save.points;
            passedLevels = new HashSet<string>(save.passedLevels ?? Array.Empty<string>());
            ownedItems = new HashSet<string>(save.ownedItems ?? Array.Empty<string>());
        }

        public bool HasPassed(string level) => passedLevels.Contains(level);

        /// <summary>Only counts what was paid for. Ask Hunt.Owns, which knows the free items too.</summary>
        internal bool HasBought(string item) => ownedItems.Contains(item);

        internal void PassLevel(string level, int points)
        {
            passedLevels.Add(level);
            Points += points;
        }

        internal void Buy(string item, int price)
        {
            ownedItems.Add(item);
            Points -= price;
        }

        public SaveData ToSave() => new SaveData
        {
            points = Points, passedLevels = Sorted(passedLevels), ownedItems = Sorted(ownedItems), couch = Couch.ToSave(),
        };

        static string[] Sorted(IEnumerable<string> ids) => ids.OrderBy(id => id, StringComparer.Ordinal).ToArray();
    }
}
