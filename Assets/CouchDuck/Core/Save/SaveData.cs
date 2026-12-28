using System;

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
