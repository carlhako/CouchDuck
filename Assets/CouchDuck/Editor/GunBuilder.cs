using System.Linq;
using CouchDuck.Core.Economy;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Weapons;
using UnityEngine;
using UnityEngine.Rendering;

namespace CouchDuck.Editor
{
    /// <summary>Builds the guns: the pistol from its model, the others out of grey boxes until theirs arrive. The origin is the grip, barrel along +Z.</summary>
    static class GunBuilder
    {
        // More than a whole wave of shots. After that the oldest one on the ground is used again.
        const int ShellsPerGun = 30;

        /// <summary>One gun per shop item. Starts switched off, the Armoury puts out the ones you own.</summary>
        public static Gun Build(HuntRunner runner, ItemDef item, Transform slot)
        {
            switch (item.weapon)
            {
                case "pistol": return BuildPistol(runner, item, slot);
                case "shotgun": return BuildShotgun(runner, item, slot);
                case "rifle": return BuildRifle(runner, item, slot);
                case "sniper": return BuildSniper(runner, item, slot);
                default: throw new System.ArgumentException($"GunBuilder cannot build a '{item.weapon}' yet");
            }
        }

        // The shapes are in art/models/pistol.py. Move the sights or the counter there and here.
        static Gun BuildPistol(HuntRunner runner, ItemDef item, Transform slot)
        {
            var model = BuildParts.Model("pistol", Root(item, slot));
            var slide = model.Find("Slide");
            BuildParts.Box("Front sight", slide, new Vector3(0f, 0.021f, 0.085f), new Vector3(0.004f, 0.01f, 0.006f), Sight());

            var gun = Finish(runner, item, slot, model, slide, new Vector3(0f, 0.069f, 0.15f), slideTravel: 0.045f);
            var port = BuildParts.Child("Shell port", model, new Vector3(0.016f, 0.08f, 0.03f));
            gun.gameObject.AddComponent<ShellEjector>().Configure(gun, port, Enumerable.Range(0, ShellsPerGun).Select(_ => BuildShell(gun.transform)).ToArray());
            // On the slide, which would cover it otherwise.
            CounterBuilder.Add(gun, slide, new Vector3(0f, 0f, -0.097f));
            return gun;
        }

        // Short and without a stock, so it never bumps into the player or the couch.
        static Gun BuildShotgun(HuntRunner runner, ItemDef item, Transform slot)
        {
            var root = Begin(item, slot, out var model);
            var (steel, grip, sight) = (Steel(), Grip(), Sight());
            BuildParts.Box("Receiver", model, new Vector3(0f, 0.05f, 0.055f), new Vector3(0.036f, 0.058f, 0.21f), steel);
            BuildParts.Box("Trigger guard", model, new Vector3(0f, 0.01f, 0.055f), new Vector3(0.01f, 0.03f, 0.05f), grip);
            BuildParts.Box("Barrel", model, new Vector3(0f, 0.064f, 0.36f), new Vector3(0.024f, 0.024f, 0.4f), steel);
            BuildParts.Box("Tube", model, new Vector3(0f, 0.036f, 0.34f), new Vector3(0.02f, 0.02f, 0.36f), grip);
            BuildParts.Box("Front sight", model, new Vector3(0f, 0.081f, 0.55f), new Vector3(0.006f, 0.01f, 0.008f), sight);
            BuildParts.Box("Rear sight left", model, new Vector3(-0.01f, 0.084f, -0.03f), new Vector3(0.006f, 0.01f, 0.008f), grip);
            BuildParts.Box("Rear sight right", model, new Vector3(0.01f, 0.084f, -0.03f), new Vector3(0.006f, 0.01f, 0.008f), grip);

            // On top, where you see it while aiming.
            var port = BuildParts.Child("Open port", model, new Vector3(0f, 0.08f, 0.09f));
            BuildParts.Box("Shell", port, Vector3.zero, new Vector3(0.018f, 0.008f, 0.05f), BuildParts.Paint("Shell", new Color(0.8f, 0.14f, 0.1f)));
            BuildParts.Box("Brass", port, new Vector3(0f, 0f, -0.032f), new Vector3(0.018f, 0.008f, 0.014f), BuildParts.Paint("Shell brass", new Color(0.85f, 0.65f, 0.25f)));
            port.gameObject.SetActive(false);
            var light = BuildParts.Box("Reload light", model, new Vector3(0f, 0.081f, 0.085f), new Vector3(0.026f, 0.012f, 0.075f), sight);
            light.SetActive(false);

            var pumpAt = new Vector3(0f, 0.036f, 0.34f);
            var pump = BuildParts.Child("Pump", model, pumpAt);
            var wood = BuildParts.Paint("Gun wood", new Color(0.45f, 0.27f, 0.14f));
            BuildParts.Box("Wood", pump, Vector3.zero, new Vector3(0.042f, 0.036f, 0.14f), wood);
            for (var i = -2; i <= 2; i++)
                BuildParts.Box("Rib", pump, new Vector3(0f, 0f, 0.025f * i), new Vector3(0.046f, 0.03f, 0.01f), wood);

            var gun = Finish(runner, item, slot, model, null, new Vector3(0f, 0.064f, 0.57f), BuildParts.Child("Foregrip", root, pumpAt));
            root.gameObject.AddComponent<ReloadLight>().Configure(gun, light);
            CounterBuilder.Add(gun, model, new Vector3(0f, 0.056f, -0.053f));
            root.gameObject.AddComponent<PumpAction>().Configure(gun, pump, port.gameObject, root.GetComponent<AudioSource>(),
                BuildParts.Sound($"{item.weapon}_pump_back"), BuildParts.Sound($"{item.weapon}_pump_forward"));
            return gun;
        }

