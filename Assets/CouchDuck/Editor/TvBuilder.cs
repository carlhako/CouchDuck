using CouchDuck.Game.Boot;
using CouchDuck.Game.Tv;
using CouchDuck.Game.Weapons;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace CouchDuck.Editor
{
    /// <summary>
    /// Builds the old TV in front of the couch. The page is drawn on a texture, which the glass shows.
    /// All but the glass and the red light is in art/models/tv.py, with the same tilt and the same size of glass. Change them here and there.
    /// </summary>
    static class TvBuilder
    {
        const string Folder = "Assets/CouchDuck/Settings";
        const string StylePath = "Assets/CouchDuck/Game/Tv/Tv.tss";

        static readonly Vector2Int Pixels = new Vector2Int(1024, 640);
        static readonly Vector2 Glass = new Vector2(1.28f, 0.8f);
        // Low enough that ducks never fly behind it, tilted back to face the player.
        static readonly Vector3 Position = new Vector3(0f, 0.6f, 2.3f);
        const float TiltDegrees = 14f;
        // In the silver ring under the dials.
        static readonly Vector3 PowerLight = new Vector3(0.787f, 0.035f, 0.003f);

        public static void Build(HuntRunner runner)
        {
            var root = new GameObject("TV").transform;
            root.position = Position;
            var body = BuildParts.Child("Body", root);
            body.localRotation = Quaternion.Euler(TiltDegrees, 0f, 0f);
            // It is made facing +Z, and here it has to face the player.
            BuildParts.Model("tv", root).localRotation = Quaternion.Euler(0f, 180f, 0f);
            BuildParts.Box("Power light", body, PowerLight, new Vector3(0.016f, 0.016f, 0.012f), BuildParts.Glow("TV light", new Color(1f, 0.16f, 0.1f)));

            TvFont.Build();
            var texture = Texture();
            var document = root.gameObject.AddComponent<UIDocument>();
            document.panelSettings = Panel(texture);
            var screen = root.gameObject.AddComponent<TvScreen>();
            screen.Configure(document, BuildGlass(body, texture), Pixels);
            root.gameObject.AddComponent<TvWatch>().Configure(screen, texture);

            var speaker = root.gameObject.AddComponent<AudioSource>();
            speaker.playOnAwake = false;
            speaker.spatialBlend = 0.7f;
            root.gameObject.AddComponent<Tv>().Configure(runner, screen, speaker,
                BuildParts.Sound("tv_select"), BuildParts.Sound("tv_denied"), BuildParts.Sound("tv_buy"), BuildParts.Sound("tv_unlock"));
        }

        static ShotPanel BuildGlass(Transform body, Texture texture)
        {
            var glass = GameObject.CreatePrimitive(PrimitiveType.Quad);
            glass.name = "Glass";
            glass.transform.SetParent(body, false);
            glass.transform.localPosition = new Vector3(0f, 0f, -0.01f);
            glass.transform.localScale = new Vector3(Glass.x, Glass.y, 1f);
            glass.GetComponent<Renderer>().sharedMaterial = BuildParts.TvGlass("TV glass", texture);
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
