using UnityEngine;

namespace CouchDuck.Game.Rig
{
    /// <summary>Acts out the dip and flick of a reload, so the mouse goes through the same gesture as a real hand.</summary>
    public sealed class MouseFlick
    {
        const float DipEnds = 0.12f;
        const float HoldEnds = 0.22f;
        const float RaiseEnds = 0.32f;
        const float Ends = 0.42f;
        const float DipPitch = -60f;
        const float RaisePitch = 25f;

        float time = Ends;

        public void Start() => time = 0f;

        /// <summary>The pitch the hand should have, given where the cursor points. Degrees above the horizon.</summary>
        public float Bend(float cursorPitch, float seconds)
        {
            if (time >= Ends) return cursorPitch;
            time += seconds;
            if (time < DipEnds) return Mathf.Lerp(cursorPitch, DipPitch, time / DipEnds);
            if (time < HoldEnds) return DipPitch;
            if (time < RaiseEnds) return Mathf.Lerp(DipPitch, RaisePitch, Mathf.InverseLerp(HoldEnds, RaiseEnds, time));
            return Mathf.Lerp(RaisePitch, cursorPitch, Mathf.InverseLerp(RaiseEnds, Ends, time));
        }
    }
}
