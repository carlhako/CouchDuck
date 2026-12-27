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
        public FlightDef flight;
    }
}
