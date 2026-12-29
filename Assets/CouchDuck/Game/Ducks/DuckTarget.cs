using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>Marks something that can be shot, and says which Core duck it is.</summary>
    public sealed class DuckTarget : MonoBehaviour
    {
        [SerializeField] Vector3 head;
        [SerializeField] float headRadius;

        public int Duck { get; set; }
        /// <summary>The middle of its head, in the world.</summary>
        public Vector3 Head => transform.TransformPoint(head);
        /// <summary>The middle and size of its head as the builder set it, for a duck at full size.</summary>
        public (Vector3 middle, float radius) HeadShape => (head, headRadius);
        /// <summary>Dropped and on its way down. It can be shot again, but never catches a bullet meant for a living duck.</summary>
        public bool Falling { get; set; }
        /// <summary>Off for a duck that lies on the ground.</summary>
        public bool Solid { set => GetComponent<Collider>().enabled = value; }

        public void Configure(Vector3 headMiddle, float radius) => (head, headRadius) = (headMiddle, radius);

        /// <summary>Does this shot go through the head? Only ask about a duck that it hit.</summary>
        /// <param name="helpRadius">Metres a shot may miss the head by.</param>
        public bool IsHeadshot(Ray aim, float helpRadius) =>
            Vector3.Cross(aim.direction, Head - aim.origin).magnitude <= headRadius * transform.lossyScale.x + helpRadius;
    }
}
