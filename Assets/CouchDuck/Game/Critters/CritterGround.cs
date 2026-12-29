using System.Collections.Generic;
using CouchDuck.Game.World;
using UnityEngine;

namespace CouchDuck.Game.Critters
{
    /// <summary>Where a little animal can run: on dry land, and not through a tree, a rock, the TV or the couch.</summary>
    public sealed class CritterGround
    {
        const float StepMetres = 0.3f;
        // It keeps its feet dry, also when the waves creep up the beach.
        const float AboveWater = 0.1f;
        const float HalfAnAnimal = 0.15f;

        readonly Lake lake;
        readonly IReadOnlyList<Vector3> obstacles;

        /// <param name="obstacles">x and z are the middle, y is how far around it there is no way through.</param>
        public CritterGround(Lake lake, IReadOnlyList<Vector3> obstacles) => (this.lake, this.obstacles) = (lake, obstacles);

        public float Height(Vector3 place) => lake.At(place).Height;

        /// <summary>Is there a free way from one place straight to the other? The same place twice is fine too.</summary>
        public bool Clear(Vector3 from, Vector3 to)
        {
            var steps = Mathf.Max(1, Mathf.CeilToInt(Vector3.Distance(from, to) / StepMetres));
            for (var i = 0; i <= steps; i++)
            {
                var place = Vector3.Lerp(from, to, (float)i / steps);
                foreach (var obstacle in obstacles)
                {
                    var room = obstacle.y + HalfAnAnimal;
                    if ((new Vector2(place.x, place.z) - new Vector2(obstacle.x, obstacle.z)).sqrMagnitude < room * room) return false;
                }

                var ground = lake.At(place);
                if (ground.Water || ground.Height < Lake.WaterHeight + AboveWater) return false;
            }

            return true;
        }
    }
}
