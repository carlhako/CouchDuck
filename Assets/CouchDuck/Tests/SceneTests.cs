using System;
using System.Linq;
using CouchDuck.Core.Economy;
using CouchDuck.Core.Weapons;
using CouchDuck.Editor;
using CouchDuck.Game.Audio;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Ducks;
using CouchDuck.Game.Tv;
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

        // Otherwise the first shockwave is a solid light blue ball that hides the ducks, see ProjectSetup.
        [Test]
        public void Effects_wait_for_their_shader() => Assert.That(EditorSettings.asyncShaderCompilation, Is.False);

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
        public void Every_slot_on_the_couch_is_within_reach() => WithScene(scene =>
        {
            var slots = Find<Armoury>(scene).Slots;
            Assert.That(slots.Select(s => s.name), Is.EqualTo(ItemDef.Slots.Select(s => char.ToUpper(s[0]) + s.Substring(1) + " slot")));
            foreach (var slot in slots)
            {
                var shoulder = SceneBuilder.EyePoint + new Vector3(0.2f * Mathf.Sign(slot.position.x), -0.22f, 0f);
                Assert.That(Vector3.Distance(slot.position, shoulder), Is.LessThan(0.65f), slot.name);
                // Closer together than a hand can reach, and it might take the wrong gun.
                var others = slots.Where(s => s != slot).Select(s => Vector3.Distance(s.position, slot.position));
                Assert.That(others.Min(), Is.GreaterThan(TestContent.Real().Controls.grabReach), slot.name);
            }
        });

        // The slots are placed by CouchBuilder and what you see by art/models/couch.py, so one can move without the other.
        [Test]
        public void Every_slot_has_its_stand_or_holster_on_the_couch() => WithScene(scene =>
        {
            var couch = scene.GetRootGameObjects().Single(o => o.name == "Couch").GetComponentInChildren<MeshFilter>();
            var points = couch.sharedMesh.vertices.Select(couch.transform.TransformPoint).ToArray();
            foreach (var slot in Find<Armoury>(scene).Slots)
            {
                var near = points.Select(slot.InverseTransformPoint).ToArray();
                if (slot.name.Contains("armrest"))
                {
                    var top = near.Where(p => Mathf.Abs(p.x) < 0.05f && Mathf.Abs(p.z) < 0.05f).Max(p => p.y);
                    Assert.That(top, Is.EqualTo(-0.07f).Within(0.01f), slot.name);
                    continue;
                }
                // Only the half away from the couch, where there is nothing but the holster.
                var holster = near.Where(p => p.x * Mathf.Sign(slot.position.x) > 0f && Vector3.Distance(p, new Vector3(0f, 0.058f, 0.1f)) < 0.12f).ToArray();
                Assert.That(holster, Is.Not.Empty, slot.name);
                Assert.That((holster.Min(p => p.y) + holster.Max(p => p.y)) / 2f, Is.EqualTo(0.058f).Within(0.01f), slot.name);
                Assert.That((holster.Min(p => p.z) + holster.Max(p => p.z)) / 2f, Is.EqualTo(0.1f).Within(0.01f), slot.name);
            }
        });

        [Test]
        public void Every_gun_in_the_shop_waits_switched_off_in_a_slot() => WithScene(scene =>
        {
            var guns = Find<Armoury>(scene).Guns;
            Assert.That(guns.Select(g => g.Item), Is.EqualTo(TestContent.Real().Shop.Select(i => i.id)));
            foreach (var gun in guns)
            {
                Assert.That(gun.gameObject.activeSelf, Is.False, gun.Item);
                Assert.That(gun.Runner, Is.EqualTo(Find<HuntRunner>(scene)));
                Assert.That(gun.transform.parent, Is.EqualTo(gun.Slot));
                Assert.That(gun.transform.localPosition, Is.EqualTo(Vector3.zero));
                Assert.That(Find<Armoury>(scene).Slots, Does.Contain(gun.Slot));
            }
        });

        // Ducks can fly level with your eyes, so everything of the TV has to stay below that.
        [Test]
        public void The_tv_never_hides_a_duck() => WithScene(scene =>
        {
            var tv = Find<Tv>(scene);
            Assert.That(tv.Clips, Has.All.Not.Null);
            foreach (var part in tv.GetComponentsInChildren<Renderer>())
                Assert.That(part.bounds.max.y, Is.LessThan(SceneBuilder.EyePoint.y - 0.05f), part.name);
        });

        [Test]
        public void Somebody_watches_whether_the_tv_has_text() => WithScene(scene =>
            Assert.That(Find<TvWatch>(scene).Picture, Is.EqualTo(Find<Tv>(scene).GetComponent<UnityEngine.UIElements.UIDocument>().panelSettings.targetTexture)));

        // The glass is placed by TvBuilder and the frame around it by art/models/tv.py, so one can move without the other.
        [Test]
        public void The_frame_of_the_tv_fits_around_the_glass() => WithScene(scene =>
        {
            var tv = Find<Tv>(scene).transform;
            var glass = tv.GetComponentInChildren<ShotPanel>().transform;
            var model = tv.Find("Model").GetComponentInChildren<MeshFilter>();
            // In here the glass goes from -0.5 to 0.5, and the player is on the side where z is negative.
            var front = model.sharedMesh.vertices.Select(model.transform.TransformPoint).Select(glass.InverseTransformPoint).Where(p => p.z < 0f).ToArray();
            Assert.That(front.Where(p => Mathf.Abs(p.x) < 0.48f && Mathf.Abs(p.y) < 0.47f), Is.Empty, "nothing in front of the picture");
            foreach (var side in new[] { Vector3.left, Vector3.right, Vector3.up, Vector3.down })
                Assert.That(front.Min(p => Mathf.Abs(Vector3.Dot(p, side) - 0.5f)), Is.LessThan(0.015f), $"the frame at {side}");
        });

        [Test]
        public void Every_gun_has_all_its_sounds() => WithScene(scene =>
        {
            foreach (var gun in Find<Armoury>(scene).Guns)
                Assert.That(gun.GetComponent<GunSounds>().Clips, Has.All.Not.Null, gun.name);
        });

        // The flash sits on the kicking model and the bullets start at the muzzle, so one can move without the other.
        [Test]
        public void Every_gun_spits_fire_where_its_bullets_come_out() => WithScene(scene =>
        {
            foreach (var gun in Find<Armoury>(scene).Guns)
            {
                var fire = gun.GetComponent<MuzzleFlash>().Fire;
                Assert.That(fire.gameObject.activeSelf, Is.False, gun.Item);
                Assert.That(Vector3.Distance(fire.position, gun.transform.Find("Muzzle").position), Is.LessThan(0.001f), gun.Item);
                var kind = TestContent.Real().Item(gun.Item).weapon;
                Assert.That(fire.GetComponent<MeshFilter>().sharedMesh.name, Is.EqualTo(kind), gun.Item);
            }
        });

        [Test]
        public void Every_gun_smokes_out_of_its_barrel() => WithScene(scene =>
        {
            foreach (var gun in Find<Armoury>(scene).Guns)
                Assert.That(Vector3.Distance(gun.GetComponent<GunSmoke>().BarrelEnd.position, gun.transform.Find("Muzzle").position), Is.LessThan(0.001f), gun.Item);
        });

        [Test]
        public void Every_gun_has_a_tracer_for_each_pellet() => WithScene(scene =>
        {
            var content = TestContent.Real();
            foreach (var gun in Find<Armoury>(scene).Guns)
            {
                var lines = gun.GetComponent<Tracer>().Lines;
                Assert.That(lines.Length, Is.GreaterThanOrEqualTo(2 * content.Weapon(content.Item(gun.Item).weapon).pellets), gun.Item);
                Assert.That(lines.Select(line => line.enabled), Has.All.False, gun.Item);
            }
        });

        [Test]
        public void Every_gun_shows_when_it_is_empty() => WithScene(scene =>
        {
            foreach (var gun in Find<Armoury>(scene).Guns)
                Assert.That(gun.GetComponent<GunFeedback>().HasSlide || gun.GetComponent<ReloadLight>() != null, gun.Item);
        });

        [Test]
        public void Every_gun_can_be_full_of_egg_and_starts_clean() => WithScene(scene =>
        {
            foreach (var gun in Find<Armoury>(scene).Guns)
            {
                var egg = gun.GetComponent<GunEgg>().Egg;
                Assert.That(egg.gameObject.activeSelf, Is.False, gun.Item);
                Assert.That(egg.GetComponent<MeshFilter>().sharedMesh, Is.Not.Null, gun.Item);
            }

            Assert.That(Find<EggSplats>(scene).Sounds, Has.All.Not.Null);
        });

        [Test]
        public void A_theft_can_be_heard() => WithScene(scene => Assert.That(Find<StolenGuns>(scene).Sounds, Has.All.Not.Null));

        [Test]
        public void Only_the_pistols_spin_on_a_finger() => WithScene(scene =>
        {
            var content = TestContent.Real();
            foreach (var gun in Find<Armoury>(scene).Guns)
                Assert.That(gun.GetComponent<ReloadSpin>() != null, Is.EqualTo(content.Item(gun.Item).weapon == "pistol"), gun.Item);
        });

        [Test]
        public void Every_gun_throws_out_empty_shells() => WithScene(scene =>
        {
            foreach (var gun in Find<Armoury>(scene).Guns)
            {
                var shells = gun.GetComponent<ShellEjector>().Shells;
                Assert.That(shells, Is.Not.Empty.And.All.Not.Null, gun.Item);
                Assert.That(shells.Select(s => s.gameObject.activeSelf), Has.All.False, gun.Item);
                Assert.That(shells.Select(s => s.parent.name), Has.All.EqualTo("Empty shells"), "together, and not moving along with the gun");
            }
        });

        [Test]
        public void The_strap_of_the_shotgun_fits_the_biggest_magazine() => WithScene(scene =>
        {
            var content = TestContent.Real();
            var bigger = content.Upgrades.Where(u => u.weapon == "shotgun")
                .Sum(u => u.prices.Length * u.eachStep.Where(change => change.stat == "magazine").Sum(change => change.add));
            var gun = Find<Armoury>(scene).Guns.Single(g => g.Item == "shotgun");
            Assert.That(gun.GetComponent<SideShells>().Places, Is.EqualTo(content.Weapon("shotgun").magazine + bigger - 1), "all but the one in the chamber");
        });

        [Test]
        public void Every_gun_has_an_ammo_counter() => WithScene(scene =>
        {
            foreach (var gun in Find<Armoury>(scene).Guns)
                Assert.That(gun.GetComponent<AmmoCounter>(), Is.Not.Null, gun.Item);
        });

        [Test]
        public void Every_pump_can_be_held_and_heard() => WithScene(scene =>
        {
            var content = TestContent.Real();
            foreach (var gun in Find<Armoury>(scene).Guns)
            {
                var pump = gun.GetComponent<PumpAction>();
                Assert.That(pump != null, Is.EqualTo(content.Weapon(content.Item(gun.Item).weapon).pump), gun.Item);
                if (pump == null) continue;
                Assert.That(gun.Foregrip, Is.Not.Null, gun.Item);
                Assert.That(pump.Clips, Has.All.Not.Null, gun.Item);
            }
        });

        [Test]
        public void Every_wild_gun_has_a_place_for_a_second_hand() => WithScene(scene =>
        {
            var content = TestContent.Real();
            foreach (var gun in Find<Armoury>(scene).Guns)
                if (content.Weapon(content.Item(gun.Item).weapon).wildDegrees > 0) Assert.That(gun.Foregrip, Is.Not.Null, gun.Item);
        });

        [Test]
        public void Every_heavy_gun_has_a_place_for_a_second_hand() => WithScene(scene =>
        {
            var content = TestContent.Real();
            foreach (var gun in Find<Armoury>(scene).Guns)
                if (content.Weapon(content.Item(gun.Item).weapon).swayDegrees > 0) Assert.That(gun.Foregrip, Is.Not.Null, gun.Item);
        });

        // A second camera costs a lot, and one that is taken for the player's own view would break the headset.
        [Test]
        public void Every_zooming_gun_has_a_scope_that_starts_switched_off() => WithScene(scene =>
        {
            var content = TestContent.Real();
            foreach (var gun in Find<Armoury>(scene).Guns)
            {
                var scope = gun.GetComponent<Scope>();
                Assert.That(scope != null, Is.EqualTo(content.Weapon(content.Item(gun.Item).weapon).zoom > 0), gun.Item);
                if (scope == null) continue;
                Assert.That(scope.View.enabled, Is.False, gun.Item);
                Assert.That(scope.View.targetTexture, Is.Not.Null, gun.Item);
                Assert.That(scope.View.CompareTag("MainCamera"), Is.False, gun.Item);
            }
        });

        [Test]
        public void Every_duck_in_the_content_can_be_seen_shot_and_heard() => WithScene(scene =>
        {
            var templates = Find<DuckFlock>(scene).Templates;
            var ids = TestContent.Real().Ducks.Select(d => d.id);
            Assert.That(templates.Select(t => t.Type), Is.EquivalentTo(ids));
            foreach (var duck in templates)
            {
                Assert.That(duck.gameObject.activeSelf, Is.False, duck.Type);
                Assert.That(duck.GetComponent<DuckTarget>(), Is.Not.Null, duck.Type);
                Assert.That(duck.GetComponent<Collider>(), Is.Not.Null, duck.Type);
                Assert.That(duck.Quacks, Is.Not.Empty.And.All.Not.Null, duck.Type);
                Assert.That(duck.Wings, Has.All.Not.Null, duck.Type);
            }

            Assert.That(Find<DuckEffects>(scene).Clips, Has.All.Not.Null);
            Assert.That(Find<Clangs>(scene).Sound, Is.Not.Null);
            Assert.That(Find<Explosions>(scene).Sounds, Has.All.Not.Null);
            Assert.That(Find<SpecialSounds>(scene).Clips, Has.Length.EqualTo(SpecialDef.Kinds.Length).And.All.Not.Null);
            Assert.That(Find<WaveSounds>(scene).Clips, Has.All.Not.Null);
            Assert.That(Find<ComboSounds>(scene).Bell, Is.Not.Null);
            Assert.That(Find<BonusSounds>(scene).Hit, Is.Not.Null);
            Assert.That(Find<VoiceSounds>(scene).Clips.Select(clip => clip ? clip.name : null),
                Is.EqualTo(TestContent.Real().Voice.moments.SelectMany(m => m.lines).Select(line => VoiceSounds.ClipName(line.id))));
        });

        [Test]
        public void Every_kind_of_special_has_something_to_see() => WithScene(scene =>
        {
            var effects = scene.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<SpecialEffect>(true));
            Assert.That(effects.Select(effect => effect.Kind), Is.EquivalentTo(SpecialDef.Kinds));
            Assert.That(Find<Shockwaves>(scene).Balls, Is.Not.Empty.And.All.Property("enabled").False);
        });

        [Test]
        public void Every_duck_has_ice_that_fits_and_that_you_do_not_see_yet() => WithScene(scene =>
        {
            foreach (var duck in Find<DuckFlock>(scene).Templates)
            {
                Assert.That(duck.IceBlock.enabled, Is.False, duck.Type);
                var ice = duck.IceBlock.GetComponent<MeshFilter>().sharedMesh.bounds.size.z * duck.IceBlock.transform.localScale.z;
                Assert.That(ice, Is.EqualTo(duck.GetComponent<CapsuleCollider>().height).Within(0.3f * duck.Bulk), duck.Type);
            }
        });

        [Test]
        public void Every_duck_loses_feathers_of_its_own() => WithScene(scene =>
        {
            var feathers = Find<Feathers>(scene);
            Assert.That(feathers.Types, Is.EqualTo(Find<DuckFlock>(scene).Templates.Select(duck => duck.Type)));
            foreach (var system in feathers.Systems)
            {
                var shapes = new Mesh[Feathers.Names.Length];
                Assert.That(system.GetComponent<ParticleSystemRenderer>().GetMeshes(shapes), Is.EqualTo(shapes.Length), system.name);
                Assert.That(shapes.Select(shape => shape.name), Is.EqualTo(Feathers.Names), system.name);
            }
        });

        [Test]
        public void You_hit_a_duck_where_you_see_it() => WithScene(scene =>
        {
            foreach (var duck in Find<DuckFlock>(scene).Templates)
            {
                var body = duck.GetComponentsInChildren<Transform>(true).Single(t => t.name == "Body").GetComponent<MeshFilter>().sharedMesh.bounds;
                var hit = duck.GetComponent<CapsuleCollider>();
                var size = new Vector3(hit.radius * 2f, hit.radius * 2f, hit.height);
                var hitBox = new Bounds(hit.center, size + Vector3.one * 0.1f);
                Assert.That(hitBox.Contains(body.min) && hitBox.Contains(body.max), $"{duck.Type}: body {body}, hit shape {hitBox}");
                Assert.That(body.size.z, Is.GreaterThan(hit.height * 0.8f), duck.Type);
            }
        });

        [Test]
        public void You_hit_the_head_of_a_duck_where_you_see_it() => WithScene(scene =>
        {
            foreach (var duck in Find<DuckFlock>(scene).Templates)
            {
                var (head, radius) = duck.GetComponent<DuckTarget>().HeadShape;
                Assert.That(radius, Is.GreaterThan(0f), duck.Type);
                // The head of a big boss is a part of its own.
                var big = duck.GetComponent<Airship>() != null || duck.GetComponent<Goose>() != null;
                var part = duck.GetComponentsInChildren<Transform>(true).Single(t => t.name == (big ? "Head" : "Body"));
                var points = part.GetComponent<MeshFilter>().sharedMesh.vertices.Select(p => duck.transform.InverseTransformPoint(part.TransformPoint(p))).ToArray();
                // The model has something on every side of the middle, and nothing of it sticks out at the top.
                var near = points.Where(p => Vector3.Distance(p, head) <= radius).ToArray();
                foreach (var side in new[] { Vector3.left, Vector3.right, Vector3.up, Vector3.down, Vector3.forward, Vector3.back })
                    Assert.That(near.Any(p => Vector3.Dot(p - head, side) > radius * 0.5f), $"{duck.Type}: no head at {side}");
                // A hat is not a head.
                var hat = duck.GetComponent<LeaderGlow>() != null;
                if (!big && !hat) Assert.That(points.Max(p => p.y), Is.LessThan(head.y + radius), duck.Type);
            }
        });

        [Test]
        public void A_headshot_has_its_sound_and_all_its_bits() => WithScene(scene =>
        {
            Assert.That(Find<Gore>(scene).SplatSound, Is.Not.Null);
            var bits = Find<FlyingBits>(scene).Templates;
            Assert.That(bits.Select(bit => bit.GetComponent<MeshFilter>().sharedMesh.name), Is.EqualTo(FlyingBits.Names));
            Assert.That(bits.Select(bit => bit.gameObject.activeSelf), Has.All.False);
        });

        [Test]
        public void Every_hand_can_take_guns() => WithScene(scene =>
        {
            var hands = Find<Armoury>(scene).Hands;
            Assert.That(hands.Select(h => h.name), Is.EquivalentTo(new[] { "Left hand", "Right hand", "Hand" }));
            Assert.That(hands.Select(h => h.GetComponent<HandPointer>()), Has.All.Not.Null);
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
