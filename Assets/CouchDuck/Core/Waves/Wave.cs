using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core.Ducks;
using CouchDuck.Core.Economy;
using CouchDuck.Core.Weapons;

namespace CouchDuck.Core.Waves
{
    /// <summary>
    /// Sends ducks up on time and ends once every one of them is dead or gone.
    /// Once they flee, the ones still to come stay away. With a boss only the boss counts, and nobody comes any more once it is gone.
    /// </summary>
    sealed class Wave
    {
        const int Nobody = -1;

        readonly WaveDef def;
        readonly Func<string, DuckDef> kinds;
        readonly LevelScore score;
        readonly EventBus events;
        readonly Func<int> nextDuckId;
        readonly Random random;
        readonly Dictionary<int, Duck> flying = new Dictionary<int, Duck>();
        readonly Fires fires = new Fires();
        readonly Blasts blasts = new Blasts();
        readonly Bombs bombs;
        readonly Thieves thieves;
        // On its way, and when it comes. Null if there is none, or once it is up.
        string bonus;
        readonly double bonusAt;
        readonly bool bossReturns;
        // Nobody until the first tick, and in a wave without one.
        int boss = Nobody;
        // Null if the boss has no rules of its own, or is not up yet.
        IBossRules bossRules;
        double elapsed;
        int spawned;
        int killed;
        bool fled;

        public bool Over => (NoMoreToCome || spawned == def.count) && flying.Count == 0;
        /// <summary>How many of them count.</summary>
        public int DuckCount => def.HasBoss ? 1 : def.count;
        public int PassMark => def.HasBoss ? 1 : def.passMark;
        bool NoMoreToCome => fled || (boss != Nobody && !flying.ContainsKey(boss));

        /// <param name="kinds">Finds a duck in ducks.json.</param>
        /// <param name="bonus">The kind of a duck that comes on top of the others, or null.</param>
        /// <param name="bossReturns">The boss gets driven off instead of killed.</param>
        public Wave(WaveDef def, string bonus, bool bossReturns, Func<string, DuckDef> kinds, int seed, LevelScore score, Bombs bombs, Thieves thieves, EventBus events, Func<int> nextDuckId)
        {
            this.bombs = bombs;
            this.thieves = thieves;
            this.def = def;
            this.bossReturns = bossReturns;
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
            if (def.HasBoss && boss == Nobody && !fled) SendUpBoss(now);
            // One that flees has no time for shapes or songs.
            if (RulesApply && !fled) bossRules.Tick(now);
            if (!NoMoreToCome) HatchEggs();
            if (!NoMoreToCome) DropEggs();
            // Before the others, so the wave cannot be over while it is still on its way.
            if (bonus != null && !fled && bonusAt <= elapsed)
            {
                var kind = bonus;
                bonus = null;
                SendUp(kind, Nobody, counts: false, isBonus: true);
            }

            while (!NoMoreToCome && spawned < def.count && StartOf(spawned) <= elapsed)
            {
                spawned++;
                SendUp(def.KindOf(spawned), boss, counts: boss == Nobody);
            }
        }

        // How many seconds into the wave this duck goes up. The first is 0, or one gap later if a boss has to bring it.
        double StartOf(int duck) => (duck / def.groupSize + (def.HasBoss ? 1 : 0)) * (double)def.secondsBetweenGroups;

        bool RulesApply => bossRules != null && flying.ContainsKey(boss);
        Swarm Swarm => RulesApply ? bossRules as Swarm : null;

        void SendUpBoss(double now)
        {
            boss = SendUp(def.boss, Nobody, counts: true);
            var kind = flying[boss].Def;
            if (kind.IsSwarm) bossRules = new Swarm(kind.swarm, boss, random.Next(kind.swarm.shapes.Length), events, () => SendUp(kind.swarm.leader, boss, counts: false, leads: true), now);
            if (kind.Honks) bossRules = new Honker(kind.honk, boss, kind.id, events, now);
        }

        void HatchEggs()
        {
            foreach (var egg in flying.Values.Where(duck => duck.Def.IsEgg && elapsed >= duck.UpSince + duck.Def.hatch.seconds).ToList())
            {
                Remove(egg.Id);
                events.Publish(new EggHatched(egg.Id, egg.Type));
                // The egg is the one you should have shot, so these never count.
                for (var i = 0; i < egg.Def.hatch.ducks; i++) SendUp(egg.Def.hatch.duck, egg.Id, counts: false);
            }
        }

        void DropEggs()
        {
            foreach (var duck in flying.Values.Where(duck => duck.DropsEgg(elapsed)).ToList()) SendUp(duck.Def.drop.duck, duck.Id, counts: false);
        }

