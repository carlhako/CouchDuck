using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>The egg you see on a jammed gun. It gets smaller while you shake it off.</summary>
    public sealed class GunEgg : MonoBehaviour
    {
        // What is left of it just before it lets go.
        const float LastSize = 0.55f;

        [SerializeField] Gun gun;
        [SerializeField] Transform egg;
        [SerializeField] float size;

        public Transform Egg => egg;

        /// <param name="model">On the gun, switched off.</param>
        /// <param name="scale">Times the size of the model, when nobody has shaken it yet.</param>
        public void Configure(Gun owner, Transform model, float scale) => (gun, egg, size) = (owner, model, scale);

        void LateUpdate()
        {
            var jammed = gun.Weapon.Jammed;
            if (egg.gameObject.activeSelf != jammed) egg.gameObject.SetActive(jammed);
            if (jammed) egg.localScale = Vector3.one * (size * Mathf.Lerp(1f, LastSize, gun.Shaken));
        }
    }
}
