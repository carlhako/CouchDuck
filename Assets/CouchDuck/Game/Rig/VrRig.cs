using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR;

namespace CouchDuck.Game.Rig
{
    /// <summary>
    /// Seats the headset on the couch. Recentres when tracking starts, when the headset's own
    /// recentre is used, and when either thumbstick is clicked. Never moves the view otherwise.
    /// </summary>
    public sealed class VrRig : MonoBehaviour
    {
        [SerializeField] Transform trackingSpace;
        [SerializeField] Transform head;
        [SerializeField] Transform eyePoint;

        readonly List<XRInputSubsystem> inputs = new List<XRInputSubsystem>();
        InputAction recentre;
        bool recentreWanted = true;

        public void Configure(Transform space, Transform headTransform, Transform eye)
        {
            trackingSpace = space;
            head = headTransform;
            eyePoint = eye;
        }

        void Awake()
        {
            recentre = new InputAction("Recentre", InputActionType.Button);
            recentre.AddBinding("<XRController>{LeftHand}/{Primary2DAxisClick}");
            recentre.AddBinding("<XRController>{RightHand}/{Primary2DAxisClick}");
            recentre.performed += _ => recentreWanted = true;
        }

        void OnEnable()
        {
            recentre.Enable();
            SubsystemManager.GetSubsystems(inputs);
            foreach (var input in inputs) input.trackingOriginUpdated += OnTrackingOriginUpdated;
        }

        void OnDisable()
        {
            foreach (var input in inputs) input.trackingOriginUpdated -= OnTrackingOriginUpdated;
            recentre.Disable();
        }

        void OnDestroy() => recentre.Dispose();

        /// <summary>
        /// Asks the headset itself. An InputAction only hears tracking start, so when it missed that, for example because
        /// it was reset while you were playing, recentring was dead until the next start of the game.
        /// </summary>
        public static bool HeadIsTracked()
        {
            var headset = InputSystem.GetDevice<XRHMD>();
            return headset != null && headset.isTracked.isPressed;
        }

        void OnTrackingOriginUpdated(XRInputSubsystem _) => recentreWanted = true;

        void LateUpdate()
        {
            if (!recentreWanted || !HeadIsTracked()) return;
            recentreWanted = false;
            var headPose = new Pose(head.localPosition, head.localRotation);
            var space = SeatAlignment.TrackingSpaceFor(headPose, new Pose(eyePoint.position, eyePoint.rotation));
            trackingSpace.SetPositionAndRotation(space.position, space.rotation);
        }
    }
}
