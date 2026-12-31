using System;
using System.Collections.Generic;
using CouchDuck.Game.Weapons;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

namespace CouchDuck.Game.Tv
{
    /// <summary>Puts a page on the glass, with a dot where each gun points, and works out which button that is. The looks are in Tv.tss.</summary>
    public sealed class TvScreen : MonoBehaviour
    {
        [SerializeField] UIDocument document;
        /// <summary>A flat square, one unit wide and high before scaling.</summary>
        [SerializeField] ShotPanel glass;
        [SerializeField] Vector2 pixels;

        readonly List<Vector3> aims = new List<Vector3>();
        readonly List<VisualElement> dots = new List<VisualElement>();
        TvLayout layout;
        // Not on the glass yet. One shot can change the score many times, and only the last one has to be drawn.
        TvPage waiting;
        float readyAt;

        /// <summary>A button was shot. False if it cannot be chosen now.</summary>
        public event Action<bool> Pressed;

        public void Configure(UIDocument uiDocument, ShotPanel shotPanel, Vector2 size)
        {
            document = uiDocument;
            glass = shotPanel;
            pixels = size;
        }

        void OnEnable()
        {
            glass.Aimed += aims.Add;
            glass.Shot += OnShot;
        }

        void OnDisable()
        {
            glass.Aimed -= aims.Add;
            glass.Shot -= OnShot;
        }

        /// <param name="lockSeconds">Ignore shots for this long, so the last shots of a level do not press anything.</param>
        public void Show(TvPage page, float lockSeconds = 0f)
        {
            readyAt = Time.time + lockSeconds;
            Refresh(page);
        }

        /// <summary>The same page with other numbers. A lock goes on.</summary>
        public void Refresh(TvPage page) => waiting = page;

        /// <summary>Builds the page again.</summary>
        public void Redraw() => layout?.Redraw();

        /// <summary>Throws away all that Unity made for this screen, and starts again with the same page.</summary>
        public void Restart()
        {
            waiting ??= layout?.Shown;
            layout = null;
            dots.Clear();
            document.enabled = false;
            document.enabled = true;
        }

        /// <summary>From now on all text is in this font.</summary>
        public void Use(FontAsset font)
        {
            document.rootVisualElement.style.unityFontDefinition = FontDefinition.FromSDFFont(font);
            Redraw();
        }

        /// <summary>What Unity knows about the title, for the log.</summary>
        public string Describe()
        {
            var title = layout?.Title;
            if (title == null) return "no page yet";
            var needs = title.MeasureTextSize(title.text, 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined);
            var style = title.resolvedStyle;
            return $"Title '{title.text}' at {title.worldBound}, needs {needs}, {(title.panel == null ? "not on a panel" : "on a panel")}, "
                + $"colour {style.color}, opacity {style.opacity}, {style.display}, {style.visibility}, size {style.fontSize}";
        }

        void LateUpdate()
        {
            Draw();
            foreach (var (element, _) in layout.Buttons)
                element.EnableInClassList("aimed", aims.Exists(point => element.worldBound.Contains(OnScreen(point))));
            ShowDots();
            aims.Clear();
        }

        void Draw()
        {
            layout ??= new TvLayout(document.rootVisualElement);
            if (waiting != null) layout.Show(waiting);
            waiting = null;
        }

        void ShowDots()
        {
            while (dots.Count < aims.Count) dots.Add(TvLayout.Add(document.rootVisualElement, "dot"));
            for (var i = 0; i < dots.Count; i++)
            {
                dots[i].style.display = i < aims.Count ? DisplayStyle.Flex : DisplayStyle.None;
                if (i >= aims.Count) continue;
                var spot = OnScreen(aims[i]);
                dots[i].style.left = spot.x;
                dots[i].style.top = spot.y;
            }
        }

        void OnShot(Vector3 point)
        {
            // Nobody can aim at a page that is not there yet, and the old one no longer counts.
            if (Time.time < readyAt || waiting != null || layout == null) return;
            var hit = layout.Buttons.Find(b => b.element.worldBound.Contains(OnScreen(point))).choice;
            if (hit == null) return;
            Pressed?.Invoke(hit.Chosen != null);
            hit.Chosen?.Invoke();
        }

        Vector2 OnScreen(Vector3 point)
        {
            var local = glass.transform.InverseTransformPoint(point);
            return new Vector2((local.x + 0.5f) * pixels.x, (0.5f - local.y) * pixels.y);
        }
    }
}
