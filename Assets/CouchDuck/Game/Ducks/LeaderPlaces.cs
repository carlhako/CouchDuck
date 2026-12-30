using System;

namespace CouchDuck.Game.Ducks
{
    /// <summary>
    /// Which leader of a swarm has which place in the shape. Goes by the number of the duck and never by its DuckView:
    /// those are used again for the next duck, so an old one tells nothing about who is dead.
    /// </summary>
    public sealed class LeaderPlaces
    {
        const int Nobody = -1;

        readonly int[] ducks;

        public LeaderPlaces(int count)
        {
            ducks = new int[count];
            Clear();
        }

        /// <returns>The place it gets, or -1 if all of them are taken.</returns>
        public int Take(int duck)
        {
            var place = Array.IndexOf(ducks, Nobody);
            if (place >= 0) ducks[place] = duck;
            return place;
        }

        /// <summary>It is dead or gone. Does nothing for a duck that has no place.</summary>
        public void Free(int duck)
        {
            var place = Array.IndexOf(ducks, duck);
            if (place >= 0) ducks[place] = Nobody;
        }

        public void Clear() => Array.Fill(ducks, Nobody);
    }
}
