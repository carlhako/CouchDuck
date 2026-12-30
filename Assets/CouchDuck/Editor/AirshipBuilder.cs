using System.Linq;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Ducks;
using UnityEngine;

namespace CouchDuck.Editor
{
    /// <summary>Turns the model of the blimp into a boss: a duck with targets, a propeller and an engine. And the effects of shooting at one.</summary>
    static class AirshipBuilder
    {
        const int EffectSpeakers = 6;
        // The numbers of art/models/blimp.py. Move them together.
        const float HullRadius = 2.1f, HullLength = 8.9f, TargetDegrees = 20f, TargetRadius = 0.6f;
        static readonly Vector3 Head = new Vector3(0f, 2.35f, 2.75f), Hatch = new Vector3(0f, -3.2f, -0.2f);
        // Along the hull, and how far from its middle the skin is there.
        static readonly (float along, float radius)[] Targets = { (-1.9f, 1.86f), (0.1f, 2.1f), (2.1f, 1.94f) };

        public static DuckView Build(Transform parent)
        {
            var view = DuckBuilder.BuildDuck(parent, "blimp", HullRadius, HullLength, 0f, Head, 1.3f);
            // The mallard is 1.1 metres long.
            view.SetBulk(HullLength / 1.1f, Hatch);

            // The hull alone would leave the head and the gondola full of air.
            var head = BuildParts.Child("Head to hit", view.transform, Head).gameObject.AddComponent<SphereCollider>();
            head.radius = 1.25f;
            var gondola = BuildParts.Child("Gondola to hit", view.transform, new Vector3(0f, -2.6f, 0.1f)).gameObject.AddComponent<BoxCollider>();
            gondola.size = new Vector3(1.2f, 0.95f, 2.9f);

            var down = TargetDegrees * Mathf.Deg2Rad;
            view.GetComponent<DuckTarget>().SetTargets(new[] { -1f, 1f }.SelectMany(side => Targets.Select(target =>
                new Vector3(side * Mathf.Cos(down) * target.radius, -Mathf.Sin(down) * target.radius, target.along))).ToArray(), TargetRadius);

            var model = view.transform.Find("Model");
            var engine = DuckBuilder.Speaker(BuildParts.Child("Engine", view.transform, new Vector3(0f, 0.6f, -4.7f)).gameObject);
            engine.clip = BuildParts.Sound("blimp_drone");
            engine.loop = true;
            view.gameObject.AddComponent<Airship>().Configure(model.Find("Propeller"), model.Find("Plasters").gameObject, engine);
            return view;
        }

        public static void AddEffects(HuntRunner runner, DuckFlock flock)
        {
            var root = BuildParts.Child("Airship effects", flock.transform);
            var speakers = Enumerable.Range(1, EffectSpeakers).Select(i => DuckBuilder.Speaker(BuildParts.Child($"Airship speaker {i}", root).gameObject)).ToArray();
            var effects = root.gameObject.AddComponent<AirshipEffects>();
            effects.Configure(runner, flock, speakers, BuildParts.Sound("blimp_boing"), BuildParts.Sound("blimp_hiss"),
                BuildParts.Sound("blimp_flee"), BuildParts.Sound("blimp_crash"), BuildParts.Sound("duck_bang"));
            effects.SetLooks(flock.GetComponentInChildren<BlastEffect>(),
                SpecialsBuilder.Clouds("Escaping air", root, (0.35f, 0.7f), (0.5f, 1f), 0f, Color.white, 0.7f),
                SpecialsBuilder.Clouds("Engine smoke", root, (1.2f, 2.2f), (1.4f, 2.8f), -0.06f, new Color(0.2f, 0.18f, 0.17f), 0.7f),
                SpecialsBuilder.Scraps(root));
        }
    }
}
