using System;

namespace CouchDuck.Core.Economy
{
    /// <summary>scoring.json: how kills turn into points. Field names are the JSON names.</summary>
    [Serializable]
    public sealed class ScoringDef
    {
        /// <summary>The longest gap between two kills that still keeps the combo going.</summary>
        public float comboSeconds;
        /// <summary>The highest number a duck's points are multiplied by.</summary>
        public int comboMax;
        /// <summary>Points for hitting every duck in a wave. The combo does not multiply it.</summary>
        public int perfectBonus;
        /// <summary>What a duck pays on top when the hit that killed it was in the head. The combo multiplies it too.</summary>
        public int headshotBonus;
    }
}
