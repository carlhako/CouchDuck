using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>A piece of a duck that was torn apart. Falls, bounces once and stays on the ground like a dropped duck. Reused for the next one.</summary>
    public sealed class Bit : MonoBehaviour
    {
        // Longer than the bounce takes. After that it has nothing left to do.
        const float SettleSeconds = 1f;

        Tumble tumble;
        float fallen;

        bool Settled => fallen > tumble.LandsAfter + SettleSeconds;

        /// <param name="spin">Degrees per second around its own axes.</param>
        /// <param name="scale">Times the size of the model.</param>
        public void Throw(Vector3 from, Quaternion facing, Vector3 velocity, Vector3 spin, float scale)
        {
            transform.localScale = Vector3.one * scale;
            // It lies upside down, so what was its top is on the ground now.
            tumble = new Tumble(from, facing, velocity, spin, GetComponent<MeshFilter>().sharedMesh.bounds.max.y * scale);
            fallen = 0f;
            gameObject.SetActive(true);
            Fall(0f);
        }

        public void Fall(float seconds)
        {
            if (Settled) return;
            fallen += seconds;
            var pose = tumble.At(fallen);
            transform.SetPositionAndRotation(pose.position, pose.rotation);
        }
    }
}
