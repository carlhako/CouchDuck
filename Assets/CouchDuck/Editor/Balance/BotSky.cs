using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Weapons;
using CouchDuck.Game.Ducks;
using UnityEngine;

namespace CouchDuck.Editor.Balance
{
    /// <summary>
    /// Flies the ducks of one level and tells Core what a special or an explosion reaches. Does the work of DuckFlock, DuckSpecials, Explosions
    /// and CrowdBoss without the scene. Change it together with them. Make a new one, with a new Hunt, for every level.
    /// </summary>
    public sealed class BotSky
    {
        // In the hands of somebody who aims.
        static readonly Vector3 Guns = new Vector3(0f, 1f, 0.5f);
        // On the couch, between the armrest and the holsters.
        static readonly Vector3 Slot = new Vector3(0.4f, 0.9f, 0.3f);

        readonly Hunt hunt;
        readonly GameContent content;
        readonly Dictionary<string, BotShape> shapes;
        readonly List<BotDuck> flying = new List<BotDuck>();
        // Also the dead ones, because an explosion starts where a duck was.
        readonly Dictionary<int, BotDuck> known = new Dictionary<int, BotDuck>();
        LeaderPlaces places;

        public IReadOnlyList<BotDuck> Flying => flying;
        /// <summary>The birds around a boss that is a swarm, and that boss. Null without one.</summary>
        public Crowd Crowd { get; private set; }
        public BotDuck CrowdBoss { get; private set; }
        /// <summary>What the beak of a boss that honks is doing.</summary>
        public HonkPhase Honk { get; private set; }

        public BotSky(Hunt hunt, GameContent content, Dictionary<string, BotShape> shapes)
        {
            (this.hunt, this.content, this.shapes) = (hunt, content, shapes);
            var events = hunt.Events;
            events.Subscribe<DuckSpawned>(OnSpawned);
            events.Subscribe<DuckKilled>(killed => Leave(killed.Duck));
            events.Subscribe<DuckEscaped>(escaped => Leave(escaped.Duck));
            events.Subscribe<EggHatched>(hatched => Leave(hatched.Duck));
            events.Subscribe<WeaponSplatted>(splat => Leave(splat.Duck));
            events.Subscribe<WeaponStolen>(theft =>
            {
                known[theft.Duck].Robber = true;
                known[theft.Duck].GetAway();
            });
            events.Subscribe<TheftFailed>(theft => known[theft.Duck].GetAway());
            events.Subscribe<BossDrivenOff>(off => Leave(off.Duck));
            events.Subscribe<DucksFled>(_ => flying.ForEach(duck => duck.Flee()));
            events.Subscribe<DuckFrozen>(frozen => known[frozen.Duck].Freeze(frozen.Seconds, frozen.SlowTo));
            events.Subscribe<DuckIgnited>(ignited => known[ignited.Duck].Burning = true);
            events.Subscribe<SpecialWentOff>(OnWentOff);
            events.Subscribe<DuckExploded>(OnExploded);
            events.Subscribe<BossHonk>(honk => Honk = honk.Phase);
            events.Subscribe<SwarmFormed>(formed => Crowd.Form(formed.Shape));
            events.Subscribe<SwarmBroke>(_ => Crowd.Break());
            events.Subscribe<DuckHit>(OnHit);
        }

        public void Move(float seconds)
        {
            foreach (var duck in flying.ToList())
            {
                duck.Move(seconds);
                if (duck.Gone) hunt.DuckGotAway(duck.Id);
            }

            if (CrowdBoss != null) Crowd.Step(Course(), seconds);
        }

        void OnSpawned(DuckSpawned spawned)
        {
            var def = content.Duck(spawned.DuckType);
            var from = spawned.From >= 0 ? known[spawned.From].Hatch : (Vector3?)null;
            IRoute route = null;
            if (!def.splats) route = new FlightPath(def.flight, spawned.PathSeed, from);
            if (spawned.Target >= 0) route = def.splats ? (IRoute)new EggDrop(from.Value, () => Guns) : new Swoop(route.At(0f).position, () => Slot);
            var duck = new BotDuck(spawned.Duck, def, shapes[def.id], route, spawned.Speed) { Target = spawned.Target };
            flying.Add(duck);
            known.Add(duck.Id, duck);
            if (def.IsSwarm)
            {
                var swarm = def.swarm;
                CrowdBoss = duck;
                Crowd = new Crowd(swarm.shapes.Select(shape => new CrowdShape(shape, swarm.birds, swarm.width)).ToArray(), swarm.birds, swarm.leaders);
                places = new LeaderPlaces(swarm.leaders);
                Crowd.Arrive(Course());
            }
            else if (spawned.Leads && CrowdBoss != null)
            {
                var place = places.Take(duck.Id);
                var crowd = Crowd;
                if (place >= 0) duck.Place = () => crowd.Leader(place);
            }
        }

        void Leave(int number)
        {
            flying.RemoveAll(duck => duck.Id == number);
            places?.Free(number);
            if (CrowdBoss?.Id != number) return;
            // Nothing left to lead, so they fly like any other duck.
            foreach (var duck in flying.Where(duck => duck.Place != null)) duck.FlyOff();
            CrowdBoss = null;
        }

        void OnHit(DuckHit hit)
        {
            if (CrowdBoss?.Id != hit.Duck) return;
            var def = CrowdBoss.Def;
            Crowd.Take(CrowdBoss.HitAt, Crowd.Count - (def.swarm.birds - def.health + hit.HealthLeft), new List<Crowd.Bird>());
        }

        Crowd.Course Course() => new Crowd.Course { Middle = CrowdBoss.At, Speed = CrowdBoss.Speed, Size = CrowdBoss.Size };

        IEnumerable<BotDuck> InReach => flying.Where(duck => duck.Place == null && !duck.Def.IsSwarm);

        void OnWentOff(SpecialWentOff off)
        {
            var origin = known[off.Duck];
            var special = content.Special(off.WeaponType);
            var fire = special.kind == SpecialDef.Fire;
            var from = origin.Def.IsSwarm ? origin.HitAt : origin.At;
            var reached = DuckSpecials.Closest(InReach.Where(d => d != origin && !d.Shape.Thick && !(fire && d.Burning)).Select(d => (d.Id, d.At)), from, special.reach, special.ducks);
            foreach (var (duck, _) in reached) hunt.SpecialReached(off.Player, off.Weapon, duck);
        }

        void OnExploded(DuckExploded exploded)
        {
            foreach (var (duck, _) in DuckSpecials.Closest(InReach.Select(d => (d.Id, d.At)), known[exploded.Duck].At, exploded.Reach, 0))
                hunt.BlastReached(exploded, duck);
        }
    }
}
