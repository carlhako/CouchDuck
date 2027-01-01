using System.Linq;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Ducks;
using CouchDuck.Game.Weapons;
using UnityEngine;

namespace CouchDuck.Editor
{
    /// <summary>Builds the thief, and what happens to the guns it takes.</summary>
    static class ThiefBuilder
    {
        const int Speakers = 2;

        public static DuckView Build(Transform parent) =>
            DuckBuilder.BuildDuck(parent, "thief", 0.31f, 1.18f, 0.09f, new Vector3(0f, 0.18f, 0.43f), 0.165f);

        public static void AddEffects(HuntRunner runner, Armoury armoury, DuckFlock flock)
        {
            var root = BuildParts.Child("Stolen guns", armoury.transform);
            var speakers = Enumerable.Range(1, Speakers).Select(i => EggBuilder.Speaker(BuildParts.Child($"Stolen gun speaker {i}", root).gameObject)).ToArray();
            root.gameObject.AddComponent<StolenGuns>().Configure(runner, armoury, flock, speakers, BuildParts.Sound("gun_stolen"), BuildParts.Sound("gun_back"));
        }
    }
}
