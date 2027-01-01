using System.Linq;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Ducks;
using CouchDuck.Game.Weapons;
using UnityEngine;

namespace CouchDuck.Editor
{
    /// <summary>Builds the bomber, the rotten eggs it drops, and what such an egg does to a gun.</summary>
    static class EggBuilder
    {
        const int Speakers = 3;

        public static DuckView BuildBomber(Transform parent)
        {
            var view = DuckBuilder.BuildDuck(parent, "bomber", 0.33f, 1.16f, 0.1f, new Vector3(0f, 0.17f, 0.42f), 0.17f);
            // Under its belly, where the model carries them.
            view.SetBulk(1f, new Vector3(0f, -0.35f, 0f));
            return view;
        }

        public static DuckView BuildRotten(Transform parent)
        {
            // An egg is all head.
            var view = DuckBuilder.BuildDuck(parent, "rotten", 0.28f, 0.72f, -0.055f, Vector3.zero, 0.34f);
            // Green. The eggs of Mother Goose have a warm light.
            view.gameObject.AddComponent<LeaderGlow>().Configure(GooseBuilder.Glow("Glow", view.transform, "Rotten glow", new Color(1.5f, 4.5f, 0.5f, 0.7f)), 11f, alone: true);
            return view;
        }

        /// <summary>The egg on a gun. Nobody sees it until the gun is jammed.</summary>
        /// <param name="muzzleAt">The end of the barrel.</param>
        public static void AddTo(Gun gun, Transform model, Vector3 muzzleAt)
        {
            // A longer gun gets more of it.
            var size = Mathf.Lerp(0.85f, 1.35f, Mathf.InverseLerp(0.15f, 0.6f, muzzleAt.z));
            var egg = BuildParts.Child("Egg", model, new Vector3(0f, muzzleAt.y + 0.01f, muzzleAt.z * 0.55f));
            egg.gameObject.AddComponent<MeshFilter>().sharedMesh = BuildParts.Part("gun_egg", "Egg");
            egg.gameObject.AddComponent<MeshRenderer>().sharedMaterial = BuildParts.Palette();
            egg.gameObject.SetActive(false);
            gun.gameObject.AddComponent<GunEgg>().Configure(gun, egg, size);
        }

        public static void AddEffects(HuntRunner runner, Armoury armoury)
        {
            var root = BuildParts.Child("Egg splats", armoury.transform);
            // The drop is ten centimetres long, so these are one or two.
            var shrink = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.6f, 0.9f), new Keyframe(1f, 0f));
            var drops = BurstParts.Make("Slime drops", root, 200, (0.35f, 0.8f), (0.3f, 2f), 1f, (0.12f, 0.3f), shrink, BuildParts.Palette(), BuildParts.Part("gun_egg", "Drop"));
            var speakers = Enumerable.Range(1, Speakers).Select(i => Speaker(BuildParts.Child($"Egg splat speaker {i}", root).gameObject)).ToArray();
            root.gameObject.AddComponent<EggSplats>().Configure(runner, armoury, drops, speakers,
                BuildParts.Sound("gun_splat"), BuildParts.Sound("gun_stuck"), BuildParts.Sound("gun_clean"));
        }

        // Like the sounds of the gun itself: from where it is, but never all in one ear.
        public static AudioSource Speaker(GameObject owner)
        {
            var source = owner.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.dopplerLevel = 0f;
            source.spatialBlend = 0.7f;
            return source;
        }
    }
}
