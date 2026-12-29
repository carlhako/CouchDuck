using CouchDuck.Core;
using CouchDuck.Game.Rig;
using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>
    /// The pump of a gun that has one. It is locked until a shot, then follows the second hand.
    /// The bolt stands open with the fired shell in it to say it is time. Pulling back throws the shell out, pushing forward closes the bolt.
    /// </summary>
    [DefaultExecutionOrder(60)]
    public sealed class PumpAction : MonoBehaviour
    {
        // How far the pump can slide before it meets the rest of the gun.
        const float MaxTravel = 0.09f;
        const float BoltTravel = 0.07f;
        const float BoltSpeed = 1.8f;

        [SerializeField] Gun gun;
        [SerializeField] Transform pump;
        [SerializeField] Transform bolt;
        [SerializeField] GameObject firedShell;
        [SerializeField] ShellEjector ejector;
        [SerializeField] AudioSource source;
        [SerializeField] AudioClip back;
        [SerializeField] AudioClip forward;

        EventBus events;
        PumpGesture gesture;
        Hand lastSupport;
        Vector3 pumpHome;
        Vector3 boltHome;
        float boltBack;
        // The shell of the last shot is out. Once is enough, however often the pump comes back.
        bool thrown;

        public AudioClip[] Clips => new[] { back, forward };

        /// <param name="shellInOpening">Shows after a shot, until the pump throws it out.</param>
        public void Configure(Gun owner, Transform slidingPump, Transform slidingBolt, GameObject shellInOpening, ShellEjector shellEjector)
        {
            gun = owner;
            pump = slidingPump;
            bolt = slidingBolt;
            firedShell = shellInOpening;
            ejector = shellEjector;
        }

        public void SetSounds(AudioSource speaker, AudioClip backClip, AudioClip forwardClip)
        {
            source = speaker;
            back = backClip;
            forward = forwardClip;
        }

        void Start()
        {
            pumpHome = pump.localPosition;
            boltHome = bolt.localPosition;
            gesture = new PumpGesture(gun.Runner.Content.Controls);
            events = gun.Runner.Hunt.Events;
            events.Subscribe<WeaponPumped>(OnPumped);
        }

        void OnDestroy() => events?.Unsubscribe<WeaponPumped>(OnPumped);

        void OnPumped(WeaponPumped pumped)
        {
            if (pumped.Weapon != gun.Weapon.Id) return;
            // Now and not in the next Update, because the gun may fire again before that.
            thrown = false;
            Clack(forward, gun.Runner.Content.Controls.reloadVibration);
        }

        void Update()
        {
            // Another hand, or none, is somewhere else. That is not a pull.
            if (gun.Support != lastSupport) gesture.Reset();
            lastSupport = gun.Support;

            if (gun.Holder == null || !gun.Weapon.NeedsPump) gesture.Reset();
            else Follow(gesture.Step(Reach()));

            pump.localPosition = pumpHome + Vector3.back * Mathf.Min(gesture.Travel, MaxTravel);
            // A refill between waves closes it too.
            var open = gun.Weapon.NeedsPump;
            if (!open) thrown = false;
            boltBack = Mathf.MoveTowards(boltBack, open ? BoltTravel : 0f, BoltSpeed * Time.deltaTime);
            bolt.localPosition = boltHome + Vector3.back * boltBack;
            firedShell.SetActive(open && !thrown);
        }

        void Follow(PumpStep step)
        {
            if (step == PumpStep.Back)
            {
                Clack(back, gun.Runner.Content.Controls.clickVibration);
                if (!thrown) ejector.ThrowAfter(0f);
                thrown = true;
            }

            if (step == PumpStep.Forward) gun.Runner.Hunt.Pump(gun.Holder.Player, gun.Weapon.Id);
        }

        float Reach() => gun.Support != null
            ? Vector3.Distance(gun.Support.transform.position, gun.Holder.transform.position)
            : -gun.Holder.PumpPull;

        void Clack(AudioClip clip, float vibration)
        {
            source.pitch = 1f;
            source.PlayOneShot(clip);
            gun.Vibrate(vibration, 0.05f);
        }
    }
}
