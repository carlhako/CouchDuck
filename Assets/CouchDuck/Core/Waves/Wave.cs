using System;
using System.Collections.Generic;
using CouchDuck.Core.Ducks;
using CouchDuck.Core.Economy;
using CouchDuck.Core.Weapons;

namespace CouchDuck.Core.Waves
{
    /// <summary>
    /// Sends ducks up on time and ends once every one of them is dead or gone.
    /// Once they flee, the ones still to come stay away.
    /// </summary>
    sealed class Wave
    {
        readonly WaveDef def;
        readonly Func<string, DuckDef> kinds;
        readonly LevelScore score;
        readonly EventBus events;
        readonly Func<int> nextDuckId;
        readonly Random random;
        readonly Dictionary<int, Duck> flying = new Dictionary<int, Duck>();
        readonly Fires fires = new Fires();
        readonly Blasts blasts = new Blasts();
        // On its way, and when it comes. Null if there is none, or once it is up.
        string bonus;
        readonly double bonusAt;
        double elapsed;
        int spawned;
        int killed;
        bool fled;

        public bool Over => (fled || spawned == def.count) && flying.Count == 0;

        /// <param name="kinds">Finds a duck in ducks.json.</param>
        /// <param name="bonus">The kind of a duck that comes on top of the others, or null.</param>
        public Wave(WaveDef def, string bonus, Func<string, DuckDef> kinds, int seed, LevelScore score, EventBus events, Func<int> nextDuckId)
        {
            this.def = def;
            this.kinds = kinds;
            this.score = score;
            this.events = events;
            this.nextDuckId = nextDuckId;
            random = new Random(seed);
            this.bonus = bonus;
            // Never after the last group, so nobody sits waiting for a surprise.
            if (bonus != null) bonusAt = random.NextDouble() * StartOf(def.count - 1);
        }

        /// <summary>The first group goes up on the first tick.</summary>
        public void Tick(double seconds, double now)
        {
            fires.Tick(now, (player, weapon, duck) =>
            {
                if (Hit(player, weapon, duck, weapon.Damage, now) && !flying.ContainsKey(duck)) GoOff(player, weapon, duck);
            });
            blasts.Tick(now, (player, weapon, duck, damage) => Hit(player, weapon, duck, damage, now, blownUp: true));
            elapsed += seconds;
            // Before the others, so the wave cannot be over while it is still on its way.
            if (bonus != null && !fled && bonusAt <= elapsed)
            {
                var kind = bonus;
                bonus = null;
                SendUp(kind, isBonus: true);
            }

            while (!fled && spawned < def.count && StartOf(spawned) <= elapsed)
            {
                spawned++;
                SendUp(def.KindOf(spawned), isBonus: false);
            }
        }

        // How many seconds into the wave this duck goes up. The first is 0.
        double StartOf(int duck) => duck / def.groupSize * (double)def.secondsBetweenGroups;

        void SendUp(string kind, bool isBonus)
        {
            var duck = new Duck(nextDuckId(), kinds(kind), isBonus);
            flying.Add(duck.Id, duck);
            events.Publish(new DuckSpawned(duck.Id, duck.Type, random.Next(), duck.Def.flight.speed * def.duckSpeed));
        }

        public void Flee()
        {
            if (fled) return;
            fled = true;
            events.Publish(new DucksFled());
        }

        /// <summary>A bullet or pellet. Sets off the special, if the gun has one.</summary>
        public bool Shoot(PlayerId player, Weapon weapon, int duckId, bool head, double now)
        {
            if (!Hit(player, weapon, duckId, weapon.Damage, now, head)) return false;
            if (weapon.Special == null) return true;
            if (weapon.Special.StartsOnTheDuck) Reach(player, weapon, duckId, now);
            GoOff(player, weapon, duckId);
            return true;
        }

        /// <summary>The special of this gun got to a duck.</summary>
        public bool Reach(PlayerId player, Weapon weapon, int duckId, double now)
        {
            if (weapon.Special == null || !flying.TryGetValue(duckId, out var duck)) return false;
            switch (weapon.Special.kind)
            {
                case SpecialDef.Fire:
                    if (!fires.Light(player, weapon, duckId, now)) return false;
                    events.Publish(new DuckIgnited(player, weapon.Id, duckId, duck.Type));
                    return true;
                case SpecialDef.Freeze:
                    events.Publish(new DuckFrozen(player, weapon.Id, duckId, duck.Type, weapon.Special.seconds, weapon.Special.slowTo));
                    return true;
                default:
                    return Hit(player, weapon, duckId, Math.Max(weapon.Damage, weapon.Special.damage), now);
            }
        }

        /// <summary>The explosion of a duck is on its way to another duck.</summary>
        public bool BlastReached(DuckExploded blast, Weapon weapon, int duckId, double now)
        {
            if (!flying.ContainsKey(duckId)) return false;
            var from = kinds(blast.DuckType);
            blasts.Add(blast.Player, weapon, duckId, from.blastDamage, now + from.blastSeconds);
            return true;
        }

        void GoOff(PlayerId player, Weapon weapon, int duck) =>
            events.Publish(new SpecialWentOff(player, weapon.Id, weapon.Type, duck));

        bool Hit(PlayerId player, Weapon weapon, int duckId, int damage, double now, bool head = false, bool blownUp = false)
        {
            if (!flying.TryGetValue(duckId, out var duck)) return false;
            var clang = head && duck.Def.hardHead;
            head &= !clang;
            duck.Hurt(damage);
            // Leave the air before anyone is told, so a listener cannot hit the same duck again.
            if (duck.Dead)
            {
                flying.Remove(duckId);
                fires.PutOut(duckId);
                if (!duck.Bonus) killed++;
            }

            events.Publish(new DuckHit(player, weapon.Id, duckId, duck.Type, duck.Health, head, clang));
            if (!duck.Dead) return true;
            var points = score.Kill(player, duck.Def.points, head, now, out var combo);
            events.Publish(new DuckKilled(player, weapon.Id, duckId, duck.Type, points, combo, weapon.Bursts || head || blownUp || duck.Def.Explodes, head, duck.Bonus));
            if (duck.Def.Explodes) events.Publish(new DuckExploded(player, weapon.Id, duckId, duck.Type, duck.Def.blastReach));
            return true;
        }

        public bool Escape(int duckId)
        {
            if (!flying.TryGetValue(duckId, out var duck)) return false;
            flying.Remove(duckId);
            fires.PutOut(duckId);
            events.Publish(new DuckEscaped(duckId, duck.Type));
            return true;
        }

        /// <summary>Call once, when it is over.</summary>
        public WaveEnded Finish() =>
            new WaveEnded(killed, def.count, def.passMark, killed == def.count ? score.Perfect() : 0);
    }
}
