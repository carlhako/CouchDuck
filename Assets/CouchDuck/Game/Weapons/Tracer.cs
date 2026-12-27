using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>A bright line along the last shot. One per gun, reused, because it is gone before the next shot.</summary>
    public sealed class Tracer : MonoBehaviour
    {
        const float Seconds = 0.06f;

        [SerializeField] Gun gun;
        [SerializeField] LineRenderer line;

        float left;

        public void Configure(Gun owner, LineRenderer lineRenderer)
        {
            gun = owner;
            line = lineRenderer;
        }

        void OnEnable() => gun.Shot += Show;
        void OnDisable() => gun.Shot -= Show;

        void Show(Vector3 from, Vector3 to)
        {
            line.SetPosition(0, from);
            line.SetPosition(1, to);
            line.enabled = true;
            left = Seconds;
        }

        void LateUpdate()
        {
            if (!line.enabled) return;
            if (left <= 0f) line.enabled = false;
            line.widthMultiplier = Mathf.Clamp01(left / Seconds);
            left -= Time.deltaTime;
        }
    }
}
