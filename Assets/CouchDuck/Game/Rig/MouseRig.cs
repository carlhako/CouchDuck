using UnityEngine;
using UnityEngine.InputSystem;

namespace CouchDuck.Game.Rig
{
    /// <summary>Flat-screen stand-in for the headset. The view stays still and the hand points at the cursor.</summary>
    public sealed class MouseRig : MonoBehaviour
    {
        [SerializeField] Camera view;
        [SerializeField] Transform hand;

        public void Configure(Camera viewCamera, Transform handTransform)
        {
            view = viewCamera;
            hand = handTransform;
        }

        void Update()
        {
            if (Mouse.current == null) return;
            var ray = view.ScreenPointToRay(Mouse.current.position.ReadValue());
            hand.rotation = Quaternion.LookRotation(ray.direction, Vector3.up);
        }
    }
}
