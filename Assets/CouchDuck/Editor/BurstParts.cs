using UnityEngine;
using UnityEngine.Rendering;

namespace CouchDuck.Editor
{
    /// <summary>Makes the particle systems of the effects. They stay quiet until a script tells them to emit, and everything they throw stays behind in the world.</summary>
    static class BurstParts
    {
        /// <param name="gravity">1 falls like a stone, below 0 rises.</param>
        /// <param name="sizes">Times the size of the mesh.</param>
        /// <param name="sizeOverLife">From 0 to 1 over its life, as a share of its size.</param>
        public static ParticleSystem Make(string name, Transform parent, int most, (float min, float max) seconds, (float min, float max) speed,
            float gravity, (float min, float max) sizes, AnimationCurve sizeOverLife, Material material, params Mesh[] meshes)
        {
            var system = BuildParts.Child(name, parent).gameObject.AddComponent<ParticleSystem>();
            var main = system.main;
            main.playOnAwake = false;
            main.loop = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = most;
            main.startLifetime = new ParticleSystem.MinMaxCurve(seconds.min, seconds.max);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed.min, speed.max);
            main.gravityModifier = gravity;
            main.startSize = new ParticleSystem.MinMaxCurve(sizes.min, sizes.max);
            main.startRotation3D = true;
            main.startRotationX = main.startRotationY = main.startRotationZ = new ParticleSystem.MinMaxCurve(-Mathf.PI, Mathf.PI);

            var emission = system.emission;
            emission.enabled = false;
            var shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.25f;
            var size = system.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, sizeOverLife);

            var look = system.GetComponent<ParticleSystemRenderer>();
            look.renderMode = ParticleSystemRenderMode.Mesh;
            look.SetMeshes(meshes);
            look.alignment = ParticleSystemRenderSpace.World;
            look.sharedMaterial = material;
            look.shadowCastingMode = ShadowCastingMode.Off;
            return system;
        }

        /// <summary>They shoot off and slow down, the higher the drag the sooner.</summary>
        public static void Slow(ParticleSystem system, float drag)
        {
            var limit = system.limitVelocityOverLifetime;
            limit.enabled = true;
            limit.limit = 1000f;
            limit.drag = drag;
            limit.multiplyDragByParticleSize = false;
            limit.multiplyDragByParticleVelocity = false;
        }

        /// <summary>The Z of the mesh points the way each one flies.</summary>
        public static void PointAhead(ParticleSystem system)
        {
            var main = system.main;
            main.startRotationX = main.startRotationY = main.startRotationZ = 0f;
            system.GetComponent<ParticleSystemRenderer>().alignment = ParticleSystemRenderSpace.Velocity;
        }

        /// <summary>The Y of the mesh stays up, give or take a few degrees.</summary>
        public static void StandUp(ParticleSystem system, float degrees)
        {
            var main = system.main;
            var lean = degrees * Mathf.Deg2Rad;
            main.startRotationX = main.startRotationZ = new ParticleSystem.MinMaxCurve(-lean, lean);
        }

        /// <param name="degrees">The most they turn in a second, around each axis.</param>
        public static void Tumble(ParticleSystem system, float degrees)
        {
            var turn = system.rotationOverLifetime;
            turn.enabled = true;
            turn.separateAxes = true;
            var most = degrees * Mathf.Deg2Rad;
            turn.x = turn.y = turn.z = new ParticleSystem.MinMaxCurve(-most, most);
        }

        public static void Fade(ParticleSystem system, Gradient colours)
        {
            var fade = system.colorOverLifetime;
            fade.enabled = true;
            fade.color = colours;
        }
    }
}
