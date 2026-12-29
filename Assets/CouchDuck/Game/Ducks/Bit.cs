using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>A piece of a duck that was shot in the head. Falls, bounces once and stays on the ground like a dropped duck. Reused for the next one.</summary>
    public sealed class Bit : MonoBehaviour
    {
        // How long it still lies there once it may leave, and how much of that it spends shrinking away. The same as a dropped duck.
        const float LeaveSeconds = 3f;
        const float ShrinkSeconds = 0.4f;
        // Longer than the bounce takes. After that it has nothing left to do.
        const float SettleSeconds = 1f;

        Tumble tumble;
        float fallen;
        float goneAt;
        float size;

        /// <summary>It was told to leave and has shrunk away.</summary>
        public bool Gone => fallen >= goneAt;
        bool Settled => fallen > tumble.LandsAfter + SettleSeconds && float.IsPositiveInfinity(goneAt);

        /// <param name="spin">Degrees per second around its own axes.</param>
        /// <param name="scale">Times the size of the model.</param>
        public void Throw(Vector3 from, Quaternion facing, Vector3 velocity, Vector3 spin, float scale)
        {
            size = scale;
            // It lies upside down, so what was its top is on the ground now.
            tumble = new Tumble(from, facing, velocity, spin, GetComponent<MeshFilter>().sharedMesh.bounds.max.y * scale);
            fallen = 0f;
            goneAt = float.PositiveInfinity;
            gameObject.SetActive(true);
            Fall(0f);
        }

        /// <summary>It lies there until this is called. One still in the air gets to land first.</summary>
        public void Leave() => goneAt = Mathf.Min(goneAt, Mathf.Max(fallen, tumble.LandsAfter) + LeaveSeconds);

        public void Fall(float seconds)
        {
            if (Settled) return;
            fallen += seconds;
            var pose = tumble.At(fallen);
            transform.SetPositionAndRotation(pose.position, pose.rotation);
            transform.localScale = Vector3.one * size * Mathf.Clamp((goneAt - fallen) / ShrinkSeconds, 0.01f, 1f);
        }
    }
}
