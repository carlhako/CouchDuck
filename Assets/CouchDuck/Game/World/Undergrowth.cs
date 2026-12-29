using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace CouchDuck.Game.World
{
    /// <summary>Grass, reeds and everything else that is small and there are thousands of. The scene only knows what stands where.
    /// When the game starts it all becomes a few big shapes, because thousands of small ones would be slow to draw.</summary>
    public sealed class Undergrowth : MonoBehaviour
    {
        [Serializable]
        public struct Shape
        {
            public string name;
            public Mesh mesh;
            public bool shadow;
        }

        [Serializable]
        public struct Plant
        {
            public int shape;
            public Vector3 place;
            public float turn, size;

            public Matrix4x4 Pose => Matrix4x4.TRS(place, Quaternion.Euler(0f, turn, 0f), Vector3.one * size);
        }

        /// <summary>Like the slices of a cake with the couch in the middle, so what is behind you is not drawn.</summary>
        public const int Slices = 8;

        [SerializeField] Material material;
        [SerializeField] Shape[] shapes;
        [SerializeField] Plant[] plants;

        public Shape[] Shapes => shapes;
        public Plant[] Plants => plants;

        public void Configure(Material look, Shape[] kinds, Plant[] all)
        {
            material = look;
            shapes = kinds;
            plants = all;
        }

        void Awake() => Grow();

        public void Grow()
        {
            foreach (var group in plants.GroupBy(plant => (slice: Slice(plant.place), shapes[plant.shape].shadow)))
            {
                var parts = group.Select(plant => new CombineInstance { mesh = shapes[plant.shape].mesh, transform = plant.Pose }).ToArray();
                // More corners than fit in the usual small numbers.
                var mesh = new Mesh { name = "Undergrowth", indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
                mesh.CombineMeshes(parts);

                var slice = new GameObject($"Slice {group.Key.slice}") { hideFlags = HideFlags.DontSave };
                slice.transform.SetParent(transform, false);
                slice.AddComponent<MeshFilter>().sharedMesh = mesh;
                var look = slice.AddComponent<MeshRenderer>();
                look.sharedMaterial = material;
                look.shadowCastingMode = group.Key.shadow ? ShadowCastingMode.On : ShadowCastingMode.Off;
            }
        }

        void OnDestroy()
        {
            foreach (var slice in GetComponentsInChildren<MeshFilter>())
                if (Application.isPlaying) Destroy(slice.sharedMesh);
                else DestroyImmediate(slice.sharedMesh);
        }

        static int Slice(Vector3 place) =>
            Mathf.FloorToInt(Mathf.Repeat(Mathf.Atan2(place.x, place.z) * Mathf.Rad2Deg, 360f) / 360f * Slices) % Slices;
    }
}
