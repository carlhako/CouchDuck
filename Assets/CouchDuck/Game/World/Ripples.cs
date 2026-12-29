using UnityEngine;

namespace CouchDuck.Game.World
{
    /// <summary>Rings that run over the water from where something fell in. Shaders/Water.shader draws them.</summary>
    public sealed class Ripples : MonoBehaviour
    {
        /// <summary>The same number as in the shader. After that the oldest one is used again.</summary>
        public const int Most = 16;
        /// <summary>Then a ring is gone. The same number as in the shader.</summary>
        public const float Seconds = 4f;

        static readonly int Rings = Shader.PropertyToID("_Ripples");

        // Where it is: x and z. Then how old it is, and how strong.
        readonly Vector4[] rings = new Vector4[Most];
        int next;

        void OnEnable()
        {
            for (var i = 0; i < Most; i++) rings[i] = Vector4.zero;
            Shader.SetGlobalVectorArray(Rings, rings);
        }

        // The numbers stay in the shader after the game stops.
        void OnDisable() => OnEnable();

        /// <param name="strength">1 for a whole duck.</param>
        public void Add(Vector3 at, float strength)
        {
            rings[next] = new Vector4(at.x, at.z, 0f, strength);
            next = (next + 1) % Most;
        }

        void Update()
        {
            for (var i = 0; i < Most; i++)
            {
                if (rings[i].w <= 0f) continue;
                rings[i].z += Time.deltaTime;
                if (rings[i].z > Seconds) rings[i].w = 0f;
            }

            Shader.SetGlobalVectorArray(Rings, rings);
        }
    }
}
