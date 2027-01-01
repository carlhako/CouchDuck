using System.Linq;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Critters;
using CouchDuck.Game.Ducks;
using CouchDuck.Game.Weapons;
using CouchDuck.Game.World;
using UnityEngine;

namespace CouchDuck.Editor
{
    /// <summary>Turns the duck models into ducks you can shoot and hear. Nose along +Z, about a metre long.</summary>
    static class DuckBuilder
    {
        const int EffectSpeakers = 10, ClangSpeakers = 4;
        // Every duck has this many different quacks.
        const int Quacks = 4;

        public static void Build(HuntRunner runner, Lake lake, CritterPack critters, Weather weather, Armoury armoury)
        {
            var root = new GameObject("Ducks").transform;
            var flock = root.gameObject.AddComponent<DuckFlock>();
            flock.Configure(runner, lake, armoury, new[]
            {
                BuildDuck(root, "mallard", 0.28f, 1.1f, 0.1f, new Vector3(0f, 0.16f, 0.45f), 0.14f),
                BuildDuck(root, "teal", 0.24f, 0.9f, 0.045f, new Vector3(0f, 0.13f, 0.3f), 0.13f),
                BuildDuck(root, "bucket", 0.3f, 1.1f, 0.09f, new Vector3(0f, 0.17f, 0.4f), 0.17f),
                BuildDuck(root, "balloon", 0.37f, 1.1f, 0.03f, new Vector3(0f, 0.32f, 0.36f), 0.14f),
                BuildDuck(root, "golden", 0.27f, 1.35f, -0.02f, new Vector3(0f, 0.2f, 0.43f), 0.17f),
                AirshipBuilder.Build(root),
                GooseBuilder.Build(root),
                GooseBuilder.BuildEgg(root),
                EggBuilder.BuildBomber(root),
                EggBuilder.BuildRotten(root),
                ThiefBuilder.Build(root),
                CrowdBuilder.BuildLeader(root),
                CrowdBuilder.BuildBoss(root),
            });

            var speakers = Enumerable.Range(1, EffectSpeakers)
                .Select(i => Speaker(BuildParts.Child($"Effect speaker {i}", root).gameObject)).ToArray();
            var feathers = FeatherBuilder.Build(runner, lake, root, flock.Templates.Select(duck => duck.Type).ToArray());
            root.gameObject.AddComponent<DuckEffects>().Configure(flock, feathers, speakers,
                BuildParts.Sound("duck_pop"), BuildParts.Sound("duck_drop"), BuildParts.Sound("duck_thud"), BuildParts.Sound("duck_splash"));
            AddClangs(runner, flock);
            ThiefBuilder.AddEffects(runner, armoury, flock);
            SpecialsBuilder.Add(runner, flock);
            AirshipBuilder.AddEffects(runner, flock);
            GooseBuilder.AddEffects(runner, flock, feathers, weather);
            var crowd = CrowdBuilder.Add(runner, flock, lake, feathers);
            LakeBuilder.AddSplashes(lake, flock, critters, GoreBuilder.Add(runner, lake, flock, critters), crowd);
        }

        static void AddClangs(HuntRunner runner, DuckFlock flock)
        {
            var root = BuildParts.Child("Clangs", flock.transform);
            var speakers = Enumerable.Range(1, ClangSpeakers).Select(i => Speaker(BuildParts.Child($"Clang speaker {i}", root).gameObject)).ToArray();
            root.gameObject.AddComponent<Clangs>().Configure(runner, flock, SpecialsBuilder.Sparks(root), speakers, BuildParts.Sound("duck_clang"));
        }

        /// <summary>Everything a duck needs: a model called {id} with a body and two wings, something to hit, and a voice: {id}_quack_1 to {id}_quack_4.</summary>
        /// <param name="hitMiddle">How far in front of its origin the middle of the hit shape is.</param>
        /// <param name="head">The middle of its head in the model. A shot this close to it, by headRadius, is a headshot.</param>
        public static DuckView BuildDuck(Transform parent, string id, float hitRadius, float hitLength, float hitMiddle, Vector3 head, float headRadius)
        {
            var root = BuildParts.Child(char.ToUpperInvariant(id[0]) + id.Substring(1), parent);
            var model = BuildParts.Model(id, root);

            var hit = root.gameObject.AddComponent<CapsuleCollider>();
            hit.direction = 2;
            hit.radius = hitRadius;
            hit.height = hitLength;
            hit.center = new Vector3(0f, 0.04f, hitMiddle);

            var target = root.gameObject.AddComponent<DuckTarget>();
            target.Configure(head, headRadius);
            var view = root.gameObject.AddComponent<DuckView>();
            view.Configure(id, target, model.Find("Left wing"), model.Find("Right wing"),
                Speaker(root.gameObject), Enumerable.Range(1, Quacks).Select(i => BuildParts.Sound($"{id}_quack_{i}")).ToArray());
            view.SetIce(SpecialsBuilder.IceBlock(root, hitRadius, hitLength));
            // Switched off: the flock copies it for every duck it needs.
            root.gameObject.SetActive(false);
            return view;
        }

        // Loud enough to place by ear from the couch, fading with distance.
        public static AudioSource Speaker(GameObject owner)
        {
            var source = owner.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 1f;
            source.dopplerLevel = 0f;
            source.minDistance = 10f;
            source.maxDistance = 150f;
            return source;
        }
    }
}
