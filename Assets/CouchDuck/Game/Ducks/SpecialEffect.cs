using System.Collections.Generic;
using CouchDuck.Core.Weapons;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>What you see when one kind of special goes off. There is one of these for each kind.</summary>
    public abstract class SpecialEffect : MonoBehaviour
    {
        [SerializeField] DuckSpecials specials;
        [SerializeField] DuckFlock flock;

        /// <summary>One of SpecialDef.Kinds.</summary>
        public abstract string Kind { get; }
        protected DuckFlock Flock => flock;

        public void Configure(DuckSpecials duckSpecials, DuckFlock duckFlock)
        {
            specials = duckSpecials;
            flock = duckFlock;
        }

        protected virtual void OnEnable() => specials.WentOff += OnWentOff;
        protected virtual void OnDisable() => specials.WentOff -= OnWentOff;

        void OnWentOff(SpecialDef special, Vector3 from, IReadOnlyList<Vector3> reached)
        {
            if (special.kind == Kind) Show(special, from, reached);
        }

        /// <param name="from">The duck that was hit.</param>
        /// <param name="reached">The ducks it spreads to, the nearest first.</param>
        protected abstract void Show(SpecialDef special, Vector3 from, IReadOnlyList<Vector3> reached);
    }
}
