using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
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
        InputAction tracked;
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
            tracked = new InputAction("Head tracked", InputActionType.Button, "<XRHMD>/isTracked");
        }

        void OnEnable()
        {
            recentre.Enable();
            tracked.Enable();
            SubsystemManager.GetSubsystems(inputs);
            foreach (var input in inputs) input.trackingOriginUpdated += OnTrackingOriginUpdated;
        }

        void OnDisable()
        {
            foreach (var input in inputs) input.trackingOriginUpdated -= OnTrackingOriginUpdated;
            recentre.Disable();
            tracked.Disable();
        }

        void OnDestroy()
        {
            recentre.Dispose();
            tracked.Dispose();
        }

        void OnTrackingOriginUpdated(XRInputSubsystem _) => recentreWanted = true;

        void LateUpdate()
        {
            if (!recentreWanted || !tracked.IsPressed()) return;
            recentreWanted = false;
            var headPose = new Pose(head.localPosition, head.localRotation);
            var space = SeatAlignment.TrackingSpaceFor(headPose, new Pose(eyePoint.position, eyePoint.rotation));
            trackingSpace.SetPositionAndRotation(space.position, space.rotation);
        }
    }
}
