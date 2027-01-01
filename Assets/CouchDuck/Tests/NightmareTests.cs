using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Save;
using CouchDuck.Core.Waves;
using CouchDuck.Game.Tv;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    /// <summary>Levels one and two are a chapter here, and three is another one. Each has a nightmare.</summary>
    public class NightmareTests
    {
        GameContent content;
        Hunt hunt;
        EventLog log;
        TvLevels tv;
        string opened;

        static LevelDef Nightmare(string of, string look) => new LevelDef
        {
            id = $"{of}-nightmare", nightmareOf = of, name = of == "one" ? "One" : of == "two" ? "Two" : "Three", look = look, waves = new[] { TestContent.Wave("plain", 3, 3) },
        };

        static GameContent With(params LevelDef[] nightmares)
        {
            var plain = TestContent.Make();
            plain.Level("three").look = "night";
            return new GameContent(plain.Weapons.ToArray(), plain.Ducks.ToArray(), plain.Levels.ToArray(), plain.Scoring, plain.Shop.ToArray(),
                plain.Controls, plain.Upgrades.ToArray(), plain.Specials.ToArray(), plain.Looks.ToArray(), nightmares: nightmares);
        }

        void Load(params string[] passed)
        {
            content = With(Nightmare("one", "day"), Nightmare("two", "day"), Nightmare("three", "night"));
            hunt = new Hunt(content, new SaveData { passedLevels = passed });
            hunt.AddWeapon("gun");
            log = new EventLog(hunt.Events);
            opened = null;
            tv = new TvLevels(hunt, content) { OpenLevel = level => opened = level };
        }

        TvPage Pass(string level)
        {
            log.Clear();
            hunt.StartLevel(content.Level(level), 1);
            hunt.Tick(100);
            foreach (var duck in log.Of<DuckSpawned>().ToList()) hunt.HitDuck(PlayerId.First, 0, duck.Duck);
            return tv.Result(log.Of<LevelEnded>().Single(), log.Of<WaveEnded>().Single(), 1, new string[0], new Core.Stars.Star[0]);
        }

        string Open() => string.Join(" ", content.Nightmares.Where(level => hunt.IsOpen(level.id)).Select(level => level.nightmareOf));

        [Test]
        public void The_last_level_of_a_chapter_opens_all_of_its_nightmares()
        {
            Load("one");
            Assert.That(Open(), Is.Empty);
            Pass("two");
            Assert.That(Open(), Is.EqualTo("one two"));
            Pass("three");
            Assert.That(Open(), Is.EqualTo("one two three"));
        }

        [Test]
        public void A_nightmare_is_passed_by_itself_and_survives_a_save()
        {
            Load("one", "two");
            Pass("one-nightmare");
            hunt = new Hunt(content, hunt.Progress.ToSave());
            Assert.That(content.AllLevels.Where(level => hunt.Progress.HasPassed(level.id)).Select(level => level.id), Is.EqualTo(new[] { "one", "two", "one-nightmare" }));
            // Three needs two, and not a nightmare.
            Assert.That(hunt.IsOpen("three"), Is.True);
        }

        [Test]
        public void Only_the_first_pass_is_called_that()
        {
            Load();
            Pass("one");
            Assert.That(log.Of<LevelEnded>().Single().FirstPass, Is.True);
            Pass("one");
            Assert.That(log.Of<LevelEnded>().Single().FirstPass, Is.False);
        }

        [Test]
        public void The_list_has_a_button_to_the_nightmares_and_back()
        {
            Load("one");
            var page = tv.Levels();
            Assert.That((page.Choices.Last().Label, page.Choices.Last().Note, page.Choices.Last().Chosen), Is.EqualTo(("Nightmare", "Beat the boss", (System.Action)null)));

            Load("one", "two", "one-nightmare");
            tv.Levels().Tabs[0].Chosen();
            page = tv.Levels();
            Assert.That((page.Title, page.Nightmare, page.Choices.Last().Note), Is.EqualTo(("Pick a level", false, "1/2")));
            page.Choices.Last().Chosen();
            page = tv.Levels();
            Assert.That((page.Title, page.Nightmare), Is.EqualTo(("Pick a nightmare", true)));
            Assert.That(page.Tabs.Select(tab => tab.Note), Is.EqualTo(new[] { "1/2", "0/1" }));
            Assert.That(page.Choices.Select(c => (c.Label, c.Note)), Is.EqualTo(new[] { ("1. One", ""), ("2. Two", "New"), ("Wake up", "Normal levels") }));
            page.Choices[1].Chosen();
            Assert.That(opened, Is.EqualTo("two-nightmare"));

            // The other chapter stays a nightmare, and says why it is closed.
            page.Tabs[1].Chosen();
            page = tv.Levels();
            Assert.That((page.Title, page.Choices[0].Label, page.Choices[0].Chosen), Is.EqualTo(("Beat the boss first", "3. Three", (System.Action)null)));
            page.Choices.Last().Chosen();
            Assert.That((tv.Levels().Nightmare, tv.Levels().Tab), Is.EqualTo((false, 1)));
        }

        [Test]
        public void Its_own_page_says_that_it_is_a_nightmare()
        {
            Load("one", "two");
            var page = tv.Level("two-nightmare");
            Assert.That((page.Title, page.Nightmare), Is.EqualTo(("Nightmare 2. Two", true)));
            // Back to where you came from.
            Assert.That(tv.Levels().Nightmare, Is.True);
        }

        [Test]
        public void Beating_a_chapter_for_the_first_time_tells_about_its_nightmares()
        {
            Load();
            Assert.That(Pass("one").Footer, Does.Not.Contain("Unlocked"));
            var page = Pass("two");
            Assert.That(page.Footer, Is.EqualTo("Unlocked: the nightmares of Day"));
            page.Links[0].Chosen();
            Assert.That(opened, Is.EqualTo("three"));
            Assert.That(Pass("two").Footer, Does.Not.Contain("Unlocked"));
        }

        [Test]
        public void The_next_level_of_a_nightmare_is_a_nightmare_if_it_is_open()
        {
            Load("one", "two");
            var page = Pass("one-nightmare");
            Assert.That(page.Nightmare, Is.True);
            page.Links[0].Chosen();
            Assert.That(opened, Is.EqualTo("two-nightmare"));
            page = Pass("two-nightmare");
            Assert.That(page.Links.Select(link => link.Label), Has.None.EqualTo("Next level"));
            Assert.That((tv.Levels().Nightmare, tv.Levels().Tab), Is.EqualTo((true, 0)));
        }

        [Test]
        public void During_a_nightmare_the_TV_is_red_too()
        {
            Load("one", "two");
            var board = new TvScoreboard(hunt, content);
            foreach (var level in new[] { "one", "one-nightmare" })
            {
                hunt.StartLevel(content.Level(level), 1);
                Assert.That(board.Page().Nightmare, Is.EqualTo(level == "one-nightmare"));
                hunt.Tick(100);
                foreach (var duck in log.Of<DuckSpawned>().ToList()) hunt.DuckGotAway(duck.Duck);
            }
        }

        [Test]
        public void Mistakes_in_the_file_are_caught()
        {
            string Problems(params LevelDef[] nightmares) => string.Join("\n", ContentRules.Problems(With(nightmares)));
            Assert.That(Problems(Nightmare("one", "day"), Nightmare("two", "day")), Is.Empty);
            Assert.That(Problems(Nightmare("four", "day")), Is.EqualTo("level four-nightmare: there is no level called 'four'"));
            Assert.That(Problems(Nightmare("one", "night")), Does.StartWith("level one-nightmare: needs the same look as one"));
            Assert.That(Problems(Nightmare("two", "day"), Nightmare("one", "day")), Is.EqualTo("nightmares: must be in the same order as the levels"));
            var twin = Nightmare("one", "day");
            twin.id = "twin";
            Assert.That(Problems(Nightmare("one", "day"), twin), Does.Contain("one can have only one nightmare"));
        }

        static float Share(LevelDef level) => level.waves.Where(wave => !wave.HasBoss).Sum(wave => wave.passMark) / (float)level.waves.Where(wave => !wave.HasBoss).Sum(wave => wave.count);

        [Test]
        public void Every_level_of_the_game_has_a_nightmare_that_is_faster_and_asks_for_more()
        {
            var real = TestContent.Real();
            Assert.That(real.Nightmares.Select(level => level.nightmareOf), Is.EqualTo(real.Levels.Select(level => level.id)));
            foreach (var level in real.Nightmares)
            {
                var normal = real.Level(level.nightmareOf);
                Assert.That(level.waves.Select(wave => wave.boss), Is.EqualTo(normal.waves.Select(wave => wave.boss)), level.id);
                Assert.That(Share(level), Is.GreaterThan(Share(normal)), level.id);
                for (var i = 0; i < level.waves.Length; i++)
                {
                    Assert.That(level.waves[i].duckSpeed, Is.GreaterThan(normal.waves[i].duckSpeed), $"{level.id} wave {i + 1}");
                    Assert.That(level.waves[i].passMark, normal.waves[i].HasBoss ? Is.Zero : Is.GreaterThan(normal.waves[i].passMark), $"{level.id} wave {i + 1}");
                    Assert.That(level.waves[i].count, Is.GreaterThan(normal.waves[i].count), $"{level.id} wave {i + 1}");
                }
            }
        }
    }
}
