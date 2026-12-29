using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>
    /// Where the glowing streak of a bullet is. The hit itself is instant, so the front has to be there before you notice that it is late.
    /// The back stays near the barrel for a while: you look along the streak, and would only see a dot otherwise.
    /// </summary>
    public static class TracerFlight
    {
        const float MetresPerSecond = 500f;
        // It has left the barrel in the very first picture, or you would not see it start.
        const float FirstMetres = 5f;

        /// <summary>How far the front and the back of the streak are from the barrel, in metres, and how bright it is, from 0 to 1.</summary>
        /// <param name="lasts">How many seconds you see it.</param>
        /// <param name="distance">To where the bullet stopped.</param>
        public static (float back, float front, float bright) At(float seconds, float lasts, float distance)
        {
            var done = Mathf.Clamp01(seconds / lasts);
            var front = Mathf.Min(FirstMetres + MetresPerSecond * seconds, distance);
            return (front * done * done * done, front, 1f - done * done);
        }
    }
}
