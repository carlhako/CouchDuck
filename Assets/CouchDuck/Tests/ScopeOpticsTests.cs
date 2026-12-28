using CouchDuck.Game.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace CouchDuck.Tests
{
    public class ScopeOpticsTests
    {
        const float Radius = 0.03f;
        const float Reach = 0.4f;

        static bool Sees(Vector3 eye) => ScopeOptics.InUse(new Pose(Vector3.zero, Quaternion.identity), eye, Reach);

        [TestCase(0.1f)]
        [TestCase(0.3f)]
        public void Things_look_just_as_much_bigger_from_any_distance(float eyeDistance)
        {
            const float zoom = 3f;
            var glass = Mathf.Tan(Mathf.Deg2Rad * ScopeOptics.FieldOfView(Radius, eyeDistance, 1f) / 2f);
            var picture = Mathf.Tan(Mathf.Deg2Rad * ScopeOptics.FieldOfView(Radius, eyeDistance, zoom) / 2f);
            Assert.That(glass, Is.EqualTo(Radius / eyeDistance).Within(0.0001f));
            Assert.That(glass / picture, Is.EqualTo(zoom).Within(0.001f));
        }

        [Test]
        public void It_only_works_with_an_eye_close_behind_it()
        {
            Assert.That(Sees(new Vector3(0f, 0f, -0.15f)), Is.True);
            Assert.That(Sees(new Vector3(0.03f, 0.02f, -0.15f)), Is.True, "a little off the middle");
            Assert.That(Sees(new Vector3(0f, 0f, -0.6f)), Is.False, "too far away");
            Assert.That(Sees(new Vector3(0f, 0f, 0.15f)), Is.False, "in front of it");
            Assert.That(Sees(new Vector3(0f, 0.2f, -0.05f)), Is.False, "from above");
        }
    }
}