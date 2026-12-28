using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>Blinks on top of an empty gun for as long as a reload would help. For guns without a sliding top that stays open.</summary>
    public sealed class ReloadLight : MonoBehaviour
    {
        const float BlinksPerSecond = 3f;

        [SerializeField] Gun gun;
        [SerializeField] GameObject glow;

        public void Configure(Gun owner, GameObject glowingPart)
        {
            gun = owner;
            glow = glowingPart;
        }

        void Update()
        {
            var weapon = gun.Weapon;
            // One sign at a time: first the pump, then the reload.
            var wanted = weapon.Loaded == 0 && weapon.Reserve > 0 && !weapon.NeedsPump;
            glow.SetActive(wanted && Mathf.Repeat(Time.time * BlinksPerSecond, 1f) < 0.6f);
        }
    }
}
