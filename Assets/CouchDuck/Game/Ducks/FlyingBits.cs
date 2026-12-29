using System.Collections.Generic;
using CouchDuck.Core;
using CouchDuck.Game.Boot;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>Throws pieces of duck around and leaves them on the ground until the level is over.</summary>
    public sealed class FlyingBits : MonoBehaviour
    {
        /// <summary>The parts of art/models/bits.py that fly around, in the order of the templates.</summary>
        public static readonly string[] Names = { "Beak", "Eye", "Meat", "Bone", "Wing", "Foot" };
        // What is left of one duck. The numbers are places in Names.
        static readonly int[] Duck = { 0, 1, 1, 2, 2, 2, 2, 2, 3, 4, 4, 5, 5 };
        // Enough for 60 ducks in one level. After that the oldest ones are used again.
        const int Most = 780;
        const float Speed = 4f;
        // Up, so you see them against the sky, and on the way the duck was going.
        const float Lift = 3.5f, Carry = 3f;
        const float SpinDegrees = 540f;

        [SerializeField] HuntRunner runner;
        [SerializeField] Bit[] templates;

        // The oldest first.
        readonly List<(int kind, Bit bit)> lying = new List<(int, Bit)>();
        readonly List<(int kind, Bit bit)> resting = new List<(int, Bit)>();
        EventBus events;

        public Bit[] Templates => templates;

        public void Configure(HuntRunner huntRunner, Bit[] bitTemplates)
        {
            runner = huntRunner;
            templates = bitTemplates;
        }

        void Start()
        {
            events = runner.Hunt.Events;
            events.Subscribe<LevelEnded>(OnLevelEnded);
        }

        void OnDestroy() => events?.Unsubscribe<LevelEnded>(OnLevelEnded);

        /// <param name="forward">Where the duck was going.</param>
        public void Explode(Vector3 head, Vector3 forward)
        {
            foreach (var kind in Duck)
            {
                var velocity = Random.insideUnitSphere * Speed + Vector3.up * Lift + forward * Carry;
                var bit = Take(kind);
                bit.Throw(head, Random.rotation, velocity, Random.insideUnitSphere * SpinDegrees, Random.Range(1f, 1.5f));
                // The last duck of a level can be shot apart after the level is over. Nobody would tell these to leave.
                if (!runner.Hunt.InLevel) bit.Leave();
            }
        }

        void OnLevelEnded(LevelEnded _)
        {
            foreach (var (_, bit) in lying) bit.Leave();
        }

        // Backwards, because one that is gone leaves the list while we are going through it.
        void Update()
        {
            for (var i = lying.Count - 1; i >= 0; i--)
            {
                lying[i].bit.Fall(Time.deltaTime);
                if (lying[i].bit.Gone) Rest(i);
            }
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
