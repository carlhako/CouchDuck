using System.Linq;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Ducks;
using UnityEngine;
using UnityEngine.Rendering;

namespace CouchDuck.Editor
{
    /// <summary>Builds the flames, blasts and ice of the specials, all out of small glowing cubes.</summary>
    static class SpecialsBuilder
    {
        const int Speakers = 6;

        static readonly Color Yellow = new Color(1f, 0.85f, 0.3f), Red = new Color(1f, 0.3f, 0.08f);
        static readonly Color White = new Color(0.95f, 1f, 1f), Blue = new Color(0.5f, 0.8f, 1f);

        public static void Add(HuntRunner runner, DuckFlock flock)
        {
            var root = BuildParts.Child("Specials", flock.transform);
            var specials = root.gameObject.AddComponent<DuckSpecials>();
            specials.Configure(runner, flock);

            var speakers = Enumerable.Range(1, Speakers)
                .Select(i => DuckBuilder.Speaker(BuildParts.Child($"Special speaker {i}", root).gameObject)).ToArray();
            var effects = root.gameObject.AddComponent<SpecialEffects>();
            effects.Configure(specials, flock, speakers);
            // Flames rise, ice falls.
            var flames = Cubes("Flames", root, (0.25f, 0.6f), (0.3f, 1.2f), -0.35f, (0.1f, 0.26f), Yellow, Red);
            var chunks = Cubes("Blast", root, (0.2f, 0.4f), (5f, 15f), 0f, (0.12f, 0.45f), Yellow, Red);
            var shards = Cubes("Ice", root, (0.6f, 1.3f), (0.8f, 3f), 0.35f, (0.05f, 0.16f), White, Blue);
            effects.SetLooks(flames, chunks, shards, Line(root), Flash(root));
            effects.SetSounds(BuildParts.Sound("special_bounce"), BuildParts.Sound("special_blast"),
                BuildParts.Sound("special_fire"), BuildParts.Sound("special_freeze"));
        }

        static ParticleSystem Cubes(string name, Transform parent, (float min, float max) seconds, (float min, float max) speed,
            float gravity, (float min, float max) sizes, Color from, Color to)
        {
            var system = BuildParts.Child(name, parent).gameObject.AddComponent<ParticleSystem>();
            var main = system.main;
            main.playOnAwake = false;
            main.loop = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 1500;
            main.startLifetime = new ParticleSystem.MinMaxCurve(seconds.min, seconds.max);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed.min, speed.max);
            main.gravityModifier = gravity;
            main.startSize = new ParticleSystem.MinMaxCurve(sizes.min, sizes.max);
            main.startColor = new ParticleSystem.MinMaxGradient(from, to);
            main.startRotation3D = true;
            main.startRotationX = main.startRotationY = main.startRotationZ = new ParticleSystem.MinMaxCurve(-Mathf.PI, Mathf.PI);

            var emission = system.emission;
            emission.enabled = false;
            var shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.25f;
            var size = system.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

            var look = system.GetComponent<ParticleSystemRenderer>();
            look.renderMode = ParticleSystemRenderMode.Mesh;
            look.mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            look.alignment = ParticleSystemRenderSpace.World;
            look.sharedMaterial = BuildParts.Sparkle("Special sparkle");
            look.shadowCastingMode = ShadowCastingMode.Off;
            return system;
        }

        static LineRenderer Line(Transform parent)
        {
            var line = BuildParts.Child("Bounce line", parent).gameObject.AddComponent<LineRenderer>();
            line.sharedMaterial = BuildParts.Glow("Tracer", new Color(1f, 0.9f, 0.55f));
            line.useWorldSpace = true;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.enabled = false;
            return line;
        }

        static Transform Flash(Transform parent)
        {
            var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ball.name = "Flash";
            // Or it would stop bullets.
            Object.DestroyImmediate(ball.GetComponent<Collider>());
            ball.transform.SetParent(parent, false);
            var look = ball.GetComponent<Renderer>();
            look.sharedMaterial = BuildParts.Glow("Blast flash", new Color(1f, 0.93f, 0.7f));
            look.shadowCastingMode = ShadowCastingMode.Off;
            ball.SetActive(false);
            return ball.transform;
        }
    }
}
