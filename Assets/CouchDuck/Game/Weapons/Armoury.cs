using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Economy;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Rig;
using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>
    /// Puts the guns you picked on the couch and decides which hand holds what. A hand holds one thing:
    /// a gun by its grip, or the foregrip of a gun that is in another hand. Let go of a gun close to a slot and it lives there from then on.
    /// </summary>
    public sealed class Armoury : MonoBehaviour
    {
        [SerializeField] HuntRunner runner;
        [SerializeField] Hand[] hands;
        [SerializeField] Gun[] guns;
        [SerializeField] Transform[] slots;

        // Per gun, the slot it would move to right now. -1 for none.
        readonly Dictionary<Gun, int> felt = new Dictionary<Gun, int>();

        public Hand[] Hands => hands;
        public Gun[] Guns => guns;
        /// <summary>In the order of ItemDef.Slots.</summary>
        public Transform[] Slots => slots;

        /// <param name="weapon">Its number in Core.</param>
        public Gun Find(int weapon) => Array.Find(guns, gun => gun.Weapon != null && gun.Weapon.Id == weapon);

        public void Configure(HuntRunner huntRunner, Hand[] allHands, Gun[] allGuns, Transform[] couchSlots)
        {
            runner = huntRunner;
            hands = allHands;
            guns = allGuns;
            slots = couchSlots;
        }

        void Start()
        {
            foreach (var gun in guns) felt[gun] = -1;
            PutOut();
            runner.Hunt.Events.Subscribe<CouchChanged>(OnCouchChanged);
        }

        void OnDestroy() => runner.Hunt?.Events.Unsubscribe<CouchChanged>(OnCouchChanged);

        void OnCouchChanged(CouchChanged _) => PutOut();

        void PutOut()
        {
            foreach (var gun in guns)
            {
                var slot = runner.Hunt.Progress.Couch.SlotOf(gun.Item);
                if (slot == null)
                {
                    if (gun.Holder != null) gun.LetGo();
                    gun.gameObject.SetActive(false);
                    continue;
                }

                gun.MoveTo(slots[Array.IndexOf(ItemDef.Slots, slot)]);
                // A stolen one comes back by itself.
                if (!gun.Away) gun.gameObject.SetActive(true);
            }
        }

        void Update()
        {
            foreach (var hand in hands)
            {
                // The rig that is not in use is switched off.
                if (!hand.isActiveAndEnabled) continue;
                if (!hand.GrabHeld) Open(hand);
                else if (hand.GrabStarted && hand.Empty) Grab(hand);
            }

            FeelSlots();
        }

        void Open(Hand hand)
        {
            foreach (var gun in guns)
            {
                if (gun.Holder == hand) Drop(gun);
                else if (gun.Support == hand) gun.LetGoOfForegrip();
            }
        }

        // Close to a slot it moves in there, and a gun that was already there takes its old place. Anywhere else it flies back home.
        void Drop(Gun gun)
        {
            var slot = SlotNear(gun);
            gun.LetGo();
            if (slot >= 0) runner.Hunt.PutOnCouch(gun.Item, ItemDef.Slots[slot]);
        }

        // You cannot see most of the slots without looking down, so the hand feels when letting go would put the gun in a new one.
        void FeelSlots()
        {
            foreach (var gun in guns)
            {
                var near = gun.Holder == null ? -1 : SlotNear(gun);
                if (near >= 0 && slots[near] == gun.Slot) near = -1;
                if (near >= 0 && near != felt[gun]) gun.Holder.Vibrate(runner.Content.Controls.clickVibration, 0.03f);
                felt[gun] = near;
            }
        }

        int SlotNear(Gun gun) => Nearest(gun.transform.position, slots.Select(s => s.position), runner.Content.Controls.placeReach);

        /// <returns>Which place is closest, or -1 if none is within reach.</returns>
        public static int Nearest(Vector3 from, IEnumerable<Vector3> places, float reach)
        {
            var nearest = -1;
            var index = 0;
            foreach (var place in places)
            {
                var distance = Vector3.Distance(from, place);
                if (distance <= reach) (nearest, reach) = (index, distance);
                index++;
            }

            return nearest;
        }

        // Takes whatever is closest: a free gun, or the foregrip of one that is already in the other hand.
        void Grab(Hand hand)
        {
            Gun nearest = null;
            var reach = hand.ReachesEverything ? float.PositiveInfinity : runner.Content.Controls.grabReach;
            foreach (var gun in guns)
            {
                var grip = gun.Holder == null ? gun.transform : gun.Support == null ? gun.Foregrip : null;
                if (!gun.isActiveAndEnabled || gun.Away || grip == null) continue;
                var distance = Vector3.Distance(grip.position, hand.transform.position);
                if (distance > reach) continue;
                nearest = gun;
                reach = distance;
            }

            if (nearest == null) return;
            if (nearest.Holder == null) nearest.Take(hand);
            else nearest.Steady(hand);
        }
    }
}
