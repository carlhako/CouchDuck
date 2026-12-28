using CouchDuck.Core;
using CouchDuck.Game.Rig;
using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>The pump of a gun that has one. It is locked until a shot, then follows the second hand. An open port with a shell in it says it is time.</summary>
    [DefaultExecutionOrder(60)]
    public sealed class PumpAction : MonoBehaviour
    {
        // How far the pump can slide before it meets the rest of the gun.
        const float MaxTravel = 0.09f;

        [SerializeField] Gun gun;
        [SerializeField] Transform pump;
        [SerializeField] GameObject openPort;
        [SerializeField] AudioSource source;
        [SerializeField] AudioClip back;
        [SerializeField] AudioClip forward;

        EventBus events;
        PumpGesture gesture;
        Hand lastSupport;
        Vector3 pumpHome;

        public AudioClip[] Clips => new[] { back, forward };

        public void Configure(Gun owner, Transform slidingPump, GameObject portWithShell, AudioSource speaker, AudioClip backClip, AudioClip forwardClip)
        {
            gun = owner;
            pump = slidingPump;
            openPort = portWithShell;
            source = speaker;
            back = backClip;
            forward = forwardClip;
        }

        void Start()
        {
            pumpHome = pump.localPosition;
            gesture = new PumpGesture(gun.Runner.Content.Controls);
            events = gun.Runner.Hunt.Events;
            events.Subscribe<WeaponPumped>(OnPumped);
        }

        void OnDestroy() => events?.Unsubscribe<WeaponPumped>(OnPumped);

        void OnPumped(WeaponPumped pumped)
        {
            if (pumped.Weapon == gun.Weapon.Id) Clack(forward, gun.Runner.Content.Controls.reloadVibration);
        }

        void Update()
        {
            // Another hand, or none, is somewhere else. That is not a pull.
            if (gun.Support != lastSupport) gesture.Reset();
            lastSupport = gun.Support;

            if (gun.Holder == null || !gun.Weapon.NeedsPump) gesture.Reset();
            else Follow(gesture.Step(Reach()));

            pump.localPosition = pumpHome + Vector3.back * Mathf.Min(gesture.Travel, MaxTravel);
            openPort.SetActive(gun.Weapon.NeedsPump);
        }

        void Follow(PumpStep step)
        {
            if (step == PumpStep.Back) Clack(back, gun.Runner.Content.Controls.clickVibration);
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
