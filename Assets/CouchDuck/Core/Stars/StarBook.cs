using System;
using System.Collections.Generic;
using System.Linq;

namespace CouchDuck.Core.Stars
{
    public enum Star { Passed, Aim, Challenge }

    /// <summary>Which stars everyone on the couch has, for each level. Only Core changes it, anyone may read it.</summary>
    public sealed class StarBook
    {
        readonly HashSet<(string level, Star star)> earned = new HashSet<(string, Star)>();
        // The first star is the same thing as passing the level, so it is not kept twice.
        readonly Func<string, bool> passed;

        internal StarBook(SavedStars[] saved, Func<string, bool> passed)
        {
            this.passed = passed;
            foreach (var s in saved ?? Array.Empty<SavedStars>())
            {
                if (s.aim) earned.Add((s.level ?? "", Star.Aim));
                if (s.challenge) earned.Add((s.level ?? "", Star.Challenge));
            }
        }

        public bool Has(string level, Star star) => star == Star.Passed ? passed(level) : earned.Contains((level, star));

        /// <summary>False if it was already there.</summary>
        internal bool Earn(string level, Star star) => earned.Add((level, star));

        internal SavedStars[] ToSave() => earned.Select(e => e.level).Distinct().OrderBy(level => level, StringComparer.Ordinal)
            .Select(level => new SavedStars { level = level, aim = Has(level, Star.Aim), challenge = Has(level, Star.Challenge) }).ToArray();
    }

    /// <summary>The stars of one level in the save file, without the one for passing. Field names are the JSON names.</summary>
    [Serializable]
    public sealed class SavedStars
    {
        public string level;
        public bool aim;
        public bool challenge;
    }
}
