using System.Linq;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Ducks;
using CouchDuck.Game.World;
using UnityEngine;

namespace CouchDuck.Editor
{
    /// <summary>Builds the feathers, out of a model called {duck}_feathers for every kind of duck.</summary>
    static class FeatherBuilder
    {
        public static Feathers Build(HuntRunner runner, Lake lake, Transform parent, string[] ducks)
        {
            var feathers = BuildParts.Child("Feathers", parent).gameObject.AddComponent<Feathers>();
            feathers.Configure(runner, lake, ducks, ducks.Select(duck => Make(duck, feathers.transform)).ToArray());
            return feathers;
        }

        // It only draws them. Feathers says where each one is.
        static ParticleSystem Make(string duck, Transform parent)
        {
            var shapes = Feathers.Names.Select(name => BuildParts.Part($"{duck}_feathers", name)).ToArray();
            var system = BurstParts.Make($"Feathers of a {duck}", parent, Feathers.Most, (1f, 1f), (0f, 0f), 0f, (1f, 1f),
                AnimationCurve.Constant(0f, 1f, 1f), BuildParts.ManyOfPalette("Feathers"), shapes);
            var main = system.main;
            // Always on, or it would not draw what it is given.
            main.playOnAwake = true;
            main.loop = true;
            return system;
        }
    }
}
