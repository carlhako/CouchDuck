using System.Linq;
using CouchDuck.Game.Tv;
using NUnit.Framework;
using UnityEngine.UIElements;

namespace CouchDuck.Tests
{
    public class TvLayoutTests
    {
        VisualElement glass;
        TvLayout layout;

        [SetUp]
        public void SetUp()
        {
            glass = new VisualElement();
            layout = new TvLayout(glass);
        }

        static TvPage Score(string headline, string detail = "12 more to pass") =>
            new TvPage { Title = "First light", Corner = "Wave 1 of 3", Headline = headline, HugeHeadline = true, Detail = detail };

        static TvPage Menu(string label)
        {
            var page = new TvPage { Title = "Levels" };
            page.Choices.Add(new TvChoice(label, "", () => { }));
            page.Links.Add(new TvChoice("Shop", "", null));
            return page;
        }

        string[] Words() => glass.Query<Label>().ToList().Select(label => label.text).ToArray();

        [Test]
        public void A_new_score_changes_the_words_and_nothing_else()
        {
            layout.Show(Score("3 / 15"));
            var before = glass.Query<VisualElement>().ToList();
            layout.Show(Score("4 / 15", "11 more to pass"));
            Assert.That(glass.Query<VisualElement>().ToList(), Is.EqualTo(before));
            Assert.That(Words(), Is.EqualTo(new[] { "First light", "Wave 1 of 3", "4 / 15", "11 more to pass" }));
        }

        [Test]
        public void A_page_that_looks_different_replaces_the_old_one()
        {
            layout.Show(Score("3 / 15"));
            layout.Show(new TvPage { Title = "First light", Corner = "Wave 1 of 3", Headline = "Wave 1 passed", Detail = "Perfect!" });
            Assert.That(glass.Query(className: "headline").ToList(), Has.Count.EqualTo(1));
            Assert.That(glass.Query(className: "huge").ToList(), Is.Empty);
            layout.Show(Score("0 / 20", ""));
            Assert.That(Words(), Is.EqualTo(new[] { "First light", "Wave 1 of 3", "0 / 20" }));
        }

        [Test]
        public void The_same_page_can_be_built_again_from_nothing()
        {
            layout.Redraw();
            Assert.That(layout.Title, Is.Null);
            layout.Show(Score("3 / 15"));
            var (before, words) = (layout.Title, Words());
            layout.Redraw();
            Assert.That(layout.Title, Is.Not.SameAs(before));
            Assert.That(Words(), Is.EqualTo(words));
            Assert.That(glass.childCount, Is.EqualTo(1));
        }

        [Test]
        public void Buttons_always_belong_to_the_page_you_see()
        {
            layout.Show(Menu("Level 1"));
            var page = Menu("Level 2");
            layout.Show(page);
            Assert.That(layout.Buttons.Select(b => b.choice), Is.EqualTo(new[] { page.Choices[0], page.Links[0] }));
            Assert.That(Words(), Is.EqualTo(new[] { "Levels", "", "Level 2", "Shop" }));
            layout.Show(Score("0 / 15"));
            Assert.That(layout.Buttons, Is.Empty);
        }

        [Test]
        public void The_tab_you_are_on_looks_different()
        {
            var page = Menu("Level 1");
            page.Tabs.Add(new TvChoice("Day", "", () => { }));
            page.Tabs.Add(new TvChoice("Night", "", () => { }));
            page.Tab = 1;
            layout.Show(page);
            Assert.That(glass.Query(className: "on").ToList().Single(), Is.SameAs(layout.Buttons[1].element));
            Assert.That(layout.Buttons, Has.Count.EqualTo(4));
        }

        [Test]
        public void Stars_are_drawn_on_a_page_and_on_a_button()
        {
            var page = new TvPage { Title = "Levels", Stars = new[] { true, true, false } };
            page.Choices.Add(new TvChoice("Level 1", "Boss", () => { }, stars: new[] { true, false }));
            layout.Show(page);
            Assert.That(glass.Query(className: "star").ToList(), Has.Count.EqualTo(5));
            Assert.That(glass.Query(className: "earned").ToList(), Has.Count.EqualTo(3));
            Assert.That(Words(), Is.EqualTo(new[] { "Levels", "", "Level 1", "Boss" }));
        }

        [Test]
        public void The_dots_stay_on_top_of_a_new_page()
        {
            layout.Show(Menu("Level 1"));
            var dot = TvLayout.Add(glass, "dot");
            layout.Show(Score("0 / 15"));
            Assert.That(glass.Children().Last(), Is.SameAs(dot));
            Assert.That(glass.childCount, Is.EqualTo(2));
        }
    }
}
