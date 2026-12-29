using CouchDuck.Game.Rig;
using CouchDuck.Game.Weapons;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

namespace CouchDuck.Editor
{
    /// <summary>Builds the VR rig and the mouse rig. Both start switched off; GameBoot picks one.</summary>
    static class RigBuilder
    {
        public static GameObject BuildVr(Transform eye)
        {
            var root = new GameObject("VR rig");
            root.SetActive(false);
            var space = BuildParts.Child("Tracking space", root.transform);
            space.position = eye.position;

            var head = BuildParts.Child("Head", space);
            AddCamera(head.gameObject);
            Track(head, "<XRHMD>/centerEyePosition", "<XRHMD>/centerEyeRotation", "<XRHMD>/trackingState");
            VrHand("Left hand", space, "LeftHand");
            VrHand("Right hand", space, "RightHand");

            root.AddComponent<VrRig>().Configure(space, head, eye);
            return root;
        }

        public static GameObject BuildMouse(Transform eye)
        {
            var root = new GameObject("Mouse rig");
            root.SetActive(false);
            root.transform.SetPositionAndRotation(eye.position, eye.rotation);

            var camera = AddCamera(BuildParts.Child("View", root.transform).gameObject);
            camera.fieldOfView = 70f;
            var hand = MakeHand(BuildParts.Child("Hand", root.transform, new Vector3(0.25f, -0.25f, 0.5f)), true);

            root.AddComponent<MouseRig>().Configure(camera, hand);
            return root;
        }

        static void VrHand(string name, Transform space, string side)
        {
            var device = $"<XRController>{{{side}}}";
            var hand = BuildParts.Child(name, space);
            // Held at the grip, but turned like a pistol: the grip's own rotation points up along the handle.
            Track(hand, device + "/devicePosition", device + "/pointerRotation", device + "/trackingState");
            hand.gameObject.AddComponent<VrHandInput>().Configure(MakeHand(hand, false), side);
        }

        static Hand MakeHand(Transform root, bool reachesEverything)
        {
            var shape = BuildParts.Child("Empty hand", root);
            var paint = BuildParts.Paint("Hand", new Color(0.85f, 0.85f, 0.87f));
            BuildParts.Box("Grip", shape, Vector3.zero, new Vector3(0.05f, 0.05f, 0.13f), paint);
            BuildParts.Box("Pointer", shape, new Vector3(0f, 0.01f, 0.1f), new Vector3(0.015f, 0.015f, 0.08f), paint);
            var hand = root.gameObject.AddComponent<Hand>();
            hand.Configure(shape.gameObject, reachesEverything);
            root.gameObject.AddComponent<HandPointer>().Configure(hand);
            return hand;
        }

        static Camera AddCamera(GameObject target)
        {
            target.tag = "MainCamera";
            target.AddComponent<AudioListener>();
            var camera = target.AddComponent<Camera>();
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = FarViewBuilder.Sight;
            return camera;
        }

        static void Track(Transform target, string position, string rotation, string state)
        {
            var driver = target.gameObject.AddComponent<TrackedPoseDriver>();
            driver.positionInput = new InputActionProperty(new InputAction("Position", InputActionType.Value, position));
            driver.rotationInput = new InputActionProperty(new InputAction("Rotation", InputActionType.Value, rotation));
            driver.trackingStateInput = new InputActionProperty(new InputAction("State", InputActionType.Value, state));
        }
    }
}
