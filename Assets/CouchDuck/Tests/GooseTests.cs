using System.Linq;
using CouchDuck.Core;
using CouchDuck.Editor;
using CouchDuck.Game.Ducks;
using CouchDuck.Game.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CouchDuck.Tests
{
    /// <summary>Mother Goose and her eggs in the game scene.</summary>
    public class GooseTests
    {
        Scene scene;
        DuckView view;
        Goose goose;

        [OneTimeSetUp]
        public void Open()
        {
            scene = EditorSceneManager.OpenPreviewScene(SceneBuilder.ScenePath);
            view = Duck("goose");
            goose = view.GetComponent<Goose>();
        }

        [OneTimeTearDown]
        public void Close() => EditorSceneManager.ClosePreviewScene(scene);

        T Find<T>() where T : Component => scene.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<T>(true)).Single();
        DuckView Duck(string type) => Find<DuckFlock>().Templates.Single(duck => duck.Type == type);

        [Test]
        public void Bosses_that_honk_and_only_those_have_thick_feathers_and_a_beak_that_opens()
        {
            foreach (var duck in Find<DuckFlock>().Templates)
            {
                var honks = TestContent.Real().Duck(duck.Type).Honks;
                Assert.That(duck.GetComponent<Goose>() != null, Is.EqualTo(honks), duck.Type);
                Assert.That(duck.Thick, Is.EqualTo(honks), duck.Type);
            }
        }

        [Test]
        public void She_and_her_eggs_have_everything_they_need()
        {
            Assert.That(goose.Head, Is.Not.Null);
            // They have to turn along with her head.
            foreach (var part in new[] { goose.Jaw, goose.Bruises.transform, goose.Glow.transform }) Assert.That(part.parent, Is.EqualTo(goose.Head), part.name);
            Assert.That(goose.Throat, Is.Not.Null);
            Assert.That(Find<GooseEffects>().Clips, Has.All.Not.Null);
            Assert.That(Find<GooseEffects>().Bolt.Line.enabled, Is.False);
            Assert.That(Find<EggEffects>().Sound, Is.Not.Null);
            Assert.That(Duck("egg").GetComponent<LeaderGlow>().Glow, Is.Not.Null);
            Assert.That(view.GetComponentsInChildren<Collider>(true), Has.Length.EqualTo(3), "body, head and basket");
            Assert.That(view.transform.InverseTransformPoint(view.Hatch).y, Is.LessThan(-2f), "the eggs come out of the basket");
        }

        // The head turns around the middle of what you have to hit, so the beak can never leave it.
        [Test]
        public void Her_head_turns_around_the_place_you_shoot_at()
        {
            var (middle, radius) = view.GetComponent<DuckTarget>().HeadShape;
            Assert.That(Vector3.Distance(view.transform.InverseTransformPoint(goose.Head.position), middle), Is.LessThan(0.01f));
            Assert.That(Vector3.Distance(goose.Mouth, goose.Head.position), Is.LessThan(radius * 1.1f));
        }

        [Test]
        public void The_honk_lasts_as_long_as_its_sound()
        {
            var honk = TestContent.Real().Duck("goose").honk;
            var clips = Find<GooseEffects>().Clips;
            Assert.That(clips[0].length, Is.EqualTo(honk.breathSeconds).Within(0.1f));
            // The echo comes after it.
            Assert.That(clips[1].length, Is.InRange(honk.honkSeconds, honk.honkSeconds + 1f));
        }

        // Without this nobody could beat her, whatever the gun. Only honks in front of you and at full size count.
        [Test]
        public void She_honks_often_enough_on_every_flight()
        {
            var content = TestContent.Real();
            var def = content.Duck("goose");
            foreach (var wave in content.AllLevels.SelectMany(level => level.waves).Where(wave => wave.boss == "goose"))
                for (var seed = 0; seed < 100; seed++)
                {
                    var path = new FlightPath(def.flight, seed);
                    var speed = def.flight.speed * wave.duckSpeed;
                    var honks = 0;
                    for (var start = def.honk.restSeconds + def.honk.breathSeconds; (start + def.honk.honkSeconds) * speed < path.Length; start += def.honk.Round)
                        if (path.SizeAt(start * speed) >= 0.95f && path.SizeAt((start + def.honk.honkSeconds) * speed) >= 0.95f) honks++;
                    Assert.That(honks * def.honk.mostHits, Is.GreaterThanOrEqualTo(def.health * 1.3f), $"seed {seed}, speed {wave.duckSpeed}");
                }
        }

        [Test]
        public void An_egg_is_close_enough_to_hurt_her_for_a_moment_and_then_no_longer()
        {
            var content = TestContent.Real();
            var (egg, def) = (content.Duck("egg"), content.Duck("goose"));
            var seconds = new System.Collections.Generic.List<float>();
            for (var seed = 0; seed < 100; seed++)
            {
                var hers = new FlightPath(def.flight, seed);
                var middle = hers.Length * (0.25f + 0.5f * seed / 100f);
                var pose = hers.At(middle);
                var path = new FlightPath(egg.flight, seed + 7, pose.position + pose.rotation * view.transform.InverseTransformPoint(view.Hatch));
                var near = 0f;
                while (near < 10f && Vector3.Distance(path.At(near * egg.flight.speed).position, hers.At(middle + near * def.flight.speed).position) <= egg.blastReach) near += 0.05f;
                seconds.Add(near);
            }

            Assert.That(seconds.Min(), Is.GreaterThan(0.7f), "time to aim");
            Assert.That(seconds.Average(), Is.InRange(1f, egg.hatch.seconds * 0.75f), "you have to be quick");
        }
    }
}
