using System.Collections.Generic;
using System.Linq;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Critters;
using CouchDuck.Game.World;
using UnityEngine;

namespace CouchDuck.Editor
{
    /// <summary>Turns the rabbit and the squirrel into animals that run around, and tells them where they cannot go.</summary>
    static class CritterBuilder
    {
        const int Speakers = 4;

        // The couch with everything you reach from it, and the TV in three pieces, so there is a way past behind it.
        static readonly Vector3[] Furniture =
            { new Vector3(0f, 2f, 0f), new Vector3(-0.85f, 0.7f, 2.5f), new Vector3(0f, 0.7f, 2.5f), new Vector3(0.85f, 0.7f, 2.5f) };

        /// <param name="solid">Trees, rocks and so on: x and z are the middle, y is how much room it takes.</param>
        public static CritterPack Build(HuntRunner runner, Lake lake, IEnumerable<Vector3> solid)
        {
            var root = new GameObject("Critters").transform;
            var pack = root.gameObject.AddComponent<CritterPack>();
            var reach = runner.ReadContent().Wildlife.distance.max;
            var near = solid.Where(each => new Vector2(each.x, each.z).magnitude < reach + each.y + 1f);
            pack.Configure(runner, lake, new[]
            {
                BuildCritter(root, "rabbit", new Vector3(0f, 0.27f, 0f), 0.24f, 0.85f),
                BuildCritter(root, "squirrel", new Vector3(0f, 0.22f, -0.05f), 0.21f, 0.8f),
            }, Furniture.Concat(near).ToArray());

            var speakers = Enumerable.Range(1, Speakers)
                .Select(i => DuckBuilder.Speaker(BuildParts.Child($"Critter speaker {i}", root).gameObject)).ToArray();
            root.gameObject.AddComponent<CritterSounds>().Configure(runner, pack, speakers,
                BuildParts.Sound("critter_hit"), BuildParts.Sound("duck_thud"), BuildParts.Sound("duck_splash"));
            return pack;
        }

        /// <param name="middle">Of its body in the model.</param>
        static CritterView BuildCritter(Transform parent, string id, Vector3 middle, float hitRadius, float hitLength)
        {
            var root = BuildParts.Child(char.ToUpperInvariant(id[0]) + id.Substring(1), parent);
            var model = BuildParts.Model(id, root);
            var hit = root.gameObject.AddComponent<CapsuleCollider>();
            hit.direction = 2;
            hit.radius = hitRadius;
            hit.height = hitLength;
            hit.center = middle;

            var view = root.gameObject.AddComponent<CritterView>();
            view.Configure(id, root.gameObject.AddComponent<CritterTarget>(), model, model.Find("Front legs"), model.Find("Back legs"), middle);
            // Switched off: the pack copies it for every one it needs.
            root.gameObject.SetActive(false);
            return view;
        }
    }
}
