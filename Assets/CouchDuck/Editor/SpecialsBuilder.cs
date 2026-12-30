using System.Linq;
using CouchDuck.Core.Weapons;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Ducks;
using UnityEngine;
using UnityEngine.Rendering;

namespace CouchDuck.Editor
{
    /// <summary>Builds what you see and hear of the specials, out of the pieces in art/models/specials.py.</summary>
    static class SpecialsBuilder
    {
        // The shotgun can hit a few ducks at once, and each of them blows up. Ducks that explode set off each other.
        const int Speakers = 6, Waves = 10, Streaks = 8, BangSpeakers = 6;

        public static void Add(HuntRunner runner, DuckFlock flock)
        {
            var root = BuildParts.Child("Specials", flock.transform);
            var specials = root.gameObject.AddComponent<DuckSpecials>();
            specials.Configure(runner, flock);

            var speakers = Enumerable.Range(1, Speakers)
                .Select(i => DuckBuilder.Speaker(BuildParts.Child($"Special speaker {i}", root).gameObject)).ToArray();
            root.gameObject.AddComponent<SpecialSounds>().Configure(specials, speakers,
                SpecialDef.Kinds.Select(kind => BuildParts.Sound($"special_{kind}")).ToArray());

            var waves = BuildParts.Child("Shockwaves", root).gameObject.AddComponent<Shockwaves>();
            waves.Configure(Enumerable.Range(0, Waves).Select(_ => Wave(waves.transform)).ToArray());
            var stars = Stars(root);
            var sparks = Sparks(root);

            Effect<BounceEffect>("Bounce").SetLooks(Enumerable.Range(0, Streaks).Select(_ => Streak(root)).ToArray(), stars, sparks);
            var blast = Effect<BlastEffect>("Blast");
            blast.SetLooks(waves, stars, Fireballs(root), Clouds("Blast smoke", root, (0.9f, 1.7f), (1.6f, 3f), -0.08f, Dark, 0.75f), sparks);
            Effect<FireEffect>("Fire").SetLooks(Flames(root), Clouds("Fire smoke", root, (0.6f, 1.1f), (0.5f, 0.9f), -0.12f, Dark, 0.5f),
                Clouds("Steam", root, (0.7f, 1.3f), (0.6f, 1.1f), -0.1f, Color.white, 0.6f));
            Effect<FreezeEffect>("Freeze").SetLooks(waves, Shards(root), Flakes(root), Clouds("Cold mist", root, (0.6f, 1.2f), (0.8f, 1.6f), 0.02f, Color.white, 0.3f));

            AddExplosions(runner, flock, blast);

            T Effect<T>(string name) where T : SpecialEffect
            {
                var effect = BuildParts.Child(name, root).gameObject.AddComponent<T>();
                effect.Configure(specials, flock);
                return effect;
            }
        }

        /// <summary>For the ducks that explode by themselves.</summary>
        static void AddExplosions(HuntRunner runner, DuckFlock flock, BlastEffect blast)
        {
            var root = BuildParts.Child("Explosions", flock.transform);
            var speakers = Enumerable.Range(1, BangSpeakers).Select(i => DuckBuilder.Speaker(BuildParts.Child($"Bang speaker {i}", root).gameObject)).ToArray();
            var explosions = root.gameObject.AddComponent<Explosions>();
            explosions.Configure(runner, flock, blast, Scraps(root), speakers, BuildParts.Sound("duck_bang"));
            explosions.SetEgg(Clouds("Yolk", root, (0.4f, 0.8f), (0.35f, 0.8f), 0.7f, new Color(1f, 0.72f, 0.1f), 0.95f), BuildParts.Sound("egg_bang"));
        }

        /// <summary>The ice around a frozen duck. It was made for the mallard and gets stretched to fit the others.</summary>
        public static Renderer IceBlock(Transform duck, float hitRadius, float hitLength)
        {
            var block = Shape("Ice block", duck, BuildParts.Part("specials", "Ice block"),
                BuildParts.Shell("Ice block", new Color(0.4f, 0.82f, 1f, 0.95f), 0.3f, 1.4f, true));
            block.transform.localScale = new Vector3(hitRadius / 0.28f, hitRadius / 0.28f, hitLength / 1.1f);
            return block;
        }

        static readonly Color Dark = new Color(0.2f, 0.18f, 0.17f);

        static Renderer Wave(Transform parent) =>
            Shape("Wave", parent, Resources.GetBuiltinResource<Mesh>("Sphere.fbx"), BuildParts.Shell("Shockwave", Color.white, 0.05f, 2.2f, false));

        static LineRenderer Streak(Transform parent)
        {
            var line = BuildParts.Child("Bounce streak", parent).gameObject.AddComponent<LineRenderer>();
            line.sharedMaterial = BuildParts.Streak("Bullet streak");
            line.useWorldSpace = true;
            line.positionCount = 2;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.enabled = false;
            return line;
        }

        // Pops up, and is gone before you can look at it.
        static ParticleSystem Stars(Transform parent) =>
            Pieces("Stars", parent, 40, "Star", (0.13f, 0.17f), 0f, (1f, 1f), new AnimationCurve(new Keyframe(0f, 0.55f), new Keyframe(0.3f, 1f), new Keyframe(1f, 0f)));