        /// <param name="from">The boss or the egg it comes out of, or the duck that drops it.</param>
        /// <param name="counts">For the pass mark.</param>
        /// <returns>Its number.</returns>
        int SendUp(string kind, int from, bool counts, bool isBonus = false, bool leads = false)
        {
            var duck = new Duck(nextDuckId(), kinds(kind), isBonus, counts, elapsed);
            flying.Add(duck.Id, duck);
            var path = random.Next();
            var target = duck.Def.splats ? bombs.Aim(duck.Id, random) : duck.Def.steals ? thieves.Aim(duck.Id, random) : Nobody;
            events.Publish(new DuckSpawned(duck.Id, duck.Type, path, duck.Def.flight.speed * def.duckSpeed, from, leads, target));
            return duck.Id;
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
            if (RulesApply && duckId == boss)
            {
                var loss = bossRules.Shoot(player, weapon, head, now, out var special);
                if (loss > 0) Hit(player, weapon, duckId, loss, now);
                if (special && weapon.Special != null) GoOff(player, weapon, duckId);
                return true;
            }

            if (flying.TryGetValue(duckId, out var duck) && duck.Def.HasNoHead) head = false;
            if (duck != null && duck.Def.airship)
            {
                if (!head)
                {
                    events.Publish(new ShotBounced(player, weapon.Id, duckId, duck.Type));
                    return true;
                }

                head = false;
            }

            if (!Hit(player, weapon, duckId, weapon.Damage, now, head)) return false;
            if (weapon.Special == null) return true;
            if (weapon.Special.StartsOnTheDuck) Reach(player, weapon, duckId, now);
            GoOff(player, weapon, duckId);
            return true;
        }

        /// <summary>The special of this gun got to a duck.</summary>
        public bool Reach(PlayerId player, Weapon weapon, int duckId, double now)
        {
            if (weapon.Special == null || Sheltered(duckId, fromBlast: false) || !flying.TryGetValue(duckId, out var duck)) return false;
            switch (weapon.Special.kind)
            {
                case SpecialDef.Fire:
                    if (!fires.Light(player, weapon, duckId, now)) return false;
                    events.Publish(new DuckIgnited(player, weapon.Id, duckId, duck.Type));
                    return true;
                case SpecialDef.Freeze:
                    duck.HoldEggs(elapsed + weapon.Special.seconds);
                    events.Publish(new DuckFrozen(player, weapon.Id, duckId, duck.Type, weapon.Special.seconds, weapon.Special.slowTo));
                    return true;
                default:
                    return Hit(player, weapon, duckId, Math.Max(weapon.Damage, weapon.Special.damage), now);
            }
        }

        /// <summary>The explosion of a duck is on its way to another duck.</summary>
        public bool BlastReached(DuckExploded blast, Weapon weapon, int duckId, double now)
        {
            if (Sheltered(duckId, fromBlast: true) || !flying.ContainsKey(duckId)) return false;
            var from = kinds(blast.DuckType);
            blasts.Add(blast.Player, weapon, duckId, from.blastDamage, now + from.blastSeconds);
            return true;
        }

        bool Sheltered(int duck, bool fromBlast) => RulesApply && bossRules.Shelters(duck, fromBlast);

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
                Remove(duckId);
                bombs.Forget(duckId);
                if (duck.Counts) killed++;
            }

            events.Publish(new DuckHit(player, weapon.Id, duckId, duck.Type, duck.Health, head, clang));
            if (!duck.Dead) return true;
            var points = score.Kill(player, duck.Def.points, head, now, out var combo);
            if (duckId == boss && bossReturns)
            {
                events.Publish(new BossDrivenOff(player, weapon.Id, duckId, duck.Type, points, combo));
                return true;
            }

            var burst = !duck.Def.StaysWhole && (weapon.Bursts || head || blownUp || duck.Def.Explodes || duck.Def.IsSwarm || duck.Def.splats);
            events.Publish(new DuckKilled(player, weapon.Id, weapon.Type, duckId, duck.Type, points, combo, burst, head, duck.Bonus, duck.Counts));
            if (duck.Def.steals) thieves.Kill(duckId);
            if (duck.Def.Explodes) events.Publish(new DuckExploded(player, weapon.Id, duckId, duck.Type, duck.Def.blastReach));
            if (Swarm?.IsLeader(duckId) == true) Swarm.LoseLeader(player, duckId, now);
            return true;
        }

        /// <summary>It reached the end of its flight. For an egg that somebody dropped that is a gun, and for a thief too at first.</summary>
        public bool Escape(int duckId)
        {
            if (!flying.TryGetValue(duckId, out var duck)) return false;
            // Once they flee, nobody stops for a gun.
            if (!fled && thieves.Arrive(duckId, duck.Type)) return true;
            Remove(duckId);
            thieves.Forget(duckId);
            if (duck.Def.splats)
            {
                bombs.Splat(duckId, duck.Type);
                return true;
            }

            Swarm?.Forget(duckId);
            events.Publish(new DuckEscaped(duckId, duck.Type));
            return true;
        }

        void Remove(int duck)
        {
            flying.Remove(duck);
            fires.PutOut(duck);
        }

        /// <summary>Call once, when it is over.</summary>
        public WaveEnded Finish() =>
            new WaveEnded(killed, DuckCount, PassMark, !def.HasBoss && killed == def.count ? score.Perfect() : 0, def.HasBoss ? def.boss : null);
    }
}
