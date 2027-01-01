using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TextCore.Text;

namespace CouchDuck.Game.Tv
{
    /// <summary>
    /// Looks at the picture of the TV once a second. Twice it had no text for a whole run, with nothing about it in the log.
    /// If that happens again this writes down what it can find out, and tries to bring the text back. What to try is up to TvHealth.
    /// </summary>
    public sealed class TvWatch : MonoBehaviour
    {
        const float SecondsBetweenLooks = 1f;
        // The picture at half its size is enough to see whether there are letters.
        const int Mip = 1;
        // Where the title is on every page, as a part of the picture. No button ever gets there. Counted from the bottom left.
        static readonly Rect TitleSpot = new Rect(0.03f, 0.86f, 0.45f, 0.11f);
        // The background is below 40 and the letters are above 200.
        const byte Bright = 130;
        const int FewestBrightPixels = 6;

        [SerializeField] TvScreen screen;
        [SerializeField] RenderTexture picture;

        readonly TvHealth health = new TvHealth();
        FontAsset font;
        float nextLook = SecondsBetweenLooks;
        bool looking, sawText;

        public RenderTexture Picture => picture;

        public void Configure(TvScreen tvScreen, RenderTexture texture) => (screen, picture) = (tvScreen, texture);

        void Update()
        {
            if (looking || Time.timeSinceLevelLoad < nextLook || !SystemInfo.supportsAsyncGPUReadback || !picture.IsCreated()) return;
            nextLook = Time.timeSinceLevelLoad + SecondsBetweenLooks;
            looking = true;
            int width = picture.width >> Mip, height = picture.height >> Mip;
            // This one does not hold up the picture. The answer comes a few frames later.
            AsyncGPUReadback.Request(picture, Mip, (int)(TitleSpot.x * width), (int)(TitleSpot.width * width),
                (int)(TitleSpot.y * height), (int)(TitleSpot.height * height), 0, 1, TextureFormat.RGBA32, Answer);
        }

        void OnDestroy()
        {
            if (font != null) Destroy(font);
        }

        void Answer(AsyncGPUReadbackRequest request)
        {
            // The scene can be gone by now.
            if (this == null) return;
            looking = false;
            if (request.hasError) return;
            var hasText = HasText(request.GetData<Color32>());
            if (hasText && !sawText) TvPicture.SaveIfAsked(picture);
            sawText |= hasText;
            var cure = health.Look(hasText, out var news);
            if (news == null) return;
            Debug.LogFormat(cure == TvCure.None ? LogType.Log : LogType.Warning, LogOption.NoStacktrace, this, "CouchDuck: {0}",
                cure == TvCure.None ? news : $"{news}. {screen.Describe()}, picture {picture.width}x{picture.height}, {SystemInfo.graphicsDeviceType}, "
                    + $"frame {Time.frameCount}, second {Time.timeSinceLevelLoad:0}, window {(Application.isFocused ? "in front" : "behind")}");
            Try(cure);
        }

        public static bool HasText(NativeArray<Color32> pixels)
        {
            var bright = 0;
            foreach (var pixel in pixels)
                if (pixel.g > Bright && ++bright >= FewestBrightPixels) return true;
            return false;
        }

        void Try(TvCure cure)
        {
            if (cure == TvCure.NewPage) screen.Redraw();
            if (cure == TvCure.NewScreen) screen.Restart();
            if (cure != TvCure.NewFont) return;
            // Not the font from Tv.tss again, but one that Unity reads from Windows and draws by itself.
            if (font == null) font = FontAsset.CreateFontAsset("Arial", "Regular");
            if (font != null) screen.Use(font);
        }
    }
}
