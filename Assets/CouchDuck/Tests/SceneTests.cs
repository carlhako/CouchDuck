using System;
using System.Linq;
using CouchDuck.Editor;
using CouchDuck.Game.Audio;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Ducks;
using CouchDuck.Game.Weapons;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using UnityEngine.SceneManagement;

namespace CouchDuck.Tests
{
    public class SceneTests
    {
        [Test]
        public void Game_scene_is_the_only_scene_in_the_build()
        {
            Assert.That(EditorBuildSettings.scenes.Select(s => s.path), Is.EqualTo(new[] { SceneBuilder.ScenePath }));
        }

        [Test]
        public void Boot_has_both_rigs_and_both_start_off() => WithBoot(boot =>
        {
            foreach (var rig in new[] { boot.VrRig, boot.MouseRig })
            {
                Assert.That(rig, Is.Not.Null);
                Assert.That(rig.activeSelf, Is.False);
                Assert.That(rig.GetComponentsInChildren<Camera>(true), Has.Length.EqualTo(1));
            }
        });

        [Test]
        public void Hands_point_like_a_pistol_not_along_the_handle() => WithBoot(boot =>
        {
            var rotations = boot.VrRig.GetComponentsInChildren<TrackedPoseDriver>(true)
                .Where(d => d.GetComponent<Camera>() == null)
                .Select(d => d.rotationInput.action.bindings.Single().path);
            Assert.That(rotations, Is.EquivalentTo(new[]
            {
                "<XRController>{LeftHand}/pointerRotation",
                "<XRController>{RightHand}/pointerRotation",
            }));
        });

        [Test]
        public void The_pistol_waits_in_its_slot_within_reach() => WithScene(scene =>
        {
            var armoury = Find<Armoury>(scene);
            var pistol = armoury.Guns.Single();
            Assert.That(pistol.Runner, Is.EqualTo(Find<HuntRunner>(scene)));
            Assert.That(pistol.transform.parent, Is.EqualTo(pistol.Slot));
            Assert.That(pistol.transform.localPosition, Is.EqualTo(Vector3.zero));
            Assert.That(Vector3.Distance(pistol.transform.position, SceneBuilder.EyePoint), Is.LessThan(0.75f));
        });

        [Test]
        public void Every_gun_has_all_its_sounds() => WithScene(scene =>
        {
            foreach (var gun in Find<Armoury>(scene).Guns)
                Assert.That(gun.GetComponent<GunSounds>().Clips, Has.All.Not.Null, gun.name);
        });

        [Test]
        public void Every_duck_in_the_content_can_be_seen_shot_and_heard() => WithScene(scene =>
        {
            var templates = Find<DuckFlock>(scene).Templates;
            var ids = ContentReader.Read(Json("weapons"), Json("ducks"), Json("levels"), Json("scoring"), Json("controls")).Ducks.Select(d => d.id);
            Assert.That(templates.Select(t => t.Type), Is.EquivalentTo(ids));
            foreach (var duck in templates)
            {
                Assert.That(duck.gameObject.activeSelf, Is.False, duck.Type);
                Assert.That(duck.GetComponent<DuckTarget>(), Is.Not.Null, duck.Type);
                Assert.That(duck.GetComponent<Collider>(), Is.Not.Null, duck.Type);
                Assert.That(duck.Quack, Is.Not.Null, duck.Type);
            }

            Assert.That(Find<DuckPop>(scene).Pop, Is.Not.Null);
            Assert.That(Find<WaveSounds>(scene).Clips, Has.All.Not.Null);
            Assert.That(Find<ComboSounds>(scene).Bell, Is.Not.Null);
        });

        static string Json(string file) => System.IO.File.ReadAllText($"Assets/CouchDuck/Content/{file}.json");

        [Test]
        public void Every_hand_can_take_guns() => WithScene(scene =>
        {
            var hands = Find<Armoury>(scene).Hands;
            Assert.That(hands.Select(h => h.name), Is.EquivalentTo(new[] { "Left hand", "Right hand", "Hand" }));
            Assert.That(hands.Where(h => h.ReachesEverything).Select(h => h.name), Is.EqualTo(new[] { "Hand" }));
        });

        static T Find<T>(Scene scene) where T : Component =>
            scene.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<T>(true)).Single();

        static void WithBoot(Action<GameBoot> check) => WithScene(scene => check(Find<GameBoot>(scene)));

        static void WithScene(Action<Scene> check)
        {
            var scene = EditorSceneManager.OpenPreviewScene(SceneBuilder.ScenePath);
            try
            {
                check(scene);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }
    }
}
