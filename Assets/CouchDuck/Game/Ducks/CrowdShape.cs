using System.Collections.Generic;
using CouchDuck.Core.Ducks;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>
    /// A picture made of letters, turned into places in the air. X is to the right as seen from the couch, Y up, and Z away from it.
    /// The places are in such an order that the first few of them already show the whole picture, only thinner.
    /// </summary>
    public sealed class CrowdShape
    {
        // Letters are twice as high as they are wide.
        const float LetterHeight = 2f;
        // How many spots in every letter it picks from.
        const int Tries = 10;
        // How far it bulges out for every metre away from the edge of the picture, and at most.
        const float Bulge = 0.55f, MostBulge = 1.1f;
        // The leaders fly in front, where you can hit them.
        const float InFront = 1.9f;

        public string Name { get; }
        public bool LooksAhead { get; }
        public Vector3[] Places { get; }
        public Vector3[] Leaders { get; }

        /// <param name="width">Of a whole row, in metres.</param>
        public CrowdShape(SwarmShapeDef def, int birds, float width)
        {
            (Name, LooksAhead) = (def.name, def.looksAhead);
            var letter = width / def.rows[0].Length;
            var (full, empty, leaders) = (new List<Vector2>(), new List<Vector2>(), new List<Vector3>());
            // One row and column of sky around it, so the edge of the file is an edge too.
            for (var row = -1; row <= def.rows.Length; row++)
                for (var column = -1; column <= def.rows[0].Length; column++)
                {
                    var middle = new Vector2(column + 0.5f - def.rows[0].Length / 2f, (def.rows.Length / 2f - row - 0.5f) * LetterHeight) * letter;
                    var inside = row >= 0 && column >= 0 && row < def.rows.Length && column < def.rows[0].Length;
                    var what = inside ? def.rows[row][column] : ' ';
                    (what == SwarmShapeDef.Bird ? full : empty).Add(middle);
                    if (what == SwarmShapeDef.Leader) leaders.Add(new Vector3(middle.x, middle.y, -InFront));
                }

            Leaders = leaders.ToArray();
            Places = Spread(full, empty, birds, letter);
        }

        // Always takes the spot that is furthest from all the ones it took before.
        static Vector3[] Spread(List<Vector2> full, List<Vector2> empty, int birds, float letter)
        {
            var random = new System.Random(birds);
            float Chance() => (float)random.NextDouble();
            var spots = new Vector2[full.Count * Tries];
            var bulge = new float[full.Count];
            var gap = new float[spots.Length];
            for (var i = 0; i < full.Count; i++)
            {
                var edge = float.MaxValue;
                foreach (var hole in empty) edge = Mathf.Min(edge, (hole - full[i]).sqrMagnitude);
                bulge[i] = Mathf.Min(Mathf.Sqrt(edge) * Bulge, MostBulge);
                for (var j = 0; j < Tries; j++)
                    spots[i * Tries + j] = full[i] + new Vector2(Chance() - 0.5f, (Chance() - 0.5f) * LetterHeight) * letter;
            }

            for (var i = 0; i < gap.Length; i++) gap[i] = float.MaxValue;
            var places = new Vector3[birds];
            var pick = 0;
            for (var n = 0; n < birds; n++)
            {
                var taken = spots[pick];
                places[n] = new Vector3(taken.x, taken.y, (Chance() * 2f - 1f) * bulge[pick / Tries]);
                var widest = -1f;
                for (var i = 0; i < spots.Length; i++)
                {
                    gap[i] = Mathf.Min(gap[i], (spots[i] - taken).sqrMagnitude);
                    if (gap[i] > widest) (widest, pick) = (gap[i], i);
                }
            }

            return places;
        }
    }
}
