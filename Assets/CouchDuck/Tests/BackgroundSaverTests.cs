using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using CouchDuck.Core.Save;
using CouchDuck.Game.Save;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CouchDuck.Tests
{
    public class BackgroundSaverTests
    {
        static readonly TimeSpan Long = TimeSpan.FromSeconds(10);

        static SaveData Points(int points) => new SaveData { points = points };

        [Test]
        public void The_game_does_not_wait_for_the_disk_and_only_the_newest_save_follows()
        {
            var written = new List<int>();
            using var started = new ManualResetEventSlim();
            using var disk = new ManualResetEventSlim();
            var saver = new BackgroundSaver(save =>
            {
                started.Set();
                disk.Wait(Long);
                written.Add(save.points);
            });

            saver.Save(Points(1));
            Assert.That(started.Wait(Long), "it starts by itself");
            saver.Save(Points(2));
            saver.Save(Points(3));
            Assert.That(written, Is.Empty, "still busy with the first, and we got here anyway");

            disk.Set();
            saver.Finish();
            Assert.That(written, Is.EqualTo(new[] { 1, 3 }));
        }

        [Test]
        public void It_can_save_again_after_it_was_done()
        {
            var written = new List<int>();
            var saver = new BackgroundSaver(save => written.Add(save.points));
            saver.Finish();
            for (var i = 1; i <= 50; i++)
            {
                saver.Save(Points(i));
                saver.Finish();
                Assert.That(written[written.Count - 1], Is.EqualTo(i));
            }
        }

        [Test]
        public void A_save_that_fails_is_reported_and_does_not_stop_the_next_one()
        {
            var written = new List<int>();
            var saver = new BackgroundSaver(save =>
            {
                if (save.points == 1) throw new IOException("the disk is full");
                written.Add(save.points);
            });

            LogAssert.Expect(LogType.Error, new Regex("could not save. the disk is full"));
            saver.Save(Points(1));
            saver.Finish();
            saver.Save(Points(2));
            saver.Finish();
            Assert.That(written, Is.EqualTo(new[] { 2 }));
        }

        [Test]
        public void A_real_file_has_the_last_of_many_quick_saves()
        {
            var folder = Path.Combine(Path.GetTempPath(), "CouchDuckTests-" + Path.GetRandomFileName());
            try
            {
                var file = new SaveFile(Path.Combine(folder, "save.json"));
                var saver = new BackgroundSaver(file.Write);
                for (var i = 1; i <= 200; i++) saver.Save(Points(i));
                saver.Finish();
                Assert.That(file.Load().points, Is.EqualTo(200));
            }
            finally
            {
                if (Directory.Exists(folder)) Directory.Delete(folder, true);
            }
        }
    }
}
