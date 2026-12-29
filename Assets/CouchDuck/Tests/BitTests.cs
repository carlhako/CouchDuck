using CouchDuck.Game.Ducks;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CouchDuck.Tests
{
    public class BitTests
    {
        GameObject made;
        Bit bit;

        [SetUp]
        public void SetUp()
        {
            made = new GameObject("Test bit", typeof(MeshFilter)) { hideFlags = HideFlags.HideAndDontSave };
            bit = made.AddComponent<Bit>();
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(made);

        void Throw(string part)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/CouchDuck/Models/bits.fbx");
            made.GetComponent<MeshFilter>().sharedMesh = model.transform.Find(part).GetComponent<MeshFilter>().sharedMesh;
            bit.Throw(new Vector3(0f, 8f, 15f), Quaternion.Euler(30f, 70f, 10f), new Vector3(2f, 3f, 1f), new Vector3(300f, 200f, 100f), 1.3f);
        }

        // Not sunk into the ground, and not floating above it.
        [TestCase("Beak")]
        [TestCase("Eye")]
        [TestCase("Meat")]
        [TestCase("Bone")]
        [TestCase("Wing")]
        [TestCase("Foot")]
        public void It_ends_up_lying_on_the_ground(string part)
        {
            Throw(part);
            for (var i = 0; i < 100; i++) bit.Fall(0.1f);
            var lowest = float.PositiveInfinity;
            foreach (var point in made.GetComponent<MeshFilter>().sharedMesh.vertices)
                lowest = Mathf.Min(lowest, made.transform.TransformPoint(point).y);
            Assert.That(lowest, Is.EqualTo(0f).Within(0.01f));
        }

        [Test]
        public void It_stays_there_until_told_to_leave()
        {
            Throw("Meat");
            for (var i = 0; i < 6000; i++) bit.Fall(0.1f);
            Assert.That(bit.Gone, Is.False);
            Assert.That(made.transform.localScale.x, Is.EqualTo(1.3f).Within(0.001f));

            bit.Leave();
            bit.Fall(1f);
            Assert.That(bit.Gone, Is.False);
            bit.Fall(3f);
            Assert.That(bit.Gone, Is.True);
        }

        [Test]
        public void One_still_in_the_air_lands_before_it_leaves()
        {
            Throw("Eye");
            bit.Fall(0.1f);
            bit.Leave();
            bit.Fall(3f);
            Assert.That(bit.Gone, Is.False);
            Assert.That(made.transform.position.y, Is.LessThan(0.3f));
        }
    }
}
