using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Weapons;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Critters;
using CouchDuck.Game.Ducks;
using CouchDuck.Game.Rig;
using UnityEngine;
using Random = UnityEngine.Random;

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
        [SerializeField] Transform foregrip;

        // By this pellet, and by the whole shot.
        readonly List<DuckTarget> inTheWay = new List<DuckTarget>();
        readonly List<(DuckTarget duck, bool head, bool falling, Ray aim)> hits = new List<(DuckTarget, bool, bool, Ray)>();
        readonly List<CritterTarget> critters = new List<CritterTarget>();
        ReloadGesture gesture;
        ShakeGesture shake;
        WildAim wild;
        HeavyAim heavy;
        Pose droppedAt;
        float returned = 1f, droppedSize = 1f, homeSeconds;

        public HuntRunner Runner => runner;
        /// <summary>Its entry in shop.json. The gun is switched off until you own it.</summary>
        public string Item => item;
        public Transform Slot => slot;
        /// <summary>Where a second hand can hold it. Null for a gun that needs only one.</summary>
        public Transform Foregrip => foregrip;
        /// <summary>Its numbers, upgrades included.</summary>
        public WeaponDef Stats => Weapon.Stats;
        public Weapon Weapon { get; private set; }
        /// <summary>Null while the gun is in its slot or on the way there.</summary>
        public Hand Holder { get; private set; }
        /// <summary>The second hand, on the foregrip. Null if there is none.</summary>
        public Hand Support { get; private set; }

        /// <summary>Halfway along the barrel, where an egg lands on it.</summary>
        public Vector3 Middle => Vector3.Lerp(transform.position, muzzle.position, 0.55f);
        /// <summary>Where a thief comes for it, also while the gun is not in its slot.</summary>
        public Vector3 StealPlace => Swoop.Above(slot.position, slot.TransformPoint(transform.InverseTransformPoint(Middle)));
        /// <summary>A thief has it.</summary>
        public bool Away => Weapon != null && Weapon.Away;
        /// <summary>How much of the egg on it is shaken off, from 0 to 1. Starts again after a pause.</summary>
        public float Shaken => shake.Done;

        /// <summary>Which way the hand flicked for the last reload.</summary>
        public bool FlickedDown => gesture.FlickedDown;

        /// <summary>A bullet or pellet went from the first point to the second.</summary>
        public event Action<Vector3, Vector3> Shot;

        public void Configure(HuntRunner huntRunner, string shopItem, Transform homeSlot, Transform muzzlePoint, Transform secondHandPoint = null)
        {
            runner = huntRunner;
            item = shopItem;
            slot = homeSlot;
            muzzle = muzzlePoint;
            foregrip = secondHandPoint;
        }

        void Awake()
        {
            Weapon = runner.Hunt.AddWeapon(item);
            gesture = new ReloadGesture(runner.Content.Controls);
            shake = new ShakeGesture(runner.Content.Controls);
            FitAim();
            // The Hunt goes away together with the scene, and so does this gun.
            runner.Hunt.Events.Subscribe<UpgradeBought>(_ => FitAim());
        }

        void FitAim()
        {
            wild = new WildAim(Stats.wildDegrees);
            heavy = new HeavyAim(Stats.swayDegrees);
        }

        void OnEnable() => Application.onBeforeRender += FollowHands;
        void OnDisable() => Application.onBeforeRender -= FollowHands;

        /// <summary>Gives the gun another slot. It flies there, unless it is being held or was not on the couch.</summary>
        public void MoveTo(Transform newSlot)
        {
            if (slot == newSlot) return;
            slot = newSlot;
            if (Holder != null || Away) return;
            FlyFromHere();
            if (!gameObject.activeSelf) Land();
        }

        public void Take(Hand hand)
        {
            Holder = hand;
            runner.Hunt.PickUp(hand.Player, Weapon.Id);
            gesture.Reset();
            shake.Reset();
            wild.Steady();
            heavy.Steady();
            // As a child it follows the hand's last-moment tracking update, so it never lags behind.
            transform.SetParent(hand.transform, false);
            transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            // Caught on its way down from a thief.
            transform.localScale = Vector3.one;
            Close(hand);
        }

        /// <summary>The second hand takes the foregrip and steers the barrel from now on.</summary>
        public void Steady(Hand hand)
        {
            Support = hand;
            Close(hand);
        }

        public void LetGoOfForegrip()
        {
            Support.ShowEmpty(true);
            Support = null;
            transform.localRotation = Quaternion.identity;
        }

        /// <summary>The hand on the grip opened, so the gun goes home, whatever the second hand does.</summary>
        public void LetGo()
        {
            if (Support != null) Support.ShowEmpty(true);
            Support = null;
            Holder.ShowEmpty(true);
            Holder = null;
            FlyFromHere();
            runner.Hunt.PutAway(Weapon.Id);
        }

        /// <summary>A thief has it in its claws.</summary>
        /// <param name="middle">Where the middle of the gun goes.</param>
        public void Carry(Vector3 middle, Quaternion facing, float size)
        {
            returned = 1f;
            transform.rotation = facing;
            transform.localScale = Vector3.one * size;
            transform.position += middle - Middle;
        }

        /// <summary>The thief lost it, so it falls back into its slot. If nobody saw where the thief went, it is just there again.</summary>
        public void ComeBack()
        {
            FlyFromHere();
            homeSeconds = runner.Content.Controls.rescueSeconds;
            if (!gameObject.activeSelf) Land();
            gameObject.SetActive(true);
        }

        /// <summary>Shakes every hand that holds the gun. Strength from 0 to 1.</summary>
        public void Vibrate(float strength, float seconds)
        {
            if (Holder != null) Holder.Vibrate(strength, seconds);
            if (Support != null) Support.Vibrate(strength, seconds);
        }

        void Close(Hand hand)
        {
            hand.ShowEmpty(false);
            hand.Vibrate(runner.Content.Controls.clickVibration, 0.03f);
        }

        // Once for the shot and once more just before drawing, when the hands get their last-moment update.
        void FollowHands()
        {
            if (Support == null) return;
            var grip = Holder.transform;
            transform.rotation = TwoHandHold.Rotation(new Pose(grip.position, grip.rotation), Support.transform.position,
                transform.InverseTransformPoint(foregrip.position));
        }

        void Update()
        {
            FollowHands();
            if (Holder == null)
            {
                FlyHome();
                return;
            }

            Wander();
            var panel = ShotPanel.InSight(muzzle.position, transform.forward, out var point);
            if (panel != null) panel.Aim(point);
            if (Holder.TriggerPulled)
            {
                Fire();
                if (panel != null) panel.Shoot(point);
                // The TV may just have sent this very gun home.
                if (Holder == null) return;
            }
            else if (Holder.TriggerHeld) Fire(true);

            // Shaking would be a reload too, so it is one or the other.
            if (Weapon.Jammed) Shake();
            else if (gesture.Step(ReloadGesture.PitchOf(transform.forward), Time.deltaTime))
                runner.Hunt.Reload(Holder.Player, Weapon.Id);
        }

        void Shake()
        {
            var clean = shake.Step(muzzle.position, Time.deltaTime);
            if (shake.Stroked) Vibrate(runner.Content.Controls.reloadVibration, 0.04f);
            if (!clean) return;
            runner.Hunt.Shake(Holder.Player, Weapon.Id);
            gesture.Reset();
        }

        void Wander()
        {
            if (Support != null || Holder.SteadyAlone)
            {
                wild.Steady();
                heavy.Steady();
            }

            if (Support == null) transform.localRotation = heavy.Step(Time.deltaTime) * wild.Step(Time.deltaTime);
        }

        void Fire(bool held = false)
        {
            if (!runner.Hunt.Fire(Holder.Player, Weapon.Id, held)) return;
            var controls = runner.Content.Controls;
            var help = controls.aimHelpRadius + Stats.aimHelpExtra;
            var turn = Random.Range(0f, 360f);
            hits.Clear();
            critters.Clear();
            for (var i = 0; i < Stats.pellets; i++)
            {
                var aim = new Ray(muzzle.position, ShotSpread.Direction(transform.rotation, i, Stats.pellets, Stats.spreadDegrees, turn));
                Vector3 end;
                inTheWay.Clear();
                if (Stats.piercing) ShotCaster.CastThrough(aim, help, controls.shotRange, inTheWay, out end);
                else
                {
                    var duck = ShotCaster.Cast(aim, help, controls.shotRange, out end);
                    if (duck != null) inTheWay.Add(duck);
                }

                // Ducks come first, whatever is closer. Only a bullet that goes through everything can have both.
                if (inTheWay.Count == 0 || Stats.piercing)
                {
                    var critter = ShotCaster.CastAtCritter(aim, help, controls.shotRange, out var there);
                    if (critter != null) critters.Add(critter);
                    if (critter != null && !Stats.piercing) end = there;
                }

                foreach (var duck in inTheWay) hits.Add((duck, duck.IsHeadshot(aim, controls.headHelpRadius), duck.Falling, aim));
                Shot?.Invoke(muzzle.position, end);
            }

            // Only now, because all pellets fly at once. None may slip through a duck that another one just killed.
            // Heads first, so one pellet in the head is enough for a headshot. The order stays the same otherwise.
            // Whether it was falling was noted before, so the shot that drops a duck cannot tear it apart as well.
            foreach (var (duck, head, falling, aim) in hits.OrderByDescending(hit => hit.head))
            {
                duck.NoteHit(aim);
                if (falling) runner.Hunt.HitFallingDuck(Holder.Player, Weapon.Id, duck.Duck);
                else runner.Hunt.HitDuck(Holder.Player, Weapon.Id, duck.Duck, head);
            }

            foreach (var critter in critters) runner.Hunt.HitCritter(Holder.Player, Weapon.Id, critter.Critter);

            wild.Shoot(WildAim.RandomPush());
        }

        void FlyFromHere()
        {
            transform.SetParent(slot, true);
            droppedAt = new Pose(transform.localPosition, transform.localRotation);
            droppedSize = transform.localScale.x;
            homeSeconds = runner.Content.Controls.returnSeconds;
            returned = 0f;
        }

        void Land()
        {
            returned = 1f;
            transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            transform.localScale = Vector3.one;
        }

        void FlyHome()
        {
            if (returned >= 1f) return;
            returned = Mathf.Min(1f, returned + Time.deltaTime / homeSeconds);
            var eased = Mathf.SmoothStep(0f, 1f, returned);
            transform.SetLocalPositionAndRotation(
                Vector3.Lerp(droppedAt.position, Vector3.zero, eased),
                Quaternion.Slerp(droppedAt.rotation, Quaternion.identity, eased));
            transform.localScale = Vector3.one * Mathf.Lerp(droppedSize, 1f, eased);
        }
    }
}
