using CouchDuck.Core;
using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>Throws an empty shell out of the side of the gun, with every shot or when the pump comes back. They stay on the ground until they are needed again or the next level starts.</summary>
    [DefaultExecutionOrder(60)]
    public sealed class ShellEjector : MonoBehaviour
    {
        // Metres per second, seen from the gun: to the right, up, and a little back.
        static readonly Vector3 Throw = new Vector3(1.6f, 1.5f, -0.25f);
        static readonly Vector3 ThrowSpread = new Vector3(0.3f, 0.25f, 0.15f);
        static readonly Vector3 Spin = new Vector3(500f, 900f, 0f);

        const float LandedByNow = 60f;

        [SerializeField] Gun gun;
        [SerializeField] Transform port;
        [SerializeField] Transform[] shells;

        EventBus events;
        ShellFlight[] flights;
        float[] ages;
        int next;
        float thickness;
        float wait;
        bool waiting;

        public Transform[] Shells => shells;

        /// <param name="opening">Where they come out. A part of the kicking model.</param>
        /// <param name="emptyShells">Not a part of the gun, or they would move along with the hand.</param>
        public void Configure(Gun owner, Transform opening, Transform[] emptyShells)
        {
            gun = owner;
            port = opening;
            shells = emptyShells;
        }

        void Start()
        {
            flights = new ShellFlight[shells.Length];
            ages = new float[shells.Length];
            thickness = shells[0].GetComponentInChildren<MeshFilter>().sharedMesh.bounds.extents.y;
            events = gun.Runner.Hunt.Events;
            events.Subscribe<ShotFired>(OnShot);
            events.Subscribe<LevelStarted>(OnLevelStarted);
        }

        // The TV can put a gun away right after a shot. Then nothing moves its shells any more, so they land at once.
        void OnDisable()
        {
            waiting = false;
            if (flights == null) return;
            for (var i = 0; i < shells.Length; i++)
            {
                // When the game stops, they may be gone before the gun is.
                if (shells[i] == null || !shells[i].gameObject.activeSelf) continue;
                ages[i] = LandedByNow;
                Place(i);
            }
        }

        void OnDestroy()
        {
            events?.Unsubscribe<ShotFired>(OnShot);
            events?.Unsubscribe<LevelStarted>(OnLevelStarted);
        }

        void OnLevelStarted(LevelStarted _)
        {
            foreach (var shell in shells) shell.gameObject.SetActive(false);
        }

        void OnShot(ShotFired shot)
        {
            // The shell of a pump gun waits for the pump.
            if (shot.Weapon != gun.Weapon.Id || gun.Stats.pump) return;
            ThrowAfter(SlideMotion.BackAfter(gun.Stats.shotsPerSecond));
        }

        /// <summary>Throws one out after this many seconds.</summary>
        public void ThrowAfter(float seconds)
        {
            wait = seconds;
            waiting = true;
        }

        // After the kick, so it leaves from where you see the opening.
        void LateUpdate()
        {
            for (var i = 0; i < shells.Length; i++)
            {
                if (!shells[i].gameObject.activeSelf) continue;
                ages[i] += Time.deltaTime;
                Place(i);
            }

            if (!waiting) return;
            if (wait <= 0f) Eject();
            wait -= Time.deltaTime;
        }

        void Eject()
        {
            waiting = false;
            var spread = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f));
            var speed = port.rotation * (Throw + Vector3.Scale(spread, ThrowSpread));
            flights[next] = new ShellFlight(port.position, port.rotation, speed, Spin * Random.Range(0.7f, 1.3f), thickness);
            ages[next] = 0f;
            shells[next].gameObject.SetActive(true);
            Place(next);
            next = (next + 1) % shells.Length;
        }

        void Place(int i)
        {
            var pose = flights[i].At(ages[i]);
            shells[i].SetPositionAndRotation(pose.position, pose.rotation);
        }
    }
}
