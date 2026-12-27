using CouchDuck.Core;
using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>What you hear from a gun. The sounds come from the gun itself. Loudness is set in art/sounds.py.</summary>
    public sealed class GunSounds : MonoBehaviour
    {
        // The same bang over and over sounds like a machine, so each shot is a touch higher or lower.
        const float PitchSpread = 0.05f;

        [SerializeField] Gun gun;
        [SerializeField] AudioSource source;
        [SerializeField] AudioClip fire;
        [SerializeField] AudioClip dry;
        [SerializeField] AudioClip reload;

        EventBus events;

        public AudioClip[] Clips => new[] { fire, dry, reload };

        public void Configure(Gun owner, AudioSource speaker, AudioClip fireClip, AudioClip dryClip, AudioClip reloadClip)
        {
            gun = owner;
            source = speaker;
            fire = fireClip;
            dry = dryClip;
            reload = reloadClip;
        }

        void Start()
        {
            events = gun.Runner.Hunt.Events;
            events.Subscribe<ShotFired>(OnShot);
            events.Subscribe<DryFired>(OnDry);
            events.Subscribe<WeaponReloaded>(OnReload);
        }

        void OnDestroy()
        {
            if (events == null) return;
            events.Unsubscribe<ShotFired>(OnShot);
            events.Unsubscribe<DryFired>(OnDry);
            events.Unsubscribe<WeaponReloaded>(OnReload);
        }

        void OnShot(ShotFired shot) => Play(shot.Weapon, fire, PitchSpread);
        void OnDry(DryFired shot) => Play(shot.Weapon, dry, 0f);
        void OnReload(WeaponReloaded shot) => Play(shot.Weapon, reload, 0f);

        void Play(int weapon, AudioClip clip, float spread)
        {
            if (weapon != gun.Weapon.Id) return;
            source.pitch = 1f + Random.Range(-spread, spread);
            source.PlayOneShot(clip);
        }
    }
}
