using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>Bright lines along the last shot, one for each pellet. Reused, because they are gone before the next shot.</summary>
    public sealed class Tracer : MonoBehaviour
    {
        const float Seconds = 0.06f;

        [SerializeField] Gun gun;
        [SerializeField] LineRenderer[] lines;

        int next;
        float left;

        public void Configure(Gun owner, LineRenderer[] onePerPellet)
        {
            gun = owner;
            lines = onePerPellet;
        }

        void OnEnable() => gun.Shot += Show;
        void OnDisable() => gun.Shot -= Show;

        void Show(Vector3 from, Vector3 to)
        {
            var line = lines[next];
            next = (next + 1) % lines.Length;
            line.SetPosition(0, from);
            line.SetPosition(1, to);
            line.enabled = true;
            left = Seconds;
        }

        void LateUpdate()
        {
            foreach (var line in lines)
            {
                if (left <= 0f) line.enabled = false;
                line.widthMultiplier = Mathf.Clamp01(left / Seconds);
            }

            left -= Time.deltaTime;
        }
    }
}
