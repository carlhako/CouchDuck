using System;
using System.Collections.Generic;
using System.Linq;

namespace CouchDuck.Core.Save
{
    /// <summary>Everything that outlives a level. Only Hunt changes it, anyone may read it.</summary>
    public sealed class Progress
    {
        readonly HashSet<string> passedLevels;

        /// <summary>Points in the bank, ready to spend.</summary>
        public int Points { get; private set; }

        internal Progress(SaveData save)
        {
            Points = save.points;
            passedLevels = new HashSet<string>(save.passedLevels ?? Array.Empty<string>());
        }

        public bool HasPassed(string level) => passedLevels.Contains(level);

        internal void PassLevel(string level, int points)
        {
            passedLevels.Add(level);
            Points += points;
        }

        public SaveData ToSave() => new SaveData { points = Points, passedLevels = passedLevels.OrderBy(id => id, StringComparer.Ordinal).ToArray() };
    }
}
