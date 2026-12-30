using UnityEngine;
using UnityEngine.Rendering;

namespace CouchDuck.Game.Ducks
{
    /// <summary>Draws hundreds of the same bird with three orders to the graphics card: all bodies, all left wings and all right wings.</summary>
    public sealed class CrowdDrawer
    {
        // The most that Unity draws in one go.
        const int Most = 1000;

        readonly Mesh[] parts;
        // Where each part turns around, for a bird at its full size.
        readonly Vector3[] hinges;
        readonly float size;
        readonly RenderParams looks;
        readonly Matrix4x4[][] places;
        int count;

        /// <param name="meshes">Body, left wing, right wing.</param>
        /// <param name="material">With GPU instancing switched on.</param>
        /// <param name="scale">Times the size of the model.</param>
        public CrowdDrawer(Mesh[] meshes, Vector3[] turnAround, Material material, float scale)
        {
            (parts, hinges, size) = (meshes, turnAround, scale);
            looks = new RenderParams(material)
            {
                // They can be anywhere, and there is always one of them in view.
                worldBounds = new Bounds(Vector3.zero, Vector3.one * 400f),
                shadowCastingMode = ShadowCastingMode.Off,
                receiveShadows = false,
            };
            places = new[] { new Matrix4x4[Most], new Matrix4x4[Most], new Matrix4x4[Most] };
        }

        /// <param name="share">Of its full size.</param>
        /// <param name="wingDegrees">How far up both wings are.</param>
        public void Add(Vector3 at, Quaternion facing, float share, float wingDegrees)
        {
            if (count == Most) Draw();
            var scale = Vector3.one * (size * share);
            places[0][count] = Matrix4x4.TRS(at, facing, scale);
            places[1][count] = Matrix4x4.TRS(at + facing * hinges[1] * scale.x, facing * Quaternion.Euler(0f, 0f, -wingDegrees), scale);
            places[2][count] = Matrix4x4.TRS(at + facing * hinges[2] * scale.x, facing * Quaternion.Euler(0f, 0f, wingDegrees), scale);
            count++;
        }

        /// <summary>Everything that was added since the last time.</summary>
        public void Draw()
        {
            if (count > 0)
                for (var part = 0; part < parts.Length; part++) Graphics.RenderMeshInstanced(looks, parts[part], 0, places[part], count);
            count = 0;
        }
    }
}
