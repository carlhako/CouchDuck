using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace CouchDuck.Game.Ducks
{
    /// <summary>
    /// Hundreds of birds that move as one: together in a shape, apart in a cloud, or each on its own way home.
    /// It only knows where they are. CrowdBoss tells it what to do, and CrowdDrawer draws them.
    /// </summary>
    public sealed class Crowd
    {
        public struct Bird
        {
            public Vector3 At, Speed;
            /// <summary>How far through a beat of its wings it is, and how many it makes per second.</summary>
            public float Beat, Beats;
            // In the shape. Smaller than Count, except for a moment after others were shot.
            internal int Place;
            // Where it goes while they are apart, and for how long.
            internal Vector3 Wander;
            internal float WanderFor;

            public Quaternion Facing(Vector3 course)
            {
                var way = Speed + course;
                return way.sqrMagnitude < 0.01f ? Quaternion.identity : Quaternion.LookRotation(way);
            }
        }

        /// <summary>Where the whole crowd is this frame.</summary>
        public struct Course
        {
            public Vector3 Middle, Speed;
            /// <summary>From 0 to 1, for when it comes out of the distance.</summary>
            public float Size;
        }

        enum Mood { Together, Apart, Leaving }

        /// <summary>For aiming at one of them, in metres.</summary>
        public const float BirdRadius = 0.28f;
        /// <summary>How far they spread out while they are apart: to the side, up and down, and to and from the couch.</summary>
        public static readonly Vector3 CloudSize = new Vector3(8.5f, 4.2f, 5f);
        const float TogetherSpeed = 12f, ApartSpeed = 9.5f, Eagerness = 3.2f, Agility = 5f, Burst = 12f;
        // A hole stays open this long, so you see what you did. Then the crowd closes up.
        const float HoleSeconds = 1.3f, ShrinkPerSecond = 0.12f;
        const float LeaveSeconds = 4f;
        const float LeaderCircle = 0.75f, LeaderTurns = 0.42f;

        readonly CrowdShape[] shapes;
        readonly Bird[] birds, leaders;
        CrowdShape shape;
        Mood mood;
        float clock, tight, closeIn, left;
        Course course;
        Quaternion facing = Quaternion.identity;

        public int Count { get; private set; }
        public Bird this[int i] => birds[i];
        public Course Now => course;
        /// <summary>Of one bird, from 0 to 1. Gets smaller when they fly off for good.</summary>
        public float BirdSize => mood == Mood.Leaving ? course.Size * Mathf.Clamp01(left / LeaveSeconds * 2f) : course.Size;
        public bool Apart => mood == Mood.Apart;

        public Crowd(CrowdShape[] shapes, int size, int leaderCount)
        {
            this.shapes = shapes;
            birds = new Bird[size];
            leaders = new Bird[leaderCount];
            shape = shapes[0];
        }

        /// <summary>All of them come up again.</summary>
        public void Arrive(Course start)
        {
            Count = birds.Length;
            (mood, course, tight, closeIn, clock) = (Mood.Together, start, 1f, 0f, 0f);
            Turn();
            for (var i = 0; i < Count; i++)
            {
                birds[i] = new Bird { Place = i, Beat = Random.value, Beats = Random.Range(3.6f, 5.2f), Speed = start.Speed };
                birds[i].At = Goal(ref birds[i]);
            }

            for (var i = 0; i < leaders.Length; i++) leaders[i].At = start.Middle;
        }

        public void Clear() => Count = 0;

        public void Form(string name)
        {
            shape = Array.Find(shapes, one => one.Name == name) ?? shape;
            mood = Mood.Together;
            CloseUp();
        }

        public void Break()
        {
            mood = Mood.Apart;
            for (var i = 0; i < Count; i++)
            {
                var away = birds[i].At - course.Middle;
                birds[i].Speed = course.Speed + (away.normalized + Random.insideUnitSphere) * Burst;
                birds[i].WanderFor = 0f;
            }
        }

        /// <summary>Every bird for itself, away from the couch. They are gone after a few seconds.</summary>
        public void Leave()
        {
            (mood, left) = (Mood.Leaving, LeaveSeconds);
            for (var i = 0; i < Count; i++)
                birds[i].Wander = facing * new Vector3(Random.Range(-1f, 1f), Random.Range(0.05f, 0.6f), Random.Range(0.2f, 1f)).normalized * Random.Range(9f, 17f);
        }

        /// <summary>Takes out the ones that are closest to this place. They are dead.</summary>
        public void Take(Vector3 near, int many, List<Bird> taken)
        {
            for (; many > 0 && Count > 0; many--)
            {
                var (best, closest) = (0, float.MaxValue);
                for (var i = 0; i < Count; i++)
                {
                    var far = (birds[i].At - near).sqrMagnitude;
                    if (far < closest) (best, closest) = (i, far);
                }

                taken.Add(birds[best]);
                birds[best] = birds[--Count];
            }

            closeIn = HoleSeconds;
        }

        /// <summary>The first bird this bullet gets to.</summary>
        /// <param name="help">Metres it may miss by.</param>
        public bool Meets(Ray aim, float help, float range, out float distance)
        {
            distance = range;
            var reach = (BirdRadius + help) * (BirdRadius + help);
            for (var i = 0; i < Count; i++)
            {
                var way = birds[i].At - aim.origin;
                var along = Vector3.Dot(way, aim.direction);
                if (along > 0f && along < distance && way.sqrMagnitude - along * along < reach) distance = along;
            }

            return distance < range;
        }

        /// <summary>For a leader: where it flies. There are as many as the shape has places for.</summary>
        public (Vector3 at, Quaternion facing, float size) Leader(int number) =>
            (leaders[number].At, leaders[number].Facing(course.Speed * 2f), course.Size);

        public void Step(Course next, float seconds)
        {
            course = next;
            clock += seconds;
            Turn();
            if (mood == Mood.Leaving && (left -= seconds) <= 0f) Count = 0;
            if (closeIn > 0f && (closeIn -= seconds) <= 0f) CloseUp();
            // The gaps stay as wide as they were, so with fewer birds everything gets smaller.
            tight = Mathf.MoveTowards(tight, closeIn > 0f ? tight : Mathf.Sqrt(Mathf.Max(1, Count) / (float)birds.Length), ShrinkPerSecond * seconds);

            for (var i = 0; i < Count; i++) Fly(ref birds[i], mood == Mood.Leaving ? birds[i].At + birds[i].Wander : Goal(ref birds[i]), seconds);
            for (var i = 0; i < leaders.Length; i++) Fly(ref leaders[i], LeaderGoal(i, seconds), seconds);
        }

        void Fly(ref Bird bird, Vector3 goal, float seconds)
        {
            var wanted = Vector3.ClampMagnitude((goal - bird.At) * Eagerness, mood == Mood.Together ? TogetherSpeed : mood == Mood.Apart ? ApartSpeed : float.MaxValue);
            if (mood == Mood.Leaving) wanted /= Eagerness;
            else wanted += course.Speed;
            bird.Speed = Vector3.Lerp(bird.Speed, wanted, 1f - Mathf.Exp(-Agility * seconds));
            bird.At += bird.Speed * seconds;
            // They work harder when they are in a hurry.
            bird.Beat += bird.Beats * (0.7f + 0.05f * bird.Speed.magnitude) * seconds;
            bird.WanderFor -= seconds;
        }

        Vector3 Goal(ref Bird bird)
        {
            if (mood == Mood.Apart) return course.Middle + Cloud(ref bird);
            var place = shape.Places[bird.Place] * tight;
            // Waves run through all of them together, and each one bobs a little on its own.
            place.y += 0.3f * Mathf.Sin(place.x * 0.6f - clock * 2.3f) + 0.08f * Mathf.Sin(bird.Beats * clock);
            place.z += 0.6f * Mathf.Sin(place.x * 0.45f + place.y * 0.4f - clock * 1.7f);
            return course.Middle + InTheWorld(place);
        }

        Vector3 LeaderGoal(int number, float seconds)
        {
            if (mood == Mood.Apart) return course.Middle + Cloud(ref leaders[number]);
            var angle = (clock * LeaderTurns + number / 3f) * 2f * Mathf.PI * (number % 2 == 0 ? 1f : -1f);
            return course.Middle + InTheWorld(shape.Leaders[number] * tight + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * LeaderCircle);
        }

        // Somewhere in the cloud, and soon somewhere else.
        Vector3 Cloud(ref Bird bird)
        {
            if (bird.WanderFor <= 0f)
            {
                bird.WanderFor = Random.Range(0.6f, 1.6f);
                bird.Wander = facing * Vector3.Scale(Random.insideUnitSphere, CloudSize) * Mathf.Max(tight, 0.5f);
            }

            return bird.Wander * course.Size;
        }

        Vector3 InTheWorld(Vector3 place)
        {
            if (shape.LooksAhead && Vector3.Dot(course.Speed, facing * Vector3.right) < 0f) place.x = -place.x;
            return facing * place * course.Size;
        }

        // The picture is flat, so it always faces the couch, which is in the middle of the world.
        void Turn()
        {
            var away = new Vector3(course.Middle.x, 0f, course.Middle.z);
            if (away.sqrMagnitude > 0.01f) facing = Quaternion.LookRotation(away);
        }

        // The ones with the last places go to the holes, so all the others can stay where they are.
        void CloseUp()
        {
            var full = new bool[Count];
            for (var i = 0; i < Count; i++)
                if (birds[i].Place < Count) full[birds[i].Place] = true;
            var free = 0;
            for (var i = 0; i < Count; i++)
            {
                if (birds[i].Place < Count) continue;
                while (full[free]) free++;
                birds[i].Place = free++;
            }
        }
    }
}
