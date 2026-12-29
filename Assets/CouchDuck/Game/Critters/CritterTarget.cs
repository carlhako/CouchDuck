using UnityEngine;

namespace CouchDuck.Game.Critters
{
    /// <summary>Marks a little animal that can be shot, and says which one in Core it is. It never stops a bullet meant for a duck.</summary>
    public sealed class CritterTarget : MonoBehaviour
    {
        public int Critter { get; set; }
        /// <summary>Off for one that is dead.</summary>
        public bool Solid { set => GetComponent<Collider>().enabled = value; }
    }
}
