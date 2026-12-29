using System.Collections.Generic;
using CouchDuck.Core.Weapons;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>A bullet that bounces: a star and sparks where it turns, and a streak to the next duck.</summary>
    public sealed class BounceEffect : SpecialEffect
    {
        const float Lasts = 0.32f;
        // The next duck is hit at once, so the front has to be there before you notice.
        const float ArrivesAfter = 0.05f;
        const float Width = 0.2f;
        const float TurnStar = 1.5f, HitStar = 1.1f;
        const int Sparks = 16;
        static readonly Color Colour = new Color(1f, 0.72f, 0.15f);

        [SerializeField] LineRenderer[] lines;
        [SerializeField] ParticleSystem stars;
        [SerializeField] ParticleSystem sparks;

        (Vector3 from, Vector3 to, float age)[] flights;
        int next;

        public override string Kind => SpecialDef.Bounce;

        public void SetLooks(LineRenderer[] streaks, ParticleSystem bangs, ParticleSystem flyingSparks)
        {
            lines = streaks;
            stars = bangs;
            sparks = flyingSparks;
        }

        void Awake() => flights = new (Vector3, Vector3, float)[lines.Length];

        protected override void Show(SpecialDef special, Vector3 from, IReadOnlyList<Vector3> reached)
        {
            if (reached.Count == 0) return;
            Bang(from, TurnStar);
            foreach (var to in reached)
            {
                Bang(to, HitStar);
                flights[next] = (from, to, 0f);
                lines[next].enabled = true;
                next = (next + 1) % lines.Length;
                from = to;
            }
        }

        void Bang(Vector3 at, float size)
        {
            stars.Put(at, size);
            sparks.Throw(Sparks, at, 0.1f, 4f, 13f);
        }

        void LateUpdate()
        {
            for (var i = 0; i < lines.Length; i++)
                if (lines[i].enabled) Draw(lines[i], ref flights[i]);
        }

        static void Draw(LineRenderer line, ref (Vector3 from, Vector3 to, float age) flight)
        {
            var done = Mathf.Clamp01(flight.age / Lasts);
            line.enabled = done < 1f;
            // The back follows late, so for a moment you see the whole way it went.
            line.SetPosition(0, Vector3.Lerp(flight.from, flight.to, done * done * done));
            line.SetPosition(1, Vector3.Lerp(flight.from, flight.to, 0.3f + flight.age / ArrivesAfter));
            line.widthMultiplier = Width * (1f - done * done);
            line.startColor = line.endColor = new Color(Colour.r, Colour.g, Colour.b, 1f - done * done);
            flight.age += Time.deltaTime;
        }
    }
}
