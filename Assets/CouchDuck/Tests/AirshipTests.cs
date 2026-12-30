using System;
using System.Linq;
using CouchDuck.Editor;
using CouchDuck.Game.Ducks;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CouchDuck.Tests
{
    /// <summary>The blimp in the game scene: its targets, its parts and its sounds.</summary>
    public class AirshipTests
    {
        Scene scene;
        DuckView blimp;
        DuckTarget target;

        [OneTimeSetUp]
        public void Open()
        {
            scene = EditorSceneManager.OpenPreviewScene(SceneBuilder.ScenePath);
            blimp = Find<DuckFlock>().Templates.Single(duck => duck.Type == "blimp");
            target = blimp.GetComponent<DuckTarget>();
        }

        [OneTimeTearDown]
        public void Close() => EditorSceneManager.ClosePreviewScene(scene);

        T Find<T>() where T : Component => scene.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<T>(true)).Single();

        static void SameWay(Vector3 a, Vector3 b, float within, string what) => Assert.That(Vector3.Distance(a, b), Is.LessThan(within), what);

        [Test]
        public void Airships_and_only_those_have_targets()
        {
            foreach (var duck in Find<DuckFlock>().Templates)
            {
                var airship = TestContent.Real().Duck(duck.Type).airship;
                Assert.That(duck.GetComponent<Airship>() != null, Is.EqualTo(airship), duck.Type);
                Assert.That(duck.GetComponent<DuckTarget>().Targets.middles.Length > 0, Is.EqualTo(airship), duck.Type);
            }
        }

        // They are painted by art/models/blimp.py and placed by AirshipBuilder, so one can move without the other.
        [Test]
        public void You_hit_the_targets_where_you_see_them()
        {
            var (middles, radius) = target.Targets;
            var points = blimp.transform.Find("Model/Targets").GetComponent<MeshFilter>().sharedMesh.vertices;
            var groups = points.GroupBy(p => Enumerable.Range(0, middles.Length).OrderBy(i => Vector3.Distance(p, middles[i])).First()).ToArray();
            Assert.That(groups, Has.Length.EqualTo(middles.Length));
            foreach (var group in groups)
            {
                var bounds = new Bounds(group.First(), Vector3.zero);
                foreach (var point in group) bounds.Encapsulate(point);
                SameWay(bounds.center, middles[group.Key], 0.15f, $"target {group.Key}");
                Assert.That(bounds.extents.z, Is.EqualTo(radius).Within(0.05f), $"target {group.Key}");
            }
        }

        [Test]
        public void Only_the_targets_on_your_side_count()
        {
            var (middles, radius) = target.Targets;
            foreach (var middle in middles)
            {
                var at = blimp.transform.TransformPoint(middle);
                var outwards = new Vector3(Mathf.Sign(middle.x), 0f, 0f);
                Assert.That(target.IsHeadshot(new Ray(at + outwards * 20f, -outwards), 0f), Is.True);
                Assert.That(target.IsHeadshot(new Ray(at + outwards * 20f + Vector3.forward * (radius * 0.9f), -outwards), 0f), Is.True);
                Assert.That(target.IsHeadshot(new Ray(at + outwards * 20f + Vector3.up * (radius * 1.2f), -outwards), 0f), Is.False);
            }

            // Straight at the nose there is nothing to hit.
            Assert.That(target.IsHeadshot(new Ray(blimp.transform.position + Vector3.forward * 20f, Vector3.back), 0f), Is.False);
        }

        // What the couch sees of it, all the way across. Without this the boss could not be beaten by anyone.
        [Test]
        public void You_can_see_targets_for_most_of_every_flight()
        {
            var flight = TestContent.Real().Duck("blimp").flight;
            for (var seed = 0; seed < 100; seed++)
            {
                var path = new FlightPath(flight, seed);
                var seen = Enumerable.Range(0, 41).Count(i =>
                {
                    var pose = path.At(path.Length * i / 40f);
                    return target.Targets.middles.Any(middle =>
                    {
                        var sight = (pose.position + pose.rotation * middle - SceneBuilder.EyePoint).normalized;
                        return Vector3.Dot(pose.rotation * new Vector3(middle.x, middle.y, 0f).normalized, sight) < -0.5f;
                    });
                });
                Assert.That(seen, Is.GreaterThan(25), $"seed {seed}");
            }
        }

        [Test]
        public void It_has_everything_an_airship_needs()
        {
            var ship = blimp.GetComponent<Airship>();
            Assert.That(ship.Propeller, Is.Not.Null);
            Assert.That(ship.Plasters, Is.Not.Null);
            Assert.That((ship.Engine.clip != null, ship.Engine.loop), Is.EqualTo((true, true)));
            Assert.That(Find<AirshipEffects>().Clips, Has.All.Not.Null);
            Assert.That(blimp.GetComponentsInChildren<Collider>(true), Has.Length.EqualTo(3), "hull, head and gondola");
            // The ducks come out under the gondola, not through the hull.
            Assert.That(blimp.transform.InverseTransformPoint(blimp.Hatch).y, Is.LessThan(-3f));
        }
    }
}
