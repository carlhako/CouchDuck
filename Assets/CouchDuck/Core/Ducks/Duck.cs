using System;

namespace CouchDuck.Core.Ducks
{
    /// <summary>One duck in the air.</summary>
    sealed class Duck
    {
        public int Id { get; }
        public DuckDef Def { get; }
        public string Type => Def.id;
        public int Health { get; private set; }
        public bool Dead => Health == 0;

        public Duck(int id, DuckDef def)
        {
            Id = id;
            Def = def;
            Health = def.health;
        }

        public void Hurt(int damage) => Health = Math.Max(0, Health - damage);
    }
}
