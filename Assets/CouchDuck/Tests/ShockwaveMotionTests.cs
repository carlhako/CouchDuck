using CouchDuck.Game.Ducks;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    public class ShockwaveMotionTests
    {
        const float Lasts = 0.35f;

        [Test]
        public void It_starts_small_and_bright() =>
            Assert.That(ShockwaveMotion.At(0f, Lasts), Is.EqualTo((0f, 1f)));

        // The wave of a blast shows how far it reaches, so it has to get exactly there.
        [Test]
        public void It_ends_at_its_full_size_and_out_of_sight() =>
            Assert.That(ShockwaveMotion.At(Lasts, Lasts), Is.EqualTo((1f, 0f)));

        [Test]
        public void It_is_past_ducks_close_by_while_you_still_see_it_well()
        {
            var (size, bright) = ShockwaveMotion.At(Lasts / 3f, Lasts);
            Assert.That(size, Is.GreaterThan(0.6f));
            Assert.That(bright, Is.GreaterThan(0.6f));
        }

        [Test]
        public void It_never_grows_too_far() =>
            Assert.That(ShockwaveMotion.At(Lasts * 3f, Lasts).size, Is.EqualTo(1f));
    }
}
