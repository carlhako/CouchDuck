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
    /// <summary>Checks the grass, reeds, rocks and so on that UndergrowthBuilder put in the game scene.</summary>
    public class UndergrowthTests
    {
        Scene scene;
        Undergrowth undergrowth;

        [OneTimeSetUp]
        public void Open()
        {
            scene = EditorSceneManager.OpenPreviewScene(SceneBuilder.ScenePath);
            undergrowth = scene.GetRootGameObjects().Single(o => o.name == "Undergrowth").GetComponent<Undergrowth>();
        }

        [OneTimeTearDown]
        public void Close() => EditorSceneManager.ClosePreviewScene(scene);

        string Name(Undergrowth.Plant plant) => $"{undergrowth.Shapes[plant.shape].name} at {plant.place}";

        // As big as it can get, whichever way it is turned.
        Bounds Room(Undergrowth.Plant plant)
        {
            var shape = undergrowth.Shapes[plant.shape].mesh.bounds;
            var reach = new Vector2(Mathf.Max(-shape.min.x, shape.max.x), Mathf.Max(-shape.min.z, shape.max.z)).magnitude;
            var room = new Bounds();
            room.SetMinMax(plant.place + new Vector3(-reach, shape.min.y, -reach) * plant.size, plant.place + new Vector3(reach, shape.max.y, reach) * plant.size);
            return room;
        }

        [Test]
        public void Every_shape_is_used()
        {
            for (var i = 0; i < undergrowth.Shapes.Length; i++)
                Assert.That(undergrowth.Plants.Any(plant => plant.shape == i), undergrowth.Shapes[i].name);
        }

        [Test]
        public void Lily_pads_float_and_everything_else_stands_on_the_ground()
        {
            using var made = TestLake.Real();
            foreach (var plant in undergrowth.Plants)
            {
                var ground = made.Lake.At(plant.place);
                var floats = undergrowth.Shapes[plant.shape].name.StartsWith("lilies");
                if (floats) Assert.That(ground.Water, Name(plant));
                Assert.That(plant.place.y, Is.EqualTo(floats ? Lake.WaterHeight : ground.Height - ground.Depth).Within(0.01f), Name(plant));
            }
        }

        [Test]
        public void Nothing_in_front_reaches_as_high_as_your_eyes()
        {
            foreach (var plant in undergrowth.Plants)
            {
                var flat = new Vector2(plant.place.x, plant.place.z);
                if (flat.magnitude > UndergrowthBuilder.FrontMetres - 0.1f) continue;
                if (Vector2.Angle(Vector2.up, flat) > UndergrowthBuilder.FrontDegrees - 0.1f) continue;
                Assert.That(Room(plant).max.y, Is.LessThan(SceneBuilder.EyePoint.y - 0.1f), Name(plant));
            }
        }

        [Test]
        public void Nothing_ever_hides_a_duck()
        {
            // Ducks fly higher than your eyes, so you look over everything lower than those.
            var tall = undergrowth.Plants.Select(Room).Where(room => room.max.y > SceneBuilder.EyePoint.y).ToArray();
            foreach (var duck in TestContent.Real().Ducks.Where(d => !d.splats))
                for (var seed = 0; seed < 300; seed++)
                {
                    var path = new FlightPath(duck.flight, seed);
                    for (var i = 0; i <= 40; i++)
                    {
                        var place = path.At(path.Length * i / 40f).position;
                        Assert.That(place.y > SceneBuilder.EyePoint.y, "a duck flies lower than your eyes, this test needs every plant now");
                        var sight = new Ray(SceneBuilder.EyePoint, place - SceneBuilder.EyePoint);
                        var far = Vector3.Distance(place, SceneBuilder.EyePoint);
                        foreach (var room in tall)
                            if (room.IntersectRay(sight, out var at) && at < far) Assert.Fail($"{duck.id} at {place}, behind the plant at {room.center}");
                    }
                }
        }

        [Test]
        public void Nothing_grows_through_the_couch_or_the_tv()
        {
            foreach (var name in new[] { "Couch", "TV" })
            {
                var parts = scene.GetRootGameObjects().Single(o => o.name == name).GetComponentsInChildren<MeshRenderer>();
                foreach (var plant in undergrowth.Plants)
                    foreach (var part in parts)
                    {
                        var box = part.bounds;
                        var inside = plant.place.x > box.min.x && plant.place.x < box.max.x && plant.place.z > box.min.z && plant.place.z < box.max.z;
                        Assert.That(inside, Is.False, $"{Name(plant)} in {name}, {part.name}");
                    }
            }
        }

        [Test]
        public void It_becomes_a_few_shapes_that_are_not_too_heavy()
        {
            var wanted = undergrowth.Plants.Sum(plant => (long)undergrowth.Shapes[plant.shape].mesh.GetIndexCount(0));
            // Two for each slice: with a shadow and without.
            undergrowth.Grow();
            var made = undergrowth.GetComponentsInChildren<MeshFilter>();
            try
            {
                Assert.That(made.Length, Is.InRange(1, 2 * Undergrowth.Slices));
                var corners = made.Sum(part => (long)part.sharedMesh.GetIndexCount(0));
                Assert.That(corners, Is.EqualTo(wanted));
                // With 474,000 tools/speed.ps1 measured no difference. Measure again before raising this.
                Assert.That(corners / 3, Is.LessThan(500000));
            }
            finally
            {
                foreach (var part in made)
                {
                    Object.DestroyImmediate(part.sharedMesh);
                    Object.DestroyImmediate(part.gameObject);
                }
            }
        }
    }
}
