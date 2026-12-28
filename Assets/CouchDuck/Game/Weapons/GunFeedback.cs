using CouchDuck.Core;
using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>What you see and feel from a gun: kick, sliding top, muzzle flash and controller vibration.</summary>
    public sealed class GunFeedback : MonoBehaviour
    {
        const float KickSeconds = 0.14f;
        const float KickBack = 0.02f;
        const float FlashSeconds = 0.04f;

        [SerializeField] Gun gun;
        [SerializeField] Transform model;
        [SerializeField] Transform slide;
        [SerializeField] float slideTravel;
        [SerializeField] GameObject flash;

        /// <summary>Its top stays open on an empty magazine.</summary>
        public bool HasSlide => slide != null;

        EventBus events;
        Vector3 slideHome;
        float kick;
        float sinceShot = float.PositiveInfinity;
        float flashLeft;

        /// <param name="slidingTop">Null for a gun without one.</param>
        /// <param name="travel">How far the top slides back, in metres.</param>
        public void Configure(Gun owner, Transform kickingModel, Transform slidingTop, float travel, GameObject muzzleFlash)
        {
            gun = owner;
            model = kickingModel;
            slide = slidingTop;
            slideTravel = travel;
            flash = muzzleFlash;
        }

        void Start()
        {
            if (slide != null) slideHome = slide.localPosition;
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

        void OnShot(ShotFired shot)
        {
            if (shot.Weapon != gun.Weapon.Id) return;
            kick = 1f;
            sinceShot = 0f;
            flashLeft = FlashSeconds;
            flash.SetActive(true);
            gun.Vibrate(gun.Stats.vibration, 0.08f);
        }

        void OnDry(DryFired dry)
        {
            if (dry.Weapon == gun.Weapon.Id) gun.Vibrate(gun.Runner.Content.Controls.clickVibration, 0.02f);
        }

        void OnReload(WeaponReloaded reload)
        {
            if (reload.Weapon == gun.Weapon.Id) gun.Vibrate(gun.Runner.Content.Controls.reloadVibration, 0.06f);
        }

        // Only the model kicks. The aim and the view stay where the player put them.
        void LateUpdate()
        {
            model.localRotation = Quaternion.Euler(-gun.Stats.kickDegrees * kick, 0f, 0f);
            model.localPosition = Vector3.back * (KickBack * kick);
            // Stays open on an empty magazine, like a real pistol, so you can see it is time to reload.
            var open = SlideMotion.Open(sinceShot, gun.Stats.shotsPerSecond, gun.Weapon.Loaded == 0);
            if (slide != null) slide.localPosition = slideHome + Vector3.back * (slideTravel * open);

            sinceShot += Time.deltaTime;
            kick = Mathf.Max(0f, kick - Time.deltaTime / KickSeconds);
            if (flashLeft <= 0f) flash.SetActive(false);
            flashLeft -= Time.deltaTime;
        }
    }
}
