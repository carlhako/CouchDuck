using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>The shells in the strap on the side of a gun, one for every spare round. With more rounds than places the strap is simply full.</summary>
    public sealed class SpareShells : MonoBehaviour
    {
        [SerializeField] Gun gun;
        [SerializeField] GameObject[] shells;

        int shown = -1;

        public GameObject[] Shells => shells;

        /// <param name="shellsInStrap">The last one is the first to go.</param>
        public void Configure(Gun owner, GameObject[] shellsInStrap)
        {
            gun = owner;
            shells = shellsInStrap;
        }

        // The same number as the small one on the ammo counter.
        void LateUpdate()
        {
            var spare = gun.Weapon.Reserve;
            if (spare == shown) return;
            shown = spare;
            for (var i = 0; i < shells.Length; i++) shells[i].SetActive(i < spare);
        }
    }
}
