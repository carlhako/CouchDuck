using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Achievements;
using CouchDuck.Core.Content;
using CouchDuck.Core.Save;
using CouchDuck.Core.Stats;
using CouchDuck.Game.Tv;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    public class TvRecordsTests
    {
        static readonly PlayerId Me = PlayerId.First;

        GameContent content;
        Hunt hunt;
        EventLog log;
        TvRecords records;
        TvScoreboard board;

        void Load(SaveData save)
        {
            var plain = TestContent.Make();
            content = new GameContent(plain.Weapons.ToArray(), plain.Ducks.ToArray(), plain.Levels.ToArray(), plain.Scoring, plain.Shop.ToArray(),
                plain.Controls, plain.Upgrades.ToArray(), plain.Specials.ToArray(), plain.Looks.ToArray(), null, new[]
                {
                    new AchievementDef { id = "first", name = "First", task = "Shoot a duck", group = "Ducks", kind = AchievementDef.Kills, goal = 1 },
                    new AchievementDef { id = "many", name = "Many", task = "Shoot 9 ducks", group = "Ducks", kind = AchievementDef.Kills, goal = 9 },
                    new AchievementDef { id = "all", name = "All", task = "Pass every level", group = "Levels", kind = AchievementDef.Levels, goal = 3 },
                });
            hunt = new Hunt(content, save);
            hunt.AddWeapon("gun");
            log = new EventLog(hunt.Events);
            records = new TvRecords(hunt, content);
            board = new TvScoreboard(hunt, content);
        }

        static string[] Lines(TvPage page) => page.Table.Select(row => string.Join("|", row.Cells)).ToArray();

        [Test]
        public void The_stats_have_a_line_for_every_gun_you_own_or_used()
        {
            Load(new SaveData());
            Assert.That(Lines(records.Stats(Me)), Is.EqualTo(new[] { "|Shots|Hit|Ducks|Heads", "Gun|0|-|0|0", "All guns|0|-|0|0" }));

            Load(new SaveData
            {
                shots = new[]
                {
                    new SavedShots { weapon = "gun", shots = 1200, hits = 600, kills = 500, headshots = 40 },
                    new SavedShots { weapon = "cannon", shots = 300, hits = 300, kills = 700 },
                    new SavedShots { seat = 1, weapon = "gun", shots = 5 },
                },
            });
            var thousand = $"{1200:N0}";
            Assert.That(Lines(records.Stats(Me)).Skip(1), Is.EqualTo(new[] { $"Gun|{thousand}|50%|500|40", "Cannon|300|100%|700|0", $"All guns|{1500:N0}|60%|{thousand}|40" }));
            Assert.That(records.Stats(Me).Corner, Is.EqualTo("60% hit"));
        }

        [Test]
        public void Achievements_show_how_far_you_are_one_group_at_a_time()
        {
            Load(new SaveData { passedLevels = new[] { "one" }, achievements = new[] { new SavedAchievement { id = "first", progress = 2, earned = true }, new SavedAchievement { id = "many", progress = 2 } } });
            var page = records.Achievements();
            Assert.That(page.Corner, Is.EqualTo("1 of 3"));
            Assert.That(page.Tabs.Select(t => (t.Label, t.Note)), Is.EqualTo(new[] { ("Ducks", "1/2"), ("Levels", "0/1") }));
            Assert.That(Lines(page), Is.EqualTo(new[] { "First|Shoot a duck|Done", "Many|Shoot 9 ducks|2/9" }));

            var opened = 0;
            records.OpenAchievements = () => opened++;
            page.Tabs[1].Chosen();
            Assert.That((opened, records.Achievements().Tab), Is.EqualTo((1, 1)));
            Assert.That(Lines(records.Achievements()), Is.EqualTo(new[] { "All|Pass every level|1/3" }));
        }

        [Test]
        public void The_end_of_a_wave_and_of_a_level_says_how_well_you_shot()
        {
            Load(new SaveData());
            var wave = TestContent.Wave("plain", 1, 1);
            var level = content.Level("one");
            level.waves = new[] { wave, wave };
            level.restSeconds = 2f;
            hunt.StartLevel(level, 1);
            hunt.Tick(0);
            hunt.Fire(Me, 0);
            hunt.Tick(1);
            hunt.Fire(Me, 0);
            hunt.HitDuck(Me, 0, log.Of<DuckSpawned>().Last().Duck);
            Assert.That(board.Page().Detail, Is.EqualTo("Perfect! +50\n2 shots, 50% hit\n60 points, get ready for wave 2"));
            Assert.That(board.Page().Footer, Is.EqualTo("New: First"));

            hunt.Tick(2);
            hunt.Tick(0);
            hunt.Fire(Me, 0);
            hunt.HitDuck(Me, 0, log.Of<DuckSpawned>().Last().Duck);
            var result = new TvLevels(hunt, content).Result(log.Of<LevelEnded>().Single(), board.LastWave, board.WaveNumber, board.Earned, board.Stars);
            Assert.That(result.Detail.Split('\n')[1], Is.EqualTo("3 shots, 2 ducks, 66% hit"));
            Assert.That(result.Footer, Is.EqualTo("New: First"));

            hunt.StartLevel(level, 1);
            Assert.That(board.Earned, Is.Empty);
        }

        [Test]
        public void Too_many_new_achievements_are_only_counted()
        {
            var real = TestContent.Real();
            Assert.That(TvRecords.News(real, real.Achievements.Take(5).Select(a => a.id).ToList()), Is.EqualTo("New: Sharp eye, Dead eye, On a roll and 2 more"));
        }

        [Test]
        public void A_table_shows_all_its_cells()
        {
            Load(new SaveData());
            var glass = new UnityEngine.UIElements.VisualElement();
            var layout = new TvLayout(glass);
            layout.Show(records.Stats(Me));
            Assert.That(UnityEngine.UIElements.UQueryExtensions.Query(glass, className: "cell").ToList(), Has.Count.EqualTo(15));
        }
    }
}
