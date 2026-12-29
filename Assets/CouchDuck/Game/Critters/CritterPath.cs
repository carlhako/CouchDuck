using System.Collections.Generic;
using CouchDuck.Core.Critters;
using CouchDuck.Core.Ducks;
using UnityEngine;

namespace CouchDuck.Game.Critters
{
    /// <summary>
    /// What one little animal does with its life: out of its hole, hop somewhere, sit and look around, hop on, and back into the ground.
    /// The same seed always gives the same life.
    /// </summary>
    public sealed class CritterPath
    {
        public readonly struct Moment
        {
            public readonly Vector3 Position;
            public readonly Quaternion Facing;
            /// <summary>From 0 to 1 during every hop. 0 when it sits still.</summary>
            public readonly float Hop;
            /// <summary>How far it sits up to look around, from 0 to 1.</summary>
            public readonly float SitsUp;
            public Moment(Vector3 position, Quaternion facing, float hop, float sitsUp) =>
                (Position, Facing, Hop, SitsUp) = (position, facing, hop, sitsUp);
        }

        struct Run
        {
            public Vector3 from, to;
            public float starts, seconds, rests;
            public int hops;
        }

        // Out of the ground and back in.
        const float DigSeconds = 0.35f, HoleDepth = 0.95f;
        const float TurnSeconds = 0.18f, SitUpSeconds = 0.3f;
        const int Tries = 40, StartTries = 600;

        readonly CritterDef def;
        readonly CritterGround ground;
        readonly List<Run> runs = new List<Run>();

        /// <summary>Seconds until it is gone.</summary>
        public float Length { get; }

        public CritterPath(CritterDef def, WildlifeDef wildlife, int seed, CritterGround ground)
        {
            this.def = def;
            this.ground = ground;
            var random = new System.Random(seed);
            float Between(float low, float high) => Mathf.Lerp(low, high, (float)random.NextDouble());
            float Pick(RangeDef range) => Between(range.min, range.max);

            // As many on every square metre, close by and far away. Otherwise most of them would be close.
            float Far(RangeDef range) => Mathf.Sqrt(Between(range.min * range.min, range.max * range.max));

            var place = Vector3.zero;
            for (var i = 0; i < StartTries; i++)
            {
                place = Quaternion.Euler(0f, Between(-wildlife.sideDegrees, wildlife.sideDegrees), 0f) * Vector3.forward * Far(wildlife.distance);
                if (ground.Clear(place, place)) break;
            }

            var time = DigSeconds;
            var count = Mathf.RoundToInt(Pick(def.runs));
            for (var i = 0; i < count; i++)
            {
                if (!Next(out var to)) break;
                var metres = Vector3.Distance(place, to);
                var run = new Run
                {
                    from = place, to = to, starts = time, seconds = metres / def.speed, rests = Pick(def.restSeconds),
                    hops = Mathf.Max(1, Mathf.RoundToInt(metres / def.hopMetres)),
                };
                runs.Add(run);
                time += run.seconds + run.rests;
                place = to;
            }

            // Nowhere to go. It has a look and leaves again.
            if (runs.Count == 0) runs.Add(new Run { from = place, to = place + Vector3.back * 0.01f, starts = time, seconds = 0.01f, rests = 1f, hops = 1 });
            var last = runs[runs.Count - 1];
            Length = last.starts + last.seconds + last.rests + DigSeconds;

            bool Next(out Vector3 to)
            {
                for (var i = 0; i < Tries; i++)
                {
                    to = place + Quaternion.Euler(0f, Between(0f, 360f), 0f) * Vector3.forward * Pick(def.runMetres);
                    var metres = to.magnitude;
                    if (metres < wildlife.distance.min || metres > wildlife.distance.max) continue;
                    if (Vector3.Angle(Vector3.forward, to) <= wildlife.sideDegrees && ground.Clear(place, to)) return true;
                }

                to = place;
                return false;
            }
        }

        public Moment At(float seconds)
        {
            var i = runs.Count - 1;
            while (i > 0 && runs[i].starts > seconds) i--;
            var run = runs[i];

            var ran = Mathf.Clamp01((seconds - run.starts) / run.seconds);
            var hop = ran < 1f ? ran * run.hops % 1f : 0f;
            var position = Vector3.Lerp(run.from, run.to, ran);
            position.y = ground.Height(position) + 4f * hop * (1f - hop) * def.hopHeight;
            // Its hole is under the first and the last place.
            position.y -= HoleDepth * Mathf.Clamp01(Mathf.Max(1f - seconds / DigSeconds, 1f - (Length - seconds) / DigSeconds));

            var facing = Way(run);
            if (i > 0) facing = Quaternion.Slerp(Way(runs[i - 1]), facing, (seconds - run.starts) / TurnSeconds);

            var sat = seconds - run.starts - run.seconds;
            var up = Mathf.SmoothStep(0f, 1f, Mathf.Min(sat, run.rests - sat) / SitUpSeconds);
            return new Moment(position, facing, hop, up);
        }

        static Quaternion Way(Run run) => Quaternion.LookRotation(run.to - run.from);
    }
}
