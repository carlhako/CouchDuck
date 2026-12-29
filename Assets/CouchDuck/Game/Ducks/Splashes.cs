using CouchDuck.Game.Critters;
using CouchDuck.Game.World;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>What you see when a duck falls in the lake: a crown of drops, spray, and rings on the water. A flying bit only makes a small one.</summary>
    public sealed class Splashes : MonoBehaviour
    {
        const int Drops = 34, Spray = 9, BitDrops = 4;
        // Metres per second, up and outwards.
        const float Up = 5.5f, Out = 1.9f;
        const float DuckWide = 0.28f, BitWide = 0.05f;
        const float BitSpeed = 0.45f, BitRipple = 0.3f;

        [SerializeField] DuckFlock flock;
        [SerializeField] CritterPack critters;
        [SerializeField] FlyingBits bits;
        [SerializeField] Ripples ripples;
        [SerializeField] ParticleSystem drops;
        [SerializeField] ParticleSystem spray;

        public void Configure(DuckFlock duckFlock, CritterPack critterPack, FlyingBits flyingBits, Ripples rings)
        {
            flock = duckFlock;
            critters = critterPack;
            bits = flyingBits;
            ripples = rings;
        }

        public void SetLooks(ParticleSystem waterDrops, ParticleSystem mist)
        {
            drops = waterDrops;
            spray = mist;
        }

        void OnEnable()
        {
            flock.Landed += OnLanded;
            critters.Landed += OnCritterLanded;
            bits.Plopped += OnPlopped;
        }

        void OnDisable()
        {
            flock.Landed -= OnLanded;
            critters.Landed -= OnCritterLanded;
            bits.Plopped -= OnPlopped;
        }

        void OnLanded(DuckView duck)
        {
            if (duck.InWater) Splash(OnWater(duck.transform.position));
        }

        void OnCritterLanded(CritterView critter)
        {
            if (critter.InWater) Splash(OnWater(critter.Middle));
        }

        void Splash(Vector3 at)
        {
            Crown(Drops, at, DuckWide, 1f);
            spray.Throw(Spray, at + Vector3.up * 0.15f, 0.3f, 0.3f, 1.4f, Vector3.up * 1.6f);
            ripples.Add(at, 1f);
        }

        void OnPlopped(Vector3 at)
        {
            Crown(BitDrops, OnWater(at), BitWide, BitSpeed);
            // The thirteen pieces of one duck would push all other rings off the water.
            if (Random.value < 0.25f) ripples.Add(at, BitRipple);
        }

        static Vector3 OnWater(Vector3 at) => new Vector3(at.x, Lake.WaterHeight, at.z);

        void Crown(int count, Vector3 at, float wide, float speed)
        {
            for (var i = 0; i < count; i++)
            {
                var around = Quaternion.Euler(0f, 360f * (i + Random.value) / count, 0f) * Vector3.forward;
                drops.Emit(new ParticleSystem.EmitParams
                {
                    position = at + around * (wide * Random.Range(0.4f, 1f)),
                    // The highest ones go nearly straight up.
                    velocity = (around * (Out * Random.Range(0.3f, 1f)) + Vector3.up * (Up * Random.Range(0.35f, 1f))) * speed,
                }, 1);
            }
        }
    }
}
