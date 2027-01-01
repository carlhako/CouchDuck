using System.Linq;
using CouchDuck.Core.Content;
using CouchDuck.Core.Economy;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Weapons;
using UnityEngine;
using UnityEngine.Rendering;

namespace CouchDuck.Editor
{
    /// <summary>Builds the guns: the models from art/models, and everything on them that glows, moves or makes a sound. The origin is the grip, barrel along +Z.</summary>
    static class GunBuilder
    {
        // More than a whole wave of shots. After that the oldest one on the ground is used again.
        const int PistolShells = 30;
        const int ShotgunShells = 35;
        // The biggest magazine you can buy, or a long burst would take shells away while you look at them.
        const int RifleShells = 60;
        const int SniperShells = 30;

        /// <summary>One gun per shop item. Starts switched off, the Armoury puts out the ones you own.</summary>
        /// <param name="ground">Holds the empty shells of all guns. Not a part of the gun, or they would move along with the hand.</param>
        public static Gun Build(HuntRunner runner, ItemDef item, Transform slot, Transform ground)
        {
            switch (item.weapon)
            {
                case "pistol": return BuildPistol(runner, item, slot, ground);
                case "shotgun": return BuildShotgun(runner, item, slot, ground);
                case "rifle": return BuildRifle(runner, item, slot, ground);
                case "sniper": return BuildSniper(runner, item, slot, ground);
                default: throw new System.ArgumentException($"GunBuilder cannot build a '{item.weapon}' yet");
            }
        }

        // The shapes are in art/models/pistol.py. Move the sights or the counter there and here.
        static Gun BuildPistol(HuntRunner runner, ItemDef item, Transform slot, Transform ground)
        {
            var model = BuildParts.Model("pistol", Root(item, slot));
            var slide = model.Find("Slide");
            BuildParts.Box("Front sight", slide, new Vector3(0f, 0.021f, 0.085f), new Vector3(0.004f, 0.01f, 0.006f), Sight());

            var gun = Finish(runner, item, slot, model, slide, new Vector3(0f, 0.069f, 0.15f),
                (new Color(1f, 0.78f, 0.25f), 0.14f, 0.014f, 0.0065f), slideTravel: 0.045f);
            AddShells(gun, model, ground, new Vector3(0.016f, 0.08f, 0.03f), "pistol_shell", PistolShells);
            SmokeBuilder.Add(gun, model, puffs: 7, size: 0.1f, heat: 0.35f);
            // On the slide, which would cover it otherwise.
            CounterBuilder.Add(gun, slide, new Vector3(0f, 0f, -0.097f));
            // Around the middle of the trigger guard.
            gun.gameObject.AddComponent<ReloadSpin>().Configure(gun, model, new Vector3(0f, 0.02f, 0.055f));
            return gun;
        }

        // The shapes are in art/models/shotgun.py. Move the sights, the opening or the counter there and here.
        static Gun BuildShotgun(HuntRunner runner, ItemDef item, Transform slot, Transform ground)
        {
            var root = Root(item, slot);
            var model = BuildParts.Model("shotgun", root);
            BuildParts.Box("Front sight", model, new Vector3(0f, 0.0845f, 0.548f), new Vector3(0.006f, 0.01f, 0.008f), Sight());
            var light = BuildParts.Box("Reload light", model, new Vector3(0f, 0.081f, 0.085f), new Vector3(0.026f, 0.012f, 0.075f), Sight());
            light.SetActive(false);

            // It sticks out on top, where you see it while aiming.
            var opening = new Vector3(0.003f, 0.0745f, 0.0875f);
            var fired = BuildShell("shotgun_shell", model);
            fired.name = "Fired shell";
            fired.localPosition = opening;

            var pump = model.Find("Pump");
            var gun = Finish(runner, item, slot, model, null, new Vector3(0f, 0.064f, 0.57f),
                (new Color(1f, 0.88f, 0.55f), 0.14f, 0.01f, 0.0045f), BuildParts.Child("Foregrip", root, pump.localPosition));
            root.gameObject.AddComponent<ReloadLight>().Configure(gun, light);
            CounterBuilder.Add(gun, model, new Vector3(0f, 0.056f, -0.053f));
            SmokeBuilder.Add(gun, model, puffs: 9, size: 0.2f, heat: 0.8f);
            root.gameObject.AddComponent<SideShells>().Configure(gun, FromTheBack(model, "Side shell "), FromTheBack(model, "Loop "));
            var action = root.gameObject.AddComponent<PumpAction>();
            action.Configure(gun, pump, model.Find("Bolt"), fired.gameObject, AddShells(gun, model, ground, opening, "shotgun_shell", ShotgunShells));
            action.SetSounds(root.GetComponent<AudioSource>(), BuildParts.Sound($"{item.weapon}_pump_back"), BuildParts.Sound($"{item.weapon}_pump_forward"));
            return gun;
        }

