using System.Linq;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Ducks;
using CouchDuck.Game.World;
using UnityEngine;
using UnityEngine.Rendering;

namespace CouchDuck.Editor
{
    /// <summary>Builds a boss that is a swarm: a duck nobody sees with a crowd around it, the leaders, and the sounds.</summary>
    public static class CrowdBuilder
    {
        const string Id = "flock";
        const int Speakers = 8;
        // Smaller than the model, or they fly through each other.
        const float BirdSize = 0.8f;
        static readonly string[] Parts = { "Body", "Left wing", "Right wing" };

        /// <summary>The boss itself: it has a voice and a place to hit, but its looks are switched off.</summary>
        public static DuckView BuildBoss(Transform parent)
        {
            var view = DuckBuilder.BuildDuck(parent, Id, 0.16f, 0.66f, 0.07f, new Vector3(0f, 0.1f, 0.23f), 0.12f);
            foreach (var part in view.transform.Find("Model").GetComponentsInChildren<Renderer>()) part.enabled = false;
            view.SetBulk(6f, Vector3.zero);
            // Every bird is inside this ball, also when they are apart. Which one a bullet gets to is worked out by the crowd.
            var around = BuildParts.Child("Crowd to hit", view.transform).gameObject.AddComponent<SphereCollider>();
            around.radius = Reach;
            return view;
        }

        /// <summary>From the middle of the crowd to its furthest bird, with room to spare for the ones that turn around.</summary>
        public const float Reach = 13f;

        public static DuckView BuildLeader(Transform parent)
        {
            var view = DuckBuilder.BuildDuck(parent, "leader", 0.39f, 1.1f, 0.08f, new Vector3(0f, 0.18f, 0.4f), 0.15f);
            var ball = BuildParts.Child("Glow", view.transform, Vector3.zero).gameObject;
            ball.AddComponent<MeshFilter>().sharedMesh = BuildParts.Part("smoke", "Puff");
            var glow = ball.AddComponent<MeshRenderer>();
            glow.sharedMaterial = BuildParts.Smoke("Leader glow", new Color(0.5f, 2.6f, 3.2f, 0.75f));
            glow.shadowCastingMode = ShadowCastingMode.Off;
            // The puff is ten centimetres across.
            view.gameObject.AddComponent<LeaderGlow>().Configure(glow, 19f);
            return view;
        }

        public static CrowdBoss Add(HuntRunner runner, DuckFlock flock, Lake lake, Feathers feathers)
        {
            var root = BuildParts.Child("Crowd", flock.transform);
            var boss = root.gameObject.AddComponent<CrowdBoss>();
            boss.Configure(runner, flock, lake, feathers, Id);
            var model = flock.Templates.Single(duck => duck.Type == Id).transform.Find("Model");
            boss.SetLooks(Parts.Select(part => BuildParts.Part(Id, part)).ToArray(), Parts.Select(part => model.Find(part).localPosition).ToArray(),
                BuildParts.Instanced("Flock"), BirdSize);

            var wings = DuckBuilder.Speaker(BuildParts.Child("Wings", root).gameObject);
            wings.clip = BuildParts.Sound("flock_wings");
            wings.loop = true;
            wings.volume = 0f;
            var speakers = Enumerable.Range(1, Speakers).Select(i => DuckBuilder.Speaker(BuildParts.Child($"Crowd speaker {i}", root).gameObject)).ToArray();
            root.gameObject.AddComponent<CrowdSounds>().Configure(boss, wings, speakers, BuildParts.Sound("flock_form"), BuildParts.Sound("flock_break"),
                BuildParts.Sound("flock_hit"), BuildParts.Sound("flock_beaten"), BuildParts.Sound("duck_splash"), BuildParts.Sound("duck_thud"));
            return boss;
        }
    }
}
