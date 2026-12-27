using System;

namespace CouchDuck.Core.Ducks
{
    /// <summary>One duck in the air.</summary>
    sealed class Duck
    {
        public int Id { get; }
        public string Type { get; }
        public int Health { get; private set; }
        public bool Dead => Health == 0;

        public Duck(int id, DuckDef def)
        {
            Id = id;
            Type = def.id;
            Health = def.health;
        }

        public void Hurt(int damage) => Health = Math.Max(0, Health - damage);
    }
}
