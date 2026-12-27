using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>One duck you can see, hear and shoot. Reused for the next duck once it is gone.</summary>
    public sealed class DuckView : MonoBehaviour
    {
        const float FlapsPerSecond = 4f;
        const float FlapDegrees = 38f;
        // Grows in and shrinks out over this distance, so ducks never blink in or out of the far sky.
        const float FadeMetres = 5f;

        [SerializeField] string type;
        [SerializeField] DuckTarget target;
        [SerializeField] Transform leftWing;
        [SerializeField] Transform rightWing;
        [SerializeField] AudioSource voice;
        [SerializeField] AudioClip quack;

        FlightPath path;
        float speed;
        float flown;
        float flap;
        float nextQuack;

        public string Type => type;
        public AudioClip Quack => quack;
        public int Duck => target.Duck;

        public void Configure(string duckType, DuckTarget duckTarget, Transform left, Transform right, AudioSource source, AudioClip quackClip)
        {
            type = duckType;
            target = duckTarget;
            leftWing = left;
            rightWing = right;
            voice = source;
            quack = quackClip;
        }

        public void Launch(int duck, FlightPath flightPath, float metresPerSecond)
        {
            target.Duck = duck;
            path = flightPath;
            speed = metresPerSecond;
            flown = 0f;
            flap = Random.value;
            nextQuack = Random.Range(0.3f, 1.5f);
            Pose();
            gameObject.SetActive(true);
        }

        /// <summary>Speeds off along the same path with a parting quack.</summary>
        public void Flee(float metresPerSecond)
        {
            speed = Mathf.Max(speed, metresPerSecond);
            nextQuack = Random.Range(0f, 0.4f);
        }

        /// <returns>True once it has reached the end of its flight.</returns>
        public bool Fly(float seconds)
        {
            flown += speed * seconds;
            flap += FlapsPerSecond * seconds;
            Pose();

            nextQuack -= seconds;
            if (nextQuack <= 0f)
            {
                nextQuack = Random.Range(1.5f, 4f);
                voice.pitch = Random.Range(0.9f, 1.15f);
                voice.PlayOneShot(quack);
            }

            return flown >= path.Length;
        }

        void Pose()
        {
            var pose = path.At(flown);
            transform.SetPositionAndRotation(pose.position, pose.rotation);
            var nearestEnd = Mathf.Min(flown, path.Length - flown);
            transform.localScale = Vector3.one * Mathf.Clamp(nearestEnd / FadeMetres, 0.01f, 1f);

            var wing = Mathf.Sin(flap * 2f * Mathf.PI) * FlapDegrees;
            leftWing.localRotation = Quaternion.Euler(0f, 0f, -wing);
            rightWing.localRotation = Quaternion.Euler(0f, 0f, wing);
        }
    }
}
