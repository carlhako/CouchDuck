using CouchDuck.Core.Ducks;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>One smooth curve across the sky at a steady speed. The same seed always gives the same curve.</summary>
    public sealed class FlightPath
    {
        const int Steps = 48;
        // Grows in over this distance and shrinks out at the end, so ducks never blink in or out of the far sky.
        const float GrowMetres = 5f;

        readonly Vector3 start;
        readonly Vector3 bend;
        readonly Vector3 end;
        readonly float shrinkMetres;
        // How far along the curve each step is, so the duck does not speed up and slow down.
        readonly float[] flown = new float[Steps + 1];

        public float Length => flown[Steps];

        public FlightPath(FlightDef def, int seed)
        {
            shrinkMetres = def.shrinkDistance;
            var random = new System.Random(seed);
            float Pick(RangeDef range) => Mathf.Lerp(range.min, range.max, (float)random.NextDouble());

            var side = random.Next(2) == 0 ? -1f : 1f;
            start = FromCouch(side * Pick(def.sideDegrees), Pick(def.startDistance), Pick(def.startHeight));
            bend = FromCouch(Pick(def.bendDegrees), Pick(def.bendDistance), Pick(def.bendHeight));
            end = FromCouch(-side * Pick(def.sideDegrees), Pick(def.endDistance), Pick(def.endHeight));

            for (var i = 1; i <= Steps; i++)
                flown[i] = flown[i - 1] + Vector3.Distance(Curve((i - 1f) / Steps), Curve((float)i / Steps));
        }

        /// <summary>Where the duck is, and which way it points, after flying this many metres.</summary>
        public Pose At(float metres)
        {
            var step = 1;
            while (step < Steps && flown[step] < metres) step++;
            var t = (step - 1 + Mathf.InverseLerp(flown[step - 1], flown[step], metres)) / Steps;
            var heading = Vector3.Lerp(bend - start, end - bend, t);
            return new Pose(Curve(t), Quaternion.LookRotation(heading));
        }

        /// <summary>How big the duck is after flying this many metres. 1 is its real size, and it never quite reaches 0.</summary>
        public float SizeAt(float metres) => Mathf.Clamp(Mathf.Min(metres / GrowMetres, (Length - metres) / shrinkMetres), 0.01f, 1f);

        Vector3 Curve(float t) => Vector3.Lerp(Vector3.Lerp(start, bend, t), Vector3.Lerp(bend, end, t), t);

        static Vector3 FromCouch(float degrees, float distance, float height) =>
            Quaternion.Euler(0f, degrees, 0f) * Vector3.forward * distance + Vector3.up * height;
    }
}
