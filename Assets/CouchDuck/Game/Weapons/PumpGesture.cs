using CouchDuck.Core.Content;
using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    public enum PumpStep { None, Back, Forward }

    /// <summary>
    /// Spots the second hand pulling a pump back and pushing it forward again. Only looks at how far the hands move,
    /// because nobody holds the pump at exactly the same place twice.
    /// </summary>
    public sealed class PumpGesture
    {
        readonly ControlsDef controls;
        // Furthest forward since the start, then furthest back since the pull. Not a number until the first step.
        float front = float.NaN;
        float back;
        bool pulled;

        /// <summary>Metres the pump is back right now.</summary>
        public float Travel { get; private set; }

        public PumpGesture(ControlsDef controls) => this.controls = controls;

        /// <summary>Starts over from wherever the hands are next.</summary>
        public void Reset()
        {
            front = float.NaN;
            pulled = false;
            Travel = 0f;
        }

        /// <param name="reach">Metres between the hands.</param>
        /// <returns>Back once the pump is far enough back, Forward once the whole move is done.</returns>
        public PumpStep Step(float reach)
        {
            if (float.IsNaN(front)) front = reach;
            if (!pulled)
            {
                front = Mathf.Max(front, reach);
                Travel = front - reach;
                if (Travel < controls.pumpPullDistance) return PumpStep.None;
                pulled = true;
                back = reach;
                return PumpStep.Back;
            }

            back = Mathf.Min(back, reach);
            Travel = Mathf.Max(0f, front - reach);
            if (reach - back < controls.pumpPushDistance) return PumpStep.None;
            Reset();
            return PumpStep.Forward;
        }
    }
}
