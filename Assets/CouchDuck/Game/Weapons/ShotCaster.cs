using System.Collections.Generic;
using System.Linq;
using CouchDuck.Game.Ducks;
using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    /// <summary>Finds what an instant bullet reaches. A little wider than a real one, which is the aim help.</summary>
    public static class ShotCaster
    {
        /// <param name="end">Where the bullet stopped, for drawing the tracer.</param>
        /// <returns>The duck it hit, or null.</returns>
        public static DuckTarget Cast(Ray aim, float helpRadius, float range, out Vector3 end)
        {
            // Ducks have moved since physics last looked.
            Physics.SyncTransforms();
            var blocked = Physics.Raycast(aim, out var direct, range);
            end = blocked ? direct.point : aim.GetPoint(range);
            var duck = blocked ? direct.collider.GetComponentInParent<DuckTarget>() : null;
            if (duck != null) return duck;

            // Near misses count too, but not through whatever stopped the bullet.
            var nearest = blocked ? direct.distance : range;
            foreach (var hit in Physics.SphereCastAll(aim, helpRadius, nearest))
            {
                var target = hit.collider.GetComponentInParent<DuckTarget>();
                if (target == null || hit.distance >= nearest) continue;
                nearest = hit.distance;
                duck = target;
                end = hit.distance > 0f ? hit.point : target.transform.position;
            }

            return duck;
        }

        /// <summary>For a bullet that flies on through ducks. Only something solid stops it.</summary>
        /// <param name="ducks">Gets every duck in its way, the nearest first.</param>
        public static void CastThrough(Ray aim, float helpRadius, float range, List<DuckTarget> ducks, out Vector3 end)
        {
            Physics.SyncTransforms();
            var reach = range;
            foreach (var hit in Physics.RaycastAll(aim, range))
                if (hit.distance < reach && hit.collider.GetComponentInParent<DuckTarget>() == null) reach = hit.distance;
            end = aim.GetPoint(reach);

            ducks.AddRange(Physics.SphereCastAll(aim, helpRadius, reach).Where(hit => hit.distance < reach).OrderBy(hit => hit.distance)
                .Select(hit => hit.collider.GetComponentInParent<DuckTarget>()).Where(duck => duck != null).Distinct());
        }
    }
}
