using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Weapons;
using CouchDuck.Game.World;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>Puts every duck Core sends up in the sky, flies it, and tells Core when one gets away.</summary>
    public sealed class DuckFlock : MonoBehaviour
    {
        [SerializeField] HuntRunner runner;
        [SerializeField] Lake lake;
        [SerializeField] DuckView[] templates;
        [SerializeField] Armoury armoury;

        readonly List<DuckView> flying = new List<DuckView>();
        // Shot down. They stay on the ground or in the water until the next level starts.
        readonly List<DuckView> dropped = new List<DuckView>();
        // Beaten bosses that will be back. They are still in the sky, but out of the game.
        readonly List<DuckView> retreating = new List<DuckView>();
        readonly List<DuckView> resting = new List<DuckView>();
        EventBus events;

        public DuckView[] Templates => templates;
        public IReadOnlyList<DuckView> Flying => flying;
        /// <summary>The ones that a special or an explosion can get to. Core has the last word.</summary>
        public IEnumerable<DuckView> InReach => flying.Where(view => !view.Follows && view.Crowd == null);
        public IReadOnlyList<DuckView> Retreating => retreating;
        /// <summary>Shot, and not on the ground yet.</summary>
        public IEnumerable<DuckView> Tumbling => dropped.Where(view => view.Tumbling);
        /// <summary>In the air or on the way down.</summary>
        public IEnumerable<DuckView> OnFire => flying.Concat(dropped).Where(view => view.Burning);
        public IEnumerable<DuckView> InIce => flying.Concat(dropped).Where(view => view.InIce);

        /// <summary>This duck has just come into the sky.</summary>
        public event Action<DuckView> Launched;
        /// <summary>This duck was blown up. It is switched off already, but still where it was hit.</summary>
        public event Action<DuckView> Popped;
        /// <summary>This duck was shot and starts to fall.</summary>
        public event Action<DuckView> Dropped;
        /// <summary>This dropped duck hit the ground, or fell in the water.</summary>
        public event Action<DuckView> Landed;
        /// <summary>The ice around this duck is gone: it melted, hit the ground, or was blown up with the duck.</summary>
        public event Action<DuckView> IceBroke;

        /// <param name="guns">What eggs are dropped at, and thieves are after.</param>
        public void Configure(HuntRunner huntRunner, Lake ground, Armoury guns, DuckView[] duckTemplates)
        {
            armoury = guns;
            runner = huntRunner;
            lake = ground;
            templates = duckTemplates;
        }

        void Start()
        {
            events = runner.Hunt.Events;
            events.Subscribe<DuckSpawned>(OnSpawned);
            events.Subscribe<DuckHit>(OnHit);
            events.Subscribe<DuckKilled>(OnKilled);
            events.Subscribe<DuckBlownUp>(OnBlownUp);
            events.Subscribe<BossDrivenOff>(OnDrivenOff);
            events.Subscribe<DuckEscaped>(OnEscaped);
            events.Subscribe<EggHatched>(OnHatched);
            events.Subscribe<WeaponSplatted>(OnSplatted);
            events.Subscribe<WeaponStolen>(OnStolen);
            events.Subscribe<TheftFailed>(OnTheftFailed);
            events.Subscribe<DucksFled>(OnFled);
            events.Subscribe<DuckIgnited>(OnIgnited);
            events.Subscribe<DuckFrozen>(OnFrozen);
            events.Subscribe<LevelStarted>(OnLevelStarted);
        }

        void OnDestroy()
        {
            if (events == null) return;
            events.Unsubscribe<DuckSpawned>(OnSpawned);
            events.Unsubscribe<DuckHit>(OnHit);
            events.Unsubscribe<DuckKilled>(OnKilled);
            events.Unsubscribe<DuckBlownUp>(OnBlownUp);
            events.Unsubscribe<BossDrivenOff>(OnDrivenOff);
            events.Unsubscribe<DuckEscaped>(OnEscaped);
            events.Unsubscribe<EggHatched>(OnHatched);
            events.Unsubscribe<WeaponSplatted>(OnSplatted);
            events.Unsubscribe<WeaponStolen>(OnStolen);
            events.Unsubscribe<TheftFailed>(OnTheftFailed);
            events.Unsubscribe<DucksFled>(OnFled);
            events.Unsubscribe<DuckIgnited>(OnIgnited);
            events.Unsubscribe<DuckFrozen>(OnFrozen);
            events.Unsubscribe<LevelStarted>(OnLevelStarted);
        }

        // Backwards, because a duck that is done leaves its list while we are going through it.
        void Update()
        {
            for (var i = flying.Count - 1; i >= 0; i--)
            {
                var view = flying[i];
                var wasInIce = view.InIce;
                var gotAway = view.Fly(Time.deltaTime);
                if (wasInIce && !view.InIce) IceBroke?.Invoke(view);
                if (gotAway) runner.Hunt.DuckGotAway(view.Duck);
            }

            for (var i = retreating.Count - 1; i >= 0; i--)
            {
                if (!retreating[i].Fly(Time.deltaTime)) continue;
                Rest(retreating[i]);
                retreating.RemoveAt(i);
            }

            foreach (var view in dropped)
            {
                if (!view.Fall(Time.deltaTime)) continue;
                // It is a marsh. Everything is wet.
                view.Burning = false;
                if (view.InIce)
                {
                    view.Thaw();
                    IceBroke?.Invoke(view);
                }

                runner.Hunt.DuckLanded(view.Duck);
                Landed?.Invoke(view);
            }
        }

        /// <summary>Also finds one that was just shot, right where it was hit. Null if it is long gone.</summary>
        public DuckView Find(int duck) => flying.Concat(dropped).Concat(retreating).Concat(resting).FirstOrDefault(view => view.Duck == duck);

        void OnIgnited(DuckIgnited ignited)
        {
            var view = Find(ignited.Duck);
            if (view != null) view.Burning = true;
        }

        void OnFrozen(DuckFrozen frozen)
        {
            var view = Find(frozen.Duck);
            if (view != null) view.Freeze(frozen.Seconds, frozen.SlowTo);
        }

        void OnSpawned(DuckSpawned spawned)
        {
            var mother = spawned.From >= 0 ? Find(spawned.From) : null;
            var view = Rested(spawned.DuckType);
            flying.Add(view);
            view.Leads = spawned.Leads;
            view.Launch(spawned.Duck, Route(spawned, mother != null ? mother.Hatch : (Vector3?)null), spawned.Speed);
            // You have to hear that it let go of something, or that it is after something.
            if (spawned.Target >= 0) view.Call();
            Launched?.Invoke(view);
        }

        IRoute Route(DuckSpawned spawned, Vector3? from)
        {
            var kind = runner.Content.Duck(spawned.DuckType);
            if (spawned.Target < 0) return new FlightPath(kind.flight, spawned.PathSeed, from);
            var gun = armoury.Find(spawned.Target);
            if (kind.splats) return new EggDrop(from.Value, () => gun.Middle);
            // To the slot, so it never comes for your hands.
            return new Swoop(new FlightPath(kind.flight, spawned.PathSeed, from).At(0f).position, () => gun.StealPlace);
        }

        void OnHit(DuckHit hit)
        {
            var view = hit.HealthLeft > 0 ? Find(hit.Duck) : null;
            if (view != null) view.Flinch();
        }

        void OnKilled(DuckKilled killed)
        {
            var view = LeaveSky(killed.Duck);
            if (view == null) return;
            if (killed.Burst)
            {
                Pop(view);
                return;
            }

            view.Drop(lake);
            dropped.Add(view);
            Dropped?.Invoke(view);
        }

        void OnBlownUp(DuckBlownUp blown)
        {
            var index = dropped.FindIndex(view => view.Duck == blown.Duck);
            if (index < 0) return;
            var view = dropped[index];
            dropped.RemoveAt(index);
            Pop(view);
        }

        void Pop(DuckView view)
        {
            Rest(view);
            Popped?.Invoke(view);
            if (view.InIce) IceBroke?.Invoke(view);
        }

        void OnDrivenOff(BossDrivenOff off)
        {
            var view = LeaveSky(off.Duck);
            if (view == null) return;
            view.Retreat(runner.Content.Duck(view.Type).flight.fleeSpeed);
            retreating.Add(view);
        }

        void OnEscaped(DuckEscaped escaped) => Leave(escaped.Duck);
        void OnHatched(EggHatched hatched) => Leave(hatched.Duck);
        void OnSplatted(WeaponSplatted splat) => Leave(splat.Duck);
        void OnStolen(WeaponStolen theft) => GetAway(Find(theft.Duck));

        void OnTheftFailed(TheftFailed theft)
        {
            var view = Find(theft.Duck);
            GetAway(view);
            // That makes it angry.
            view.Flinch();
        }

        void GetAway(DuckView view) => view.GetAway(runner.Content.Duck(view.Type).flight);

        void Leave(int duck)
        {
            var view = LeaveSky(duck);
            if (view != null) Rest(view);
        }

        void OnFled(DucksFled _)
        {
            foreach (var view in flying)
            {
                if (view.SwoopsIn) GetAway(view);
                view.Flee(runner.Content.Duck(view.Type).flight.fleeSpeed);
            }
        }

        // Until now you could admire the mess.
        void OnLevelStarted(LevelStarted _)
        {
            foreach (var view in dropped)
            {
                // The last ones can still be on their way down.
                if (view.Tumbling) runner.Hunt.DuckLanded(view.Duck);
                Rest(view);
            }

            foreach (var view in retreating) Rest(view);
            retreating.Clear();
            dropped.Clear();
        }

        DuckView LeaveSky(int duck)
        {
            var index = flying.FindIndex(view => view.Duck == duck);
            if (index < 0) return null;
            var view = flying[index];
            flying.RemoveAt(index);
            return view;
        }

        void Rest(DuckView view)
        {
            resting.Add(view);
            view.gameObject.SetActive(false);
        }

        DuckView Rested(string type)
        {
            var index = resting.FindIndex(view => view.Type == type);
            if (index < 0) return Instantiate(Array.Find(templates, t => t.Type == type), transform);
            var rested = resting[index];
            resting.RemoveAt(index);
            return rested;
        }
    }
}
