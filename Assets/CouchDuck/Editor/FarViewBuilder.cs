using UnityEngine;
using UnityEngine.Rendering;

namespace CouchDuck.Editor
{
    /// <summary>Puts the hills from art/models/hills.py all the way around the lake, and the haze that makes them pale.</summary>
    public static class FarViewBuilder
    {
        /// <summary>How far every camera looks, in metres. The last hills are well within it.</summary>
        public const float Sight = 1600f;
        /// <summary>The haze begins behind the furthest ducks, so it never makes them harder to see.</summary>
        public const float HazeFrom = 90f;
        const float HazeTo = 1500f;
        // The sky just above the hills. Another time of day needs another colour.
        static readonly Color Haze = new Color(0.6f, 0.72f, 0.89f);

        public static void Build()
        {
            var root = new GameObject("Far view").transform;
            foreach (var part in BuildParts.Model("hills", root).GetComponentsInChildren<Renderer>())
            {
                part.shadowCastingMode = ShadowCastingMode.Off;
                part.receiveShadows = false;
            }

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = HazeFrom;
            RenderSettings.fogEndDistance = HazeTo;
            RenderSettings.fogColor = Haze;
        }
    }
}