        public static ParticleSystem Sparks(Transform parent)
        {
            var sparks = Pieces("Sparks", parent, 500, "Spark", (0.2f, 0.5f), 0.6f, (0.5f, 1.1f), Shrink);
            BurstParts.Slow(sparks, 4f);
            BurstParts.PointAhead(sparks);
            return sparks;
        }

        static ParticleSystem Fireballs(Transform parent)
        {
            var fire = Pieces("Fireballs", parent, 200, "Flame", (0.3f, 0.6f), -0.2f, (0.8f, 2.2f), Swell);
            BurstParts.Slow(fire, 5f);
            BurstParts.Fade(fire, Cooling);
            return fire;
        }

        static ParticleSystem Flames(Transform parent)
        {
            var flames = Pieces("Flames", parent, 2500, "Flame", (0.22f, 0.45f), -0.45f, (0.35f, 0.75f), Swell);
            BurstParts.StandUp(flames, 25f);
            BurstParts.Fade(flames, Cooling);
            return flames;
        }

        static ParticleSystem Shards(Transform parent)
        {
            var shards = Pieces("Ice shards", parent, 600, "Shard", (0.7f, 1.3f), 0.9f, (0.2f, 0.55f), Shrink);
            BurstParts.Tumble(shards, 300f);
            return shards;
        }

        // Light, so they shoot off, stop in the air and flutter down.
        public static ParticleSystem Scraps(Transform parent)
        {
            var scraps = Pieces("Balloon scraps", parent, 400, "Scrap", (1.2f, 2.2f), 0.35f, (0.2f, 0.5f), Shrink);
            BurstParts.Slow(scraps, 3f);
            BurstParts.Tumble(scraps, 500f);
            return scraps;
        }

        static ParticleSystem Flakes(Transform parent)
        {
            var flakes = Pieces("Snowflakes", parent, 900, "Flake", (1.1f, 2f), 0.05f, (0.16f, 0.34f), Shrink);
            BurstParts.Slow(flakes, 3f);
            BurstParts.Tumble(flakes, 120f);
            return flakes;
        }

        static AnimationCurve Shrink => new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.6f, 0.85f), new Keyframe(1f, 0f));
        static AnimationCurve Swell => new AnimationCurve(new Keyframe(0f, 0.45f), new Keyframe(0.3f, 1f), new Keyframe(1f, 0f));

        static Gradient Cooling => Fading(new[] { (Color.white, 0f), (new Color(1f, 0.75f, 0.6f), 0.5f), (new Color(0.55f, 0.2f, 0.15f), 1f) }, (1f, 0f), (1f, 1f));

        static ParticleSystem Pieces(string name, Transform parent, int most, string part, (float, float) seconds, float gravity, (float, float) metres, AnimationCurve size) =>
            BurstParts.Make(name, parent, most, seconds, (0f, 0f), gravity, metres, size, BuildParts.GlowOfPalette("Specials"), BuildParts.Part("specials", part));

        /// <param name="solid">How little you see through it at its thickest, from 0 to 1.</param>
        public static ParticleSystem Clouds(string name, Transform parent, (float, float) seconds, (float min, float max) metres, float gravity, Color colour, float solid)
        {
            var grow = new AnimationCurve(new Keyframe(0f, 0.4f), new Keyframe(0.35f, 0.8f), new Keyframe(1f, 1f));
            // The puff it is made of is ten centimetres across.
            var clouds = BurstParts.Make(name, parent, 600, seconds, (0f, 0f), gravity, (metres.min * 10f, metres.max * 10f), grow,
                BuildParts.Smoke("Special smoke", Color.white), BuildParts.Part("smoke", "Puff"));
            // Our own shader cannot draw them this way.
            clouds.GetComponent<ParticleSystemRenderer>().enableGPUInstancing = false;
            BurstParts.Slow(clouds, 3f);
            // Comes up late, or it would hide the fire it comes from.
            BurstParts.Fade(clouds, Fading(new[] { (colour, 0f) }, (0f, 0f), (solid, 0.25f), (solid * 0.7f, 0.55f), (0f, 1f)));
            return clouds;
        }

        static Gradient Fading((Color colour, float at)[] colours, params (float alpha, float at)[] alphas)
        {
            var gradient = new Gradient();
            gradient.SetKeys(colours.Select(key => new GradientColorKey(key.colour, key.at)).ToArray(),
                alphas.Select(key => new GradientAlphaKey(key.alpha, key.at)).ToArray());
            return gradient;
        }

        static Renderer Shape(string name, Transform parent, Mesh mesh, Material material)
        {
            var shape = BuildParts.Child(name, parent).gameObject;
            shape.AddComponent<MeshFilter>().sharedMesh = mesh;
            var look = shape.AddComponent<MeshRenderer>();
            look.sharedMaterial = material;
            look.shadowCastingMode = ShadowCastingMode.Off;
            look.enabled = false;
            return look;
        }
    }
}
