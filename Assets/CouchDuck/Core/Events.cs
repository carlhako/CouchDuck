namespace CouchDuck.Core
{
    // Everything Core announces. Weapon and Duck are the numbers Hunt handed out. The Type fields are content ids.

    public readonly struct ShotFired
    {
        public readonly PlayerId Player;
        public readonly int Weapon;
        public readonly string WeaponType;
        public ShotFired(PlayerId player, int weapon, string weaponType) =>
            (Player, Weapon, WeaponType) = (player, weapon, weaponType);
    }

    /// <summary>The trigger was pulled on an empty magazine.</summary>
    public readonly struct DryFired
    {
        public readonly PlayerId Player;
        public readonly int Weapon;
        public readonly string WeaponType;
        public DryFired(PlayerId player, int weapon, string weaponType) =>
            (Player, Weapon, WeaponType) = (player, weapon, weaponType);
    }

    public readonly struct WeaponReloaded
    {
        public readonly PlayerId Player;
        public readonly int Weapon;
        public readonly string WeaponType;
        public WeaponReloaded(PlayerId player, int weapon, string weaponType) =>
            (Player, Weapon, WeaponType) = (player, weapon, weaponType);
    }

    /// <summary>A reload was tried, but every round for this wave is used up or already in the magazine.</summary>
    public readonly struct OutOfAmmo
    {
        public readonly PlayerId Player;
        public readonly int Weapon;
        public readonly string WeaponType;
        public OutOfAmmo(PlayerId player, int weapon, string weaponType) =>
            (Player, Weapon, WeaponType) = (player, weapon, weaponType);
    }

    public readonly struct DuckSpawned
    {
        public readonly int Duck;
        public readonly string DuckType;
        /// <summary>Feeds the flight path, so the same wave seed always gives the same flights.</summary>
        public readonly int PathSeed;
        /// <summary>Metres per second, after the wave has sped it up or slowed it down.</summary>
        public readonly float Speed;
        public DuckSpawned(int duck, string duckType, int pathSeed, float speed) =>
            (Duck, DuckType, PathSeed, Speed) = (duck, duckType, pathSeed, speed);
    }

    public readonly struct DuckHit
    {
        public readonly PlayerId Player;
        public readonly int Weapon;
        public readonly int Duck;
        public readonly string DuckType;
        public readonly int HealthLeft;
        public DuckHit(PlayerId player, int weapon, int duck, string duckType, int healthLeft) =>
            (Player, Weapon, Duck, DuckType, HealthLeft) = (player, weapon, duck, duckType, healthLeft);
    }

    /// <summary>Always follows the DuckHit that caused it.</summary>
    public readonly struct DuckKilled
    {
        public readonly PlayerId Player;
        public readonly int Weapon;
        public readonly int Duck;
        public readonly string DuckType;
        public DuckKilled(PlayerId player, int weapon, int duck, string duckType) =>
            (Player, Weapon, Duck, DuckType) = (player, weapon, duck, duckType);
    }

    public readonly struct DuckEscaped
    {
        public readonly int Duck;
        public readonly string DuckType;
        public DuckEscaped(int duck, string duckType) => (Duck, DuckType) = (duck, duckType);
    }

    public readonly struct WaveStarted
    {
        public readonly int DuckCount;
        public readonly int PassMark;
        public WaveStarted(int duckCount, int passMark) => (DuckCount, PassMark) = (duckCount, passMark);
    }

    public readonly struct WaveEnded
    {
        public readonly int Killed;
        public readonly int DuckCount;
        public readonly int PassMark;
        public bool Passed => Killed >= PassMark;
        public WaveEnded(int killed, int duckCount, int passMark) =>
            (Killed, DuckCount, PassMark) = (killed, duckCount, passMark);
    }
}
