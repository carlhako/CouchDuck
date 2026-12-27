using System;
using CouchDuck.Core.Weapons;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Rig;
using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>A gun you can see and hold. Asks Core before every shot and reload. Its origin is the grip, barrel along +Z.</summary>
    [DefaultExecutionOrder(50)]
    public sealed class Gun : MonoBehaviour
    {
        [SerializeField] HuntRunner runner;
        [SerializeField] string item;
        [SerializeField] Transform slot;
        [SerializeField] Transform muzzle;

        ReloadGesture gesture;
        Pose droppedAt;
        float returned = 1f;

        public HuntRunner Runner => runner;
        /// <summary>Its entry in shop.json. The gun is switched off until you own it.</summary>
        public string Item => item;
        public Transform Slot => slot;
        public WeaponDef Def { get; private set; }
        public Weapon Weapon { get; private set; }
        /// <summary>Null while the gun is in its slot or on the way there.</summary>
        public Hand Holder { get; private set; }

        /// <summary>A bullet went from the first point to the second.</summary>
        public event Action<Vector3, Vector3> Shot;

        public void Configure(HuntRunner huntRunner, string shopItem, Transform homeSlot, Transform muzzlePoint)
        {
            runner = huntRunner;
            item = shopItem;
            slot = homeSlot;
            muzzle = muzzlePoint;
        }

        void Awake()
        {
            Def = runner.Content.Weapon(runner.Content.Item(item).weapon);
            Weapon = runner.Hunt.AddWeapon(Def.id);
            gesture = new ReloadGesture(runner.Content.Controls);
        }

        public void Take(Hand hand)
        {
            Holder = hand;
            gesture.Reset();
            // As a child it follows the hand's last-moment tracking update, so it never lags behind.
            transform.SetParent(hand.transform, false);
            transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            hand.ShowEmpty(false);
            hand.Vibrate(runner.Content.Controls.clickVibration, 0.03f);
        }

        public void LetGo()
        {
            Holder.ShowEmpty(true);
            Holder = null;
            transform.SetParent(slot, true);
            droppedAt = new Pose(transform.localPosition, transform.localRotation);
            returned = 0f;
            runner.Hunt.PutAway(Weapon.Id);
        }

        void Update()
        {
            if (Holder == null)
            {
                FlyHome();
                return;
            }

            var panel = PanelInSight(out var point);
            if (panel != null) panel.Aim(point);
            if (Holder.TriggerPulled)
            {
                Fire();
                if (panel != null) panel.Shoot(point);
            }

            if (gesture.Step(ReloadGesture.PitchOf(transform.forward), Time.deltaTime))
                runner.Hunt.Reload(Holder.Player, Weapon.Id);
        }

        ShotPanel PanelInSight(out Vector3 point)
        {
            var seen = Physics.Raycast(muzzle.position, transform.forward, out var hit, runner.Content.Controls.shotRange);
            point = hit.point;
            return seen ? hit.collider.GetComponent<ShotPanel>() : null;
        }

        void Fire()
        {
            if (!runner.Hunt.Fire(Holder.Player, Weapon.Id)) return;
            var controls = runner.Content.Controls;
            var aim = new Ray(muzzle.position, transform.forward);
            var duck = ShotCaster.Cast(aim, controls.aimHelpRadius, controls.shotRange, out var end);
            Shot?.Invoke(muzzle.position, end);
            if (duck != null) runner.Hunt.HitDuck(Holder.Player, Weapon.Id, duck.Duck);
        }

        void FlyHome()
        {
            if (returned >= 1f) return;
            returned = Mathf.Min(1f, returned + Time.deltaTime / runner.Content.Controls.returnSeconds);
            var eased = Mathf.SmoothStep(0f, 1f, returned);
            transform.SetLocalPositionAndRotation(
                Vector3.Lerp(droppedAt.position, Vector3.zero, eased),
                Quaternion.Slerp(droppedAt.rotation, Quaternion.identity, eased));
        }
    }
}
