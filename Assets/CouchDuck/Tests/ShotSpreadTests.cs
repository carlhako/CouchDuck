using System.Linq;
using CouchDuck.Game.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace CouchDuck.Tests
{
    public class ShotSpreadTests
    {
        static readonly Quaternion Aim = Quaternion.Euler(-20f, 35f, 10f);

        static Vector3[] Shoot(int pellets, float spread) =>
            Enumerable.Range(0, pellets).Select(i => ShotSpread.Direction(Aim, i, pellets, spread, 77f)).ToArray();

        [Test]
        public void A_single_bullet_flies_straight() =>
            Assert.That(Vector3.Angle(Shoot(1, 5f).Single(), Aim * Vector3.forward), Is.LessThan(0.05f));

        [Test]
        public void One_pellet_flies_straight_and_none_strays_too_far()
        {
            var angles = Shoot(8, 5f).Select(d => Vector3.Angle(d, Aim * Vector3.forward)).ToArray();
            Assert.That(angles[0], Is.LessThan(0.05f));
            Assert.That(angles.Skip(1).Min(), Is.GreaterThan(1f));
            Assert.That(angles.Max(), Is.EqualTo(5f).Within(0.05f));
        }

        [Test]
        public void The_pattern_is_centred_on_the_aim()
        {
            var middle = Shoot(8, 5f).Aggregate(Vector3.zero, (sum, d) => sum + d);
            Assert.That(Vector3.Angle(middle, Aim * Vector3.forward), Is.LessThan(0.5f));
        }
    }
}
