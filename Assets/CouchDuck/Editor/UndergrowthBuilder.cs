using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Game.World;
using UnityEngine;
using Random = System.Random;

namespace CouchDuck.Editor
{
    /// <summary>Decides where the grass, flowers, reeds, bushes, lily pads, rocks and logs are. Always the same places.
    /// Undergrowth.cs draws them. Like the trees, whatever is far away is a simple shape for good.</summary>
    public static class UndergrowthBuilder
    {
        /// <summary>In front of the couch nothing reaches higher than this, so you look over it at every duck. Your eyes are at 1.2.</summary>
        public const float LowInFront = 1.05f;
        public const float FrontDegrees = 78f, FrontMetres = 76f;
        // Straight ahead the water stays free, that is where the ducks fall in.
        const float OpenDegrees = 40f, OpenMetres = 25f;
        const int Seed = 11;

        /// <summary>Nothing grows through the couch or the TV: x and z of the middle, and how big.</summary>
        public static readonly Rect[] Taken = { new Rect(-0.75f, -0.75f, 1.5f, 1.6f), new Rect(-1.3f, 1.9f, 2.6f, 1.15f) };

        enum Ground { Grass, Shore, Water }

        sealed class Rule
        {
            public string model;
            public string[] parts;
            public Ground ground;
            /// <summary>Metres from the couch.</summary>
            public float from, to;
            /// <summary>How many places it tries. Most are no good.</summary>
            public int tries;
            public float small = 0.8f, big = 1.25f;
            /// <summary>It grows in patches of about this many metres.</summary>
            public float patch = 6f;
            /// <summary>0 is everywhere, 1 is nowhere.</summary>
            public float rare = 0.4f;
            /// <summary>Metres to the next thing that has room too. 0 for what may stand in anything.</summary>
            public float room;
            public bool shadow, clearAhead;
        }

        static readonly Rule[] Rules =
        {
            new Rule { model = "logs", parts = new[] { "Log" }, from = 6f, to = 40f, tries = 60, patch = 3f, room = 1.9f, shadow = true },
            new Rule { model = "logs", parts = new[] { "Stump" }, from = 6f, to = 40f, tries = 70, patch = 3f, room = 1.2f, shadow = true },
            new Rule { model = "logs", parts = new[] { "Driftwood" }, ground = Ground.Shore, from = 5f, to = 35f, tries = 900, patch = 3f, room = 1.5f, shadow = true, clearAhead = true },
            new Rule { model = "rocks", parts = new[] { "Rock 1", "Rock 2", "Rock 3" }, from = 5f, to = 45f, tries = 150, patch = 4f, small = 0.6f, big = 1.3f, room = 1f, shadow = true },
            new Rule { model = "rocks", parts = new[] { "Rock 1", "Rock 3" }, ground = Ground.Shore, from = 5f, to = 45f, tries = 2600, patch = 4f, small = 0.4f, big = 1f, room = 0.8f, shadow = true },
            new Rule { model = "rocks", parts = new[] { "Simple" }, from = 45f, to = 110f, tries = 300, patch = 9f, small = 0.8f, big = 2f, room = 2f },
            new Rule { model = "bushes", parts = new[] { "Bush 1", "Bush 2" }, from = 8f, to = 42f, tries = 420, patch = 8f, rare = 0.5f, small = 0.8f, big = 1.4f, room = 1.3f, shadow = true },
            new Rule { model = "bushes", parts = new[] { "Simple" }, from = 42f, to = 130f, tries = 2600, patch = 16f, rare = 0.48f, small = 1f, big = 1.9f, room = 1.8f },
            new Rule { model = "reeds", parts = new[] { "Reeds 1", "Reeds 2" }, ground = Ground.Shore, from = 6f, to = 24f, tries = 9000, patch = 7f, rare = 0.42f, small = 0.6f, big = 1.2f, clearAhead = true },
            new Rule { model = "reeds", parts = new[] { "Simple" }, ground = Ground.Shore, from = 24f, to = 115f, tries = 47000, patch = 14f, small = 0.6f, big = 1.3f },
            new Rule { model = "lilies", parts = new[] { "Pads 1", "Pads 2" }, ground = Ground.Water, from = 7f, to = 32f, tries = 4500, patch = 7f, rare = 0.48f, room = 0.75f },
            new Rule { model = "lilies", parts = new[] { "Simple" }, ground = Ground.Water, from = 32f, to = 80f, tries = 14000, patch = 13f, rare = 0.48f, small = 1f, big = 1.7f, room = 1.1f },
            new Rule { model = "grass", parts = new[] { "Flower 1", "Flower 2", "Flower 3" }, from = 2f, to = 16f, tries = 1000, patch = 3.5f, rare = 0.52f },
            new Rule { model = "grass", parts = new[] { "Short 1", "Short 2" }, from = 0.9f, to = 8f, tries = 1500, patch = 2.5f, rare = 0.3f, small = 0.7f, big = 1.4f },
            new Rule { model = "grass", parts = new[] { "Tuft 1", "Tuft 2", "Tuft 3" }, from = 3.3f, to = 17f, tries = 3000, patch = 4f, small = 0.6f },
            new Rule { model = "grass", parts = new[] { "Simple 1", "Simple 2" }, from = 16f, to = 55f, tries = 8000, patch = 8f, small = 0.6f, big = 1.2f },
        };

