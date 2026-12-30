using System.Collections.Generic;
using CouchDuck.Core.Weapons;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>A burst of ice and snow, frost on every duck it gets, and splinters when the ice around one breaks.</summary>
    public sealed class FreezeEffect : SpecialEffect
    {
        // Not the whole reach, that would roll right over the couch. The ice on the ducks shows who was in it.
        const float WaveShare = 0.45f;
        const float WaveSeconds = 0.5f;
        const float FlakesPerSecond = 5f;
        static readonly Color Wave = new Color(0.75f, 0.93f, 1f, 0.9f);

        [SerializeField] Shockwaves waves;
        [SerializeField] ParticleSystem shards;
        [SerializeField] ParticleSystem flakes;
        [SerializeField] ParticleSystem mist;

        float flakesDue;

        public override string Kind => SpecialDef.Freeze;

        public void SetLooks(Shockwaves shockwaves, ParticleSystem splinters, ParticleSystem snow, ParticleSystem coldMist)
        {
            waves = shockwaves;
            shards = splinters;
            flakes = snow;
            mist = coldMist;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            Flock.IceBroke += OnIceBroke;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            Flock.IceBroke -= OnIceBroke;
        }

        protected override void Show(SpecialDef special, Vector3 from, IReadOnlyList<Vector3> reached)
        {
            waves.Show(from, special.reach * WaveShare, WaveSeconds, Wave);
            shards.Throw(26, from, 0.3f, 3f, 9f);
            flakes.Throw(30, from, 0.5f, 1f, 7f);
            mist.Throw(8, from, 0.6f, 0.5f, 3f);
            foreach (var at in reached)
            {
                flakes.Throw(6, at, 0.4f, 0.5f, 2.5f);
                mist.Throw(1, at, 0.3f, 0.2f, 1f);
            }
        }

        void OnIceBroke(DuckView duck)
        {
            shards.Throw(Mathf.RoundToInt(14 * duck.Bulk), duck.transform.position, 0.35f * duck.Bulk, 1.5f, 5f);
            flakes.Throw(4, duck.transform.position, 0.3f, 0.5f, 2f);
        }

        void Update()
        {
            flakesDue += FlakesPerSecond * Time.deltaTime;
            if (flakesDue < 1f) return;
            flakesDue -= 1f;
            foreach (var duck in Flock.InIce) flakes.Throw(1, duck.transform.position, 0.5f, 0f, 0.4f);
        }
    }
}
