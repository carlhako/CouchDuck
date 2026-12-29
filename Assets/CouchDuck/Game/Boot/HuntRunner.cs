using System;
using System.IO;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Save;
using CouchDuck.Game.Save;
using UnityEngine;

namespace CouchDuck.Game.Boot
{
    /// <summary>Owns the one Hunt, keeps its clock running and saves its progress. Wakes before anything that needs it.</summary>
    [DefaultExecutionOrder(-200)]
    public sealed class HuntRunner : MonoBehaviour
    {
        [SerializeField] TextAsset weapons;
        [SerializeField] TextAsset ducks;
        [SerializeField] TextAsset levels;
        [SerializeField] TextAsset scoring;
        [SerializeField] TextAsset shop;
        [SerializeField] TextAsset controls;
        [SerializeField] TextAsset upgrades;
        [SerializeField] TextAsset specials;
        [SerializeField] TextAsset looks;
        [SerializeField] TextAsset critters;

        SaveFile file;

        public GameContent Content { get; private set; }
        public Hunt Hunt { get; private set; }

        public void Configure(TextAsset weaponsJson, TextAsset ducksJson, TextAsset levelsJson, TextAsset scoringJson,
            TextAsset shopJson, TextAsset controlsJson, TextAsset upgradesJson, TextAsset specialsJson, TextAsset looksJson,
            TextAsset crittersJson)
        {
            weapons = weaponsJson;
            ducks = ducksJson;
            levels = levelsJson;
            scoring = scoringJson;
            shop = shopJson;
            controls = controlsJson;
            upgrades = upgradesJson;
            specials = specialsJson;
            looks = looksJson;
            critters = crittersJson;
        }

        /// <summary>Also used by the scene builder, to know which guns to make.</summary>
        public GameContent ReadContent() =>
            ContentReader.Read(weapons.text, ducks.text, levels.text, scoring.text, shop.text, controls.text,
                upgrades.text, specials.text, looks.text, critters.text);

        void Awake()
        {
            Content = ReadContent();
            Hunt = new Hunt(Content, LoadSave(), Environment.TickCount);
            // Passing a level, shooting a little animal and buying anything change the points.
            Hunt.Events.Subscribe<PointsChanged>(_ => Save());
            Hunt.Events.Subscribe<CouchChanged>(_ => Save());
        }

        void Update() => Hunt.Tick(Time.deltaTime);

        SaveData LoadSave()
        {
            // Test runs with the mouse must never touch the real save.
            var saveFile = new SaveFile(Path.Combine(Application.persistentDataPath, GameBoot.MouseForced ? "save-mouse.json" : "save.json"));
            try
            {
                var save = saveFile.Load();
                file = saveFile;
                return save;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                // There may be a good save in there, so leave it alone.
                Debug.LogError($"CouchDuck: could not open the save, so this game will not be saved. {e.Message}");
                return new SaveData();
            }
        }

        void Save()
        {
            try
            {
                file?.Write(Hunt.Progress.ToSave());
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogError($"CouchDuck: could not save. {e.Message}");
            }
        }
    }
}
