using System.Linq;
using CouchDuck.Editor;
using CouchDuck.Game.Ducks;
using CouchDuck.Game.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CouchDuck.Tests
{
    /// <summary>Checks the trees that TreeBuilder planted in the game scene.</summary>
    public class TreeTests
    {
        Scene scene;
        MeshRenderer[] trees;

        [OneTimeSetUp]
        public void Open()
        {
            scene = EditorSceneManager.OpenPreviewScene(SceneBuilder.ScenePath);
            trees = scene.GetRootGameObjects().Single(o => o.name == "Trees").GetComponentsInChildren<MeshRenderer>();
        }

        [OneTimeTearDown]
        public void Close() => EditorSceneManager.ClosePreviewScene(scene);

        [Test]
        public void Every_kind_is_there_close_by_and_far_away()
        {
            foreach (var kind in TreeBuilder.Kinds)
            {
                var shapes = trees.Where(tree => tree.name == kind).Select(tree => tree.GetComponent<MeshFilter>().sharedMesh.name).Distinct();
                Assert.That(shapes, Is.EquivalentTo(new[] { "Tree", "Simple" }), kind);
            }
        }

        [Test]
        public void Every_tree_stands_on_dry_land()
        {
            using var made = TestLake.Real();
            foreach (var tree in trees)
            {
                var foot = tree.transform.position;
                var ground = made.Lake.At(foot);
                Assert.That(ground.Water, Is.False, $"{tree.name} at {foot}");
                Assert.That(foot.y, Is.EqualTo(ground.Height).Within(0.01f), $"{tree.name} at {foot}");
            }
        }

        [Test]
        public void No_tree_ever_hides_a_duck()
        {
            var shapes = trees.Select(tree => tree.bounds).ToArray();
            foreach (var duck in TestContent.Real().Ducks.Where(d => !d.splats))
                for (var seed = 0; seed < 300; seed++)
                {
                    var path = new FlightPath(duck.flight, seed);
                    for (var i = 0; i <= 40; i++)
                    {
                        var place = path.At(path.Length * i / 40f).position;
                        var sight = new Ray(SceneBuilder.EyePoint, place - SceneBuilder.EyePoint);
                        var far = Vector3.Distance(place, SceneBuilder.EyePoint);
                        // Millions of checks, so it only makes a message when there is something to say.
                        foreach (var shape in shapes)
                            if (shape.IntersectRay(sight, out var at) && at < far) Assert.Fail($"{duck.id} at {place}, behind the tree at {shape.center}");
                    }
                }
        }

        // The couch has to stay free, and so do the hands of whoever sits on it.
        [Test]
        public void No_tree_hangs_over_the_couch()
        {
            foreach (var tree in trees)
                Assert.That(tree.bounds.SqrDistance(SceneBuilder.EyePoint), Is.GreaterThan(5f * 5f), $"{tree.name} at {tree.transform.position}");
        }

        // Far trees cost next to nothing this way, and there are a lot of them.
        [Test]
        public void Only_close_trees_have_details_and_shadows()
        {
            foreach (var tree in trees)
            {
                var close = new Vector2(tree.transform.position.x, tree.transform.position.z).magnitude < TreeBuilder.SimpleFrom;
                Assert.That(tree.GetComponent<MeshFilter>().sharedMesh.name, Is.EqualTo(close ? "Tree" : "Simple"));
                Assert.That(tree.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.Off, Is.EqualTo(close));
                Assert.That(tree.GetComponent<MeshCollider>() != null, Is.EqualTo(close));
            }
        }
    }
}
