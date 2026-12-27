using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>Marks something that can be shot, and says which Core duck it is.</summary>
    public sealed class DuckTarget : MonoBehaviour
    {
        public int Duck { get; set; }
        /// <summary>Off for a duck on its way down, so it never catches a bullet meant for one behind it.</summary>
        public bool Solid { set => GetComponent<Collider>().enabled = value; }
    }
}