        // The magazine sits in front of the trigger and a rail runs along the top, so it never looks like the shotgun.
        static Gun BuildRifle(HuntRunner runner, ItemDef item, Transform slot)
        {
            var root = Begin(item, slot, out var model);
            var (steel, grip, sight) = (Steel(), Grip(), Sight());
            var green = BuildParts.Paint("Gun green", new Color(0.3f, 0.36f, 0.22f));
            BuildParts.Box("Receiver", model, new Vector3(0f, 0.05f, 0.075f), new Vector3(0.036f, 0.056f, 0.25f), green);
            BuildParts.Box("Trigger guard", model, new Vector3(0f, 0.01f, 0.055f), new Vector3(0.01f, 0.03f, 0.05f), grip);
            BuildParts.Box("Rail", model, new Vector3(0f, 0.081f, 0.17f), new Vector3(0.016f, 0.008f, 0.4f), grip);
            BuildParts.Box("Barrel", model, new Vector3(0f, 0.058f, 0.43f), new Vector3(0.016f, 0.016f, 0.18f), steel);
            BuildParts.Box("Muzzle brake", model, new Vector3(0f, 0.058f, 0.51f), new Vector3(0.026f, 0.026f, 0.05f), grip);
            var magazine = BuildParts.Box("Magazine", model, new Vector3(0f, -0.035f, 0.145f), new Vector3(0.024f, 0.13f, 0.055f), steel);
            magazine.transform.localRotation = Quaternion.Euler(-14f, 0f, 0f);

            var frontAt = new Vector3(0f, 0.05f, 0.29f);
            BuildParts.Box("Front", model, frontAt, new Vector3(0.044f, 0.046f, 0.18f), green);
            for (var i = -2; i <= 2; i++)
                BuildParts.Box("Vent", model, frontAt + new Vector3(0f, 0.004f, 0.033f * i), new Vector3(0.047f, 0.016f, 0.016f), grip);

            BuildParts.Box("Front sight", model, new Vector3(0f, 0.092f, 0.36f), new Vector3(0.005f, 0.014f, 0.008f), sight);
            BuildParts.Box("Rear sight left", model, new Vector3(-0.01f, 0.091f, -0.02f), new Vector3(0.006f, 0.012f, 0.008f), grip);
            BuildParts.Box("Rear sight right", model, new Vector3(0.01f, 0.091f, -0.02f), new Vector3(0.006f, 0.012f, 0.008f), grip);
            var light = BuildParts.Box("Reload light", model, new Vector3(0f, 0.084f, 0.085f), new Vector3(0.026f, 0.012f, 0.075f), sight);
            light.SetActive(false);

            // Rattles back and forth with every shot.
            var bolt = BuildParts.Child("Bolt", model, new Vector3(0.022f, 0.06f, 0.11f));
            BuildParts.Box("Knob", bolt, Vector3.zero, new Vector3(0.022f, 0.012f, 0.014f), steel);

            var gun = Finish(runner, item, slot, model, bolt, new Vector3(0f, 0.058f, 0.54f), BuildParts.Child("Foregrip", root, frontAt));
            root.gameObject.AddComponent<ReloadLight>().Configure(gun, light);
            CounterBuilder.Add(gun, model, new Vector3(0f, 0.056f, -0.053f));
            return gun;
        }

