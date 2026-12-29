using System.Collections.Generic;
using System.Linq;
using CouchDuck.Editor;
using CouchDuck.Game.World;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace CouchDuck.Tests
{
    /// <summary>Checks how far plants may move in the wind. The moving itself is in Shaders/Plants.shader.</summary>
    public class WindTests
    {
        static IEnumerable<string> Models => PlantSway.Models;

        static Vector2[] Sway(Mesh mesh)
        {
            var all = new List<Vector2>();
            mesh.GetUVs(1, all);
            return all.ToArray();
        }

        [TestCaseSource(nameof(Models))]
        public void A_plant_stands_firm_at_the_ground_and_moves_a_little_at_the_top(string model)
        {
            foreach (var part in AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/CouchDuck/Models/{model}.fbx").GetComponentsInChildren<MeshFilter>())
            {
                var mesh = part.sharedMesh;
                var corners = mesh.vertices;
                var sway = Sway(mesh);
                Assert.That(sway, Has.Length.EqualTo(corners.Length), part.name);
                var top = mesh.bounds.max.y;
                for (var i = 0; i < corners.Length; i++)
                {
                    Assert.That(sway[i].x, Is.InRange(0f, 0.25f), part.name);
                    Assert.That(sway[i].y, Is.InRange(0f, 0.15f), part.name);
                    if (corners[i].y <= 0f) Assert.That(sway[i].x, Is.Zero, part.name);
                }

                // The nearer the top the further, and it never bends more than a third of how high it is.
                Assert.That(sway.Max(each => each.x), Is.InRange(0.02f, top / 3f), part.name);
            }
        }

        [Test]
        public void Everything_that_grows_is_drawn_with_the_wind()
        {
            var meshes = new Mesh[0];
            var scene = EditorSceneManager.OpenPreviewScene(SceneBuilder.ScenePath);
            try
            {
                var roots = scene.GetRootGameObjects();
                foreach (var tree in roots.Single(o => o.name == "Trees").GetComponentsInChildren<MeshRenderer>())
                    Assert.That(tree.sharedMaterial.shader.name, Is.EqualTo("CouchDuck/Plants"), tree.name);

                // How far each one moves must survive when they are all put together, and rocks must stay still.
                var undergrowth = roots.Single(o => o.name == "Undergrowth").GetComponent<Undergrowth>();
                foreach (var shape in undergrowth.Shapes) Assert.That(Sway(shape.mesh), Has.Length.EqualTo(shape.mesh.vertexCount), shape.name);
                var perShape = undergrowth.Shapes.Select(shape => Sway(shape.mesh).Sum(each => (double)each.x)).ToArray();
                var wanted = undergrowth.Plants.Sum(plant => perShape[plant.shape]);
                undergrowth.Grow();
                var made = undergrowth.GetComponentsInChildren<MeshRenderer>();
                foreach (var slice in made) Assert.That(slice.sharedMaterial.shader.name, Is.EqualTo("CouchDuck/Plants"));
                meshes = made.Select(slice => slice.GetComponent<MeshFilter>().sharedMesh).ToArray();
                Assert.That(meshes.Sum(mesh => Sway(mesh).Sum(each => (double)each.x)), Is.EqualTo(wanted).Within(wanted * 0.001));
            }
            finally
            {
                // Closing the scene leaves the shapes behind.
                foreach (var mesh in meshes) Object.DestroyImmediate(mesh);
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }
    }
}
