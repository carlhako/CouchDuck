using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core;
using CouchDuck.Game.Boot;
using CouchDuck.Game.World;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>
    /// Shows a boss that is a swarm. To Core and DuckFlock it is a single duck, which nobody sees. This puts the crowd around it,
    /// gives the leaders their places, and lets birds fall for every bit of health it loses.
    /// </summary>
    public sealed class CrowdBoss : MonoBehaviour
    {
        const float FlapDegrees = 42f;
        // The ones further from the shot fall a bit later, as if they bumped into each other. In seconds per metre.
        const float BumpSeconds = 0.09f;
        const int FeathersEach = 2;

        [SerializeField] HuntRunner runner;
        [SerializeField] DuckFlock flock;
        [SerializeField] Lake lake;
        [SerializeField] Feathers feathers;
        [SerializeField] string type;
        [SerializeField] Mesh[] parts;
        [SerializeField] Vector3[] hinges;
        [SerializeField] Material material;
        [SerializeField] float birdSize;

        readonly List<Crowd.Bird> taken = new List<Crowd.Bird>();
        readonly CrowdBodies bodies = new CrowdBodies();
        CrowdDrawer drawer;
        EventBus events;
        DuckView boss;
        // By their place in the shape. Null where one is missing.
        DuckView[] leaders;
        bool beaten;

        public string Type => type;
        public Material Material => material;
        public Mesh[] Parts => parts;
        public Crowd Crowd { get; private set; }
        public int Bodies => bodies.Count;
        public bool Up => boss != null;

        public event Action<Vector3> Formed, Broke, Beaten;
        /// <summary>A shot got into the crowd: where, and how many birds that cost.</summary>
        public event Action<Vector3, int> Hit;
        /// <summary>A dead bird hits the water, or the ground if it is false.</summary>
        public event Action<Vector3, bool> Landed;

        public void Configure(HuntRunner huntRunner, DuckFlock duckFlock, Lake ground, Feathers duckFeathers, string duckType)
        {
            runner = huntRunner;
            flock = duckFlock;
            lake = ground;
            feathers = duckFeathers;
            type = duckType;
        }

        /// <param name="meshes">Body, left wing and right wing of one bird.</param>
        /// <param name="turnAround">Where each of them is in the model.</param>
        public void SetLooks(Mesh[] meshes, Vector3[] turnAround, Material paint, float size)
        {
            parts = meshes;
            hinges = turnAround;
            material = paint;
            birdSize = size;
        }

        void Awake()
        {
            var swarm = runner.ReadContent().Duck(type).swarm;
            Crowd = new Crowd(swarm.shapes.Select(shape => new CrowdShape(shape, swarm.birds, swarm.width)).ToArray(), swarm.birds, swarm.leaders);
            leaders = new DuckView[swarm.leaders];
            drawer = new CrowdDrawer(parts, hinges, material, birdSize);
            bodies.Landed += (at, water) => Landed?.Invoke(at, water);
        }

        void OnEnable()
        {
            flock.Launched += OnLaunched;
            flock.Popped += OnPopped;
        }

        void OnDisable()
        {
            flock.Launched -= OnLaunched;
            flock.Popped -= OnPopped;
        }

        void Start()
        {
            events = runner.Hunt.Events;
            events.Subscribe<LevelStarted>(OnLevelStarted);
            events.Subscribe<SwarmFormed>(OnFormed);
            events.Subscribe<SwarmBroke>(OnBroke);
            events.Subscribe<DuckHit>(OnHit);
            events.Subscribe<BossDrivenOff>(OnDrivenOff);
            events.Subscribe<DuckEscaped>(OnEscaped);
        }

        void OnDestroy()
        {
            if (events == null) return;
            events.Unsubscribe<LevelStarted>(OnLevelStarted);
            events.Unsubscribe<SwarmFormed>(OnFormed);
            events.Unsubscribe<SwarmBroke>(OnBroke);
            events.Unsubscribe<DuckHit>(OnHit);
            events.Unsubscribe<BossDrivenOff>(OnDrivenOff);
            events.Unsubscribe<DuckEscaped>(OnEscaped);
        }

        void OnLevelStarted(LevelStarted _)
        {
            bodies.Clear();
            Crowd.Clear();
            boss = null;
        }

        void OnLaunched(DuckView duck)
        {
            if (duck.Type == type)
            {
                (boss, beaten) = (duck, false);
                duck.Crowd = Crowd;
                Crowd.Arrive(Course());
            }
            else if (duck.Leads && boss != null)
            {
                var place = Array.FindIndex(leaders, leader => leader == null || !leader.Follows);
                if (place < 0) return;
                leaders[place] = duck;
                duck.Follow(() => Crowd.Leader(place));
            }
        }

        void OnFormed(SwarmFormed formed)
        {
            if (!IsBoss(formed.Duck)) return;
            Crowd.Form(formed.Shape);
            Formed?.Invoke(boss.transform.position);
        }

        void OnBroke(SwarmBroke broke)
        {
            if (!IsBoss(broke.Duck)) return;
            Crowd.Break();
            Broke?.Invoke(boss.transform.position);
        }

        void OnHit(DuckHit hit)
        {
            if (!IsBoss(hit.Duck)) return;
            var swarm = runner.Content.Duck(type);
            taken.Clear();
            Crowd.Take(boss.HitPlace, Crowd.Count - (swarm.swarm.birds - swarm.health + hit.HealthLeft), taken);
            foreach (var bird in taken)
            {
                var facing = bird.Facing(Vector3.zero);
                bodies.Add(lake, bird.At, facing, bird.Speed, Vector3.Distance(bird.At, boss.HitPlace) * BumpSeconds);
                feathers.Throw(type, bird.At, facing * Vector3.forward, FeathersEach, 4f);
            }

            Hit?.Invoke(boss.HitPlace, taken.Count);
        }

        // For good. What is left of it goes home.
        void OnPopped(DuckView duck)
        {
            if (duck != boss) return;
            Crowd.Leave();
            Beaten?.Invoke(duck.transform.position);
            LetGo();
            boss = null;
        }

        // It will be back, so they stay together, more or less.
        void OnDrivenOff(BossDrivenOff off)
        {
            if (!IsBoss(off.Duck)) return;
            beaten = true;
            Crowd.Break();
            Beaten?.Invoke(boss.transform.position);
            LetGo();
        }

        void OnEscaped(DuckEscaped escaped)
        {
            if (!IsBoss(escaped.Duck)) return;
            LetGo();
            Crowd.Clear();
            boss = null;
        }

        bool IsBoss(int duck) => boss != null && boss.Duck == duck;

        // There is nothing left to lead, so from here on they fly like any other duck.
        void LetGo()
        {
            for (var i = 0; i < leaders.Length; i++)
            {
                if (leaders[i] != null && leaders[i].Follows) leaders[i].FlyOff(runner.Content.Duck(leaders[i].Type).flight);
                leaders[i] = null;
            }
        }

        Crowd.Course Course() => new Crowd.Course { Middle = boss.transform.position, Speed = boss.Speed, Size = boss.transform.localScale.x };

        // After DuckFlock moved the boss.
        void LateUpdate()
        {
            // A beaten one is out of sight once DuckFlock puts it away.
            if (beaten && boss != null && !boss.gameObject.activeSelf)
            {
                Crowd.Clear();
                boss = null;
            }

            if (Crowd.Count > 0) Crowd.Step(boss != null ? Course() : Crowd.Now, Time.deltaTime);
            var size = Crowd.BirdSize;
            var course = Crowd.Now.Speed * 1.5f;
            for (var i = 0; i < Crowd.Count; i++)
            {
                var bird = Crowd[i];
                drawer.Add(bird.At, bird.Facing(course), size, Mathf.Sin(bird.Beat * 2f * Mathf.PI) * FlapDegrees);
            }

            bodies.Step(Time.deltaTime);
            bodies.Draw(drawer);
            drawer.Draw();
        }
    }
}
