using System.Linq;
using CouchDuck.Game.Weapons;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    public class AmmoCounterTests
    {
        [TestCase(8, 8, AmmoState.Fine)]
        [TestCase(3, 8, AmmoState.Fine)]
        [TestCase(2, 8, AmmoState.Low)]
        [TestCase(1, 4, AmmoState.Low)]
        [TestCase(0, 8, AmmoState.Empty)]
        public void It_warns_for_the_last_quarter_of_the_magazine(int loaded, int magazine, AmmoState expected) =>
            Assert.That(AmmoCounter.StateOf(loaded, magazine, 0.25f), Is.EqualTo(expected));

        [TestCase(0, null, 0)]
        [TestCase(7, null, 7)]
        [TestCase(10, 1, 0)]
        [TestCase(60, 6, 0)]
        public void Numbers_have_no_leading_zero(int number, int? tens, int? ones) =>
            Assert.That((AmmoCounter.DigitAt(number, 1), AmmoCounter.DigitAt(number, 0)), Is.EqualTo((tens, ones)));

        [Test]
        public void Every_digit_looks_different()
        {
            var looks = Enumerable.Range(0, 10).Select(d => string.Concat(Enumerable.Range(0, 7).Select(b => CounterDigit.IsLit(d, b) ? '1' : '0')));
            Assert.That(looks, Is.Unique);
        }
    }
}
