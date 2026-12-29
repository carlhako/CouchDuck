using System.Linq;
using CouchDuck.Core.Content;
using CouchDuck.Editor;
using CouchDuck.Game.Audio;
using CouchDuck.Game.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace CouchDuck.Tests
{
    public class LookTests
    {
        static Look Of(string id) => new Look(TestContent.Real().Look(id));

        [Test]
        public void Every_look_is_used_by_a_level()
        {
            var content = TestContent.Real();
            Assert.That(content.Looks.Select(look => look.id), Is.EquivalentTo(content.Levels.Select(level => level.look).Distinct()));
        }

        [Test]
        public void The_sun_is_where_the_numbers_say()
        {
            var def = new LookDef { sunDegrees = 90f, sunHeight = 30f };
            var way = new Look(def).SunWay;
            Assert.That(Vector3.Distance(way, new Vector3(Mathf.Cos(30f * Mathf.Deg2Rad), 0.5f, 0f)), Is.LessThan(0.001f));
        }

        // Shadows that race over the ground would make you dizzy.
        [Test]
        public void The_sun_never_moves_while_it_shines()
        {
            Look from = Of("dawn"), to = Of("sunset");
            for (var share = 0f; share <= 1f; share += 0.01f)
            {
                var now = Look.Between(from, to, share);
                var stays = Vector3.Angle(now.SunWay, from.SunWay) < 0.1f || Vector3.Angle(now.SunWay, to.SunWay) < 0.1f;
                Assert.That(stays, $"{share}");
                if (Mathf.Abs(share - 0.5f) < 0.01f) Assert.That(now.SunStrength, Is.LessThan(0.05f));
            }
        }

        [Test]
        public void A_change_begins_and_ends_with_the_looks_themselves()
        {
            Look from = Of("sunset"), to = Of("storm");
            Assert.That(Look.Between(from, to, 0f).SunStrength, Is.EqualTo(from.SunStrength).Within(0.001f));
            Assert.That(Look.Between(from, to, 1f).SunStrength, Is.EqualTo(to.SunStrength).Within(0.001f));
            Assert.That(Look.Between(from, to, 1f).Rain, Is.EqualTo(to.Rain).Within(0.001f));
            Assert.That(Look.Between(from, to, 0f).SkyLow, Is.EqualTo(from.SkyLow));
        }

        // More than three flashes a second can make people ill.
        [Test]
        public void Lightning_flickers_only_twice_and_is_gone_at_the_end()
        {
            var peaks = 0;
            for (var age = 0f; age < 2f; age += 0.005f)
            {
                float before = FlashMotion.At(age - 0.005f), now = FlashMotion.At(age), after = FlashMotion.At(age + 0.005f);
                Assert.That(now, Is.InRange(0f, 1f));
                if (now > before && now >= after) peaks++;
            }

            Assert.That(peaks, Is.EqualTo(2));
            Assert.That(FlashMotion.At(0f), Is.Zero);
            Assert.That(FlashMotion.At(FlashMotion.Seconds), Is.Zero);
        }

        [Test]
        public void The_scene_has_weather_with_all_its_sounds()
        {
            var scene = EditorSceneManager.OpenPreviewScene(SceneBuilder.ScenePath);
            try
            {
                var root = scene.GetRootGameObjects().Single(o => o.name == "Weather");
                Assert.That(root.GetComponent<Weather>(), Is.Not.Null);
                Assert.That(root.GetComponent<StormSounds>().Clips, Has.All.Not.Null);
                Assert.That(root.GetComponentInChildren<Rain>().GetComponent<MeshRenderer>().sharedMaterial.shader.name, Is.EqualTo("CouchDuck/Rain"));
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }
    }
}
