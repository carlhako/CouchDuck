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
        /// <summary>How long a gun takes to fall back into its slot when you shoot the thief that had it.</summary>
        public float rescueSeconds;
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
        /// <summary>To get egg off a gun: how many times it has to go back and forth, there and back is two.</summary>
        public int shakeStrokes;
        /// <summary>Metres per second. How fast the end of the barrel has to go for that.</summary>
        public float shakeSpeed;
        /// <summary>After a longer pause than this the shaking starts again from nothing.</summary>
        public float shakePauseSeconds;
        /// <summary>Metres from your eye to a scope. Closer than this it shows its picture.</summary>
        public float scopeReach;
        /// <summary>The counter on a gun turns orange when this much of the magazine is left, from 0 to 1.</summary>
        public float lowAmmoShare;
        public float clickVibration;
        public float reloadVibration;
    }
}
