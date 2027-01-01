using System;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>
    /// The way of an egg from the duck that dropped it to a gun. It comes down over the TV and then in from the front, always below your eyes.
    /// The gun may move, and the egg goes along with it.
    /// </summary>
    public sealed class EggDrop : IRoute
    {
        // It bends towards this place, seen from the gun.
        static readonly Vector3 Bend = new Vector3(0f, 3.1f, 6f);
        const float GrowMetres = 2f, FirstSize = 0.4f;
        // Big enough to hit in the sky, but an egg that size right in front of you would hide the view.
        const float ShrinkMetres = 9f, LastSize = 0.35f;
        const float DegreesPerMetre = 75f;

        readonly Vector3 start;
        readonly Func<Vector3> gun;

        public float Length { get; }

        /// <param name="target">Where the gun is right now.</param>
        public EggDrop(Vector3 from, Func<Vector3> target)
        {
            (start, gun) = (from, target);
            const int steps = 20;
            for (var i = 0; i < steps; i++) Length += Vector3.Distance(Place((float)i / steps), Place((i + 1f) / steps));
        }

        public Pose At(float metres) => new Pose(Place(Mathf.Clamp01(metres / Length)), Quaternion.Euler(metres * DegreesPerMetre, metres * 20f, 0f));

        public float SizeAt(float metres) =>
            Mathf.Min(Mathf.Lerp(FirstSize, 1f, metres / GrowMetres), Mathf.Lerp(LastSize, 1f, (Length - metres) / ShrinkMetres));

        Vector3 Place(float t)
        {
            var end = gun();
            var bend = end + Bend;
            return Vector3.Lerp(Vector3.Lerp(start, bend, t), Vector3.Lerp(bend, end, t), t);
        }
    }
}
