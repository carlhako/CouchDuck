using System;
using CouchDuck.Core.Ducks;
using CouchDuck.Game.World;
using UnityEngine;
using Random = UnityEngine.Random;

namespace CouchDuck.Game.Ducks
{
    /// <summary>One duck you can see, hear and shoot. Reused for the next duck once it is gone.</summary>
    public sealed class DuckView : MonoBehaviour
    {
        const float FlapsPerSecond = 4f;
        const float FlapDegrees = 38f;
        // Hit but not dead: it rolls from side to side this long, this far at first, and this many times a second.
        const float FlinchSeconds = 0.6f, FlinchDegrees = 32f, FlinchesPerSecond = 5f;
        // Something huge does everything slower and less far, and sinks more than it falls.
        const float HugeFlaps = 0.22f, HugeFlapDegrees = 20f, HugeFlinchDegrees = 7f, HugeGravity = 4.2f;

        static readonly int BaseColour = Shader.PropertyToID("_BaseColor");
        static readonly Color Ice = new Color(0.65f, 0.95f, 1f), Soot = new Color(0.24f, 0.2f, 0.18f);

        [SerializeField] string type;
        [SerializeField] DuckTarget target;
        [SerializeField] Transform leftWing;
        [SerializeField] Transform rightWing;
        [SerializeField] AudioSource voice;
        [SerializeField] AudioClip[] quacks;
        [SerializeField] Renderer iceBlock;
        [SerializeField] float bulk = 1f;
        [SerializeField] Vector3 hatch;

        IRoute path;
        // Where it is in a swarm. Null for a duck that flies its own way.
        Func<(Vector3 at, Quaternion facing, float size)> place;
        float speed;
        float flown;
        float flap;
        float nextQuack;
        Tumble tumble;
        float fallen;
        float frozenFor;
        float slowTo;
        bool burning;
        float flinch;

        public string Type => type;
        public AudioClip[] Quacks => quacks;
        public Transform[] Wings => new[] { leftWing, rightWing };
        public int Duck => target.Duck;
        /// <summary>The middle of its head, in the world.</summary>
        public Vector3 Head => target.Head;
        /// <summary>Where the last bullet hit it. Only for a boss.</summary>
        public Vector3 HitAt => target.HitAt;
        /// <summary>The birds around a boss that is a swarm. Null for every other duck.</summary>
        public Crowd Crowd { get => target.Crowd; set => target.Crowd = value; }
        /// <summary>Specials do nothing to it.</summary>
        public bool Thick => target.Thick;
        /// <summary>Where a hit shows: in its middle, or for a crowd at the bird that got it.</summary>
        public Vector3 HitPlace => Crowd != null || Thick ? HitAt : transform.position;
        /// <summary>It came to lead a swarm.</summary>
        public bool Leads { get; set; }
        /// <summary>It flies along with a swarm and not its own way.</summary>
        public bool Follows => place != null;
        /// <summary>Only for show, Core decides what the fire does.</summary>
        public bool Burning
        {
            get => burning;
            set
            {
                burning = value;
                if (!value || Charred) return;
                Charred = true;
                Paint();
            }
        }
        /// <summary>Has been on fire. It stays black, also when the fire is out.</summary>
        public bool Charred { get; private set; }
        /// <summary>In a block of ice, which lasts until it melts, or breaks on the ground.</summary>
        public bool InIce => frozenFor > 0f;
        public Renderer IceBlock => iceBlock;
        /// <summary>How many times longer than a real duck it is. Fire, splashes and feathers grow along with it.</summary>
        public float Bulk => bulk;
        /// <summary>Where the ducks inside a boss come out, in the world.</summary>
        public Vector3 Hatch => transform.TransformPoint(hatch);
        /// <summary>On its way to a gun it wants to steal.</summary>
        public bool SwoopsIn => path is Swoop;
        bool Huge => bulk > 2f;
        /// <summary>Which way it moves and how fast, in metres per second.</summary>
        public Vector3 Speed { get; private set; }
        float Pace => InIce ? slowTo : 1f;
        /// <summary>Dropped, and not on the ground yet.</summary>
        public bool Tumbling => fallen < tumble.LandsAfter;
        /// <summary>Shot down, whether it still falls or lies there already.</summary>
        public bool Dropped { get; private set; }
        /// <summary>Fell in the lake, or will. Only for a dropped duck.</summary>
        public bool InWater => tumble.InWater;

        public void Configure(string duckType, DuckTarget duckTarget, Transform left, Transform right, AudioSource source, AudioClip[] quackClips)
        {
            type = duckType;
            target = duckTarget;
            leftWing = left;
            rightWing = right;
            voice = source;
            quacks = quackClips;
        }

        /// <param name="block">Around the duck, switched off.</param>
        public void SetIce(Renderer block) => iceBlock = block;

        /// <param name="timesLonger">Than a real duck.</param>
        /// <param name="hatchPlace">Where the ducks inside it come out, or what it drops.</param>
        public void SetBulk(float timesLonger, Vector3 hatchPlace) => (bulk, hatch) = (timesLonger, hatchPlace);

        public void Launch(int duck, IRoute route, float metresPerSecond)
        {
            target.Duck = duck;
            target.Solid = true;
            target.Falling = Dropped = false;
            path = route;
            place = null;
            speed = metresPerSecond;
            flown = 0f;
            flap = Random.value;
            nextQuack = Random.Range(0.3f, 1.5f);
            flinch = 0f;
            Burning = Charred = false;
            Thaw();
            Pose();
            Speed = Vector3.zero;
            gameObject.SetActive(true);
        }

