using CouchDuck.Game.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace CouchDuck.Tests
{
    public class ArmouryTests
    {
        static readonly Vector3[] Places = { Vector3.zero, new Vector3(0f, 0f, 0.24f), new Vector3(0f, 0f, 0.48f) };

        [TestCase(0.05f, 0)]
        [TestCase(0.13f, 1, Description = "within reach of two, so the closest")]
        [TestCase(0.6f, 2)]
        [TestCase(0.7f, -1, Description = "just dropped")]
        public void A_gun_goes_to_the_closest_place_within_reach(float z, int expected) =>
            Assert.That(Armoury.Nearest(new Vector3(0f, 0f, z), Places, 0.15f), Is.EqualTo(expected));
    }
}