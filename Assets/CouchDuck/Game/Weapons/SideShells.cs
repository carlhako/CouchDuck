using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>The shells in the strap on the side of a pump gun: the rounds in the gun that still have to be pumped into the chamber.</summary>
    public sealed class SideShells : MonoBehaviour
    {
        [SerializeField] Gun gun;
        [SerializeField] GameObject[] shells;
        [SerializeField] GameObject[] loops;

        int shownShells = -1;
        int shownLoops = -1;

        /// <summary>How many the strap can hold.</summary>
        public int Places => Mathf.Min(shells.Length, loops.Length);

        /// <param name="shellsInStrap">The last one is the first to go.</param>
        /// <param name="strap">A piece of the strap for each shell. A bigger magazine shows more of them.</param>
        public void Configure(Gun owner, GameObject[] shellsInStrap, GameObject[] strap)
        {
            gun = owner;
            shells = shellsInStrap;
            loops = strap;
        }

        /// <summary>The one in the chamber is not on the side. After a shot the chamber is empty until the pump takes the next shell from the side.</summary>
        /// <param name="magazine">All rounds the gun can hold, the one in the chamber included.</param>
        public static int Count(int loaded, bool needsPump, int magazine) =>
            Mathf.Clamp(needsPump ? loaded : loaded - 1, 0, magazine - 1);

        void LateUpdate()
        {
            var weapon = gun.Weapon;
            Show(shells, Count(weapon.Loaded, weapon.NeedsPump, weapon.Magazine), ref shownShells);
            Show(loops, weapon.Magazine - 1, ref shownLoops);
        }

        static void Show(GameObject[] parts, int count, ref int shown)
        {
            if (count == shown) return;
            shown = count;
            for (var i = 0; i < parts.Length; i++) parts[i].SetActive(i < count);
        }
    }
}
