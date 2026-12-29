using System;
using CouchDuck.Game.World;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CouchDuck.Tests
{
    /// <summary>A lake to let things fall on, without the rest of the scene.</summary>
    sealed class TestLake : IDisposable
    {
        readonly GameObject made;

        public Lake Lake { get; }

        TestLake(Mesh land)
        {
            made = new GameObject("Test lake") { hideFlags = HideFlags.HideAndDontSave };
            var ground = made.AddComponent<MeshCollider>();
            ground.sharedMesh = land;
            Lake = made.AddComponent<Lake>();
            Lake.Configure(ground);
            Physics.SyncTransforms();
        }

        /// <summary>The one in the game.</summary>
        public static TestLake Real() => new TestLake(Part("Land"));

        /// <summary>Dry and flat, at height 0.</summary>
        public static TestLake Dry() => new TestLake(Resources.GetBuiltinResource<Mesh>("New-Plane.fbx"));

        public static Mesh Part(string name) => AssetDatabase.LoadAssetAtPath<GameObject>("Assets/CouchDuck/Models/lake.fbx")
            .transform.Find(name).GetComponent<MeshFilter>().sharedMesh;

        public void Dispose() => Object.DestroyImmediate(made);
    }
}
