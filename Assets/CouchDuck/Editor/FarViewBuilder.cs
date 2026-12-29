using UnityEngine;
using UnityEngine.Rendering;

namespace CouchDuck.Editor
{
    /// <summary>Puts the hills from art/models/hills.py all the way around the lake. The haze that makes them pale is part of the weather.</summary>
    public static class FarViewBuilder
    {
        /// <summary>How far every camera looks, in metres. The last hills are well within it.</summary>
        public const float Sight = 1600f;

        public static void Build()
        {
            var root = new GameObject("Far view").transform;
            foreach (var part in BuildParts.Model("hills", root).GetComponentsInChildren<Renderer>())
            {
                part.shadowCastingMode = ShadowCastingMode.Off;
                part.receiveShadows = false;
            }
        }
    }
}
