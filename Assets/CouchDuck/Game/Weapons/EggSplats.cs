using CouchDuck.Core;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Ducks;
using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>An egg that lands on a gun, and the one you shake off: slime that flies around, the noise, and a knock in the hand. Also the squelch of a jammed trigger.</summary>
    public sealed class EggSplats : MonoBehaviour
    {
        const int SplatDrops = 26, CleanDrops = 18;
        const float Knock = 0.8f, KnockSeconds = 0.12f;

        [SerializeField] HuntRunner runner;
        [SerializeField] Armoury armoury;
        [SerializeField] ParticleSystem drops;
        [SerializeField] AudioSource[] speakers;
        [SerializeField] AudioClip splat;
        [SerializeField] AudioClip stuck;
        [SerializeField] AudioClip clean;

        EventBus events;
        int next;

        public AudioClip[] Sounds => new[] { splat, stuck, clean };

        public void Configure(HuntRunner huntRunner, Armoury guns, ParticleSystem slime, AudioSource[] sources, AudioClip splatClip, AudioClip stuckClip, AudioClip cleanClip)
        {
            runner = huntRunner;
            armoury = guns;
            drops = slime;
            speakers = sources;
            splat = splatClip;
            stuck = stuckClip;
            clean = cleanClip;
        }

        void Start()
        {
            events = runner.Hunt.Events;
            events.Subscribe<WeaponSplatted>(OnSplatted);
            events.Subscribe<WeaponStuck>(OnStuck);
            events.Subscribe<WeaponCleaned>(OnCleaned);
        }

        void OnDestroy()
        {
            if (events == null) return;
            events.Unsubscribe<WeaponSplatted>(OnSplatted);
            events.Unsubscribe<WeaponStuck>(OnStuck);
            events.Unsubscribe<WeaponCleaned>(OnCleaned);
        }

        void OnSplatted(WeaponSplatted hit)
        {
            var gun = armoury.Find(hit.Weapon);
            // Slow and small, so nothing of it gets to your face.
            drops.Throw(SplatDrops, gun.Middle, 0.03f, 0.3f, 1.3f);
            gun.Vibrate(Knock, KnockSeconds);
            Play(splat, gun);
        }

        void OnStuck(WeaponStuck shot)
        {
            var gun = armoury.Find(shot.Weapon);
            gun.Vibrate(runner.Content.Controls.clickVibration, 0.02f);
            Play(stuck, gun);
        }

        void OnCleaned(WeaponCleaned shaken)
        {
            var gun = armoury.Find(shaken.Weapon);
            drops.Throw(CleanDrops, gun.Middle, 0.04f, 0.8f, 2.2f, gun.transform.forward);
            gun.Vibrate(runner.Content.Controls.reloadVibration, 0.08f);
            Play(clean, gun);
        }

        void Play(AudioClip clip, Gun gun)
        {
            // Takes turns, so two eggs at once do not cut each other off.
            var speaker = speakers[next];
            next = (next + 1) % speakers.Length;
            speaker.transform.position = gun.Middle;
            speaker.pitch = Random.Range(0.94f, 1.08f);
            speaker.PlayOneShot(clip);
        }
    }
}
