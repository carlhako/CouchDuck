using CouchDuck.Core.Weapons;

namespace CouchDuck.Core.Ducks
{
    /// <summary>How to beat a boss that is more than a duck with a lot of health.</summary>
    interface IBossRules
    {
        void Tick(double now);

        /// <summary>A bullet or pellet reaches it.</summary>
        /// <param name="special">The special of the gun goes off here.</param>
        /// <returns>How much health that costs.</returns>
        int Shoot(PlayerId player, Weapon weapon, bool head, double now, out bool special);

        /// <summary>This duck, the boss or one of its helpers, is safe from specials, or from ducks that explode.</summary>
        bool Shelters(int duck, bool fromBlast);
    }
}
