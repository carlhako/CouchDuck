using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Weapons;
using UnityEngine;

namespace CouchDuck.Editor.Balance
{
    /// <summary>Somebody on the couch: picks a duck, needs a moment to aim, misses now and then, reloads, and takes the next gun when one is empty.</summary>
    public sealed class BotPlayer
    {
        const float SmallestSize = 0.6f;

        readonly Hunt hunt;
        readonly GameContent content;
        readonly BotSky sky;
        readonly BotSkill skill;
        readonly System.Random random;
        // Guns of one kind are used together, one in each hand.
        readonly List<Weapon[]> grips;
        int grip, target = -1;
        float busy, mood = 1f;
        Vector3 aim = Vector3.forward;

        /// <param name="guns">All that are on the couch.</param>
        /// <param name="first">0 starts every wave with its favourite kind of gun, 1 with the second one, and so on.</param>
        public BotPlayer(Hunt hunt, GameContent content, BotSky sky, BotSkill skill, IEnumerable<Weapon> guns, int first, int seed)
        {
            (this.hunt, this.content, this.sky, this.skill, random) = (hunt, content, sky, skill, new System.Random(seed));
            grips = guns.GroupBy(gun => gun.Type).OrderBy(kind => System.Array.IndexOf(skill.Favourites, kind.Key)).Select(kind => kind.ToArray()).ToList();
            first %= grips.Count;
            Take(first);
            hunt.Events.Subscribe<WaveStarted>(_ =>
            {
                Take(first);
                busy = 0f;
                mood = 1f + skill.Moods * (2f * Next - 1f);
            });
        }

        float Next => (float)random.NextDouble();
        // Without one that a thief has.
        Weapon[] Hands => grips[grip].Where(gun => !gun.Away).ToArray();

        // The others wait on the couch, where a thief can get them.
        void Take(int next)
        {
            foreach (var gun in grips[grip].Where(gun => gun.InHand)) hunt.PutAway(gun.Id);
            grip = next;
            foreach (var gun in Hands) hunt.PickUp(PlayerId.First, gun.Id);
        }

        public void Play(float seconds)
        {
            busy -= seconds;
            if (busy > 0f || !hunt.InWave) return;
            var stuck = Hands.FirstOrDefault(gun => gun.Jammed);
            if (stuck != null)
            {
                hunt.Shake(PlayerId.First, stuck.Id);
                busy = skill.ShakeSeconds;
                return;
            }

            var (duck, at, shoot) = Choose();
            if (duck == null || NoLoadLeft())
            {
                Reload();
                return;
            }

            var way = (at - BotGun.Eye).normalized;
            if (duck.Id != target)
            {
                busy = skill.ReactionSeconds + skill.SettleSeconds + Vector3.Angle(aim, way) / skill.TurnDegreesPerSecond;
                (target, aim) = (duck.Id, way);
                return;
            }

            aim = way;
            if (shoot) Shoot(duck, way);
        }

        bool NoLoadLeft() => Hands.All(gun => gun.Loaded == 0);

        void Shoot(BotDuck duck, Vector3 way)
        {
            var gun = Hands.OrderByDescending(one => one.Loaded).First();
            var across = Vector3.ProjectOnPlane(duck.Speed, way).magnitude / Vector3.Distance(duck.At, BotGun.Eye) * Mathf.Rad2Deg;
            var off = mood * (skill.WobbleDegrees + skill.BehindSeconds * across);
            var aimed = Quaternion.LookRotation(way) * Quaternion.Euler(off * Bell(), off * Bell(), 0f);
            BotGun.Fire(hunt, content, sky, gun, aimed, 360f * Next);
            busy = gun.Stats.automatic ? 1f / gun.Stats.shotsPerSecond : Mathf.Max(1f / gun.Stats.shotsPerSecond, Hands.Length > 1 ? skill.TwoGunsSeconds : skill.ShotSeconds);
            if (hunt.Pump(PlayerId.First, gun.Id)) busy = skill.PumpSeconds;
        }

        // How far off a shot is, mostly a little and now and then a lot. On average 1 either way.
        float Bell() => Mathf.Sqrt(-2f * Mathf.Log(1f - Next)) * Mathf.Cos(2f * Mathf.PI * Next);

