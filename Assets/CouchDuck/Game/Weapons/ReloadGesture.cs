using CouchDuck.Core.Content;
using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>Spots a gun being dipped down and flicked back up.</summary>
    public sealed class ReloadGesture
    {
        readonly ControlsDef controls;
        readonly FlickWay way = new FlickWay();
        float sinceDip = float.PositiveInfinity;

        /// <summary>The last reload was more of a flick down than a flick up.</summary>
        public bool FlickedDown { get; private set; }

        public ReloadGesture(ControlsDef controls) => this.controls = controls;

        /// <summary>Forgets any dip so far, for when the gun changes hands.</summary>
        public void Reset()
        {
            sinceDip = float.PositiveInfinity;
            way.Reset();
        }

        /// <param name="pitch">Barrel angle above the horizon, in degrees.</param>
        /// <returns>True once per flick.</returns>
        public bool Step(float pitch, float seconds)
        {
            way.Step(pitch, seconds);
            if (pitch <= controls.reloadDipDegrees)
            {
                sinceDip = 0f;
                return false;
            }

            sinceDip += seconds;
            if (pitch < controls.reloadRaiseDegrees || sinceDip > controls.reloadFlickSeconds) return false;
            FlickedDown = way.IsDown();
            Reset();
            return true;
        }

        public static float PitchOf(Vector3 barrel) => Mathf.Asin(Mathf.Clamp(barrel.normalized.y, -1f, 1f)) * Mathf.Rad2Deg;
    }
}
