using System.Collections.Generic;
using CouchDuck.Core;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Ducks;
using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>
    /// Hangs a stolen gun under its thief, and brings it home when the thief is shot or the wave is over. The gun is never a part of the duck,
    /// or it would turn to ice and soot along with it. It grows as the thief does, so you can see from the couch what it has.
    /// </summary>
    [DefaultExecutionOrder(60)]
    public sealed class StolenGuns : MonoBehaviour
    {
        // From lying in its slot, out of the holster, to hanging across under the duck.
        const float GripSeconds = 0.35f;
        // It laughs when it has the gun, and does not quack over that.
        const float LaughSeconds = 1.6f;
        static readonly Quaternion Across = Quaternion.Euler(0f, 90f, 0f);

        sealed class Theft
        {
            public Gun Gun;
            public DuckView Thief;
            /// <summary>The middle of the gun and how it lay, when it was taken.</summary>
            public Pose Before;
            public float Since;
        }

        [SerializeField] HuntRunner runner;
        [SerializeField] Armoury armoury;
        [SerializeField] DuckFlock flock;
        [SerializeField] AudioSource[] speakers;
        [SerializeField] AudioClip stolen;
        [SerializeField] AudioClip back;

        readonly List<Theft> thefts = new List<Theft>();
        EventBus events;
        int next;

        public AudioClip[] Sounds => new[] { stolen, back };

        public void Configure(HuntRunner huntRunner, Armoury guns, DuckFlock ducks, AudioSource[] sources, AudioClip stolenClip, AudioClip backClip)
        {
            runner = huntRunner;
            armoury = guns;
            flock = ducks;
            speakers = sources;
            stolen = stolenClip;
            back = backClip;
        }

        void Start()
        {
            events = runner.Hunt.Events;
            events.Subscribe<WeaponStolen>(OnStolen);
            events.Subscribe<DuckEscaped>(OnEscaped);
            events.Subscribe<WeaponReturned>(OnReturned);
        }

        void OnDestroy()
        {
            if (events == null) return;
            events.Unsubscribe<WeaponStolen>(OnStolen);
            events.Unsubscribe<DuckEscaped>(OnEscaped);
            events.Unsubscribe<WeaponReturned>(OnReturned);
        }

        void OnStolen(WeaponStolen theft)
        {
            var (gun, thief) = (armoury.Find(theft.Weapon), flock.Find(theft.Duck));
            thefts.Add(new Theft { Gun = gun, Thief = thief, Before = new Pose(gun.Middle, gun.transform.rotation) });
            thief.Hush(LaughSeconds);
            Play(stolen, gun.Middle);
        }

        // After the ducks have moved.
        void LateUpdate()
        {
            foreach (var theft in thefts)
            {
                theft.Since += Time.deltaTime;
                var duck = theft.Thief.transform;
                var pulled = Mathf.SmoothStep(0f, 1f, theft.Since / GripSeconds);
                theft.Gun.Carry(Vector3.Lerp(theft.Before.position, duck.TransformPoint(Vector3.down * Swoop.ClawsBelow), pulled),
                    Quaternion.Slerp(theft.Before.rotation, duck.rotation * Across, pulled), duck.localScale.x / Swoop.EndSize);
            }
        }

        void OnEscaped(DuckEscaped escaped)
        {
            var theft = thefts.Find(one => one.Thief.Duck == escaped.Duck);
            if (theft == null) return;
            thefts.Remove(theft);
            theft.Gun.gameObject.SetActive(false);
        }

        void OnReturned(WeaponReturned returned)
        {
            var gun = armoury.Find(returned.Weapon);
            thefts.RemoveAll(theft => theft.Gun == gun);
            gun.ComeBack();
            Play(back, gun.Slot.position);
        }

        void Play(AudioClip clip, Vector3 at)
        {
            var speaker = speakers[next];
            next = (next + 1) % speakers.Length;
            speaker.transform.position = at;
            speaker.pitch = Random.Range(0.96f, 1.05f);
            speaker.PlayOneShot(clip);
        }
    }
}
