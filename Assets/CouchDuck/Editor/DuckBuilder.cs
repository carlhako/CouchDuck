using System.Linq;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Ducks;
using UnityEngine;
using UnityEngine.Rendering;

namespace CouchDuck.Editor
{
    /// <summary>Builds the ducks out of grey boxes until the real models arrive in M4. Nose along +Z, about a metre long.</summary>
    static class DuckBuilder
    {
        const int EffectSpeakers = 10;

        public static void Build(HuntRunner runner)
        {
            var root = new GameObject("Ducks").transform;
            var flock = root.gameObject.AddComponent<DuckFlock>();
            flock.Configure(runner, new[] { BuildMallard(root) });

            var speakers = Enumerable.Range(1, EffectSpeakers)
                .Select(i => Speaker(BuildParts.Child($"Effect speaker {i}", root).gameObject)).ToArray();
            root.gameObject.AddComponent<DuckEffects>().Configure(flock, BuildFeathers(root), speakers,
                BuildParts.Sound("duck_pop"), BuildParts.Sound("duck_drop"), BuildParts.Sound("duck_thud"));
            SpecialsBuilder.Add(runner, flock);
        }

        static DuckView BuildMallard(Transform parent)
        {
            var root = BuildParts.Child("Mallard", parent);
            var body = BuildParts.Paint("Duck body", new Color(0.5f, 0.5f, 0.52f));
            var dark = BuildParts.Paint("Duck dark", new Color(0.24f, 0.25f, 0.27f));
            var beak = BuildParts.Paint("Duck beak", new Color(0.75f, 0.73f, 0.66f));

            BuildParts.Box("Body", root, Vector3.zero, new Vector3(0.3f, 0.26f, 0.56f), body);
            BuildParts.Box("Tail", root, new Vector3(0f, 0.06f, -0.35f), new Vector3(0.2f, 0.07f, 0.18f), dark);
            BuildParts.Box("Neck", root, new Vector3(0f, 0.09f, 0.32f), new Vector3(0.13f, 0.14f, 0.16f), dark);
            BuildParts.Box("Head", root, new Vector3(0f, 0.15f, 0.44f), new Vector3(0.2f, 0.19f, 0.21f), dark);
            BuildParts.Box("Beak", root, new Vector3(0f, 0.12f, 0.6f), new Vector3(0.12f, 0.05f, 0.14f), beak);

            return Finish(root, "mallard", 0.28f, 1.1f, body, dark);
        }

        /// <summary>Adds what every duck needs: wings, something to hit, and a voice called {id}_quack.</summary>
        static DuckView Finish(Transform root, string id, float hitRadius, float hitLength, Material wing, Material wingTip)
        {
            var hit = root.gameObject.AddComponent<CapsuleCollider>();
            hit.direction = 2;
            hit.radius = hitRadius;
            hit.height = hitLength;
            hit.center = new Vector3(0f, 0.04f, 0.1f);

            var view = root.gameObject.AddComponent<DuckView>();
            view.Configure(id, root.gameObject.AddComponent<DuckTarget>(),
                BuildWing("Left wing", root, -1f, wing, wingTip), BuildWing("Right wing", root, 1f, wing, wingTip),
                Speaker(root.gameObject), BuildParts.Sound($"{id}_quack"));
            // Switched off: the flock copies it for every duck it needs.
            root.gameObject.SetActive(false);
            return view;
        }

        static Transform BuildWing(string name, Transform parent, float side, Material body, Material dark)
        {
            var hinge = BuildParts.Child(name, parent, new Vector3(side * 0.14f, 0.08f, 0.03f));
            BuildParts.Box("Inner", hinge, new Vector3(side * 0.18f, 0f, 0f), new Vector3(0.36f, 0.04f, 0.28f), body);
            BuildParts.Box("Tip", hinge, new Vector3(side * 0.46f, 0f, -0.03f), new Vector3(0.22f, 0.035f, 0.2f), dark);
            return hinge;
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

        static ParticleSystem BuildFeathers(Transform parent)
        {
            var system = BuildParts.Child("Feathers", parent).gameObject.AddComponent<ParticleSystem>();
            var main = system.main;
            main.playOnAwake = false;
            main.loop = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 1000;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1f, 2.2f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 7f);
            main.gravityModifier = 0.25f;
            main.startSize3D = true;
            main.startSizeX = new ParticleSystem.MinMaxCurve(0.05f, 0.1f);
            main.startSizeY = 0.012f;
            main.startSizeZ = new ParticleSystem.MinMaxCurve(0.14f, 0.28f);
            main.startRotation3D = true;
            var anyAngle = new ParticleSystem.MinMaxCurve(-Mathf.PI, Mathf.PI);
            main.startRotationX = main.startRotationY = main.startRotationZ = anyAngle;

            var emission = system.emission;
            emission.enabled = false;
            var shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.2f;

            // A quick puff that stops short and then drifts down, like something light.
            var drag = system.limitVelocityOverLifetime;
            drag.enabled = true;
            drag.limit = 0.6f;
            drag.dampen = 0.12f;
            var spin = system.rotationOverLifetime;
            spin.enabled = true;
            spin.separateAxes = true;
            spin.x = spin.y = spin.z = new ParticleSystem.MinMaxCurve(-3f, 3f);
            var size = system.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.7f, 1f), new Keyframe(1f, 0f)));

            var look = system.GetComponent<ParticleSystemRenderer>();
            look.renderMode = ParticleSystemRenderMode.Mesh;
            look.mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            look.alignment = ParticleSystemRenderSpace.World;
            look.sharedMaterial = BuildParts.Glow("Feather", new Color(0.93f, 0.92f, 0.88f));
            look.shadowCastingMode = ShadowCastingMode.Off;
            return system;
        }
    }
}
