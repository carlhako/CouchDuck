using System.Linq;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Ducks;
using CouchDuck.Game.World;
using UnityEngine;
using UnityEngine.Rendering;

namespace CouchDuck.Editor
{
    /// <summary>Turns the models of Mother Goose and her eggs into ducks: a head that turns, a beak that opens, lights, and the effects of shooting at them.</summary>
    static class GooseBuilder
    {
        const int EffectSpeakers = 6, HatchSpeakers = 4, BoltCorners = 18;
        // The numbers of art/models/goose.py. Move them together.
        const float BodyRadius = 1.45f, BodyLength = 5.5f, BodyMiddle = -0.42f;
        static readonly Vector3 Head = new Vector3(0f, 2.45f, 2.85f), Hatch = new Vector3(0f, -2.3f, 0.15f);
        // Bigger than the beak. She is far away, and you have to be quick.
        const float HeadRadius = 0.95f;

        public static DuckView Build(Transform parent)
        {
            var view = DuckBuilder.BuildDuck(parent, "goose", BodyRadius, BodyLength, BodyMiddle, Head, HeadRadius);
            // The mallard is 1.1 metres long.
            view.SetBulk(BodyLength / 1.1f, Hatch);
            view.GetComponent<DuckTarget>().Thick = true;

            // The body alone would leave these full of air.
            BuildParts.Child("Head to hit", view.transform, Head).gameObject.AddComponent<SphereCollider>().radius = HeadRadius;
            var basket = BuildParts.Child("Basket to hit", view.transform, new Vector3(0f, -2.1f, 0.15f)).gameObject.AddComponent<BoxCollider>();
            basket.size = new Vector3(2f, 1.4f, 2.4f);

            var model = view.transform.Find("Model");
            var head = model.Find("Head");
            var jaw = model.Find("Lower beak");
            var bruises = model.Find("Bruises");
            // Whatever is on her head turns along with it.
            jaw.SetParent(head, true);
            bruises.SetParent(head, true);
            var glow = Glow("Glow", head, "Goose glow", new Color(7f, 1.9f, 0.25f, 0.95f));
            // Deep in the beak, so you still see her face around it.
            glow.transform.position = head.position + new Vector3(0f, -0.3f, 0.72f);
            var throat = DuckBuilder.Speaker(BuildParts.Child("Throat", view.transform, Head).gameObject);
            view.gameObject.AddComponent<Goose>().Configure(head, jaw, bruises.gameObject, glow, 7.5f, throat);
            return view;
        }

        public static DuckView BuildEgg(Transform parent)
        {
            // An egg is all head.
            var view = DuckBuilder.BuildDuck(parent, "egg", 0.38f, 0.95f, 0.05f, Vector3.zero, 0.45f);
            view.gameObject.AddComponent<LeaderGlow>().Configure(Glow("Glow", view.transform, "Egg glow", new Color(5f, 3.6f, 0.9f, 0.7f)), 15f, alone: true);
            return view;
        }

        // The puff is ten centimetres across.
        public static Renderer Glow(string name, Transform parent, string material, Color colour)
        {
            var ball = BuildParts.Child(name, parent).gameObject;
            ball.AddComponent<MeshFilter>().sharedMesh = BuildParts.Part("smoke", "Puff");
            var glow = ball.AddComponent<MeshRenderer>();
            glow.sharedMaterial = BuildParts.Smoke(material, colour);
            glow.shadowCastingMode = ShadowCastingMode.Off;
            return glow;
        }

        public static void AddEffects(HuntRunner runner, DuckFlock flock, Feathers feathers, Weather weather)
        {
            var root = BuildParts.Child("Goose effects", flock.transform);
            var effects = root.gameObject.AddComponent<GooseEffects>();
            effects.Configure(runner, flock, feathers, weather, Lightning(root), flock.GetComponentInChildren<Shockwaves>());
            effects.SetSounds(Speakers("Goose speaker", EffectSpeakers), BuildParts.Sound("goose_breath"), BuildParts.Sound("goose_honk"), BuildParts.Sound("goose_pomf"),
                BuildParts.Sound("goose_ouch"), BuildParts.Sound("goose_flee"), BuildParts.Sound("goose_strike"), BuildParts.Sound("blimp_crash"));
            root.gameObject.AddComponent<EggEffects>().Configure(runner, flock, feathers, Speakers("Egg speaker", HatchSpeakers), BuildParts.Sound("egg_hatch"));

            AudioSource[] Speakers(string name, int count) =>
                Enumerable.Range(1, count).Select(i => DuckBuilder.Speaker(BuildParts.Child($"{name} {i}", root).gameObject)).ToArray();
        }

        static Bolt Lightning(Transform parent)
        {
            var line = BuildParts.Child("Bolt", parent).gameObject.AddComponent<LineRenderer>();
            line.sharedMaterial = BuildParts.Streak("Bullet streak");
            line.useWorldSpace = true;
            line.positionCount = BoltCorners;
            line.widthMultiplier = 0.9f;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.enabled = false;
            var bolt = line.gameObject.AddComponent<Bolt>();
            bolt.Configure(line);
            return bolt;
        }
    }
}
