using System;
using System.Collections.Generic;
using CouchDuck.Core;
using CouchDuck.Game.Boot;
using CouchDuck.Game.World;
using UnityEngine;
using Random = UnityEngine.Random;

namespace CouchDuck.Game.Ducks
{
    /// <summary>Throws pieces of duck around and leaves them on the ground or the water until the next level starts.</summary>
    public sealed class FlyingBits : MonoBehaviour
    {
        /// <summary>The parts of art/models/bits.py that fly around, in the order of the templates.</summary>
        public static readonly string[] Names = { "Beak", "Eye", "Meat", "Bone", "Wing", "Foot" };
        // What is left of one duck. The numbers are places in Names.
        static readonly int[] Duck = { 0, 1, 1, 2, 2, 2, 2, 2, 3, 4, 4, 5, 5 };
        // A little animal has no beak, wings or webbed feet.
        static readonly int[] Critter = { 1, 1, 2, 2, 2, 2, 2, 3, 3 };
        // Enough for 60 ducks in one level. After that the oldest ones are used again.
        const int Most = 780;
        const float Speed = 4f;
        // Up, so you see them against the sky, and on the way the duck was going.
        const float Lift = 3.5f, Carry = 3f;
        const float SpinDegrees = 540f;

        [SerializeField] HuntRunner runner;
        [SerializeField] Lake lake;
        [SerializeField] Bit[] templates;

        // The oldest first.
        readonly List<(int kind, Bit bit)> lying = new List<(int, Bit)>();
        readonly List<(int kind, Bit bit)> resting = new List<(int, Bit)>();
        EventBus events;

        public Bit[] Templates => templates;
        /// <summary>One fell in the water, here.</summary>
        public event Action<Vector3> Plopped;

        public void Configure(HuntRunner huntRunner, Lake ground, Bit[] bitTemplates)
        {
            runner = huntRunner;
            lake = ground;
            templates = bitTemplates;
        }

        void Start()
        {
            events = runner.Hunt.Events;
            events.Subscribe<LevelStarted>(OnLevelStarted);
        }

        void OnDestroy() => events?.Unsubscribe<LevelStarted>(OnLevelStarted);

        /// <param name="forward">Where the duck was going.</param>
        public void Explode(Vector3 head, Vector3 forward) => Explode(Duck, head, forward);

        public void ExplodeCritter(Vector3 middle, Vector3 forward) => Explode(Critter, middle, forward);

        void Explode(int[] kinds, Vector3 head, Vector3 forward)
        {
            foreach (var kind in kinds)
            {
                var velocity = Random.insideUnitSphere * Speed + Vector3.up * Lift + forward * Carry;
                var bit = Take(kind);
                bit.Throw(lake, head, Random.rotation, velocity, Random.insideUnitSphere * SpinDegrees, Random.Range(1f, 1.5f));
            }
        }

        void OnLevelStarted(LevelStarted _)
        {
            for (var i = lying.Count - 1; i >= 0; i--) Rest(i);
        }

        void Update()
        {
            foreach (var (_, bit) in lying)
                if (bit.Fall(Time.deltaTime)) Plopped?.Invoke(bit.transform.position);
        }

        Bit Take(int kind)
        {
            if (lying.Count >= Most) Rest(lying.FindIndex(each => each.kind == kind));
            var index = resting.FindIndex(each => each.kind == kind);
            var bit = index < 0 ? Instantiate(templates[kind], transform) : resting[index].bit;
            if (index >= 0) resting.RemoveAt(index);
            lying.Add((kind, bit));
            return bit;
        }

        void Rest(int index)
        {
            if (index < 0) return;
            lying[index].bit.gameObject.SetActive(false);
            resting.Add(lying[index]);
            lying.RemoveAt(index);
        }
    }
}
