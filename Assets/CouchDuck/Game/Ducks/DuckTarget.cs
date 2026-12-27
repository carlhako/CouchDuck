using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>Marks something that can be shot, and says which Core duck it is.</summary>
    public sealed class DuckTarget : MonoBehaviour
    {
        public int Duck { get; set; }
    }
}
