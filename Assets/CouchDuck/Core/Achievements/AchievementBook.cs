using System;
using System.Collections.Generic;
using System.Linq;

namespace CouchDuck.Core.Achievements
{
    /// <summary>How far each achievement is, by its id. Shared by everyone on the couch, like the bank. Only Core changes it, anyone may read it.</summary>
    public sealed class AchievementBook
    {
        readonly Dictionary<string, int> progress = new Dictionary<string, int>();
        // Kept apart from the progress, so nobody loses one when a later version of the game asks for more.
        readonly HashSet<string> earned = new HashSet<string>();

        internal AchievementBook(SavedAchievement[] saved)
        {
            foreach (var s in saved ?? Array.Empty<SavedAchievement>())
            {
                progress[s.id ?? ""] = Math.Max(0, s.progress);
                if (s.earned) earned.Add(s.id ?? "");
            }
        }

        public bool Has(string id) => earned.Contains(id);

        public int Progress(string id) => progress.TryGetValue(id, out var done) ? done : 0;

        internal void Set(string id, int done) => progress[id] = done;

        /// <summary>False if it was already there.</summary>
        internal bool Earn(string id) => earned.Add(id);

        internal SavedAchievement[] ToSave() => progress.Keys.Union(earned).OrderBy(id => id, StringComparer.Ordinal)
            .Select(id => new SavedAchievement { id = id, progress = Progress(id), earned = Has(id) }).ToArray();
    }

    /// <summary>One achievement in the save file. Field names are the JSON names.</summary>
    [Serializable]
    public sealed class SavedAchievement
    {
        public string id;
        public int progress;
        public bool earned;
    }
}