        // The shapes are in art/models/rifle.py. Move the sights or the counter there and here.
        static Gun BuildRifle(HuntRunner runner, ItemDef item, Transform slot, Transform ground)
        {
            var root = Root(item, slot);
            var model = BuildParts.Model("rifle", root);
            BuildParts.Box("Front sight", model, new Vector3(0f, 0.1005f, 0.519f), new Vector3(0.006f, 0.017f, 0.006f), Sight());
            var light = BuildParts.Box("Reload light", model, new Vector3(0f, 0.0905f, 0.085f), new Vector3(0.026f, 0.012f, 0.075f), Sight());
            light.SetActive(false);

            // The bolt rattles back and forth with every shot.
            var foregrip = BuildParts.Child("Foregrip", root, new Vector3(0f, 0.05f, 0.29f));
            var gun = Finish(runner, item, slot, model, model.Find("Bolt"), new Vector3(0f, 0.058f, 0.541f),
                (new Color(1f, 0.4f, 0.12f), 0.12f, 0.014f, 0.0075f), foregrip);
            // Out of the slot the bolt slides in, just in front of where it stops.
            AddShells(gun, model, ground, new Vector3(0.024f, 0.084f, 0.15f), "rifle_shell", RifleShells);
            SmokeBuilder.Add(gun, model, puffs: 5, size: 0.1f, heat: 0.08f);
            root.gameObject.AddComponent<ReloadLight>().Configure(gun, light);
            CounterBuilder.Add(gun, model, new Vector3(0f, 0.056f, -0.053f));
            return gun;
        }

        // The shapes are in art/models/sniper.py. Move the scope, the opening or the counter there and here.
        static Gun BuildSniper(HuntRunner runner, ItemDef item, Transform slot, Transform ground)
        {
            var root = Root(item, slot);
            var model = BuildParts.Model("sniper", root);
            // On top of the eyepiece, so you see it over the scope and while looking through it.
            var glassAt = new Vector3(0f, 0.12f, -0.07f);
            var light = BuildParts.Box("Reload light", model, glassAt + new Vector3(0f, 0.04f, 0.026f), new Vector3(0.026f, 0.012f, 0.05f), Sight());
            light.SetActive(false);

            // The bolt slams back far enough to clear the whole opening.
            var foregrip = BuildParts.Child("Foregrip", root, new Vector3(0f, 0.044f, 0.3f));
            var gun = Finish(runner, item, slot, model, model.Find("Bolt"), new Vector3(0f, 0.056f, 0.66f),
                (new Color(0.93f, 0.96f, 1f), 0.45f, 0.018f, 0.007f), foregrip, slideTravel: 0.07f);
            // On the right side of the opening, so it flies past the rail and the scope.
            AddShells(gun, model, ground, new Vector3(0.014f, 0.068f, 0.095f), "sniper_shell", SniperShells);
            SmokeBuilder.Add(gun, model, puffs: 18, size: 0.17f, heat: 0.7f, sideways: true);
            root.gameObject.AddComponent<ReloadLight>().Configure(gun, light);
            CounterBuilder.Add(gun, model, new Vector3(0f, 0.05f, -0.053f));
            ScopeBuilder.Add(gun, model, glassAt, root.Find("Muzzle"));
            return gun;
        }

        /// <summary>All parts of a model whose names start like this, the one closest to the player first.</summary>
        static GameObject[] FromTheBack(Transform model, string names) =>
            model.Cast<Transform>().Where(part => part.name.StartsWith(names)).OrderBy(part => part.localPosition.z).Select(part => part.gameObject).ToArray();

