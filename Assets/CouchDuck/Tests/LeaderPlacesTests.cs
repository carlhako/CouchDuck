using CouchDuck.Game.Ducks;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    /// <summary>Without a free place a new leader has no light and flies away, and then the flock cannot be beaten.</summary>
    public class LeaderPlacesTests
    {
        [Test]
        public void Each_leader_has_its_own_place_and_a_dead_one_makes_room()
        {
            var places = new LeaderPlaces(3);
            Assert.That(new[] { places.Take(10), places.Take(11), places.Take(12) }, Is.EqualTo(new[] { 0, 1, 2 }));
            Assert.That(places.Take(13), Is.EqualTo(-1));
            places.Free(11);
            places.Free(99);
            Assert.That(places.Take(14), Is.EqualTo(1));
        }

        [Test]
        public void There_is_room_again_however_many_die()
        {
            var places = new LeaderPlaces(3);
            for (var duck = 0; duck < 300; duck++)
            {
                Assert.That(places.Take(duck), Is.Not.EqualTo(-1));
                if (duck >= 2) places.Free(duck - 2);
            }

            places.Clear();
            for (var place = 0; place < 3; place++) Assert.That(places.Take(500 + place), Is.EqualTo(place));
        }
    }
}
