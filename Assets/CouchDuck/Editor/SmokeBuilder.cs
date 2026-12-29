using CouchDuck.Game.Weapons;
using UnityEngine;

namespace CouchDuck.Editor
{
    /// <summary>Gives a gun its smoke. Call it when the gun is finished.</summary>
    static class SmokeBuilder
    {
        // Metres per second. It rises, and a light breeze takes it to the right, away from what you aim at.
        const float Breeze = 0.1f;
        const float Rise = 0.22f;

        /// <param name="puffs">How many clouds one shot makes.</param>
        /// <param name="size">How wide such a cloud gets, in metres.</param>
        /// <param name="heat">How hot one shot makes the barrel, from 0 to 1. The hotter, the longer it smokes afterwards.</param>
        /// <param name="sideways">Out to both sides, like the fire of a gun with a brake at the end of its barrel.</param>
        public static void Add(Gun gun, Transform model, int puffs, float size, float heat, bool sideways = false)
        {
            var barrel = BuildParts.Child("Smoke", model, gun.transform.Find("Muzzle").localPosition);
            var clouds = Make("Puffs", barrel);
            // They shoot out and stop. It would stop the wind as well, so the wisp goes without.
            var drag = clouds.limitVelocityOverLifetime;
            drag.enabled = true;
            drag.limit = 100f;
            drag.drag = 5f;
            drag.multiplyDragByParticleSize = false;
            drag.multiplyDragByParticleVelocity = true;

            var wisp = Make("Wisp", barrel);
            var wind = wisp.velocityOverLifetime;
            wind.enabled = true;
            wind.space = ParticleSystemSimulationSpace.World;
            wind.x = Breeze;
            wind.y = Rise;
            // Or it would be a straight line.
            var curl = wisp.noise;
            curl.enabled = true;
            curl.strength = 0.08f;
            curl.frequency = 4f;
            curl.scrollSpeed = 0.8f;

            var smoke = gun.gameObject.AddComponent<GunSmoke>();
            smoke.Configure(gun, barrel, clouds, wisp);
            smoke.SetAmount(puffs, size, heat, sideways);
        }

        static ParticleSystem Make(string name, Transform barrel)
        {
            // It starts small, grows as it slows down, and fades away.
            var grow = new AnimationCurve(new Keyframe(0f, 0.3f), new Keyframe(0.35f, 0.8f), new Keyframe(1f, 1f));
            var smoke = BurstParts.Make(name, barrel, 250, (0.5f, 0.5f), (0f, 0f), 0f, (1f, 1f), grow,
                BuildParts.Smoke("Gun smoke", new Color(0.95f, 0.95f, 0.97f)), BuildParts.Part("smoke", "Puff"));
            // Not in the scope, just like the fire.
            smoke.gameObject.layer = ScopeBuilder.TracerLayer;
            // Our own shader cannot draw them this way.
            smoke.GetComponent<ParticleSystemRenderer>().enableGPUInstancing = false;
            var fade = smoke.colorOverLifetime;
            fade.enabled = true;
            var alpha = new Gradient();
            alpha.SetKeys(new[] { new GradientColorKey(Color.white, 0f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.8f, 0.4f), new GradientAlphaKey(0f, 1f) });
            fade.color = alpha;
            return smoke;
        }
    }
}
