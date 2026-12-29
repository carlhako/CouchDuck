using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CouchDuck.Tests
{
    /// <summary>Checks what Unity made of the models that art/make_model.py saved.</summary>
    public class ModelTests
    {
        const string Folder = "Assets/CouchDuck/Models";

        static IEnumerable<string> Names => Directory.GetFiles(Folder, "*.fbx").Select(Path.GetFileNameWithoutExtension);

        [Test]
        public void Every_model_has_a_script_and_the_other_way_round() =>
            Assert.That(Names, Is.EquivalentTo(Directory.GetFiles("art/models", "*.py").Select(Path.GetFileNameWithoutExtension)));

        // A part that arrives turned or scaled would flap or slide the wrong way.
        [TestCaseSource(nameof(Names))]
        public void Every_part_arrives_straight(string name)
        {
            foreach (var part in Load(name).GetComponentsInChildren<Transform>())
            {
                Assert.That(Quaternion.Angle(part.localRotation, Quaternion.identity), Is.LessThan(0.01f), part.name);
                Assert.That(Vector3.Distance(part.localScale, Vector3.one), Is.LessThan(0.0001f), part.name);
            }
        }

        [TestCaseSource(nameof(Names))]
        public void Every_model_stays_small(string name)
        {
            var kind = Regex.Match(File.ReadAllText($"art/models/{name}.py"), "KIND = \"([\\w ]+)\"").Groups[1].Value;
            var limit = Regex.Match(File.ReadAllText("art/make_model.py"), $"\"{kind}\": (\\d+)").Groups[1].Value;
            Assert.That(Meshes(name).Sum(m => m.triangles.Length / 3), Is.InRange(1, int.Parse(limit)));
        }

        [TestCaseSource(nameof(Names))]
        public void Every_colour_is_on_the_palette(string name)
        {
            var palette = new Texture2D(2, 2);
            palette.LoadImage(File.ReadAllBytes($"{Folder}/palette.png"));
            foreach (var mesh in Meshes(name))
            {
                Assert.That(mesh.subMeshCount, Is.EqualTo(1), mesh.name);
                Assert.That(mesh.uv, Has.Length.EqualTo(mesh.vertexCount), mesh.name);
                var colours = mesh.uv.Distinct().Select(uv => (Color32)palette.GetPixel((int)(uv.x * palette.width), (int)(uv.y * palette.height)));
                Assert.That(colours, Has.None.EqualTo(new Color32(255, 0, 255, 255)), mesh.name);
            }
            Object.DestroyImmediate(palette);
        }

        static GameObject Load(string name) => AssetDatabase.LoadAssetAtPath<GameObject>($"{Folder}/{name}.fbx");
        static IEnumerable<Mesh> Meshes(string name) => Load(name).GetComponentsInChildren<MeshFilter>().Select(f => f.sharedMesh);
    }
}
