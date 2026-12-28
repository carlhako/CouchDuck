using System;
using CouchDuck.Core;
using UnityEngine;

namespace CouchDuck.Game.Rig
{
    /// <summary>A hand that can hold a gun. The rig feeds it input, so guns never know if it is a controller or a mouse.</summary>
    public sealed class Hand : MonoBehaviour
    {
        [SerializeField] int seat;
        [SerializeField] GameObject emptyLook;
        [SerializeField] bool reachesEverything;

        public PlayerId Player => new PlayerId(seat);
        /// <summary>The mouse hand cannot lean over to the armrest, so it grabs from anywhere.</summary>
        public bool ReachesEverything => reachesEverything;
        /// <summary>No gun in it.</summary>
        public bool Empty { get; private set; } = true;
        public bool GrabHeld { get; private set; }
        /// <summary>True only in the frame the grab began.</summary>
        public bool GrabStarted { get; private set; }
        /// <summary>True only in the frame the trigger was pulled.</summary>
        public bool TriggerPulled { get; private set; }
        /// <summary>True for as long as the trigger is down.</summary>
        public bool TriggerHeld { get; private set; }
        /// <summary>Metres this hand works a pump by itself. Only the mouse does, as it has no second hand.</summary>
        public float PumpPull { get; private set; }
        /// <summary>Holds a gun as steady as two hands would. Only the mouse can.</summary>
        public bool SteadyAlone { get; private set; }

        /// <summary>Strength from 0 to 1, then seconds.</summary>
        public event Action<float, float> Vibrated;

        public void Configure(GameObject lookWhenEmpty, bool grabsFromAnywhere)
        {
            emptyLook = lookWhenEmpty;
            reachesEverything = grabsFromAnywhere;
        }

        /// <summary>Called by the rig once a frame, before any gun looks at the hand.</summary>
        public void Feed(bool grabHeld, bool triggerPulled, bool triggerHeld, float pumpPull = 0f, bool steadyAlone = false)
        {
            GrabStarted = grabHeld && !GrabHeld;
            GrabHeld = grabHeld;
            TriggerPulled = triggerPulled;
            TriggerHeld = triggerHeld;
            PumpPull = pumpPull;
            SteadyAlone = steadyAlone;
        }

        public void ShowEmpty(bool empty)
        {
            Empty = empty;
            emptyLook.SetActive(empty);
        }

        public void Vibrate(float strength, float seconds) => Vibrated?.Invoke(strength, seconds);
    }
}
