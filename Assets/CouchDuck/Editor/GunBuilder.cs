using CouchDuck.Core.Economy;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Weapons;
using UnityEngine;
using UnityEngine.Rendering;

namespace CouchDuck.Editor
{
    /// <summary>Builds guns out of grey boxes until the real models arrive in M4. The origin is the grip, barrel along +Z.</summary>
    static class GunBuilder
    {
        /// <summary>One gun per shop item. Starts switched off, the Armoury puts out the ones you own.</summary>
        public static Gun Build(HuntRunner runner, ItemDef item, Transform slot)
        {
            switch (item.weapon)
            {
                case "pistol": return BuildPistol(runner, item, slot);
                default: throw new System.ArgumentException($"GunBuilder cannot build a '{item.weapon}' yet");
            }
        }

        static Gun BuildPistol(HuntRunner runner, ItemDef item, Transform slot)
        {
            var root = BuildParts.Child(item.name, slot);
            root.gameObject.SetActive(false);
            var steel = BuildParts.Paint("Gun steel", new Color(0.3f, 0.31f, 0.33f));
            var grip = BuildParts.Paint("Gun grip", new Color(0.17f, 0.17f, 0.18f));
            var sight = BuildParts.Glow("Gun sight", new Color(1f, 0.55f, 0.15f));

            var model = BuildParts.Child("Model", root);
            var handle = BuildParts.Box("Handle", model, new Vector3(0f, -0.02f, -0.005f), new Vector3(0.03f, 0.11f, 0.045f), grip);
            handle.transform.localRotation = Quaternion.Euler(12f, 0f, 0f);
            BuildParts.Box("Frame", model, new Vector3(0f, 0.043f, 0.05f), new Vector3(0.028f, 0.022f, 0.17f), grip);
            BuildParts.Box("Trigger guard", model, new Vector3(0f, 0.018f, 0.055f), new Vector3(0.01f, 0.03f, 0.045f), grip);
            BuildParts.Box("Barrel", model, new Vector3(0f, 0.068f, 0.06f), new Vector3(0.014f, 0.014f, 0.176f), grip);

            var slide = BuildParts.Child("Slide", model, new Vector3(0f, 0.069f, 0.05f));
            BuildParts.Box("Top", slide, Vector3.zero, new Vector3(0.032f, 0.032f, 0.19f), steel);
            BuildParts.Box("Front sight", slide, new Vector3(0f, 0.021f, 0.085f), new Vector3(0.004f, 0.01f, 0.006f), sight);
            BuildParts.Box("Rear sight left", slide, new Vector3(-0.009f, 0.021f, -0.085f), new Vector3(0.006f, 0.01f, 0.006f), grip);
            BuildParts.Box("Rear sight right", slide, new Vector3(0.009f, 0.021f, -0.085f), new Vector3(0.006f, 0.01f, 0.006f), grip);

            // Not part of the kicking model, so a shot always starts from where the player is aiming.
            var muzzle = BuildParts.Child("Muzzle", root, new Vector3(0f, 0.069f, 0.15f));
            var gun = root.gameObject.AddComponent<Gun>();
            gun.Configure(runner, item.id, slot, muzzle);
            root.gameObject.AddComponent<GunFeedback>().Configure(gun, model, slide, BuildFlash(muzzle));
            root.gameObject.AddComponent<Tracer>().Configure(gun, BuildTracer(root));
            AddSounds(root.gameObject, gun, item.weapon);
            return gun;
        }

        static void AddSounds(GameObject root, Gun gun, string type)
        {
            AudioClip Clip(string what) => BuildParts.Sound($"{type}_{what}");
            var source = root.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.dopplerLevel = 0f;
            // Mostly from where the gun is, but never all in one ear.
            source.spatialBlend = 0.7f;
            root.AddComponent<GunSounds>().Configure(gun, source, Clip("fire"), Clip("dry"), Clip("reload"), Clip("empty"));
        }

        static GameObject BuildFlash(Transform muzzle)
        {
            var glow = BuildParts.Glow("Muzzle flash", new Color(1f, 0.85f, 0.4f));
            var flash = BuildParts.Child("Flash", muzzle, new Vector3(0f, 0f, 0.03f));
            for (var i = 0; i < 2; i++)
            {
                var burst = BuildParts.Box("Burst", flash, Vector3.zero, new Vector3(0.05f, 0.05f, 0.05f), glow);
                burst.transform.localRotation = Quaternion.Euler(45f * i, 0f, 45f);
                burst.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            }
            flash.gameObject.SetActive(false);
            return flash.gameObject;
        }

        static LineRenderer BuildTracer(Transform root)
        {
            var line = BuildParts.Child("Tracer line", root).gameObject.AddComponent<LineRenderer>();
            line.sharedMaterial = BuildParts.Glow("Tracer", new Color(1f, 0.9f, 0.55f));
            line.useWorldSpace = true;
            line.positionCount = 2;
            line.startWidth = 0.01f;
            line.endWidth = 0.05f;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.enabled = false;
            return line;
        }
    }
}
