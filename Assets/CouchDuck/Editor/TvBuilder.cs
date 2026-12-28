using CouchDuck.Game.Boot;
using CouchDuck.Game.Tv;
using CouchDuck.Game.Weapons;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace CouchDuck.Editor
{
    /// <summary>Builds the old TV in front of the couch, out of boxes until M4. The page is drawn on a texture, which the glass shows.</summary>
    static class TvBuilder
    {
        const string Folder = "Assets/CouchDuck/Settings";
        const string StylePath = "Assets/CouchDuck/Game/Tv/Tv.tss";

        static readonly Vector2Int Pixels = new Vector2Int(1024, 640);
        static readonly Vector2 Glass = new Vector2(1.28f, 0.8f);
        // Low enough that ducks never fly behind it, tilted back to face the player.
        static readonly Vector3 Position = new Vector3(0f, 0.6f, 2.3f);
        const float TiltDegrees = 14f;

        public static void Build(HuntRunner runner)
        {
            var root = new GameObject("TV").transform;
            root.position = Position;
            var body = BuildParts.Child("Body", root);
            body.localRotation = Quaternion.Euler(TiltDegrees, 0f, 0f);
            BuildBody(body);
            BuildParts.Box("Stand", root, new Vector3(0f, -0.47f, 0.2f), new Vector3(1.1f, 0.26f, 0.4f), BuildParts.Paint("TV stand", new Color(0.3f, 0.27f, 0.25f)));

            var texture = Texture();
            var document = root.gameObject.AddComponent<UIDocument>();
            document.panelSettings = Panel(texture);
            var screen = root.gameObject.AddComponent<TvScreen>();
            screen.Configure(document, BuildGlass(body, texture), Pixels);

            var speaker = root.gameObject.AddComponent<AudioSource>();
            speaker.playOnAwake = false;
            speaker.spatialBlend = 0.7f;
            root.gameObject.AddComponent<Tv>().Configure(runner, screen, speaker,
                BuildParts.Sound("tv_select"), BuildParts.Sound("tv_denied"), BuildParts.Sound("tv_buy"), BuildParts.Sound("tv_unlock"));
        }

        static void BuildBody(Transform body)
        {
            var wood = BuildParts.Paint("TV body", new Color(0.4f, 0.36f, 0.33f));
            var dark = BuildParts.Paint("TV trim", new Color(0.13f, 0.13f, 0.14f));
            BuildParts.Box("Case", body, new Vector3(0.1f, 0f, 0.22f), new Vector3(Glass.x + 0.3f, Glass.y + 0.1f, 0.4f), wood);
            BuildParts.Box("Frame", body, new Vector3(0f, 0f, 0.01f), new Vector3(Glass.x + 0.04f, Glass.y + 0.04f, 0.03f), dark);
            for (var i = 0; i < 2; i++)
                BuildParts.Box("Knob", body, new Vector3(Glass.x / 2f + 0.12f, 0.25f - 0.16f * i, 0f), new Vector3(0.08f, 0.08f, 0.05f), dark);
            for (var i = 0; i < 4; i++)
                BuildParts.Box("Speaker slot", body, new Vector3(Glass.x / 2f + 0.12f, -0.1f - 0.05f * i, 0.015f), new Vector3(0.12f, 0.015f, 0.02f), dark);
        }

        static ShotPanel BuildGlass(Transform body, Texture texture)
        {
            var glass = GameObject.CreatePrimitive(PrimitiveType.Quad);
            glass.name = "Glass";
            glass.transform.SetParent(body, false);
            glass.transform.localPosition = new Vector3(0f, 0f, -0.01f);
            glass.transform.localScale = new Vector3(Glass.x, Glass.y, 1f);
            var material = BuildParts.Glow("TV glass", Color.white);
            material.SetTexture("_BaseMap", texture);
            glass.GetComponent<Renderer>().sharedMaterial = material;
            return glass.AddComponent<ShotPanel>();
        }

        static RenderTexture Texture()
        {
            var path = $"{Folder}/TV picture.renderTexture";
            var texture = AssetDatabase.LoadAssetAtPath<RenderTexture>(path);
            if (texture != null) return texture;
            // Mip levels keep small text calm when you see the screen from the couch.
            texture = new RenderTexture(Pixels.x, Pixels.y, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB)
            {
                useMipMap = true, autoGenerateMips = true, filterMode = FilterMode.Trilinear, anisoLevel = 4,
            };
            AssetDatabase.CreateAsset(texture, path);
            return texture;
        }

        static PanelSettings Panel(RenderTexture texture)
        {
            var path = $"{Folder}/TV panel.asset";
            var panel = AssetDatabase.LoadAssetAtPath<PanelSettings>(path);
            if (panel == null)
            {
                panel = ScriptableObject.CreateInstance<PanelSettings>();
                AssetDatabase.CreateAsset(panel, path);
            }

            panel.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(StylePath);
            panel.targetTexture = texture;
            panel.scaleMode = PanelScaleMode.ConstantPixelSize;
            panel.clearColor = true;
            panel.colorClearValue = Color.black;
            EditorUtility.SetDirty(panel);
            return panel;
        }
    }
}
