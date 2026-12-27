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
        // How long a dropped duck lies there, and how much of that it spends shrinking away.
        const float LieSeconds = 3f;
        const float ShrinkSeconds = 0.4f;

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
        Tumble tumble;
        float fallen;
        float size;

        public string Type => type;
        public AudioClip Quack => quack;
        public int Duck => target.Duck;
        /// <summary>A dropped duck that has been on the ground long enough.</summary>
        public bool Gone => fallen >= tumble.LandsAfter + LieSeconds;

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
            target.Solid = true;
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

        /// <summary>Shot. Goes limp and falls from where it is, still carried along by its own speed.</summary>
        public void Drop()
        {
            target.Solid = false;
            var spin = new Vector3(Random.Range(300f, 540f), Random.Range(-90f, 90f), Random.Range(-150f, 150f));
            tumble = new Tumble(transform.position, transform.rotation, transform.forward * speed, spin);
            fallen = 0f;
            size = transform.localScale.x;
        }

        /// <returns>True in the one frame it hits the ground.</returns>
        public bool Fall(float seconds)
        {
            var wasInAir = fallen < tumble.LandsAfter;
            fallen += seconds;
            var inAir = fallen < tumble.LandsAfter;

            var pose = tumble.At(fallen);
            transform.SetPositionAndRotation(pose.position, pose.rotation);
            var left = tumble.LandsAfter + LieSeconds - fallen;
            transform.localScale = Vector3.one * size * Mathf.Clamp(left / ShrinkSeconds, 0.01f, 1f);
            // Flung up and fluttering on the way down, flopped out flat on the ground.
            Spread(inAir ? 60f + 20f * Mathf.Sin(fallen * 35f) : 8f);
            return wasInAir && !inAir;
        }

        void Pose()
        {
            var pose = path.At(flown);
            transform.SetPositionAndRotation(pose.position, pose.rotation);
            var nearestEnd = Mathf.Min(flown, path.Length - flown);
            transform.localScale = Vector3.one * Mathf.Clamp(nearestEnd / FadeMetres, 0.01f, 1f);

            Spread(Mathf.Sin(flap * 2f * Mathf.PI) * FlapDegrees);
        }

        void Spread(float wingDegrees)
        {
            leftWing.localRotation = Quaternion.Euler(0f, 0f, -wingDegrees);
            rightWing.localRotation = Quaternion.Euler(0f, 0f, wingDegrees);
        }
    }
}
