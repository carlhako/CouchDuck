using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Weapons;
using CouchDuck.Game.Ducks;
using CouchDuck.Game.Weapons;
using UnityEngine;

namespace CouchDuck.Editor.Balance
{
    /// <summary>One shot of the bot: which ducks the bullets get. Does the work of Gun and ShotCaster without physics. Change it together with them.</summary>
    public static class BotGun
    {
        public static Vector3 Eye => SceneBuilder.EyePoint;

        /// <param name="turn">Degrees the pattern of a shotgun is turned.</param>
        /// <returns>False if the gun did not go off.</returns>
        public static bool Fire(Hunt hunt, GameContent content, BotSky sky, Weapon weapon, Quaternion aim, float turn)
        {
            if (!hunt.Fire(PlayerId.First, weapon.Id)) return false;
            var controls = content.Controls;
            var hits = new List<(BotDuck duck, bool head, Vector3 at)>();
            for (var i = 0; i < weapon.Stats.pellets; i++)
            {
                var ray = new Ray(Eye, ShotSpread.Direction(aim, i, weapon.Stats.pellets, weapon.Stats.spreadDegrees, turn));
                foreach (var (duck, along) in InTheWay(sky, ray, controls.aimHelpRadius + weapon.Stats.aimHelpExtra, controls.shotRange, weapon.Stats.piercing))
                    hits.Add((duck, IsHeadshot(duck, ray, controls.headHelpRadius), ray.GetPoint(along)));
            }

            // Heads first, like in the game.
            foreach (var (duck, head, at) in hits.OrderByDescending(hit => hit.head))
            {
                duck.HitAt = at;
                hunt.HitDuck(PlayerId.First, weapon.Id, duck.Id, head);
            }

            return true;
        }

        /// <summary>The ducks this bullet gets, and how far away. Just one, unless it goes through them.</summary>
        static List<(BotDuck duck, float along)> InTheWay(BotSky sky, Ray ray, float help, float range, bool piercing)
        {
            var near = sky.Flying.Where(duck => !duck.Def.IsSwarm).Select(duck => (duck, miss: Miss(duck, ray, out var along), along))
                .Where(d => d.along > 0f && d.along < range && d.miss <= d.duck.Shape.Radius * d.duck.Size + help).OrderBy(d => d.along).ToList();
            if (!piercing && near.Count > 0)
            {
                // A real hit is worth more than a near miss.
                var best = near.FindIndex(d => d.miss <= d.duck.Shape.Radius * d.duck.Size);
                var got = near[best < 0 ? 0 : best];
                return new List<(BotDuck, float)> { (got.duck, got.along) };
            }

            var all = near.Select(d => (d.duck, d.along)).ToList();
            if (sky.CrowdBoss != null && sky.Crowd.Meets(ray, help, range, out var bird)) all.Add((sky.CrowdBoss, bird));
            return all;
        }

        /// <summary>By how many metres the bullet misses the line through the middle of the body.</summary>
        static float Miss(BotDuck duck, Ray ray, out float along)
        {
            Vector3 tail = duck.World(duck.Shape.Tail) - ray.origin, nose = duck.World(duck.Shape.Nose) - ray.origin;
            // Seen along the bullet the body is flat, so the closest place on it is a matter of two directions.
            Vector3 from = Vector3.ProjectOnPlane(tail, ray.direction), to = Vector3.ProjectOnPlane(nose, ray.direction);
            var body = to - from;
            var share = body.sqrMagnitude < 1e-6f ? 0.5f : Mathf.Clamp01(-Vector3.Dot(from, body) / body.sqrMagnitude);
            along = Vector3.Dot(Vector3.Lerp(tail, nose, share), ray.direction);
            var miss = (from + body * share).magnitude;
            // The head of a goose of six metres sticks out of her body.
            var head = duck.World(duck.Shape.Head) - ray.origin;
            var extra = duck.Shape.Thick ? Vector3.Cross(ray.direction, head).magnitude - (duck.Shape.HeadRadius - duck.Shape.Radius) * duck.Size : miss;
            return Mathf.Max(0f, Mathf.Min(miss, extra));
        }

        static bool IsHeadshot(BotDuck duck, Ray ray, float help)
        {
            var shape = duck.Shape;
            bool Passes(Vector3 middle, float radius) => Vector3.Cross(ray.direction, middle - ray.origin).magnitude <= radius * duck.Size + help;
            if (shape.Targets.Length == 0) return Passes(duck.World(shape.Head), shape.HeadRadius);
            return shape.Targets.Any(target => FacesYou(duck, target, ray.direction) && Passes(duck.World(target), shape.TargetRadius));
        }

        /// <summary>False for the targets on the far side of an airship.</summary>
        public static bool FacesYou(BotDuck duck, Vector3 target, Vector3 look) =>
            Vector3.Dot(duck.Facing * new Vector3(target.x, target.y, 0f), look) < 0f;
    }
}
