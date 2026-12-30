using System;
using System.Linq;
using CouchDuck.Core;
using CouchDuck.Game.Boot;
using CouchDuck.Game.World;
using UnityEngine;
using Random = UnityEngine.Random;

namespace CouchDuck.Game.Ducks
{
    /// <summary>Throws feathers in the colours of the duck that lost them. They float down and stay on the ground or the water until the next level starts.</summary>
    public sealed class Feathers : MonoBehaviour
    {
        /// <summary>The parts of every model called {duck}_feathers.</summary>
        public static readonly string[] Names = { "Back", "Belly", "Head", "Wing" };
        /// <summary>Per kind of duck.</summary>
        public const int Most = 1500;
        // Of every ten feathers. The numbers are places in Names.
        static readonly int[] Mix = { 0, 0, 1, 1, 1, 1, 1, 2, 2, 3 };
        // On the way the duck was going, and a bit up.
        const float Carry = 3f, Lift = 1.5f;

        [SerializeField] HuntRunner runner;
        [SerializeField] Lake lake;
        [SerializeField] string[] types;
        [SerializeField] ParticleSystem[] systems;

        FeatherPile[] piles;
        EventBus events;

        public string[] Types => types;
        public ParticleSystem[] Systems => systems;

        /// <param name="duckTypes">One particle system for each of these.</param>
        public void Configure(HuntRunner huntRunner, Lake ground, string[] duckTypes, ParticleSystem[] onePerType)
        {
            runner = huntRunner;
            lake = ground;
            types = duckTypes;
            systems = onePerType;
        }

        void Awake() => piles = systems.Select(system => new FeatherPile(system, Most)).ToArray();

        void Start()
        {
            events = runner.Hunt.Events;
            events.Subscribe<LevelStarted>(OnLevelStarted);
        }

        void OnDestroy() => events?.Unsubscribe<LevelStarted>(OnLevelStarted);

        void OnLevelStarted(LevelStarted _)
        {
            foreach (var pile in piles) pile.Clear();
        }

        /// <param name="speed">Of the fastest one, in metres per second.</param>
        public void Throw(DuckView duck, int count, float speed) =>
            Throw(duck.Type, duck.transform.position, duck.transform.forward, count, speed, duck.Bulk);

        /// <param name="at">The middle of whoever loses them.</param>
        /// <param name="bulk">How many times longer than a duck that is.</param>
        public void Throw(string duck, Vector3 at, Vector3 forward, int count, float speed, float bulk = 1f)
        {
            var pile = piles[Array.IndexOf(types, duck)];
            var push = forward * Carry + Vector3.up * Lift;
            for (var i = 0; i < count * bulk; i++)
            {
                var from = at + Random.insideUnitSphere * (0.2f * bulk);
                var fall = FeatherFall.Onto(lake, from, Random.insideUnitSphere * speed + push, Random.Range(0.9f, 1.6f), Random.value, Random.Range(0f, 360f));
                // Every other one is a small fluffy one.
                pile.Add(fall, Mix[Random.Range(0, Mix.Length)], i % 2 == 0 ? Random.Range(1.6f, 2.3f) : Random.Range(0.8f, 1.2f));
            }
        }

        void Update()
        {
            foreach (var pile in piles) pile.Step(Time.deltaTime);
        }
    }
}
