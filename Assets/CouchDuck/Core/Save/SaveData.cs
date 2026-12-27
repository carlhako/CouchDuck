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
    }
}
