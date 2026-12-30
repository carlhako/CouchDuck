using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>Throws particles in all directions. How they look and how long they live is set by the builder.</summary>
    static class Thrower
    {
        /// <param name="spread">They start at most this far from there, in metres.</param>
        /// <param name="slowest">Metres per second.</param>
        /// <param name="drift">Added to the speed of all of them, for things that move along with a duck.</param>
        /// <param name="bigger">Times the size the builder gave them.</param>
        public static void Throw(this ParticleSystem system, int count, Vector3 at, float spread, float slowest, float fastest, Vector3 drift = default, float bigger = 1f)
        {
            var sizes = system.main.startSize;
            for (var i = 0; i < count; i++)
            {
                var way = Random.onUnitSphere;
                var one = new ParticleSystem.EmitParams
                {
                    position = at + way * (spread * Random.value),
                    velocity = drift + way * Random.Range(slowest, fastest),
                };
                if (bigger != 1f) one.startSize = Random.Range(sizes.constantMin, sizes.constantMax) * bigger;
                system.Emit(one, 1);
            }
        }

        /// <summary>One that stays where it is.</summary>
        public static void Put(this ParticleSystem system, Vector3 at, float size) =>
            system.Emit(new ParticleSystem.EmitParams { position = at, velocity = Vector3.zero, startSize = size }, 1);
    }
}
