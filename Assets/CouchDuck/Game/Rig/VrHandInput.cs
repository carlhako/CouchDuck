using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.InputSystem.XR;

namespace CouchDuck.Game.Rig
{
    /// <summary>Feeds one motion controller into its Hand: squeeze to hold, trigger to fire, vibration back out.</summary>
    [DefaultExecutionOrder(-100)]
    public sealed class VrHandInput : MonoBehaviour
    {
        [SerializeField] Hand hand;
        [SerializeField] string side;

        InputAction grab;
        InputAction trigger;

        /// <param name="controllerSide">LeftHand or RightHand.</param>
        public void Configure(Hand target, string controllerSide)
        {
            hand = target;
            side = controllerSide;
        }

        void Awake()
        {
            grab = new InputAction("Grab", InputActionType.Button, $"<XRController>{{{side}}}/{{GripButton}}");
            trigger = new InputAction("Trigger", InputActionType.Button, $"<XRController>{{{side}}}/{{Trigger}}");
        }

        void OnEnable()
        {
            grab.Enable();
            trigger.Enable();
            hand.Vibrated += Vibrate;
        }

        void OnDisable()
        {
            hand.Vibrated -= Vibrate;
            grab.Disable();
            trigger.Disable();
        }

        void OnDestroy()
        {
            grab.Dispose();
            trigger.Dispose();
        }

        void Update() => hand.Feed(grab.IsPressed(), trigger.WasPressedThisFrame(), trigger.IsPressed());

        void Vibrate(float strength, float seconds) =>
            InputSystem.GetDevice<XRControllerWithRumble>(new InternedString(side))?.SendImpulse(strength, seconds);
    }
}
