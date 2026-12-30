using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Weapons;
using CouchDuck.Game.Boot;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>When the special of a gun goes off, finds the ducks that are close enough and tells Core.</summary>
    public sealed class DuckSpecials : MonoBehaviour
    {
        [SerializeField] HuntRunner runner;
        [SerializeField] DuckFlock flock;

        EventBus events;

        /// <summary>Which special, where it started, and where the ducks are that it reaches, the nearest first.</summary>
        public event Action<SpecialDef, Vector3, IReadOnlyList<Vector3>> WentOff;

        public void Configure(HuntRunner huntRunner, DuckFlock duckFlock)
        {
            runner = huntRunner;
            flock = duckFlock;
        }

        void Start()
        {
            events = runner.Hunt.Events;
            events.Subscribe<SpecialWentOff>(OnWentOff);
        }

        void OnDestroy() => events?.Unsubscribe<SpecialWentOff>(OnWentOff);

        void OnWentOff(SpecialWentOff off)
        {
            var origin = flock.Find(off.Duck);
            if (origin == null) return;
            var special = runner.Content.Special(off.WeaponType);
            var from = origin.HitPlace;
            // Written down first, because a duck that gets hit leaves the sky at once.
            // One that burns already cannot catch fire again.
            var fire = special.kind == SpecialDef.Fire;
            var reached = Closest(flock.InReach.Where(d => d.Duck != off.Duck && !d.Thick && !(fire && d.Burning)).Select(d => (d.Duck, d.transform.position)), from, special.reach, special.ducks);
            // It is already falling, so Core no longer cares, but it should look the part.
            if (fire && origin.Crowd == null && !origin.Thick) origin.Burning = true;

            WentOff?.Invoke(special, from, reached.Select(d => d.at).ToList());
            foreach (var (duck, _) in reached) runner.Hunt.SpecialReached(off.Player, off.Weapon, duck);
        }

        /// <param name="most">0 for no limit.</param>
        public static List<(int duck, Vector3 at)> Closest(IEnumerable<(int duck, Vector3 at)> ducks, Vector3 from, float reach, int most)
        {
            var near = ducks.Where(d => Vector3.Distance(d.at, from) <= reach).OrderBy(d => Vector3.Distance(d.at, from));
            return (most > 0 ? near.Take(most) : near).ToList();
        }
    }
}
