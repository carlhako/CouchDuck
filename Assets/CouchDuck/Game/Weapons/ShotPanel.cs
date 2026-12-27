using System;
using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>Something other than a duck that reacts to guns, such as the TV. Works with an empty gun too.</summary>
    public sealed class ShotPanel : MonoBehaviour
    {
        /// <summary>A held gun points here. Every frame, once per gun.</summary>
        public event Action<Vector3> Aimed;
        /// <summary>The trigger was pulled while pointing here.</summary>
        public event Action<Vector3> Shot;

        public void Aim(Vector3 point) => Aimed?.Invoke(point);
        public void Shoot(Vector3 point) => Shot?.Invoke(point);
    }
}
