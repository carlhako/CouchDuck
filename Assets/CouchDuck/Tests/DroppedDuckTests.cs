using CouchDuck.Game.Ducks;
using NUnit.Framework;
using UnityEngine;

namespace CouchDuck.Tests
{
    public class DroppedDuckTests
    {
        GameObject made;
        DuckView duck;

        [SetUp]
        public void SetUp()
        {
            made = new GameObject("Test duck", typeof(SphereCollider)) { hideFlags = HideFlags.HideAndDontSave };
            Transform Wing(string name)
            {
                var wing = new GameObject(name).transform;
                wing.SetParent(made.transform, false);
                return wing;
            }

            duck = made.AddComponent<DuckView>();
            duck.Configure("test", made.AddComponent<DuckTarget>(), Wing("Left"), Wing("Right"), made.AddComponent<AudioSource>(), new[] { AudioClip.Create("Quack", 1, 1, 8000, false) });
            duck.SetIce(Wing("Ice").gameObject.AddComponent<MeshRenderer>());
            duck.Launch(1, new FlightPath(TestContent.Flight(), 1), 10f);
            made.transform.position = new Vector3(0f, 8f, 15f);
            made.transform.localScale = Vector3.one;
            duck.Drop();
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(made);

        [Test]
        public void It_is_in_ice_until_that_melts()
        {
            Assert.That(duck.IceBlock.enabled, Is.False);
            duck.Launch(2, new FlightPath(TestContent.Flight(), 1), 10f);
            duck.Freeze(4f, 0.15f);
            duck.Fly(3.9f);
            Assert.That(duck.IceBlock.enabled, Is.True);
            duck.Fly(0.2f);
            Assert.That(duck.InIce, Is.False);
            Assert.That(duck.IceBlock.enabled, Is.False);
        }

        [Test]
        public void It_stays_black_after_a_fire_until_it_is_another_duck()
        {
            duck.Burning = true;
            duck.Burning = false;
            Assert.That(duck.Charred, Is.True);
            duck.Launch(2, new FlightPath(TestContent.Flight(), 1), 10f);
            Assert.That(duck.Charred, Is.False);
        }

        [Test]
        public void It_lies_there_until_told_to_leave()
        {
            Assert.That(duck.Fall(600f), Is.True);
            Assert.That(duck.Gone, Is.False);
            Assert.That(made.transform.localScale.x, Is.EqualTo(1f).Within(0.001f));

            duck.Leave();
            duck.Fall(1f);
            Assert.That(duck.Gone, Is.False);
            duck.Fall(3f);
            Assert.That(duck.Gone, Is.True);
        }

        [Test]
        public void One_still_in_the_air_lands_before_it_leaves()
        {
            duck.Fall(0.1f);
            duck.Leave();
            var landed = false;
            for (var i = 0; i < 100 && !duck.Gone; i++) landed |= duck.Fall(0.1f);
            Assert.That(landed, Is.True);
            Assert.That(duck.Gone, Is.True);
        }

        [Test]
        public void It_can_be_shot_until_it_lands_and_again_when_it_flies()
        {
            var body = made.GetComponent<Collider>();
            var target = made.GetComponent<DuckTarget>();
            duck.Fall(0.1f);
            Assert.That((body.enabled, target.Falling), Is.EqualTo((true, true)));
            duck.Fall(600f);
            Assert.That(body.enabled, Is.False);
            duck.Launch(2, new FlightPath(TestContent.Flight(), 2), 10f);
            Assert.That((body.enabled, target.Falling), Is.EqualTo((true, false)));
        }
    }
}
