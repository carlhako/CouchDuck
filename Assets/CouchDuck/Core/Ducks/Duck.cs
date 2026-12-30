using System;

namespace CouchDuck.Core.Ducks
{
    /// <summary>One duck in the air.</summary>
    sealed class Duck
    {
        public int Id { get; }
        public DuckDef Def { get; }
        public string Type => Def.id;
        /// <summary>Came on top of the ducks of the wave, so it does not count for the pass mark or a perfect wave.</summary>
        public bool Bonus { get; }
        /// <summary>For the pass mark. Next to a boss the others do not.</summary>
        public bool Counts { get; }
        /// <summary>How many seconds the wave had been going on when it came up.</summary>
        public double UpSince { get; }
        public int Health { get; private set; }
        public bool Dead => Health == 0;

        public Duck(int id, DuckDef def, bool bonus, bool counts, double upSince)
        {
            Id = id;
            Def = def;
            Bonus = bonus;
            Counts = counts;
            UpSince = upSince;
            Health = def.health;
        }

        public void Hurt(int damage) => Health = Math.Max(0, Health - damage);
    }
}
