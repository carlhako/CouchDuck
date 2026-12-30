using CouchDuck.Game.Critters;
using CouchDuck.Game.Ducks;
using CouchDuck.Game.World;
using UnityEngine;
using UnityEngine.Rendering;

namespace CouchDuck.Editor
{
    /// <summary>Puts the lake and the land around it in the scene, from art/models/lake.py, and builds the splashes from art/models/splash.py.</summary>
    static class LakeBuilder
    {
        public static Lake Build()
        {
            var root = new GameObject("Lake");
            var model = BuildParts.Model("lake", root.transform);
            // Bullets stop here too.
            var land = model.Find("Land").gameObject.AddComponent<MeshCollider>();
            land.sharedMesh = land.GetComponent<MeshFilter>().sharedMesh;

            var water = model.Find("Water").GetComponent<Renderer>();
            water.sharedMaterial = BuildParts.Water("Water");
            water.shadowCastingMode = ShadowCastingMode.Off;
            root.AddComponent<Ripples>();

            var lake = root.AddComponent<Lake>();
            lake.Configure(land);
            return lake;
        }

        public static void AddSplashes(Lake lake, DuckFlock flock, CritterPack critters, FlyingBits bits, CrowdBoss crowd)
        {
            var root = BuildParts.Child("Splashes", flock.transform);
            // The drops are ten centimetres long.
            var shrink = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.7f, 0.8f), new Keyframe(1f, 0f));
            var drops = BurstParts.Make("Drops", root, 1500, (0.7f, 1.15f), (0f, 0f), 1f, (0.5f, 1.5f), shrink, BuildParts.ManyOfPalette("Drops"),
                BuildParts.Part("splash", "Drop"), BuildParts.Part("splash", "Blue drop"));
            var spray = SpecialsBuilder.Clouds("Spray", root, (0.4f, 0.8f), (0.4f, 0.9f), 0.25f, new Color(0.93f, 0.97f, 1f), 0.55f);

            var splashes = root.gameObject.AddComponent<Splashes>();
            splashes.Configure(flock, critters, bits, crowd, lake.GetComponent<Ripples>());
            splashes.SetLooks(drops, spray);
        }
    }
}
