using System.Linq;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Critters;
using CouchDuck.Game.Ducks;
using CouchDuck.Game.World;
using UnityEngine;
using UnityEngine.Rendering;

namespace CouchDuck.Editor
{
    /// <summary>Builds the blood and the flying bits out of the parts of art/models/bits.py.</summary>
    static class GoreBuilder
    {
        const int Speakers = 5;

        public static FlyingBits Add(HuntRunner runner, Lake lake, DuckFlock flock, CritterPack critters)
        {
            var root = BuildParts.Child("Gore", flock.transform);
            var speakers = Enumerable.Range(1, Speakers)
                .Select(i => DuckBuilder.Speaker(BuildParts.Child($"Splat speaker {i}", root).gameObject)).ToArray();
            var gore = root.gameObject.AddComponent<Gore>();
            gore.Configure(runner, flock, critters, speakers, BuildParts.Sound("duck_splat"));

            // The drop is ten centimetres across, so these sizes are in tenths of a metre.
            var drop = BuildParts.Part("bits", "Drop");
            var puff = new AnimationCurve(new Keyframe(0f, 0.3f), new Keyframe(0.25f, 1f), new Keyframe(1f, 0f));
            var shrink = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.7f, 0.9f), new Keyframe(1f, 0f));
            var clouds = BurstParts.Make("Blood clouds", root, 800, (0.25f, 0.55f), (0.4f, 2.6f), 0.1f, (1.8f, 4.5f), puff, BuildParts.Palette(), drop);
            var drops = BurstParts.Make("Blood drops", root, 2000, (0.7f, 1.7f), (1f, Gore.DropSpeed), 1f, (0.5f, 1.4f), shrink, BuildParts.Palette(), drop);
            var bits = Bits(runner, lake, root);
            gore.SetLooks(clouds, drops, bits);
            return bits;
        }

        static FlyingBits Bits(HuntRunner runner, Lake lake, Transform parent)
        {
            var bits = BuildParts.Child("Bits", parent).gameObject.AddComponent<FlyingBits>();
            bits.Configure(runner, lake, FlyingBits.Names.Select(name => Template(name, bits.transform)).ToArray());
            return bits;
        }

        // Switched off: it is copied for every one that flies.
        static Bit Template(string name, Transform parent)
        {
            var bit = BuildParts.Child(name, parent).gameObject;
            bit.AddComponent<MeshFilter>().sharedMesh = BuildParts.Part("bits", name);
            var look = bit.AddComponent<MeshRenderer>();
            look.sharedMaterial = BuildParts.Palette();
            // There can be hundreds.
            look.shadowCastingMode = ShadowCastingMode.Off;
            bit.SetActive(false);
            return bit.AddComponent<Bit>();
        }
    }
}
