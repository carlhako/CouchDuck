using System.Collections.Generic;
using CouchDuck.Core.Weapons;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>Flames and smoke on every burning duck, fire that leaps from one to the next, and steam when one falls in the wet.</summary>
    public sealed class FireEffect : SpecialEffect
    {
        const float FlamesPerSecond = 45f, SmokePerSecond = 9f;
        // The flames stay behind a bit, so a burning duck pulls a tail of fire.
        const float DragAlong = 0.65f;
        const float LeapSeconds = 0.22f;
        // Inside something huge you would not see them.
        const float OnBigBack = 0.24f;
        const int Leap = 12, Catch = 10, Steam = 7;

        [SerializeField] ParticleSystem flames;
        [SerializeField] ParticleSystem smoke;
        [SerializeField] ParticleSystem steam;

        float flamesDue, smokeDue;

        public override string Kind => SpecialDef.Fire;

        public void SetLooks(ParticleSystem fire, ParticleSystem darkSmoke, ParticleSystem whiteSteam)
        {
            flames = fire;
            smoke = darkSmoke;
            steam = whiteSteam;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            Flock.Landed += OnLanded;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            Flock.Landed -= OnLanded;
        }

        protected override void Show(SpecialDef special, Vector3 from, IReadOnlyList<Vector3> reached)
        {
            foreach (var to in reached)
            {
                var way = to - from;
                // Spread out along the way, and all of them get there at the same time.
                for (var i = 0; i < Leap; i++)
                {
                    var start = Random.value * 0.6f;
                    flames.Emit(new ParticleSystem.EmitParams
                    {
                        position = from + way * start + Random.insideUnitSphere * 0.15f,
                        velocity = way * ((1f - start) / LeapSeconds),
                        startLifetime = LeapSeconds,
                    }, 1);
                }

                flames.Throw(Catch, to, 0.3f, 1f, 4f);
            }
        }

        void OnLanded(DuckView duck)
        {
            if (duck.Charred) steam.Throw(Steam, duck.transform.position, 0.3f * duck.Bulk, 0.3f, 1.2f, Vector3.up, Mathf.Sqrt(duck.Bulk));
        }

        void Update()
        {
            var newFlames = Due(ref flamesDue, FlamesPerSecond);
            var newSmoke = Due(ref smokeDue, SmokePerSecond);
            if (newFlames + newSmoke == 0) return;
            foreach (var duck in Flock.OnFire)
            {
                var drift = duck.Speed * DragAlong;
                var big = duck.Bulk;
                // All along its back. A bigger one needs more of them, and bigger ones, but not as many times as it is longer.
                var more = Mathf.Sqrt(big);
                for (var i = 0; i < newFlames * more; i++)
                    flames.Throw(1, duck.transform.TransformPoint(new Vector3(0f, big > 1f ? OnBigBack : 0.12f, Random.Range(-0.35f, 0.4f)) * big), 0.16f * big, 0f, 0.5f * more, drift, more);
                smoke.Throw(Mathf.RoundToInt(newSmoke * more), duck.transform.position + Vector3.up * (0.4f * big), 0.15f * big, 0f, 0.3f * more, drift * 0.4f, more);
            }
        }

        static int Due(ref float due, float perSecond)
        {
            due += perSecond * Time.deltaTime;
            var now = (int)due;
            due -= now;
            return now;
        }
    }
}
