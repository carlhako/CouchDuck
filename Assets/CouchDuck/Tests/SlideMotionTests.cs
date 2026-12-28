using System.Linq;
using CouchDuck.Game.Weapons;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    public class SlideMotionTests
    {
        const float Rate = 6f;

        [Test]
        public void It_is_closed_before_and_long_after_a_shot()
        {
            Assert.That(SlideMotion.Open(0f, Rate, false), Is.Zero);
            Assert.That(SlideMotion.Open(float.PositiveInfinity, Rate, false), Is.Zero);
        }

        [Test]
        public void It_is_all_the_way_back_when_the_shell_flies_out() =>
            Assert.That(SlideMotion.Open(SlideMotion.BackAfter(Rate), Rate, false), Is.EqualTo(1f).Within(0.001f));

        // The headset shows 90 pictures a second. Fewer than three with the top open and you miss it.
        [Test]
        public void You_can_see_it_open() =>
            Assert.That(Enumerable.Range(0, 30).Count(i => SlideMotion.Open(i / 90f, Rate, false) > 0.9f), Is.GreaterThanOrEqualTo(3));

        [Test]
        public void Every_gun_is_closed_again_before_its_next_shot()
        {
            foreach (var gun in TestContent.Real().Weapons)
                Assert.That(SlideMotion.Open(1f / gun.shotsPerSecond, gun.shotsPerSecond, false), Is.Zero, gun.id);
        }

        [Test]
        public void It_stays_open_on_an_empty_magazine()
        {
            Assert.That(SlideMotion.Open(0.5f, Rate, true), Is.EqualTo(1f));
            Assert.That(SlideMotion.Open(float.PositiveInfinity, Rate, true), Is.EqualTo(1f));
        }
    }
}
