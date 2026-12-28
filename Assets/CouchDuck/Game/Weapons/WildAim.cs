using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>
    /// How a gun climbs and wanders when you keep firing it with one hand. The first shot is true, a long burst is not,
    /// and it calms down when you stop. Turns only the gun, never the view.
    /// </summary>
    public sealed class WildAim
    {
        const float HeatPerShot = 0.3f;
        const float CalmSeconds = 0.8f;
        // How quickly the barrel follows a push. Short enough to feel like a jolt, long enough to see it move.
        const float PushSeconds = 0.05f;

        readonly float wildDegrees;
        Vector2 push;
        Vector2 off;
        float heat;

        public WildAim(float wildDegrees) => this.wildDegrees = wildDegrees;

        /// <summary>Any way but down, because guns climb.</summary>
        public static Vector2 RandomPush()
        {
            var push = Random.insideUnitCircle;
            return new Vector2(push.x, Mathf.Abs(push.y));
        }

        /// <param name="newPush">Which way this shot throws the barrel: right, then up. At most 1 long.</param>
        public void Shoot(Vector2 newPush)
        {
            heat = Mathf.Min(1f, heat + HeatPerShot);
            push = newPush;
        }

        /// <summary>A second hand has it under control.</summary>
        public void Steady()
        {
            heat = 0f;
            push = off = Vector2.zero;
        }

        /// <summary>How far the gun is turned away from where the hand points.</summary>
        public Quaternion Step(float seconds)
        {
            heat = Mathf.Max(0f, heat - seconds / CalmSeconds);
            off = Vector2.Lerp(off, push * heat, 1f - Mathf.Exp(-seconds / PushSeconds));
            return Quaternion.Euler(-off.y * wildDegrees, off.x * wildDegrees, 0f);
        }
    }
}
