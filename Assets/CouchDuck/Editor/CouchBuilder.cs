using System;
using CouchDuck.Core.Economy;
using UnityEngine;

namespace CouchDuck.Editor
{
    /// <summary>Builds the couch and the places on it where guns wait: one on each armrest, and three holsters on the outside of each.</summary>
    static class CouchBuilder
    {
        // Metres. The player faces +Z and the origin is the floor under the middle of the seat.
        const float Width = 0.864f;
        const float ArmrestWidth = 0.14f;
        const float ArmrestX = (Width - ArmrestWidth) / 2f;
        // Just clear of the armrest.
        const float HolsterX = Width / 2f + 0.027f;
        // Steep enough that a scope clears the gun in front of it, and a long barrel still stays off the floor.
        const float HolsterPitch = 65f;
        // From the hip to as far as an arm reaches. Closer together and a hand might take the wrong gun.
        static readonly (string name, float z)[] Holsters = { ("back", -0.01f), ("middle", 0.23f), ("front", 0.47f) };
        // High enough that a hand reaching for a gun clears the real couch. Move them together, or they get too close to tell apart.
        const float ArmrestGunY = 0.8f;
        const float HolsterGunY = 0.62f;
        const float ArmrestTop = 0.6f;
        const float StandHeight = ArmrestGunY - 0.07f - ArmrestTop;

        public static void Build()
        {
            var couch = new GameObject("Couch").transform;
            var frame = BuildParts.Paint("Couch frame", new Color(0.42f, 0.42f, 0.44f));
            var cushion = BuildParts.Paint("Couch cushion", new Color(0.56f, 0.56f, 0.58f));

            const float seatWidth = Width - 2f * ArmrestWidth;
            BuildParts.Box("Base", couch, new Vector3(0f, 0.15f, 0.05f), new Vector3(Width, 0.3f, 0.9f), frame);
            BuildParts.Box("Cushion", couch, new Vector3(0f, 0.375f, 0.1f), new Vector3(seatWidth, 0.15f, 0.8f), cushion);
            BuildParts.Box("Back", couch, new Vector3(0f, 0.5f, -0.4f), new Vector3(Width, 1f, 0.2f), frame);

            foreach (var side in new[] { -1f, 1f })
            {
                var name = side < 0f ? "Left" : "Right";
                BuildParts.Box($"{name} armrest", couch, new Vector3(side * ArmrestX, 0.45f, 0.1f), new Vector3(ArmrestWidth, 0.3f, 0.8f), frame);
                BuildParts.Box($"{name} gun stand", couch, new Vector3(side * ArmrestX, ArmrestTop + StandHeight / 2f, 0.19f), new Vector3(0.06f, StandHeight, 0.08f), cushion);
                // The front pouch hangs past the end of the armrest.
                BuildParts.Box($"{name} holster board", couch, new Vector3(side * (Width / 2f - 0.015f), 0.53f, 0.46f), new Vector3(0.03f, 0.12f, 0.32f), frame);
                // Wraps the barrel and leaves the grip free.
                foreach (var (place, z) in Holsters)
                    BuildParts.Box("Pouch", Holster($"{name} {place} holster", couch, side, z), new Vector3(0f, 0.058f, 0.1f), new Vector3(0.054f, 0.08f, 0.12f), cushion);
            }
        }

        /// <summary>Where the grip of a waiting gun goes, barrel along +Z.</summary>
        public static Transform Slot(string name, Transform parent)
        {
            var label = char.ToUpperInvariant(name[0]) + name.Substring(1) + " slot";
            var side = name.StartsWith("left ") ? -1f : 1f;
            if (name.EndsWith(" armrest")) return BuildParts.Child(label, parent, new Vector3(side * ArmrestX, ArmrestGunY, 0.2f));
            foreach (var (place, z) in Holsters)
                if (name.EndsWith($" {place} holster")) return Holster(label, parent, side, z);
            throw new ArgumentException($"CouchBuilder has no place for the slot '{name}' yet");
        }

        static Transform Holster(string name, Transform parent, float side, float z)
        {
            var holster = BuildParts.Child(name, parent, new Vector3(side * HolsterX, HolsterGunY, z));
            holster.localRotation = Quaternion.Euler(HolsterPitch, 0f, 0f);
            return holster;
        }
    }
}
