using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core.Ducks;
using CouchDuck.Game.Ducks;
using NUnit.Framework;
using UnityEngine;

namespace CouchDuck.Tests
{
    /// <summary>The birds of a swarm, with the real shapes: how they fill them, close up, fly apart, and get hit.</summary>
    public class CrowdTests
    {
        static readonly SwarmDef Real = TestContent.Real().Ducks.Single(duck => duck.IsSwarm).swarm;
        static readonly Vector3 Middle = new Vector3(0f, 10f, 25f);
        static readonly Crowd.Course Course = new Crowd.Course { Middle = Middle, Speed = Vector3.right, Size = 1f };

        static IEnumerable<string> Names => Real.shapes.Select(shape => shape.name);
        static SwarmShapeDef Def(string name) => Real.shapes.Single(shape => shape.name == name);
        static CrowdShape Shape(string name) => new CrowdShape(Def(name), Real.birds, Real.width);

        static Crowd Make()
        {
            var crowd = new Crowd(Names.Select(Shape).ToArray(), Real.birds, Real.leaders);
            crowd.Arrive(Course);
            return crowd;
        }

        /// <summary>The boss hangs still in these tests.</summary>
        static void Wait(Crowd crowd, float seconds)
        {
            for (var t = 0f; t < seconds; t += 1f / 45f) crowd.Step(Course, 1f / 45f);
        }

        static IEnumerable<Vector3> Places(Crowd crowd) => Enumerable.Range(0, crowd.Count).Select(i => crowd[i].At);

        /// <summary>What the file has at this place.</summary>
        static char Letter(SwarmShapeDef def, Vector3 place)
        {
            var letter = Real.width / def.rows[0].Length;
            return def.rows[(int)(def.rows.Length / 2f - place.y / letter / 2f)][(int)(place.x / letter + def.rows[0].Length / 2f)];
        }

        [TestCaseSource(nameof(Names))]
        public void Birds_are_where_the_file_has_birds_and_leaders_too(string name)
        {
            var shape = Shape(name);
            Assert.That(shape.Places.Select(place => Letter(Def(name), place)), Has.All.EqualTo(SwarmShapeDef.Bird));
            Assert.That(shape.Leaders.Select(place => Letter(Def(name), place)), Has.All.EqualTo(SwarmShapeDef.Leader));
            Assert.That(shape.Leaders, Has.Length.EqualTo(Real.leaders));
        }

        // Otherwise a flock that lost half its birds would be half a duck.
        [TestCaseSource(nameof(Names))]
        public void The_first_few_already_show_the_whole_shape(string name)
        {
            var places = Shape(name).Places;
            var few = places.Take(60).Select(place => (Vector2)place).ToArray();
            Assert.That(places.Max(place => few.Min(other => Vector2.Distance(other, place))), Is.LessThan(1.3f));
        }

        [TestCaseSource(nameof(Names))]
        public void They_fly_into_the_shape_from_wherever_they_are(string name)
        {
            var crowd = Make();
            crowd.Break();
            Wait(crowd, 3f);
            crowd.Form(name);
            Wait(crowd, 4f);
            var goals = Shape(name).Places.Select(place => Middle + place).ToArray();
            // The waves that run through them move them up to a metre, mostly away from you.
            Assert.That(Places(crowd).Average(at => goals.Min(goal => Vector3.Distance(goal, at))), Is.LessThan(0.6f));
        }

        [Test]
        public void It_loses_the_ones_closest_to_the_shot_and_closes_up_smaller()
        {
            var crowd = Make();
            Wait(crowd, 1f);
            float Wide() => Places(crowd).Max(at => at.x) - Places(crowd).Min(at => at.x);
            var before = Wide();
            var hit = crowd[7].At;
            var taken = new List<Crowd.Bird>();
            crowd.Take(hit, 150, taken);
            Assert.That((crowd.Count, taken.Count), Is.EqualTo((150, 150)));
            Assert.That(taken[0].At, Is.EqualTo(hit));
            Assert.That(taken.Max(bird => Vector3.Distance(bird.At, hit)), Is.LessThanOrEqualTo(Places(crowd).Min(at => Vector3.Distance(at, hit)) + 0.001f));
            Wait(crowd, 8f);
            Assert.That(Wide() / before, Is.EqualTo(Mathf.Sqrt(0.5f)).Within(0.1f));
        }

        [Test]
        public void Apart_they_are_all_over_the_place_but_never_far_from_the_middle()
        {
            var crowd = Make();
            Wait(crowd, 1f);
            crowd.Break();
            for (var i = 0; i < 20; i++)
            {
                Wait(crowd, 0.25f);
                foreach (var at in Places(crowd)) Assert.That(Vector3.Distance(at, Middle), Is.LessThan(Editor.CrowdBuilder.Reach));
            }

            Assert.That(Places(crowd).Max(at => at.z) - Places(crowd).Min(at => at.z), Is.GreaterThan(5f));
        }

        [Test]
        public void A_bullet_hits_the_first_bird_in_its_way()
        {
            var crowd = Make();
            Wait(crowd, 1f);
            var first = Places(crowd).OrderBy(at => at.z).First();
            Assert.That(crowd.Meets(new Ray(new Vector3(first.x, first.y, 0f), Vector3.forward), 0f, 100f, out var distance), Is.True);
            Assert.That(distance, Is.EqualTo(first.z).Within(0.01f));
            Assert.That(crowd.Meets(new Ray(new Vector3(first.x, first.y, 0f), Vector3.forward), 0f, 10f, out _), Is.False, "too far");
            Assert.That(crowd.Meets(new Ray(new Vector3(first.x, 30f, 0f), Vector3.forward), 0.2f, 100f, out _), Is.False);
        }

        [Test]
        public void Beaten_they_all_fly_away_from_the_couch_and_are_gone()
        {
            var crowd = Make();
            Wait(crowd, 1f);
            var before = Places(crowd).Average(at => at.z);
            crowd.Leave();
            Wait(crowd, 2f);
            Assert.That(Places(crowd).Average(at => at.z), Is.GreaterThan(before + 5f));
            Wait(crowd, 3f);
            Assert.That(crowd.Count, Is.Zero);
        }
    }
}
