using System.Collections.Generic;
using System.Linq;
using CouchDuck.Game.Critters;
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
            var duck = Nearest(aim, helpRadius, range, false, out end);
            // A crowd only gets a bullet that no other duck wants, or nobody could ever hit one of its leaders.
            if (duck == null) duck = InCrowd(aim, helpRadius, Vector3.Distance(aim.origin, end), ref end);
            // A falling duck only gets a bullet that misses every living one, also those behind it.
            return duck != null ? duck : Nearest(aim, helpRadius, range, true, out end);
        }

        /// <param name="reach">How far the bullet gets.</param>
        static DuckTarget InCrowd(Ray aim, float helpRadius, float reach, ref Vector3 end)
        {
            foreach (var hit in Physics.RaycastAll(aim, reach))
            {
                var target = hit.collider.GetComponentInParent<DuckTarget>();
                if (target == null || target.Crowd == null || !target.Crowd.Meets(aim, helpRadius, reach, out var distance)) continue;
                end = aim.GetPoint(distance);
                return target;
            }

            return null;
        }

        /// <param name="falling">Look for ducks that fall, or for ones that live. The bullet flies past the others.</param>
        static DuckTarget Nearest(Ray aim, float helpRadius, float range, bool falling, out Vector3 end)
        {
            DuckTarget duck = null;
            var nearest = range;
            end = aim.GetPoint(range);
            foreach (var hit in Physics.RaycastAll(aim, range))
            {
                var target = hit.collider.GetComponentInParent<DuckTarget>();
                if (hit.distance >= nearest || (target != null ? target.Falling != falling || target.Crowd != null : IsCritter(hit))) continue;
                (duck, nearest, end) = (target, hit.distance, hit.point);
            }

            if (duck != null) return duck;

            // Near misses count too, but not through whatever stopped the bullet.
            foreach (var hit in Physics.SphereCastAll(aim, helpRadius, nearest))
            {
                var target = hit.collider.GetComponentInParent<DuckTarget>();
                if (target == null || target.Falling != falling || target.Crowd != null || hit.distance >= nearest) continue;
                nearest = hit.distance;
                duck = target;
                end = hit.distance > 0f ? hit.point : target.transform.position;
            }

            return duck;
        }

        /// <summary>For a bullet that found no duck, or that goes through everything.</summary>
        /// <param name="end">Where it stopped: at the animal, or at the first solid thing.</param>
        /// <returns>The little animal it hit, or null.</returns>
        public static CritterTarget CastAtCritter(Ray aim, float helpRadius, float range, out Vector3 end)
        {
            Physics.SyncTransforms();
            var nearest = range;
            foreach (var hit in Physics.RaycastAll(aim, range))
                if (hit.distance < nearest && !IsCritter(hit) && hit.collider.GetComponentInParent<DuckTarget>() == null) nearest = hit.distance;
            end = aim.GetPoint(nearest);

            CritterTarget critter = null;
            foreach (var hit in Physics.SphereCastAll(aim, helpRadius, nearest))
            {
                var target = hit.collider.GetComponentInParent<CritterTarget>();
                if (target == null || hit.distance >= nearest) continue;
                (critter, nearest) = (target, hit.distance);
                end = hit.distance > 0f ? hit.point : target.transform.position;
            }

            return critter;
        }

        static bool IsCritter(RaycastHit hit) => hit.collider.GetComponentInParent<CritterTarget>() != null;

        /// <summary>For a bullet that flies on through ducks. Only something solid stops it.</summary>
        /// <param name="ducks">Gets every duck in its way, the nearest first.</param>
        public static void CastThrough(Ray aim, float helpRadius, float range, List<DuckTarget> ducks, out Vector3 end)
        {
            Physics.SyncTransforms();
            var reach = range;
            foreach (var hit in Physics.RaycastAll(aim, range))
                if (hit.distance < reach && !IsCritter(hit) && hit.collider.GetComponentInParent<DuckTarget>() == null) reach = hit.distance;
            end = aim.GetPoint(reach);

            ducks.AddRange(Physics.SphereCastAll(aim, helpRadius, reach).Where(hit => hit.distance < reach).OrderBy(hit => hit.distance)
                .Select(hit => hit.collider.GetComponentInParent<DuckTarget>()).Where(duck => duck != null && duck.Crowd == null).Distinct());
            var ignored = end;
            var crowd = InCrowd(aim, helpRadius, reach, ref ignored);
            if (crowd != null) ducks.Add(crowd);
        }
    }
}
