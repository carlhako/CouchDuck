using UnityEngine;
using UnityEngine.InputSystem;

namespace CouchDuck.Game.Rig
{
    /// <summary>
    /// Flat-screen stand-in for the headset. The view stays still and the hand points at the cursor.
    /// Left click fires, right click pumps, and held down it steadies the gun like a second hand would.
    /// R reloads, E lets go of the gun or takes it again, F holds it up to the eye or lowers it. Starts with a gun in hand.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class MouseRig : MonoBehaviour
    {
        // The hand sits below and beside the eye. Aiming at a point this far along makes shots meet the cursor.
        const float AimDistance = 30f;
        // Puts a scope right in the line of sight, seen from the eye.
        static readonly Vector3 RaisedAt = new Vector3(0f, -0.12f, 0.22f);

        [SerializeField] Camera view;
        [SerializeField] Hand hand;

        readonly MouseFlick flick = new MouseFlick();
        readonly MousePump pump = new MousePump();
        bool holding = true;
        bool raised;
        Vector3 loweredAt;

        public void Configure(Camera viewCamera, Hand mouseHand)
        {
            view = viewCamera;
            hand = mouseHand;
        }

        void Awake() => loweredAt = hand.transform.localPosition;

        void Update()
        {
            var keys = Keyboard.current;
            if (keys != null && keys.fKey.wasPressedThisFrame) raised = !raised;
            if (keys != null && keys.eKey.wasPressedThisFrame) holding = !holding;
            if (keys != null && keys.rKey.wasPressedThisFrame) flick.Start();

            var mouse = Mouse.current;
            if (mouse != null && mouse.rightButton.wasPressedThisFrame) pump.Start();
            hand.Feed(holding, mouse != null && mouse.leftButton.wasPressedThisFrame, mouse != null && mouse.leftButton.isPressed,
                pump.Step(Time.deltaTime), mouse != null && mouse.rightButton.isPressed);
            if (mouse != null) Point(mouse.position.ReadValue());
        }

        void Point(Vector2 cursor)
        {
            var sight = view.ScreenPointToRay(cursor);
            if (raised) hand.transform.position = view.transform.position + Quaternion.LookRotation(sight.direction) * RaisedAt;
            else hand.transform.localPosition = loweredAt;
            var way = raised ? sight.direction : sight.GetPoint(AimDistance) - hand.transform.position;
            var angles = Quaternion.LookRotation(way).eulerAngles;
            var pitch = flick.Bend(-Mathf.DeltaAngle(0f, angles.x), Time.deltaTime);
            hand.transform.rotation = Quaternion.Euler(-pitch, angles.y, 0f);
        }
    }
}
