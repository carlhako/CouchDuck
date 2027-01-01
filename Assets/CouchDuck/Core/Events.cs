using CouchDuck.Core.Stars;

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

    /// <summary>
    /// A shot reached something: a duck, a falling one, a little animal, or a boss it bounced off. Once per shot, whatever else it hits, and only during a wave.
    /// A shot is a miss if the next ShotFired of this player comes without one of these in between.
    /// </summary>
    public readonly struct ShotLanded
    {
        public readonly PlayerId Player;
        public readonly int Weapon;
        public readonly string WeaponType;
        /// <summary>How many shots of this player landed without a miss, this one included.</summary>
        public readonly int InARow;
        public ShotLanded(PlayerId player, int weapon, string weaponType, int inARow) =>
            (Player, Weapon, WeaponType, InARow) = (player, weapon, weaponType, inARow);
    }

    /// <summary>Another duck without a missed shot in between. Comes for every duck, also for those a special or an explosion took along, right before its DuckKilled.</summary>
    public readonly struct KillStreak
    {
        public readonly PlayerId Player;
        /// <summary>How many it are now, this one included.</summary>
        public readonly int Kills;
        public KillStreak(PlayerId player, int kills) => (Player, Kills) = (player, kills);
    }

    /// <summary>A hand took a gun from its slot. Not for a second hand on the foregrip.</summary>
    public readonly struct WeaponTaken
    {
        public readonly PlayerId Player;
        public readonly int Weapon;
        public readonly string WeaponType;
        public WeaponTaken(PlayerId player, int weapon, string weaponType) =>
            (Player, Weapon, WeaponType) = (player, weapon, weaponType);
    }

    /// <summary>The trigger was pulled on an empty magazine, or on a gun that still has to be pumped.</summary>
    public readonly struct DryFired
    {
        public readonly PlayerId Player;
        public readonly int Weapon;
        public readonly string WeaponType;
        public DryFired(PlayerId player, int weapon, string weaponType) =>
            (Player, Weapon, WeaponType) = (player, weapon, weaponType);
    }

    /// <summary>Nobody shot this egg in time, so it is gone and the gun is jammed. Also for a gun that nobody holds.</summary>
    public readonly struct WeaponSplatted
    {
        public readonly int Weapon;
        public readonly string WeaponType;
        /// <summary>The egg, which has a number like every duck.</summary>
        public readonly int Duck;
        public readonly string DuckType;
        public WeaponSplatted(int weapon, string weaponType, int duck, string duckType) =>
            (Weapon, WeaponType, Duck, DuckType) = (weapon, weaponType, duck, duckType);
    }

    /// <summary>The trigger was pulled on a gun that is jammed.</summary>
    public readonly struct WeaponStuck
    {
        public readonly PlayerId Player;
        public readonly int Weapon;
        public readonly string WeaponType;
        public WeaponStuck(PlayerId player, int weapon, string weaponType) =>
            (Player, Weapon, WeaponType) = (player, weapon, weaponType);
    }

    /// <summary>Somebody shook the egg off a gun, so it works again.</summary>
    public readonly struct WeaponCleaned
    {
        public readonly PlayerId Player;
        public readonly int Weapon;
        public readonly string WeaponType;
        public WeaponCleaned(PlayerId player, int weapon, string weaponType) =>
            (Player, Weapon, WeaponType) = (player, weapon, weaponType);
    }

    /// <summary>A thief took this gun off the couch. It is gone until WeaponReturned.</summary>
    public readonly struct WeaponStolen
    {
        public readonly int Weapon;
        public readonly string WeaponType;
        /// <summary>Who has it.</summary>
        public readonly int Duck;
        public readonly string DuckType;
        public WeaponStolen(int weapon, string weaponType, int duck, string duckType) =>
            (Weapon, WeaponType, Duck, DuckType) = (weapon, weaponType, duck, duckType);
    }

    /// <summary>A thief came for this gun, but somebody holds it, or it is the last one. The thief leaves with nothing.</summary>
    public readonly struct TheftFailed
    {
        public readonly int Weapon;
        public readonly string WeaponType;
        public readonly int Duck;
        public readonly string DuckType;
        public TheftFailed(int weapon, string weaponType, int duck, string duckType) =>
            (Weapon, WeaponType, Duck, DuckType) = (weapon, weaponType, duck, duckType);
    }

    /// <summary>A stolen gun is back in its slot, with the rounds that were in it.</summary>
    public readonly struct WeaponReturned
    {
        public readonly int Weapon;
        public readonly string WeaponType;
        /// <summary>The thief that was shot, or -1 if it got away and the wave is over.</summary>
        public readonly int Duck;
        public WeaponReturned(int weapon, string weaponType, int duck) => (Weapon, WeaponType, Duck) = (weapon, weaponType, duck);
    }

    /// <summary>Ready for the next shot, if there is a round left in it.</summary>
    public readonly struct WeaponPumped
    {
        public readonly PlayerId Player;
        public readonly int Weapon;
        public readonly string WeaponType;
        public WeaponPumped(PlayerId player, int weapon, string weaponType) =>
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
        /// <summary>The boss or egg it comes out of, or the duck that dropped it. -1 if it flies in by itself.</summary>
        public readonly int From;
        /// <summary>It does not fly its own way, but leads the swarm it comes out of.</summary>
        public readonly bool Leads;
        /// <summary>The gun that this egg was dropped at, or that this thief is after. -1 for everything that does not fly at a gun.</summary>
        public readonly int Target;
        public DuckSpawned(int duck, string duckType, int pathSeed, float speed, int from, bool leads, int target) =>
            (Duck, DuckType, PathSeed, Speed, From, Leads, Target) = (duck, duckType, pathSeed, speed, from, leads, target);
    }

    /// <summary>A swarm turns into this shape, also when it first comes up. Its new leaders follow.</summary>
    public readonly struct SwarmFormed
    {
        public readonly int Duck;
        public readonly string Shape;
        public SwarmFormed(int duck, string shape) => (Duck, Shape) = (duck, shape);
    }

    /// <summary>A swarm lost a leader and flies apart. Now is the time to shoot into it, until its next SwarmFormed.</summary>
    public readonly struct SwarmBroke
    {
        /// <summary>Who shot the leader.</summary>
        public readonly PlayerId Player;
        public readonly int Duck;
        /// <summary>At most. It closes up sooner if it loses a lot of birds.</summary>
        public readonly float Seconds;
        public SwarmBroke(PlayerId player, int duck, float seconds) => (Player, Duck, Seconds) = (player, duck, seconds);
    }

    /// <summary>What the beak of a boss that honks is doing. Only during the honk itself can a shot hurt it.</summary>
    public enum HonkPhase { Quiet, Breath, Honk }

    /// <summary>A boss that honks begins its next phase. It is quiet when it comes up, there is no event for that.</summary>
    public readonly struct BossHonk
    {
        public readonly int Duck;
        public readonly HonkPhase Phase;
        /// <summary>How long this phase lasts, unless enough shots end a honk early.</summary>
        public readonly float Seconds;
        public BossHonk(int duck, HonkPhase phase, float seconds) => (Duck, Phase, Seconds) = (duck, phase, seconds);
    }

    /// <summary>Nobody shot this egg in time, so it is gone. A DuckSpawned follows for every duck that was in it, and says it comes from this egg.</summary>
    public readonly struct EggHatched
    {
        public readonly int Duck;
        public readonly string DuckType;
        public EggHatched(int duck, string duckType) => (Duck, DuckType) = (duck, duckType);
    }

    /// <summary>A shot on a boss that did nothing at all: next to the targets of an airship, or into the feathers of one that honks.</summary>
    public readonly struct ShotBounced
    {
        public readonly PlayerId Player;
        public readonly int Weapon;
        public readonly int Duck;
        public readonly string DuckType;
        public ShotBounced(PlayerId player, int weapon, int duck, string duckType) =>
            (Player, Weapon, Duck, DuckType) = (player, weapon, duck, duckType);
    }

    public readonly struct DuckHit
    {
        public readonly PlayerId Player;
        public readonly int Weapon;
        public readonly int Duck;
        public readonly string DuckType;
        public readonly int HealthLeft;
        /// <summary>A bullet or pellet in the head. Never true for a special that spread to this duck.</summary>
        public readonly bool Head;
        /// <summary>It would have been in the head, but the duck wears something hard there. Then Head is false.</summary>
        public readonly bool Clang;
        public DuckHit(PlayerId player, int weapon, int duck, string duckType, int healthLeft, bool head, bool clang) =>
            (Player, Weapon, Duck, DuckType, HealthLeft, Head, Clang) = (player, weapon, duck, duckType, healthLeft, head, clang);
    }

    /// <summary>Always follows the DuckHit that caused it.</summary>
    public readonly struct DuckKilled
    {
        public readonly PlayerId Player;
        public readonly int Weapon;
        public readonly string WeaponType;
        public readonly int Duck;
        public readonly string DuckType;
        /// <summary>What this kill paid, headshot bonus and combo included.</summary>
        public readonly int Points;
        /// <summary>What the points were multiplied by. 1 is a kill on its own.</summary>
        public readonly int Combo;
        /// <summary>True: blown up in the air. False: it drops out of the sky in one piece.</summary>
        public readonly bool Burst;
        /// <summary>The hit that killed it was in the head. Always a burst too.</summary>
        public readonly bool Headshot;
        /// <summary>It came on top of the ducks of the wave. It pays, but does not count for the pass mark.</summary>
        public readonly bool Bonus;
        /// <summary>For the pass mark. False for the bonus duck, and for everything that comes along with a boss.</summary>
        public readonly bool Counts;
        public DuckKilled(PlayerId player, int weapon, string weaponType, int duck, string duckType, int points, int combo, bool burst, bool headshot, bool bonus, bool counts) =>
            (Player, Weapon, WeaponType, Duck, DuckType, Points, Combo, Burst, Headshot, Bonus, Counts) = (player, weapon, weaponType, duck, duckType, points, combo, burst, headshot, bonus, counts);
    }

    /// <summary>Comes instead of DuckKilled when the boss is beaten, but will be back in a later wave. It flees, and nothing can hit it any more.</summary>
    public readonly struct BossDrivenOff
    {
        public readonly PlayerId Player;
        public readonly int Weapon;
        public readonly int Duck;
        public readonly string DuckType;
        /// <summary>What it paid, combo included.</summary>
        public readonly int Points;
        public readonly int Combo;
        public BossDrivenOff(PlayerId player, int weapon, int duck, string duckType, int points, int combo) =>
            (Player, Weapon, Duck, DuckType, Points, Combo) = (player, weapon, duck, duckType, points, combo);
    }

    /// <summary>
    /// This kind of duck blows up when it dies. Follows its DuckKilled.
    /// Core does not know where ducks are, so whoever does answers with Hunt.BlastReached for each duck close enough.
    /// </summary>
    public readonly struct DuckExploded
    {
        /// <summary>Who shot it, or the first one of a chain. The ducks it takes along count for them.</summary>
        public readonly PlayerId Player;
        public readonly int Weapon;
        public readonly int Duck;
        public readonly string DuckType;
        /// <summary>In metres.</summary>
        public readonly float Reach;
        public DuckExploded(PlayerId player, int weapon, int duck, string duckType, float reach) =>
            (Player, Weapon, Duck, DuckType, Reach) = (player, weapon, duck, duckType, reach);
    }

    /// <summary>A dropped duck was shot again before it landed. Pays nothing, because it already counted when it was killed.</summary>
    public readonly struct DuckBlownUp
    {
        public readonly PlayerId Player;
        public readonly int Weapon;
        public readonly int Duck;
        public readonly string DuckType;
        public DuckBlownUp(PlayerId player, int weapon, int duck, string duckType) =>
            (Player, Weapon, Duck, DuckType) = (player, weapon, duck, duckType);
    }

    /// <summary>
    /// The special of a gun, set off by the duck it hit or by one that burned to death. Follows that duck's DuckHit or DuckKilled.
    /// Core does not know where ducks are, so whoever does answers with Hunt.SpecialReached for each duck close enough.
    /// </summary>
    public readonly struct SpecialWentOff
    {
        public readonly PlayerId Player;
        public readonly int Weapon;
        public readonly string WeaponType;
        public readonly int Duck;
        public SpecialWentOff(PlayerId player, int weapon, string weaponType, int duck) =>
            (Player, Weapon, WeaponType, Duck) = (player, weapon, weaponType, duck);
    }

    /// <summary>On fire until it is dead or gone.</summary>
    public readonly struct DuckIgnited
    {
        public readonly PlayerId Player;
        public readonly int Weapon;
        public readonly int Duck;
        public readonly string DuckType;
        public DuckIgnited(PlayerId player, int weapon, int duck, string duckType) =>
            (Player, Weapon, Duck, DuckType) = (player, weapon, duck, duckType);
    }

    /// <summary>Flies slower for a while. A second one starts the time again.</summary>
    public readonly struct DuckFrozen
    {
        public readonly PlayerId Player;
        public readonly int Weapon;
        public readonly int Duck;
        public readonly string DuckType;
        public readonly float Seconds;
        /// <summary>The share of its speed that is left.</summary>
        public readonly float SlowTo;
        public DuckFrozen(PlayerId player, int weapon, int duck, string duckType, float seconds, float slowTo) =>
            (Player, Weapon, Duck, DuckType, Seconds, SlowTo) = (player, weapon, duck, duckType, seconds, slowTo);
    }

    public readonly struct DuckEscaped
    {
        public readonly int Duck;
        public readonly string DuckType;
        public DuckEscaped(int duck, string duckType) => (Duck, DuckType) = (duck, duckType);
    }

    /// <summary>Every gun on the couch is empty. Ducks still in the air speed off, and the rest of the wave never shows up.</summary>
    public readonly struct DucksFled { }

    /// <summary>A little animal comes out to run around on the land. Also between waves and levels.</summary>
    public readonly struct CritterSpawned
    {
        public readonly int Critter;
        public readonly string CritterType;
        /// <summary>Decides where it runs.</summary>
        public readonly int PathSeed;
        public CritterSpawned(int critter, string critterType, int pathSeed) =>
            (Critter, CritterType, PathSeed) = (critter, critterType, pathSeed);
    }

    /// <summary>Its points are in the bank already, whatever happens to the level. A PointsChanged follows.</summary>
    public readonly struct CritterKilled
    {
        public readonly PlayerId Player;
        public readonly int Weapon;
        public readonly int Critter;
        public readonly string CritterType;
        public readonly int Points;
        /// <summary>True: blown up. False: it stays in one piece.</summary>
        public readonly bool Burst;
        public CritterKilled(PlayerId player, int weapon, int critter, string critterType, int points, bool burst) =>
            (Player, Weapon, Critter, CritterType, Points, Burst) = (player, weapon, critter, critterType, points, burst);
    }

    public readonly struct LevelStarted
    {
        public readonly string Level;
        public readonly int WaveCount;
        public LevelStarted(string level, int waveCount) => (Level, WaveCount) = (level, waveCount);
    }

    /// <summary>Always follows the WaveEnded that decided it. Passed means every pass mark was met.</summary>
    public readonly struct LevelEnded
    {
        public readonly string Level;
        public readonly bool Passed;
        /// <summary>Collected in this attempt. Only a passed level puts them in the bank.</summary>
        public readonly int Points;
        /// <summary>Passed, and never before.</summary>
        public readonly bool FirstPass;
        public LevelEnded(string level, bool passed, int points, bool firstPass = false) => (Level, Passed, Points, FirstPass) = (level, passed, points, firstPass);
    }

    /// <summary>Paid for and owned from now on. A PointsChanged follows.</summary>
    public readonly struct ItemBought
    {
        public readonly string Item;
        public ItemBought(string item) => Item = item;
    }

    /// <summary>Every gun of this kind is better from now on, and freshly loaded. A PointsChanged follows.</summary>
    public readonly struct UpgradeBought
    {
        public readonly string WeaponType;
        /// <summary>One of UpgradeDef.Tracks.</summary>
        public readonly string Track;
        public UpgradeBought(string weaponType, string track) => (WeaponType, Track) = (weaponType, track);
    }

    /// <summary>Every gun of this kind can do its special from now on. Follows the UpgradeBought that finished it.</summary>
    public readonly struct SpecialUnlocked
    {
        public readonly string WeaponType;
        public SpecialUnlocked(string weaponType) => WeaponType = weaponType;
    }

    /// <summary>One of achievements.json, for everyone on the couch. Can come at any time, but only once for each.</summary>
    public readonly struct AchievementEarned
    {
        public readonly string Achievement;
        public AchievementEarned(string achievement) => Achievement = achievement;
    }

    /// <summary>A new star for aim or for the challenge of a level. Only once for each. The LevelEnded that brought it follows, and that one tells about the star for passing.</summary>
    public readonly struct StarEarned
    {
        public readonly string Level;
        public readonly Star Star;
        public StarEarned(string level, Star star) => (Level, Star) = (level, star);
    }

    /// <summary>Guns moved to other slots, on to the couch or off it. Hunt.Progress.Couch says what is where now.</summary>
    public readonly struct CouchChanged { }

    /// <summary>The bank changed. Total is what there is to spend now.</summary>
    public readonly struct PointsChanged
    {
        public readonly int Total;
        public PointsChanged(int total) => Total = total;
    }

    public readonly struct WaveStarted
    {
        /// <summary>The first wave of a level is 1.</summary>
        public readonly int Wave;
        public readonly int WaveCount;
        public readonly int DuckCount;
        public readonly int PassMark;
        /// <summary>The kind of duck that has to go down. Then DuckCount and PassMark are 1. Null in an ordinary wave.</summary>
        public readonly string Boss;
        public WaveStarted(int wave, int waveCount, int duckCount, int passMark, string boss) =>
            (Wave, WaveCount, DuckCount, PassMark, Boss) = (wave, waveCount, duckCount, passMark, boss);
    }

    public readonly struct WaveEnded
    {
        /// <summary>Without the bonus duck, like DuckCount.</summary>
        public readonly int Killed;
        public readonly int DuckCount;
        public readonly int PassMark;
        /// <summary>Extra points for hitting every duck. 0 if one got away.</summary>
        public readonly int PerfectBonus;
        /// <summary>Null in an ordinary wave.</summary>
        public readonly string Boss;
        public bool Passed => Killed >= PassMark;
        public WaveEnded(int killed, int duckCount, int passMark, int perfectBonus, string boss) =>
            (Killed, DuckCount, PassMark, PerfectBonus, Boss) = (killed, duckCount, passMark, perfectBonus, boss);
    }
}
