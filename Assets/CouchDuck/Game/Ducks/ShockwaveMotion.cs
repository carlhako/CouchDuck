using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>How a shockwave grows: fast at first, and gone the moment it is as big as it gets.</summary>
    public static class ShockwaveMotion
    {
        /// <returns>Its size as a share of how big it gets, and how bright it is. Both from 0 to 1.</returns>
        public static (float size, float bright) At(float seconds, float lasts)
        {
            var left = 1f - Mathf.Clamp01(seconds / lasts);
            return (1f - left * left * left, left);
        }
    }
}
