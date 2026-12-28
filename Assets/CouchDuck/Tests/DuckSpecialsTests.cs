using System.Linq;
using CouchDuck.Game.Ducks;
using NUnit.Framework;
using UnityEngine;

namespace CouchDuck.Tests
{
    public class DuckSpecialsTests
    {
        static readonly (int, Vector3)[] Ducks = { (1, new Vector3(5f, 0f, 0f)), (2, new Vector3(0f, 2f, 0f)), (3, new Vector3(0f, 0f, 9f)) };

        [TestCase(6f, 0, 2, 1)]
        [TestCase(6f, 1, 2)]
        [TestCase(20f, 0, 2, 1, 3)]
        [TestCase(1f, 0)]
        public void The_nearest_ducks_in_reach_come_first(float reach, int most, params int[] expected) =>
            Assert.That(DuckSpecials.Closest(Ducks, Vector3.zero, reach, most).Select(d => d.duck), Is.EqualTo(expected));
    }
}
