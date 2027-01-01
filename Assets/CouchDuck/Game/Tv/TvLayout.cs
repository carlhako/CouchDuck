using System.Collections.Generic;
using UnityEngine.UIElements;

namespace CouchDuck.Game.Tv
{
    /// <summary>
    /// Turns a page into something you see. If only the words changed it keeps everything else, because putting up a whole new page
    /// takes a few milliseconds, and the score changes in the middle of the shooting.
    /// </summary>
    public sealed class TvLayout
    {
        readonly VisualElement root;
        readonly List<(VisualElement element, TvChoice choice)> buttons = new List<(VisualElement, TvChoice)>();
        TvPage shown;
        VisualElement screen;
        Label title, corner, headline, detail, footer;

        public List<(VisualElement element, TvChoice choice)> Buttons => buttons;

        /// <summary>Every page has one. Null before the first page.</summary>
        public Label Title => title;
        public TvPage Shown => shown;

        /// <param name="glass">The page goes under everything else that is on it.</param>
        public TvLayout(VisualElement glass) => root = glass;

        public void Show(TvPage page)
        {
            if (shown == null || !OnlyWordsChanged(shown, page)) Build(page);
            shown = page;
            title.text = page.Title;
            corner.text = page.Corner;
            if (headline != null) headline.text = page.Headline;
            if (detail != null) detail.text = page.Detail;
            if (footer != null) footer.text = page.Footer;
        }

        /// <summary>The same page once more, with nothing kept from before.</summary>
        public void Redraw()
        {
            var page = shown;
            shown = null;
            if (page != null) Show(page);
        }

        // Buttons do something else on every page, so a page that has any is always a new one.
        static bool OnlyWordsChanged(TvPage old, TvPage page) =>
            old.Choices.Count + old.Links.Count + page.Choices.Count + page.Links.Count == 0
            && old.Table.Count + page.Table.Count == 0 && old.Stars == null && page.Stars == null
            && old.Nightmare == page.Nightmare && old.HugeHeadline == page.HugeHeadline && (old.Headline == "") == (page.Headline == "")
            && (old.Detail == "") == (page.Detail == "") && (old.Footer == "") == (page.Footer == "");

        void Build(TvPage page)
        {
            buttons.Clear();
            screen?.RemoveFromHierarchy();
            screen = new VisualElement();
            screen.AddToClassList("screen");
            screen.EnableInClassList("nightmare", page.Nightmare);
            root.Insert(0, screen);

            var top = Add(screen, "top");
            title = Text(top, "title");
            corner = Text(top, "corner");

            var middle = Add(screen, "middle");
            middle.EnableInClassList("starred", page.Stars != null);
            headline = page.Headline != "" ? Text(middle, page.HugeHeadline ? "huge" : "headline") : null;
            if (page.Stars != null) TvStars.Add(middle, page.Stars);
            detail = page.Detail != "" ? Text(middle, "detail") : null;
            var tabs = Add(middle, "tabs");
            AddButtons(tabs, "tab", page.Tabs);
            if (page.Tabs.Count > 0) tabs[page.Tab].AddToClassList("on");
            var choices = Add(middle, "choices");
            choices.EnableInClassList("pairs", page.InPairs);
            AddButtons(choices, "choice", page.Choices);
            AddTable(middle, page.Table);
            footer = page.Footer != "" ? Text(middle, "footer") : null;
            AddButtons(Add(screen, "links"), "link", page.Links);
        }

        // How wide the columns are is in Tv.tss, by how many there are.
        static void AddTable(VisualElement parent, List<TvRow> rows)
        {
            if (rows.Count == 0) return;
            var table = Add(parent, "table");
            foreach (var row in rows)
            {
                var line = Add(table, "row");
                line.AddToClassList($"of-{row.Cells.Length}");
                line.EnableInClassList("header", row.Look == TvRowLook.Header);
                line.EnableInClassList("bright", row.Look == TvRowLook.Bright);
                for (var i = 0; i < row.Cells.Length; i++) Text(line, "cell", row.Cells[i]).AddToClassList($"cell-{i + 1}");
            }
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
                var foot = choice.Stars == null ? button : Add(button, "foot");
                if (choice.Note != "") Text(foot, "note", choice.Note);
                if (choice.Stars != null) TvStars.Add(foot, choice.Stars);
                buttons.Add((button, choice));
            }
        }

        public static VisualElement Add(VisualElement parent, string look)
        {
            var element = new VisualElement();
            element.AddToClassList(look);
            parent.Add(element);
            return element;
        }

        static Label Text(VisualElement parent, string look, string text = "")
        {
            var label = new Label(text);
            label.AddToClassList(look);
            parent.Add(label);
            return label;
        }
    }
}
