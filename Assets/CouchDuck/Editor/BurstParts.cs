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
    }
}
