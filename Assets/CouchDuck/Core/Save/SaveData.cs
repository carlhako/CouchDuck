using System;
using CouchDuck.Core.Achievements;
using CouchDuck.Core.Stars;
using CouchDuck.Core.Stats;

namespace CouchDuck.Core.Save
{
    /// <summary>What the save file holds. Field names are the JSON names. Adding a field is safe, renaming one needs a new version.</summary>
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 1;

        public int version = CurrentVersion;
        public int points;
        public string[] passedLevels = Array.Empty<string>();
        public string[] ownedItems = Array.Empty<string>();
        /// <summary>One item per couch slot, in the order of ItemDef.Slots. An empty text is an empty slot.</summary>
        public string[] couch = Array.Empty<string>();
        public SavedUpgrade[] upgrades = Array.Empty<SavedUpgrade>();
        /// <summary>The weapons that unlocked theirs. They keep it, even if a later version of the game adds more upgrades.</summary>
        public string[] specials = Array.Empty<string>();
        /// <summary>Every shot since the game began to count them.</summary>
        public SavedShots[] shots = Array.Empty<SavedShots>();
        public SavedAchievement[] achievements = Array.Empty<SavedAchievement>();
        /// <summary>Only levels with a star for aim or for the challenge. The one for passing is in passedLevels.</summary>
        public SavedStars[] stars = Array.Empty<SavedStars>();
    }

    [Serializable]
    public sealed class SavedUpgrade
    {
        public string weapon;
        public string track;
        /// <summary>How many were bought.</summary>
        public int steps;
    }
}
