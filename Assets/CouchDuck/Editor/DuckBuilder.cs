using System.Linq;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Ducks;
using UnityEngine;
using UnityEngine.Rendering;

namespace CouchDuck.Editor
{
    /// <summary>Turns the duck models into ducks you can shoot and hear. Nose along +Z, about a metre long.</summary>
    static class DuckBuilder
    {
        const int EffectSpeakers = 10;

        public static void Build(HuntRunner runner)
        {
            var root = new GameObject("Ducks").transform;
            var flock = root.gameObject.AddComponent<DuckFlock>();
            flock.Configure(runner, new[] { BuildDuck(root, "mallard", 0.28f, 1.1f, new Vector3(0f, 0.16f, 0.45f), 0.14f) });

            var speakers = Enumerable.Range(1, EffectSpeakers)
                .Select(i => Speaker(BuildParts.Child($"Effect speaker {i}", root).gameObject)).ToArray();
            root.gameObject.AddComponent<DuckEffects>().Configure(flock, BuildFeathers(root), speakers,
                BuildParts.Sound("duck_pop"), BuildParts.Sound("duck_drop"), BuildParts.Sound("duck_thud"));
            SpecialsBuilder.Add(runner, flock);
            GoreBuilder.Add(runner, flock);
        }

        /// <summary>Everything a duck needs: a model called {id} with a body and two wings, something to hit, and a voice called {id}_quack.</summary>
        /// <param name="head">The middle of its head in the model. A shot this close to it, by headRadius, is a headshot.</param>
        static DuckView BuildDuck(Transform parent, string id, float hitRadius, float hitLength, Vector3 head, float headRadius)
        {
            var root = BuildParts.Child(char.ToUpperInvariant(id[0]) + id.Substring(1), parent);
            var model = BuildParts.Model(id, root);

            var hit = root.gameObject.AddComponent<CapsuleCollider>();
            hit.direction = 2;
            hit.radius = hitRadius;
            hit.height = hitLength;
            hit.center = new Vector3(0f, 0.04f, 0.1f);

            var target = root.gameObject.AddComponent<DuckTarget>();
            target.Configure(head, headRadius);
            var view = root.gameObject.AddComponent<DuckView>();
            view.Configure(id, target, model.Find("Left wing"), model.Find("Right wing"),
                Speaker(root.gameObject), BuildParts.Sound($"{id}_quack"));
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
