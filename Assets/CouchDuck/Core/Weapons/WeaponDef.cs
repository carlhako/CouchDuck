using System;

namespace CouchDuck.Core.Weapons
{
    /// <summary>One entry in weapons.json. Field names are the JSON names.</summary>
    [Serializable]
    public sealed class WeaponDef
    {
        public static readonly string[] Kills = { "drop", "burst" };

        public string id;
        /// <summary>Taken from a duck by each bullet or pellet that reaches it.</summary>
        public int damage;
        /// <summary>How many fly out per shot. 1 for anything but a shotgun.</summary>
        public int pellets;
        /// <summary>The widest a pellet strays from where you aim. The first one always flies straight.</summary>
        public float spreadDegrees;
        public int magazine;
        /// <summary>Every round for the wave, including the ones already in the magazine.</summary>
        public int ammoPerWave;
        public float shotsPerSecond;
        /// <summary>Has to be pumped by hand after every shot.</summary>
        public bool pump;
        /// <summary>Keeps firing for as long as the trigger is held.</summary>
        public bool automatic;
        /// <summary>The farthest the barrel climbs and wanders when you keep firing with one hand. Bullets go where it points. A second hand stops it.</summary>
        public float wildDegrees;
        /// <summary>How far a heavy gun drifts around when you hold it with one hand, firing or not. A second hand stops it.</summary>
        public float swayDegrees;
        /// <summary>The bullet flies on through every duck in its way.</summary>
        public bool piercing;
        /// <summary>How many times bigger things look through its scope. 0 for a gun without one.</summary>
        public float zoom;
        /// <summary>Metres on top of aimHelpRadius in controls.json, so this gun forgives more. Upgrades raise it.</summary>
        public float aimHelpExtra;
        /// <summary>How far the muzzle jumps. Only for show, it never moves the aim.</summary>
        public float kickDegrees;
        /// <summary>Controller vibration per shot, from 0 to 1.</summary>
        public float vibration;
        /// <summary>What its last hit does to a duck. drop: it tumbles out of the sky. burst: it blows up into feathers.</summary>
        public string kill;

        internal WeaponDef Copy() => (WeaponDef)MemberwiseClone();
    }
}
