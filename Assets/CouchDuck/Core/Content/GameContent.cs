using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core.Ducks;
using CouchDuck.Core.Economy;
using CouchDuck.Core.Waves;
using CouchDuck.Core.Weapons;

namespace CouchDuck.Core.Content
{
    /// <summary>Everything loaded from the JSON files, looked up by id.</summary>
    public sealed class GameContent
    {
        public IReadOnlyList<WeaponDef> Weapons { get; }
        public IReadOnlyList<DuckDef> Ducks { get; }
        public IReadOnlyList<LevelDef> Levels { get; }
        public ScoringDef Scoring { get; }
        public ControlsDef Controls { get; }

        public GameContent(WeaponDef[] weapons, DuckDef[] ducks, LevelDef[] levels, ScoringDef scoring, ControlsDef controls)
        {
            Weapons = weapons ?? Array.Empty<WeaponDef>();
            Ducks = ducks ?? Array.Empty<DuckDef>();
            Levels = levels ?? Array.Empty<LevelDef>();
            Scoring = scoring ?? new ScoringDef();
            Controls = controls ?? new ControlsDef();
        }

        public WeaponDef Weapon(string id) => Find(Weapons, w => w.id, id, "weapon");
        public DuckDef Duck(string id) => Find(Ducks, d => d.id, id, "duck");
        public LevelDef Level(string id) => Find(Levels, l => l.id, id, "level");

        static T Find<T>(IEnumerable<T> all, Func<T, string> idOf, string id, string kind) where T : class =>
            all.FirstOrDefault(item => idOf(item) == id) ?? throw new KeyNotFoundException($"There is no {kind} called '{id}'");
    }
}
