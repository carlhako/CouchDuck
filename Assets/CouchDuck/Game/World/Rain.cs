using System.Collections.Generic;
using UnityEngine;

namespace CouchDuck.Game.World
{
    /// <summary>Makes the streaks of the rain once. Shaders/Rain.shader lets them fall.</summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class Rain : MonoBehaviour
    {
        const int Streaks = 5000;
        // Metres from the couch to each side.
        const float Reach = 17f;

        [SerializeField] Weather weather;

        MeshRenderer look;
        Mesh mesh;

        public void Configure(Weather source) => weather = source;

        void Awake()
        {
            look = GetComponent<MeshRenderer>();
            GetComponent<MeshFilter>().sharedMesh = mesh = Make();
        }

        void Update() => look.enabled = weather.Now.Rain > 0.01f;

        void OnDestroy() => Destroy(mesh);

        public static Mesh Make()
        {
            var random = new System.Random(3);
            float Pick() => (float)random.NextDouble();
            var corners = new List<Vector3>();
            var parts = new List<Vector3>();
            var sides = new List<int>();
            for (var i = 0; i < Streaks; i++)
            {
                var at = new Vector3((Pick() * 2f - 1f) * Reach, Pick(), (Pick() * 2f - 1f) * Reach);
                var first = corners.Count;
                foreach (var (side, end) in new[] { (-1f, 0f), (1f, 0f), (1f, 1f), (-1f, 1f) })
                {
                    corners.Add(at);
                    parts.Add(new Vector3(side, end, (i + 0.5f) / Streaks));
                }

                sides.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
            }

            var made = new Mesh { name = "Rain", hideFlags = HideFlags.DontSave };
            made.SetVertices(corners);
            made.SetUVs(0, parts);
            made.SetTriangles(sides, 0);
            // The shader moves them, and Unity does not know.
            made.bounds = new Bounds(Vector3.up * 5f, new Vector3(2f * Reach + 6f, 16f, 2f * Reach + 6f));
            return made;
        }
    }
}
