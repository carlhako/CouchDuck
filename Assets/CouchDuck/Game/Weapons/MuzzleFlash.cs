using CouchDuck.Core;
using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>The fire at the end of the barrel. It looks a bit different with every shot.</summary>
    public sealed class MuzzleFlash : MonoBehaviour
    {
        const float Smallest = 0.85f;
        const float Biggest = 1.15f;
        // Not all the way round, because the flames leave out the side you aim over.
        const float RollDegrees = 12f;

        [SerializeField] Gun gun;
        [SerializeField] Transform fire;

        EventBus events;
        float sinceShot = float.PositiveInfinity;
        float size;

        public Transform Fire => fire;

        public void Configure(Gun owner, Transform flames)
        {
            gun = owner;
            fire = flames;
        }

        void Start()
        {
            events = gun.Runner.Hunt.Events;
            events.Subscribe<ShotFired>(OnShot);
        }

        void OnDestroy() => events?.Unsubscribe<ShotFired>(OnShot);

        void OnShot(ShotFired shot)
        {
            if (shot.Weapon != gun.Weapon.Id) return;
            sinceShot = 0f;
            size = Random.Range(Smallest, Biggest);
            fire.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-RollDegrees, RollDegrees));
        }

        void LateUpdate()
        {
            var (wide, far) = FlashMotion.Size(sinceShot, gun.Stats.shotsPerSecond);
            fire.gameObject.SetActive(far > 0f);
            fire.localScale = new Vector3(wide, wide, far) * size;
            sinceShot += Time.deltaTime;
        }
    }
}
