using CouchDuck.Core;
using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>The smoke of a gun: a puff with every shot, and a thin wisp out of the hot barrel after the last one.</summary>
    [DefaultExecutionOrder(60)]
    public sealed class GunSmoke : MonoBehaviour
    {
        const float PuffSpeed = 2.6f;
        const float PuffAlpha = 0.42f, WispAlpha = 0.5f;
        const float WispSize = 0.04f;

        [SerializeField] Gun gun;
        [SerializeField] Transform barrelEnd;
        [SerializeField] ParticleSystem clouds;
        [SerializeField] ParticleSystem wisp;
        [SerializeField] int puffs;
        [SerializeField] float size;
        [SerializeField] float heatPerShot;
        [SerializeField] bool sideways;

        EventBus events;
        BarrelHeat heat;
        bool shot;

        public Transform BarrelEnd => barrelEnd;

        /// <param name="end">The end of the barrel, on the kicking model.</param>
        public void Configure(Gun owner, Transform end, ParticleSystem cloudBurst, ParticleSystem thinWisp)
        {
            gun = owner;
            barrelEnd = end;
            clouds = cloudBurst;
            wisp = thinWisp;
        }

        /// <param name="puffsPerShot">How many clouds one shot makes.</param>
        /// <param name="puffSize">How wide such a cloud gets, in metres.</param>
        /// <param name="toBothSides">Out of a brake at the end of the barrel, and not straight ahead.</param>
        public void SetAmount(int puffsPerShot, float puffSize, float shotHeat, bool toBothSides)
        {
            puffs = puffsPerShot;
            size = puffSize;
            heatPerShot = shotHeat;
            sideways = toBothSides;
        }

        void Awake() => heat = new BarrelHeat(heatPerShot);

        void Start()
        {
            events = gun.Runner.Hunt.Events;
            events.Subscribe<ShotFired>(OnShot);
        }

        void OnDisable() => heat.Cool();

        void OnDestroy() => events?.Unsubscribe<ShotFired>(OnShot);

        void OnShot(ShotFired fired)
        {
            if (fired.Weapon != gun.Weapon.Id) return;
            heat.Shoot();
            shot = true;
        }

        // After the kick, so it comes from where you see the barrel.
        void LateUpdate()
        {
            if (shot)
                for (var i = 0; i < puffs; i++) Puff(i);
            shot = false;
            var wisps = heat.Step(Time.deltaTime);
            for (var i = 0; i < wisps; i++) Wisp();
        }

        void Puff(int i)
        {
            var way = sideways ? new Vector3(i % 2 == 0 ? 1f : -1f, 0f, 0.15f) : Vector3.forward;
            var speed = barrelEnd.rotation * (way + Random.insideUnitSphere * 0.3f) * (PuffSpeed * Random.Range(0.3f, 1f));
            Emit(clouds, speed, size * Random.Range(0.6f, 1f), Random.Range(0.4f, 0.8f), PuffAlpha);
        }

        void Wisp()
        {
            // The wind of the particles takes it up and away.
            Emit(wisp, Vector3.zero, WispSize * Random.Range(0.8f, 1.2f), Random.Range(0.7f, 1f), WispAlpha * Mathf.Sqrt(heat.Heat));
        }

        void Emit(ParticleSystem smoke, Vector3 speed, float wide, float seconds, float alpha) => smoke.Emit(new ParticleSystem.EmitParams
        {
            position = barrelEnd.position,
            velocity = speed,
            // The ball it is made of is ten centimetres across.
            startSize = wide * 10f,
            startLifetime = seconds,
            startColor = new Color(1f, 1f, 1f, alpha),
        }, 1);
    }
}
