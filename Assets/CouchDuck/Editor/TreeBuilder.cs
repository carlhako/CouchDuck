using System.Collections.Generic;
using System.Linq;
using CouchDuck.Game.World;
using UnityEngine;
using UnityEngine.Rendering;
using Random = System.Random;

namespace CouchDuck.Editor
{
    /// <summary>Plants the trees around the lake. Every kind is a model with a detailed "Tree" and a "Simple" one for far away.
    /// The player never moves, so each tree is one of the two for good.</summary>
    public static class TreeBuilder
    {
        public static readonly string[] Kinds = { "oak", "birch", "pine", "willow", "dead_tree" };

        /// <summary>Metres from the couch. Closer trees are the detailed ones, and only they throw shadows and stop bullets.</summary>
        public const float SimpleFrom = 48f;
        // Ducks come and go at up to 72 degrees to the side and 70 metres away. No tree may stand in front of them.
        const float DuckDegrees = 73f, DuckMetres = 76f;
        const float Nearest = 11f, Furthest = 165f;
        // The shade of a tree reaches a bit further than it is high. This keeps the couch in the sun.
        const float SunDegrees = 145f, SunnyWithin = 40f, SunnyMetres = 17f;
        const int Seed = 5, Tries = 9000;

        // Trees you always see when you look aside or behind you: kind, degrees to the right, metres away, size.
        static readonly (string kind, float degrees, float metres, float size)[] Picked =
        {
            ("willow", -101f, 13f, 1.05f), ("birch", -122f, 11.5f, 0.95f), ("oak", -158f, 17f, 1.1f),
            ("dead_tree", 97f, 12.5f, 1f), ("birch", 111f, 18f, 1.05f), ("willow", 93f, 25f, 1.1f), ("pine", -172f, 14.5f, 0.9f),
        };

        /// <summary>Returns where the trunks are.</summary>
        public static IReadOnlyList<Vector3> Build(Lake lake)
        {
            // The land has only just been put there.
            Physics.SyncTransforms();
            var root = new GameObject("Trees").transform;
            var random = new Random(Seed);
            // Looked up once, there are hundreds of trees.
            var paint = BuildParts.Plants();
            var shapes = Kinds.ToDictionary(kind => kind, kind => (close: BuildParts.Part(kind, "Tree"), far: BuildParts.Part(kind, "Simple")));
            var planted = new List<(Vector3 place, float room)>();

            void Plant(string kind, Vector3 place, float size)
            {
                var close = place.magnitude < SimpleFrom;
                var tree = BuildParts.Child(kind, root, new Vector3(place.x, lake.At(place).Height, place.z)).gameObject;
                tree.transform.localRotation = Quaternion.Euler(0f, Between(random, 0f, 360f), 0f);
                tree.transform.localScale = new Vector3(size, size * Between(random, 0.92f, 1.12f), size);

                var shape = close ? shapes[kind].close : shapes[kind].far;
                tree.AddComponent<MeshFilter>().sharedMesh = shape;
                var look = tree.AddComponent<MeshRenderer>();
                look.sharedMaterial = paint;
                look.shadowCastingMode = close ? ShadowCastingMode.On : ShadowCastingMode.Off;
                if (close) tree.AddComponent<MeshCollider>().sharedMesh = shape;
            }

            foreach (var (kind, degrees, metres, size) in Picked)
            {
                var place = Quaternion.Euler(0f, degrees, 0f) * Vector3.forward * metres;
                Plant(kind, place, size);
                planted.Add((place, 4f));
            }

            for (var i = 0; i < Tries; i++)
            {
                var degrees = Between(random, -180f, 180f);
                // As many on every square metre, close by and far away.
                var metres = Mathf.Sqrt(Between(random, Nearest * Nearest, Furthest * Furthest));
                var place = Quaternion.Euler(0f, degrees, 0f) * Vector3.forward * metres;
                var chance = (float)random.NextDouble();
                var kindPick = (float)random.NextDouble();
                var size = Between(random, 0.8f, 1.25f);

                // Groves with meadows in between.
                var grove = Mathf.PerlinNoise(place.x / 27f + 40.3f, place.z / 27f + 71.9f);
                if (chance > Mathf.InverseLerp(0.36f, 0.62f, grove)) continue;
                var ground = lake.At(place);
                if (ground.Water || ground.Height < 0.05f || HidesDucks(degrees, metres) || ShadesCouch(degrees, metres)) continue;
                var room = Mathf.Lerp(2.9f, 4.4f, metres / Furthest) * size;
                if (planted.Exists(other => (other.place - place).sqrMagnitude < (other.room + room) * (other.room + room))) continue;

                Plant(Kind(kindPick, place, ShoreIsNear(lake, place)), place, size);
                planted.Add((place, room));
            }

            return planted.Select(tree => tree.place).ToArray();
        }

        static bool HidesDucks(float degrees, float metres)
        {
            // Half of the widest crown there is.
            var crown = Mathf.Atan2(5.5f, metres) * Mathf.Rad2Deg;
            return metres < DuckMetres && Mathf.Abs(degrees) < DuckDegrees + crown;
        }

        static bool ShadesCouch(float degrees, float metres) =>
            metres < SunnyMetres && Mathf.Abs(Mathf.DeltaAngle(degrees, SunDegrees)) < SunnyWithin;

        static bool ShoreIsNear(Lake lake, Vector3 place)
        {
            for (var turn = 0; turn < 360; turn += 45)
                if (lake.At(place + Quaternion.Euler(0f, turn, 0f) * Vector3.forward * 7f).Water) return true;
            return false;
        }

        // Willows at the water, and the others in patches where one kind is the most common.
        static string Kind(float pick, Vector3 place, bool shore)
        {
            if (pick < 0.03f) return "dead_tree";
            if (shore) return pick < 0.55f ? "willow" : pick < 0.8f ? "birch" : "oak";
            var pines = Mathf.PerlinNoise(place.x / 45f + 11.7f, place.z / 45f + 5.3f) > 0.5f;
            if (pines) return pick < 0.8f ? "pine" : "birch";
            return pick < 0.6f ? "oak" : pick < 0.88f ? "birch" : "pine";
        }

        static float Between(Random random, float low, float high) => Mathf.Lerp(low, high, (float)random.NextDouble());
    }
}
