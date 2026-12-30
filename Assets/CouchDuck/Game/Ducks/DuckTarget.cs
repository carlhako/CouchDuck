using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>Marks something that can be shot, and says which Core duck it is.</summary>
    public sealed class DuckTarget : MonoBehaviour
    {
        // More than any gun helps with aiming, because it is already sure that something was hit.
        const float CrowdHelp = 0.8f;

        [SerializeField] Vector3 head;
        [SerializeField] float headRadius;
        [SerializeField] Vector3[] targets = new Vector3[0];
        [SerializeField] float targetRadius;
        [SerializeField] bool thick;

        // In its own measures, so it flies along. The one in a crowd stays where it was.
        Vector3 hit, hitInCrowd;

        public int Duck { get; set; }
        /// <summary>The middle of its head, in the world.</summary>
        public Vector3 Head => transform.TransformPoint(head);
        /// <summary>For a boss that is a swarm: the birds that fly around it. They are what a bullet hits, not the shape of this duck. Null for every other duck.</summary>
        public Crowd Crowd { get; set; }
        /// <summary>The middle and size of its head as the builder set it, for a duck at full size.</summary>
        public (Vector3 middle, float radius) HeadShape => (head, headRadius);
        /// <summary>Dropped and on its way down. It can be shot again, but never catches a bullet meant for a living duck.</summary>
        public bool Falling { get; set; }
        /// <summary>Off for a duck that lies on the ground.</summary>
        public bool Solid
        {
            set
            {
                foreach (var part in GetComponentsInChildren<Collider>()) part.enabled = value;
            }
        }

        /// <summary>The targets on an airship as the builder set them. Empty for every other duck.</summary>
        public (Vector3[] middles, float radius) Targets => (targets, targetRadius);
        /// <summary>Feathers that bullets and specials do not get through, on a boss that honks. The builder sets it.</summary>
        public bool Thick { get => thick; set => thick = value; }
        /// <summary>Where the last bullet hit it, in the world. Only for a boss, on any other duck you would not see the difference.</summary>
        public Vector3 HitAt => Crowd != null ? hitInCrowd : transform.TransformPoint(hit);

        public void Configure(Vector3 headMiddle, float radius) => (head, headRadius) = (headMiddle, radius);
        public void SetTargets(Vector3[] middles, float radius) => (targets, targetRadius) = (middles, radius);

        /// <summary>Does this shot go through the head, or one of the targets of an airship? Only ask about a duck that it hit.</summary>
        /// <param name="helpRadius">Metres a shot may miss it by.</param>
        public bool IsHeadshot(Ray aim, float helpRadius)
        {
            if (targets.Length == 0) return Passes(aim, Head, headRadius, helpRadius);
            foreach (var target in targets)
            {
                // The ones on the far side are behind nine metres of duck.
                var outwards = transform.TransformDirection(target.x, target.y, 0f);
                if (Vector3.Dot(outwards, aim.direction) < 0f && Passes(aim, transform.TransformPoint(target), targetRadius, helpRadius)) return true;
            }

            return false;
        }

        bool Passes(Ray aim, Vector3 middle, float radius, float helpRadius) =>
            Vector3.Cross(aim.direction, middle - aim.origin).magnitude <= radius * transform.lossyScale.x + helpRadius;

        /// <summary>Call before telling Core about a hit.</summary>
        public void NoteHit(Ray aim)
        {
            if (Crowd != null) hitInCrowd = aim.GetPoint(Crowd.Meets(aim, CrowdHelp, 1000f, out var distance) ? distance : Vector3.Distance(aim.origin, transform.position));
            if (targets.Length == 0 && !thick) return;
            var nearest = float.MaxValue;
            // A shot that only got it thanks to the aim help has no real place, so it takes the nearest one.
            var hull = GetComponent<Collider>();
            var at = hull.ClosestPoint(aim.GetPoint(Vector3.Distance(aim.origin, transform.position)));
            foreach (var part in GetComponentsInChildren<Collider>())
            {
                if (!part.Raycast(aim, out var found, 1000f) || found.distance >= nearest) continue;
                (nearest, at) = (found.distance, found.point);
            }

            hit = transform.InverseTransformPoint(at);
        }
    }
}
