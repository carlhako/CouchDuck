using System;
using UnityEngine;

namespace CouchDuck.Game.World
{
    /// <summary>Knows where there is water and how high the land is, so everything that falls ends up on what you see.</summary>
    public sealed class Lake : MonoBehaviour
    {
        /// <summary>The same number as in art/models/lake.py.</summary>
        public const float WaterHeight = -0.3f;
        const float AboveTheHills = 100f;

        [SerializeField] Collider land;

        /// <param name="ground">All of the land, also under the water.</param>
        public void Configure(Collider ground) => land = ground;

        public Surface At(Vector3 place)
        {
            var down = new Ray(new Vector3(place.x, AboveTheHills, place.z), Vector3.down);
            // Past the end of the world it is all flat.
            var ground = land.Raycast(down, out var hit, 2f * AboveTheHills) ? hit.point.y : 0f;
            return ground < WaterHeight ? new Surface(WaterHeight, WaterHeight - ground) : new Surface(ground);
        }

        /// <summary>What something falls on. How high that is changes where it comes down, so this closes in on it.</summary>
        /// <param name="restsAt">Where it would end up if everything was like this surface.</param>
        public Surface Under(Func<Surface, Vector3> restsAt)
        {
            var surface = new Surface(WaterHeight, 1f);
            for (var i = 0; i < 3; i++) surface = At(restsAt(surface));
            return surface;
        }
    }
}
