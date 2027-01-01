using System;
using CouchDuck.Core.Ducks;
using CouchDuck.Game.Ducks;
using UnityEngine;

namespace CouchDuck.Editor.Balance
{
    /// <summary>A duck in the sky of the bot. What DuckView is in the game, without anything to see.</summary>
    public sealed class BotDuck
    {
        public readonly int Id;
        public readonly DuckDef Def;
        public readonly BotShape Shape;
        /// <summary>Where it is in a swarm. Null for a duck that flies its own way.</summary>
        public Func<(Vector3 at, Quaternion facing, float size)> Place;
        public bool Burning;
        /// <summary>It has a gun in its claws.</summary>
        public bool Robber;
        /// <summary>The gun that this egg was dropped at, or that this thief is after. Or -1.</summary>
        public int Target = -1;
        /// <summary>Where the last bullet got a crowd.</summary>
        public Vector3 HitAt;
        IRoute path;
        float speed, flown, frozenFor, slowTo;

        public Vector3 At { get; private set; }
        public Quaternion Facing { get; private set; }
        public float Size { get; private set; }
        public Vector3 Speed { get; private set; }
        public bool Gone => Place == null && flown >= path.Length;
        public Vector3 Hatch => World(Shape.Hatch);

        public BotDuck(int id, DuckDef def, BotShape shape, IRoute flight, float metresPerSecond)
        {
            (Id, Def, Shape, path, speed) = (id, def, shape, flight, metresPerSecond);
            Pose();
        }

        /// <param name="place">In the model of the duck.</param>
        public Vector3 World(Vector3 place) => At + Facing * place * Size;

        public void Move(float seconds)
        {
            if (Place == null) flown += speed * (frozenFor > 0f ? slowTo : 1f) * seconds;
            frozenFor -= seconds;
            var before = At;
            Pose();
            Speed = (At - before) / seconds;
        }

        void Pose()
        {
            if (Place != null)
            {
                (At, Facing, Size) = Place();
                return;
            }

            var pose = path.At(flown);
            (At, Facing, Size) = (pose.position, pose.rotation, path.SizeAt(flown));
        }

        public void Freeze(float seconds, float shareOfSpeed) => (frozenFor, slowTo) = (seconds, shareOfSpeed);
        public void Flee()
        {
            if (path is Swoop) GetAway();
            speed = Mathf.Max(speed, Def.flight.fleeSpeed);
        }

        /// <summary>A thief is done here, with a gun or without.</summary>
        public void GetAway() => (path, flown) = (new Getaway(Def.flight, Id, path.At(flown), path.SizeAt(flown)), 0f);

        /// <summary>Leaves the swarm, and goes its own way from where it is.</summary>
        public void FlyOff()
        {
            Place = null;
            (path, flown) = (new FlightPath(Def.flight, Id, At, grown: true), 0f);
        }
    }
}
