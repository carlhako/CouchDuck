using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>The shells in the strap on the side of a pump gun: what is in the magazine. Each pump takes one, to load the next shot.</summary>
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

        /// <summary>A shot does not take a shell yet, the pump after it does. Only the last one goes with its shot:
        /// a shell that is still there would promise a shot that you do not have.</summary>
        public static int Count(int loaded, bool needsPump, int magazine) =>
            loaded == 0 ? 0 : Mathf.Min(magazine, loaded + (needsPump ? 1 : 0));

        void LateUpdate()
        {
            var weapon = gun.Weapon;
            Show(shells, Count(weapon.Loaded, weapon.NeedsPump, weapon.Magazine), ref shownShells);
            Show(loops, weapon.Magazine, ref shownLoops);
        }

        static void Show(GameObject[] parts, int count, ref int shown)
        {
            if (count == shown) return;
            shown = count;
            for (var i = 0; i < parts.Length; i++) parts[i].SetActive(i < count);
        }
    }
}
