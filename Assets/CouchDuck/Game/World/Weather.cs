using System;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Game.Boot;
using UnityEngine;
using Random = UnityEngine.Random;

namespace CouchDuck.Game.World
{
    /// <summary>Shows the look of the level you play. It stays until another level begins, and changes slowly.</summary>
    public sealed class Weather : MonoBehaviour
    {
        const float ChangeSeconds = 3f;
        static readonly int Bolt = Shader.PropertyToID("_Bolt");

        [SerializeField] HuntRunner runner;
        [SerializeField] Light sun;

        EventBus events;
        LookDef goal;
        Look from, to;
        float changing = 1f;
        float untilLightning;
        float flashAge = FlashMotion.Seconds;

        /// <summary>What you see now.</summary>
        public Look Now { get; private set; }

        /// <summary>Lightning. Which way it is, in degrees to the right, and how many metres away.</summary>
        public event Action<float, float> Struck;

        public void Configure(HuntRunner huntRunner, Light light)
        {
            runner = huntRunner;
            sun = light;
        }

        void Start()
        {
            // The shaders forget everything when the game stops.
            Switch(runner.Content.Levels[0].look);
            changing = 1f;
            Now = to;
            LookPaint.Show(Now, sun);
            events = runner.Hunt.Events;
            events.Subscribe<LevelStarted>(OnLevel);
        }

        void OnDestroy() => events?.Unsubscribe<LevelStarted>(OnLevel);

        void OnLevel(LevelStarted level) => Switch(runner.Content.Level(level.Level).look);

        public void Switch(string look)
        {
            if (goal != null && goal.id == look) return;
            goal = runner.Content.Look(look);
            from = Now;
            to = new Look(goal);
            changing = 0f;
            untilLightning = goal.lightningSeconds * 0.6f;
        }

        void Update()
        {
            var flashing = flashAge < FlashMotion.Seconds;
            var busy = changing < 1f || flashing;
            if (changing < 1f)
            {
                changing = Mathf.Min(1f, changing + Time.deltaTime / ChangeSeconds);
                Now = Look.Between(from, to, Mathf.SmoothStep(0f, 1f, changing));
            }

            flashAge += Time.deltaTime;
            if (goal.lightningSeconds > 0f && (untilLightning -= Time.deltaTime) <= 0f) Strike();
            if (busy) LookPaint.Show(Now, sun, FlashMotion.At(flashAge));
        }

        void Strike()
        {
            untilLightning = goal.lightningSeconds * Random.Range(0.7f, 1.5f);
            // Over the hills in front of you, but not always.
            var degrees = Random.Range(-70f, 70f);
            Flash(degrees, Random.Range(300f, 1100f), Random.value < 0.7f);
        }

        /// <summary>Lightning right here, in any weather. It only lights up the world, a Bolt shows where it came down.</summary>
        public void StrikeAt(Vector3 place)
        {
            // Not another one straight after it.
            untilLightning = Mathf.Max(untilLightning, FlashMotion.Seconds * 4f);
            Flash(Mathf.Atan2(place.x, place.z) * Mathf.Rad2Deg, new Vector2(place.x, place.z).magnitude, false);
        }

        void Flash(float degrees, float metres, bool showInSky)
        {
            flashAge = 0f;
            Shader.SetGlobalVector(Bolt, new Vector4(degrees * Mathf.Deg2Rad, Random.Range(0f, 90f), showInSky ? 1f : 0f));
            Struck?.Invoke(degrees, metres);
        }
    }
}
