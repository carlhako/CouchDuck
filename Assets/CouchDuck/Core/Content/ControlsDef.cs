using System;

namespace CouchDuck.Core.Content
{
    /// <summary>controls.json: how handling a gun feels, the same for every weapon. Field names are the JSON names.</summary>
    [Serializable]
    public sealed class ControlsDef
    {
        /// <summary>Metres from the hand to the grip.</summary>
        public float grabReach;
        /// <summary>Metres. Let go of a gun this close to a slot and it stays there from then on.</summary>
        public float placeReach;
        /// <summary>How long a dropped gun takes to fly back to its slot.</summary>
        public float returnSeconds;
        /// <summary>Metres. How much wider than a real bullet a shot is.</summary>
        public float aimHelpRadius;
        /// <summary>The same for the head of a duck. Much smaller, or every hit would be a headshot.</summary>
        public float headHelpRadius;
        public float shotRange;
        /// <summary>Barrel angle above the horizon that counts as dipped. Negative is down.</summary>
        public float reloadDipDegrees;
        public float reloadRaiseDegrees;
        /// <summary>The longest a flick may take. Slower is just raising the gun.</summary>
        public float reloadFlickSeconds;
        /// <summary>Metres the second hand has to come back, then go forward again, to work a pump.</summary>
        public float pumpPullDistance;
        public float pumpPushDistance;
        /// <summary>Metres from your eye to a scope. Closer than this it shows its picture.</summary>
        public float scopeReach;
        /// <summary>The counter on a gun turns orange when this much of the magazine is left, from 0 to 1.</summary>
        public float lowAmmoShare;
        public float clickVibration;
        public float reloadVibration;
    }
}
