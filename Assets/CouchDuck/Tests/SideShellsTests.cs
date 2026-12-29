using CouchDuck.Game.Weapons;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    public class SideShellsTests
    {
        [TestCase(7, false, 6, TestName = "Full, one of the seven is in the chamber")]
        [TestCase(6, true, 6, TestName = "A shot takes the one in the chamber")]
        [TestCase(6, false, 5, TestName = "The pump takes the next one from the side")]
        [TestCase(1, true, 1, TestName = "One left on the side to pump in")]
        [TestCase(1, false, 0, TestName = "The last one is in the chamber")]
        [TestCase(0, true, 0, TestName = "The last shot")]
        [TestCase(0, false, 0, TestName = "Empty")]
        [TestCase(7, true, 6, TestName = "Reloaded before pumping, never more than fit")]
        public void The_side_shows_what_is_not_in_the_chamber(int loaded, bool needsPump, int expected) =>
            Assert.That(SideShells.Count(loaded, needsPump, 7), Is.EqualTo(expected));
    }
}
