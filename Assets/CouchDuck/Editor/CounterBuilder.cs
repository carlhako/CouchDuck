using System.Linq;
using CouchDuck.Game.Weapons;
using UnityEngine;
using UnityEngine.Rendering;

namespace CouchDuck.Editor
{
    /// <summary>Builds the ammo counter: a dark little screen with digits made of glowing bars. No font, so it stays sharp up close.</summary>
    static class CounterBuilder
    {
        static readonly Vector3 ScreenSize = new Vector3(0.045f, 0.02f, 0.006f);
        // Leans back a little, because you look down on a gun more often than straight along it.
        const float LeanDegrees = 12f;
        const float Gap = 0.0027f;
        const float SlashWidth = 0.004f;
        static readonly Vector2 Big = new Vector2(0.0078f, 0.0145f);
        static readonly Vector2 Small = new Vector2(0.005f, 0.0085f);

        /// <param name="parent">The part of the gun it is stuck to.</param>
        /// <param name="at">The middle of the screen, seen from that part.</param>
        public static void Add(Gun gun, Transform parent, Vector3 at)
        {
            var screen = BuildParts.Child("Ammo counter", parent, at);
            screen.localRotation = Quaternion.Euler(LeanDegrees, 0f, 0f);
            BuildParts.Box("Screen", screen, Vector3.zero, ScreenSize, BuildParts.Glow("Counter screen", new Color(0.03f, 0.04f, 0.05f)));

            var dim = BuildParts.Glow("Counter spare", new Color(0.62f, 0.68f, 0.72f));
            var row = BuildParts.Child("Row", screen);
            var (bigStep, smallStep) = (Big.x + Gap, Small.x + Gap);
            var width = AmmoCounter.Digits * (bigStep + smallStep) + SlashWidth;
            var x = -width / 2f;
            var loaded = BuildNumber(row, "Loaded", Big, ref x);
            var slash = Bar("Slash", row, new Vector3(x + SlashWidth / 2f, 0f, 0f), new Vector2(0.0013f, 0.013f), dim);
            slash.transform.localRotation = Quaternion.Euler(0f, 0f, -16f);
            x += SlashWidth + Gap;
            var spare = BuildNumber(row, "Spare", Small, ref x);

            var counter = gun.gameObject.AddComponent<AmmoCounter>();
            counter.Configure(gun, row, loaded, spare, bigStep, smallStep);
            counter.Paint(
                BuildParts.Glow("Counter fine", Color.white),
                BuildParts.Glow("Counter low", new Color(1f, 0.55f, 0.1f)),
                BuildParts.Glow("Counter empty", new Color(1f, 0.16f, 0.12f)),
                dim);
        }

        static CounterDigit[] BuildNumber(Transform row, string name, Vector2 size, ref float x)
        {
            var digits = new CounterDigit[AmmoCounter.Digits];
            for (var i = 0; i < digits.Length; i++)
            {
                digits[i] = BuildDigit(row, name, new Vector3(x + size.x / 2f, 0f, 0f), size);
                x += size.x + Gap;
            }

            return digits;
        }

        static CounterDigit BuildDigit(Transform row, string name, Vector3 at, Vector2 size)
        {
            var digit = BuildParts.Child(name, row, at);
            var thick = size.y * 0.13f;
            var (side, end, half) = ((size.x - thick) / 2f, (size.y - thick) / 2f, size.y / 4f);
            var (flat, tall) = (new Vector2(size.x, thick), new Vector2(thick, size.y / 2f));
            var unlit = BuildParts.Glow("Counter fine", Color.white);
            // In the order a to g: on top, then clockwise, and the middle one last.
            var bars = new[]
            {
                (new Vector3(0f, end, 0f), flat), (new Vector3(side, half, 0f), tall), (new Vector3(side, -half, 0f), tall),
                (new Vector3(0f, -end, 0f), flat), (new Vector3(-side, -half, 0f), tall), (new Vector3(-side, half, 0f), tall),
                (Vector3.zero, flat),
            };
            var made = digit.gameObject.AddComponent<CounterDigit>();
            made.Configure(bars.Select(bar => Bar("Bar", digit, bar.Item1, bar.Item2, unlit)).ToArray());
            return made;
        }

        // Sticks out of the side of the screen that faces the player.
        static Renderer Bar(string name, Transform parent, Vector3 at, Vector2 size, Material material)
        {
            at.z = -ScreenSize.z / 2f;
            var bar = BuildParts.Box(name, parent, at, new Vector3(size.x, size.y, 0.001f), material).GetComponent<Renderer>();
            bar.shadowCastingMode = ShadowCastingMode.Off;
            return bar;
        }
    }
}
