using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core;
using CouchDuck.Game.Boot;
using CouchDuck.Game.World;
using UnityEngine;

namespace CouchDuck.Game.Critters
{
    /// <summary>Puts every little animal Core sends out on the land, lets it run, and tells Core when it has left.</summary>
    public sealed class CritterPack : MonoBehaviour
    {
        // They come all the time, also when no level ever starts, so the oldest dead ones have to make room.
        const int MostLying = 12;

        [SerializeField] HuntRunner runner;
        [SerializeField] Lake lake;
        [SerializeField] CritterView[] templates;
        [SerializeField] Vector3[] obstacles;

        readonly List<CritterView> running = new List<CritterView>();
        // Shot, the oldest first. They stay until the next level starts.
        readonly List<CritterView> lying = new List<CritterView>();
        readonly List<CritterView> resting = new List<CritterView>();
        CritterGround ground;
        EventBus events;

        public CritterView[] Templates => templates;
        public Vector3[] Obstacles => obstacles;
        public IReadOnlyList<CritterView> Running => running;

        /// <summary>This one was shot and just hit the ground, or fell in the water.</summary>
        public event Action<CritterView> Landed;

        /// <param name="inTheWay">See CritterGround.</param>
        public void Configure(HuntRunner huntRunner, Lake land, CritterView[] critterTemplates, Vector3[] inTheWay)
        {
            runner = huntRunner;
            lake = land;
            templates = critterTemplates;
            obstacles = inTheWay;
        }

        void Start()
        {
            ground = new CritterGround(lake, obstacles);
            events = runner.Hunt.Events;
            events.Subscribe<CritterSpawned>(OnSpawned);
            events.Subscribe<CritterKilled>(OnKilled);
            events.Subscribe<LevelStarted>(OnLevelStarted);
        }

        void OnDestroy()
        {
            if (events == null) return;
            events.Unsubscribe<CritterSpawned>(OnSpawned);
            events.Unsubscribe<CritterKilled>(OnKilled);
            events.Unsubscribe<LevelStarted>(OnLevelStarted);
        }

        void Update()
        {
            for (var i = running.Count - 1; i >= 0; i--)
            {
                var view = running[i];
                if (!view.Run(Time.deltaTime)) continue;
                running.RemoveAt(i);
                Rest(view);
                runner.Hunt.CritterLeft(view.Critter);
            }

            foreach (var view in lying)
                if (view.Fall(Time.deltaTime)) Landed?.Invoke(view);
        }

        /// <summary>Also finds one that was just shot, right where it was hit. Null if it is long gone.</summary>
        public CritterView Find(int critter) => running.Concat(lying).Concat(resting).FirstOrDefault(view => view.Critter == critter);

        void OnSpawned(CritterSpawned spawned)
        {
            var view = Rested(spawned.CritterType);
            running.Add(view);
            var def = runner.Content.Critter(spawned.CritterType);
            view.Launch(spawned.Critter, def.size, new CritterPath(def, runner.Content.Wildlife, spawned.PathSeed, ground));
        }

        void OnKilled(CritterKilled killed)
        {
            var index = running.FindIndex(view => view.Critter == killed.Critter);
            if (index < 0) return;
            var view = running[index];
            running.RemoveAt(index);
            if (killed.Burst)
            {
                Rest(view);
                return;
            }

            view.Drop(lake);
            lying.Add(view);
            if (lying.Count <= MostLying) return;
            Rest(lying[0]);
            lying.RemoveAt(0);
        }

        void OnLevelStarted(LevelStarted _)
        {
            foreach (var view in lying) Rest(view);
            lying.Clear();
        }

        void Rest(CritterView view)
        {
            resting.Add(view);
            view.gameObject.SetActive(false);
        }

        CritterView Rested(string type)
        {
            var index = resting.FindIndex(view => view.Type == type);
            if (index < 0) return Instantiate(Array.Find(templates, t => t.Type == type), transform);
            var rested = resting[index];
            resting.RemoveAt(index);
            return rested;
        }
    }
}
