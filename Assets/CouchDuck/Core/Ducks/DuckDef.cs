using System;

namespace CouchDuck.Core.Ducks
{
    /// <summary>One entry in ducks.json. Field names are the JSON names.</summary>
    [Serializable]
    public sealed class DuckDef
    {
        public string id;
        public int health;
        public FlightDef flight;
    }
}
