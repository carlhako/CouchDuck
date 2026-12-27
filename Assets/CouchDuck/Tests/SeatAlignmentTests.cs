using CouchDuck.Game.Rig;
using NUnit.Framework;
using UnityEngine;

namespace CouchDuck.Tests
{
    public class SeatAlignmentTests
    {
        static readonly Pose Seat = new Pose(new Vector3(0f, 1.2f, 0f), Quaternion.identity);

        [TestCase(0f, 0f, 0f)]
        [TestCase(0f, 135f, 0f)]
        [TestCase(20f, -70f, 15f)]
        [TestCase(89f, 40f, 0f)]
        [TestCase(-89f, 40f, 0f)]
        public void Head_lands_on_the_seat_facing_forward(float pitch, float yaw, float roll)
        {
            var head = new Pose(new Vector3(0.7f, 1.5f, -2f), Quaternion.Euler(pitch, yaw, roll));

            var space = SeatAlignment.TrackingSpaceFor(head, Seat);

            var position = space.position + space.rotation * head.position;
            Assert.That(Vector3.Distance(position, Seat.position), Is.LessThan(0.001f));
            var level = space.rotation * Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            Assert.That(Vector3.Angle(level, Vector3.forward), Is.LessThan(0.5f));
        }

        [Test]
        public void Horizon_stays_level()
        {
            var head = new Pose(Vector3.up, Quaternion.Euler(35f, 80f, 25f));
            var space = SeatAlignment.TrackingSpaceFor(head, Seat);
            Assert.That(Vector3.Angle(space.rotation * Vector3.up, Vector3.up), Is.LessThan(0.01f));
        }
    }
}
