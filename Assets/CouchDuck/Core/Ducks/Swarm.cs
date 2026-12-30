using System;
using System.Collections.Generic;
using CouchDuck.Core.Weapons;

namespace CouchDuck.Core.Ducks
{
    /// <summary>The state of a boss that is a swarm: which shape it has, who leads it, and whether it is apart right now.</summary>
    sealed class Swarm : IBossRules
    {
        readonly SwarmDef def;
        readonly int duck;
        readonly EventBus events;
        readonly Func<int> sendLeader;
        readonly HashSet<int> leaders = new HashSet<int>();
        int shape;
        bool apart;
        int lost;
        // When it takes its next shape, whether it is apart now or not.
        double formsAt;
        (int weapon, double at) lastShot = (-1, 0);

        /// <param name="duck">Its number.</param>
        /// <param name="firstShape">Any number, they take turns from there.</param>
        /// <param name="sendLeader">Sends one up and returns its number.</param>
        public Swarm(SwarmDef def, int duck, int firstShape, EventBus events, Func<int> sendLeader, double now)
        {
            this.def = def;
            this.duck = duck;
            this.events = events;
            this.sendLeader = sendLeader;
            shape = firstShape % def.shapes.Length;
            Form(now);
        }

        public bool IsLeader(int other) => leaders.Contains(other);

        // Only a real shot gets the swarm or one of its leaders. Otherwise a finished gun would never have to aim at a leader.
        public bool Shelters(int other, bool fromBlast) => other == duck || IsLeader(other);

        public void Tick(double now)
        {
            if (now < formsAt) return;
            shape = (shape + 1) % def.shapes.Length;
            Form(now);
        }

        void Form(double now)
        {
            apart = false;
            formsAt = now + def.shapeSeconds;
            events.Publish(new SwarmFormed(duck, def.shapes[shape].name));
            while (leaders.Count < def.leaders) leaders.Add(sendLeader());
        }

        /// <summary>One of its leaders is dead. If it is apart already, that changes nothing.</summary>
        public void LoseLeader(PlayerId player, int leader, double now)
        {
            leaders.Remove(leader);
            if (apart) return;
            apart = true;
            lost = 0;
            formsAt = now + def.breakSeconds;
            events.Publish(new SwarmBroke(player, duck, def.breakSeconds));
        }

        /// <summary>A duck flew away. If it was a leader, a new one comes with the next shape. Otherwise there might be nobody left to shoot.</summary>
        public void Forget(int other) => leaders.Remove(other);

        /// <summary>A bullet or pellet flies into it.</summary>
        /// <param name="special">False for the other pellets of the same shot, or eight explosions go off in the same crowd.</param>
        /// <returns>How many birds that costs. While it is together all pellets of one shot take one bird, the rest get out of the way.</returns>
        public int Shoot(PlayerId player, Weapon weapon, bool head, double now, out bool special)
        {
            special = lastShot != (weapon.Id, now);
            lastShot = (weapon.Id, now);
            if (!apart) return special ? 1 : 0;
            var loss = Math.Min(weapon.Stats.pellets > 1 ? def.pelletLoss : def.bulletLoss, def.breakLoss - lost);
            lost += loss;
            // That was enough. It closes up on the next tick, so whoever listens hears about these birds first.
            if (lost == def.breakLoss) formsAt = now;
            return loss;
        }
    }
}
