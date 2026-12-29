using CouchDuck.Game.Ducks;
using CouchDuck.Game.World;
using UnityEngine;

namespace CouchDuck.Game.Critters
{
    /// <summary>One little animal you can see and shoot. Stands on its origin, nose along +Z. Reused for the next one once it is gone.</summary>
    public sealed class CritterView : MonoBehaviour
    {
        // The body tips up when it jumps off and down when it lands, and the legs stretch out in the air.
        const float HopTilt = 16f, FrontSwing = 62f, BackSwing = 68f;
        const float SitTilt = 38f, PawsUp = 30f, LookDegrees = 14f, LookSpeed = 2.6f;
        // Half as thick as the model is wide, because it ends up on its side.
        const float LyingHeight = 0.14f;
        const float DropUp = 2.5f, DropAway = 2f;
        static readonly Quaternion OnItsSide = Quaternion.Euler(0f, 0f, 90f);

        [SerializeField] string type;
        [SerializeField] CritterTarget target;
        [SerializeField] Transform model;
        [SerializeField] Transform frontLegs;
        [SerializeField] Transform backLegs;
        [SerializeField] Vector3 middle;

        CritterPath path;
        float age;
        Tumble tumble;
        float fallen;

        public string Type => type;
        public int Critter => target.Critter;
        public Transform[] Legs => new[] { frontLegs, backLegs };
        /// <summary>The middle of its body, in the world.</summary>
        public Vector3 Middle => model.TransformPoint(middle);
        /// <summary>Lies or floats where it fell, for good.</summary>
        bool Settled => fallen > tumble.SettlesAfter && !tumble.InWater;
        /// <summary>Fell in the lake, or will. Only for one that was shot.</summary>
        public bool InWater => tumble.InWater;

        /// <param name="bodyMiddle">In the model.</param>
        public void Configure(string critterType, CritterTarget critterTarget, Transform critterModel, Transform front, Transform back, Vector3 bodyMiddle)
        {
            type = critterType;
            target = critterTarget;
            model = critterModel;
            frontLegs = front;
            backLegs = back;
            middle = bodyMiddle;
        }

        /// <param name="size">Times the size of the model.</param>
        public void Launch(int critter, float size, CritterPath critterPath)
        {
            transform.localScale = Vector3.one * size;
            target.Critter = critter;
            target.Solid = true;
            path = critterPath;
            age = 0f;
            Pose();
            gameObject.SetActive(true);
        }

        /// <returns>True once it is back in the ground.</returns>
        public bool Run(float seconds)
        {
            age += seconds;
            Pose();
            return age >= path.Length;
        }

        void Pose()
        {
            var now = path.At(age);
            transform.SetPositionAndRotation(now.Position, now.Facing);

            var inAir = Mathf.Sin(now.Hop * Mathf.PI);
            var tilt = -SitTilt * now.SitsUp - HopTilt * Mathf.Sin(now.Hop * 2f * Mathf.PI);
            var look = Quaternion.Euler(0f, LookDegrees * now.SitsUp * Mathf.Sin(age * LookSpeed), 0f);
            // Around the hips, so its back feet stay where they are.
            var hips = new Vector3(0f, 0f, backLegs.localPosition.z);
            var turn = look * Quaternion.Euler(tilt, 0f, 0f);
            model.SetLocalPositionAndRotation(hips - turn * hips, turn);
            // Negative swings a leg forward. When it sits up the back feet stay flat on the ground and the paws hang down.
            frontLegs.localRotation = Quaternion.Euler(-FrontSwing * inAir + PawsUp * now.SitsUp, 0f, 0f);
            backLegs.localRotation = Quaternion.Euler(BackSwing * inAir + SitTilt * now.SitsUp, 0f, 0f);
        }

        /// <summary>Shot. Flies up, tumbles, and comes down on its side.</summary>
        public void Drop(Lake lake)
        {
            target.Solid = false;
            // From here on it turns around its middle and not around its feet. That must not show.
            var start = Middle;
            var facing = transform.rotation * Quaternion.Inverse(OnItsSide);
            model.SetLocalPositionAndRotation(-(OnItsSide * middle), OnItsSide);
            frontLegs.localRotation = Quaternion.Euler(-FrontSwing, 0f, 0f);
            backLegs.localRotation = Quaternion.Euler(BackSwing, 0f, 0f);

            var away = new Vector3(start.x, 0f, start.z).normalized * DropAway;
            var spin = new Vector3(Random.Range(-500f, -300f), Random.Range(-90f, 90f), Random.Range(-200f, 200f));
            tumble = Tumble.Onto(lake, start, facing, away + Vector3.up * DropUp, spin, LyingHeight * transform.localScale.y);
            fallen = 0f;
            Fall(0f);
        }

        /// <returns>True in the one frame it hits the ground or the water.</returns>
        public bool Fall(float seconds)
        {
            if (Settled) return false;
            var wasInAir = fallen < tumble.LandsAfter;
            fallen += seconds;
            var pose = tumble.At(fallen);
            transform.SetPositionAndRotation(pose.position, pose.rotation);
            return wasInAir && fallen >= tumble.LandsAfter;
        }
    }
}
