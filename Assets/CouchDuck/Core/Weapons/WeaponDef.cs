using System;

namespace CouchDuck.Core.Weapons
{
    /// <summary>One entry in weapons.json. Field names are the JSON names.</summary>
    [Serializable]
    public sealed class WeaponDef
    {
        public string id;
        public int damage;
        public int magazine;
        /// <summary>Every round for the wave, including the ones already in the magazine.</summary>
        public int ammoPerWave;
        public float shotsPerSecond;
        /// <summary>How far the muzzle jumps. Only for show, it never moves the aim.</summary>
        public float kickDegrees;
        /// <summary>Controller vibration per shot, from 0 to 1.</summary>
        public float vibration;
    }
}
