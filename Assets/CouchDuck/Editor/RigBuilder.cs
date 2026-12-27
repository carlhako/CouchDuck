using CouchDuck.Game.Rig;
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
            var space = Child("Tracking space", root.transform);
            space.position = eye.position;

            var head = Child("Head", space);
            AddCamera(head.gameObject);
            Track(head, "<XRHMD>/centerEyePosition", "<XRHMD>/centerEyeRotation", "<XRHMD>/trackingState");
            Hand("Left hand", space, "<XRController>{LeftHand}");
            Hand("Right hand", space, "<XRController>{RightHand}");

            root.AddComponent<VrRig>().Configure(space, head, eye);
            return root;
        }

        public static GameObject BuildMouse(Transform eye)
        {
            var root = new GameObject("Mouse rig");
            root.SetActive(false);
            root.transform.SetPositionAndRotation(eye.position, eye.rotation);

            var camera = AddCamera(Child("View", root.transform).gameObject);
            camera.fieldOfView = 70f;
            var hand = Child("Hand", root.transform);
            hand.localPosition = new Vector3(0.25f, -0.25f, 0.5f);
            HandShape(hand);

            root.AddComponent<MouseRig>().Configure(camera, hand);
            return root;
        }

        static void Hand(string name, Transform space, string device)
        {
            var hand = Child(name, space);
            // Held at the grip, but turned like a pistol: the grip's own rotation points up along the handle.
            Track(hand, device + "/devicePosition", device + "/pointerRotation", device + "/trackingState");
            HandShape(hand);
        }

        static void HandShape(Transform hand)
        {
            var paint = BuildParts.Paint("Hand", new Color(0.85f, 0.85f, 0.87f));
            BuildParts.Box("Grip", hand, Vector3.zero, new Vector3(0.05f, 0.05f, 0.13f), paint);
            BuildParts.Box("Pointer", hand, new Vector3(0f, 0.01f, 0.1f), new Vector3(0.015f, 0.015f, 0.08f), paint);
        }

        static Camera AddCamera(GameObject target)
        {
            target.tag = "MainCamera";
            target.AddComponent<AudioListener>();
            var camera = target.AddComponent<Camera>();
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 400f;
            return camera;
        }

        static void Track(Transform target, string position, string rotation, string state)
        {
            var driver = target.gameObject.AddComponent<TrackedPoseDriver>();
            driver.positionInput = new InputActionProperty(new InputAction("Position", InputActionType.Value, position));
            driver.rotationInput = new InputActionProperty(new InputAction("Rotation", InputActionType.Value, rotation));
            driver.trackingStateInput = new InputActionProperty(new InputAction("State", InputActionType.Value, state));
        }

        static Transform Child(string name, Transform parent)
        {
            var child = new GameObject(name).transform;
            child.SetParent(parent, false);
            return child;
        }
    }
}