        /// <param name="trees">Where the trunks are.</param>
        /// <returns>What nobody can walk through, trees included: x and z of the middle, and y is how much room it takes.</returns>
        public static IReadOnlyList<Vector3> Build(Lake lake, IEnumerable<Vector3> trees)
        {
            var shapes = new List<Undergrowth.Shape>();
            var plants = new List<Undergrowth.Plant>();
            var solid = trees.Select(place => (place, room: 0.7f)).ToList();

            for (var i = 0; i < Rules.Length; i++)
            {
                var rule = Rules[i];
                var first = shapes.Count;
                shapes.AddRange(rule.parts.Select(part => new Undergrowth.Shape
                    { name = $"{rule.model} {part}", mesh = BuildParts.Part(rule.model, part), shadow = rule.shadow }));
                // Each its own chance, so changing one leaves the others where they are.
                var random = new Random(Seed + i * 101);
                for (var n = 0; n < rule.tries; n++) Try(rule, random, first);
            }

            new GameObject("Undergrowth").AddComponent<Undergrowth>().Configure(BuildParts.Plants(), shapes.ToArray(), plants.ToArray());
            return solid.Select(each => new Vector3(each.place.x, each.room, each.place.z)).ToArray();

            void Try(Rule rule, Random random, int first)
            {
                var degrees = Between(random, -180f, 180f);
                // As many on every square metre, close by and far away.
                var metres = Mathf.Sqrt(Between(random, rule.from * rule.from, rule.to * rule.to));
                var shape = first + random.Next(rule.parts.Length);
                var size = Between(random, rule.small, rule.big);
                var turn = Between(random, 0f, 360f);
                var chance = (float)random.NextDouble();

                var place = Quaternion.Euler(0f, degrees, 0f) * Vector3.forward * metres;
                // Every model has its patches somewhere else.
                var patch = Mathf.PerlinNoise(place.x / rule.patch + 50f + first * 7.3f, place.z / rule.patch + 90f + first * 3.1f);
                if (chance > Mathf.InverseLerp(rule.rare - 0.1f, rule.rare + 0.15f, patch)) return;
                if (Taken.Any(taken => taken.Contains(new Vector2(place.x, place.z)))) return;
                if (rule.clearAhead && Mathf.Abs(degrees) < OpenDegrees && metres < OpenMetres) return;
                if (!Stands(lake.At(place), rule.ground, out place.y)) return;

                if (Mathf.Abs(degrees) < FrontDegrees && metres < FrontMetres)
                {
                    // Rather a small one than none, but not a tiny one.
                    size = Mathf.Min(size, (LowInFront - place.y) / shapes[shape].mesh.bounds.max.y);
                    if (size < rule.small * 0.8f) return;
                }

                if (rule.room > 0f)
                {
                    var room = rule.room * size;
                    if (solid.Exists(other => (other.place - place).sqrMagnitude < (other.room + room) * (other.room + room))) return;
                    solid.Add((place, room));
                }

                plants.Add(new Undergrowth.Plant { shape = shape, place = place, turn = turn, size = size });
            }
        }

        static bool Stands(Surface surface, Ground wanted, out float height)
        {
            var bed = surface.Height - surface.Depth;
            height = wanted == Ground.Water ? Lake.WaterHeight : bed;
            return wanted switch
            {
                Ground.Water => surface.Depth > 0.25f && surface.Depth < 1.15f,
                Ground.Shore => bed > Lake.WaterHeight - 0.3f && bed < Lake.WaterHeight + 0.12f,
                _ => bed > Lake.WaterHeight + 0.24f,
            };
        }

        static float Between(Random random, float low, float high) => Mathf.Lerp(low, high, (float)random.NextDouble());
    }
}
