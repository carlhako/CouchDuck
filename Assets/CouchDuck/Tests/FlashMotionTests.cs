using System.Linq;
using CouchDuck.Game.Weapons;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    public class FlashMotionTests
    {
        [Test]
        public void It_is_all_there_at_once_and_gone_soon_after()
        {
            Assert.That(FlashMotion.Size(0f, 6f), Is.EqualTo((1f, 1f)));
            Assert.That(FlashMotion.Size(FlashMotion.Seconds(6f), 6f), Is.EqualTo((0f, 0f)));
            Assert.That(FlashMotion.Size(float.PositiveInfinity, 6f), Is.EqualTo((0f, 0f)));
        }

        // The headset shows 90 pictures a second. Fewer than three with a big flame and you miss it.
        [Test]
        public void You_can_see_it_with_every_gun()
        {
            foreach (var gun in TestContent.Real().Weapons)
                Assert.That(Enumerable.Range(0, 30).Count(i => FlashMotion.Size(i / 90f, gun.shotsPerSecond).far > 0.5f), Is.GreaterThanOrEqualTo(3), gun.id);
        }

        [Test]
        public void It_hides_the_ducks_at_most_half_of_the_time()
        {
            foreach (var gun in TestContent.Real().Weapons)
                Assert.That(FlashMotion.Seconds(gun.shotsPerSecond), Is.LessThanOrEqualTo(0.5f / gun.shotsPerSecond), gun.id);
        }
    }
}
