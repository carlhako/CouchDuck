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
        const float CouchWidth = 0.96f;
        const float ArmrestWidth = 0.14f;
        const float ArmrestX = (CouchWidth - ArmrestWidth) / 2f;

        [MenuItem("CouchDuck/Rebuild scene")]
        public static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            BuildWorld();
            BuildCouch();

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
            runner.Configure(Json("weapons"), Json("ducks"), Json("levels"), Json("scoring"), Json("shop"), Json("controls"));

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
            var slots = ItemDef.Slots.Select(name => Slot(name, armoury.transform)).ToArray();
            var guns = runner.ReadContent().Shop
                .Select(item => GunBuilder.Build(runner, item, slots[Array.IndexOf(ItemDef.Slots, item.slot)])).ToArray();
            var hands = rigs.SelectMany(rig => rig.GetComponentsInChildren<Hand>(true)).ToArray();
            armoury.Configure(runner, hands, guns, slots);
        }

        static Transform Slot(string name, Transform parent)
        {
            switch (name)
            {
                case "right armrest": return BuildParts.Child("Right armrest slot", parent, new Vector3(ArmrestX, 0.72f, 0.2f));
                case "left armrest": return BuildParts.Child("Left armrest slot", parent, new Vector3(-ArmrestX, 0.72f, 0.2f));
                case "side table": return BuildParts.Child("Side table slot", parent, new Vector3(0.58f, 0.76f, 0.12f));
                default: throw new ArgumentException($"SceneBuilder has no place for the slot '{name}' yet");
            }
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

        static void BuildCouch()
        {
            var couch = new GameObject("Couch").transform;
            var frame = BuildParts.Paint("Couch frame", new Color(0.42f, 0.42f, 0.44f));
            var cushion = BuildParts.Paint("Couch cushion", new Color(0.56f, 0.56f, 0.58f));

            const float seatWidth = CouchWidth - 2f * ArmrestWidth;

            BuildParts.Box("Base", couch, new Vector3(0f, 0.15f, 0.05f), new Vector3(CouchWidth, 0.3f, 0.9f), frame);
            BuildParts.Box("Cushion", couch, new Vector3(0f, 0.375f, 0.1f), new Vector3(seatWidth, 0.15f, 0.8f), cushion);
            BuildParts.Box("Back", couch, new Vector3(0f, 0.5f, -0.4f), new Vector3(CouchWidth, 1f, 0.2f), frame);
            BuildParts.Box("Left armrest", couch, new Vector3(-ArmrestX, 0.45f, 0.1f), new Vector3(ArmrestWidth, 0.3f, 0.8f), frame);
            BuildParts.Box("Right armrest", couch, new Vector3(ArmrestX, 0.45f, 0.1f), new Vector3(ArmrestWidth, 0.3f, 0.8f), frame);
            BuildParts.Box("Right gun stand", couch, new Vector3(ArmrestX, 0.625f, 0.19f), new Vector3(0.06f, 0.05f, 0.08f), cushion);
            BuildParts.Box("Left gun stand", couch, new Vector3(-ArmrestX, 0.625f, 0.19f), new Vector3(0.06f, 0.05f, 0.08f), cushion);

            // Right next to the couch, so you can reach it without leaning.
            var table = new GameObject("Side table").transform;
            BuildParts.Box("Top", table, new Vector3(0.67f, 0.625f, 0.12f), new Vector3(0.34f, 0.03f, 0.4f), frame);
            BuildParts.Box("Leg", table, new Vector3(0.67f, 0.305f, 0.12f), new Vector3(0.06f, 0.61f, 0.06f), frame);
            BuildParts.Box("Gun stand", table, new Vector3(0.58f, 0.665f, 0.11f), new Vector3(0.06f, 0.05f, 0.08f), cushion);
        }
    }
}
