using System.Collections.Generic;
using System.Linq;
using CouchDuck.Editor;
using CouchDuck.Game.Ducks;
using CouchDuck.Game.World;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace CouchDuck.Tests
{
    /// <summary>Checks what you see where the land around the lake ends.</summary>
    public class FarViewTests
    {
        static IEnumerable<Mesh> Hills => AssetDatabase.LoadAssetAtPath<GameObject>("Assets/CouchDuck/Models/hills.fbx")
            .GetComponentsInChildren<MeshFilter>().Select(part => part.sharedMesh);

        // Looks up from the ground in every direction. Once you see sky there must be only sky above it, and that must not start too low.
        [Test]
        public void Hills_all_the_way_around_and_no_gap_below_their_tops()
        {
            var made = new GameObject("Test hills") { hideFlags = HideFlags.HideAndDontSave };
            try
            {
                var land = Hills.Append(TestLake.Part("Land")).Append(TestLake.Part("Water")).Select(mesh =>
                {
                    var part = made.AddComponent<MeshCollider>();
                    part.sharedMesh = mesh;
                    return part;
                }).ToArray();
                Physics.SyncTransforms();

                for (var degrees = 0; degrees < 360; degrees++)
                {
                    var skyFrom = float.NaN;
                    for (var up = -2f; up < 16f; up += 0.2f)
                    {
                        var sight = new Ray(SceneBuilder.EyePoint, Quaternion.Euler(-up, degrees, 0f) * Vector3.forward);
                        var sky = !land.Any(part => part.Raycast(sight, out _, FarViewBuilder.Sight));
                        if (sky && float.IsNaN(skyFrom)) skyFrom = up;
                        if (!sky) Assert.That(float.IsNaN(skyFrom), $"a gap {skyFrom:0.0} degrees up, {degrees} degrees to the right");
                    }

                    // Low enough that most ducks have the sky behind them.
                    Assert.That(skyFrom, Is.InRange(3f, 11f), $"{degrees} degrees to the right");
                }
            }
            finally
            {
                Object.DestroyImmediate(made);
            }
        }

        [Test]
        public void Every_camera_sees_the_last_hills()
        {
            var furthest = Hills.Max(mesh => mesh.vertices.Max(corner => Vector3.Distance(corner, SceneBuilder.EyePoint)));
            var scene = EditorSceneManager.OpenPreviewScene(SceneBuilder.ScenePath);
            try
            {
                var cameras = scene.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<Camera>(true)).ToArray();
                Assert.That(cameras, Is.Not.Empty);
                foreach (var camera in cameras) Assert.That(camera.farClipPlane, Is.GreaterThan(furthest), camera.name);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        [Test]
        public void No_duck_ever_flies_into_the_haze()
        {
            foreach (var duck in TestContent.Real().Ducks.Where(d => !d.splats))
                for (var seed = 0; seed < 300; seed++)
                {
                    var path = new FlightPath(duck.flight, seed);
                    for (var i = 0; i <= 40; i++)
                        Assert.That(Vector3.Distance(path.At(path.Length * i / 40f).position, SceneBuilder.EyePoint), Is.LessThan(LookPaint.HazeFrom), duck.id);
                }
        }
    }
}
