using System;
using CouchDuck.Core;
using CouchDuck.Core.Economy;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Rig;
using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>
    /// Puts the guns you picked on the couch and decides which hand holds what. A hand holds one thing:
    /// a gun by its grip, or the foregrip of a gun that is in another hand.
    /// </summary>
    public sealed class Armoury : MonoBehaviour
    {
        [SerializeField] HuntRunner runner;
        [SerializeField] Hand[] hands;
        [SerializeField] Gun[] guns;
        [SerializeField] Transform[] slots;

        public Hand[] Hands => hands;
        public Gun[] Guns => guns;
        /// <summary>In the order of ItemDef.Slots.</summary>
        public Transform[] Slots => slots;

        public void Configure(HuntRunner huntRunner, Hand[] allHands, Gun[] allGuns, Transform[] couchSlots)
        {
            runner = huntRunner;
            hands = allHands;
            guns = allGuns;
            slots = couchSlots;
        }

        void Start()
        {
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
                gun.gameObject.SetActive(true);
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
        }

        void Open(Hand hand)
        {
            foreach (var gun in guns)
            {
                if (gun.Holder == hand) gun.LetGo();
                else if (gun.Support == hand) gun.LetGoOfForegrip();
            }
        }

        // Takes whatever is closest: a free gun, or the foregrip of one that is already in the other hand.
        void Grab(Hand hand)
        {
            Gun nearest = null;
            var reach = hand.ReachesEverything ? float.PositiveInfinity : runner.Content.Controls.grabReach;
            foreach (var gun in guns)
            {
                var grip = gun.Holder == null ? gun.transform : gun.Support == null ? gun.Foregrip : null;
                if (!gun.isActiveAndEnabled || grip == null) continue;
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
