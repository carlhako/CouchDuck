using System;
using CouchDuck.Core.Achievements;
using CouchDuck.Core.Content;
using CouchDuck.Core.Critters;
using CouchDuck.Core.Ducks;
using CouchDuck.Core.Economy;
using CouchDuck.Core.Voice;
using CouchDuck.Core.Waves;
using CouchDuck.Core.Weapons;
using UnityEngine;

namespace CouchDuck.Game.Boot
{
    /// <summary>Turns the text of the Content JSON files into something Core can use.</summary>
    public static class ContentReader
    {
        [Serializable] sealed class WeaponFile { public WeaponDef[] weapons; }
        [Serializable] sealed class DuckFile { public DuckDef[] ducks; }
        [Serializable] sealed class LevelFile { public LevelDef[] levels; public LevelDef[] nightmares; }
        [Serializable] sealed class ShopFile { public ItemDef[] shop; }
        [Serializable] sealed class UpgradeFile { public UpgradeDef[] upgrades; }
        [Serializable] sealed class SpecialFile { public SpecialDef[] specials; }
        [Serializable] sealed class LookFile { public LookDef[] looks; }
        [Serializable] sealed class AchievementFile { public AchievementDef[] achievements; }

        public static GameContent Read(string weaponsJson, string ducksJson, string levelsJson, string scoringJson,
            string shopJson, string controlsJson, string upgradesJson, string specialsJson, string looksJson,
            string crittersJson, string achievementsJson, string voiceJson)
        {
            var levels = JsonUtility.FromJson<LevelFile>(levelsJson);
            return new GameContent(
                JsonUtility.FromJson<WeaponFile>(weaponsJson).weapons,
                JsonUtility.FromJson<DuckFile>(ducksJson).ducks,
                levels.levels,
                JsonUtility.FromJson<ScoringDef>(scoringJson),
                JsonUtility.FromJson<ShopFile>(shopJson).shop,
                JsonUtility.FromJson<ControlsDef>(controlsJson),
                JsonUtility.FromJson<UpgradeFile>(upgradesJson).upgrades,
                JsonUtility.FromJson<SpecialFile>(specialsJson).specials,
                JsonUtility.FromJson<LookFile>(looksJson).looks,
                JsonUtility.FromJson<WildlifeDef>(crittersJson),
                JsonUtility.FromJson<AchievementFile>(achievementsJson).achievements,
                JsonUtility.FromJson<VoiceDef>(voiceJson),
                levels.nightmares);
        }
    }
}
