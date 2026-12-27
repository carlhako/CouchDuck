using System;
using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>Something you can point at and press, such as the TV. Works with a gun, loaded or not, and with an empty hand.</summary>
    public sealed class ShotPanel : MonoBehaviour
    {
        /// <summary>A gun or an empty hand points here. Every frame, once for each.</summary>
        public event Action<Vector3> Aimed;
        /// <summary>The trigger was pulled while pointing here.</summary>
        public event Action<Vector3> Shot;

        /// <returns>The panel the ray reaches first, or null if it is something else.</returns>
        public static ShotPanel InSight(Vector3 from, Vector3 direction, out Vector3 point)
        {
            var seen = Physics.Raycast(from, direction, out var hit);
            point = hit.point;
            return seen ? hit.collider.GetComponent<ShotPanel>() : null;
        }

        public void Aim(Vector3 point) => Aimed?.Invoke(point);
        public void Shoot(Vector3 point) => Shot?.Invoke(point);
    }
}
