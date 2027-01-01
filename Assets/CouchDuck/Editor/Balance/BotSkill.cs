namespace CouchDuck.Editor.Balance
{
    /// <summary>
    /// How well the bot plays: like the owner in December 2026, as far as we know. From the log, with all upgrades but damage: 14 of 21 mallards in Hard hats,
    /// 10 of 15 ducks in Big bang, and 18 of 24 on average in the first wave of The Flock, from 6 to 24. The bot gets 19, 14 and 18 there.
    /// From the notes: level 1 passed with one pistol, and about 1,300 points per level with two. The bot passes it most of the time, and gets about 1,000.
    /// If they play a lot more, compare again.
    /// </summary>
    public sealed class BotSkill
    {
        /// <summary>From one duck to the thought of the next one, and then how fast the gun gets there.</summary>
        public float ReactionSeconds = 1f, TurnDegreesPerSecond = 220f, SettleSeconds = 0.12f;
        /// <summary>Between two shots of the same gun, and of two pistols that take turns. An automatic gun goes by its own speed.</summary>
        public float ShotSeconds = 0.36f, TwoGunsSeconds = 0.25f;
        public float ReloadSeconds = 0.8f, PumpSeconds = 0.45f, SwapSeconds = 1.4f;
        /// <summary>To see that a gun is full of egg, and to shake it clean.</summary>
        public float ShakeSeconds = 1.5f;
        /// <summary>How far off a shot is: always, and on top of that for how fast the duck crosses your view.</summary>
        public float WobbleDegrees = 0.7f, BehindSeconds = 0.05f;
        /// <summary>Nobody plays the same every time. The aim gets better or worse by up to this share for a whole wave.</summary>
        public float Moods = 0.7f;
        /// <summary>Which kind of gun it takes first.</summary>
        public string[] Favourites = { "pistol", "shotgun", "rifle", "sniper" };
        /// <summary>Further away than this it waits until they come closer, in metres.</summary>
        public float FarthestShot = 32f;
    }
}
