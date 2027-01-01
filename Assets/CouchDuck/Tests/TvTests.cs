using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Save;
using CouchDuck.Core.Stars;
using CouchDuck.Game.Tv;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    public class TvTests
    {
        static readonly PlayerId Me = PlayerId.First;

        GameContent content;
        Hunt hunt;
        EventLog log;
        TvLevels levels;
        TvGuns guns;
        TvScoreboard board;
        string played, opened;

        void Load(int points = 0, params string[] passed)
        {
            content = TestContent.Make();
            played = opened = null;
            hunt = new Hunt(content, new SaveData { points = points, passedLevels = passed });
            hunt.AddWeapon("gun");
            log = new EventLog(hunt.Events);
            levels = new TvLevels(hunt, content) { Play = level => played = level, OpenLevel = level => opened = level };
            guns = new TvGuns(hunt, content);
            board = new TvScoreboard(hunt, content);
            // As the TV does, so a page that cannot be written at some moment fails here.
            board.Changed += () => board.Page();
        }

        /// <summary>Plays the only wave of the level: 3 ducks, 2 needed.</summary>
        TvPage PlayLevel(string level, int kills)
        {
            hunt.StartLevel(content.Level(level), 1);
            hunt.Tick(100);
            var ducks = log.Of<DuckSpawned>().Select(d => d.Duck).ToArray();
            foreach (var duck in ducks.Take(kills)) hunt.HitDuck(Me, 0, duck);
            foreach (var duck in ducks.Skip(kills)) hunt.DuckGotAway(duck);
            return levels.Result(log.Of<LevelEnded>().Single(), board.LastWave, board.WaveNumber, board.Earned, board.Stars);
        }

        [Test]
        public void Only_open_levels_can_be_played()
        {
            Load(0, "one");
            var choices = levels.Levels().Choices;
            Assert.That(choices.Select(c => c.Note), Is.EqualTo(new[] { "", "New", "Locked" }));
            Assert.That(choices.Select(c => c.Chosen != null), Is.EqualTo(new[] { true, true, false }));
            Assert.That(choices.Select(c => c.Stars?.Length), Is.EqualTo(new int?[] { 1, null, null }));
            choices[1].Chosen();
            Assert.That((opened, played), Is.EqualTo(("two", (string)null)));
        }

        [Test]
        public void Levels_that_look_different_are_on_another_tab()
        {
            Load(0, "one");
            content.Level("two").look = content.Level("three").look = "night";
            var opened = 0;
            levels.OpenLevels = () => opened++;
            string[] Names() => levels.Levels().Choices.Select(c => c.Label).ToArray();

            // The first level you have not passed yet is in the second chapter.
            var page = levels.Levels();
            Assert.That(page.Tabs.Select(t => (t.Label, t.Note)), Is.EqualTo(new[] { ("Day", "1/1"), ("Night", "0/2") }));
            Assert.That(page.Tab, Is.EqualTo(1));
            Assert.That(Names(), Is.EqualTo(new[] { "2. Two", "3. Three" }));

            page.Tabs[0].Chosen();
            Assert.That((opened, levels.Levels().Tab), Is.EqualTo((1, 0)));
            Assert.That(Names(), Is.EqualTo(new[] { "1. One" }));

            // Passing the last level of a chapter leads to the next one.
            PlayLevel("one", 3);
            Assert.That(levels.Levels().Tab, Is.EqualTo(1));
        }

        [Test]
        public void One_chapter_needs_no_tabs()
        {
            Load();
            Assert.That((levels.Levels().Tabs.Count, levels.Levels().Choices.Count), Is.EqualTo((0, 3)));
        }

        // Three in a row and two rows are all that fits under the tabs. One place is for the button to the nightmares.
        [Test]
        public void Every_chapter_of_the_game_fits_on_the_screen()
        {
            var real = TestContent.Real();
            Assert.That(real.Levels.GroupBy(l => l.look).Select(chapter => chapter.Count()), Has.All.AtMost(5));
            Assert.That(real.Levels.Count, Is.EqualTo(15));
        }

        [Test]
        public void A_level_with_a_boss_says_so()
        {
            Load(0, "one");
            foreach (var level in content.Levels) level.waves[0].boss = "zeppelin";
            Assert.That(levels.Levels().Choices.Select(c => c.Note), Is.EqualTo(new[] { "Boss", "Boss, new", "Boss, locked" }));
        }

        [Test]
        public void The_shop_sells_what_you_can_afford()
        {
            Load(60);
            var cannon = guns.Shop().Choices[1];
            Assert.That((cannon.Note, cannon.Chosen == null), Is.EqualTo(("100 points", true)));

            Load(100);
            guns.Shop().Choices[1].Chosen();
            Assert.That(hunt.Owns("cannon"), Is.True);
            Assert.That(guns.Shop().Choices.Select(c => c.Note), Is.EqualTo(new[] { "Yours", "Yours" }));
        }

        [Test]
        public void A_gun_can_be_moved_to_another_place_on_the_couch()
        {
            Load(100);
            hunt.Buy("cannon");
            string slot = null;
            var back = 0;
            guns.OpenSlot = chosen => slot = chosen;
            guns.OpenGuns = () => back++;
            Assert.That(guns.Guns().Choices.Select(c => (c.Label, c.Note)), Is.EqualTo(new[]
            {
                ("Left armrest", "Gun"), ("Right armrest", "Cannon"), ("Left front", "Empty"), ("Right front", "Empty"),
                ("Left middle", "Empty"), ("Right middle", "Empty"), ("Left back", "Empty"), ("Right back", "Empty"),
            }));

            guns.Guns().Choices[3].Chosen();
            var choices = guns.Slot(slot).Choices;
            Assert.That(choices.Select(c => (c.Label, c.Note)), Is.EqualTo(new[] { ("Gun", "Left armrest"), ("Cannon", "Right armrest") }));
            choices[1].Chosen();
            Assert.That(back, Is.EqualTo(1));
            Assert.That(guns.Guns().Choices.Take(4).Select(c => c.Note), Is.EqualTo(new[] { "Gun", "Empty", "Empty", "Cannon" }));
            Assert.That(guns.Slot(slot).Choices[1].Note, Is.EqualTo("Here now"));
        }

        [Test]
        public void Upgrades_are_sold_per_kind_of_gun_you_own()
        {
            Load(15);
            string opened = null;
            guns.OpenWeapon = weapon => opened = weapon;
            var kinds = guns.Upgrades().Choices;
            Assert.That(kinds.Select(c => (c.Label, c.Note)), Is.EqualTo(new[] { ("Gun", "0 of 4") }));
            kinds[0].Chosen();
            Assert.That(opened, Is.EqualTo("gun"));

            guns.Weapon("gun").Choices[1].Chosen();
            Assert.That(guns.Upgrades().Choices[0].Note, Is.EqualTo("1 of 4"));
        }

        [Test]
        public void An_upgrade_shows_what_you_get_and_what_it_costs()
        {
            (string, string, string, bool) Magazine()
            {
                var choice = guns.Weapon("gun").Choices[1];
                return (choice.Label, choice.Detail, choice.Note, choice.Chosen != null);
            }

            Load(29);
            Assert.That(Magazine(), Is.EqualTo(("Magazine 0/2", "3 > 4", "10 points", true)));
            hunt.Upgrade("gun", "magazine");
            Assert.That(Magazine(), Is.EqualTo(("Magazine 1/2", "4 > 5", "20 points", false)));
            Load(30);
            hunt.Upgrade("gun", "magazine");
            hunt.Upgrade("gun", "magazine");
            Assert.That(Magazine(), Is.EqualTo(("Magazine 2/2", "5", "Finished", false)));
        }

        [Test]
        public void A_finished_gun_shows_its_special()
        {
            Load(30);
            Assert.That(guns.Weapon("gun").Footer, Is.EqualTo("Buy everything to unlock: Bang"));
            hunt.Upgrade("gun", "magazine");
            hunt.Upgrade("gun", "magazine");
            Assert.That(guns.Weapon("gun").Footer, Is.EqualTo("Bang: Goes further"));
            Assert.That(guns.Upgrades().Choices[0].Note, Is.EqualTo("Bang"));
        }

        [Test]
        public void Damage_that_would_not_help_is_not_for_sale()
        {
            Load(500);
            var damage = guns.Weapon("gun").Choices[0];
            Assert.That((damage.Detail, damage.Note, damage.Chosen == null), Is.EqualTo(("1", "No tough ducks yet", true)));
        }

        [Test]
        public void Passing_offers_the_next_level_first()
        {
            Load();
            var page = PlayLevel("one", 3);
            Assert.That(page.Headline, Is.EqualTo("Level passed!"));
            page.Links[0].Chosen();
            Assert.That(opened, Is.EqualTo("two"));
        }

        void GiveStars(string level) =>
            (content.Level(level).aimMark, content.Level(level).challenge) = (60, new ChallengeDef { task = "Hit every duck", kind = ChallengeDef.Perfect, goal = 1 });

        [Test]
        public void A_level_says_how_to_get_its_stars_before_it_starts()
        {
            Load(0, "one");
            GiveStars("one");
            var page = levels.Level("one");
            Assert.That(page.Title, Is.EqualTo("1. One"));
            Assert.That(page.Stars, Is.EqualTo(new[] { true, false, false }));
            Assert.That(page.Table.Select(row => string.Join("|", row.Cells)), Is.EqualTo(new[] { "Pass|Pass every wave|Done", "Aim|60% of your shots hit|", "Challenge|Hit every duck|" }));
            page.Links[0].Chosen();
            Assert.That(played, Is.EqualTo("one"));
        }

        [Test]
        public void The_result_shows_new_stars_or_what_is_missing()
        {
            Load();
            GiveStars("one");
            // Nobody fired a shot here, so the aim is 0.
            var page = PlayLevel("one", 2);
            Assert.That(page.Stars, Is.EqualTo(new[] { true, false, false }));
            Assert.That(page.Footer, Is.EqualTo("Still to get: 60% hit + Hit every duck"));
            log.Clear();
            page = PlayLevel("one", 3);
            Assert.That(page.Stars, Is.EqualTo(new[] { true, false, true }));
            Assert.That(page.Footer, Is.EqualTo("New star: Hit every duck"));
            log.Clear();
            page = PlayLevel("one", 1);
            Assert.That(page.Stars, Is.Null);
            Assert.That(page.Footer, Is.Empty);
        }

        [Test]
        public void After_the_last_level_there_is_no_next()
        {
            Load(0, "one", "two");
            Assert.That(PlayLevel("three", 3).Links.Select(l => l.Label), Has.None.EqualTo("Next level"));
        }

        [Test]
        public void Failing_says_why_and_offers_another_try()
        {
            Load();
            var page = PlayLevel("one", 1);
            Assert.That(page.Detail, Is.EqualTo("Wave 1: 1 duck, you needed 2\n10 points lost"));
            page.Links[0].Chosen();
            Assert.That((page.Links[0].Label, played), Is.EqualTo(("Try again", "one")));
        }

        [Test]
        public void The_scoreboard_follows_the_wave()
        {
            Load();
            hunt.StartLevel(content.Level("one"), 1);
            hunt.Tick(100);
            Assert.That((board.Page().Corner, board.Page().Headline), Is.EqualTo(("Wave 1 of 1", "0 / 2")));
            foreach (var duck in log.Of<DuckSpawned>().Take(2)) hunt.HitDuck(Me, 0, duck.Duck);
            Assert.That(board.Page().Headline, Is.EqualTo("2 / 2"));
            Assert.That(board.Page().Detail, Is.EqualTo("Passed! Keep going\n30 points"));
        }

        [Test]
        public void A_boss_wave_counts_the_hits_on_the_boss()
        {
            Load();
            var level = content.Level("one");
            var boss = TestContent.Wave("plain", 2, 0);
            boss.boss = "zeppelin";
            level.waves = new[] { boss, boss };
            hunt.StartLevel(level, 1);
            hunt.Tick(0);
            hunt.Tick(1);
            Assert.That((board.Page().Headline, board.Page().Detail), Is.EqualTo(("0 / 3", "Hit the targets on it!\n0 points")));
            var (ship, other) = (log.Of<DuckSpawned>()[0].Duck, log.Of<DuckSpawned>()[1].Duck);
            hunt.HitDuck(Me, 0, other);
            hunt.HitDuck(Me, 0, ship, head: true);
            Assert.That((board.Page().Headline, board.Page().Detail), Is.EqualTo(("1 / 3", "Hit the targets on it!\n10 points")));
            for (var i = 0; i < 2; i++) hunt.HitDuck(Me, 0, ship, head: true);
            Assert.That(board.Page().Headline, Is.EqualTo("Boss again!"));
            Assert.That(board.Page().Detail, Is.EqualTo("It got away, and it is angry now\n110 points, get ready for wave 2"));

            hunt.Tick(2);
            hunt.Tick(0);
            Assert.That(board.Page().Headline, Is.EqualTo("0 / 3"));
            hunt.DuckGotAway(log.Of<DuckSpawned>().Last().Duck);
            Assert.That(levels.Result(log.Of<LevelEnded>().Single(), board.LastWave, board.WaveNumber, board.Earned, board.Stars).Detail, Is.EqualTo("Wave 2: it got away\n110 points lost"));
        }

        [Test]
        public void A_swarm_says_what_to_shoot_at()
        {
            Load();
            var level = content.Level("one");
            var boss = TestContent.Wave("plain", 1, 0);
            boss.boss = "cloud";
            level.waves = new[] { boss };
            var leader = -1;
            hunt.Events.Subscribe<DuckSpawned>(duck => leader = duck.Leads ? duck.Duck : leader);
            hunt.StartLevel(level, 1);
            hunt.Tick(0);
            Assert.That(board.Page().Detail, Does.StartWith("birds left\nShoot a glowing leader!"));
            hunt.HitDuck(Me, 0, leader);
            Assert.That(board.Page().Detail, Does.StartWith("birds left\nNow shoot into the flock!"));
            hunt.Tick(4);
            Assert.That((board.Page().Headline, board.Page().Detail.Split('\n')[1]), Is.EqualTo(("10", "Shoot a glowing leader!")));
        }

        [Test]
        public void A_boss_that_honks_says_when_to_shoot()
        {
            Load();
            var level = content.Level("one");
            var boss = TestContent.Wave("plain", 1, 0);
            (boss.boss, boss.secondsBetweenGroups) = ("granny", 1000f);
            level.waves = new[] { boss };
            hunt.StartLevel(level, 1);
            hunt.Tick(0);
            string Hint() => board.Page().Detail.Split('\n')[0];
            Assert.That((board.Page().Headline, Hint()), Is.EqualTo(("0 / 5", "Wait for the honk")));
            hunt.Tick(4);
            Assert.That(Hint(), Is.EqualTo("Get ready..."));
            hunt.Tick(1);
            Assert.That(Hint(), Is.EqualTo("Now! Into the beak!"));
            hunt.HitDuck(Me, 0, log.Of<DuckSpawned>().First().Duck, head: true);
            Assert.That(board.Page().Headline, Is.EqualTo("1 / 5"));
            hunt.Tick(2);
            Assert.That(Hint(), Is.EqualTo("Wait for the honk"));
        }

        [Test]
        public void The_rest_before_a_boss_announces_it()
        {
            Load();
            var level = content.Level("one");
            var (plain, boss) = (TestContent.Wave("plain", 1, 1), TestContent.Wave("plain", 1, 0));
            boss.boss = "zeppelin";
            level.waves = new[] { plain, plain, boss };
            hunt.StartLevel(level, 1);
            hunt.Tick(0);
            Assert.That(board.Page().Detail, Is.EqualTo("1 more to pass\n0 points, boss in wave 3"));
            hunt.HitDuck(Me, 0, log.Of<DuckSpawned>().Last().Duck);
            Assert.That(board.Page().Headline, Is.EqualTo("Wave 1 passed"));

            hunt.Tick(2);
            hunt.Tick(0);
            hunt.HitDuck(Me, 0, log.Of<DuckSpawned>().Last().Duck);
            Assert.That(board.Page().Headline, Is.EqualTo("Boss!"));
            hunt.Tick(2);
            hunt.Tick(0);
            Assert.That(board.Page().Headline, Is.EqualTo("0 / 3"));
        }

        [Test]
        public void A_bonus_duck_only_shows_in_the_points()
        {
            Load();
            (content.Level("one").bonusDuck, content.Level("one").bonusChance) = ("prize", 1f);
            hunt.StartLevel(content.Level("one"), 1);
            hunt.Tick(100);
            hunt.HitDuck(Me, 0, log.Of<DuckSpawned>().Single(d => d.DuckType == "prize").Duck);
            Assert.That((board.Page().Headline, board.Page().Detail), Is.EqualTo(("0 / 2", "2 more to pass\n100 points")));
        }
    }
}
