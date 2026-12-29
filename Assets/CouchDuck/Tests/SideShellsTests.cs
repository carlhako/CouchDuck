using CouchDuck.Game.Weapons;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    public class SideShellsTests
    {
        [TestCase(4, false, 4, TestName = "Full")]
        [TestCase(3, true, 4, TestName = "A shot alone takes nothing")]
        [TestCase(3, false, 3, TestName = "The pump after it takes one")]
        [TestCase(0, true, 1, TestName = "The last shell waits for its pump too")]
        [TestCase(0, false, 0, TestName = "Empty")]
        [TestCase(4, true, 4, TestName = "Reloaded before pumping, never more than fit")]
        public void Each_pump_takes_a_shell_from_the_side(int loaded, bool needsPump, int expected) =>
            Assert.That(SideShells.Count(loaded, needsPump, 4), Is.EqualTo(expected));
    }
}
