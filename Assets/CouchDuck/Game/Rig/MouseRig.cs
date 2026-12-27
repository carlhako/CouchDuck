using UnityEngine;
using UnityEngine.InputSystem;

namespace CouchDuck.Game.Rig
{
    /// <summary>
    /// Flat-screen stand-in for the headset. The view stays still and the hand points at the cursor.
    /// Left click fires, R reloads, E lets go of the gun or takes it again. Starts with a gun in hand.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class MouseRig : MonoBehaviour
    {
        // The hand sits below and beside the eye. Aiming at a point this far along makes shots meet the cursor.
        const float AimDistance = 30f;

        [SerializeField] Camera view;
        [SerializeField] Hand hand;

        readonly MouseFlick flick = new MouseFlick();
        bool holding = true;

        public void Configure(Camera viewCamera, Hand mouseHand)
        {
            view = viewCamera;
            hand = mouseHand;
        }

        void Update()
        {
            var keys = Keyboard.current;
            if (keys != null && keys.eKey.wasPressedThisFrame) holding = !holding;
            if (keys != null && keys.rKey.wasPressedThisFrame) flick.Start();

            var mouse = Mouse.current;
            hand.Feed(holding, mouse != null && mouse.leftButton.wasPressedThisFrame);
            if (mouse != null) Point(mouse.position.ReadValue());
        }

        void Point(Vector2 cursor)
        {
            var target = view.ScreenPointToRay(cursor).GetPoint(AimDistance);
            var angles = Quaternion.LookRotation(target - hand.transform.position).eulerAngles;
            var pitch = flick.Bend(-Mathf.DeltaAngle(0f, angles.x), Time.deltaTime);
            hand.transform.rotation = Quaternion.Euler(-pitch, angles.y, 0f);
        }
    }
}
