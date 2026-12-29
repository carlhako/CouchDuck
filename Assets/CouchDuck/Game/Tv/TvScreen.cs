using System;
using System.Collections.Generic;
using CouchDuck.Game.Weapons;
using UnityEngine;
using UnityEngine.UIElements;

namespace CouchDuck.Game.Tv
{
    /// <summary>Draws a page on the glass, with a dot where each gun points, and works out which button that is. The looks are in Tv.tss.</summary>
    public sealed class TvScreen : MonoBehaviour
    {
        [SerializeField] UIDocument document;
        /// <summary>A flat square, one unit wide and high before scaling.</summary>
        [SerializeField] ShotPanel glass;
        [SerializeField] Vector2 pixels;

        readonly List<(VisualElement element, TvChoice choice)> buttons = new List<(VisualElement, TvChoice)>();
        readonly List<Vector3> aims = new List<Vector3>();
        readonly List<VisualElement> dots = new List<VisualElement>();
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
        public void Refresh(TvPage page)
        {
            buttons.Clear();
            var root = document.rootVisualElement;
            root.Clear();
            var screen = Add(root, "screen");

            var top = Add(screen, "top");
            Text(top, "title", page.Title);
            Text(top, "corner", page.Corner);

            var middle = Add(screen, "middle");
            if (page.Headline != "") Text(middle, page.HugeHeadline ? "huge" : "headline", page.Headline);
            if (page.Detail != "") Text(middle, "detail", page.Detail);
            var choices = Add(middle, "choices");
            choices.EnableInClassList("pairs", page.InPairs);
            AddButtons(choices, "choice", page.Choices);
            if (page.Footer != "") Text(middle, "footer", page.Footer);
            AddButtons(Add(screen, "links"), "link", page.Links);
            // Last, so they are drawn on top of the page.
            foreach (var dot in dots) root.Add(dot);
        }

        void AddButtons(VisualElement parent, string look, List<TvChoice> choices)
        {
            foreach (var choice in choices)
            {
                var button = Add(parent, look);
                button.EnableInClassList("off", choice.Chosen == null);
                button.EnableInClassList("big", choice.Detail != "");
                Text(button, "label", choice.Label);
                if (choice.Detail != "") Text(button, "gain", choice.Detail);
                if (choice.Note != "") Text(button, "note", choice.Note);
                buttons.Add((button, choice));
            }
        }

        void LateUpdate()
        {
            foreach (var (element, _) in buttons)
                element.EnableInClassList("aimed", aims.Exists(point => element.worldBound.Contains(OnScreen(point))));
            ShowDots();
            aims.Clear();
        }

        void ShowDots()
        {
            while (dots.Count < aims.Count) dots.Add(Add(document.rootVisualElement, "dot"));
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
            if (Time.time < readyAt) return;
            var hit = buttons.Find(b => b.element.worldBound.Contains(OnScreen(point))).choice;
            if (hit == null) return;
            Pressed?.Invoke(hit.Chosen != null);
            hit.Chosen?.Invoke();
        }

        Vector2 OnScreen(Vector3 point)
        {
            var local = glass.transform.InverseTransformPoint(point);
            return new Vector2((local.x + 0.5f) * pixels.x, (0.5f - local.y) * pixels.y);
        }

        static VisualElement Add(VisualElement parent, string look)
        {
            var element = new VisualElement();
            element.AddToClassList(look);
            parent.Add(element);
            return element;
        }

        static void Text(VisualElement parent, string look, string text)
        {
            var label = new Label(text);
            label.AddToClassList(look);
            parent.Add(label);
        }
    }
}
