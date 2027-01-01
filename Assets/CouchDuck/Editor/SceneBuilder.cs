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
            var lake = LakeBuilder.Build();
            var trees = TreeBuilder.Build(lake);
            var solid = UndergrowthBuilder.Build(lake, trees);
            FarViewBuilder.Build();
            CouchBuilder.Build();

            var eye = new GameObject("Eye point").transform;
            eye.position = EyePoint;

            var boot = new GameObject("Boot").AddComponent<GameBoot>();
            var vr = RigBuilder.BuildVr(eye);
            var mouse = RigBuilder.BuildMouse(eye);
            boot.Configure(vr, mouse);
            var runner = BuildRunner(boot.gameObject);
            var weather = WeatherBuilder.Build(runner);
            var armoury = BuildWeapons(runner, vr, mouse);
            DuckBuilder.Build(runner, lake, CritterBuilder.Build(runner, lake, solid), weather, armoury);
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
                Json("upgrades"), Json("specials"), Json("looks"), Json("critters"), Json("achievements"), Json("voice"));

            var speaker = owner.AddComponent<AudioSource>();
            speaker.playOnAwake = false;
            owner.AddComponent<WaveSounds>().Configure(runner, speaker,
                BuildParts.Sound("wave_start"), BuildParts.Sound("wave_pass"),
                BuildParts.Sound("wave_fail"), BuildParts.Sound("level_pass"));
            owner.AddComponent<BonusSounds>().Configure(runner, speaker, BuildParts.Sound("bonus_hit"));

            // Its own speaker, because the bell changes pitch.
            var bell = owner.AddComponent<AudioSource>();
            bell.playOnAwake = false;
            owner.AddComponent<ComboSounds>().Configure(runner, bell, BuildParts.Sound("combo_bell"));

            // Its own speaker too, so no other sound cuts him off.
            var hero = owner.AddComponent<AudioSource>();
            hero.playOnAwake = false;
            owner.AddComponent<VoiceSounds>().Configure(runner, hero,
                runner.ReadContent().Voice.moments.SelectMany(m => m.lines).Select(line => BuildParts.Sound(VoiceSounds.ClipName(line.id))).ToArray());
            return runner;
        }

        static Armoury BuildWeapons(HuntRunner runner, params GameObject[] rigs)
        {
            var armoury = new GameObject("Weapons").AddComponent<Armoury>();
            var slots = ItemDef.Slots.Select(name => CouchBuilder.Slot(name, armoury.transform)).ToArray();
            var shells = new GameObject("Empty shells").transform;
            var guns = runner.ReadContent().Shop
                .Select(item => GunBuilder.Build(runner, item, slots[Array.IndexOf(ItemDef.Slots, item.slot)], shells)).ToArray();
            var hands = rigs.SelectMany(rig => rig.GetComponentsInChildren<Hand>(true)).ToArray();
            armoury.Configure(runner, hands, guns, slots);
            EggBuilder.AddEffects(runner, armoury);
            return armoury;
        }
    }
}
