using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core.Achievements;
using CouchDuck.Core.Critters;
using CouchDuck.Core.Ducks;
using CouchDuck.Core.Economy;
using CouchDuck.Core.Voice;
using CouchDuck.Core.Waves;
using CouchDuck.Core.Weapons;

namespace CouchDuck.Core.Content
{
    /// <summary>Everything loaded from the JSON files, looked up by id.</summary>
    public sealed class GameContent
    {
        public IReadOnlyList<WeaponDef> Weapons { get; }
        public IReadOnlyList<DuckDef> Ducks { get; }
        /// <summary>The ordinary ones, in the order you play them.</summary>
        public IReadOnlyList<LevelDef> Levels { get; }
        /// <summary>The harder versions, in the same order.</summary>
        public IReadOnlyList<LevelDef> Nightmares { get; }
        public IEnumerable<LevelDef> AllLevels => Levels.Concat(Nightmares);
        public ScoringDef Scoring { get; }
        public IReadOnlyList<ItemDef> Shop { get; }
        public ControlsDef Controls { get; }
        public IReadOnlyList<UpgradeDef> Upgrades { get; }
        public IReadOnlyList<SpecialDef> Specials { get; }
        public IReadOnlyList<LookDef> Looks { get; }
        public WildlifeDef Wildlife { get; }
        public IReadOnlyList<AchievementDef> Achievements { get; }
        public VoiceDef Voice { get; }

        public GameContent(WeaponDef[] weapons, DuckDef[] ducks, LevelDef[] levels, ScoringDef scoring, ItemDef[] shop,
            ControlsDef controls, UpgradeDef[] upgrades, SpecialDef[] specials, LookDef[] looks,
            WildlifeDef wildlife = null, AchievementDef[] achievements = null, VoiceDef voice = null, LevelDef[] nightmares = null)
        {
            Weapons = weapons ?? Array.Empty<WeaponDef>();
            Ducks = ducks ?? Array.Empty<DuckDef>();
            Levels = levels ?? Array.Empty<LevelDef>();
            Scoring = scoring ?? new ScoringDef();
            Shop = shop ?? Array.Empty<ItemDef>();
            Controls = controls ?? new ControlsDef();
            Upgrades = upgrades ?? Array.Empty<UpgradeDef>();
            Specials = specials ?? Array.Empty<SpecialDef>();
            Looks = looks ?? Array.Empty<LookDef>();
            Wildlife = wildlife ?? new WildlifeDef();
            Achievements = achievements ?? Array.Empty<AchievementDef>();
            Voice = voice ?? new VoiceDef();
            Nightmares = nightmares ?? Array.Empty<LevelDef>();
        }

        public WeaponDef Weapon(string id) => Find(Weapons, w => w.id, id, "weapon");
        public DuckDef Duck(string id) => Find(Ducks, d => d.id, id, "duck");
        public LevelDef Level(string id) => Find(AllLevels, l => l.id, id, "level");
        public ItemDef Item(string id) => Find(Shop, i => i.id, id, "shop item");
        public LookDef Look(string id) => Find(Looks, l => l.id, id, "look");
        public CritterDef Critter(string id) => Find(Wildlife.critters, c => c.id, id, "critter");
        public AchievementDef Achievement(string id) => Find(Achievements, a => a.id, id, "achievement");
        public UpgradeDef Upgrade(string weapon, string track) => Find(Upgrades, u => $"{u.weapon} {u.track}", $"{weapon} {track}", "upgrade");
        /// <summary>The special of this weapon, or null if there is none.</summary>
        public SpecialDef Special(string weapon) => Specials.FirstOrDefault(s => s.weapon == weapon);

        static T Find<T>(IEnumerable<T> all, Func<T, string> idOf, string id, string kind) where T : class =>
            all.FirstOrDefault(item => idOf(item) == id) ?? throw new KeyNotFoundException($"There is no {kind} called '{id}'");
    }
}