        /// <param name="portAt">Where they fly out, seen from the model.</param>
        static ShellEjector AddShells(Gun gun, Transform model, Transform ground, Vector3 portAt, string id, int count)
        {
            var port = BuildParts.Child("Shell port", model, portAt);
            var shells = Enumerable.Range(0, count).Select(_ => BuildShell(id, ground)).ToArray();
            var ejector = gun.gameObject.AddComponent<ShellEjector>();
            ejector.Configure(gun, port, shells);
            return ejector;
        }

        static Transform BuildShell(string id, Transform root)
        {
            var shell = BuildParts.Model(id, root);
            shell.name = "Empty shell";
            foreach (var part in shell.GetComponentsInChildren<Renderer>()) part.shadowCastingMode = ShadowCastingMode.Off;
            shell.gameObject.SetActive(false);
            return shell;
        }

        static Material Sight() => BuildParts.Glow("Gun sight", new Color(1f, 0.55f, 0.15f));

        /// <summary>The start of every gun. Switched off, the Armoury puts out the ones you own.</summary>
        static Transform Root(ItemDef item, Transform slot)
        {
            var root = BuildParts.Child(item.name, slot);
            root.gameObject.SetActive(false);
            return root;
        }

        /// <summary>Makes a gun of the finished model: shooting, kick, flash, tracers and sounds.</summary>
        /// <param name="tracer">The colour of the streak behind a bullet, how many seconds you see it, how wide it is at the barrel, and how much wider with every metre.</param>
        /// <param name="slide">The part that jumps back with every shot, or null.</param>
        /// <param name="slideTravel">How far that part jumps, in metres.</param>
        /// <param name="foregrip">Where the second hand goes, or null. A child of the root, not of the kicking model.</param>
        static Gun Finish(HuntRunner runner, ItemDef item, Transform slot, Transform model, Transform slide, Vector3 muzzleAt,
            (Color colour, float seconds, float width, float widthPerMetre) tracer, Transform foregrip = null, float slideTravel = 0.035f)
        {
            // Not part of the kicking model, so a shot always starts from where the player is aiming.
            var root = model.parent;
            var muzzle = BuildParts.Child("Muzzle", root, muzzleAt);
            var gun = root.gameObject.AddComponent<Gun>();
            gun.Configure(runner, item.id, slot, muzzle, foregrip);
            root.gameObject.AddComponent<GunFeedback>().Configure(gun, model, slide, slideTravel);
            root.gameObject.AddComponent<MuzzleFlash>().Configure(gun, BuildFlash(item.weapon, model, muzzleAt));
            AddTracers(gun, runner.ReadContent(), item.weapon, tracer);
            AddSounds(root.gameObject, gun, item.weapon);
            EggBuilder.AddTo(gun, model, muzzleAt);
            return gun;
        }

        static void AddTracers(Gun gun, GameContent content, string type, (Color colour, float seconds, float width, float widthPerMetre) look) =>
            TracerBuilder.Add(gun, content.Weapon(type), look.colour, look.seconds, look.width, look.widthPerMetre);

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

        /// <summary>The fire of this kind of gun, a part of art/models/muzzle_flash.py. On the kicking model, so it never comes out next to the barrel.</summary>
        static Transform BuildFlash(string type, Transform model, Vector3 muzzleAt)
        {
            var glow = BuildParts.Glow("Muzzle flash", Color.white);
            glow.SetTexture("_BaseMap", BuildParts.Palette().GetTexture("_BaseMap"));
            var flash = BuildParts.Child("Flash", model, muzzleAt);
            // Not in the scope, or it would hide what you just hit.
            flash.gameObject.layer = ScopeBuilder.TracerLayer;
            flash.gameObject.AddComponent<MeshFilter>().sharedMesh = BuildParts.Part("muzzle_flash", type);
            var look = flash.gameObject.AddComponent<MeshRenderer>();
            look.sharedMaterial = glow;
            look.shadowCastingMode = ShadowCastingMode.Off;
            flash.gameObject.SetActive(false);
            return flash;
        }
    }
}
