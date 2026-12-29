using System;
using System.Linq;
using CouchDuck.Core.Economy;
using CouchDuck.Game.Audio;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Rig;
using CouchDuck.Game.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace CouchDuck.Editor
{
    /// <summary>Generates the one game scene. Change this and rebuild, never edit the scene by hand.</summary>
    public static class SceneBuilder
    {
        public const string ScenePath = "Assets/CouchDuck/Scenes/Main.unity";

        // Metres. The player faces +Z and the origin is the floor under the middle of the seat.
        public static readonly Vector3 EyePoint = new Vector3(0f, 1.2f, 0f);

        [MenuItem("CouchDuck/Rebuild scene")]
        public static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            BuildWorld();
            CouchBuilder.Build();

            var eye = new GameObject("Eye point").transform;
            eye.position = EyePoint;

            var boot = new GameObject("Boot").AddComponent<GameBoot>();
            var vr = RigBuilder.BuildVr(eye);
            var mouse = RigBuilder.BuildMouse(eye);
            boot.Configure(vr, mouse);
            var runner = BuildRunner(boot.gameObject);
            BuildWeapons(runner, vr, mouse);
            DuckBuilder.Build(runner);
            TvBuilder.Build(runner);

            BuildParts.EnsureFolder("Assets/CouchDuck/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
        }

        static HuntRunner BuildRunner(GameObject owner)
        {
            TextAsset Json(string file) => AssetDatabase.LoadAssetAtPath<TextAsset>($"Assets/CouchDuck/Content/{file}.json");
            var runner = owner.AddComponent<HuntRunner>();
            runner.Configure(Json("weapons"), Json("ducks"), Json("levels"), Json("scoring"), Json("shop"), Json("controls"),
                Json("upgrades"), Json("specials"));

            var speaker = owner.AddComponent<AudioSource>();
            speaker.playOnAwake = false;
            owner.AddComponent<WaveSounds>().Configure(runner, speaker,
                BuildParts.Sound("wave_start"), BuildParts.Sound("wave_pass"),
                BuildParts.Sound("wave_fail"), BuildParts.Sound("level_pass"));

            // Its own speaker, because the bell changes pitch.
            var bell = owner.AddComponent<AudioSource>();
            bell.playOnAwake = false;
            owner.AddComponent<ComboSounds>().Configure(runner, bell, BuildParts.Sound("combo_bell"));
            return runner;
        }

        static void BuildWeapons(HuntRunner runner, params GameObject[] rigs)
        {
            var armoury = new GameObject("Weapons").AddComponent<Armoury>();
            var slots = ItemDef.Slots.Select(name => CouchBuilder.Slot(name, armoury.transform)).ToArray();
            var shells = new GameObject("Empty shells").transform;
            var guns = runner.ReadContent().Shop
                .Select(item => GunBuilder.Build(runner, item, slots[Array.IndexOf(ItemDef.Slots, item.slot)], shells)).ToArray();
            var hands = rigs.SelectMany(rig => rig.GetComponentsInChildren<Hand>(true)).ToArray();
            armoury.Configure(runner, hands, guns, slots);
        }

        static void BuildWorld()
        {
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.2f;
            sun.color = new Color(1f, 0.96f, 0.88f);
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(40f, -35f, 0f);

            RenderSettings.sun = sun;
            RenderSettings.skybox = BuildParts.Sky();
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.55f, 0.65f, 0.78f);
            RenderSettings.ambientEquatorColor = new Color(0.45f, 0.47f, 0.48f);
            RenderSettings.ambientGroundColor = new Color(0.22f, 0.23f, 0.2f);

            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(50f, 1f, 50f);
            ground.GetComponent<Renderer>().sharedMaterial = BuildParts.Paint("Ground", new Color(0.36f, 0.42f, 0.33f));
        }
    }
}
