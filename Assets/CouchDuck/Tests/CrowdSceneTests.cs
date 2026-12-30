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
    /// <summary>The Flock in the game scene.</summary>
    public class CrowdSceneTests
    {
        Scene scene;

        [OneTimeSetUp]
        public void Open() => scene = EditorSceneManager.OpenPreviewScene(SceneBuilder.ScenePath);

        [OneTimeTearDown]
        public void Close() => EditorSceneManager.ClosePreviewScene(scene);

        T Find<T>() where T : Component => scene.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<T>(true)).Single();
        DuckView Duck(string type) => Find<DuckFlock>().Templates.Single(duck => duck.Type == type);

        [Test]
        public void It_can_be_drawn_and_heard()
        {
            var boss = Find<CrowdBoss>();
            Assert.That(TestContent.Real().Duck(boss.Type).IsSwarm);
            Assert.That(boss.Parts, Has.Length.EqualTo(3).And.All.Not.Null);
            // Without it Unity refuses to draw them all in one go.
            Assert.That(boss.Material.enableInstancing);
            Assert.That(Find<CrowdSounds>().Clips, Has.All.Not.Null);
        }

        [Test]
        public void Nobody_sees_the_duck_in_the_middle_of_it() =>
            Assert.That(Duck("flock").GetComponentsInChildren<Renderer>(true).Select(part => part.enabled), Has.All.False);

        [Test]
        public void Its_leaders_glow()
        {
            var glow = Duck(TestContent.Real().Duck("flock").swarm.leader).GetComponent<LeaderGlow>();
            Assert.That(glow.Glow, Is.Not.Null);
        }

        // From one end of the marsh to the other, with every bird in it.
        [Test]
        public void All_of_it_stays_in_front_of_you_above_the_ground_and_out_of_the_haze()
        {
            var def = TestContent.Real().Duck("flock");
            var shapes = def.swarm.shapes.Select(shape => new CrowdShape(shape, def.swarm.birds, def.swarm.width)).ToArray();
            var edges = shapes.SelectMany(shape => shape.Places.Concat(shape.Leaders)).ToArray();
            for (var seed = 0; seed < 40; seed++)
            {
                var path = new FlightPath(def.flight, seed);
                for (var i = 0; i <= 20; i++)
                {
                    var metres = path.Length * i / 20f;
                    var middle = path.At(metres).position;
                    var facing = Quaternion.LookRotation(new Vector3(middle.x, 0f, middle.z));
                    foreach (var edge in edges)
                    {
                        var at = middle + facing * edge * path.SizeAt(metres);
                        var fromEye = at - SceneBuilder.EyePoint;
                        Assert.That(Mathf.Abs(Mathf.Atan2(fromEye.x, fromEye.z)) * Mathf.Rad2Deg, Is.LessThan(80f));
                        Assert.That(at.y, Is.GreaterThan(2f));
                        Assert.That(fromEye.magnitude, Is.InRange(12f, LookPaint.HazeFrom));
                    }
                }
            }
        }
    }
}