        void Reload()
        {
            var loaded = false;
            foreach (var gun in Hands)
                if (gun.Loaded < gun.Magazine && gun.Reserve > 0) loaded |= hunt.Reload(PlayerId.First, gun.Id);
            if (loaded) busy = skill.ReloadSeconds;
            if (loaded || !NoLoadLeft()) return;
            var other = grips.FindIndex(guns => guns.Any(gun => !gun.Spent && !gun.Away));
            if (other < 0) return;
            Take(other);
            busy = skill.SwapSeconds;
        }

        /// <summary>The best thing to aim at right now, the exact place, and whether to shoot at it yet.</summary>
        (BotDuck duck, Vector3 at, bool shoot) Choose()
        {
            // The duck from before stays the best one, unless something much better comes along.
            var best = (duck: (BotDuck)null, at: Vector3.zero, shoot: false);
            var least = float.MaxValue;
            var boss = sky.Flying.FirstOrDefault(duck => duck.Def.airship || duck.Def.IsSwarm || duck.Def.Honks);
            foreach (var duck in sky.Flying)
            {
                if (duck.Size < SmallestSize) continue;
                var (at, shoot, worth) = duck == boss ? AimAtBoss(duck) : (duck.World((duck.Shape.Tail + duck.Shape.Nose) / 2f), true, Worth(duck, boss));
                var away = Vector3.Distance(at, BotGun.Eye);
                if (worth <= -100f || (duck != boss && duck.Place == null && away > skill.FarthestShot)) continue;
                var cost = Vector3.Angle(aim, at - BotGun.Eye) / skill.TurnDegreesPerSecond + away * 0.03f - worth - (duck.Id == target ? 0.5f : 0f);
                if (cost < least) (least, best) = (cost, (duck, at, shoot));
            }

            return best;
        }

        // In the same measure as the seconds it takes to get there. -100 is not worth a bullet.
        float Worth(BotDuck duck, BotDuck boss)
        {
            // Nobody else but them can break up the swarm.
            if (duck.Place != null) return sky.Crowd.Apart ? 0f : 6f;
            if (duck.Def.IsEgg) return boss != null && Vector3.Distance(duck.At, boss.At) < duck.Def.blastReach ? 4f : 1f;
            // An egg for a gun on the couch can wait until that gun is needed.
            if (duck.Def.splats) return Hands.Any(gun => gun.Id == duck.Target) ? 1f : -100f;
            // It has something of yours, or will have soon.
            if (duck.Def.steals) return duck.Robber ? 1.5f : duck.Target >= 0 ? 0.5f : 0f;
            // The others pay, but only the boss counts.
            if (boss != null && AmmoLeft() < 0.5f) return -100f;
            return duck.Def.points >= 100 ? 1f : duck.Def.Explodes ? 0.3f : 0f;
        }

        (Vector3 at, bool shoot, float worth) AimAtBoss(BotDuck boss)
        {
            if (boss.Def.IsSwarm)
            {
                if (!sky.Crowd.Apart || sky.Crowd.Count == 0) return (boss.At, false, -100f);
                // Any bird will do, so the one closest to where the gun points already.
                var bird = Enumerable.Range(0, sky.Crowd.Count).Select(i => sky.Crowd[i].At).OrderBy(at => Vector3.Angle(aim, at - BotGun.Eye)).First();
                return (bird, true, 6f);
            }

            if (boss.Def.Honks) return (boss.World(boss.Shape.Head), sky.Honk == HonkPhase.Honk, sky.Honk == HonkPhase.Quiet ? -100f : 8f);
            var look = boss.At - BotGun.Eye;
            var targets = boss.Shape.Targets.Where(target => BotGun.FacesYou(boss, target, look)).Select(target => boss.World(target)).ToList();
            return targets.Count == 0 ? (boss.At, false, -100f) : (targets.OrderBy(at => Vector3.Angle(aim, at - BotGun.Eye)).First(), true, 5f);
        }

        // Without what is loaded in a twin, which only counts as spare while nobody holds it.
        static int Spare(Weapon[] kind) => kind[0].Reserve - kind.Skip(1).Where(twin => !twin.InHand && !twin.Away).Sum(twin => twin.Loaded);

        float AmmoLeft()
        {
            var guns = grips.Select(kind => ((float)(kind.Sum(gun => gun.Loaded) + Spare(kind)), (float)kind.Length * kind[0].Stats.ammoPerWave)).ToList();
            return guns.Sum(gun => gun.Item1) / guns.Sum(gun => gun.Item2);
        }
    }
}
