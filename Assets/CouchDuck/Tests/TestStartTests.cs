using System.Linq;
using CouchDuck.Game.Boot;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    public class TestStartTests
    {
        static string Start(string arguments)
        {
            var content = TestContent.Make();
            content.Level("two").waves = new[] { TestContent.Wave("plain", 1, 1), TestContent.Wave("plain", 2, 1), TestContent.Wave("plain", 3, 1) };
            var level = TestStart.From(arguments.Split(' '), content);
            return level == null ? null : level.id + " " + string.Join(",", level.waves.Select(w => w.count));
        }

        [TestCase("game.exe -mouse -level two -wave 2", "two 2,3")]
        [TestCase("game.exe -mouse -level two", "two 1,2,3")]
        [TestCase("game.exe -mouse", null)]
        [TestCase("game.exe -level two -wave 2", null, Description = "that would be cheating")]
        public void A_test_can_jump_to_a_wave(string arguments, string expected) => Assert.That(Start(arguments), Is.EqualTo(expected));
    }
}
