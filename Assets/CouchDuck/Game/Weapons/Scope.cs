using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>
    /// A scope you can look through. A small camera at the muzzle films what the gun points at, and the glass shows it,
    /// so the middle of the crosshair is always where the bullet goes. The camera only runs while an eye is behind the glass.
    /// </summary>
    [DefaultExecutionOrder(60)]
    public sealed class Scope : MonoBehaviour
    {
        [SerializeField] Gun gun;
        [SerializeField] Camera view;
        [SerializeField] Renderer glass;
        [SerializeField] GameObject crosshair;
        [SerializeField] Material picture;
        [SerializeField] Material dark;
        [SerializeField] float glassRadius;

        public Camera View => view;

        /// <param name="glassDisc">A direct child of the kicking model.</param>
        public void Configure(Gun owner, Camera scopeCamera, Renderer glassDisc, GameObject cross, Material showing, Material resting, float radius)
        {
            gun = owner;
            view = scopeCamera;
            glass = glassDisc;
            crosshair = cross;
            picture = showing;
            dark = resting;
            glassRadius = radius;
        }

        void OnDisable() => Show(false);

        void LateUpdate()
        {
            var eye = Camera.main;
            // Where the glass is without the kick, so a shot does not make the picture jump.
            var at = new Pose(gun.transform.TransformPoint(glass.transform.localPosition), gun.transform.rotation);
            var used = gun.Holder != null && eye != null
                && ScopeOptics.InUse(at, eye.transform.position, gun.Runner.Content.Controls.scopeReach);
            Show(used);
            if (used) view.fieldOfView = ScopeOptics.FieldOfView(glassRadius, Vector3.Distance(at.position, eye.transform.position), gun.Stats.zoom);
        }

        void Show(bool on)
        {
            view.enabled = on;
            crosshair.SetActive(on);
            glass.sharedMaterial = on ? picture : dark;
        }
    }
}