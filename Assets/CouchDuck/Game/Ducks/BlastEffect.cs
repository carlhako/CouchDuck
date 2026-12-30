using System.Collections.Generic;
using CouchDuck.Core.Weapons;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>An explosion: a star, a ball of fire, dark smoke, and a wave with sparks that shows how far it reaches.</summary>
    public sealed class BlastEffect : SpecialEffect
    {
        const float WaveSeconds = 0.35f;
        // As a share of the reach.
        const float StarSize = 0.75f, FireSpread = 0.12f, FireSpeed = 1.7f;
        const int Fire = 26, Smoke = 9, Sparks = 34;
        static readonly Color Wave = new Color(1f, 0.82f, 0.5f, 0.85f);

        [SerializeField] Shockwaves waves;
        [SerializeField] ParticleSystem stars;
        [SerializeField] ParticleSystem fire;
        [SerializeField] ParticleSystem smoke;
        [SerializeField] ParticleSystem sparks;

        public override string Kind => SpecialDef.Blast;

        public void SetLooks(Shockwaves shockwaves, ParticleSystem bangs, ParticleSystem fireballs, ParticleSystem clouds, ParticleSystem flyingSparks)
        {
            waves = shockwaves;
            stars = bangs;
            fire = fireballs;
            smoke = clouds;
            sparks = flyingSparks;
        }

        protected override void Show(SpecialDef special, Vector3 from, IReadOnlyList<Vector3> reached) => Boom(from, special.reach);

        /// <summary>Also for a duck that explodes by itself.</summary>
        public void Boom(Vector3 from, float reach)
        {
            // As far as the blast really gets, so you can see who was in it.
            waves.Show(from, reach, WaveSeconds, Wave);
            stars.Put(from, reach * StarSize);
            fire.Throw(Fire, from, reach * FireSpread, 0f, reach * FireSpeed);
            smoke.Throw(Smoke, from, reach * FireSpread, 0f, reach * FireSpeed * 0.6f);
            sparks.Throw(Sparks, from, 0.2f, reach, reach * 3f);
        }
    }
}
