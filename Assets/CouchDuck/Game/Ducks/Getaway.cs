using CouchDuck.Core.Ducks;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>The way of a thief out of here, from wherever it is: it turns around while it backs off from you, speeds up, and then flies off like any other duck.</summary>
    public sealed class Getaway : IRoute
    {
        // Flapping over the couch for as long as this stretch would take. That is your chance.
        const float TurnMetres = 4f;
        // And that far it backs off meanwhile, so it does not climb right past your face.
        const float BackOffMetres = 0.6f;
        const float SpeedUpMetres = 1.5f;
        const float GrowMetres = 9f;

        readonly Pose from;
        readonly float size;
        readonly FlightPath way;

        public float Length => TurnMetres + SpeedUpMetres + way.Length;

        /// <param name="start">Where it is now, and which way it points.</param>
        /// <param name="startSize">How big it is now.</param>
        public Getaway(FlightDef flight, int seed, Pose start, float startSize)
        {
            (from, size) = (start, startSize);
            // You sit at the middle of the world.
            var away = new Vector3(start.position.x, 0f, start.position.z).normalized;
            way = new FlightPath(flight, seed, start.position + away * BackOffMetres, grown: true);
        }

        public Pose At(float metres)
        {
            if (metres >= TurnMetres) return way.At(Gone(metres));
            var (before, after, t) = (from.rotation.eulerAngles, way.At(0f).rotation.eulerAngles, Mathf.SmoothStep(0f, 1f, metres / TurnMetres));
            // By angles, so it never turns over on its back.
            return new Pose(Vector3.Lerp(from.position, way.At(0f).position, t), Quaternion.Euler(Mathf.LerpAngle(before.x, after.x, t), Mathf.LerpAngle(before.y, after.y, t), 0f));
        }

        // The flight itself begins at nothing, so never ask for its very start.
        public float SizeAt(float metres) => Mathf.Min(Mathf.Lerp(size, 1f, (Gone(metres) - Swoop.SmallMetres) / GrowMetres), way.SizeAt(Mathf.Max(0.01f, Gone(metres))));

        // How far along the flight it is.
        static float Gone(float metres)
        {
            var since = Mathf.Max(0f, metres - TurnMetres);
            return since < 2f * SpeedUpMetres ? since * since / (4f * SpeedUpMetres) : since - SpeedUpMetres;
        }
    }
}
