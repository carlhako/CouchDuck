using CouchDuck.Game.Rig;
using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>Lets an empty hand press things, so you can use the TV without fetching a gun. The gun does it itself while held.</summary>
    [DefaultExecutionOrder(50)]
    public sealed class HandPointer : MonoBehaviour
    {
        [SerializeField] Hand hand;

        public void Configure(Hand owner) => hand = owner;

        void Update()
        {
            if (!hand.Empty) return;
            var panel = ShotPanel.InSight(transform.position, transform.forward, out var point);
            if (panel == null) return;
            panel.Aim(point);
            if (hand.TriggerPulled) panel.Shoot(point);
        }
    }
}
