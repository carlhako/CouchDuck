using System;

namespace CouchDuck.Core.Ducks
{
    /// <summary>One entry in ducks.json. Field names are the JSON names.</summary>
    [Serializable]
    public sealed class DuckDef
    {
        public string id;
        public int health;
        /// <summary>What it pays before the combo.</summary>
        public int points;
        /// <summary>It wears something hard. A shot in the head clangs and is an ordinary hit, never a headshot.</summary>
        public bool hardHead;
        public FlightDef flight;
    }
}
