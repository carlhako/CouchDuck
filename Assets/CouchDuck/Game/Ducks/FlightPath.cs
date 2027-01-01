using CouchDuck.Core.Ducks;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>One smooth curve across the sky at a steady speed, with or without a zigzag around it. The same seed always gives the same flight.</summary>
    public sealed class FlightPath : IRoute
    {
        // Enough for a few on every swerve.
        const int Steps = 240;
        // Grows in over this distance and shrinks out at the end, so ducks never blink in or out of the far sky.
        const float UsualGrowMetres = 5f;
        // How far it leans into the turns of a zigzag.
        const float LeanDegrees = 35f;
        // Its nose points from where it was this many metres ago to where it will be.
        const float NoseMetres = 0.1f;

        readonly Vector3 start;
        readonly Vector3 bend;
        readonly Vector3 end;
        readonly float growMetres, shrinkMetres;
        // To the side and up, at the furthest point of a swerve. Zero for a duck that flies straight.
        readonly Vector2 swerve;
        readonly float swerveMetres;
        // How far along the curve each step is, without the zigzag, so every swerve is as long.
        readonly float[] course = new float[Steps + 1];
        // The same with the zigzag, so the duck does not speed up and slow down.
        readonly float[] flown = new float[Steps + 1];

        public float Length => flown[Steps];

        /// <param name="from">Where it starts, for a duck that comes out of a boss. Otherwise it flies in from the side.</param>
        /// <param name="grown">It has been around for a while, so it does not have to grow first.</param>
        public FlightPath(FlightDef def, int seed, Vector3? from = null, bool grown = false)
        {
            growMetres = grown ? 0.001f : def.growDistance > 0f ? def.growDistance : UsualGrowMetres;
            shrinkMetres = def.shrinkDistance;
            var random = new System.Random(seed);
            float Pick(RangeDef range) => Mathf.Lerp(range.min, range.max, (float)random.NextDouble());

            var side = random.Next(2) == 0 ? -1f : 1f;
            start = FromCouch(side * Pick(def.sideDegrees), Pick(def.startDistance), Pick(def.startHeight));
            if (from.HasValue) start = from.Value;
            bend = FromCouch(Pick(def.bendDegrees), Pick(def.bendDistance), Pick(def.bendHeight));
            end = FromCouch(-side * Pick(def.sideDegrees), Pick(def.endDistance), Pick(def.endHeight));

            // Picked last, so a duck without a zigzag keeps the flights it had.
            swerve = new Vector2(def.zigzagWidth, def.zigzagHeight) * (random.Next(2) == 0 ? -1f : 1f);
            swerveMetres = def.zigzagLength;

            for (var i = 1; i <= Steps; i++)
                course[i] = course[i - 1] + Vector3.Distance(Curve((i - 1f) / Steps), Curve((float)i / Steps));
            for (var i = 1; i <= Steps; i++)
                flown[i] = flown[i - 1] + Vector3.Distance(Place(i - 1f), Place(i));
        }

        /// <summary>Where the duck is, and which way it points, after flying this many metres.</summary>
        public Pose At(float metres)
        {
            var step = StepAt(metres);
            var heading = Place(StepAt(metres + NoseMetres)) - Place(StepAt(metres - NoseMetres));
            // Furthest to the right it turns left, so that is where it leans left the most.
            var lean = swerve.x == 0f ? 0f : Mathf.Sign(swerve.x) * Zigzag(step) * LeanDegrees;
            return new Pose(Place(step), Quaternion.LookRotation(heading) * Quaternion.Euler(0f, 0f, lean));
        }

        /// <summary>How big the duck is after flying this many metres. 1 is its real size, and it never quite reaches 0.</summary>
        public float SizeAt(float metres) => Mathf.Clamp(Mathf.Min(metres / growMetres, (Length - metres) / shrinkMetres), 0.01f, 1f);

        // Which step it is at after flying this many metres. 3.5 is halfway between the third and the fourth.
        float StepAt(float metres)
        {
            var found = System.Array.BinarySearch(flown, metres);
            var next = Mathf.Clamp(found < 0 ? ~found : found, 1, Steps);
            return next - 1 + Mathf.InverseLerp(flown[next - 1], flown[next], metres);
        }

        Vector3 Place(float step)
        {
            var t = step / Steps;
            if (swerve == Vector2.zero) return Curve(t);
            var right = Vector3.Cross(Vector3.up, Vector3.Lerp(bend - start, end - bend, t)).normalized;
            return Curve(t) + (right * swerve.x + Vector3.up * swerve.y) * Zigzag(step);
        }

        // From -1 to 1. Straighter than a wave and with sharper turns, but round enough for a duck.
        float Zigzag(float step)
        {
            var before = Mathf.Min((int)step, Steps - 1);
            var angle = Mathf.Lerp(course[before], course[before + 1], step - before) / swerveMetres * 2f * Mathf.PI;
            return (Mathf.Sin(angle) - Mathf.Sin(3f * angle) / 9f) * 0.9f;
        }

        Vector3 Curve(float t) => Vector3.Lerp(Vector3.Lerp(start, bend, t), Vector3.Lerp(bend, end, t), t);

        static Vector3 FromCouch(float degrees, float distance, float height) =>
            Quaternion.Euler(0f, degrees, 0f) * Vector3.forward * distance + Vector3.up * height;
    }
}
