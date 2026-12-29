using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CouchDuck.Editor
{
    /// <summary>How far the wind moves every corner of a plant, in metres. It is kept in the model, in the place for a second picture,
    /// where Shaders/Plants.shader finds it.</summary>
    public static class PlantSway
    {
        readonly struct Way
        {
            /// <summary>How far the very top goes.</summary>
            public readonly float Top;
            /// <summary>How far leaves go on their own, at the most.</summary>
            public readonly float Leaves;
            /// <summary>Closer than this to the middle there is only wood, which does not flutter.</summary>
            public readonly float Wood;
            /// <summary>Leaves that hang down move the most at the bottom.</summary>
            public readonly bool Hangs;

            public Way(float top, float leaves, float wood = 0f, bool hangs = false)
            {
                Top = top;
                Leaves = leaves;
                Wood = wood;
                Hangs = hangs;
            }
        }

        static readonly Dictionary<string, Way> Ways = new Dictionary<string, Way>
        {
            ["grass"] = new Way(0.08f, 0.012f),
            ["reeds"] = new Way(0.16f, 0.015f),
            ["bushes"] = new Way(0.035f, 0.012f),
            ["oak"] = new Way(0.1f, 0.03f, 1f),
            ["birch"] = new Way(0.2f, 0.03f, 0.5f),
            ["pine"] = new Way(0.18f, 0.025f, 0.6f),
            ["willow"] = new Way(0.1f, 0.12f, 1.7f, true),
            ["dead_tree"] = new Way(0.05f, 0f),
            // These stay still, but they must say so: Undergrowth puts them together with the others,
            // and Unity makes up numbers for a shape that has none.
            ["rocks"] = new Way(0f, 0f),
            ["logs"] = new Way(0f, 0f),
            ["lilies"] = new Way(0f, 0f),
        };

        /// <summary>Everything that moves.</summary>
        public static IEnumerable<string> Models => Ways.Where(way => way.Value.Top > 0f).Select(way => way.Key);

        public static void Put(string model, Mesh mesh)
        {
            if (!Ways.TryGetValue(model, out var way)) return;
            var high = mesh.bounds.max.y;
            mesh.SetUVs(1, mesh.vertices.Select(corner => For(way, corner, high)).ToList());
        }

        static Vector2 For(Way way, Vector3 corner, float high)
        {
            // Nothing at the ground, and more and more towards the top, like something that bends.
            var up = Mathf.Clamp01(corner.y / high);
            // Short grass does not go as far as long grass.
            var bend = Mathf.Min(way.Top, high * 0.22f) * Mathf.Pow(up, 1.6f);
            var outside = way.Wood > 0f ? Mathf.InverseLerp(way.Wood, way.Wood * 1.8f, new Vector2(corner.x, corner.z).magnitude) : 1f;
            // The roots are far from the middle too, but they are low.
            var loose = way.Hangs ? 1f - 0.85f * up : up;
            if (corner.y < 0.6f && way.Wood > 0f) loose = 0f;
            return new Vector2(bend, way.Leaves * outside * loose);
        }
    }
}
