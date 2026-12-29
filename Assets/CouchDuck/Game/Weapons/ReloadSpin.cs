using CouchDuck.Core;
using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>Spins the gun once around the trigger finger after a reload, the way the hand flicked. Only the model turns, never the aim, and a shot ends it at once.</summary>
    // After GunFeedback has placed the model, before smoke and shells look where it is.
    [DefaultExecutionOrder(55)]
    public sealed class ReloadSpin : MonoBehaviour
    {
        [SerializeField] Gun gun;
        [SerializeField] Transform model;
        [SerializeField] Vector3 finger;

        EventBus events;
        bool forward;
        float sinceReload = float.PositiveInfinity;

        /// <param name="fingerAt">The middle of the trigger guard, seen from the grip.</param>
        public void Configure(Gun owner, Transform spinningModel, Vector3 fingerAt)
        {
            gun = owner;
            model = spinningModel;
            finger = fingerAt;
        }

        void Start()
        {
            events = gun.Runner.Hunt.Events;
            events.Subscribe<WeaponReloaded>(OnReload);
            events.Subscribe<ShotFired>(OnShot);
        }

        void OnDisable() => Stop();

        void OnDestroy()
        {
            events?.Unsubscribe<WeaponReloaded>(OnReload);
            events?.Unsubscribe<ShotFired>(OnShot);
        }

        void OnReload(WeaponReloaded reload)
        {
            if (reload.Weapon != gun.Weapon.Id) return;
            sinceReload = 0f;
            forward = gun.FlickedDown;
        }

        // The fire, the smoke and the shell have to come out of a gun that points where the bullet goes.
        void OnShot(ShotFired shot)
        {
            if (shot.Weapon == gun.Weapon.Id) Stop();
        }

        void Stop() => sinceReload = float.PositiveInfinity;

        void LateUpdate()
        {
            if (sinceReload >= SpinMotion.Seconds) return;
            var pose = SpinMotion.Around(finger, new Pose(model.localPosition, model.localRotation), SpinMotion.Degrees(sinceReload, forward));
            model.SetLocalPositionAndRotation(pose.position, pose.rotation);
            sinceReload += Time.deltaTime;
        }
    }
}
