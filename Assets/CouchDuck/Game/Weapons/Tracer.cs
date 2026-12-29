using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>A glowing streak for every bullet and pellet, from the barrel to where it stopped. The lines are reused.</summary>
    public sealed class Tracer : MonoBehaviour
    {
        [SerializeField] Gun gun;
        [SerializeField] LineRenderer[] lines;
        [SerializeField] Color colour;
        [SerializeField] float lasts;
        [SerializeField] float width;
        [SerializeField] float widthPerMetre;

        (Vector3 from, Vector3 way, float distance, float age)[] flights;
        int next;

        public LineRenderer[] Lines => lines;

        /// <param name="streaks">Enough for all that can be in the air at once.</param>
        public void Configure(Gun owner, LineRenderer[] streaks)
        {
            gun = owner;
            lines = streaks;
        }

        /// <param name="seconds">How long you see a streak.</param>
        /// <param name="wide">At the barrel, in metres.</param>
        /// <param name="widerPerMetre">Or you would not see it far away.</param>
        public void SetLook(Color glow, float seconds, float wide, float widerPerMetre)
        {
            colour = glow;
            lasts = seconds;
            width = wide;
            widthPerMetre = widerPerMetre;
        }

        void Awake() => flights = new (Vector3, Vector3, float, float)[lines.Length];

        void OnEnable() => gun.Shot += Show;

        void OnDisable()
        {
            gun.Shot -= Show;
            foreach (var line in lines)
                if (line != null) line.enabled = false;
        }

        void Show(Vector3 from, Vector3 to)
        {
            var way = to - from;
            flights[next] = (from, way.normalized, way.magnitude, 0f);
            lines[next].enabled = true;
            next = (next + 1) % lines.Length;
        }

        void LateUpdate()
        {
            for (var i = 0; i < lines.Length; i++)
                if (lines[i].enabled) Draw(lines[i], ref flights[i]);
        }

        void Draw(LineRenderer line, ref (Vector3 from, Vector3 way, float distance, float age) flight)
        {
            var (back, front, bright) = TracerFlight.At(flight.age, lasts, flight.distance);
            flight.age += Time.deltaTime;
            line.enabled = front > back;
            line.SetPosition(0, flight.from + flight.way * back);
            line.SetPosition(1, flight.from + flight.way * front);
            line.startWidth = width + widthPerMetre * back;
            line.endWidth = width + widthPerMetre * front;
            line.startColor = line.endColor = new Color(colour.r, colour.g, colour.b, bright);
        }
    }
}