        /// <summary>Flies along with a swarm from now on.</summary>
        public void Follow(Func<(Vector3 at, Quaternion facing, float size)> placeInSwarm)
        {
            place = placeInSwarm;
            Pose();
        }

        /// <summary>Leaves the swarm, and goes its own way from where it is.</summary>
        public void FlyOff(FlightDef flight)
        {
            place = null;
            path = new FlightPath(flight, Duck, transform.position, grown: true);
            flown = 0f;
        }

        /// <summary>A thief is done here, with a gun or without.</summary>
        public void GetAway(FlightDef flight)
        {
            path = new Getaway(flight, Duck, path.At(flown), path.SizeAt(flown));
            flown = 0f;
        }

        /// <summary>Speeds off along the same path with a parting quack.</summary>
        public void Flee(float metresPerSecond)
        {
            speed = Mathf.Max(speed, metresPerSecond);
            nextQuack = Random.Range(0f, 0.4f);
        }

        /// <summary>Beaten, but it will be back. Nothing can hit it any more.</summary>
        public void Retreat(float metresPerSecond)
        {
            target.Solid = false;
            Flinch();
            Flee(metresPerSecond);
        }

        /// <summary>That hurt, but it flies on: a wobble and an angry quack.</summary>
        public void Flinch()
        {
            flinch = FlinchSeconds;
            nextQuack = 0f;
        }

        /// <summary>Makes itself heard right away.</summary>
        public void Call() => nextQuack = 0f;

        /// <summary>No quacks for this long, because it has something else to say.</summary>
        public void Hush(float seconds) => nextQuack = Mathf.Max(nextQuack, seconds);

        /// <summary>Turns to ice and hardly moves for a while.</summary>
        public void Freeze(float seconds, float shareOfSpeed)
        {
            (frozenFor, slowTo) = (seconds, shareOfSpeed);
            Paint();
        }

        public void Thaw()
        {
            frozenFor = 0f;
            Paint();
        }

        void Paint()
        {
            iceBlock.enabled = InIce;
            var colour = InIce || Charred ? new MaterialPropertyBlock() : null;
            colour?.SetColor(BaseColour, InIce ? Ice : Soot);
            foreach (var part in GetComponentsInChildren<Renderer>(true))
                if (part != iceBlock) part.SetPropertyBlock(colour);
        }

        /// <returns>True once it has reached the end of its flight.</returns>
        public bool Fly(float seconds)
        {
            if (!Follows) flown += speed * Pace * seconds;
            flap += FlapsPerSecond * (Huge ? HugeFlaps : 1f) * Pace * seconds;
            flinch = Mathf.Max(0f, flinch - seconds);
            if (InIce && (frozenFor -= seconds) <= 0f) Thaw();
            var before = transform.position;
            Pose();
            Move(before, seconds);

            nextQuack -= seconds;
            // The quacks of a huge one are long, and two at a time are only noise.
            if (nextQuack <= 0f && !(Huge && voice.isPlaying))
            {
                nextQuack = Random.Range(1.5f, 4f);
                voice.pitch = Random.Range(0.9f, 1.15f);
                voice.PlayOneShot(quacks[Random.Range(0, quacks.Length)]);
            }

            return !Follows && flown >= path.Length;
        }

        /// <summary>Shot. Goes limp and falls from where it is, still carried along by its own speed.</summary>
        public void Drop(Lake lake)
        {
            target.Falling = Dropped = true;
            place = null;
            // Huge: the nose goes down first.
            var spin = Huge ? new Vector3(Random.Range(14f, 20f), 0f, Random.Range(-12f, 12f))
                : new Vector3(Random.Range(300f, 540f), Random.Range(-90f, 90f), Random.Range(-150f, 150f));
            tumble = Tumble.Onto(lake, transform.position, transform.rotation, transform.forward * (speed * Pace), spin,
                Tumble.LyingHeight * bulk, Huge ? HugeGravity : Tumble.Gravity);
            fallen = 0f;
        }

        /// <returns>True in the one frame it hits the ground or the water.</returns>
        public bool Fall(float seconds)
        {
            var wasInAir = fallen < tumble.LandsAfter;
            fallen += seconds;
            var inAir = fallen < tumble.LandsAfter;
            if (!inAir) target.Solid = false;

            var before = transform.position;
            var pose = tumble.At(fallen);
            transform.SetPositionAndRotation(pose.position, pose.rotation);
            Move(before, seconds);
            // Flung up and fluttering on the way down, flopped out flat when it lies there.
            Spread(inAir ? 60f + 20f * Mathf.Sin(fallen * (Huge ? 12f : 35f)) : 8f);
            return wasInAir && !inAir;
        }

        void Move(Vector3 before, float seconds) => Speed = seconds > 0f ? (transform.position - before) / seconds : Vector3.zero;

        void Pose()
        {
            var (at, facing, size) = Follows ? place() : (path.At(flown).position, path.At(flown).rotation, path.SizeAt(flown));
            var roll = Mathf.Sin((FlinchSeconds - flinch) * FlinchesPerSecond * 2f * Mathf.PI) * (Huge ? HugeFlinchDegrees : FlinchDegrees) * flinch / FlinchSeconds;
            transform.SetPositionAndRotation(at, facing * Quaternion.Euler(0f, 0f, roll));
            transform.localScale = Vector3.one * size;

            Spread(Mathf.Sin(flap * 2f * Mathf.PI) * (Huge ? HugeFlapDegrees : FlapDegrees));
        }

        void Spread(float wingDegrees)
        {
            leftWing.localRotation = Quaternion.Euler(0f, 0f, -wingDegrees);
            rightWing.localRotation = Quaternion.Euler(0f, 0f, wingDegrees);
        }
    }
}
