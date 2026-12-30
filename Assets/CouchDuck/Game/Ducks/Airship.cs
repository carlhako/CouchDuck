using System.Collections.Generic;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>What an airship has on top of a duck: a propeller that you hear, plasters from the last time, and holes that air comes out of.</summary>
    [RequireComponent(typeof(DuckView))]
    public sealed class Airship : MonoBehaviour
    {
        const float DegreesPerSecond = 620f, HurryPower = 1.9f, PowerChangePerSecond = 0.7f;
        const float Loudness = 0.55f;

        [SerializeField] Transform propeller;
        [SerializeField] GameObject plasters;
        [SerializeField] AudioSource engine;

        readonly List<Vector3> holes = new List<Vector3>();
        float power, wantedPower;

        public AudioSource Engine => engine;
        public Transform Propeller => propeller;
        public GameObject Plasters => plasters;
        /// <summary>In its own measures, like the targets.</summary>
        public IReadOnlyList<Vector3> Holes => holes;

        public void Configure(Transform turningPropeller, GameObject stickingPlasters, AudioSource engineSpeaker)
        {
            propeller = turningPropeller;
            plasters = stickingPlasters;
            engine = engineSpeaker;
        }

        /// <param name="beaten">It was here before, and you won.</param>
        public void Arrive(bool beaten)
        {
            holes.Clear();
            plasters.SetActive(beaten);
            power = wantedPower = 1f;
            engine.Play();
        }

        public void AddHole(Vector3 at) => holes.Add(transform.InverseTransformPoint(at));
        /// <summary>Away from here.</summary>
        public void Hurry() => wantedPower = HurryPower;
        /// <summary>The engine dies, but the propeller needs a while to stop.</summary>
        public void Stall() => wantedPower = 0f;

        void Update()
        {
            power = Mathf.MoveTowards(power, wantedPower, PowerChangePerSecond * Time.deltaTime);
            propeller.Rotate(0f, 0f, DegreesPerSecond * power * Time.deltaTime, Space.Self);
            engine.pitch = Mathf.Lerp(0.4f, 1f, power) * Mathf.Max(1f, power * 0.85f);
            engine.volume = Loudness * Mathf.Min(1f, power * 1.5f);
        }
    }
}
