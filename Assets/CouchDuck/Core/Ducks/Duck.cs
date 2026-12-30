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
        public int Health { get; private set; }
        public bool Dead => Health == 0;

        public Duck(int id, DuckDef def, bool bonus)
        {
            Id = id;
            Def = def;
            Bonus = bonus;
            Health = def.health;
        }

        public void Hurt(int damage) => Health = Math.Max(0, Health - damage);
    }
}