        // The longest gun, with a big scope on top instead of sights.
        static Gun BuildSniper(HuntRunner runner, ItemDef item, Transform slot)
        {
            var root = Begin(item, slot, out var model);
            var (steel, grip, sight) = (Steel(), Grip(), Sight());
            var tan = BuildParts.Paint("Gun tan", new Color(0.62f, 0.53f, 0.38f));
            BuildParts.Box("Receiver", model, new Vector3(0f, 0.048f, 0.075f), new Vector3(0.036f, 0.05f, 0.25f), tan);
            BuildParts.Box("Trigger guard", model, new Vector3(0f, 0.01f, 0.055f), new Vector3(0.01f, 0.03f, 0.05f), grip);
            BuildParts.Box("Rail", model, new Vector3(0f, 0.077f, 0.1f), new Vector3(0.016f, 0.01f, 0.2f), grip);
            BuildParts.Box("Magazine", model, new Vector3(0f, 0.005f, 0.135f), new Vector3(0.024f, 0.05f, 0.06f), steel);
            var frontAt = new Vector3(0f, 0.044f, 0.3f);
            BuildParts.Box("Front", model, frontAt, new Vector3(0.042f, 0.04f, 0.2f), tan);
            BuildParts.Box("Barrel", model, new Vector3(0f, 0.056f, 0.51f), new Vector3(0.018f, 0.018f, 0.24f), steel);
            BuildParts.Box("Muzzle brake", model, new Vector3(0f, 0.056f, 0.63f), new Vector3(0.036f, 0.024f, 0.05f), grip);

            var bolt = BuildParts.Child("Bolt", model, new Vector3(0.027f, 0.056f, 0.06f));
            BuildParts.Box("Arm", bolt, Vector3.zero, new Vector3(0.03f, 0.01f, 0.01f), steel);
            BuildParts.Box("Knob", bolt, new Vector3(0.018f, -0.006f, 0f), new Vector3(0.016f, 0.018f, 0.018f), steel);

            // On top of the eyepiece, so you see it over the scope and while looking through it.
            var glassAt = new Vector3(0f, 0.12f, -0.07f);
            var light = BuildParts.Box("Reload light", model, glassAt + new Vector3(0f, 0.04f, 0.026f), new Vector3(0.026f, 0.012f, 0.05f), sight);
            light.SetActive(false);

            var gun = Finish(runner, item, slot, model, bolt, new Vector3(0f, 0.056f, 0.66f), BuildParts.Child("Foregrip", root, frontAt));
            root.gameObject.AddComponent<ReloadLight>().Configure(gun, light);
            CounterBuilder.Add(gun, model, new Vector3(0f, 0.05f, -0.053f));
            ScopeBuilder.Add(gun, model, glassAt, root.Find("Muzzle"), grip);
            return gun;
        }

        static Transform BuildShell(Transform root)
        {
            var shell = BuildParts.Model("pistol_shell", root);
            shell.name = "Empty shell";
            foreach (var part in shell.GetComponentsInChildren<Renderer>()) part.shadowCastingMode = ShadowCastingMode.Off;
            shell.gameObject.SetActive(false);
            return shell;
        }

        static Material Steel() => BuildParts.Paint("Gun steel", new Color(0.3f, 0.31f, 0.33f));
        static Material Grip() => BuildParts.Paint("Gun grip", new Color(0.17f, 0.17f, 0.18f));
        static Material Sight() => BuildParts.Glow("Gun sight", new Color(1f, 0.55f, 0.15f));

        /// <summary>The start of every gun. Switched off, the Armoury puts out the ones you own.</summary>
        static Transform Root(ItemDef item, Transform slot)
        {
            var root = BuildParts.Child(item.name, slot);
            root.gameObject.SetActive(false);
            return root;
        }

        /// <summary>The start of a gun of grey boxes: the handle, and a model to add the rest to.</summary>
        static Transform Begin(ItemDef item, Transform slot, out Transform model)
        {
            var root = Root(item, slot);
            model = BuildParts.Child("Model", root);
            var handle = BuildParts.Box("Handle", model, new Vector3(0f, -0.02f, -0.005f), new Vector3(0.03f, 0.11f, 0.045f), Grip());
            handle.transform.localRotation = Quaternion.Euler(12f, 0f, 0f);
            return root;
        }

        /// <summary>Makes a gun of the finished model: shooting, kick, flash, tracers and sounds.</summary>
        /// <param name="slide">The part that jumps back with every shot, or null.</param>
        /// <param name="slideTravel">How far that part jumps, in metres.</param>
        /// <param name="foregrip">Where the second hand goes, or null. A child of the root, not of the kicking model.</param>
        static Gun Finish(HuntRunner runner, ItemDef item, Transform slot, Transform model, Transform slide, Vector3 muzzleAt, Transform foregrip = null, float slideTravel = 0.035f)
        {
            // Not part of the kicking model, so a shot always starts from where the player is aiming.
            var root = model.parent;
            var muzzle = BuildParts.Child("Muzzle", root, muzzleAt);
            var gun = root.gameObject.AddComponent<Gun>();
            gun.Configure(runner, item.id, slot, muzzle, foregrip);
            root.gameObject.AddComponent<GunFeedback>().Configure(gun, model, slide, slideTravel, BuildFlash(muzzle));
            var pellets = runner.ReadContent().Weapon(item.weapon).pellets;
            root.gameObject.AddComponent<Tracer>().Configure(gun, Enumerable.Range(0, pellets).Select(_ => BuildTracer(root)).ToArray());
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
            line.gameObject.layer = ScopeBuilder.TracerLayer;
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
