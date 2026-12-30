using CouchDuck.Game.Critters;
using CouchDuck.Game.World;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>What you see when a duck falls in the lake: a crown of drops, spray, and rings on the water. A flying bit only makes a small one.</summary>
    public sealed class Splashes : MonoBehaviour
    {
        const int Drops = 34, Spray = 9, BitDrops = 4, CrowdDrops = 9;
        // Metres per second, up and outwards.
        const float Up = 5.5f, Out = 1.9f;
        const float DuckWide = 0.28f, BitWide = 0.05f;
        const float BitSpeed = 0.45f, BitRipple = 0.3f;
        const float CrowdWide = 0.15f, CrowdSpeed = 0.7f, CrowdRipple = 0.5f;

        [SerializeField] DuckFlock flock;
        [SerializeField] CritterPack critters;
        [SerializeField] FlyingBits bits;
        [SerializeField] CrowdBoss crowd;
        [SerializeField] Ripples ripples;
        [SerializeField] ParticleSystem drops;
        [SerializeField] ParticleSystem spray;

        public void Configure(DuckFlock duckFlock, CritterPack critterPack, FlyingBits flyingBits, CrowdBoss crowdBoss, Ripples rings)
        {
            flock = duckFlock;
            critters = critterPack;
            bits = flyingBits;
            crowd = crowdBoss;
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
            crowd.Landed += OnCrowdLanded;
        }

        void OnDisable()
        {
            flock.Landed -= OnLanded;
            critters.Landed -= OnCritterLanded;
            bits.Plopped -= OnPlopped;
            crowd.Landed -= OnCrowdLanded;
        }

        void OnLanded(DuckView duck)
        {
            if (!duck.InWater) return;
            var bigger = Mathf.Sqrt(duck.Bulk);
            Splash(OnWater(duck.transform.position), bigger);
            // The water goes up all around something huge.
            for (var i = 1f; i < duck.Bulk; i++)
            {
                var around = Quaternion.Euler(0f, 360f * i / duck.Bulk, 0f) * Vector3.forward;
                Splash(OnWater(duck.transform.position + duck.transform.rotation * new Vector3(around.x, 0f, around.z * 2f) * (0.27f * duck.Bulk)), bigger);
            }
        }

        void OnCritterLanded(CritterView critter)
        {
            if (critter.InWater) Splash(OnWater(critter.Middle));
        }

        /// <param name="bigger">Than the splash of a duck.</param>
        void Splash(Vector3 at, float bigger = 1f)
        {
            Crown(Drops, at, DuckWide * bigger, Mathf.Sqrt(bigger), bigger);
            spray.Throw(Spray, at + Vector3.up * (0.15f * bigger), 0.3f * bigger, 0.3f, 1.4f * bigger, Vector3.up * (1.6f * bigger), bigger);
            ripples.Add(at, 1f);
        }

        void OnPlopped(Vector3 at)
        {
            Crown(BitDrops, OnWater(at), BitWide, BitSpeed);
            // The thirteen pieces of one duck would push all other rings off the water.
            if (Random.value < 0.25f) ripples.Add(at, BitRipple);
        }

        // A dozen at a time, so each of them has to be cheap.
        void OnCrowdLanded(Vector3 at, bool water)
        {
            if (!water) return;
            Crown(CrowdDrops, OnWater(at), CrowdWide, CrowdSpeed);
            if (Random.value < 0.3f) ripples.Add(at, CrowdRipple);
        }

        static Vector3 OnWater(Vector3 at) => new Vector3(at.x, Lake.WaterHeight, at.z);

        void Crown(int count, Vector3 at, float wide, float speed, float bigger = 1f)
        {
            var looks = drops.main;
            for (var i = 0; i < count; i++)
            {
                var around = Quaternion.Euler(0f, 360f * (i + Random.value) / count, 0f) * Vector3.forward;
                var drop = new ParticleSystem.EmitParams
                {
                    position = at + around * (wide * Random.Range(0.4f, 1f)),
                    // The highest ones go nearly straight up.
                    velocity = (around * (Out * Random.Range(0.3f, 1f)) + Vector3.up * (Up * Random.Range(0.35f, 1f))) * speed,
                };
                if (bigger != 1f)
                {
                    drop.startSize = Random.Range(looks.startSize.constantMin, looks.startSize.constantMax) * bigger;
                    // Thrown higher, so it needs longer to come down.
                    drop.startLifetime = Random.Range(looks.startLifetime.constantMin, looks.startLifetime.constantMax) * speed;
                }

                drops.Emit(drop, 1);
            }
        }
    }
}
