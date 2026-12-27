using CouchDuck.Core;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Rig;
using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>Puts the guns you own on the couch and decides which hand holds which. A hand holds one gun, and a gun is held by one hand.</summary>
    public sealed class Armoury : MonoBehaviour
    {
        [SerializeField] HuntRunner runner;
        [SerializeField] Hand[] hands;
        [SerializeField] Gun[] guns;

        public Hand[] Hands => hands;
        public Gun[] Guns => guns;

        public void Configure(HuntRunner huntRunner, Hand[] allHands, Gun[] allGuns)
        {
            runner = huntRunner;
            hands = allHands;
            guns = allGuns;
        }

        void Start()
        {
            PutOut();
            runner.Hunt.Events.Subscribe<ItemBought>(OnBought);
        }

        void OnDestroy() => runner.Hunt?.Events.Unsubscribe<ItemBought>(OnBought);

        void OnBought(ItemBought _) => PutOut();

        // A gun joins the Hunt when it is switched on, so ammo you do not have is never counted.
        void PutOut()
        {
            foreach (var gun in guns) gun.gameObject.SetActive(runner.Hunt.Owns(gun.Item));
        }

        void Update()
        {
            foreach (var hand in hands)
            {
                // The rig that is not in use is switched off.
                if (!hand.isActiveAndEnabled) continue;
                var held = HeldBy(hand);
                if (held != null && !hand.GrabHeld) held.LetGo();
                if (held != null || !hand.GrabStarted) continue;
                var gun = NearestFree(hand);
                if (gun != null) gun.Take(hand);
            }
        }

        Gun HeldBy(Hand hand)
        {
            foreach (var gun in guns)
                if (gun.Holder == hand) return gun;
            return null;
        }

        Gun NearestFree(Hand hand)
        {
            Gun nearest = null;
            var reach = hand.ReachesEverything ? float.PositiveInfinity : runner.Content.Controls.grabReach;
            foreach (var gun in guns)
            {
                var distance = Vector3.Distance(gun.transform.position, hand.transform.position);
                if (!gun.isActiveAndEnabled || gun.Holder != null || distance > reach) continue;
                nearest = gun;
                reach = distance;
            }
            return nearest;
        }
    }
}
