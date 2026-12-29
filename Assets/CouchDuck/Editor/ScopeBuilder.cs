using CouchDuck.Game.Weapons;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace CouchDuck.Editor
{
    /// <summary>Makes the scope of a model work: the glass with its crosshair, and the small camera that makes the picture.</summary>
    static class ScopeBuilder
    {
        const float GlassRadius = 0.031f;
        const int GlassCorners = 48;
        const int Pixels = 1024;
        // Built-in layer. Tracers and muzzle flashes are on it, or your own shot would light up the whole picture.
        public const int TracerLayer = 1;

        /// <param name="at">The middle of the glass, seen from the grip. The model has a hollow eyepiece there.</param>
        /// <param name="muzzle">Where the picture is taken from.</param>
        public static void Add(Gun gun, Transform model, Vector3 at, Transform muzzle)
        {
            // Not on the kicking model, so the picture shows what the bullet will do.
            var camera = MakeCamera(muzzle);
            var picture = BuildParts.Glow("Scope picture", Color.white);
            picture.SetTexture("_BaseMap", camera.targetTexture);
            var dark = BuildParts.Paint("Scope glass", new Color(0.05f, 0.07f, 0.1f));

            var glass = BuildParts.Child("Glass", model, at);
            glass.gameObject.AddComponent<MeshFilter>().sharedMesh = Disc();
            var look = glass.gameObject.AddComponent<MeshRenderer>();
            look.sharedMaterial = dark;
            look.shadowCastingMode = ShadowCastingMode.Off;
            var crosshair = Crosshair(glass);
            crosshair.SetActive(false);

            gun.gameObject.AddComponent<Scope>().Configure(gun, camera, look, crosshair, picture, dark, GlassRadius);
        }

        static GameObject Crosshair(Transform glass)
        {
            var cross = BuildParts.Child("Crosshair", glass, new Vector3(0f, 0f, -0.0005f));
            var black = BuildParts.Glow("Scope lines", new Color(0.02f, 0.02f, 0.02f));
            const float gap = 0.004f;
            const float length = GlassRadius - gap;
            foreach (var side in new[] { -1f, 1f })
            {
                var middle = side * (gap + length / 2f);
                Line(cross, new Vector3(middle, 0f, 0f), new Vector2(length, 0.0005f), black);
                Line(cross, new Vector3(0f, middle, 0f), new Vector2(0.0005f, length), black);
            }

            Line(cross, Vector3.zero, new Vector2(0.001f, 0.001f), BuildParts.Glow("Gun sight", new Color(1f, 0.55f, 0.15f)));
            return cross.gameObject;
        }

        static void Line(Transform cross, Vector3 at, Vector2 size, Material material)
        {
            var line = BuildParts.Box("Line", cross, at, new Vector3(size.x, size.y, 0.0002f), material);
            line.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        }

        static Camera MakeCamera(Transform muzzle)
        {
            var camera = BuildParts.Child("Scope camera", muzzle).gameObject.AddComponent<Camera>();
            // Before the player's own view, which shows the picture.
            camera.depth = -10f;
            // Past the end of the barrel, also while it kicks.
            camera.nearClipPlane = 0.2f;
            camera.farClipPlane = FarViewBuilder.Sight;
            camera.cullingMask = ~(1 << TracerLayer);
            camera.targetTexture = Picture();
            camera.stereoTargetEye = StereoTargetEyeMask.None;
            camera.enabled = false;
            var extra = camera.GetUniversalAdditionalCameraData();
            extra.allowXRRendering = false;
            extra.renderShadows = false;
            return camera;
        }

        static RenderTexture Picture()
        {
            const string path = "Assets/CouchDuck/Settings/Scope picture.renderTexture";
            var texture = AssetDatabase.LoadAssetAtPath<RenderTexture>(path);
            if (texture != null) return texture;
            texture = new RenderTexture(Pixels, Pixels, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 };
            AssetDatabase.CreateAsset(texture, path);
            return texture;
        }

        /// <summary>A flat round mesh that faces the player, with the whole picture on it.</summary>
        static Mesh Disc()
        {
            const string folder = "Assets/CouchDuck/Models";
            const string path = folder + "/Scope glass.asset";
            BuildParts.EnsureFolder(folder);
            var disc = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (disc != null) return disc;

            var corners = new Vector3[GlassCorners + 1];
            var picture = new Vector2[corners.Length];
            var triangles = new int[GlassCorners * 3];
            picture[0] = Vector2.one / 2f;
            for (var i = 0; i < GlassCorners; i++)
            {
                // Clockwise for someone behind the gun, which is the side Unity draws.
                var angle = -2f * Mathf.PI * i / GlassCorners;
                var on = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                corners[i + 1] = on * GlassRadius;
                picture[i + 1] = (on + Vector2.one) / 2f;
                triangles[3 * i + 1] = i + 1;
                triangles[3 * i + 2] = (i + 1) % GlassCorners + 1;
            }

            disc = new Mesh { vertices = corners, uv = picture, triangles = triangles };
            disc.RecalculateNormals();
            disc.RecalculateBounds();
            AssetDatabase.CreateAsset(disc, path);
            return disc;
        }
    }
}