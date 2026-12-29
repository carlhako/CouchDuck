using CouchDuck.Game.World;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>A piece of a duck that was torn apart. Falls, bounces once and stays on the ground, or floats, like a dropped duck. Reused for the next one.</summary>
    public sealed class Bit : MonoBehaviour
    {
        Tumble tumble;
        float fallen;

        // There can be hundreds. One that lies still costs no work, also when it floats.
        bool Settled => fallen > tumble.SettlesAfter;

        /// <param name="spin">Degrees per second around its own axes.</param>
        /// <param name="scale">Times the size of the model.</param>
        public void Throw(Lake lake, Vector3 from, Quaternion facing, Vector3 velocity, Vector3 spin, float scale)
        {
            transform.localScale = Vector3.one * scale;
            // It lies upside down, so what was its top is on the ground now.
            tumble = Tumble.Onto(lake, from, facing, velocity, spin, GetComponent<MeshFilter>().sharedMesh.bounds.max.y * scale);
            fallen = 0f;
            gameObject.SetActive(true);
            Fall(0f);
        }

        /// <returns>True in the one frame it falls in the water.</returns>
        public bool Fall(float seconds)
        {
            if (Settled) return false;
            var wasInAir = fallen < tumble.LandsAfter;
            fallen += seconds;
            var pose = tumble.At(fallen);
            transform.SetPositionAndRotation(pose.position, pose.rotation);
            return wasInAir && fallen >= tumble.LandsAfter && tumble.InWater;
        }
    }
}
