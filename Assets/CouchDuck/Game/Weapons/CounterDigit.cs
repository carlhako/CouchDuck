using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>One digit made of seven bars, like on an old alarm clock.</summary>
    public sealed class CounterDigit : MonoBehaviour
    {
        // Which bars are lit for 0 to 9: a on top, then clockwise to f, and g in the middle.
        static readonly string[] Lit = { "abcdef", "bc", "abdeg", "abcdg", "bcfg", "acdfg", "acdefg", "abc", "abcdefg", "abcdfg" };

        [SerializeField] Renderer[] bars;

        /// <param name="allBars">In the order a to g.</param>
        public void Configure(Renderer[] allBars) => bars = allBars;

        /// <param name="digit">From 0 to 9.</param>
        /// <param name="bar">From 0 to 6, meaning a to g.</param>
        public static bool IsLit(int digit, int bar) => Lit[digit].IndexOf((char)('a' + bar)) >= 0;

        /// <param name="digit">From 0 to 9, or null for nothing at all.</param>
        public void Show(int? digit, Material colour)
        {
            for (var i = 0; i < bars.Length; i++)
            {
                bars[i].enabled = digit != null && IsLit(digit.Value, i);
                bars[i].sharedMaterial = colour;
            }
        }
    }
}
