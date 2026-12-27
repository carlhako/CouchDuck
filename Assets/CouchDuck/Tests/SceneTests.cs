using System;
using System.Linq;
using CouchDuck.Editor;
using CouchDuck.Game.Boot;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem.XR;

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

        static void WithBoot(Action<GameBoot> check)
        {
            var scene = EditorSceneManager.OpenPreviewScene(SceneBuilder.ScenePath);
            try
            {
                check(scene.GetRootGameObjects().Select(o => o.GetComponent<GameBoot>()).Single(b => b != null));
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }
    }
}
