using CouchDuck.Core.Content;
using UnityEngine;

namespace CouchDuck.Game.World
{
    /// <summary>A look from looks.json, ready to be shown, or something in between two of them.</summary>
    public readonly struct Look
    {
        readonly Color[] colours;
        readonly float[] numbers;

        /// <summary>From the couch to the sun or the moon.</summary>
        public Vector3 SunWay { get; }

        public Color Sun => colours[0];
        public Color ShadeSky => colours[1];
        public Color ShadeSide => colours[2];
        public Color ShadeGround => colours[3];
        public Color SkyHigh => colours[4];
        public Color SkyLow => colours[5];
        public Color SkyGlow => colours[6];
        public Color Cloud => colours[7];
        public Color Haze => colours[8];
        public Color Water => colours[9];
        public Color FarShore => colours[10];

        public float SunStrength => numbers[0];
        public float Shine => numbers[1];
        public float Clouds => numbers[2];
        public float HazeMetres => numbers[3];
        public float Wind => numbers[4];
        public float Rain => numbers[5];

        Look(Vector3 sunWay, Color[] colours, float[] numbers) => (SunWay, this.colours, this.numbers) = (sunWay, colours, numbers);

        public Look(LookDef def)
        {
            SunWay = Quaternion.Euler(-def.sunHeight, def.sunDegrees, 0f) * Vector3.forward;
            colours = System.Array.ConvertAll(def.Colours, text => ColorUtility.TryParseHtmlString(text, out var colour) ? colour : Color.magenta);
            numbers = new[] { def.sunStrength, def.shine, def.clouds, def.hazeMetres, def.wind, def.rain };
        }

        /// <summary>The sun does not run across the sky: the old one goes out, and halfway the new one comes on.</summary>
        /// <param name="share">0 is `from`, 1 is `to`.</param>
        public static Look Between(Look from, Look to, float share)
        {
            var colours = new Color[from.colours.Length];
            for (var i = 0; i < colours.Length; i++) colours[i] = Color.Lerp(from.colours[i], to.colours[i], share);
            var numbers = new float[from.numbers.Length];
            for (var i = 0; i < numbers.Length; i++) numbers[i] = Mathf.Lerp(from.numbers[i], to.numbers[i], share);

            if (Vector3.Angle(from.SunWay, to.SunWay) < 1f) return new Look(to.SunWay, colours, numbers);
            var early = share < 0.5f;
            var on = Mathf.Abs(1f - 2f * share);
            numbers[0] = (early ? from : to).SunStrength * on;
            colours[6] = (early ? from : to).SkyGlow * on;
            return new Look((early ? from : to).SunWay, colours, numbers);
        }
    }
}
