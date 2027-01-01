using System;
using CouchDuck.Core.Economy;
using UnityEngine;

namespace CouchDuck.Editor
{
    /// <summary>
    /// Puts the couch in the scene, and the places on it where guns wait: one on each armrest, and three holsters on the outside of each.
    /// The stands and holsters you see are in art/models/couch.py. Move a place here and there.
    /// </summary>
    public static class CouchBuilder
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

        public static void Build() => BuildParts.Model("couch", new GameObject("Couch").transform);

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
