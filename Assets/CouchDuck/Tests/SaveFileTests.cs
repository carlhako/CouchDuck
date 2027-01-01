using System.IO;
using CouchDuck.Core.Achievements;
using CouchDuck.Core.Save;
using CouchDuck.Core.Stars;
using CouchDuck.Core.Stats;
using CouchDuck.Game.Save;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    public class SaveFileTests
    {
        string folder;
        string path;
        SaveFile file;

        [SetUp]
        public void SetUp()
        {
            folder = Path.Combine(Path.GetTempPath(), "CouchDuckTests-" + Path.GetRandomFileName());
            path = Path.Combine(folder, "save.json");
            file = new SaveFile(path);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }

        void Write(int points) => file.Write(new SaveData { points = points, passedLevels = new[] { "one" } });

        [Test]
        public void Without_a_file_it_is_a_new_game()
        {
            var save = file.Load();
            Assert.That((save.points, save.passedLevels.Length), Is.EqualTo((0, 0)));
        }

        [Test]
        public void What_was_saved_comes_back()
        {
            Write(120);
            var save = file.Load();
            Assert.That(save.points, Is.EqualTo(120));
            Assert.That(save.passedLevels, Is.EqualTo(new[] { "one" }));
        }

        [Test]
        public void Upgrades_come_back_and_an_old_save_has_none()
        {
            file.Write(new SaveData { upgrades = new[] { new SavedUpgrade { weapon = "gun", track = "ammo", steps = 2 } } });
            var saved = file.Load().upgrades[0];
            Assert.That((saved.weapon, saved.track, saved.steps), Is.EqualTo(("gun", "ammo", 2)));
            File.WriteAllText(path, "{ \"version\": 1, \"points\": 7 }");
            Assert.That((file.Load().points, file.Load().upgrades.Length), Is.EqualTo((7, 0)));
        }

        [Test]
        public void Stats_and_achievements_come_back_and_an_old_save_has_none()
        {
            file.Write(new SaveData
            {
                shots = new[] { new SavedShots { seat = 1, weapon = "gun", shots = 4, hits = 3, kills = 2, headshots = 1 } },
                achievements = new[] { new SavedAchievement { id = "first", progress = 5, earned = true } },
            });
            var (shots, achievement) = (file.Load().shots[0], file.Load().achievements[0]);
            Assert.That((shots.seat, shots.weapon, shots.shots, shots.hits, shots.kills, shots.headshots), Is.EqualTo((1, "gun", 4, 3, 2, 1)));
            Assert.That((achievement.id, achievement.progress, achievement.earned), Is.EqualTo(("first", 5, true)));
            File.WriteAllText(path, "{ \"version\": 1, \"points\": 7 }");
            Assert.That((file.Load().shots.Length, file.Load().achievements.Length), Is.EqualTo((0, 0)));
        }

        [Test]
        public void Stars_come_back_and_an_old_save_has_none()
        {
            file.Write(new SaveData { stars = new[] { new SavedStars { level = "one", challenge = true } } });
            var stars = file.Load().stars[0];
            Assert.That((stars.level, stars.aim, stars.challenge), Is.EqualTo(("one", false, true)));
            File.WriteAllText(path, "{ \"version\": 1, \"points\": 7 }");
            Assert.That(file.Load().stars, Is.Empty);
        }

        [TestCase("")]
        [TestCase("{ \"version\": 1, \"points\": 2")]
        [TestCase("{}")]
        [TestCase("{ \"version\": 999, \"points\": 5 }")]
        public void A_damaged_save_falls_back_to_the_backup_and_is_kept(string damage)
        {
            Write(100);
            Write(200);
            File.WriteAllText(path, damage);
            Assert.That(file.Load().points, Is.EqualTo(100));
            Assert.That(File.ReadAllText(path + ".broken"), Is.EqualTo(damage));

            // Saving again must not bury the good backup under the damaged file.
            Write(300);
            File.WriteAllText(path, damage);
            Assert.That(file.Load().points, Is.EqualTo(100));
        }

        [Test]
        public void A_missing_save_falls_back_to_the_backup()
        {
            Write(100);
            Write(200);
            File.Delete(path);
            Assert.That(file.Load().points, Is.EqualTo(100));
        }

        [Test]
        public void A_crash_halfway_through_saving_loses_nothing()
        {
            Write(100);
            File.WriteAllText(path + ".new", "{ \"vers");
            Assert.That(file.Load().points, Is.EqualTo(100));
            Write(200);
            Assert.That(file.Load().points, Is.EqualTo(200));
        }
    }
}
