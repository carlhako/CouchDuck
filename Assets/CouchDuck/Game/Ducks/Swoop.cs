using System;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>The way of a thief to a gun in its slot: like an egg over the TV and in from the front, but nose first, and it slows down at the end to grab it.</summary>
    public sealed class Swoop : IRoute
    {
        /// <summary>How big it is at the couch. A duck of the size you see in the sky would fill your whole view.</summary>
        public const float EndSize = 0.3f;
        /// <summary>This close to the couch it does not get any bigger.</summary>
        public const float SmallMetres = 1f;
        /// <summary>From its middle down to its claws, at full size.</summary>
        public const float ClawsBelow = 0.27f;
        // Over the armrests. A gun in a holster hangs beside the couch, and the couch would hide the duck.
        const float LowestClaws = 0.88f;
        const int Steps = 80;
        const float GrowMetres = 5f, ShrinkMetres = 9f, NoseMetres = 0.2f;
        // The last stretch of this length takes twice as long.
        const float BrakeMetres = 1.5f;

        readonly EggDrop way;
        // How many metres each step of the way is from its start. An egg falls faster at first, a duck flies at a steady speed.
        readonly float[] course = new float[Steps + 1];

        public float Length => course[Steps] + BrakeMetres;

        /// <param name="claws">Where its claws end up. See Above.</param>
        public Swoop(Vector3 from, Func<Vector3> claws)
        {
            way = new EggDrop(from, () => claws() + Vector3.up * (ClawsBelow * EndSize));
            for (var i = 1; i <= Steps; i++) course[i] = course[i - 1] + Vector3.Distance(Step(i - 1f), Step(i));
        }

        /// <summary>Where a thief holds on to a gun in its slot: at the end that is higher, and never down between the couch and the grass.</summary>
        public static Vector3 Above(Vector3 grip, Vector3 middle)
        {
            var higher = grip.y > middle.y ? grip : middle;
            return new Vector3(higher.x, Mathf.Max(LowestClaws, higher.y), higher.z);
        }

        public Pose At(float metres)
        {
            var there = Mathf.Clamp(Braked(metres), NoseMetres / 2f, course[Steps] - NoseMetres / 2f);
            return new Pose(Place(Braked(metres)), Quaternion.LookRotation(Place(there + NoseMetres / 2f) - Place(there - NoseMetres / 2f)));
        }

        public float SizeAt(float metres) => Mathf.Clamp(Mathf.Min(metres / GrowMetres, Mathf.Lerp(EndSize, 1f, (course[Steps] - Braked(metres) - SmallMetres) / ShrinkMetres)), 0.01f, 1f);

        Vector3 Step(float step) => way.At(way.Length * step / Steps).position;

        Vector3 Place(float metres)
        {
            var found = Array.BinarySearch(course, metres);
            var next = Mathf.Clamp(found < 0 ? ~found : found, 1, Steps);
            return Step(next - 1 + Mathf.InverseLerp(course[next - 1], course[next], metres));
        }

        // How far along the way it is.
        float Braked(float metres)
        {
            var left = Mathf.Max(0f, Length - metres);
            return course[Steps] - (left < 2f * BrakeMetres ? left * left / (4f * BrakeMetres) : left - BrakeMetres);
        }
    }
}
