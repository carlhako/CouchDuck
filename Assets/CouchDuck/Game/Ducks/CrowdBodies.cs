using System;
using System.Collections.Generic;
using CouchDuck.Game.World;
using UnityEngine;
using Random = UnityEngine.Random;

namespace CouchDuck.Game.Ducks
{
    /// <summary>The dead birds of a crowd. They fall like any other duck, and lie or float there until the next level starts.</summary>
    public sealed class CrowdBodies
    {
        // One that floats hardly moves, so it only has to be worked out in one of so many frames.
        const int Rarely = 6;
        const float LyingHeight = 0.1f;

        struct Body
        {
            public Tumble Fall;
            // Below 0 it was not its turn yet.
            public float Age;
            public Pose Pose;
        }

        readonly List<Body> bodies = new List<Body>();
        int frame;

        public int Count => bodies.Count;

        /// <summary>One hits the water, or the ground.</summary>
        public event Action<Vector3, bool> Landed;

        /// <param name="after">Seconds until it notices that it is dead.</param>
        public void Add(Lake lake, Vector3 at, Quaternion facing, Vector3 speed, float after)
        {
            var spin = new Vector3(Random.Range(300f, 600f), Random.Range(-120f, 120f), Random.Range(-200f, 200f));
            bodies.Add(new Body { Fall = Tumble.Onto(lake, at, facing, speed, spin, LyingHeight), Age = -after, Pose = new Pose(at, facing) });
        }

        public void Clear() => bodies.Clear();

        public void Step(float seconds)
        {
            frame++;
            for (var i = 0; i < bodies.Count; i++)
            {
                var body = bodies[i];
                var wasInAir = body.Age < body.Fall.LandsAfter;
                body.Age += seconds;
                if (body.Age < body.Fall.SettlesAfter || (frame + i) % Rarely == 0) body.Pose = body.Fall.At(Mathf.Max(0f, body.Age));
                bodies[i] = body;
                if (wasInAir && body.Age >= body.Fall.LandsAfter) Landed?.Invoke(body.Pose.position, body.Fall.InWater);
            }
        }

        public void Draw(CrowdDrawer drawer)
        {
            foreach (var body in bodies)
                drawer.Add(body.Pose.position, body.Pose.rotation, 1f, body.Age < body.Fall.LandsAfter ? 55f + 20f * Mathf.Sin(body.Age * 35f) : 8f);
        }
    }
}
