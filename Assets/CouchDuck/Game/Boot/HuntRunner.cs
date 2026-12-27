using CouchDuck.Core;
using CouchDuck.Core.Content;
using UnityEngine;

namespace CouchDuck.Game.Boot
{
    /// <summary>Owns the one Hunt and keeps its clock running. Wakes before anything that needs it.</summary>
    [DefaultExecutionOrder(-200)]
    public sealed class HuntRunner : MonoBehaviour
    {
        [SerializeField] TextAsset weapons;
        [SerializeField] TextAsset ducks;
        [SerializeField] TextAsset levels;
        [SerializeField] TextAsset controls;

        public GameContent Content { get; private set; }
        public Hunt Hunt { get; private set; }

        public void Configure(TextAsset weaponsJson, TextAsset ducksJson, TextAsset levelsJson, TextAsset controlsJson)
        {
            weapons = weaponsJson;
            ducks = ducksJson;
            levels = levelsJson;
            controls = controlsJson;
        }

        void Awake()
        {
            Content = ContentReader.Read(weapons.text, ducks.text, levels.text, controls.text);
            Hunt = new Hunt(Content);
        }

        void Update() => Hunt.Tick(Time.deltaTime);
    }
}
